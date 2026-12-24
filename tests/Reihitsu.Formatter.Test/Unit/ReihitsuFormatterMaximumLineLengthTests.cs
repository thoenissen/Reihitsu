using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the formatting entry points take a maximum line length from their caller, use 150 when the caller passes none,
/// carry it in the formatting context every phase reads and in every copy of it, and that the whole-document entry points wrap a
/// line over it while the node-level ones wrap none with the length the code fixes pass (FMT-PIPE-040, SHARED-LIMIT-003)
/// </summary>
[TestClass]
public class ReihitsuFormatterMaximumLineLengthTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The input of the FMT-PIPE-040 example
    /// </summary>
    private const string ExampleInput = """
                                        class C
                                        {
                                            void M()
                                            {
                                                var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
                                            }

                                            int Compute(int first, int second, int third, int fourth, int fifth) => first;
                                        }
                                        """;

    /// <summary>
    /// The output of the FMT-PIPE-040 example for a maximum line length that its call line of 81 characters does not exceed
    /// </summary>
    private const string ExampleOutput = """
                                         class C
                                         {
                                             void M()
                                             {
                                                 var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
                                             }

                                             int Compute(int first, int second, int third, int fourth, int fifth)
                                             {
                                                 return first;
                                             }
                                         }
                                         """;

    /// <summary>
    /// The output of the FMT-PIPE-040 example for the maximum line length 80, which wraps the call
    /// </summary>
    private const string WrappedExampleOutput = """
                                                class C
                                                {
                                                    void M()
                                                    {
                                                        var result = Compute(first: 1,
                                                                             second: 2,
                                                                             third: 3,
                                                                             fourth: 4,
                                                                             fifth: 5);
                                                    }

                                                    int Compute(int first, int second, int third, int fourth, int fifth)
                                                    {
                                                        return first;
                                                    }
                                                }
                                                """;

    /// <summary>
    /// The path of <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> for a field declaration the structural
    /// phase splits, on a line of its own
    /// </summary>
    private const string SplitFieldOnItsOwnLine = "SplitFieldOnItsOwnLine";

    /// <summary>
    /// The path of <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> for a field declaration the structural
    /// phase splits, behind another member on its line and behind a comment that spans lines, so the first layout leaves the
    /// first field on that line and the context is laid out a second time
    /// </summary>
    private const string SplitFieldBehindAMember = "SplitFieldBehindAMember";

    /// <summary>
    /// The path of <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> for a target that is its own context
    /// </summary>
    private const string TargetIsTheContext = "TargetIsTheContext";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that a formatting context built without a maximum line length carries the default of 150
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [Requirement("SHARED-LIMIT-003")]
    public void ContextWithoutMaximumLineLengthCarriesTheDefault()
    {
        var context = new FormattingContext("\n");

        Assert.AreEqual(150, context.MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a formatting context carries the maximum line length it is built with, at both ends of the range
    /// </summary>
    /// <param name="maximumLineLength">The maximum line length</param>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow(1)]
    [DataRow(40)]
    [DataRow(int.MaxValue)]
    public void ContextCarriesTheMaximumLineLengthItIsBuiltWith(int maximumLineLength)
    {
        var context = new FormattingContext("\n")
                      {
                          MaximumLineLength = maximumLineLength
                      };

        Assert.AreEqual(maximumLineLength, context.MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the copy of the context for the parts of the layout-only mode keeps the maximum line length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    public void CopyForKeptPartsKeepsTheMaximumLineLength()
    {
        var context = new FormattingContext("\r\n", baseIndentLevel: 2)
                      {
                          MaximumLineLength = 40
                      };

        var copy = context.WithKeptParts(null);

        Assert.AreEqual(40, copy.MaximumLineLength);
        Assert.AreEqual(150, new FormattingContext("\r\n").WithKeptParts(null).MaximumLineLength);
    }

    /// <summary>
    /// Verifies that every context the phases of a run receive through an entry point carries the maximum line length the
    /// caller passes
    /// </summary>
    /// <param name="entryPoint">The name of the entry point</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow(nameof(ReihitsuFormatter.FormatDocumentAsync))]
    [DataRow(nameof(ReihitsuFormatter.FormatSyntaxTree))]
    [DataRow(nameof(ReihitsuFormatter.FormatNode))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentAsync))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentWithContextAsync))]
    public async Task EntryPointPassesTheCallersMaximumLineLengthToEveryPhase(string entryPoint)
    {
        var contexts = await ObserveContexts(entryPoint, 40);

        Assert.IsNotEmpty(contexts);
        Assert.IsTrue(contexts.TrueForAll(context => context.MaximumLineLength == 40),
                      $"A phase of {entryPoint} received another maximum line length.");
    }

    /// <summary>
    /// Verifies that every context the phases of a run receive through an entry point carries 150 when the caller passes no
    /// maximum line length
    /// </summary>
    /// <param name="entryPoint">The name of the entry point</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [Requirement("SHARED-LIMIT-003")]
    [DataRow(nameof(ReihitsuFormatter.FormatDocumentAsync))]
    [DataRow(nameof(ReihitsuFormatter.FormatSyntaxTree))]
    [DataRow(nameof(ReihitsuFormatter.FormatNode))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentAsync))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentWithContextAsync))]
    public async Task EntryPointWithoutMaximumLineLengthPassesTheDefaultToEveryPhase(string entryPoint)
    {
        var contexts = await ObserveContexts(entryPoint, null);

        Assert.IsNotEmpty(contexts);
        Assert.IsTrue(contexts.TrueForAll(context => context.MaximumLineLength == 150),
                      $"A phase of {entryPoint} received another maximum line length.");
    }

    /// <summary>
    /// Verifies that every context the phases receive on each path of <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>
    /// carries the maximum line length the caller passes: a field declaration the structural phase splits, laid out once on its
    /// own line and twice behind another member on its line, and a target that is its own context
    /// </summary>
    /// <param name="scenario">The path of the entry point</param>
    /// <param name="expectedRuns">The number of runs of the phases the path makes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow(SplitFieldOnItsOwnLine, 1)]
    [DataRow(SplitFieldBehindAMember, 2)]
    [DataRow(TargetIsTheContext, 1)]
    public async Task EveryPathOfTheContextEntryPointPassesTheCallersMaximumLineLength(string scenario, int expectedRuns)
    {
        var contexts = await ObserveContextPath(scenario, 100);

        Assert.HasCount(expectedRuns,
                        contexts.Distinct(ReferenceEqualityComparer.Instance).ToList(),
                        $"The runs of the phases on the path {scenario}.");
        Assert.IsTrue(contexts.TrueForAll(context => context.MaximumLineLength == 100),
                      $"A phase on the path {scenario} received another maximum line length.");
    }

    /// <summary>
    /// Verifies that every context the phases receive on each path of <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>
    /// carries 150 when the caller passes no maximum line length
    /// </summary>
    /// <param name="scenario">The path of the entry point</param>
    /// <param name="expectedRuns">The number of runs of the phases the path makes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [Requirement("SHARED-LIMIT-003")]
    [DataRow(SplitFieldOnItsOwnLine, 1)]
    [DataRow(SplitFieldBehindAMember, 2)]
    [DataRow(TargetIsTheContext, 1)]
    public async Task EveryPathOfTheContextEntryPointWithoutMaximumLineLengthPassesTheDefault(string scenario, int expectedRuns)
    {
        var contexts = await ObserveContextPath(scenario, null);

        Assert.HasCount(expectedRuns,
                        contexts.Distinct(ReferenceEqualityComparer.Instance).ToList(),
                        $"The runs of the phases on the path {scenario}.");
        Assert.IsTrue(contexts.TrueForAll(context => context.MaximumLineLength == 150),
                      $"A phase on the path {scenario} received another maximum line length.");
    }

    /// <summary>
    /// Verifies that in the layout-only mode, the copy of the context that carries the parts carries the maximum line length
    /// the caller passes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    public async Task LayoutOnlyModePassesTheCallersMaximumLineLengthWithTheParts()
    {
        const string input = """
                             class C
                             {
                                 static string Outer(string a, string b) => a + b;

                                 static string Use()
                                 {
                                     return Outer(
                                         "a",
                                         "b");
                                 }
                             }
                             """;
        var contexts = new ConcurrentQueue<FormattingContext>();

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var target = root.DescendantNodes()
                             .OfType<InvocationExpressionSyntax>()
                             .Single(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "Outer" })
                             .ArgumentList;
            var parts = target.Arguments.Select(argument => argument.Span).ToList();

            using (FormattingPipeline.ObserveContexts(contexts.Enqueue))
            {
                await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  target,
                                                                  parts,
                                                                  cancellationToken: TestContext.CancellationToken,
                                                                  maximumLineLength: 40);
            }
        }

        Assert.Contains(context => context.KeptParts != null, contexts, "The run must lay out the target around its parts.");
        Assert.IsTrue(contexts.All(context => context.MaximumLineLength == 40), "A phase received another maximum line length.");
    }

    /// <summary>
    /// Verifies that the overload of the layout-only mode that keeps the lines above the parts and the line breaks in them, the
    /// one the code fixes call, passes the caller's maximum line length to every phase, also the largest one
    /// </summary>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow(40)]
    [DataRow(int.MaxValue)]
    public async Task LayoutOnlyModeThatKeepsLinesPassesTheCallersMaximumLineLength(int maximumLineLength)
    {
        const string input = """
                             class C
                             {
                                 static string Outer(string a, string b) => a + b;

                                 static string Use()
                                 {
                                     return Outer(
                                         "a",
                                         "b");
                                 }
                             }
                             """;
        var contexts = new ConcurrentQueue<FormattingContext>();

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var target = root.DescendantNodes()
                             .OfType<InvocationExpressionSyntax>()
                             .Single(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "Outer" })
                             .ArgumentList;
            var parts = target.Arguments.Select(argument => argument.Span).ToList();

            using (FormattingPipeline.ObserveContexts(contexts.Enqueue))
            {
                await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  target,
                                                                  parts,
                                                                  keepsLinesAboveParts: true,
                                                                  keepsLineBreaksInParts: true,
                                                                  cancellationToken: TestContext.CancellationToken,
                                                                  maximumLineLength: maximumLineLength);
            }
        }

        Assert.IsNotEmpty(contexts);
        Assert.IsTrue(contexts.All(context => context.MaximumLineLength == maximumLineLength), "A phase received another maximum line length.");
    }

    /// <summary>
    /// Verifies the FMT-PIPE-040 example through the whole-document entry points under LF and CRLF: the call line of 81
    /// characters stays with the maximum line length 81, with 150, and without one, is wrapped with 80, and a second pass
    /// changes nothing
    /// </summary>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> for none</param>
    /// <param name="isWrapped">Whether the call is wrapped</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow(80, true)]
    [DataRow(81, false)]
    [DataRow(150, false)]
    [DataRow(null, false)]
    [DataRow(int.MaxValue, false)]
    public async Task WholeDocumentWrapsALineLongerThanTheMaximumLineLength(int? maximumLineLength, bool isWrapped)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings(ExampleInput, endOfLine);
            var expected = NormalizeLineEndings(isWrapped ? WrappedExampleOutput : ExampleOutput, endOfLine);

            var fromTree = FormatTree(input, maximumLineLength);
            var fromDocument = await FormatDocument(input, maximumLineLength);

            Assert.AreEqual(expected, fromTree, $"FormatSyntaxTree under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(expected, fromDocument, $"FormatDocumentAsync under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(expected, FormatTree(fromTree, maximumLineLength), $"Second pass under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that without a maximum line length, the whole-document entry points wrap a line of 151 characters and keep one of
    /// 150
    /// </summary>
    /// <param name="length">The length of the line</param>
    /// <param name="isWrapped">Whether the line is wrapped</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [Requirement("SHARED-LIMIT-003")]
    [DataRow(150, false)]
    [DataRow(151, true)]
    public async Task WholeDocumentWrapsALineLongerThanTheDefault(int length, bool isWrapped)
    {
        var name = new string('a', length - "        Call(, second);".Length);
        var input = $"class C\n{{\n    void M()\n    {{\n        Call({name}, second);\n    }}\n}}";
        var expected = isWrapped ? input.Replace(", second", ",\n             second", StringComparison.Ordinal) : input;

        Assert.AreEqual(expected, FormatTree(input, null));
        Assert.AreEqual(expected, await FormatDocument(input, null));
    }

    /// <summary>
    /// Verifies that an input the whole-document entry points return unchanged is not wrapped either: one with a syntax error, a
    /// generated one, and one whose shape is unsupported
    /// </summary>
    /// <param name="input">The document text</param>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [DataRow("class C\n{\n    void M()\n    {\n        Call(first, second, third, fourth)\n    }\n}", DisplayName = "Syntax error")]
    [DataRow("// <auto-generated/>\nclass C\n{\n    void M()\n    {\n        Call(first, second, third, fourth);\n    }\n}", DisplayName = "Generated")]
    [DataRow("class C\n{\n    void M()\n    {\n        Call(first, second, third, fourth);\n        return /* c */ 1;\n    }\n}", DisplayName = "Unsupported")]
    public void InputReturnedUnchangedIsNotWrapped(string input)
    {
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(input, ReihitsuFormatter.FormatSyntaxTree(tree, 40, cancellationToken: TestContext.CancellationToken).Output.ToString());
    }

    /// <summary>
    /// Verifies that with the maximum line length 2147483647, the one every code fix passes, the node-level entry points leave a
    /// line on one line that is longer than the default, under LF and CRLF
    /// </summary>
    /// <param name="entryPoint">The name of the entry point</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-040")]
    [Requirement("SHARED-FIX-014")]
    [DataRow(nameof(ReihitsuFormatter.FormatNode))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentAsync))]
    [DataRow(nameof(ReihitsuFormatter.FormatNodeInDocumentWithContextAsync))]
    public async Task NodeLevelEntryPointWithTheLargestMaximumLineLengthWrapsNoLine(string entryPoint)
    {
        var call = $"Compute({new string('a', 150)}, second, third).Where(x => x.IsActive).Select(x => x.Name);";

        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings($"class C\n{{\n    void M()\n    {{\n          var result = {call}\n    }}\n}}", endOfLine);

            var output = await Format(entryPoint, input, int.MaxValue);

            Assert.Contains($"{endOfLine}        var result = {call}{endOfLine}",
                            output,
                            $"{entryPoint} under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that the entry points of the code fixes that take no maximum line length, the one for using directives and the
    /// one for a documentation element, break no line that is longer than the default, inside what they lay out and outside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-014")]
    public async Task EntryPointsWithoutAMaximumLineLengthWrapNoLine()
    {
        var name = new string('a', 150);
        var body = $"class C\n{{\n    /// <summary>{name} and {name}</summary>\n    void M(int {name}, int b) => Call({name}, b).Where(x => x).Select(x => x);\n}}";

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var input = NormalizeLineEndings($"using {name}.B;\nusing {name}.A;\n\n{body}", endOfLine);
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var organized = await ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync(document, root, TestContext.CancellationToken);

                Assert.AreEqual(NormalizeLineEndings($"using {name}.A;\nusing {name}.B;\n\n{body}", endOfLine),
                                (await organized.GetTextAsync(TestContext.CancellationToken)).ToString());

                var element = root.DescendantNodes(descendIntoTrivia: true).OfType<XmlElementSyntax>().Single();
                var laidOut = await ReihitsuFormatter.FormatDocumentationElementInDocumentAsync(document, element, TestContext.CancellationToken);

                Assert.AreEqual(input.Replace($"<summary>{name} and {name}</summary>",
                                              $"<summary>{endOfLine}    /// {name} and {name}{endOfLine}    /// </summary>",
                                              StringComparison.Ordinal),
                                (await laidOut.GetTextAsync(TestContext.CancellationToken)).ToString());
            }
        }
    }

    /// <summary>
    /// Gets the method <c>M</c> of the example
    /// </summary>
    /// <param name="root">The root of the example</param>
    /// <returns>The method</returns>
    private static MethodDeclarationSyntax GetMethodM(SyntaxNode root)
    {
        return root.DescendantNodes()
                   .OfType<MethodDeclarationSyntax>()
                   .Single(method => method.Identifier.ValueText == "M");
    }

    /// <summary>
    /// Runs an entry point on the FMT-PIPE-040 example and collects the contexts its phases receive
    /// </summary>
    /// <param name="entryPoint">The name of the entry point</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> to pass none</param>
    /// <returns>The contexts</returns>
    private async Task<List<FormattingContext>> ObserveContexts(string entryPoint, int? maximumLineLength)
    {
        var contexts = new ConcurrentQueue<FormattingContext>();

        using (FormattingPipeline.ObserveContexts(contexts.Enqueue))
        {
            await Format(entryPoint, ExampleInput, maximumLineLength);
        }

        return contexts.ToList();
    }

    /// <summary>
    /// Runs <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> on one of its paths and collects the contexts
    /// its phases receive
    /// </summary>
    /// <param name="scenario">The path</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> to pass none</param>
    /// <returns>The contexts</returns>
    private async Task<List<FormattingContext>> ObserveContextPath(string scenario, int? maximumLineLength)
    {
        var input = scenario switch
                    {
                        SplitFieldOnItsOwnLine => """
                                                  class C
                                                  {
                                                      private int _x, _y;
                                                  }
                                                  """,
                        SplitFieldBehindAMember => """
                                                   class C
                                                   {
                                                       private int _p; /* a
                                                          b */ private int _x, _y;
                                                   }
                                                   """,
                        _ => ExampleInput
                    };
        var contexts = new ConcurrentQueue<FormattingContext>();
        string output;

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            SyntaxNode target;
            SyntaxNode context;

            if (scenario == TargetIsTheContext)
            {
                target = GetMethodM(root);
                context = target;
            }
            else
            {
                target = root.DescendantNodes()
                             .OfType<FieldDeclarationSyntax>()
                             .Single(field => field.Declaration.Variables.Count == 2);
                context = target.Parent;

                Assert.IsTrue(ReihitsuFormatter.SplitsFieldDeclaration((FieldDeclarationSyntax)target),
                              "The structural phase must split the target.");
            }

            FormattingResult<Document> result;

            using (FormattingPipeline.ObserveContexts(contexts.Enqueue))
            {
                result = maximumLineLength == null
                             ? await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                            target,
                                                                                            context,
                                                                                            cancellationToken: TestContext.CancellationToken)
                             : await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                            target,
                                                                                            context,
                                                                                            cancellationToken: TestContext.CancellationToken,
                                                                                            maximumLineLength: maximumLineLength.Value);
            }

            Assert.IsNull(result.Unsupported);

            output = (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }

        if (scenario != TargetIsTheContext)
        {
            Assert.Contains("private int _x;", output, "The target must be replaced by the fields of the split.");
            Assert.Contains("private int _y;", output, "The target must be replaced by the fields of the split.");
        }

        return contexts.ToList();
    }

    /// <summary>
    /// Formats the example through an entry point; the node-level entry points format the method <c>M</c>, the one in the
    /// document with the class as its context
    /// </summary>
    /// <param name="entryPoint">The name of the entry point</param>
    /// <param name="input">The document text</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> to pass none</param>
    /// <returns>The text of the result</returns>
    private async Task<string> Format(string entryPoint, string input, int? maximumLineLength)
    {
        switch (entryPoint)
        {
            case nameof(ReihitsuFormatter.FormatDocumentAsync):
                {
                    return await FormatDocument(input, maximumLineLength);
                }

            case nameof(ReihitsuFormatter.FormatSyntaxTree):
                {
                    return FormatTree(input, maximumLineLength);
                }

            case nameof(ReihitsuFormatter.FormatNode):
                {
                    var method = GetMethodM(await CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken)
                                                                  .GetRootAsync(TestContext.CancellationToken));
                    var result = maximumLineLength == null
                                     ? ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken)
                                     : ReihitsuFormatter.FormatNode(method,
                                                                    cancellationToken: TestContext.CancellationToken,
                                                                    maximumLineLength: maximumLineLength.Value);

                    return result.Output.ToFullString();
                }

            case nameof(ReihitsuFormatter.FormatNodeInDocumentAsync):
            case nameof(ReihitsuFormatter.FormatNodeInDocumentWithContextAsync):
                {
                    using (var workspace = new AdhocWorkspace())
                    {
                        var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
                        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                        var method = GetMethodM(root);
                        var context = method.Parent;
                        FormattingResult<Document> result;

                        if (entryPoint == nameof(ReihitsuFormatter.FormatNodeInDocumentAsync))
                        {
                            result = maximumLineLength == null
                                         ? await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                             method,
                                                                                             cancellationToken: TestContext.CancellationToken)
                                         : await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                             method,
                                                                                             cancellationToken: TestContext.CancellationToken,
                                                                                             maximumLineLength: maximumLineLength.Value);
                        }
                        else
                        {
                            result = maximumLineLength == null
                                         ? await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                        method,
                                                                                                        context,
                                                                                                        cancellationToken: TestContext.CancellationToken)
                                         : await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                        method,
                                                                                                        context,
                                                                                                        cancellationToken: TestContext.CancellationToken,
                                                                                                        maximumLineLength: maximumLineLength.Value);
                        }

                        return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
                    }
                }

            default:
                {
                    throw new AssertFailedException($"Unknown entry point {entryPoint}.");
                }
        }
    }

    /// <summary>
    /// Formats a document text through <see cref="ReihitsuFormatter.FormatSyntaxTree"/>
    /// </summary>
    /// <param name="input">The document text</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> to pass none</param>
    /// <returns>The text of the result</returns>
    private string FormatTree(string input, int? maximumLineLength)
    {
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
        var result = maximumLineLength == null
                         ? ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                         : ReihitsuFormatter.FormatSyntaxTree(tree,
                                                              cancellationToken: TestContext.CancellationToken,
                                                              maximumLineLength: maximumLineLength.Value);

        Assert.IsNull(result.Unsupported);

        return result.Output.ToString();
    }

    /// <summary>
    /// Formats a document text through <see cref="ReihitsuFormatter.FormatDocumentAsync"/>
    /// </summary>
    /// <param name="input">The document text</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> to pass none</param>
    /// <returns>The text of the result</returns>
    private async Task<string> FormatDocument(string input, int? maximumLineLength)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(input));
            var result = maximumLineLength == null
                             ? await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)
                             : await ReihitsuFormatter.FormatDocumentAsync(document,
                                                                           cancellationToken: TestContext.CancellationToken,
                                                                           maximumLineLength: maximumLineLength.Value);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}
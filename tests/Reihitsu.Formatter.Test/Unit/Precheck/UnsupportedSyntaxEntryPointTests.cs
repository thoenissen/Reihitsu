using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported outcome at every formatting entry point of <see cref="ReihitsuFormatter"/>: the result object, the
/// reason and the location it carries, which node the decision is made on, and <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/>
/// </summary>
[TestClass]
public class UnsupportedSyntaxEntryPointTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The class of the FMT-UNSUP-002 example: the method <c>M</c> holds a declaration the formatter refuses, and the method
    /// <c>N</c> holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                class C
                                                                {
                                                                    void M()
                                                                    {
                                                                        int /* c */ a = 1;
                                                                    }

                                                                    void N(){ }
                                                                }
                                                                """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: <see cref="ReihitsuFormatter.FormatSyntaxTree"/> returns the tree unchanged, also the
    /// brace and the spacing it would correct elsewhere, and reports the reason and the comment, which starts in line 3, column 13
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    public void SpecExampleFormatSyntaxTreeReturnsTheTreeUnchangedAndReportsTheComment()
    {
        const string input = """
                             class C{
                                 void M(){
                                     int /* c */ a=1;
                                 }
                             }
                             """;

        AssertUnsupported(input, "/* c */");

        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(new LinePosition(2, 12),
                            result.Unsupported.Location.GetLineSpan().StartLinePosition,
                            $"The comment starts in line 3, column 13 under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies the specification example: of two unsupported shapes, the one that starts first in the text is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    public void SpecExampleShapeThatStartsFirstInTheTextIsReported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int b = /* second */ 1;
                                     int /* first */ a = 1;
                                 }
                             }
                             """;

        AssertUnsupported(input, "/* second */");
    }

    /// <summary>
    /// Verifies the specification example: a tree with a syntax error is returned unchanged and is not reported as unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    public void SpecExampleSyntaxErrorIsNotReportedAsUnsupported()
    {
        var tree = CSharpSyntaxTree.ParseText("class C{ int x }", cancellationToken: TestContext.CancellationToken);

        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual("class C{ int x }", result.Output.ToString());
        Assert.IsNull(result.Unsupported);
    }

    /// <summary>
    /// Verifies that a tree with a syntax error that also holds an unsupported shape is returned unchanged and is not reported as
    /// unsupported: the syntax error decides first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public void SyntaxErrorBesideAnUnsupportedShapeIsNotReportedAsUnsupported()
    {
        const string input = "class C{ void M(){ int /* c */ a = 1 } }";
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(input, result.Output.ToString());
        Assert.IsNull(result.Unsupported);
    }

    /// <summary>
    /// Verifies that a file with a generated-code header that holds an unsupported shape is returned unchanged and is not
    /// reported as unsupported: the generated-code marker decides first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public void GeneratedCodeWithAnUnsupportedShapeIsNotReportedAsUnsupported()
    {
        const string input = "// <auto-generated />\nclass C{ void M(){ int /* c */ a=1; } }";
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(input, result.Output.ToString());
        Assert.IsNull(result.Unsupported);
    }

    /// <summary>
    /// Verifies that a file with a generated-code header that holds an unsupported shape, with or without a syntax error, is
    /// returned unchanged and is not reported as unsupported by either whole-document entry point, under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    [DataRow("// <auto-generated />\nclass C{ void M(){ int /* c */ a=1; } }", DisplayName = "Generated")]
    [DataRow("// <auto-generated />\nclass C{ void M(){ int /* c */ a=1 } }", DisplayName = "Generated with a syntax error")]
    public async Task GeneratedCodeIsNotReportedAsUnsupportedByEitherDocumentEntryPoint(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken);

            var treeResult = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(text, treeResult.Output.ToString());
            Assert.IsNull(treeResult.Unsupported);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);

                var documentResult = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await documentResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                Assert.IsNull(documentResult.Unsupported);
            }
        }
    }

    /// <summary>
    /// Verifies that a formatted tree is reported as not unsupported, and its output is the formatted tree
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    public void FormattedTreeHasNoUnsupportedSyntax()
    {
        var tree = CSharpSyntaxTree.ParseText("class C{ void M(){ int a=1; } }", cancellationToken: TestContext.CancellationToken);

        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.IsNull(result.Unsupported);
        Assert.AreEqual("class C\n{\n    void M()\n    {\n        int a = 1;\n    }\n}", result.Output.ToString().ReplaceLineEndings("\n"));
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment's span in the document's syntax tree
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public async Task FormatDocumentAsyncReturnsTheDocumentUnchangedAndReportsTheComment()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);

                var result = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> returns a refused node unchanged and reports the comment's span in
    /// the node's syntax tree
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public void FormatNodeReturnsTheNodeUnchangedAndReportsTheComment()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);
            var method = FindMethod(CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken)
                                                    .GetRoot(TestContext.CancellationToken),
                                    "M");

            var result = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(method.ToFullString(), result.Output.ToFullString());
            AssertReportsComment(result.Unsupported, text);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> formats a node that holds no unsupported shape, although the tree
    /// around it holds one, and reports nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-003")]
    public void FormatNodeFormatsANodeBesideAnUnsupportedShape()
    {
        var method = FindMethod(CSharpSyntaxTree.ParseText(RefusedMethodBesideFormattableMethod, cancellationToken: TestContext.CancellationToken)
                                                .GetRoot(TestContext.CancellationToken),
                                "N");

        var result = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken);

        Assert.IsNull(result.Unsupported);
        Assert.AreNotEqual(method.ToFullString(), result.Output.ToFullString(), "The node must be formatted.");
    }

    /// <summary>
    /// Verifies the specification example: <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> with the method <c>N</c> as
    /// target formats <c>N</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    public async Task SpecExampleFormatNodeInDocumentAsyncFormatsATargetWithoutTheShape()
    {
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int /* c */ a = 1;
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                               FindMethod(root, "N"),
                                                                               cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> with the method <c>M</c> as
    /// target returns the document unchanged and reports the comment's span in the document's syntax tree
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public async Task SpecExampleFormatNodeInDocumentAsyncRefusesATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                               FindMethod(root, "M"),
                                                                               cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> with the method
    /// <c>N</c> as target and the class as context returns the document unchanged and reports the comment, because the context
    /// holds the declaration in <c>M</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-001")]
    [Requirement("FMT-UNSUP-002")]
    public async Task SpecExampleContextEntryPointRefusesAContextThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

                var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                          FindMethod(root, "N"),
                                                                                          type,
                                                                                          cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: with a combined field of <c>C</c> in place of <c>N</c> as target,
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> does not refuse the class for the declaration in
    /// <c>M</c>, which stands on lines of its own, and splits the field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleContextEntryPointSplitsACombinedFieldBesideTheRefusedMethod()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int /* c */ a = 1;
                                 }

                                 private int _a, _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int /* c */ a = 1;
                                    }

                                    private int _a;
                                    private int _b;
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, NormalizeLineEndings(input, endOfLine));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

                var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                          root.DescendantNodes()
                                                                                              .OfType<FieldDeclarationSyntax>()
                                                                                              .Single(),
                                                                                          type,
                                                                                          cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> formats its target when the context holds
    /// no unsupported shape, although the document does elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-003")]
    public async Task ContextEntryPointFormatsATargetWhoseContextHoldsNoShape()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int /* c */ a = 1;
                                 }
                             }

                             class D
                             {
                                 void N(){ }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int /* c */ a = 1;
                                    }
                                }

                                class D
                                {
                                    void N()
                                    {
                                    }
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var document = CreateDocument(workspace, input);
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(candidate => candidate.Identifier.ValueText == "D");

            var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                      FindMethod(root, "N"),
                                                                                      type,
                                                                                      cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported);
            Assert.AreEqual(expected, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
        }
    }

    /// <summary>
    /// Verifies the specification example: the object creation as target holds the comment in the leading trivia of its first
    /// token, but neither the variable declaration nor the <c>=</c> of the equals-value clause, so it is not refused, while the
    /// equals-value clause, the local declaration statement, and the document are refused
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    public async Task SpecExampleTargetBelowTheDeclarationIsFormattedWhileTheDeclarationIsRefused()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d =
                                         /* a */ new List<int> { 1 };
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                var creationResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                       root.DescendantNodes()
                                                                                           .OfType<ObjectCreationExpressionSyntax>()
                                                                                           .Single(),
                                                                                       cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(creationResult.Unsupported, "The object creation holds neither the variable declaration nor the =.");

                var clauseResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     root.DescendantNodes()
                                                                                         .OfType<EqualsValueClauseSyntax>()
                                                                                         .Single(),
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await clauseResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                Assert.AreEqual(AssignmentCommentReason, clauseResult.Unsupported?.Reason);
                AssertLocationIsShape(clauseResult.Unsupported.Location, text, "/* a */", 0, "the document's");

                var statementResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                        root.DescendantNodes()
                                                                                            .OfType<LocalDeclarationStatementSyntax>()
                                                                                            .Single(),
                                                                                        cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await statementResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(statementResult.Unsupported, text, "/* a */");

                var documentResult = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await documentResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(documentResult.Unsupported, text, "/* a */");
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> returns the reason and the span of
    /// the comment for the class and for the method that hold the refused declaration, and null for the field declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-007")]
    public void SpecExampleFindUnsupportedSyntaxAnswersForTheNodeItIsGiven()
    {
        const string input = """
                             class C
                             {
                                 private int _a, _b;

                                 void M()
                                 {
                                     int /* c */ x = 1;
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);

            AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single()), text);
            AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(FindMethod(root, "M")), text);
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single()));
        }
    }

    /// <summary>
    /// Verifies the specification example: <c>ReihitsuFormatter.FindUnsupportedSyntax</c>, given a target and a context, returns
    /// null for the field declaration as target and the class as context, because the method <c>M</c> stands on lines of its own,
    /// while the class alone is still refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-007")]
    public void SpecExampleFindUnsupportedSyntaxAnswersForATargetInItsContext()
    {
        const string input = """
                             class C
                             {
                                 private int _a, _b;

                                 void M()
                                 {
                                     int /* c */ x = 1;
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

            AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(type), text);
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single(), type));
        }
    }

    /// <summary>
    /// Verifies that <c>ReihitsuFormatter.FindUnsupportedSyntax</c>, given a target and the type that declares it as context,
    /// gives the answer <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> gives for them:
    /// null for a shape in a member on lines of its own or in a nested type, and the reason and the location in the caller's syntax
    /// tree for a shape in a member on the target's line, in the target, among the type's own tokens, and anywhere in the context
    /// of a target the field split does not split
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="targetName">A variable the target field declares, or the name of the target method</param>
    /// <param name="shape">The text of the refused shape, or null when the input is not refused</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-007")]
    [Requirement("FMT-UNSUP-001")]
    [DataRow("class C\n{\n    private int _a, _b;\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}", "_a", null, DisplayName = "Method on lines of its own")]
    [DataRow("class C\n{\n    private int _a, _b;\n\n    class D\n    {\n        int M(int x) => x + /* c */ 1;\n    }\n}", "_a", null, DisplayName = "Nested type")]
    [DataRow("class C\n{\n    private int _p = 1 + /* c */ 2; private int _x, _y;\n}", "_x", "/* c */", DisplayName = "Member in front on the target's line")]
    [DataRow("class C\n{\n    int M(int x)\n    {\n        return x;\n    }\n\n    private int _a, _b; private int _q = 1 + /* c */ 2;\n}", "_a", "/* c */", DisplayName = "Member behind on the target's line, behind a member left out")]
    [DataRow("class C\n{\n    int M(int x)\n    {\n        return x;\n    }\n\n    private int _a /* c */, _b;\n}", "_a", "/* c */", DisplayName = "Target behind a member left out")]
    [DataRow("class /* c */ C\n{\n    private int _a, _b;\n}", "_a", "/* c */", DisplayName = "Type's own tokens")]
    [DataRow("class C\n{\n    private int _a;\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}", "_a", "/* c */", DisplayName = "Field the split does not split")]
    [DataRow("class C\n{\n    void N()\n    {\n    }\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}", "N", "/* c */", DisplayName = "Method target")]
    public async Task FindUnsupportedSyntaxForATargetInItsContextGivesTheAnswerOfTheContextEntryPoint(string input, string targetName, string shape)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.DescendantNodes()
                                 .OfType<MemberDeclarationSyntax>()
                                 .Single(member => member is FieldDeclarationSyntax field
                                                       ? field.Declaration.Variables.Any(variable => variable.Identifier.ValueText == targetName)
                                                       : member is MethodDeclarationSyntax method && method.Identifier.ValueText == targetName);
                var context = target.Parent;

                var found = ReihitsuFormatter.FindUnsupportedSyntax(target, context);
                var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                          target,
                                                                                          context,
                                                                                          cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(result.Unsupported?.Reason, found?.Reason, "The query and the entry point must give the same reason.");
                Assert.AreEqual(result.Unsupported?.Location.SourceSpan,
                                found?.Location.SourceSpan,
                                "The query and the entry point must give the same location.");

                if (shape == null)
                {
                    Assert.IsNull(found);

                    continue;
                }

                Assert.IsNotNull(found);
                Assert.AreEqual(text,
                                (await found.Location.SourceTree.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                "The location must be in the caller's syntax tree.");
                Assert.AreEqual(new TextSpan(text.IndexOf(shape, StringComparison.Ordinal), shape.Length), found.Location.SourceSpan);
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> gives the answer the precheck gives for the same node as
    /// the input of the phases: the same reason and location for a refused tree, and null for one the formatter formats
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-007")]
    [DataRow("class C\n{\n    int /* c */ _a;\n    int _b = /* d */ 1;\n}")]
    [DataRow("class C\n{\n    void M()\n    {\n        for (int i = 0, /* c */ j = 0; i < j; i++)\n        {\n        }\n    }\n}")]
    [DataRow("class C\n{\n    // c\n    int _a = 1; // d\n}")]
    [DataRow("class C\n{\n    int P { get; } = /* c */ 1;\n}")]
    [DataRow("enum E\n{\n    A = /* c */ 1\n}")]
    [DataRow("class C\n{\n    int M(int v)\n    {\n        return v switch { 1 => /* c */ 2, _ => 0 };\n    }\n}")]
    [DataRow("using Text = /* c */ System.Text;\n\nclass C\n{\n}")]
    public void FindUnsupportedSyntaxGivesTheAnswerOfThePrecheck(string input)
    {
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        var found = ReihitsuFormatter.FindUnsupportedSyntax(tree.GetRoot(TestContext.CancellationToken));
        var formatted = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(formatted.Unsupported?.Reason, found?.Reason);
        Assert.AreEqual(formatted.Unsupported?.Location.SourceSpan, found?.Location.SourceSpan);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for the node alone: the value behind the
    /// declaration's <c>=</c> holds neither the comment nor the <c>=</c> and is not refused, the equals-value clause holds the
    /// <c>=</c> and the comment and is refused with the reason of FMT-UNSUP-020, and the local declaration statement around it with
    /// the reason of FMT-UNSUP-004
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-007")]
    public void FindUnsupportedSyntaxAnswersForTheNodeAlone()
    {
        const string input = "class C\n{\n    void M()\n    {\n        var d = /* a */ 1;\n    }\n}";
        var root = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
        var clause = root.DescendantNodes().OfType<EqualsValueClauseSyntax>().Single();

        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(clause.Value));
        Assert.AreEqual(AssignmentCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(clause)?.Reason);
        AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single()),
                             input,
                             "/* a */");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds, which stands in a
    /// tree of its own: the field built from a property with a comment behind its type is refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-007")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var field = SyntaxFactory.ParseMemberDeclaration("private int /* note */ _value;");

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(field);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(VariableDeclarationCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, field.ToFullString(), "/* note */", 0, "LF");
    }

    /// <summary>
    /// Asserts that the outcome reports the reason of FMT-UNSUP-004 and the span of the comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    /// <param name="comment">The comment that has to be reported</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text, string comment = "/* c */")
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(VariableDeclarationCommentReason, unsupported.Reason);
        Assert.AreEqual(text, unsupported.Location.SourceTree.GetText().ToString(), "The location must be in the caller's syntax tree.");
        AssertLocationIsShape(unsupported.Location, text, comment, 0, "the document's");
    }

    /// <summary>
    /// Creates a document with the given text in a new project of the workspace
    /// </summary>
    /// <param name="workspace">The workspace</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Finds the method with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="name">The method's name</param>
    /// <returns>The method</returns>
    private static MethodDeclarationSyntax FindMethod(SyntaxNode root, string name)
    {
        return root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == name);
    }

    #endregion // Methods
}
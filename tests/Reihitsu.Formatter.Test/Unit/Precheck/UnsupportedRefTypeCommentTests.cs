using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of a comment, a directive, or disabled text inside a <c>ref</c> type that is no declaration's
/// type, which only code the compiler rejects but parses holds (FMT-UNSUP-024): every position such a type parses in, behind the
/// <c>ref</c> and behind the <c>readonly</c>, every kind of trivia on one line and across lines, documentation comments in every
/// documentation mode, directives in every build, nested occurrences, the places next to the type that stay supported, every entry
/// point, and the closure of the formatter's output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedRefTypeCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The reason the formatter gives for the shape
    /// </summary>
    private const string RefTypeCommentReason = DeclarationTypeCommentReason;

    /// <summary>
    /// The placeholder in a position's source text that is replaced by the <c>ref</c> type
    /// </summary>
    private const string TypePlaceholder = "%TYPE%";

    /// <summary>
    /// A method <c>M</c> that holds a line comment behind the <c>ref</c> of a <c>ref</c> type in a <c>typeof</c> expression,
    /// beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                class C
                                                                {
                                                                    object M()
                                                                    {
                                                                        return typeof(ref // c
                                                                            int);
                                                                    }

                                                                    void N(){ }
                                                                }
                                                                """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Every position a <c>ref</c> type that is no declaration's type parses in, each as the source text with
    /// <see cref="TypePlaceholder"/> where the type stands, and a name
    /// </summary>
    private static readonly string[][] _positions = [
                                                        ["using R = %TYPE%;\n\nclass C;", "the type of a using alias"],
                                                        ["global using R = %TYPE%;\n\nclass C;", "the type of a global using alias"],
                                                        [InMethod("M<%TYPE%>();"), "a type argument"],
                                                        [InMethod("_ = typeof(%TYPE%);"), "the type of a typeof expression"],
                                                        [InMethod("_ = default(%TYPE%);"), "the type of a default expression"],
                                                        [InMethod("_ = sizeof(%TYPE%);"), "the type of a sizeof expression"],
                                                        [InMethod("_ = (%TYPE%)o;"), "the type of a cast"],
                                                        [InMethod("_ = o as %TYPE%;"), "the type behind as"],
                                                        [InMethod("_ = stackalloc %TYPE%[1];"), "the element type of a stackalloc array creation"],
                                                        [InMethod("_ = new (%TYPE%, int)[1];"), "a tuple element of an array creation's type"],
                                                        [
                                                            InMethod("try\n        {\n        }\n        catch (%TYPE%)\n        {\n        }"),
                                                            "the type of a catch declaration without a name"
                                                        ],
                                                        ["class B : %TYPE%\n{\n}", "a base type"],
                                                        [
                                                            "class C\n{\n    void M<T>()\n        where T : %TYPE%\n    {\n    }\n}",
                                                            "a constraint's type"
                                                        ],
                                                        [
                                                            "[A(typeof(%TYPE%))]\nclass B\n{\n}",
                                                            "the type of a typeof expression in an attribute argument"
                                                        ]
                                                    ];

    /// <summary>
    /// The gaps of a <c>ref</c> type, each as the text in front of the gap, the text behind it, and a name
    /// </summary>
    private static readonly string[][] _gaps = [
                                                   ["ref", "int", "behind ref"],
                                                   ["ref", "readonly int", "between ref and readonly"],
                                                   ["ref readonly", "int", "behind readonly"]
                                               ];

    /// <summary>
    /// The comments and directives placed into a gap, each as the text that replaces the gap, the text that is reported, and a
    /// name
    /// </summary>
    private static readonly string[][] _trivia = [
                                                     [" /* c */ ", "/* c */", "block comment on one line"],
                                                     [" /* c */\n            ", "/* c */", "block comment at the end of the line"],
                                                     ["\n            /* c */\n            ", "/* c */", "block comment on a line of its own"],
                                                     [" // c\n            ", "// c", "line comment at the end of the line"],
                                                     ["\n            // c\n            ", "// c", "comment line"],
                                                     [
                                                         "\n#pragma warning disable CS0168\n            ",
                                                         "#pragma warning disable CS0168",
                                                         "pragma directive"
                                                     ],
                                                     [
                                                         "\n#if X\n            bogus\n#endif\n            ",
                                                         "#if X",
                                                         "conditional group with disabled text"
                                                     ],
                                                     ["\n#if X\n#endif\n            ", "#if X", "empty conditional group"]
                                                 ];

    /// <summary>
    /// The documentation comments placed into a gap, each as the text that replaces the gap and the text that is reported
    /// </summary>
    private static readonly string[][] _documentationComments = [
                                                                    [" /** c */ ", "/** c */"],
                                                                    [
                                                                        "\n            /// <summary>x</summary>\n            ",
                                                                        "/// <summary>x</summary>"
                                                                    ]
                                                                ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Every position of <see cref="_positions"/> with every gap of <see cref="_gaps"/> and every comment and directive of
    /// <see cref="_trivia"/>
    /// </summary>
    public static IEnumerable<object[]> GapTriviaCases
    {
        get
        {
            foreach (var position in _positions)
            {
                foreach (var gap in _gaps)
                {
                    foreach (var trivia in _trivia)
                    {
                        yield return [position[0], $"{gap[0]}{trivia[0]}{gap[1]}", trivia[1], $"{trivia[2]} {gap[2]} in {position[1]}"];
                    }
                }
            }
        }
    }

    /// <summary>
    /// Every position of <see cref="_positions"/> with every documentation comment of <see cref="_documentationComments"/> behind
    /// the <c>ref</c>, in every documentation mode
    /// </summary>
    public static IEnumerable<object[]> DocumentationCommentCases
    {
        get
        {
            foreach (var position in _positions)
            {
                foreach (var comment in _documentationComments)
                {
                    foreach (var mode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
                    {
                        yield return [position[0], $"ref{comment[0]}int", comment[1], mode];
                    }
                }
            }
        }
    }

    /// <summary>
    /// Every position of <see cref="_positions"/> in a build that defines the symbol of a conditional group behind the <c>ref</c>
    /// and in one that does not
    /// </summary>
    public static IEnumerable<object[]> ConditionalGroupCases
    {
        get
        {
            foreach (var position in _positions)
            {
                yield return [position[0], false];
                yield return [position[0], true];
            }
        }
    }

    /// <summary>
    /// Every position of <see cref="_positions"/>, each as its source text
    /// </summary>
    public static IEnumerable<object[]> PositionCases => _positions.Select(position => new object[] { position[0], position[1] });

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment, a directive, or disabled text inside a <c>ref</c> type that is no
    /// declaration's type — in a using alias, in a <c>typeof</c>, on one line, and in a type argument — is refused, the input is
    /// returned unchanged, and the first comment, which starts in line 1, column 15, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void SpecExampleTriviaInsideARefTypeThatIsNoDeclarationsTypeIsUnsupported()
    {
        const string input = """
                             using R = ref // c1
                                 int;

                             class C
                             {
                                 void M()
                                 {
                                     var a = typeof(ref readonly
                             #if X
                                         bogus
                             #endif
                                         int);
                                     var b = typeof(ref /* c2 */ int);
                                     N<ref // c3
                                         int>();
                                 }

                                 void N<T>()
                                 {
                                 }
                             }
                             """;

        AssertUnsupportedFor(RefTypeCommentReason, input, "// c1");
    }

    /// <summary>
    /// Verifies that every comment and every directive in each gap of a <c>ref</c> type that is no declaration's type refuses the
    /// input, in every position such a type parses in — on one line and across lines — and that it is reported
    /// </summary>
    /// <param name="source">The source text with the placeholder of the type</param>
    /// <param name="type">The text of the <c>ref</c> type</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DynamicData(nameof(GapTriviaCases))]
    public void EveryCommentAndDirectiveInAGapOfARefTypeIsUnsupportedInEveryPosition(string source, string type, string reported, string name)
    {
        AssertUnsupportedFor(RefTypeCommentReason, source.Replace(TypePlaceholder, type), reported);
    }

    /// <summary>
    /// Verifies that a documentation comment behind the <c>ref</c> of a <c>ref</c> type that is no declaration's type refuses the
    /// input in every position and every documentation mode, in which it is a structured documentation comment or an ordinary
    /// comment
    /// </summary>
    /// <param name="source">The source text with the placeholder of the type</param>
    /// <param name="type">The text of the <c>ref</c> type</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DynamicData(nameof(DocumentationCommentCases))]
    public void DocumentationCommentInARefTypeIsUnsupportedInEveryDocumentationMode(string source,
                                                                                    string type,
                                                                                    string reported,
                                                                                    DocumentationMode documentationMode)
    {
        AssertUnsupportedFor(RefTypeCommentReason,
                             source.Replace(TypePlaceholder, type),
                             reported,
                             parseOptions: CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a conditional group behind the <c>ref</c> of a <c>ref</c> type that is no declaration's type refuses the
    /// input in a build that defines its symbol and in one that does not
    /// </summary>
    /// <param name="source">The source text with the placeholder of the type</param>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DynamicData(nameof(ConditionalGroupCases))]
    public void ConditionalGroupInARefTypeIsUnsupportedInEveryBuild(string source, bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertUnsupportedFor(RefTypeCommentReason,
                             source.Replace(TypePlaceholder, "ref\n#if X\n#endif\n            int"),
                             "#if X",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies the other side of the trivia condition: a <c>ref</c> type that is no declaration's type, without a comment, a
    /// directive, or disabled text inside it, does not refuse the input in any position, on one line and wrapped behind its
    /// <c>ref</c>
    /// </summary>
    /// <param name="source">The source text with the placeholder of the type</param>
    /// <param name="name">The name of the position</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DynamicData(nameof(PositionCases))]
    public void RefTypeWithoutTriviaIsSupportedInEveryPosition(string source, string name)
    {
        AssertSupported(source.Replace(TypePlaceholder, "ref readonly int"));
        AssertSupported(source.Replace(TypePlaceholder, "ref\n            int"));
    }

    /// <summary>
    /// Verifies the other side of the gaps: a comment in front of the <c>ref</c> type's first token or behind its last token is not
    /// inside the type and does not refuse the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("        _ = typeof(/* c */ ref int);", DisplayName = "In front of the ref")]
    [DataRow("        _ = typeof(ref int /* c */);", DisplayName = "Behind the type")]
    [DataRow("        M<ref int /* c */>();", DisplayName = "Behind a type argument")]
    [DataRow("        // c\n        _ = typeof(ref int);", DisplayName = "Above the statement")]
    public void CommentInFrontOfOrBehindTheRefTypeIsSupported(string statement)
    {
        AssertSupported(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a <c>ref</c> type is checked wherever it stands and that a comment deeper inside it refuses the input as well:
    /// inside the type the <c>ref</c> type holds, a <c>ref</c> type nested in a type argument, and a <c>ref</c> type inside a
    /// lambda in a field's initializer
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M()\n    {\n        return typeof(ref List<int /* c */>);\n    }\n}", DisplayName = "Inside the type the ref type holds")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    object M()\n    {\n        return typeof(List<ref /* c */ int>);\n    }\n}", DisplayName = "Ref type nested in a type argument")]
    [DataRow("using System;\n\nclass C\n{\n    private Func<Type> _f = () => typeof(ref /* c */ int);\n}", DisplayName = "Inside a lambda in a field's initializer")]
    public void RefTypeIsCheckedWhereverItStands(string input)
    {
        AssertUnsupportedFor(RefTypeCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a <c>ref</c> type inside disabled text is not checked: where <c>X</c> is not defined, the statement is
    /// disabled text and the input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void RefTypeInDisabledTextIsNotChecked(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;
        var input = InMethod("#if X\n        _ = typeof(ref /* c */ int);\n#endif");

        if (defineX)
        {
            AssertUnsupportedFor(RefTypeCommentReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment behind the <c>ref</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public async Task FormatDocumentAsyncRefusesTheShape()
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
    /// Verifies that the node-level entry points refuse a target or a context that holds the method with the comment behind the
    /// <c>ref</c>, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public async Task NodeLevelEntryPointsRefuseATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var refused = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == "M");
                var beside = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == "N");

                var nodeResult = ReihitsuFormatter.FormatNode(refused, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(refused.ToFullString(), nodeResult.Output.ToFullString());
                AssertReportsComment(nodeResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     refused,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 beside,
                                                                                                 type,
                                                                                                 cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await contextResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(contextResult.Unsupported, text);

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     beside,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a <c>typeof</c>
    /// expression, a cast, and an invocation with a type argument built with a comment inside a <c>ref</c> type are refused, and
    /// the same nodes without the comment are not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        foreach (var expression in new[] { "typeof(ref /* c */ int)", "(ref /* c */ int)o", "M<ref /* c */ int>()" })
        {
            var node = SyntaxFactory.ParseExpression(expression);
            var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

            Assert.IsNotNull(unsupported, $"The node '{expression}' must be refused.");
            Assert.AreEqual(RefTypeCommentReason, unsupported.Reason);
            AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");

            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseExpression(expression.Replace(" /* c */", string.Empty))));
        }
    }

    /// <summary>
    /// Verifies that the <c>ref</c> type is the node the shape belongs to: a node-level input that holds the <c>ref</c> type holds
    /// the shape, and one that holds only the type behind its <c>ref</c> does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-024")]
    public void NodeThatHoldsOnlyAPartOfTheRefTypeDoesNotHoldTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine),
                                                  cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var refType = root.DescendantNodes().OfType<RefTypeSyntax>().Single();

            Assert.AreEqual(RefTypeCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(refType)?.Reason, "The ref type holds the shape.");
            Assert.AreEqual(RefTypeCommentReason,
                            ReihitsuFormatter.FindUnsupportedSyntax(refType.Parent)?.Reason,
                            "The typeof expression holds the shape.");
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(refType.Type), "The type behind the ref holds only a part of the shape.");
            Assert.IsNull(ReihitsuFormatter.FormatNode(refType.Type, cancellationToken: TestContext.CancellationToken).Unsupported);
        }
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the join behind the <c>ref</c> of a wrapped <c>ref</c> type carries no
    /// comment behind the line or above it into the type; the output, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using R = ref\n    int; // c\n\nclass C;", DisplayName = "Wrapped using alias, comment behind the line")]
    [DataRow("class C\n{\n    object M()\n    {\n        return typeof(ref\n            int); // c\n    }\n}", DisplayName = "Wrapped typeof, comment behind the line")]
    [DataRow("class C\n{\n    void M<T>()\n    {\n        M<ref readonly\n            int>(); // c\n    }\n}", DisplayName = "Wrapped type argument, comment behind the line")]
    [DataRow("class C\n{\n    object M()\n    {\n        // c\n        return typeof(ref\n            int);\n    }\n}", DisplayName = "Wrapped typeof, comment above")]
    public void OutputOfTheFormatterIsNotUnsupported(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var first = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine),
                                                                                      cancellationToken: TestContext.CancellationToken),
                                                           cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(first.Unsupported, $"The input must be formatted under {endingName} line endings: {first.Unsupported?.Reason}");

            var output = first.Output.ToString();
            var second = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(output, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(second.Unsupported, $"The formatted output must not be refused under {endingName} line endings:{endOfLine}{output}");
            Assert.AreEqual(output, second.Output.ToString(), $"The formatted output must be stable under {endingName} line endings.");
        }
    }

    /// <summary>
    /// Wraps a statement in a generic method of a class
    /// </summary>
    /// <param name="statement">The statement, indented by eight spaces after its first line</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M<T>(object o)\n    {{\n        {statement.TrimStart()}\n    }}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the reason of the shape and the span of the line comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(RefTypeCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "// c", 0, "the document's");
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

    #endregion // Methods
}
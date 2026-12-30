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
/// Tests for the gaps FMT-UNSUP-017 refuses for the joins of FMT-BREAK-076: in front of a nullable type's <c>?</c>, a pointer
/// type's <c>*</c>, and a type argument list's <c>&lt;</c> — each gap with its reason, every kind of trivia, directives in every
/// build, documentation comments in every documentation mode, the places next to the same tokens that are no such gap, the
/// shapes that keep another requirement's reason, every entry point, node-level inputs that hold only one token of a gap, and the
/// closure of the formatter's output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedTypePartCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A method <c>M</c> that holds a comment in front of the <c>&lt;</c> of a type argument list, beside a method <c>N</c> that
    /// holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                class C
                                                                {
                                                                    void M(int x)
                                                                    {
                                                                        Use(x, new List /* c */ <int>());
                                                                    }

                                                                    void N(){ }

                                                                    void Use(int value, object list)
                                                                    {
                                                                    }
                                                                }
                                                                """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Every gap that refuses a comment and a directive alike, as the text in front of the gap, the text behind it, the reason,
    /// and a name
    /// </summary>
    private static readonly string[][] _gaps = [
                                                   [
                                                       "        Use((int",
                                                       "?)o);",
                                                       NullableTypeQuestionMarkCommentReason,
                                                       "element type of a nullable type"
                                                   ],
                                                   [
                                                       "        Use(typeof(int",
                                                       "*));",
                                                       PointerTypeAsteriskCommentReason,
                                                       "element type of a pointer type"
                                                   ],
                                                   [
                                                       "        Use(new List",
                                                       "<int>());",
                                                       TypeArgumentListOpenBracketCommentReason,
                                                       "name of a generic type"
                                                   ],
                                                   [
                                                       "        Use(Array.Empty",
                                                       "<int>());",
                                                       TypeArgumentListOpenBracketCommentReason,
                                                       "name of a generic method"
                                                   ],
                                                   [
                                                       "        Use(typeof(Dictionary",
                                                       "<,>));",
                                                       TypeArgumentListOpenBracketCommentReason,
                                                       "name in front of omitted type arguments"
                                                   ]
                                               ];

    /// <summary>
    /// The comments placed into a gap, each as the text that replaces the gap, the text that is reported, and a name
    /// </summary>
    private static readonly string[][] _comments = [
                                                       [" /* c */ ", "/* c */", "block comment on one line"],
                                                       ["/* c */", "/* c */", "block comment without whitespace"],
                                                       [" // c\n            ", "// c", "line comment at the end of the line"],
                                                       ["\n            // c\n            ", "// c", "comment line"],
                                                       ["\n\n            // c\n            ", "// c", "comment line behind a blank line"],
                                                       [
                                                           " /* c\n               d */\n            ",
                                                           "/* c\n               d */",
                                                           "multi-line block comment"
                                                       ]
                                                   ];

    /// <summary>
    /// The directives placed into a gap, each as the text that replaces the gap, the text that is reported, and a name
    /// </summary>
    private static readonly string[][] _directives = [
                                                         [
                                                             "\n#pragma warning disable CS0168\n            ",
                                                             "#pragma warning disable CS0168",
                                                             "pragma directive"
                                                         ],
                                                         [
                                                             "\n            #region R\n            #endregion\n            ",
                                                             "#region R",
                                                             "region directives"
                                                         ],
                                                         [
                                                             "\n#if false\n            junk\n#endif\n            ",
                                                             "#if false",
                                                             "fully inactive group with disabled text"
                                                         ],
                                                         ["\n#nullable disable\n            ", "#nullable disable", "nullable directive"]
                                                     ];

    /// <summary>
    /// The documentation comments placed into a gap, each as the text that replaces the gap and the text that is reported
    /// </summary>
    private static readonly string[][] _documentationComments = [
                                                                    [" /** c */ ", "/** c */"],
                                                                    [" /// x\n            ", "/// x"],
                                                                    [
                                                                        "\n            /// <summary>x</summary>\n            ",
                                                                        "/// <summary>x</summary>"
                                                                    ]
                                                                ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Every gap of <see cref="_gaps"/> with every comment of <see cref="_comments"/> and every directive of
    /// <see cref="_directives"/>
    /// </summary>
    public static IEnumerable<object[]> GapTriviaCases
    {
        get
        {
            foreach (var gap in _gaps)
            {
                foreach (var trivia in _comments.Concat(_directives))
                {
                    yield return [gap[0], gap[1], gap[2], trivia[0], trivia[1], $"{trivia[2]} behind the {gap[3]}"];
                }
            }
        }
    }

    /// <summary>
    /// Every gap of <see cref="_gaps"/> with every documentation comment of <see cref="_documentationComments"/> in every
    /// documentation mode
    /// </summary>
    public static IEnumerable<object[]> DocumentationCommentCases
    {
        get
        {
            foreach (var gap in _gaps)
            {
                foreach (var comment in _documentationComments)
                {
                    foreach (var mode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
                    {
                        yield return [gap[0], gap[1], gap[2], comment[0], comment[1], mode];
                    }
                }
            }
        }
    }

    /// <summary>
    /// Every gap of <see cref="_gaps"/> in a build that defines the symbol of a conditional group in the gap and in one that does
    /// not
    /// </summary>
    public static IEnumerable<object[]> ConditionalGroupCases
    {
        get
        {
            foreach (var gap in _gaps)
            {
                yield return [gap[0], gap[1], gap[2], false];
                yield return [gap[0], gap[1], gap[2], true];
            }
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the specification example: the input is refused in every build and returned unchanged, and the first comment, which
    /// starts in line 8, column 22, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleEachPartOfATypeIsUnsupported()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 unsafe void M(object o)
                                 {
                                     var a = (int /* c1 */ ?)o;
                                     var b = sizeof(int /* c2 */ *);
                                     var c = new List /* c3 */ <int>();
                                     var d = Array.Empty // c4
                                         <int>();
                                     var e = typeof(Dictionary /* c5 */ <,>);
                                     var f = new List
                             #if DEBUG
                                         <int>();
                             #else
                                         <long>();
                             #endif
                                 }
                             }
                             """;

        AssertUnsupportedFor(NullableTypeQuestionMarkCommentReason, input, "/* c1 */");
        AssertUnsupportedFor(NullableTypeQuestionMarkCommentReason,
                             input,
                             "/* c1 */",
                             parseOptions: CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG"));

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(7, 21),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies the specification example of the other side: comments behind a <c>&lt;</c> and a <c>?</c> of a type and in front of a
    /// conditional expression's <c>?</c> do not refuse the input, which is unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentsNextToThePartsOfATypeAreSupported()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool b)
                                 {
                                     var a = new List</* c1 */ int>();
                                     var c = typeof(int? /* c2 */);
                                     var d = b /* c3 */ ? 1 : 2;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that every comment and every directive in each gap that refuses both refuses the input — on one line and across
    /// lines — and that the first of them is reported
    /// </summary>
    /// <param name="left">The text in front of the gap</param>
    /// <param name="right">The text behind the gap</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="gap">The text of the gap</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(GapTriviaCases))]
    public void EveryCommentAndDirectiveInEachGapIsUnsupported(string left, string right, string reason, string gap, string reported, string name)
    {
        AssertUnsupportedFor(reason, WrapInMethod($"{left}{gap}{right}"), reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in each gap refuses the input in every documentation mode, in which it is a
    /// structured documentation comment or an ordinary comment
    /// </summary>
    /// <param name="left">The text in front of the gap</param>
    /// <param name="right">The text behind the gap</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="gap">The text of the gap</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(DocumentationCommentCases))]
    public void DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode(string left,
                                                                                   string right,
                                                                                   string reason,
                                                                                   string gap,
                                                                                   string reported,
                                                                                   DocumentationMode documentationMode)
    {
        AssertUnsupportedFor(reason,
                             WrapInMethod($"{left}{gap}{right}"),
                             reported,
                             parseOptions: CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a conditional group in each gap refuses the input in a build that defines its symbol and in one that does
    /// not
    /// </summary>
    /// <param name="left">The text in front of the gap</param>
    /// <param name="right">The text behind the gap</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(ConditionalGroupCases))]
    public void ConditionalGroupInEachGapIsUnsupportedInEveryBuild(string left, string right, string reason, bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertUnsupportedFor(reason, WrapInMethod($"{left}\n#if X\n#endif\n            {right}"), "#if X", parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that a conditional group whose branches each hold the type argument list refuses the input in every build
    /// </summary>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void TypeArgumentListInBothBranchesOfAConditionalGroupIsUnsupportedInEveryBuild(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertUnsupportedFor(TypeArgumentListOpenBracketCommentReason,
                             WrapInMethod("        Use(new List\n#if X\n            <int>());\n#else\n            <long>());\n#endif"),
                             "#if X",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies the places inside a method, covered by no declaration's type, where a comment in front of the <c>?</c> of a
    /// nullable type or the <c>*</c> of a pointer type refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var r = default(int /* c */ ?);", NullableTypeQuestionMarkCommentReason, DisplayName = "Default")]
    [DataRow("        var r = o as int /* c */ ?;", NullableTypeQuestionMarkCommentReason, DisplayName = "As expression")]
    [DataRow("        var r = new int /* c */ ?[3];", NullableTypeQuestionMarkCommentReason, DisplayName = "Element type of an array creation")]
    [DataRow("        Use(new List<int /* c */ ?>());", NullableTypeQuestionMarkCommentReason, DisplayName = "Type argument")]
    [DataRow("        Use((int* /* c */ *)p);", PointerTypeAsteriskCommentReason, DisplayName = "Behind another pointer")]
    [DataRow("        Use(typeof(delegate*<int, void> /* c */ *));", PointerTypeAsteriskCommentReason, DisplayName = "Behind a function-pointer type")]
    [DataRow("        Func<object, object> f = v => (int /* c */ ?)v;", NullableTypeQuestionMarkCommentReason, DisplayName = "Lambda inside an initializer value")]
    public void CommentInsideANullableOrPointerTypeInAMethodIsUnsupported(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies the places inside a method, covered by no declaration's type, where a comment in front of the type argument
    /// list of a type or a generic name refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Use(new List<List /* c */ <int>>());", TypeArgumentListOpenBracketCommentReason, DisplayName = "Nested type argument list")]
    [DataRow("        Use(o is List /* c */ <int>);", TypeArgumentListOpenBracketCommentReason, DisplayName = "Type test")]
    [DataRow("        Use(o is List /* c */ <int> { Count: 1 });", TypeArgumentListOpenBracketCommentReason, DisplayName = "Recursive pattern")]
    [DataRow("        Use(o is System.Collections.Generic.List /* c */ <int>);", TypeArgumentListOpenBracketCommentReason, DisplayName = "Qualified name")]
    [DataRow("        Use(this.Get /* c */ <int>());", TypeArgumentListOpenBracketCommentReason, DisplayName = "Method of a member access")]
    [DataRow("        Get /* c */ <int>();", TypeArgumentListOpenBracketCommentReason, DisplayName = "Invoked method")]
    [DataRow("        Use($\"{Get /* c */ <int>()}\");", TypeArgumentListOpenBracketCommentReason, DisplayName = "Interpolation hole")]
    [DataRow("        try\n        {\n        }\n        catch (Failure /* c */ <int>)\n        {\n        }", TypeArgumentListOpenBracketCommentReason, DisplayName = "Catch declaration without a name")]
    [DataRow("        Func<object, object> f = v =>\n        {\n            return new List /* c */ <int>();\n        };", TypeArgumentListOpenBracketCommentReason, DisplayName = "Block of a lambda inside an initializer value")]
    public void CommentInFrontOfATypeArgumentListInAMethodIsUnsupported(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies the places of a type or a generic name outside a method body that no declaration's type covers
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class D : List /* c */ <int>;", TypeArgumentListOpenBracketCommentReason, DisplayName = "Base type")]
    [DataRow("class D<T>\n    where T : IEnumerable /* c */ <int>;", TypeArgumentListOpenBracketCommentReason, DisplayName = "Constraint")]
    [DataRow("[A /* c */ <int>]\nclass D;", TypeArgumentListOpenBracketCommentReason, DisplayName = "Name of an attribute")]
    [DataRow("using D = System.Collections.Generic.List /* c */ <int>;", TypeArgumentListOpenBracketCommentReason, DisplayName = "Using alias")]
    [DataRow("using D = int /* c */ ?;", NullableTypeQuestionMarkCommentReason, DisplayName = "Nullable type of a using alias")]
    [DataRow("using unsafe D = int /* c */ *;", PointerTypeAsteriskCommentReason, DisplayName = "Pointer type of a using alias")]
    [DataRow("using static System.Collections.Generic.List /* c */ <int>;", TypeArgumentListOpenBracketCommentReason, DisplayName = "Using static directive")]
    public void CommentInsideATypeOutsideAMethodIsUnsupported(string input, string reason)
    {
        AssertUnsupportedFor(reason, input, "/* c */");
    }

    /// <summary>
    /// Verifies the gaps inside a declaration's type: another requirement refuses the same comment or directive, and its reason stays
    /// </summary>
    /// <param name="member">The member that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-004")]
    [Requirement("FMT-UNSUP-010")]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("    int /* c */ ? Get()\n    {\n        return null;\n    }", DeclarationTypeCommentReason, "/* c */", DisplayName = "Return type of a method")]
    [DataRow("    List /* c */ <int> P { get; set; }", DeclarationTypeCommentReason, "/* c */", DisplayName = "Type of a property")]
    [DataRow("    void N(List /* c */ <int> a)\n    {\n    }", DeclarationTypeCommentReason, "/* c */", DisplayName = "Type of a parameter")]
    [DataRow("    unsafe void N(int /* c */ * a)\n    {\n    }", DeclarationTypeCommentReason, "/* c */", DisplayName = "Pointer type of a parameter")]
    [DataRow("    void I /* c */ <int>.N()\n    {\n    }", DeclarationTypeCommentReason, "/* c */", DisplayName = "Explicit interface specifier")]
    [DataRow("    private int /* c */ ? _a;", VariableDeclarationCommentReason, "/* c */", DisplayName = "Type of a field")]
    [DataRow("    void N()\n    {\n        int /* c */ ? n = null;\n    }", VariableDeclarationCommentReason, "/* c */", DisplayName = "Type of a local")]
    [DataRow("    private int\n#if X\n#endif\n        ? _p, _q;", FieldDeclarationDirectiveReason, "#if X", DisplayName = "Directive in the type of a field with several declarators")]
    public void CommentInsideADeclarationsTypeKeepsTheReasonOfThatRequirement(string member, string reason, string reported)
    {
        AssertUnsupportedFor(reason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies the comments next to the same tokens but outside the three gaps: none refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Use(new List</* c */ int>());", DisplayName = "Behind the opening angle bracket")]
    [DataRow("        Use(typeof(int? /* c */));", DisplayName = "Behind the question mark")]
    [DataRow("        Use(typeof(int* /* c */));", DisplayName = "Behind the asterisk")]
    [DataRow("        Use(o is int /* c */ ? 1 : 2);", DisplayName = "In front of the question mark of a conditional expression behind a type test")]
    [DataRow("        Use(i /* c */ * i);", DisplayName = "In front of a multiplication")]
    [DataRow("        Use(typeof(delegate /* c */ *<int, void>));", DisplayName = "In front of the asterisk of a function-pointer type")]
    [DataRow("        Use(typeof(delegate* /* c */ <int, void>));", DisplayName = "In front of the parameter list of a function-pointer type")]
    [DataRow("        void N /* c */ <T>()\n        {\n        }", DisplayName = "In front of a type parameter list")]
    public void CommentOutsideTheThreeGapsIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment in front of the <c>&lt;</c> of a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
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
    /// Verifies that the node-level entry points refuse a target or a context that holds the statement with the comment in front
    /// of the <c>&lt;</c>, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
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
                var statement = root.DescendantNodes().OfType<ExpressionStatementSyntax>().Single();

                var nodeResult = ReihitsuFormatter.FormatNode(statement, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(statement.ToFullString(), nodeResult.Output.ToFullString());
                AssertReportsComment(nodeResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     statement,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 FindMethod(root, "N"),
                                                                                                 type,
                                                                                                 cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await contextResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(contextResult.Unsupported, text);

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     FindMethod(root, "N"),
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that a node-level input holds a gap only when it holds both tokens around it: the element type of a nullable and of a
    /// pointer type and a type argument list alone do not hold the shape, while the types and the generic name do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(WrapInMethod("        Use(typeof(int /* c1 */ ?));\n        Use(typeof(long /* c2 */ *));\n        Use(new List /* c3 */ <int>());"),
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var nullable = root.DescendantNodes().OfType<NullableTypeSyntax>().Single();
            var pointer = root.DescendantNodes()
                              .OfType<PointerTypeSyntax>()
                              .First(type => type.ToString().StartsWith("long", StringComparison.Ordinal));
            var name = root.DescendantNodes().OfType<GenericNameSyntax>().Single();

            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(nullable.ElementType));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(pointer.ElementType));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(name.TypeArgumentList));
            Assert.IsNull(ReihitsuFormatter.FormatNode(name.TypeArgumentList, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(NullableTypeQuestionMarkCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(nullable)?.Reason);
            Assert.AreEqual(PointerTypeAsteriskCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(pointer)?.Reason);
            Assert.AreEqual(TypeArgumentListOpenBracketCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(name)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: with a comment in
    /// front of the <c>&lt;</c> it is refused, and without the comment it is not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var node = SyntaxFactory.ParseStatement("return Array.Empty /* c */ <int>();");

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(TypeArgumentListOpenBracketCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseStatement("return Array.Empty<int>();")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the output of each join next to a comment, formatted again, is neither
    /// refused nor changed
    /// </summary>
    /// <param name="statement">The statement whose gap is joined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Use((int\n            ? /* c */)o); // d", DisplayName = "Nullable type")]
    [DataRow("        Use(typeof(int\n            * /* c */)); // d", DisplayName = "Pointer type")]
    [DataRow("        Use(new List\n            <int /* c */>()); // d", DisplayName = "Type argument list")]
    [DataRow("        Use(new List\n            </** c */ int>()); // d", DisplayName = "Documentation comment behind the opening angle bracket")]
    public void OutputOfTheJoinsIsNotUnsupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    unsafe void M(object o, int i, int** p)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the using directives its members use and a helper method
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nclass C\n{{\n{members}\n\n    static void Use(params object[] values)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the type argument list's reason and the span of <c>/* c */</c> in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(TypeArgumentListOpenBracketCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "/* c */", 0, "the document's");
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
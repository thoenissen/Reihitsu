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
/// Tests for the gaps FMT-UNSUP-017 refuses for the joins of FMT-BREAK-041 and FMT-BREAK-048 to FMT-BREAK-054: the <c>in</c> of a
/// <c>foreach</c> statement, <c>stackalloc</c>, a query clause's keyword, a relational pattern, a prefix and a postfix operator, a
/// statement's <c>;</c>, the <c>;</c> of an expression body, a name's separator, and an array rank specifier — each gap with its
/// reason, every kind of trivia, directives in every build, documentation comments in every documentation mode, the places next to
/// the same tokens that are no such gap, the shapes that keep FMT-UNSUP-004's reason, every entry point, node-level inputs that hold
/// only one token of a gap, and the closure of the formatter's output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedUnownedGapCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A method <c>M</c> that holds a comment in front of the <c>;</c> of a statement, beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                class C
                                                                {
                                                                    void M(int x)
                                                                    {
                                                                        Use(x) /* c */;
                                                                    }

                                                                    void N(){ }

                                                                    void Use(int value)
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
                                                   ["        Span<int> s = stackalloc", "int[3];", StackallocCommentReason, "stackalloc"],
                                                   [
                                                       "        foreach (var x",
                                                       "in xs)\n        {\n        }",
                                                       ForEachInCommentReason,
                                                       "loop variable of a foreach statement"
                                                   ],
                                                   [
                                                       "        var q = from y in xs where",
                                                       "y > 0 select y;",
                                                       QueryKeywordCommentReason,
                                                       "where of a query clause"
                                                   ],
                                                   [
                                                       "        var k = o is >",
                                                       "1;",
                                                       RelationalPatternCommentReason,
                                                       "operator of a relational pattern"
                                                   ],
                                                   ["        var n = -", "i;", PrefixOperatorCommentReason, "prefix operator"],
                                                   ["        i", "++;", PostfixOperatorCommentReason, "operand of a postfix operator"],
                                                   ["        Use(typeof(System.", "String));", NameSeparatorCommentReason, "dot of a qualified name"],
                                                   [
                                                       "        Use(new int",
                                                       "[3]);",
                                                       ArrayRankSpecifierCommentReason,
                                                       "element type of an array creation"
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

    /// <summary>
    /// The statements whose <c>;</c> a comment in front of refuses, each as the text in front of the gap, the text behind it, and
    /// a name
    /// </summary>
    public static IEnumerable<object[]> StatementSemicolonCases
    {
        get
        {
            yield return ["        return i", ";", "Return statement with an expression"];
            yield return ["        return", ";", "Return statement without an expression"];
            yield return ["        throw new Exception()", ";", "Throw statement"];
            yield return ["        Use(i)", ";", "Expression statement"];
            yield return ["        i = 1", ";", "Assignment statement"];
            yield return ["        await Task.Delay(1)", ";", "Await statement"];
            yield return ["        while (b)\n        {\n            break", ";\n        }", "Break statement"];
            yield return ["        while (b)\n        {\n            continue", ";\n        }", "Continue statement"];
            yield return ["        goto L", ";\n        L:\n        Use(i);", "Goto statement"];
            yield return ["        do\n        {\n        }\n        while (b)", ";", "Do statement"];
            yield return ["        Use(new[] { 1 })", ";", "Expression statement that ends with a brace"];
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the specification example: a gap of each new join is refused, the input is returned unchanged, and the first
    /// comment, which starts in line 4, column 19, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleAGapOfEachNewJoinIsUnsupported()
    {
        const string input = """
                             using System;
                             using System.Linq;

                             class C : System. // c1
                                 IDisposable
                             {
                                 public void Dispose()
                                 {
                                 }

                                 int M(int[] xs, object o, int i)
                                 {
                                     foreach (var x /* c2 */ in xs)
                                     {
                                     }

                                     var q = from y in xs
                                             where /* c3 */ y > 0
                                             select y;
                                     var k = o is > /* c4 */ 1;
                                     var n = - /* c5 */ i;
                                     i /* c6 */ ++;
                                     var a = new int /* c7 */ [3];
                                     Span<int> s = stackalloc /* c8 */ int[3];

                                     return n /* c9 */;
                                 }
                             }
                             """;

        AssertUnsupportedFor(NameSeparatorCommentReason, input, "// c1");

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(3, 18),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies each comment of the specification example alone: each refuses the input with the reason of its gap
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        foreach (var x /* c */ in xs)\n        {\n        }", ForEachInCommentReason, DisplayName = "In front of the in of a foreach statement")]
    [DataRow("        var q = from y in xs\n                where /* c */ y > 0\n                select y;", QueryKeywordCommentReason, DisplayName = "Behind the keyword of a where clause")]
    [DataRow("        var k = o is > /* c */ 1;", RelationalPatternCommentReason, DisplayName = "Behind the operator of a relational pattern")]
    [DataRow("        var n = - /* c */ i;", PrefixOperatorCommentReason, DisplayName = "Behind a prefix operator")]
    [DataRow("        i /* c */ ++;", PostfixOperatorCommentReason, DisplayName = "In front of a postfix operator")]
    [DataRow("        var a = new int /* c */ [3];", ArrayRankSpecifierCommentReason, DisplayName = "In front of a rank specifier inside a local's value")]
    [DataRow("        Span<int> s = stackalloc /* c */ int[3];", StackallocCommentReason, DisplayName = "Behind stackalloc")]
    [DataRow("        return i /* c */;", StatementSemicolonCommentReason, DisplayName = "In front of the semicolon of a return statement")]
    public void EachCommentOfTheSpecExampleAloneIsUnsupported(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies the examples of the table for the keywords of a query: each refuses the input with the reason of its gap
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var r = from x /* c */ in xs select x;", QueryKeywordCommentReason, "/* c */", DisplayName = "In front of the in of a from clause")]
    [DataRow("        var r = from x in xs where // c\n            x > 0 select x;", QueryKeywordCommentReason, "// c", DisplayName = "Line comment behind where")]
    [DataRow("        var r = from x in xs join z in xs on x /* c */ equals z select x;", QueryKeywordCommentReason, "/* c */", DisplayName = "In front of equals")]
    [DataRow("        var r = from x in xs let /* c */ y = x select y;", QueryKeywordCommentReason, "/* c */", DisplayName = "Behind let")]
    [DataRow("        var r = from x in xs orderby x /* c */ descending select x;", QueryKeywordCommentReason, "/* c */", DisplayName = "In front of descending")]
    [DataRow("        var r = from x in xs select x into /* c */ z select z;", QueryKeywordCommentReason, "/* c */", DisplayName = "Behind the into of a query continuation")]
    public void TableExamplesOfAQueryAreUnsupported(string statement, string reason, string reported)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), reported);
    }

    /// <summary>
    /// Verifies the examples of the table for the operator of a relational pattern, a prefix operator, and a postfix
    /// operator: each refuses the input with the reason of its gap
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var w = i switch\n                {\n                    < // c\n                        0 => -1,\n                    _ => 1,\n                };", RelationalPatternCommentReason, "// c", DisplayName = "Line comment behind the operator of a relational pattern in a switch arm")]
    [DataRow("        var t = ! // c\n            b;", PrefixOperatorCommentReason, "// c", DisplayName = "Line comment behind a logical negation")]
    [DataRow("        var v = xs[^ /* c */ 1];", PrefixOperatorCommentReason, "/* c */", DisplayName = "Behind an index from end")]
    [DataRow("        i // c\n            --;", PostfixOperatorCommentReason, "// c", DisplayName = "Line comment in front of a postfix decrement")]
    public void TableExamplesOfAnOperatorAreUnsupported(string statement, string reason, string reported)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), reported);
    }

    /// <summary>
    /// Verifies the examples of the table for <c>stackalloc</c>, an array rank specifier, an alias qualifier, and the
    /// <c>in</c> of a <c>foreach</c> statement: each refuses the input with the reason of its gap
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Span<int> s = stackalloc // c\n            [] { 1 };", StackallocCommentReason, "// c", DisplayName = "Line comment behind an implicitly typed stackalloc")]
    [DataRow("        foreach (var (p, q) // c\n            in ps)\n        {\n        }", ForEachInCommentReason, "// c", DisplayName = "Line comment behind a deconstruction in a foreach statement")]
    [DataRow("        Use(typeof(int[] // c\n            []));", ArrayRankSpecifierCommentReason, "// c", DisplayName = "Line comment in front of a second rank specifier")]
    [DataRow("        Use(default(global:: /* c */ System.Int32));", NameSeparatorCommentReason, "/* c */", DisplayName = "Behind an alias qualifier")]
    public void TableExamplesOfATypeOrAForeachStatementAreUnsupported(string statement, string reason, string reported)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), reported);
    }

    /// <summary>
    /// Verifies the operators of an unsafe context the table names: a comment behind the address-of <c>&amp;</c> and behind the
    /// indirection <c>*</c> refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        int* q = & /* c */ i;", DisplayName = "Address-of")]
    [DataRow("        var v = * /* c */ p;", DisplayName = "Indirection")]
    public void CommentBehindAnUnsafePrefixOperatorIsUnsupported(string statement)
    {
        AssertUnsupportedFor(PrefixOperatorCommentReason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies the name gaps of the table outside a method: a using directive, a base type, and an explicit interface specifier
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("using System. /* c */ Text;\n\nclass C\n{\n}", "/* c */", DisplayName = "Behind the dot of a using directive's name")]
    [DataRow("class D : System // c\n    .IDisposable\n{\n    public void Dispose()\n    {\n    }\n}", "// c", DisplayName = "In front of the dot of a base type")]
    [DataRow("class D : System.IDisposable\n{\n    void System.IDisposable. /* c */ Dispose()\n    {\n    }\n}", "/* c */", DisplayName = "Behind the dot that ends an explicit interface specifier")]
    [DataRow("namespace A. /* c */ B\n{\n}", "/* c */", DisplayName = "Behind the dot of a namespace's name")]
    public void NameGapsOutsideAMethodAreUnsupported(string input, string reported)
    {
        AssertUnsupportedFor(NameSeparatorCommentReason, input, reported);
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
    /// Verifies the specification example: a directive and disabled text between the parts of a using alias's name refuse the
    /// input in every build, and <c>#if NET</c>, which starts in line 2, column 1, is reported
    /// </summary>
    /// <param name="defineNet">Whether the build defines <c>NET</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "NET not defined")]
    [DataRow(true, DisplayName = "NET defined")]
    public void SpecExampleDirectiveBetweenThePartsOfANameIsUnsupportedInEveryBuild(bool defineNet)
    {
        const string input = """
                             using X = System.
                             #if NET
                                 Text;
                             #else
                                 IO;
                             #endif

                             class C
                             {
                             }
                             """;
        var parseOptions = defineNet ? CSharpParseOptions.Default.WithPreprocessorSymbols("NET") : CSharpParseOptions.Default;

        AssertUnsupportedFor(NameSeparatorCommentReason, input, "#if NET", parseOptions: parseOptions);

        var tree = CSharpSyntaxTree.ParseText(input, parseOptions, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(1, 0),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies that every comment in front of the <c>;</c> of every kind of statement refuses the input
    /// </summary>
    /// <param name="left">The text in front of the gap</param>
    /// <param name="right">The text behind the gap, which starts with the <c>;</c></param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(StatementSemicolonCases))]
    public void CommentInFrontOfTheSemicolonOfEveryStatementIsUnsupported(string left, string right, string name)
    {
        foreach (var comment in _comments)
        {
            AssertUnsupportedFor(StatementSemicolonCommentReason, WrapInMethod($"{left}{comment[0]}{right}"), comment[1]);
        }
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a statement's <c>;</c> refuses the input in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentInFrontOfTheSemicolonOfAStatementIsUnsupported(DocumentationMode documentationMode)
    {
        var parseOptions = CSharpParseOptions.Default.WithDocumentationMode(documentationMode);

        foreach (var comment in _documentationComments)
        {
            AssertUnsupportedFor(StatementSemicolonCommentReason,
                                 WrapInMethod($"        Use(i){comment[0]};"),
                                 comment[1],
                                 parseOptions: parseOptions);
        }
    }

    /// <summary>
    /// Verifies that only a comment in front of a statement's <c>;</c> is refused: a directive and disabled text there do not
    /// refuse the input, in every build
    /// </summary>
    /// <param name="statement">The statement with the directive in front of its <c>;</c></param>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Use(i)\n#pragma warning disable CS0168\n            ;", false, DisplayName = "Pragma directive")]
    [DataRow("        Use(i)\n#if X\n#endif\n            ;", false, DisplayName = "Empty conditional group, X not defined")]
    [DataRow("        Use(i)\n#if X\n#endif\n            ;", true, DisplayName = "Empty conditional group, X defined")]
    [DataRow("        return i\n#if X\n            + 1\n#endif\n            ;", false, DisplayName = "Conditional group with disabled text, X not defined")]
    [DataRow("        return i\n#if X\n            + 1\n#endif\n            ;", true, DisplayName = "Conditional group with disabled text, X defined")]
    public void DirectiveInFrontOfTheSemicolonOfAStatementIsSupported(string statement, bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertSupported(WrapInMethod(statement), parseOptions);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the <c>;</c> of a method's expression body is refused, and the
    /// comment, which starts in line 3, column 18, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentInFrontOfTheSemicolonOfAnExpressionBodyIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 int M() => 1 /* c */;
                             }
                             """;

        AssertUnsupportedFor(ExpressionBodySemicolonCommentReason, input, "/* c */");

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(2, 17),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies every member whose expression body the formatter converts into a block: a comment in front of its <c>;</c>,
    /// on one line and on a line of its own, refuses the input, and two comments report the first
    /// </summary>
    /// <param name="member">The member that holds the comment</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    int M() => 1 /* c */;", "/* c */", DisplayName = "Method")]
    [DataRow("    int M() => 1 /* a */ /* b */;", "/* a */", DisplayName = "Method with two comments")]
    [DataRow("    void M() => Use(1)\n        // c\n        ;", "// c", DisplayName = "Method with a comment line")]
    [DataRow("    C() => Use(1) /* c */;", "/* c */", DisplayName = "Constructor")]
    [DataRow("    ~C() => Use(1) // c\n        ;", "// c", DisplayName = "Finalizer")]
    [DataRow("    public static C operator -(C c) => c /* c */;", "/* c */", DisplayName = "Operator")]
    [DataRow("    public static implicit operator int(C c) => 0 /* c */;", "/* c */", DisplayName = "Conversion operator")]
    public void CommentInFrontOfTheSemicolonOfAConvertedExpressionBodyIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(ExpressionBodySemicolonCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of the <c>;</c> of a method's expression body refuses the input in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentInFrontOfTheSemicolonOfAnExpressionBodyIsUnsupported(DocumentationMode documentationMode)
    {
        var parseOptions = CSharpParseOptions.Default.WithDocumentationMode(documentationMode);

        foreach (var comment in _documentationComments)
        {
            AssertUnsupportedFor(ExpressionBodySemicolonCommentReason,
                                 WrapInClass($"    int M() => 1{comment[0]};"),
                                 comment[1],
                                 parseOptions: parseOptions);
        }
    }

    /// <summary>
    /// Verifies that a local function's <c>;</c> is a statement's: a comment in front of it is refused with the statement's
    /// reason
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void CommentInFrontOfTheSemicolonOfALocalFunctionGivesTheStatementsReason()
    {
        AssertUnsupportedFor(StatementSemicolonCommentReason, WrapInMethod("        int L() => 1 /* c */;\n\n        Use(L());"), "/* c */");
    }

    /// <summary>
    /// Verifies the specification example of the other side: a conditional group that closes in front of the <c>;</c> of a
    /// method's expression body travels into the created statement, the <c>;</c> of a method without a body and of a property's
    /// expression body keeps its line below the group, and a comment behind a declaration's <c>;</c> does not refuse the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-STRUCT-007")]
    [Requirement("FMT-BREAK-009")]
    public void SpecExampleADirectiveInFrontOfTheSemicolonIsSupported()
    {
        const string input = """
                             abstract class C
                             {
                                 int Get() => 42
                             #if DEBUG
                                     + 1
                             #endif
                                     ;

                                 public abstract void M()
                             #if DEBUG
                                     ;
                             #else
                                     ;
                             #endif

                                 int P => 42
                             #if DEBUG
                                     + 1
                             #endif
                                     ;

                                 public abstract void N(); // c
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int Get()
                                    {
                                        return 42
                                #if DEBUG
                                        + 1
                                #endif
                                            ;
                                    }

                                    public abstract void M()
                                #if DEBUG
                                        ;
                                #else
                                        ;
                                #endif

                                    int P => 42
                                #if DEBUG
                                        + 1
                                #endif
                                        ;

                                    public abstract void N(); // c
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive in front of the <c>;</c> of every converted expression body does not refuse the input
    /// </summary>
    /// <param name="member">The member that holds the directive</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    int M() => 1\n#pragma warning disable CS0168\n        ;", DisplayName = "Pragma directive in a method")]
    [DataRow("    C() => Use(1)\n#if DEBUG\n#endif\n        ;", DisplayName = "Conditional group in a constructor")]
    [DataRow("    public static C operator -(C c) => c\n#if DEBUG\n#endif\n        ;", DisplayName = "Conditional group in an operator")]
    public void DirectiveInFrontOfTheSemicolonOfAConvertedExpressionBodyIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the specification example of the other side: comments next to the new gaps but outside them do not refuse the
    /// input, and the input is formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentsOutsideTheNewGapsAreSupported()
    {
        const string input = """
                             using System;
                             using System.Linq;

                             class C : IDisposable // c1
                             {
                                 public void Dispose()
                                 {
                                 }

                                 int M(int[] xs, object o, int i)
                                 {
                                     // c2
                                     foreach (var x in xs) // c3
                                     {
                                     }

                                     var q = from y in xs
                                             where y > 0 // c4
                                             orderby y, /* c5 */ -y
                                             select y;
                                     var k = o is > 1 /* c6 */ and < 9;
                                     var n = -(/* c7 */ i);

                                     i++; // c8

                                     var a = new int[/* c9 */ 3];

                                     return n; // c10
                                 }
                             }
                             """;

        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the places the specification names next to the new gaps but outside them in a query: none refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var r = from x in xs where x > 0 /* c */ select x;", DisplayName = "Between two query clauses")]
    [DataRow("        var r = from x in xs select x /* c */ into z select z;", DisplayName = "In front of the into of a query continuation")]
    [DataRow("        var r = from x in xs orderby x, /* c */ -x select x;", DisplayName = "Behind an ordering's comma")]
    [DataRow("        var r = from x in xs orderby x /* c */, -x select x;", DisplayName = "In front of an ordering's comma")]
    public void CommentOutsideTheNewGapsOfAQueryIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies the places the specification names next to the new gaps but outside them inside an operand and a rank
    /// specifier: none refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var v = -(/* c */ i);", DisplayName = "Inside an operand behind its first token")]
    [DataRow("        Use(new int[/* c */ 3]);", DisplayName = "Inside a rank specifier")]
    [DataRow("        Use(new int[2, /* c */ 3]);", DisplayName = "Inside a rank specifier behind its comma")]
    public void CommentOutsideTheNewGapsOfAnExpressionIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies the places the specification names next to the new gaps but outside them above, behind, and in front of a
    /// semicolon of a statement: none refuses the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        i++; // c", DisplayName = "Behind a postfix operator")]
    [DataRow("        /* c */ ;", DisplayName = "In front of an empty statement's semicolon")]
    [DataRow("        for (; i < 3 /* c */; i++)\n        {\n        }", DisplayName = "In front of a semicolon of a for header")]
    [DataRow("        return; // c", DisplayName = "Behind a statement's semicolon")]
    [DataRow("        // c\n        Use(i);", DisplayName = "Above a statement")]
    public void CommentOutsideTheNewGapsOfAStatementIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies the shapes FMT-UNSUP-004 refuses as well: a comment in a gap of a local declaration that FMT-BREAK-051,
    /// FMT-BREAK-052, or FMT-BREAK-054 joins gives FMT-UNSUP-004's reason, while one inside the local's value gives this
    /// requirement's
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-004")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        int x = 1 /* c */;", VariableDeclarationCommentReason, DisplayName = "In front of a local declaration's semicolon")]
    [DataRow("        System. /* c */ String s = \"\";", VariableDeclarationCommentReason, DisplayName = "Behind a dot of a local's type")]
    [DataRow("        int /* c */ [] l = [];", VariableDeclarationCommentReason, DisplayName = "In front of a rank specifier of a local's type")]
    [DataRow("        var a = new int /* c */ [3];", ArrayRankSpecifierCommentReason, DisplayName = "In front of a rank specifier inside a local's value")]
    [DataRow("        var n = - /* c */ i;", PrefixOperatorCommentReason, DisplayName = "Behind a prefix operator inside a local's value")]
    public void GapOfALocalDeclarationGivesTheReasonOfFmtUnsup004(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies the tokens next to the new gaps that belong to other requirements: a comment behind a binary operator spelled
    /// like a prefix operator gives FMT-UNSUP-011's reason, and one behind the dot of a member access gives FMT-UNSUP-016's
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    /// <param name="reason">The reason that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var d = i - /* c */ i;", BinaryOperatorCommentReason, DisplayName = "Behind a binary minus")]
    [DataRow("        var d = i < /* c */ 1;", BinaryOperatorCommentReason, DisplayName = "Behind a binary less-than")]
    [DataRow("        var d = xs. /* c */ Length;", LinkDotNameCommentReason, DisplayName = "Behind the dot of a member access")]
    public void CommentNextToATokenOfAnotherRequirementGivesThatReason(string statement, string reason)
    {
        AssertUnsupportedFor(reason, WrapInMethod(statement), "/* c */");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment in front of a statement's <c>;</c>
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
    /// of its <c>;</c>, and format the method beside it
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
    /// Verifies that a node-level input holds a gap only when it holds both tokens around it: the operand of a prefix expression,
    /// the expression of a statement whose <c>;</c> a comment stands in front of, and the right part of a qualified name do not
    /// hold the shape, while the prefix expression, the statement, and the qualified name do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    void M(int i)\n    {\n        var n = - /* c1 */ i;\n        Use(n) /* c2 */;\n        Use(typeof(System. /* c3 */ String));\n    }\n\n    void Use(object value)\n    {\n    }\n}",
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var prefix = root.DescendantNodes().OfType<PrefixUnaryExpressionSyntax>().Single();
            var statement = root.DescendantNodes().OfType<ExpressionStatementSyntax>().First();
            var name = root.DescendantNodes().OfType<QualifiedNameSyntax>().Single();

            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(prefix.Operand));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(statement.Expression));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(name.Right));
            Assert.IsNull(ReihitsuFormatter.FormatNode(prefix.Operand, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(PrefixOperatorCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(prefix)?.Reason);
            Assert.AreEqual(StatementSemicolonCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(statement)?.Reason);
            Assert.AreEqual(NameSeparatorCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(name)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a statement built
    /// with a comment in front of its <c>;</c> is refused, and the same statement without the comment is not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var node = SyntaxFactory.ParseStatement("return 1 /* c */;");

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(StatementSemicolonCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseStatement("return 1;")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the output of every new join, formatted again, is neither refused nor
    /// changed, also next to comments outside the gaps
    /// </summary>
    /// <param name="statement">The statement whose gap is joined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        foreach (var x\n            in xs) // c\n        {\n        }", DisplayName = "In of a foreach statement, comment behind the header")]
    [DataRow("        Span<int> s = stackalloc\n            int[3]; // c", DisplayName = "Stackalloc")]
    [DataRow("        var q = from y in xs\n                where\n                    y > 0 // c\n                select y;", DisplayName = "Keyword of a where clause, comment behind the clause")]
    [DataRow("        var k = o is >\n            1; // c", DisplayName = "Relational pattern")]
    [DataRow("        var n = -\n            i; // c", DisplayName = "Prefix operator")]
    [DataRow("        i\n            ++; // c", DisplayName = "Postfix operator")]
    [DataRow("        Use(i)\n            ; // c", DisplayName = "Statement's semicolon, comment behind it")]
    [DataRow("        Use(typeof(System.\n            String)); // c", DisplayName = "Name")]
    [DataRow("        Use(new int\n            [3]); // c", DisplayName = "Rank specifier")]
    public void OutputOfTheNewJoinsIsNotUnsupported(string statement)
    {
        AssertFormattedOutputIsNotRefused(WrapInMethod(statement));
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    async unsafe void M(int[] xs, object o, int i, bool b, (int, int)[] ps, int* p)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings its members use and a helper method
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Linq;\nusing System.Threading.Tasks;\n\nclass C\n{{\n{members}\n\n    static void Use(params object[] values)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the statement's <c>;</c> reason and the span of <c>/* c */</c> in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(StatementSemicolonCommentReason, unsupported.Reason);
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

    /// <summary>
    /// Formats the input, then formats its output again, under LF and CRLF line endings, and verifies that neither pass refuses its
    /// input and that the second pass changes nothing
    /// </summary>
    /// <param name="input">The source text</param>
    private void AssertFormattedOutputIsNotRefused(string input)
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

    #endregion // Methods
}
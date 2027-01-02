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
/// Tests for the gaps FMT-UNSUP-017 refuses for the joins of FMT-BREAK-009 and FMT-BREAK-070 to FMT-BREAK-072: the <c>;</c> of a
/// declaration or a directive, the keywords of a <c>yield</c> or a <c>goto</c> statement, a <c>goto</c>'s label or value, the
/// keywords of a directive's head, a directive's name, a range's <c>..</c>, and the <c>..</c> of a spread element or a slice
/// pattern — each gap with its reason, every kind of trivia, directives in every build, documentation comments in every
/// documentation mode, the places next to the same tokens that are no such gap, the shapes that keep FMT-UNSUP-004's reason,
/// every entry point, node-level inputs that hold only one token of a gap, and the closure of the formatter's output, each under
/// LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedTokenAloneGapCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A method <c>M</c> that holds a comment in front of the <c>..</c> of a range, beside a method <c>N</c> that holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                class C
                                                                {
                                                                    void M(int a)
                                                                    {
                                                                        var r = a /* c */ ..2;
                                                                    }

                                                                    void N(){ }
                                                                }
                                                                """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Every gap inside a method that refuses a comment and a directive alike, as the text in front of the gap, the text behind
    /// it, the reason, and a name
    /// </summary>
    private static readonly string[][] _statementGaps = [
                                                            [
                                                                "        yield",
                                                                "return 1;",
                                                                StatementHeadKeywordCommentReason,
                                                                "yield of a yield return statement"
                                                            ],
                                                            [
                                                                "        yield",
                                                                "break;",
                                                                StatementHeadKeywordCommentReason,
                                                                "yield of a yield break statement"
                                                            ],
                                                            [
                                                                "        switch (x)\n        {\n            case 1:\n                goto",
                                                                "case 2;\n            case 2:\n                break;\n        }",
                                                                StatementHeadKeywordCommentReason,
                                                                "goto of a goto case statement"
                                                            ],
                                                            [
                                                                "        switch (x)\n        {\n            case 1:\n                goto",
                                                                "default;\n            default:\n                break;\n        }",
                                                                StatementHeadKeywordCommentReason,
                                                                "goto of a goto default statement"
                                                            ],
                                                            [
                                                                "        goto",
                                                                "L;\n    L:\n        yield break;",
                                                                GotoTargetCommentReason,
                                                                "goto of a goto statement with a label"
                                                            ],
                                                            [
                                                                "        switch (x)\n        {\n            case 1:\n                goto case",
                                                                "2;\n            case 2:\n                break;\n        }",
                                                                GotoTargetCommentReason,
                                                                "case of a goto case statement"
                                                            ],
                                                            ["        var r = 1", "..2;", RangeOperatorCommentReason, "left operand of a range"],
                                                            ["        var r = 1..", "2;", RangeOperatorCommentReason, "operator of a range"],
                                                            [
                                                                "        var r = ..",
                                                                "^1;",
                                                                RangeOperatorCommentReason,
                                                                "operator of a range without a left operand"
                                                            ],
                                                            [
                                                                "        var r = 1",
                                                                "..;",
                                                                RangeOperatorCommentReason,
                                                                "left operand of a range without a right operand"
                                                            ],
                                                            [
                                                                "        var t = xs[i",
                                                                "..j];",
                                                                RangeOperatorCommentReason,
                                                                "left operand of a range in an element access"
                                                            ],
                                                            [
                                                                "        int[] g = [..",
                                                                "xs];",
                                                                SpreadOrSliceCommentReason,
                                                                "operator of a spread element"
                                                            ],
                                                            [
                                                                "        var h = o is [1, ..",
                                                                "var rest];",
                                                                SpreadOrSliceCommentReason,
                                                                "operator of a slice pattern"
                                                            ]
                                                        ];

    /// <summary>
    /// Every gap of a directive that refuses a comment and a directive alike, as the text in front of the gap, the text behind it,
    /// the reason, and a name
    /// </summary>
    private static readonly string[][] _directiveGaps = [
                                                            ["extern", "alias Foo;", DirectiveHeadKeywordCommentReason, "extern of an extern alias"],
                                                            [
                                                                "global",
                                                                "using System;",
                                                                DirectiveHeadKeywordCommentReason,
                                                                "global of a global using directive"
                                                            ],
                                                            [
                                                                "using",
                                                                "static System.Math;",
                                                                DirectiveHeadKeywordCommentReason,
                                                                "using of a using static directive"
                                                            ],
                                                            [
                                                                "using",
                                                                "unsafe P = int*;",
                                                                DirectiveHeadKeywordCommentReason,
                                                                "using of a using unsafe directive"
                                                            ],
                                                            [
                                                                "using unsafe",
                                                                "P = int*;",
                                                                DirectiveHeadKeywordCommentReason,
                                                                "unsafe of a using unsafe directive"
                                                            ],
                                                            [
                                                                "using",
                                                                "X = System.Text;",
                                                                DirectiveHeadKeywordCommentReason,
                                                                "using of a using alias"
                                                            ],
                                                            ["extern alias", "Foo;", DirectiveNameCommentReason, "alias of an extern alias"],
                                                            ["using", "System.Text;", DirectiveNameCommentReason, "using of a using directive"],
                                                            [
                                                                "global using",
                                                                "System;",
                                                                DirectiveNameCommentReason,
                                                                "using of a global using directive"
                                                            ],
                                                            [
                                                                "using static",
                                                                "System.Math;",
                                                                DirectiveNameCommentReason,
                                                                "static of a using static directive"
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

    /// <summary>
    /// Every declaration and directive whose <c>;</c> FMT-BREAK-009 joins, as the text in front of the gap, the text behind it,
    /// the reason a comment in the gap gives, and a name; a text that starts with four spaces is a member of an abstract class
    /// <c>C</c>, every other text stands at the top level of the file
    /// </summary>
    private static readonly string[][] _declarationSemicolons = [
                                                                    ["using System", ";", DeclarationSemicolonCommentReason, "using directive"],
                                                                    [
                                                                        "using static System.Math",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "using static directive"
                                                                    ],
                                                                    ["using X = System.Text", ";", DeclarationSemicolonCommentReason, "using alias"],
                                                                    ["extern alias Foo", ";", DeclarationSemicolonCommentReason, "extern alias"],
                                                                    ["namespace N", ";", DeclarationSemicolonCommentReason, "file-scoped namespace"],
                                                                    ["delegate void D()", ";", DeclarationSemicolonCommentReason, "delegate"],
                                                                    ["record R(int X)", ";", DeclarationSemicolonCommentReason, "record"],
                                                                    [
                                                                        "record struct S(int Y)",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "record struct"
                                                                    ],
                                                                    [
                                                                        "class F : System.Object",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "class with a base list"
                                                                    ],
                                                                    [
                                                                        "class G<T>\n    where T : class",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "class with a constraint clause"
                                                                    ],
                                                                    ["struct H", ";", DeclarationSemicolonCommentReason, "struct"],
                                                                    ["interface J", ";", DeclarationSemicolonCommentReason, "interface"],
                                                                    [
                                                                        "interface I\n{\n    void N()",
                                                                        ";\n}",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "method of an interface"
                                                                    ],
                                                                    [
                                                                        "partial class K\n{\n    partial void O()",
                                                                        ";\n}",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "partial method"
                                                                    ],
                                                                    [
                                                                        "    int Q { get; } = 5",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "property with an initializer"
                                                                    ],
                                                                    [
                                                                        "    public abstract void M()",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "abstract method"
                                                                    ],
                                                                    [
                                                                        "    public abstract void G<T>()\n        where T : class",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "abstract method with a constraint clause"
                                                                    ],
                                                                    [
                                                                        "    public extern C()",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "extern constructor"
                                                                    ],
                                                                    ["    extern ~C()", ";", DeclarationSemicolonCommentReason, "extern finalizer"],
                                                                    [
                                                                        "    public static extern C operator -(C c)",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "extern operator"
                                                                    ],
                                                                    [
                                                                        "    public static extern implicit operator int(C c)",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "extern conversion operator"
                                                                    ],
                                                                    [
                                                                        "    int P => 1",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "expression body of a property"
                                                                    ],
                                                                    [
                                                                        "    int this[int i] => i",
                                                                        ";",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "expression body of an indexer"
                                                                    ],
                                                                    [
                                                                        "    int A\n    {\n        get => 1",
                                                                        ";\n    }",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "expression body of a get accessor"
                                                                    ],
                                                                    [
                                                                        "    event System.Action E2\n    {\n        add => Use()",
                                                                        ";\n        remove => Use();\n    }",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "expression body of an add accessor"
                                                                    ],
                                                                    [
                                                                        "    int B { get",
                                                                        "; set; }",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "accessor without a body in a one-line accessor list"
                                                                    ],
                                                                    [
                                                                        "    int B\n    {\n        get;\n        set",
                                                                        ";\n    }",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "accessor without a body in a multi-line accessor list"
                                                                    ],
                                                                    [
                                                                        "    int B { [System.Obsolete] get",
                                                                        "; set; }",
                                                                        DeclarationSemicolonCommentReason,
                                                                        "attributed accessor without a body"
                                                                    ],
                                                                    ["    int _f", ";", VariableDeclarationCommentReason, "field"],
                                                                    [
                                                                        "    event System.Action E",
                                                                        ";",
                                                                        VariableDeclarationCommentReason,
                                                                        "event field"
                                                                    ]
                                                                ];

    /// <summary>
    /// The comments placed in front of a declaration's <c>;</c>, each as the text that replaces the gap, the text that is
    /// reported, and a name
    /// </summary>
    private static readonly string[][] _semicolonComments = [
                                                                [" /* c */", "/* c */", "block comment on one line"],
                                                                ["/* c */", "/* c */", "block comment without whitespace"],
                                                                [" // c\n        ", "// c", "line comment at the end of the line"],
                                                                ["\n        // c\n        ", "// c", "comment line"],
                                                                ["\n\n        // c\n        ", "// c", "comment line behind a blank line"],
                                                                [" /* c */ /* d */", "/* c */", "two block comments"]
                                                            ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Every gap of <see cref="_statementGaps"/> and <see cref="_directiveGaps"/> with every comment of <see cref="_comments"/>
    /// and every directive of <see cref="_directives"/>, as the whole input
    /// </summary>
    public static IEnumerable<object[]> GapTriviaCases
    {
        get
        {
            foreach (var trivia in _comments.Concat(_directives))
            {
                foreach (var gap in _statementGaps)
                {
                    yield return [WrapInMethod($"{gap[0]}{trivia[0]}{gap[1]}"), gap[2], trivia[1], $"{trivia[2]} behind the {gap[3]}"];
                }

                foreach (var gap in _directiveGaps)
                {
                    yield return [WrapDirective($"{gap[0]}{trivia[0]}{gap[1]}"), gap[2], trivia[1], $"{trivia[2]} behind the {gap[3]}"];
                }
            }
        }
    }

    /// <summary>
    /// Every gap of <see cref="_statementGaps"/> and <see cref="_directiveGaps"/> with every documentation comment of
    /// <see cref="_documentationComments"/> in every documentation mode
    /// </summary>
    public static IEnumerable<object[]> DocumentationCommentCases
    {
        get
        {
            foreach (var comment in _documentationComments)
            {
                foreach (var mode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
                {
                    foreach (var gap in _statementGaps)
                    {
                        yield return [
                                         WrapInMethod($"{gap[0]}{comment[0]}{gap[1]}"),
                                         gap[2],
                                         comment[1],
                                         mode,
                                         $"{comment[1]} behind the {gap[3]}, {mode}"
                                     ];
                    }

                    foreach (var gap in _directiveGaps)
                    {
                        yield return [
                                         WrapDirective($"{gap[0]}{comment[0]}{gap[1]}"),
                                         gap[2],
                                         comment[1],
                                         mode,
                                         $"{comment[1]} behind the {gap[3]}, {mode}"
                                     ];
                    }
                }
            }
        }
    }

    /// <summary>
    /// Every gap of <see cref="_statementGaps"/> and <see cref="_directiveGaps"/> with an empty conditional group, in a build that
    /// defines its symbol and in one that does not
    /// </summary>
    public static IEnumerable<object[]> ConditionalGroupCases
    {
        get
        {
            foreach (var defineX in new[] { false, true })
            {
                foreach (var gap in _statementGaps)
                {
                    yield return [WrapInMethod($"{gap[0]}\n#if X\n#endif\n            {gap[1]}"), gap[2], defineX, $"{gap[3]}, X defined: {defineX}"];
                }

                foreach (var gap in _directiveGaps)
                {
                    yield return [WrapDirective($"{gap[0]}\n#if X\n#endif\n    {gap[1]}"), gap[2], defineX, $"{gap[3]}, X defined: {defineX}"];
                }
            }
        }
    }

    /// <summary>
    /// Every declaration's <c>;</c> of <see cref="_declarationSemicolons"/> with every comment of <see cref="_semicolonComments"/>
    /// </summary>
    public static IEnumerable<object[]> DeclarationSemicolonCommentCases
    {
        get
        {
            foreach (var declaration in _declarationSemicolons)
            {
                foreach (var comment in _semicolonComments)
                {
                    yield return [
                                     WrapDeclaration($"{declaration[0]}{comment[0]}{declaration[1]}"),
                                     declaration[2],
                                     comment[1],
                                     $"{comment[2]} in front of the semicolon of a {declaration[3]}"
                                 ];
                }
            }
        }
    }

    /// <summary>
    /// Every declaration's <c>;</c> of <see cref="_declarationSemicolons"/> with every documentation comment in every documentation
    /// mode
    /// </summary>
    public static IEnumerable<object[]> DeclarationSemicolonDocumentationCommentCases
    {
        get
        {
            foreach (var declaration in _declarationSemicolons)
            {
                foreach (var comment in new[] { new[] { " /** c */", "/** c */" }, new[] { " /// x\n        ", "/// x" } })
                {
                    foreach (var mode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
                    {
                        yield return [
                                         WrapDeclaration($"{declaration[0]}{comment[0]}{declaration[1]}"),
                                         declaration[2],
                                         comment[1],
                                         mode,
                                         $"{comment[1]} in front of the semicolon of a {declaration[3]}, {mode}"
                                     ];
                    }
                }
            }
        }
    }

    /// <summary>
    /// Every declaration's <c>;</c> of <see cref="_declarationSemicolons"/> behind a directive or disabled text, in a build that
    /// defines <c>X</c> and in one that does not
    /// </summary>
    public static IEnumerable<object[]> DeclarationSemicolonDirectiveCases
    {
        get
        {
            foreach (var declaration in _declarationSemicolons)
            {
                yield return [
                                 WrapDeclaration($"{declaration[0]}\n#pragma warning disable CS0168\n        {declaration[1]}"),
                                 false,
                                 $"pragma directive in front of the semicolon of a {declaration[3]}"
                             ];

                yield return [
                                 WrapDeclaration($"{declaration[0]}\n#if false\n        junk\n#endif\n        {declaration[1]}"),
                                 false,
                                 $"inactive group with disabled text in front of the semicolon of a {declaration[3]}"
                             ];

                foreach (var defineX in new[] { false, true })
                {
                    yield return [
                                     WrapDeclaration($"{declaration[0]}\n#if X\n#endif\n        {declaration[1]}"),
                                     defineX,
                                     $"empty conditional group in front of the semicolon of a {declaration[3]}, X defined: {defineX}"
                                 ];
                }
            }
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment between the keywords of a <c>yield</c> or a <c>goto</c> statement, and in
    /// front of a <c>goto</c>'s label or value, is refused, and the first comment, which starts in line 10, column 22, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentInAStatementsHeadIsUnsupported()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 IEnumerable<int> M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             goto /* c1 */ case 2;
                                         case 2:
                                             goto // c2
                                                 default;
                                         case 3:
                                             goto case /* c5 */ 2;
                                         case 4:
                                             goto // c6
                                                 L;
                                         default:
                                             break;
                                     }

                                 L:
                                     yield // c3
                                         return 1;
                                     yield /* c4 */ break;
                                 }
                             }
                             """;

        AssertUnsupportedFor(StatementHeadKeywordCommentReason, input, "/* c1 */");
        AssertLocationStartsAt(input, 10, 22);
    }

    /// <summary>
    /// Verifies the specification example: a comment between the keywords of a directive's head and in front of a directive's
    /// name is refused, and the first comment, which starts in line 1, column 8, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentInADirectivesHeadIsUnsupported()
    {
        const string input = """
                             extern /* c1 */ alias Foo;
                             extern alias /* c5 */ Bar;
                             global // c2
                                 using System;
                             using /* c3 */ static System.Math;
                             using /* c4 */ X = System.Text;
                             using // c6
                                 System.Text;
                             using static /* c7 */ System.Console;

                             class C
                             {
                             }
                             """;

        AssertUnsupportedFor(DirectiveHeadKeywordCommentReason, input, "/* c1 */");
        AssertLocationStartsAt(input, 1, 8);
    }

    /// <summary>
    /// Verifies the specification example: a comment next to a range's <c>..</c> and behind the <c>..</c> of a spread element or
    /// a slice pattern is refused, and the first comment, which starts in line 5, column 19, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentNextToADotDotIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M(int[] xs, int[] o, int i, int j)
                                 {
                                     var r = 1 /* c1 */ ..2;
                                     var s = 1.. // c2
                                         2;
                                     var t = xs[i /* c3 */ ..j];
                                     int[] g = [.. /* c4 */ xs];
                                     var h = o is [1, .. // c5
                                         var rest];
                                 }
                             }
                             """;

        AssertUnsupportedFor(RangeOperatorCommentReason, input, "/* c1 */");
        AssertLocationStartsAt(input, 5, 19);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the <c>;</c> of a declaration or a directive is refused, on a
    /// line of its own and on one line alike, and the first comment, which starts in line 1, column 14, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-BREAK-009")]
    public void SpecExampleCommentInFrontOfTheSemicolonOfADeclarationIsUnsupported()
    {
        const string input = """
                             using System // c1
                                 ;

                             abstract class C
                             {
                                 private int _v;

                                 public abstract void M() // c2
                                     ;

                                 public abstract void O() /* c3 */;

                                 public int P => 1 /* c4 */;

                                 public int this[int i] => i /* c5 */;

                                 public int Q
                                 {
                                     get => _v /* c6 */;
                                     set => _v = value /* c7 */;
                                 }

                                 public int R { get /* c8 */; set; }

                                 public int S { get; } = 5 /* c9 */;
                             }

                             delegate void D() // c10
                                 ;
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "// c1");
        AssertLocationStartsAt(input, 1, 14);
    }

    /// <summary>
    /// Verifies that each comment of the specification example of the declaration's <c>;</c>, alone in the input, is refused
    /// </summary>
    /// <param name="member">The member that holds the comment</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    public abstract void M() // c2\n        ;", "// c2", DisplayName = "Line comment behind a method's parameter list")]
    [DataRow("    public abstract void O() /* c3 */;", "/* c3 */", DisplayName = "Block comment behind a method's parameter list")]
    [DataRow("    public int P => 1 /* c4 */;", "/* c4 */", DisplayName = "Expression body of a property")]
    [DataRow("    public int this[int i] => i /* c5 */;", "/* c5 */", DisplayName = "Expression body of an indexer")]
    [DataRow("    public int Q\n    {\n        get => _v /* c6 */;\n        set => _v = value;\n    }", "/* c6 */", DisplayName = "Expression body of a get accessor")]
    [DataRow("    public int Q\n    {\n        get => _v;\n        set => _v = value /* c7 */;\n    }", "/* c7 */", DisplayName = "Expression body of a set accessor")]
    [DataRow("    public int R { get /* c8 */; set; }", "/* c8 */", DisplayName = "Accessor without a body")]
    [DataRow("    public int S { get; } = 5 /* c9 */;", "/* c9 */", DisplayName = "Property initializer")]
    public void EachCommentOfTheSpecExampleAloneIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(DeclarationSemicolonCommentReason, $"abstract class C\n{{\n    private int _v;\n\n{member}\n}}", reported);
    }

    /// <summary>
    /// Verifies that the examples of the table's rows for a <c>yield</c> and a <c>goto</c> statement are refused with their
    /// reasons
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C\n{\n    System.Collections.Generic.IEnumerable<int> M()\n    {\n        yield // c\n            return 1;\n    }\n}", StatementHeadKeywordCommentReason, "// c", DisplayName = "Line comment behind yield")]
    [DataRow("class C\n{\n    System.Collections.Generic.IEnumerable<int> M()\n    {\n        yield /* c */ break;\n    }\n}", StatementHeadKeywordCommentReason, "/* c */", DisplayName = "Block comment behind yield")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                goto // c\n                    default;\n            default:\n                break;\n        }\n    }\n}", StatementHeadKeywordCommentReason, "// c", DisplayName = "Line comment behind the goto of a goto default statement")]
    [DataRow("class C\n{\n    void M()\n    {\n        goto // c\n            L;\n    L:\n        return;\n    }\n}", GotoTargetCommentReason, "// c", DisplayName = "Line comment in front of a goto's label")]
    public void TableExamplesOfAYieldOrGotoStatementAreUnsupported(string input, string reason, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that the examples of the table's rows for the head and the name of a using directive are refused with their
    /// reasons
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("extern alias Foo;\nglobal // c\n    using System;", DirectiveHeadKeywordCommentReason, "// c", DisplayName = "Line comment behind global")]
    [DataRow("using unsafe /* c */ P = int*;", DirectiveHeadKeywordCommentReason, "/* c */", DisplayName = "Block comment in front of the name of an unsafe alias")]
    [DataRow("using // c\n    System.Text;", DirectiveNameCommentReason, "// c", DisplayName = "Line comment in front of a using directive's name")]
    [DataRow("global using /* c */ System;", DirectiveNameCommentReason, "/* c */", DisplayName = "Block comment in front of a global using directive's name")]
    public void TableExamplesOfAUsingDirectiveAreUnsupported(string input, string reason, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that the examples of the table's rows for the operator of a range and of a slice pattern are refused with
    /// their reasons
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C\n{\n    object M(int[] xs)\n    {\n        return xs[.. /* c */ ^1];\n    }\n}", RangeOperatorCommentReason, "/* c */", DisplayName = "Block comment in front of a range's index from end")]
    [DataRow("class C\n{\n    object M(int[] xs)\n    {\n        return xs[1 ..\n#if X\n#endif\n            2];\n    }\n}", RangeOperatorCommentReason, "#if X", DisplayName = "Conditional group behind a range's operator")]
    [DataRow("class C\n{\n    object M(object o)\n    {\n        return o is [1, .. // c\n            var rest];\n    }\n}", SpreadOrSliceCommentReason, "// c", DisplayName = "Line comment behind a slice pattern's operator")]
    public void TableExamplesOfARangeOrASliceAreUnsupported(string input, string reason, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that the examples of the table's rows for the semicolon of a declaration are refused with their reasons
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("namespace N /* c */;\n\nclass C;", DeclarationSemicolonCommentReason, "/* c */", DisplayName = "Block comment in front of a file-scoped namespace's semicolon")]
    [DataRow("record R(int X) /* c */;", DeclarationSemicolonCommentReason, "/* c */", DisplayName = "Block comment in front of a record's semicolon")]
    public void TableExamplesOfADeclarationsSemicolonAreUnsupported(string input, string reason, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that every comment and every directive in each gap refuses the input — on one line and across lines — and that
    /// the first of them is reported
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(GapTriviaCases))]
    public void EveryCommentAndDirectiveInEachGapIsUnsupported(string input, string reason, string reported, string name)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in each gap refuses the input in every documentation mode, in which it is a
    /// structured documentation comment or an ordinary comment
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(DocumentationCommentCases))]
    public void DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode(string input,
                                                                                   string reason,
                                                                                   string reported,
                                                                                   DocumentationMode documentationMode,
                                                                                   string name)
    {
        AssertUnsupportedFor(reason, input, reported, parseOptions: CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a conditional group in each gap refuses the input in a build that defines its symbol and in one that does
    /// not
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DynamicData(nameof(ConditionalGroupCases))]
    public void ConditionalGroupInEachGapIsUnsupportedInEveryBuild(string input, string reason, bool defineX, string name)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertUnsupportedFor(reason, input, "#if X", parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that every comment in front of the <c>;</c> of every declaration and directive FMT-BREAK-009 joins refuses the
    /// input with the declaration's reason, and with FMT-UNSUP-004's reason for a field and an event field
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-004")]
    [DynamicData(nameof(DeclarationSemicolonCommentCases))]
    public void CommentInFrontOfTheSemicolonOfEveryDeclarationIsUnsupported(string input, string reason, string reported, string name)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of the <c>;</c> of every declaration and directive refuses the input in
    /// every documentation mode
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="reason">The reason that is reported</param>
    /// <param name="reported">The text that is reported</param>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-004")]
    [DynamicData(nameof(DeclarationSemicolonDocumentationCommentCases))]
    public void DocumentationCommentInFrontOfTheSemicolonOfEveryDeclarationIsUnsupported(string input,
                                                                                         string reason,
                                                                                         string reported,
                                                                                         DocumentationMode documentationMode,
                                                                                         string name)
    {
        AssertUnsupportedFor(reason, input, reported, parseOptions: CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a directive or disabled text in front of the <c>;</c> of every declaration and directive does not refuse the
    /// input, in every build, and that the <c>;</c> keeps its line below the directive
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="defineX">Whether the build defines <c>X</c></param>
    /// <param name="name">The name of the case</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-BREAK-009")]
    [DynamicData(nameof(DeclarationSemicolonDirectiveCases))]
    public void DirectiveInFrontOfTheSemicolonOfEveryDeclarationIsSupported(string input, bool defineX, string name)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        AssertSupported(input, parseOptions);
        AssertSemicolonKeepsItsLineBelowTheDirective(input, parseOptions);
    }

    /// <summary>
    /// Verifies that a comment in front of the <c>;</c> of a local function without a body gives the statement's reason
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-BREAK-051")]
    public void CommentInFrontOfTheSemicolonOfALocalFunctionWithoutABodyGivesTheStatementsReason()
    {
        AssertUnsupportedFor(StatementSemicolonCommentReason,
                             "class C\n{\n    void M()\n    {\n        static extern int X() /* c */;\n    }\n}",
                             "/* c */");
        AssertUnsupportedFor(StatementSemicolonCommentReason,
                             "class C\n{\n    void M()\n    {\n        static extern int X() // c\n            ;\n    }\n}",
                             "// c");
    }

    /// <summary>
    /// Verifies the boundary to FMT-UNSUP-011: a comment between a range's left operand and its <c>..</c> gives the range's
    /// reason
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-UNSUP-011")]
    public void CommentInFrontOfTheDotDotOfARangeGivesTheRangesReason()
    {
        AssertUnsupportedFor(RangeOperatorCommentReason,
                             "class C\n{\n    System.Range M()\n    {\n        return 1 /* c */ ..2;\n    }\n}",
                             "/* c */");
    }

    /// <summary>
    /// Verifies that disabled text that holds a gap is not checked: a comment in a gap inside an inactive conditional group does
    /// not refuse the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void GapInsideDisabledTextIsNotChecked()
    {
        AssertSupported("#if X\nusing /* c */ static System.Math;\n#endif\n\nclass C\n{\n#if X\n    int P => 1 /* c */;\n#endif\n\n    void M()\n    {\n#if X\n        var r = 1 /* c */ ..2;\n        goto /* c */ L;\n#endif\n    }\n}");
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment in front of a spread's <c>..</c> behind the list's comma,
    /// inside a range's operand, behind a range, and behind a <c>goto</c> statement does not refuse the input, and the input is
    /// formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentsOutsideTheDotDotAndGotoGapsAreSupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int[] xs, int a, int b, int c)
                                 {
                                     int[] g = [1, /* c1 */ ..xs];
                                     Range r = (a /* c2 */ + b)..c;
                                     Range s = a..b; // c3
                                     goto L; // c4
                                 L:
                                     return;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int[] xs, int a, int b, int c)
                                    {
                                        int[] g = [1, /* c1 */ .. xs];
                                        Range r = (a /* c2 */ + b)..c;
                                        Range s = a..b; // c3

                                        goto L; // c4
                                        L:
                                        return;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the places the specification names next to the new gaps but outside them for a using directive and the
    /// semicolon of a declaration: none refuses the input
    /// </summary>
    /// <param name="input">The input</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("using System; // c\n\nclass C\n{\n}", DisplayName = "Behind a using directive's semicolon")]
    [DataRow("// c\nusing System;\n\nclass C\n{\n}", DisplayName = "In front of a using directive")]
    [DataRow("abstract class C\n{\n    public abstract void M(); // c\n}", DisplayName = "Behind a declaration's semicolon")]
    [DataRow("abstract class C\n{\n    public abstract void M(); /* c */\n}", DisplayName = "Block comment behind a declaration's semicolon")]
    [DataRow("class C\n{\n    int P => 1; // c\n}", DisplayName = "Behind the semicolon of a property's expression body")]
    [DataRow("class D\n{\n    int _x;\n} // c\n;", DisplayName = "In front of the semicolon behind a type's closing brace")]
    public void CommentsOutsideTheNewGapsOfADirectiveOrADeclarationAreSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the places the specification names next to the new gaps but outside them for a spread, a slice, a range, and
    /// a <c>yield</c> statement: none refuses the input
    /// </summary>
    /// <param name="input">The input</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C\n{\n    int[] M(int[] xs)\n    {\n        return [1, /* c */ ..xs];\n    }\n}", DisplayName = "Behind the comma in front of a spread")]
    [DataRow("class C\n{\n    object M(object o)\n    {\n        return o is [1, /* c */ ..];\n    }\n}", DisplayName = "Behind the comma in front of a slice")]
    [DataRow("class C\n{\n    System.Range M(int a, int b)\n    {\n        return (a /* c */ + b)..b;\n    }\n}", DisplayName = "Inside a range's operand behind its first token")]
    [DataRow("class C\n{\n    System.Range M(int a, int b)\n    {\n        return a..(b /* c */ + 1);\n    }\n}", DisplayName = "Inside a range's right operand behind its first token")]
    [DataRow("class C\n{\n    System.Collections.Generic.IEnumerable<int> M()\n    {\n        // c\n        yield return 1;\n    }\n}", DisplayName = "In front of yield")]
    public void CommentsOutsideTheNewGapsOfASpreadARangeOrAYieldStatementAreSupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> refuses a document that holds the shape and returns it
    /// unchanged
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
    /// Verifies that the node-level entry points refuse a target or a context that holds the range with the comment in front of
    /// its <c>..</c>, and format the method beside it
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
                var statement = root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single();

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
    /// Verifies that a node-level input holds a gap only when it holds both tokens around it: a range's right operand, a
    /// property's arrow clause, a <c>goto</c>'s label, and a using directive's name do not hold the shape, while the range, the
    /// property, the <c>goto</c> statement, and the using directive do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("using /* c1 */ System.Text;\n\nclass C\n{\n    int P => 1 /* c2 */;\n\n    void M()\n    {\n        var r = 1.. /* c3 */ 2;\n        goto /* c4 */ L;\n    L:\n        return;\n    }\n}",
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var directive = root.DescendantNodes().OfType<UsingDirectiveSyntax>().Single();
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
            var range = root.DescendantNodes().OfType<RangeExpressionSyntax>().Single();
            var jump = root.DescendantNodes().OfType<GotoStatementSyntax>().Single();

            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(directive.NamespaceOrType));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(property.ExpressionBody));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(range.RightOperand));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(jump.Expression));
            Assert.IsNull(ReihitsuFormatter.FormatNode(range.RightOperand, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(DirectiveNameCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(directive)?.Reason);
            Assert.AreEqual(DeclarationSemicolonCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(property)?.Reason);
            Assert.AreEqual(RangeOperatorCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(range)?.Reason);
            Assert.AreEqual(GotoTargetCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(jump)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a
    /// property built with a comment in front of its <c>;</c> is refused, and the same property without the comment is not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var node = SyntaxFactory.ParseMemberDeclaration("int P => 1 /* c */;");

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(DeclarationSemicolonCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration("int P => 1;")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the output of every new join, and of every transform that writes a
    /// declaration's <c>;</c> next to a comment, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="input">The input</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("class C\n{\n    System.Collections.Generic.IEnumerable<int> M()\n    {\n        yield\n            return 1; // c\n        yield\n            break; // d\n    }\n}", DisplayName = "Keywords of yield statements, comments behind them")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                goto\n                    case 2; // c\n            case 2:\n                goto\n                    L; // d\n        }\n\n    L:\n        return;\n    }\n}", DisplayName = "Keywords and label of goto statements, comments behind them")]
    [DataRow("extern\n    alias Foo; // c\nglobal\n    using static\n        System.Math; // d\nusing unsafe\n    P = int*; // e\n\nclass C\n{\n}", DisplayName = "Directive heads and names, comments behind them")]
    [DataRow("class C\n{\n    object M(int[] xs, int i)\n    {\n        var r = i\n            ..\n            2; // c\n        int[] g = [..\n            xs]; // d\n        return xs is [1, ..\n            var rest] ? r : g; // e\n    }\n}", DisplayName = "Range, spread, and slice, comments behind them")]
    [DataRow("using System\n    ; // c\n\nabstract class C\n{\n    int P => 1\n        ; // d\n\n    public abstract void M()\n        ; /* e */\n}", DisplayName = "Declaration semicolons, comments behind them")]
    [DataRow("class C\n{\n    private int _v;\n\n    int P => _v; /* c */\n\n    int Q => _v; // d\n\n    int R\n    {\n        get => _v; /* s */\n    }\n}", DisplayName = "Expression bodies with a comment behind the semicolon")]
    [DataRow("class D /* d */\n{\n}\n\nrecord E(int X) /* e */\n{\n}\n\nrecord F(int X)\n{\n} /* f */", DisplayName = "Empty type bodies next to a comment")]
    public void OutputOfTheNewJoinsIsNotUnsupported(string input)
    {
        AssertFormattedOutputIsNotRefused(input);
    }

    /// <summary>
    /// Wraps statements in an iterator method of a class, with the parameters the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System.Collections.Generic;\n\nclass C\n{{\n    IEnumerable<int> M(int[] xs, object o, int i, int j, int x)\n    {{\n{statements}\n    }}\n}}";
    }

    /// <summary>
    /// Puts a directive in front of a class
    /// </summary>
    /// <param name="directive">The directive</param>
    /// <returns>The source text</returns>
    private static string WrapDirective(string directive)
    {
        return $"{directive}\n\nclass C\n{{\n}}";
    }

    /// <summary>
    /// Wraps a declaration: one that starts with four spaces in an abstract class <c>C</c> with a helper method, every other one
    /// at the top level of the file in front of such a class
    /// </summary>
    /// <param name="declaration">The declaration</param>
    /// <returns>The source text</returns>
    private static string WrapDeclaration(string declaration)
    {
        return declaration.StartsWith("    ", System.StringComparison.Ordinal)
                   ? $"abstract class C\n{{\n{declaration}\n\n    static void Use()\n    {{\n    }}\n}}"
                   : $"{declaration}\n\nabstract class C\n{{\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the range's reason and the span of <c>/* c */</c> in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(RangeOperatorCommentReason, unsupported.Reason);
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
    /// Asserts that the formatter reports a location that starts at the given one-based line and column
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="line">The one-based line</param>
    /// <param name="column">The one-based column</param>
    private void AssertLocationStartsAt(string input, int line, int column)
    {
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);
        var start = result.Unsupported.Location.GetLineSpan().StartLinePosition;

        Assert.AreEqual(line, start.Line + 1);
        Assert.AreEqual(column, start.Character + 1);
    }

    /// <summary>
    /// Asserts that the formatter's output keeps the <c>;</c> that stands alone on the input's last line of the declaration on a
    /// line of its own, directly below the directive
    /// </summary>
    /// <param name="input">The input</param>
    /// <param name="parseOptions">The parse options</param>
    private void AssertSemicolonKeepsItsLineBelowTheDirective(string input, CSharpParseOptions parseOptions)
    {
        var tree = CSharpSyntaxTree.ParseText(input, parseOptions, cancellationToken: TestContext.CancellationToken);
        var output = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output.ToString();
        var lines = output.Split('\n');
        var directiveLine = System.Array.FindLastIndex(lines, line => line.StartsWith('#'));

        Assert.IsGreaterThanOrEqualTo(0, directiveLine, $"The output must keep the directive:\n{output}");
        Assert.StartsWith(";", lines[directiveLine + 1].TrimStart(), $"The ; must keep its line below the directive:\n{output}");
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
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the kinds of comments <see cref="RH5104CommentsMustBeOnTheirOwnLineAnalyzer"/> reports and
/// <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> moves: <c>///</c> and <c>/** */</c> comments with and
/// without a declaration they document, comments next to a multi-line interpolated string, and comments that start with
/// three stars. The diagnostics are checked in every documentation mode, and the moved comments in the modes a code fix
/// receives
/// </summary>
[TestClass]
public class RH5104CommentsMustBeOnTheirOwnLineCommentKindTests : BatchCodeFixTestsBase<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that <c>///</c> and <c>/** */</c> comments that document nothing are reported when they share a line with
    /// code, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    public async Task CommentsThatDocumentNothingAreReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    int _a; {|RH5104:/// detached|}
                                    // note
                                    /// <summary>B</summary>
                                    int _b;

                                    void M()
                                    {
                                        M(); {|RH5104:/// tail|}
                                        {|RH5104:/** lead */|} M();
                                    }

                                    void N() { } {|RH5104:/// last|}
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that comments in front of and behind an interpolated string that spans several lines are reported, and the
    /// comment inside it is not, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-002")]
    public async Task CommentsNextToAMultiLineInterpolatedStringAreReported(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void M(string s)
                                    {
                                        var x = 1;
                                        M({|RH5104:/* first */|} $"""
                                            {x /* inside */}
                                            """ {|RH5104:/* behind */|});
                                        M(
                                            {|RH5104:/* second */|} $"""
                                                {x}
                                                """);
                                    }
                                }
                                """";

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that ordinary and <c>/** */</c> comments on the first and the last line of a multi-line interpolated string
    /// are reported next to an <c>=</c>, a <c>+</c>, and a <c>;</c>, and comments next to the string on lines of their own
    /// are not, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-002")]
    public async Task CommentsOnTheLinesOfAMultiLineInterpolatedStringAreReportedWhereverTheyStand(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void M(string s)
                                    {
                                        var x = "x";
                                        var a = {|RH5104:/** a */|} $"""
                                            {x}
                                            """ {|RH5104:/** b */|};
                                        var b =
                                            {|RH5104:/** c */|} $"""
                                                {x}
                                                """ {|RH5104:/** d */|}
                                            + x;
                                        var c = x
                                                + {|RH5104:/* e */|} $@"a
                                {x}b" {|RH5104:/* f */|} + x;
                                        var d =
                                            {|RH5104:/* g */|} $@"a
                                {x}" {|RH5104:/// h|}
                                            ;
                                        M(
                                            /* own line */
                                            $"""
                                                {x}
                                                """
                                            /** own line */
                                            );
                                    }
                                }
                                """";

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that <c>///</c> and <c>/** */</c> comments in a hole of a multi-line interpolated string, and comments next
    /// to a one-line string inside such a hole, are not reported, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task CommentsInsideAMultiLineInterpolatedStringAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = $"""
                                            {x /** a */}
                                            """;
                                        var b = $"""
                                            {x /// b
                                            }
                                            """;
                                        var c = $"""
                                            {$"{x}" /* c */}
                                            """;
                                        var d = $"""
                                            {/** d */ $"{x}"}
                                            """;
                                    }
                                }
                                """";

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that comments that document a member or an enum member are not reported behind code or in front of their
    /// declaration, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsOnTheLineOfCodeAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    int _a; /// Number of items.
                                    int _b; /** c */ int _c;

                                    /** <summary>M</summary> */ void M() { }
                                }

                                enum E
                                {
                                    A, /// tail
                                    B
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that comments behind a brace that document the first member of a type or the next type are not reported, in
    /// every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsBehindAnOpeningOrClosingBraceAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C { /// first member
                                    int _a;
                                } /// next type
                                class D
                                {
                                    void M()
                                    {
                                    } /** next member */
                                    void N() { }
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind a using directive that documents the next type is not reported, in every documentation
    /// mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsBehindAUsingDirectiveAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                using System; /// type
                                class C
                                {
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind the head of a file-scoped namespace that documents the next type is not reported, in
    /// every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsBehindAFileScopedNamespaceAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                namespace A; /// type
                                class C
                                {
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind a file attribute list that documents the next type is not reported, in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsBehindAFileAttributeListAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                [assembly: System.CLSCompliant(false)] /// type
                                class C
                                {
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind code that documents the member below a directive is not reported, in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationCommentsInFrontOfADirectiveAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    int _a; /// b
                                    #region X
                                    int _b;
                                    #endregion // X
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind a directive is not reported, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    public async Task DocumentationStyleCommentsOfDirectivesAreNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG /// debug
                                    int _a;
                                #endif /// debug
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that of two comments in front of a declaration on its line, the one that documents it is not reported, and
    /// the ordinary one behind it is reported without a fix, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    [Requirement("RH5104-007")]
    public async Task ACommentBehindTheDocumentationOnTheDeclarationLineIsReportedWithoutFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    /** <summary>N</summary> */ {|RH5104:/* n */|} void N() { }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that each <c>///</c> line is a comment of its own, so only the line behind code is reported and moved,
    /// without the line break behind it
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-003")]
    [Requirement("RH5104-004")]
    public async Task OnlyTheFirstLineOfADocumentationCommentRunIsReportedAndMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        M(); {|RH5104:/// first|}
                                        /// second
                                        M(); {|RH5104:/** third
                                            fourth */|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         /// first
                                         M();
                                         /// second
                                         /** third
                                             fourth */
                                         M();
                                     }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that <c>///</c> and <c>/** */</c> comments that document nothing before and after the move are moved with
    /// their text
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-004")]
    public async Task CommentsThatDocumentNothingAreMovedAboveTheirLine(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        M(); {|RH5104:/// first|}
                                        {|RH5104:/** lead */|} M();
                                    } {|RH5104:/// second|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         /// first
                                         M();
                                         /** lead */
                                         M();
                                     /// second
                                     }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment in a hole of a one-line interpolated string and a <c>///</c> comment behind a
    /// local function are moved, because a statement takes no documentation
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-008")]
    public async Task CommentsInsideAStatementAreMovedAboveIt(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M(string s)
                                    {
                                        var x = $"{s {|RH5104:/** hole */|}}";
                                        void L() { } {|RH5104:/// local|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         /** hole */
                                         var x = $"{s }";
                                         /// local
                                         void L() { }
                                     }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that the comments in front of a multi-line interpolated string are moved, and the comment behind it stays
    /// reported
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-006")]
    public async Task CommentsNextToAMultiLineInterpolatedStringAreMovedOnlyInFrontOfIt(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void M(string s)
                                    {
                                        var x = 1;
                                        M({|RH5104:/* first */|} $"""
                                            {x /* inside */}
                                            """ {|RH5104:/* behind */|});
                                        M(
                                            {|RH5104:/** second */|} $"""
                                                {x}
                                                """);
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         var x = 1;
                                         /* first */
                                         M($"""
                                             {x /* inside */}
                                             """ {|RH5104:/* behind */|});
                                         M(
                                             /** second */
                                             $"""
                                                 {x}
                                                 """);
                                     }
                                 }
                                 """";

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that comments on the line where a verbatim or an interpolated raw string starts are moved, also when the
    /// comment starts that line
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-006")]
    public async Task CommentsInFrontOfAMultiLineLiteralAreMoved(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void N(int x)
                                    {
                                        var a = {|RH5104:/* c */|} @"a
                                b" + x;
                                        var b = {|RH5104:/* d */|} $"""
                                            {x}
                                            """;
                                        var c = string.Concat(
                                            {|RH5104:/* e */|} $"""
                                                {x}
                                                """);
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         /* c */
                                         var a = @"a
                                 b" + x;
                                         /* d */
                                         var b = $"""
                                             {x}
                                             """;
                                         var c = string.Concat(
                                             /* e */
                                             $"""
                                                 {x}
                                                 """);
                                     }
                                 }
                                 """";

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that comments directly behind a multi-line interpolated string are reported without a fix, because their line
    /// starts inside the string, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-006")]
    public async Task NoFixIsOfferedForACommentBehindAMultiLineInterpolatedString(DocumentationMode documentationMode)
    {
        const string testData = """"
                                class C
                                {
                                    void N(int x)
                                    {
                                        var h = $"""
                                            {x}
                                            """ {|RH5104:/* c */|};
                                        var i = $"""
                                            {x}
                                            """ {|RH5104:/** d */|};
                                        var j = $@"a
                                {x}" {|RH5104:/* e */|};
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that comments that would document the field, method, or enum member that starts their line are reported
    /// without a fix, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedWhereTheMovedCommentWouldDocumentADeclaration(DocumentationMode documentationMode)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int _a; {|RH5104:/// detached|}
                                    // note
                                    /// <summary>B</summary>
                                    int _b;

                                    [Obsolete] {|RH5104:/** behind the attribute */|}
                                    void M(
                                        int x)
                                    {
                                    }

                                    void N() { } {|RH5104:/// last|}
                                }

                                enum E
                                {
                                    A {|RH5104:/// last|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that comments inside a property, a parameter list, a declarator list, a type, an interpolation, and behind an
    /// attribute list are reported without a fix when the declaration starts their line, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedForACommentInsideTheFirstLineOfADeclaration(DocumentationMode documentationMode)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int P { get; {|RH5104:/// accessor|}
                                        set; }

                                    int _a = 1, {|RH5104:/// declarator|}
                                        _b = 2;

                                    int {|RH5104:/** name */|} _c;

                                    string M(string s) => $"{s {|RH5104:/** hole */|}}";

                                    [Obsolete] {|RH5104:/** head */|} void N() { }
                                }

                                record R(int A, {|RH5104:/// parameter|}
                                         int B);

                                class D { void M() { } } {|RH5104:/// type|}
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind a member that a directive separates from the documentation of the next member is
    /// reported without a fix, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedWhenADirectiveSeparatesTheCommentFromLaterDocumentation(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    #region X
                                    int _b; {|RH5104:/// x|}
                                    #endregion // X
                                    /// <summary>c</summary>
                                    int _c;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that of three comments between two members on one line, the last one documents the second member, and the
    /// other two are reported without a fix, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-002")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedForSeveralCommentsInFrontOfADocumentedMemberBehindAnotherMember(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    int _z; {|RH5104:/** x */|} {|RH5104:/* n */|} /** y */ void M() { }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that comments behind an attribute list on its own line and behind a closing brace, and an ordinary comment
    /// behind a member, are moved
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-008")]
    public async Task CommentsAreMovedWhereTheirLineDoesNotStartADeclaration(DocumentationMode documentationMode)
    {
        const string testData = """
                                class D
                                {
                                    void M()
                                    {
                                    } {|RH5104:/// brace|}
                                }

                                class E
                                {
                                    void M() { } {|RH5104:// ordinary|}
                                }
                                """;
        const string fixedData = """
                                 class D
                                 {
                                     void M()
                                     {
                                     /// brace
                                     }
                                 }

                                 class E
                                 {
                                     // ordinary
                                     void M() { }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment among the modifiers below an attribute list and a comment behind the last declarator on a line
    /// of its own are moved
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task CommentsOnALaterLineOfADeclarationAreMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a,
                                           int b) {|RH5104:/// parameters|}
                                    {
                                    }

                                    int _a =
                                        1 {|RH5104:/** value */|};
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            /// parameters
                                            int b)
                                     {
                                     }

                                     int _a =
                                         /** value */
                                         1 ;
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a <c>///</c> or <c>/** */</c> comment on a later line of a declaration, behind
    /// its attribute list, behind a modifier, or behind its last declarator, where the comment would go above the first line of
    /// the declaration and document it
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-008")]
    [Requirement("RH5104-010")]
    public async Task NoFixIsOfferedWhereTheCommentWouldDocumentADeclarationAboveItsOwnLine(DocumentationMode documentationMode)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    public {|RH5104:/** modifier */|} void P() { }

                                    int _a = 1,
                                        _b = 2; {|RH5104:/// declarator|}
                                }

                                class D
                                {
                                    [Obsolete]
                                    void M() { } {|RH5104:/// behind the attribute list|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"), documentationMode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"), documentationMode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the first top-level statement is moved above it
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-008")]
    public async Task ACommentBehindTheFirstTopLevelStatementIsMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                System.Console.WriteLine(); {|RH5104:/// first|}
                                System.Console.WriteLine();
                                """;
        const string fixedData = """
                                 /// first
                                 System.Console.WriteLine();
                                 System.Console.WriteLine();
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode, outputKind: OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that comments behind the closing brace of the last type of a namespace and behind a namespace are moved,
    /// because neither a brace nor a namespace takes documentation
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task ACommentBehindTheLastTypeOfANamespaceIsMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                namespace A
                                {
                                    class C
                                    {
                                    } {|RH5104:/// brace|}
                                }

                                namespace B { } {|RH5104:/// namespace|}
                                """;
        const string fixedData = """
                                 namespace A
                                 {
                                     class C
                                     {
                                     /// brace
                                     }
                                 }

                                 /// namespace
                                 namespace B { }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind a using directive that no declaration follows is moved
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task ACommentBehindAUsingDirectiveInFrontOfADirectiveIsMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                using System; {|RH5104:/// using|}
                                #pragma warning disable CS0168
                                """;
        const string fixedData = """
                                 /// using
                                 using System;
                                 #pragma warning disable CS0168
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment behind a file attribute list at the end of the file is moved
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task ACommentBehindAFileAttributeListAtTheEndOfTheFileIsMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                [assembly: System.CLSCompliant(false)]
                                [assembly: System.Reflection.AssemblyTitle("A")] {|RH5104:/// attribute|}
                                """;
        const string fixedData = """
                                 [assembly: System.CLSCompliant(false)]
                                 /// attribute
                                 [assembly: System.Reflection.AssemblyTitle("A")]
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that the comments in front of the documentation of a declaration on its line are moved in their order, and
    /// the documentation stays
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-002")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-008")]
    public async Task CommentsInFrontOfADocumentedDeclarationAreMovedAndTheDocumentationStays(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5104:/** p */|} {|RH5104:/* q */|} /** r */ void N() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /** p */
                                     /* q */
                                     /** r */ void N() { }
                                 }
                                 """;

        // The second pass is guard-dependent: the fix of the second comment is withheld while the first one stands in front of it
        await VerifyMovedComments(testData, fixedData, documentationMode, iterations: 2);
    }

    /// <summary>
    /// Verifies that an ordinary comment behind the last member is moved, and the <c>///</c> comment behind it stays reported
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-008")]
    public async Task ACommentThatWouldDocumentItsMemberStaysOnceTheCommentInFrontOfItHasMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void M() { } {|RH5104:/* a */|} {|RH5104:/// b|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /* a */
                                     void M() { } {|RH5104:/// b|}
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with three stars is reported and moved also in front of a declaration
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-009")]
    public async Task CommentsThatStartWithThreeStarsAreReportedAndMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5104:/*** first ***/|} void M() { }

                                    void N() { } {|RH5104:/*** second ***/|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /*** first ***/
                                     void M() { }

                                     /*** second ***/
                                     void N() { }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that the comment <c>/***/</c> in front of a declaration and a three-star comment in a statement on the line
    /// of its member are reported and moved
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-009")]
    public async Task ThreeStarCommentsInsideDeclarationLinesAreReportedAndMoved(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5104:/***/|} void Q() { }

                                    void P() { P(); {|RH5104:/*** statement ***/|} }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /***/
                                     void Q() { }

                                     /*** statement ***/
                                     void P() { P(); }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with three stars behind a member goes above the documentation and the attribute list of
    /// the member, and behind the last line of a wrapped member above the line on which that member starts
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-009")]
    [Requirement("RH5104-010")]
    public async Task ACommentThatStartsWithThreeStarsGoesAboveTheWholeMemberItStandsBehind(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Number of items
                                    /// </summary>
                                    [System.Obsolete]
                                    int _a; {|RH5104:/*** documented ***/|}

                                    int M(int a)
                                        => a; {|RH5104:/*** wrapped ***/|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /*** documented ***/
                                     /// <summary>
                                     /// Number of items
                                     /// </summary>
                                     [System.Obsolete]
                                     int _a;

                                     /*** wrapped ***/
                                     int M(int a)
                                         => a;
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with two stars documents the method on its line and is not reported, in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-009")]
    public async Task ACommentThatStartsWithTwoStarsInFrontOfItsMemberIsNotReported(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    /** first */ void M() { }
                                }
                                """;

        await VerifyDiagnostics(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts with four slashes and the empty comment <c>/**/</c> are ordinary comments and are
    /// moved in front of a declaration
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [Requirement("RH5104-001")]
    [Requirement("RH5104-008")]
    public async Task CommentsThatOnlyResembleDocumentationAreMovedInFrontOfADeclaration(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5104:/**/|} void M() { }

                                    void N() { } {|RH5104://// four|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /**/
                                     void M() { }

                                     //// four
                                     void N() { }
                                 }
                                 """;

        await VerifyMovedComments(testData, fixedData, documentationMode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that exactly the marked diagnostics are reported in the given documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text, with markup for every expected diagnostic</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="outputKind">Output kind of the compilation</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnostics(string source,
                                                DocumentationMode documentationMode,
                                                OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         test =>
                         {
                             test.TestState.OutputKind = outputKind;
                             test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode));
                         });
        }
    }

    /// <summary>
    /// Verifies the marked diagnostics of the source and of the fixed source in the given documentation mode and, unless the
    /// mode is <see cref="DocumentationMode.None"/>, which no host passes to a code fix, that the code fix and Fix All turn
    /// the source into the fixed source, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text, with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup for every diagnostic that stays</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="iterations">The number of passes the fix takes, or <see langword="null"/> for the default</param>
    /// <param name="outputKind">Output kind of the compilation</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyMovedComments(string source,
                                                  string fixedSource,
                                                  DocumentationMode documentationMode,
                                                  int? iterations = null,
                                                  OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary)
    {
        if (documentationMode == DocumentationMode.None)
        {
            await VerifyDiagnostics(source, documentationMode, outputKind);
            await VerifyDiagnostics(fixedSource, documentationMode, outputKind);

            return;
        }

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         test =>
                         {
                             test.TestState.OutputKind = outputKind;
                             test.FixedState.MarkupHandling = MarkupMode.Allow;
                             test.NumberOfIncrementalIterations = iterations;
                             test.NumberOfFixAllIterations = iterations;
                             test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode));
                         });
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        M(); {|#0:/// first|}
                                        M(); {|#1:/** second */|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         /// first
                                         M();
                                         /** second */
                                         M();
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode, fixedCode, Diagnostics(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
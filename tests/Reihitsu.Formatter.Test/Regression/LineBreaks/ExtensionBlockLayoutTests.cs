using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the layout of a C# 14 extension block: its braces start their own lines, the first token behind its
/// opening brace starts a new line, an empty block spans two lines, and each of its <c>where</c> clauses starts its own line, as
/// for a class
/// </summary>
[TestClass]
public class ExtensionBlockLayoutTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the extension-block example of FMT-BREAK-002: braces that share a line with the header, with the members, or with
    /// both start their own lines, and the members start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-007")]
    public void ExtensionBlockBracesStartTheirOwnLines()
    {
        const string input = """
                             static class E
                             {
                                 extension(string s) { public int Len => s.Length; }

                                 extension(int value) {
                                     public int Twice => value * 2;
                                     public int Thrice => value * 3; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(string s)
                                    {
                                        public int Len => s.Length;
                                    }

                                    extension(int value)
                                    {
                                        public int Twice => value * 2;

                                        public int Thrice => value * 3;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the empty-block example of FMT-BREAK-002: an empty extension block written on one line spans two lines and keeps
    /// its braces, which FMT-STRUCT-017 does not turn into a semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void EmptyExtensionBlockSpansTwoLines()
    {
        const string input = """
                             static class E
                             {
                                 extension(long value) { }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(long value)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty extension block whose opening brace shares the header's line gets that brace on a line of its own,
    /// and that an empty block whose braces already start their own lines stays as written instead of becoming a semicolon
    /// declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void EmptyExtensionBlockOverTwoLinesKeepsItsBraces()
    {
        const string input = """
                             static class E
                             {
                                 extension(long value) {
                                 }

                                 extension(short value)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(long value)
                                    {
                                    }

                                    extension(short value)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the opening brace of an empty extension block stays on the brace's line, and the closing
    /// brace starts the next line, as for an empty enum
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-003")]
    public void CommentInsideEmptyExtensionBlockStaysBehindItsOpeningBrace()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) { /* c */ }

                                 extension(long value) { // c
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    { /* c */
                                    }

                                    extension(long value)
                                    { // c
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment between an extension block's header and its opening brace stays where it is and the brace starts
    /// the next line, for a block comment on the header line and for an end-of-line comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-003")]
    public void CommentBetweenHeaderAndOpeningBraceStaysOnTheHeaderLine()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) /* c */ { public int Twice => value * 2; }

                                 extension(long value) // c
                                 { public long Twice => value * 2; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value) /* c */
                                    {
                                        public int Twice => value * 2;
                                    }

                                    extension(long value) // c
                                    {
                                        public long Twice => value * 2;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind an extension block's opening brace stays on the brace's line, and that a block comment
    /// in front of the closing brace stays behind the last member while the closing brace starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-003")]
    public void CommentsBehindOpeningBraceAndInFrontOfClosingBraceStayOnTheirLines()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) { // c
                                     public int Twice => value * 2; }

                                 extension(long value) { /* c */ public long Twice => value * 2; /* d */ }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    { // c
                                        public int Twice => value * 2;
                                    }

                                    extension(long value)
                                    { /* c */
                                        public long Twice => value * 2; /* d */
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment in front of an extension block's opening brace and one in front of its closing
    /// brace stay on their lines while the braces start their own lines, as for a class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void DelimitedDocumentationCommentsNextToTheBracesStayOnTheirLines()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) /** c */ { public int Twice => value * 2; }

                                 extension(long value) { public long Twice => value * 2; /** d */ }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value) /** c */
                                    {
                                        public int Twice => value * 2;
                                    }

                                    extension(long value)
                                    {
                                        public long Twice => value * 2; /** d */
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an extension block's braces start their own lines when an <c>#if</c> group follows the opening brace and
    /// when a <c>#pragma</c> stands in front of the closing brace, and that the directives stay where they are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void DirectivesNextToTheBracesStayWhereTheyAre()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) {
                             #if DEBUG
                                     public int Twice => value * 2;
                             #endif
                                 }

                                 extension(long value) { public long Twice => value * 2;
                             #pragma warning disable CS0168
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                #if DEBUG
                                        public int Twice => value * 2;
                                #endif
                                    }

                                    extension(long value)
                                    {
                                        public long Twice => value * 2;
                                #pragma warning disable CS0168
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening brace of an extension block that holds a region starts its own line, and the region is formatted
    /// as in a class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void ExtensionBlockHoldingARegionGetsItsOpeningBraceOnItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) {
                                     #region R
                                     public int Twice => value * 2;
                                     #endregion
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        #region R

                                        public int Twice => value * 2;

                                        #endregion // R
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the braces of an extension block with three members on one line start their own lines, so the closing brace
    /// leaves the last member's line and not the first's or the middle one's
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-007")]
    public void ExtensionBlockWithThreeMembersOnOneLineIsLaidOut()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) { public int A => value; public int B => value * 2; public int C => value * 3; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int A => value;

                                        public int B => value * 2;

                                        public int C => value * 3;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a documentation comment that leads the first member of an extension block starts the line behind the
    /// opening brace, which starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void DocumentedFirstMemberStartsTheLineBehindTheOpeningBrace()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) {
                                     /// <summary>D</summary>
                                     public int D => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        /// <summary>
                                        /// D
                                        /// </summary>
                                        public int D => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two extension blocks written on one line are split, and each gets its braces on their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-007")]
    public void TwoExtensionBlocksOnOneLineAreEachLaidOut()
    {
        const string input = """
                             static class E
                             {
                                 extension(long value) { public long D => value; } extension(short value) { public int D => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(long value)
                                    {
                                        public long D => value;
                                    }

                                    extension(short value)
                                    {
                                        public int D => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind an extension block's closing brace stays behind that brace once it starts its
    /// own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void CommentBehindTheClosingBraceStaysBehindIt()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) { public int D => value; } // c
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int D => value;
                                    } // c
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a one-line extension block followed by a semicolon loses the semicolon and gets its braces on their own
    /// lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-STRUCT-031")]
    public void OneLineExtensionBlockFollowedByASemicolonIsLaidOut()
    {
        const string input = """
                             static class E
                             {
                                 extension(int value) { public int D => value; };
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int D => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the braces of an extension block whose receiver has no name and whose member is static start their own
    /// lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void ExtensionBlockWithoutReceiverNameIsLaidOut()
    {
        const string input = """
                             static class E
                             {
                                 extension(int) { public static int Zero => 0; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int)
                                    {
                                        public static int Zero => 0;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a static class written on one line at the top level of a file gets the braces of the extension block inside
    /// it on their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void ExtensionBlockInsideAOneLineClassIsLaidOut()
    {
        const string input = """
                             static class E { extension(int value) { public int D => value; } }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int D => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the braces of an extension block inside a class in a file-scoped namespace start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void ExtensionBlockInsideAFileScopedNamespaceIsLaidOut()
    {
        const string input = """
                             namespace N;

                             static class E { extension(int value) { public int D => value; } }
                             """;
        const string expected = """
                                namespace N;

                                static class E
                                {
                                    extension(int value)
                                    {
                                        public int D => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the braces of an extension block inside a class in a block namespace start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void ExtensionBlockInsideABlockNamespaceIsLaidOut()
    {
        const string input = """
                             namespace N
                             {
                                 static class E
                                 {
                                     extension(int value) { public int D => value; }
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    static class E
                                    {
                                        extension(int value)
                                        {
                                            public int D => value;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the extension-block example of FMT-BREAK-023: each <c>where</c> clause of an extension block starts its own line,
    /// one level deeper than the header, and its braces are placed as FMT-BREAK-002 states
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-023")]
    public void ExtensionBlockConstraintClausesStartTheirOwnLines()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T value)where T : class { public T Get => value; }

                                 extension<T, U>((T, U) pair) where T : class where U : struct
                                 {
                                     public T First => pair.Item1;
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value)
                                        where T : class
                                    {
                                        public T Get => value;
                                    }

                                    extension<T, U>((T, U) pair)
                                        where T : class
                                        where U : struct
                                    {
                                        public T First => pair.Item1;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>where</c> clause behind a block comment on an extension block's header line starts its own line, and
    /// the comment stays behind the parameter list, as for a class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClauseBehindABlockCommentStartsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T value) /* c */ where T : class { public T Get => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value) /* c */
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>where</c> clause that starts the line behind an end-of-line comment moves one level deeper than the
    /// extension block's header, and the opening brace glued to it starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClauseBehindAnEndOfLineCommentKeepsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T[] values) // c
                                 where T : struct { public int Count => values.Length; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T[] values) // c
                                        where T : struct
                                    {
                                        public int Count => values.Length;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>where</c> clause behind a <c>#pragma</c> directive keeps its own line, one level deeper than the
    /// extension block's header, and the directive stays where it is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClauseBehindADirectiveKeepsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T value)
                                 #pragma warning disable CS0168
                                 where T : class { public T Get => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value)
                                #pragma warning disable CS0168
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>where</c> clause behind a <c>/** */</c> comment on an extension block's header line starts its own
    /// line, as for a class, while the comment stays on the header line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClauseBehindADelimitedDocumentationCommentStartsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T value) /** e */ where T : class { public T Get => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value) /** e */
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>where</c> clause that already starts its own line keeps it while the opening brace glued behind it
    /// starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public void OpeningBraceGluedToAConstraintClauseStartsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(T value)
                                     where T : notnull { public int X => 1; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value)
                                        where T : notnull
                                    {
                                        public int X => 1;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>where</c> clause of an extension block whose parameter list is wrapped starts its own line once the
    /// parameter list joins the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClauseBehindAWrappedParameterListStartsItsOwnLine()
    {
        const string input = """
                             static class E
                             {
                                 extension<T>(
                                     T value) where T : class { public T Get => value; }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T>(T value)
                                        where T : class
                                    {
                                        public T Get => value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>where</c> clauses of an extension block declared with a semicolon start their own lines, as for a
    /// type declared with a semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public void ConstraintClausesOfASemicolonExtensionBlockStartTheirOwnLines()
    {
        const string input = """
                             static class E
                             {
                                 extension<T, U>((T, U) pair) where T : class where U : struct;
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<T, U>((T, U) pair)
                                        where T : class
                                        where U : struct;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
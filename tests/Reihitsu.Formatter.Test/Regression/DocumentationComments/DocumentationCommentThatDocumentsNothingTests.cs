using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a <c>///</c> or <c>/** */</c> comment that documents nothing: it stays behind the code it was
/// written behind, with its text as written, and the code around it is laid out as around an ordinary comment there
/// </summary>
[TestClass]
public class DocumentationCommentThatDocumentsNothingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-DOC-003: comments of both forms behind statements stay, with their text and the columns of
    /// their later lines, also when another statement follows
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    public void CommentsBehindStatementsStayAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++; ///<summary>x</summary>
                                     a--; /// one
                                          /// two
                                     a++; /** three */
                                     a--;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the later lines of a run of <c>///</c> lines keep their columns when the code in front of the comment is
    /// indented
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    public void LaterLinesKeepTheirColumnsWhenTheCodeIsIndented()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                 a++; /// one
                                 /// two
                                 a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// one
                                    /// two
                                        a--;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: comments behind a using directive, a field, an accessor list, a parameter's comma,
    /// a brace, statements, an argument's comma, and a query clause stay, also where the clause
    /// behind the comment starts a line, while one that documents a field starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    public void CommentsStayOnTheirLineUnlessTheyDocumentADeclaration()
    {
        // Arrange
        const string input = """
                             using System; /// a
                             using System.Linq;

                             class C
                             {
                                 int _a; /// documents _b
                                 int _b;

                                 int _c; /// detached
                                 // note
                                 /// documents _d
                                 int _d;

                                 int P { get; } /** e */ = 1;

                                 int N(int a, /** f */ int b)
                                 { /// g
                                     var x = 1; /// h
                                     var y = 2; /** i */
                                     x = N(x, /** j */ y);

                                     return N(x, /// k
                                              y);
                                 }

                                 object Q(int[] xs)
                                 {
                                     return from x in xs where (x > 0) /** l */ select x;
                                 }
                             }
                             """;
        const string expected = """
                                using System; /// a
                                using System.Linq;

                                class C
                                {
                                    int _a;

                                    /// documents _b
                                    int _b;

                                    int _c; /// detached

                                    // note
                                    /// documents _d
                                    int _d;

                                    int P { get; } /** e */ = 1;

                                    int N(int a, /** f */ int b)
                                    { /// g
                                        var x = 1; /// h
                                        var y = 2; /** i */
                                        x = N(x, /** j */ y);

                                        return N(x, /// k
                                                 y);
                                    }

                                    object Q(int[] xs)
                                    {
                                        return from x in xs
                                               where (x > 0) /** l */
                                               select x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: where the token behind the comment starts a new line, the line break goes between
    /// the comment and that token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    public void CodeBehindTheCommentStartsANewLine()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.IO; /** a */ using System.Linq;

                             class C
                             {
                                 [Obsolete] /** b */ int P { get { return 1; } /** c */ set { } }

                                 void M(int a) { /** d */ a++; /** e */ a--; }

                                 void N(int a)
                                 {
                                     if (a > 0)
                                     {
                                         a++;
                                     } /** f */ else
                                     {
                                         a--;
                                     }

                                     while (a > 0) /** g */ a--;
                                     if (a < 0) a++; /** h */
                                     if (a < 1) return; /** i */ a--;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.IO; /** a */
                                using System.Linq;

                                class C
                                {
                                    [Obsolete] /** b */
                                    int P
                                    {
                                        get => 1; /** c */
                                        set
                                        {
                                        }
                                    }

                                    void M(int a)
                                    { /** d */
                                        a++; /** e */
                                        a--;
                                    }

                                    void N(int a)
                                    {
                                        if (a > 0)
                                        {
                                            a++;
                                        } /** f */
                                        else
                                        {
                                            a--;
                                        }

                                        while (a > 0) /** g */
                                        {
                                            a--;
                                        }

                                        if (a < 0)
                                        {
                                            a++; /** h */
                                        }

                                        if (a < 1)
                                        {
                                            return; /** i */
                                        }

                                        a--;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: the author's blank line behind the comment stays, one that a requirement asks for
    /// goes behind the comment, and none is inserted in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    public void BlankLinesBehindTheCommentAreDecidedAsBehindAnOrdinaryComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++; /// one

                                     a--;
                                     /* two */ /// three
                                     a++;
                                     a--; /// four
                                     return;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// one

                                        a--;

                                        /* two */ /// three
                                        a++;
                                        a--; /// four

                                        return;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: an accessor block with a documentation comment in front of its closing brace keeps
    /// its braces, and one with the comment behind that brace is converted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-STRUCT-012")]
    public void AccessorBlockWithTheCommentInFrontOfItsClosingBraceIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int P { get { return 1; /** x */ } set { } }

                                 int Q { get { return 1; } /** y */ set { } }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int P
                                    {
                                        get
                                        {
                                            return 1; /** x */
                                        }
                                        set
                                        {
                                        }
                                    }

                                    int Q
                                    {
                                        get => 1; /** y */
                                        set
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: several spaces in front of a comment in a gap on one line become one, those in
    /// front of a comment that ends its line stay, and a comment that touches code gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void WhitespaceInFrontOfTheCommentBecomesOneSpaceInAGapOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void N(int a, int b)
                                 {
                                     N(1,    /** x */ 2);
                                     N(1    /** y */, 2);
                                     N(1,/** z */ 2);
                                     a++;    /** e */
                                     a++;    /** f */ a--;
                                     a++;/** g */
                                     a--;/// h
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        N(1, /** x */ 2);
                                        N(1 /** y */, 2);
                                        N(1, /** z */ 2);
                                        a++;    /** e */
                                        a++;    /** f */
                                        a--;
                                        a++; /** g */
                                        a--; /// h
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-015: a get-only property keeps its accessor list when a comment in front of the list's
    /// closing brace would otherwise document the next member, and is converted with the comment behind that brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-015")]
    [Requirement("FMT-STRUCT-015")]
    public void GetOnlyPropertyWithTheCommentInFrontOfItsClosingBraceIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int A { get { return 1; } /** s */ }

                                 int B { get { return 1; } } /** t */
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int A
                                    {
                                        get => 1; /** s */
                                    }

                                    int B => 1; /** t */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a get-only indexer keeps its accessor list when a comment in front of the list's closing brace would otherwise
    /// document the next member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-DOC-015")]
    [Requirement("FMT-STRUCT-015")]
    public void GetOnlyIndexerWithTheCommentInFrontOfItsClosingBraceIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int this[int i] { get { return i; } /** s */ }

                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int i]
                                    {
                                        get => i; /** s */
                                    }

                                    int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-007: the blank line below several comments behind a brace, and below one <c>///</c>
    /// comment that documents nothing, is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    public void BlankLineBelowCommentsBehindABraceIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             { /* a */ // b

                                 int _x;

                                 void M(int a)
                                 { /** a */ /* b */

                                     a++;
                                 }

                                 void N(int a)
                                 { /// a

                                     a++;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                { /* a */ // b
                                    int _x;

                                    void M(int a)
                                    { /** a */ /* b */
                                        a++;
                                    }

                                    void N(int a)
                                    { /// a
                                        a++;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-010: a comment behind the brace of a type without members needs no blank line above
    /// the region directive, and the author's blank line below a comment behind a statement or inside a chain stays, collapsed
    /// to one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-BLANK-014")]
    public void BlankLineBelowACommentIsRemovedBehindABraceAndKeptBehindAStatementAndInAChain()
    {
        // Arrange
        const string input = """
                             class C
                             { /** Doc */

                                 #region A

                                 #endregion // A
                             }

                             class D
                             {
                                 object M(string s, int a)
                                 {
                                     a++; /// x


                                     a--;

                                     return s.Trim() /// y

                                             .Trim();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                { /** Doc */
                                    #region A

                                    #endregion // A
                                }

                                class D
                                {
                                    object M(string s, int a)
                                    {
                                        a++; /// x

                                        a--;

                                        return s.Trim() /// y

                                                .Trim();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-012: a comment behind a statement gets no blank line above it, and the blank line in
    /// front of a <c>return</c> goes behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-012")]
    [Requirement("FMT-BLANK-001")]
    public void CommentGetsNoBlankLineAboveIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++; /** stray */
                                     a--;
                                     a++; /// stray

                                     a--;
                                     a++; /// stray
                                     return;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /** stray */
                                        a--;
                                        a++; /// stray

                                        a--;
                                        a++; /// stray

                                        return;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-SPACE-014: runs of whitespace in front of a comment and between two comments become one
    /// space, and a comment that touches code gets one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void SpacesBetweenTwoCommentsAreCollapsed()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void N(int a, int b)
                                 {
                                     N(1,    /** x */ 2);
                                     N(1    /** p */    /** q */, 2);
                                     N(1 /* c */    /** r */, 2);
                                     N(1,/** z */ 2);
                                     a++;    /** e */
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void N(int a, int b)
                                    {
                                        N(1, /** x */ 2);
                                        N(1 /** p */ /** q */, 2);
                                        N(1 /* c */ /** r */, 2);
                                        N(1, /** z */ 2);
                                        a++;    /** e */
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-SPACE-045: the token behind a delimited comment behind an opening parenthesis or a label's
    /// colon gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("FMT-SPACE-042")]
    public void CodeBehindACommentBehindAnOpeningParenthesisOrALabelGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(/** c */int a)
                                 {
                                     M(/** d */a);
                                     L: /** e */M(1);

                                     return M( /** f */  1);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(/** c */ int a)
                                    {
                                        M(/** d */ a);
                                        L: /** e */ M(1);

                                        return M( /** f */ 1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-026: a comment behind a braced statement stays behind it inside the braces, and one
    /// behind the header stays behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-026")]
    public void BracesAreInsertedAroundTheStatementTheCommentTrails()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     if (a) M(a); /** x */ M(a);
                                     if (a) /** y */ M(a); /// z
                                     else M(a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a)
                                        {
                                            M(a); /** x */
                                        }

                                        M(a);

                                        if (a) /** y */
                                        {
                                            M(a); /// z
                                        }
                                        else
                                        {
                                            M(a);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-SWITCH-007: a comment behind the last statement of an inserted section block stays inside
    /// the block, and one behind the <c>break</c> stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-007")]
    public void SwitchSectionBracesKeepTheCommentBehindTheStatementItTrails()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             A();
                                             A(); /** a */ break;
                                         case 2:
                                             A();
                                             A(); /// b
                                             break; /// c
                                         default:
                                             A();
                                             A();
                                             return; /** d */ }
                                 }

                                 void A()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    A(); /** a */
                                                }
                                                break;

                                            case 2:
                                                {
                                                    A();
                                                    A(); /// b
                                                }
                                                break; /// c

                                            default:
                                                {
                                                    A();
                                                    A();

                                                    return; /** d */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the final line break of a file goes behind a <c>///</c> comment that ends the file, as behind a <c>//</c>
    /// comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-CLEAN-005")]
    public void FinalLineBreakBehindASingleLineCommentIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _x;
                             } /// x

                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                } /// x
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited comment that spans lines behind a brace, a statement, and an argument's comma stays there and
    /// keeps the columns of its later lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    public void MultiLineCommentBehindAStatementAndABraceKeepsItsLaterLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, int b)
                                 { /** one
                                   two */
                                     a++; /** three
                                   four */

                                     return M(a, /** five
                                   six */
                                              b);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an argument list wrapped by the maximum line length breaks its line behind the comment, not in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    public void CommentInTheGapOfAWrappedArgumentStaysInFrontOfTheLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int firstArgumentWithAQuiteLongName, int secondArgumentWithAQuiteLongName, int thirdArgumentWithAQuiteLongName)
                                 {
                                     return M(firstArgumentWithAQuiteLongName + firstArgumentWithAQuiteLongName, /** x */ secondArgumentWithAQuiteLongName + secondArgumentWithAQuiteLongName, thirdArgumentWithAQuiteLongName);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int firstArgumentWithAQuiteLongName, int secondArgumentWithAQuiteLongName, int thirdArgumentWithAQuiteLongName)
                                    {
                                        return M(firstArgumentWithAQuiteLongName + firstArgumentWithAQuiteLongName, /** x */
                                                 secondArgumentWithAQuiteLongName + secondArgumentWithAQuiteLongName,
                                                 thirdArgumentWithAQuiteLongName);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment written without a space gets one on each side on which it touches code, behind a statement, in an
    /// argument list, next to a brace, and behind a using directive, and none in front of a comma or behind an opening parenthesis
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-SPACE-046")]
    public void CommentThatTouchesCodeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             using System;/// a
                             using System.IO;/** b */
                             using System.Linq;/** c */using System.Text;/// d

                             namespace N;

                             class C
                             {
                                 int M(int a, int b)
                                 {/// e
                                     a++;/// f
                                     a--;/** g */
                                     M(1/** h */, 2);
                                     M(a,/// i
                                       b/** j */);
                                     M(/** k */a, b);

                                     if (a > 0)
                                     {/** l */a++;
                                     }/** m */else
                                     {
                                         a--;/** n */}

                                     return a;
                                 }/// o
                             }/** p */
                             """;
        const string expected = """
                                using System; /// a
                                using System.IO; /** b */
                                using System.Linq; /** c */
                                using System.Text; /// d

                                namespace N;

                                class C
                                {
                                    int M(int a, int b)
                                    { /// e
                                        a++; /// f
                                        a--; /** g */
                                        M(1 /** h */, 2);
                                        M(a, /// i
                                          b /** j */);
                                        M(/** k */ a, b);

                                        if (a > 0)
                                        { /** l */
                                            a++;
                                        } /** m */
                                        else
                                        {
                                            a--; /** n */
                                        }

                                        return a;
                                    } /// o
                                } /** p */
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that starts with <c>/***</c> is no documentation comment: it detaches the <c>///</c> comment behind the
    /// field from the documentation of the next one, so that comment stays behind the field and keeps its text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("SHARED-TOUCH-001")]
    public void CommentInFrontOfAThreeStarCommentStaysAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _a; ///x
                                 /*** y ***/
                                 ///z
                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _a; ///x

                                    /*** y ***/
                                    /// z
                                    int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
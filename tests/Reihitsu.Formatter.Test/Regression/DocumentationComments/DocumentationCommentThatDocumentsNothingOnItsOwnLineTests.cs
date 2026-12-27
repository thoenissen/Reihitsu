using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests of a <c>///</c> or <c>/** */</c> comment that documents nothing and stands on a line of its own or in front of
/// the code of its line: its text stays as written and the blank lines around it are those of an ordinary comment, while the
/// documentation of a declaration next to it is laid out as before
/// </summary>
[TestClass]
public class DocumentationCommentThatDocumentsNothingOnItsOwnLineTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-DOC-003: in front of a statement and behind an attribute list the text stays as written, and the
    /// documentation of a field is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-005")]
    [Requirement("FMT-DOC-008")]
    public void SpecExampleTextOfCommentsOnTheirOwnLineStaysAsWritten()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                     ///w
                                     a--;

                                     ///<summary>Local.</summary>
                                     a++;

                                     /// <summary>One.</summary><remarks>Two
                                     /// three</remarks>
                                     a--;
                                 }

                                 [Obsolete]

                                 /// <summary>Behind the attribute list.</summary>
                                 void A()
                                 {
                                 }

                                 ///<summary>Documents _b.</summary>
                                 int _b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        ///w
                                        a--;

                                        ///<summary>Local.</summary>
                                        a++;

                                        /// <summary>One.</summary><remarks>Two
                                        /// three</remarks>
                                        a--;
                                    }

                                    [Obsolete]

                                    /// <summary>Behind the attribute list.</summary>
                                    void A()
                                    {
                                    }

                                    /// <summary>
                                    /// Documents _b.
                                    /// </summary>
                                    int _b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-003: in front of a local function, an end tag behind the last content line, a wrapped inline
    /// element, and an element directly behind another one stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("SHARED-COMMENT-001")]
    public void SpecExampleElementsOfACommentInFrontOfALocalFunctionStayAsWritten()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     L();

                                     /// <summary>Runs.</summary><remarks>
                                     /// Text <b>bold
                                     /// still bold</b>
                                     /// Last line.</remarks>
                                     void L()
                                     {
                                     }
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the local function: the same elements in front of a method are laid out, and a wrapped inline element
    /// keeps its line breaks there as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-016")]
    [Requirement("FMT-DOC-017")]
    [Requirement("FMT-DOC-020")]
    public void ElementsOfTheSameCommentInFrontOfAMethodAreLaidOut()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>Runs.</summary><remarks>
                                 /// Text <b>bold
                                 /// still bold</b>
                                 /// Last line.</remarks>
                                 void L()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs.
                                    /// </summary>
                                    /// <remarks>
                                    /// Text <b>bold
                                    /// still bold</b>
                                    /// Last line.
                                    /// </remarks>
                                    void L()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-014: above and below a comment on a line of its own the blank lines of an ordinary comment stand,
    /// and a <c>/** */</c> comment that shares its line with code is glued to that code
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-BLANK-018")]
    public void SpecExampleBlankLinesAroundCommentsOnTheirOwnLine()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;
                                     /// one


                                     a--;
                                     /** two */ a++;

                                     if (a > 0)
                                     {
                                         a--;

                                     /** three */ }
                                 }

                                 int _a;

                                 /** documents _b */

                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        /// one

                                        a--;
                                        /** two */ a++;

                                        if (a > 0)
                                        {
                                            a--;
                                        /** three */ }
                                    }

                                    int _a;

                                    /** documents _b */
                                    int _b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-010: the author's blank line stays below comments that document nothing and goes in front of a
    /// closing brace and below the comment that documents a field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-BLANK-014")]
    [Requirement("FMT-BLANK-020")]
    public void SpecExampleBlankLineBelowCommentsOnTheirOwnLineStays()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                     /** x */


                                     a--;

                                     /// first

                                     /// second
                                     a--;

                                     /// last

                                 }

                                 [Obsolete]

                                 /** z */

                                 void A()
                                 {
                                 }

                                 int N(int a,

                                       /** v */

                                       int b)
                                 {
                                     return a + b;
                                 }

                                 /** documents _b */

                                 int _b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        /** x */

                                        a--;

                                        /// first

                                        /// second
                                        a--;

                                        /// last
                                    }

                                    [Obsolete]

                                    /** z */

                                    void A()
                                    {
                                    }

                                    int N(int a,

                                          /** v */

                                          int b)
                                    {
                                        return a + b;
                                    }

                                    /** documents _b */
                                    int _b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-010: a comment an ordinary comment separates from the documentation of a field documents nothing,
    /// so the blank line below it stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-COMMENT-001")]
    public void SpecExampleBlankLineBelowDetachedCommentStays()
    {
        const string input = """
                             class C
                             {
                                 int _a;

                                 /// detached

                                 // note
                                 /// b

                                 int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _a;

                                    /// detached

                                    // note
                                    /// b
                                    int _b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-018: a <c>/** */</c> comment that documents nothing is glued to a method behind its attribute list,
    /// a statement, an argument, a closing brace, and an <c>else</c>, and the documentation of a field is separated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-018")]
    [Requirement("FMT-BLANK-011")]
    public void SpecExampleBlankLineAboveCommentThatSharesItsLineWithCode()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete]
                                 /** x */ void M(int a)
                                 {
                                     a++;
                                     /** y */ a--;
                                     N(a,
                                       /** z */ 2);

                                     if (a > 0)
                                     {
                                         a++;

                                     /** b */ }

                                     /** e */ else
                                     {
                                         a--;
                                     }

                                     a++;

                                     /** f */ a--;
                                 }

                                 void N(int a, int b)
                                 {
                                 }

                                 int _a;
                                 /** documents _b */ int _b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    /** x */ void M(int a)
                                    {
                                        a++;
                                        /** y */ a--;
                                        N(a,
                                          /** z */ 2);

                                        if (a > 0)
                                        {
                                            a++;
                                        /** b */ }
                                        /** e */ else
                                        {
                                            a--;
                                        }

                                        a++;

                                        /** f */ a--;
                                    }

                                    void N(int a, int b)
                                    {
                                    }

                                    int _a;

                                    /** documents _b */ int _b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line is inserted above a <c>///</c> comment below a statement whose own comment stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-DOC-014")]
    public void BlankLineIsInsertedAboveCommentBelowACommentBehindCode()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++; // one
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
                                        a++; // one

                                        /// two
                                        a--;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the lines of a <c>///</c> comment on a line of its own are moved to the column of the code, with their text as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-INDENT-034")]
    public void LinesOfAMisplacedCommentAreAlignedWithTheirTextAsWritten()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                   ///<summary>One
                                         /// two</summary>
                                     a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        ///<summary>One
                                        /// two</summary>
                                        a--;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every kind of content the layout of documentation would change stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    public void TextThatTheLayoutOfDocumentationWouldChangeStaysAsWritten()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                     ///no space
                                     /// <remarks>
                                     ///
                                     /// one
                                     /// </remarks>
                                     /// <c>x</c> <summary>y</summary>
                                     a--;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment in front of a namespace and one at the end of the file keep their text and the blank lines around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-BLANK-010")]
    public void TextInFrontOfANamespaceAndAtTheEndOfTheFileStaysAsWritten()
    {
        const string input = """
                             /// <summary>head</summary>

                             namespace N
                             {
                                 class C
                                 {
                                     int _a;
                                 }
                             }

                             ///<summary>end</summary>
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment on several lines gets one blank line above it and keeps the one below it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-BLANK-011")]
    public void BlankLinesAroundADelimitedCommentOnSeveralLinesAreThoseOfAnOrdinaryComment()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;
                                     /** one
                                       * two */


                                     a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        /** one
                                          * two */

                                        a--;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
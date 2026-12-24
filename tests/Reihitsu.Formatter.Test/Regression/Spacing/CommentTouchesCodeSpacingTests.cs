using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space between a comment and the code it touches: exactly one, unless the comment may touch
/// the token on that side
/// </summary>
[TestClass]
public class CommentTouchesCodeSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment that touches code gets one space on each such side, in every gap of the
    /// file, and whitespace that is there stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleCommentThatTouchesCodeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             using System;// a

                             /* b */class C// c
                             {
                                 int _x;// d

                                 ~/* e */C()
                                 {
                                 }

                                 int M(int a, int b)
                                 {
                                     int x = 1;// f
                                     int y = 2;    // wide
                                     x = a/* g */+ b;
                                     M(a/* h */, b);
                                     M(a,/* i */b);
                                     M(a,// j
                                       b/* k */);
                                     M( /* l */ a, b/* m *//* n */);
                                     /* o */M(a, b);
                                     int[] v = new[] {/* p */1/* q */};

                                     switch (x)
                                     {
                                         case 1/* r */:// s
                                             M(a, b);
                                             break;
                                     }

                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System; // a

                                /* b */ class C // c
                                {
                                    int _x; // d

                                    ~/* e */ C()
                                    {
                                    }

                                    int M(int a, int b)
                                    {
                                        int x = 1; // f
                                        int y = 2;    // wide
                                        x = a /* g */ + b;
                                        M(a /* h */, b);
                                        M(a, /* i */ b);
                                        M(a, // j
                                          b /* k */);
                                        M( /* l */ a, b /* m *//* n */);
                                        /* o */ M(a, b);

                                        int[] v = new[] { /* p */ 1 /* q */ };

                                        switch (x)
                                        {
                                            case 1 /* r */: // s
                                                M(a, b);
                                                break;
                                        }

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: whitespace next to a comment is decided as in every other gap, and a comment that
    /// documents a declaration may touch it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-SPACE-013")]
    public void SpecExampleWhitespaceThatIsThereIsDecidedByTheOtherRules()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _a;

                                 /** documents */int _b;

                                 void M(int a, string s)
                                 {
                                     s = s /* c */ .Trim();
                                     M(a /* c */ , s);
                                     s = $"{a /* c */ :N2}";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _a;

                                    /** documents */int _b;

                                    void M(int a, string s)
                                    {
                                        s = s /* c */.Trim();
                                        M(a /* c */, s);
                                        s = $"{a /* c */ :N2}";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that documents no declaration gets its spaces in front of an operator, in an
    /// argument list, and behind a statement, where it stays on its line, and behind it where it starts a line in front of a local
    /// function
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-DOC-014")]
    public void CommentOfDocumentationStyleInsideCodeGetsItsSpaces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     a = a/** c */+b;
                                     M(/** c */a, b);
                                     M(a, b);/** c */a = b;

                                     /** c */void L()
                                     {
                                     }

                                     L();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        a = a /** c */ + b;
                                        M(/** c */ a, b);
                                        M(a, b); /** c */
                                        a = b;

                                        /** c */ void L()
                                        {
                                        }

                                        L();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty comment, a comment of asterisks, a comment with four slashes, and each outer side of three
    /// comments in one gap get their space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-001")]
    public void EveryKindOfOrdinaryCommentGetsItsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     a = b;/**/
                                     a = b;/***/
                                     a = b;//// four
                                     a = b;/* one *//* two */
                                     a = b;/* one */// two
                                     a = a/* 1 *//* 2 *//* 3 */+ b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        a = b; /**/
                                        a = b; /***/
                                        a = b; //// four
                                        a = b; /* one *//* two */
                                        a = b; /* one */// two
                                        a = a /* 1 *//* 2 *//* 3 */ + b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment in a hole gets its spaces in a verbatim string over several lines and in raw strings, whose
    /// braces it may touch, and that comment-looking text outside the holes and in other literals stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-003")]
    public void CommentInAHoleOfEveryKindOfInterpolatedStringGetsItsSpace()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var r = $"""{/* c */a/* d */} a/* t */b""";
                                     var s = $$""" {{/* c */a/* d */}} """;
                                     var t = $@"x {
                                         /* c */a/* d */}";
                                     var u = "x;// c" + @"a/* c */b" + $"{a}/* c */{b}";
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var r = $"""{/* c */ a /* d */} a/* t */b""";
                                        var s = $$""" {{/* c */ a /* d */}} """;
                                        var t = $@"x {
                                            /* c */ a /* d */}";
                                        var u = "x;// c" + @"a/* c */b" + $"{a}/* c */{b}";
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line aligned to a token behind the comment follows the token that the inserted space moves one column
    /// to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-INDENT-029")]
    public void LineAlignedToATokenBehindTheCommentMovesWithIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var x = a/* c */.ToString()
                                                     .Trim();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var x = a /* c */.ToString()
                                                         .Trim();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of a directive and a comment in disabled text stay as written, and that a comment that ends
    /// the line in front of a directive gets its space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-001")]
    public void CommentNextToADirectiveOrInDisabledTextStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     a = b;// n
                             #if NEVER// c
                                     a = b;/* c */a = b;// d
                             #endif// c
                                     b = a;/* m */
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        a = b; // n
                                #if NEVER// c
                                        a = b;/* c */a = b;// d
                                #endif// c
                                        b = a; /* m */
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the first and the last comment of a file get a space only on the side of the code
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-001")]
    public void CommentAtTheEdgeOfTheFileTouchesOnlyCode()
    {
        // Arrange
        const string input = """
                             /* a */class C{// b
                                 int _a;
                             }// c
                             """;
        const string expected = """
                                /* a */ class C
                                { // b
                                    int _a;
                                } // c
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a call that the space makes exactly as long as the maximum line length stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-BREAK-077")]
    public void LineThatTheSpaceMakesAsLongAsTheMaximumStaysOnItsLine()
    {
        AssertRuleResult(InMethod("Register(first/* c */, second);"), InMethod("Register(first /* c */, second);"), maximumLineLength: 40);
    }

    /// <summary>
    /// Verifies the other side of the maximum: a call that is as long as the maximum line length without the space is wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-BREAK-077")]
    public void LineThatTheSpaceMakesLongerThanTheMaximumIsWrapped()
    {
        AssertRuleResult(InMethod("Register(first/* c */, second);"),
                         InMethod("Register(first /* c */,\n                 second);"),
                         maximumLineLength: 39);
    }

    /// <summary>
    /// Verifies that a comment on two lines behind a label gets one space in front of the empty statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-002")]
    public void MultiLineCommentInFrontOfTheEmptyStatementOfALabelGetsItsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     goto K;
                                     K: /* a
                                           b */;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        goto K;
                                        K: /* a
                                              b */ ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Wraps a statement in a method of a class
    /// </summary>
    /// <param name="statement">The statement, indented from its second line on</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M(int a)\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}
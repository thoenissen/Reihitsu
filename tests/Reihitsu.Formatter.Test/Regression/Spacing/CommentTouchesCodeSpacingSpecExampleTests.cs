using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests of the shared and the neighboring specification examples for the space between a comment and the code it touches: exactly one, unless the comment may touch
/// the token on that side
/// </summary>
[TestClass]
public class CommentTouchesCodeSpacingSpecExampleTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of the comments that touch code: each side on its own, a comment on several lines,
    /// two comments in one gap, and the end of the file
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-001")]
    public void SpecExampleEachSideOfACommentCountsOnItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, int b)
                                 {
                                     a = a/* c */+ b;
                                     a = a /* c */+ b;
                                     a = a/* one *//* two */ + b;
                                     a = a/* one *//* two */+ b;
                                     a = a /* c */ + b;    // wide
                                     /* c */M(a, b);
                                     M(a, b);/* open
                                     close */M(b, a);// c

                                     return a;
                                 }
                             }/* last */
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        a = a /* c */ + b;
                                        a = a /* c */ + b;
                                        a = a /* one *//* two */ + b;
                                        a = a /* one *//* two */ + b;
                                        a = a /* c */ + b;    // wide
                                        /* c */ M(a, b);
                                        M(a, b); /* open
                                        close */ M(b, a); // c

                                        return a;
                                    }
                                } /* last */
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment that starts with <c>/***</c> gets its space in front of a declaration,
    /// and one that documents a declaration gets none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-001")]
    public void SpecExampleCommentThatStartsWithThreeStarsIsNoDocumentation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** documents */int _a;

                                 /*** remark ***/int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** documents */int _a;

                                    /*** remark ***/ int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the brackets and of the empty statement below its label, without the lines of
    /// the gaps the formatter refuses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("FMT-SPACE-042")]
    public void SpecExampleBracketsOnBothSidesOfTheBoundary()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(int a, object o)
                                 {
                                     o = new Dictionary<int, int>
                                         {/* c */[1] = 2 };
                                     M(/* c */(a), o);

                                     goto L;
                                     L:
                                     /* c */;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(int a, object o)
                                    {
                                        o = new Dictionary<int, int>
                                            { /* c */
                                                [1] = 2
                                            };
                                        M(/* c */ (a), o);

                                        goto L;
                                        L:
                                        /* c */ ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the tokens that are usually tight, without the cast, whose gap the formatter
    /// refuses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-003")]
    public void SpecExampleTokenThatIsUsuallyTightMayTouchAComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ~/* c */C()
                                 {
                                 }

                                 void M<T>(int a, int b, object o, string s)
                                     where T : class/* c */?
                                 {
                                     switch (a)
                                     {
                                         case 1/* c */:
                                             break;
                                     }

                                     goto L;
                                     L/* c */: a = b;
                                     s = $"{/* c */a/* d */}";
                                     s = $"{a/* c */:N2}";
                                     s = $"{a/* c */+ b}";
                                     o = o is P/* c */(1, 2);
                                 }
                             }

                             record P(int X, int Y);
                             """;
        const string expected = """
                                class C
                                {
                                    ~/* c */ C()
                                    {
                                    }

                                    void M<T>(int a, int b, object o, string s)
                                        where T : class /* c */?
                                    {
                                        switch (a)
                                        {
                                            case 1 /* c */:
                                                break;
                                        }

                                        goto L;
                                        L /* c */: a = b;
                                        s = $"{/* c */ a /* d */}";
                                        s = $"{a /* c */:N2}";
                                        s = $"{a /* c */ + b}";
                                        o = o is P /* c */(1, 2);
                                    }
                                }

                                record P(int X, int Y);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a comma that takes no space next to code gets one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-004")]
    [Requirement("FMT-SPACE-008")]
    public void SpecExampleCommentBehindACompactCommaGetsItsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, object o, string s)
                                 {
                                     s = $"{a,/* c */5}";
                                     s = $"{a/* c */,5}";
                                     o = typeof(int[,/* c */]);
                                     o = typeof(int[/* c */,/* d */,]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, object o, string s)
                                    {
                                        s = $"{a, /* c */ 5}";
                                        s = $"{a /* c */,5}";
                                        o = typeof(int[, /* c */]);
                                        o = typeof(int[/* c */, /* d */,]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: behind a comma that takes no space next to code, one space stands on each side of
    /// a comment, and in front of the comma none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleCommentMakesACompactCommaAnOrdinaryOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, object o, string s)
                                 {
                                     s = $"{a,/* c */ 5}|{a, /* d */5}|{a , 5}";
                                     o = typeof(int[,/* c */]);
                                     o = typeof(int[,  /* c */ ,]);
                                     o = typeof(int[/* c */ , ,]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, object o, string s)
                                    {
                                        s = $"{a, /* c */ 5}|{a, /* d */ 5}|{a,5}";
                                        o = typeof(int[, /* c */]);
                                        o = typeof(int[, /* c */,]);
                                        o = typeof(int[/* c */,,]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment, which the token behind the comma carries, gets one space in front of it like any other
    /// comment behind a comma that takes no space next to code, whether the author wrote none or several
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void DocumentationCommentMakesACompactCommaAnOrdinaryOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     o = typeof(int[,/** c */]);
                                     o = typeof(int[,   /** c */]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        o = typeof(int[, /** c */]);
                                        o = typeof(int[, /** c */]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: in a gap with a line break behind such a comma, the whitespace stays and only a
    /// comment that touches the comma gets its space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    [Requirement("FMT-SPACE-001")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleWhitespaceOfAGapWithALineBreakBehindACompactCommaStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     o = typeof(int[,   // c
                                         ]);
                                     o = typeof(int[,// c
                                         ]);
                                     o = typeof(int[,/* c */
                                         ]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        o = typeof(int[,   // c
                                            ]);
                                        o = typeof(int[, // c
                                            ]);
                                        o = typeof(int[, /* c */
                                            ]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment on the line below a label keeps its line and gets the space it lacks, in
    /// front of an empty statement as in front of any other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-TOUCH-002")]
    public void SpecExampleCommentBelowALabelGetsItsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     goto L;
                                     L:
                                     /* c */;
                                     K: /* open
                                           close */;
                                     J:
                                     /* c */M(a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        goto L;
                                        L:
                                        /* c */ ;
                                        K: /* open
                                              close */ ;
                                        J:
                                        /* c */ M(a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
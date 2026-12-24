using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind a label's colon: one space in front of the statement on the label's line, behind a
/// switch label and a labeled statement's label alike, also with comments in the gap, while a gap that holds a line break is kept
/// </summary>
[TestClass]
public class LabelColonSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: switch labels in front of an empty statement, labeled statements in front of every
    /// kind of statement, comments in the gap, and a statement on the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleLabelColonGetsOneSpaceInFrontOfTheStatementOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:; break;
                                         case int n when n > 9:  ; break;
                                         case 3:/* c */; break;
                                         default:  /* c */  /* d */; break;
                                     }

                                     goto L;
                                     L:;
                                     K:  M(x);
                                     J:M(x);
                                     I:if (x > 0) M(x);
                                     H:
                                     M(x);
                                     G:/* c */M(x);
                                     F: /* c */ M(x);
                                     E:// c
                                     M(x);
                                     D:C:;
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
                                            case 1: ; break;

                                            case int n when n > 9: ; break;

                                            case 3: /* c */ ; break;

                                            default: /* c */ /* d */ ; break;
                                        }

                                        goto L;
                                        L: ;
                                        K: M(x);
                                        J: M(x);
                                        I: if (x > 0)
                                        {
                                            M(x);
                                        }

                                        H:
                                        M(x);
                                        G: /* c */ M(x);
                                        F: /* c */ M(x);
                                        E: // c
                                        M(x);
                                        D: C: ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the empty statement behind every kind of switch label — a <c>case</c> label, a pattern label with and without
    /// <c>when</c>, and a <c>default</c> label — gets exactly one space behind the colon, whether the author wrote none, several
    /// spaces, or a tab
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-004")]
    public void EmptyStatementBehindEverySwitchLabelKindGetsOneSpace()
    {
        // Arrange
        const string input = "class C\n"
                             + "{\n"
                             + "    void M(int x, object o)\n"
                             + "    {\n"
                             + "        switch (x)\n"
                             + "        {\n"
                             + "            case 1:; break;\n"
                             + "            case 2:  ; break;\n"
                             + "            case 3:\t; break;\n"
                             + "            default:; break;\n"
                             + "        }\n"
                             + "\n"
                             + "        switch (o)\n"
                             + "        {\n"
                             + "            case int n:; break;\n"
                             + "            case string s when s.Length > 0:; break;\n"
                             + "        }\n"
                             + "    }\n"
                             + "}";
        const string expected = """
                                class C
                                {
                                    void M(int x, object o)
                                    {
                                        switch (x)
                                        {
                                            case 1: ; break;

                                            case 2: ; break;

                                            case 3: ; break;

                                            default: ; break;
                                        }

                                        switch (o)
                                        {
                                            case int n: ; break;

                                            case string s when s.Length > 0: ; break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that one space between a switch label's colon and an empty statement, written so already, is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void SpacedEmptyStatementBehindASwitchLabelIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: ; break;

                                         default: ; break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the empty statement behind a labeled statement's label gets exactly one space behind the colon, whether the
    /// author wrote none, several spaces, or a tab, and that one space written so already is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-004")]
    public void EmptyStatementBehindALabeledStatementGetsOneSpace()
    {
        // Arrange
        const string input = "class C\n"
                             + "{\n"
                             + "    void M()\n"
                             + "    {\n"
                             + "        goto L;\n"
                             + "        L:;\n"
                             + "        K:  ;\n"
                             + "        J:\t;\n"
                             + "        I: ;\n"
                             + "    }\n"
                             + "}";
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        goto L;
                                        L: ;
                                        K: ;
                                        J: ;
                                        I: ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the first token of every kind of statement behind a labeled statement's label gets exactly one space behind
    /// the colon: a prefix operator, a parenthesized deconstruction, an identifier written with <c>@</c>, a numeric, a string, and
    /// an interpolated string literal, a <c>lock</c> statement, an invocation behind none, several spaces, or a tab, a
    /// <c>return</c> statement, a declaration, and an attributed local function
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void StatementOfEveryKindBehindALabeledStatementGetsOneSpace()
    {
        // Arrange
        const string input = "using System;\n"
                             + "\n"
                             + "class C\n"
                             + "{\n"
                             + "    void M(int x, object o, int y)\n"
                             + "    {\n"
                             + "        goto A;\n"
                             + "        A:++x;\n"
                             + "        B:(x, y) = (y, x);\n"
                             + "        C:@o.ToString();\n"
                             + "        D:1.ToString();\n"
                             + "        E:\"a\".ToString();\n"
                             + "        F:$\"{x}\".ToString();\n"
                             + "        G:lock (o) M(x, o, y);\n"
                             + "        H:M(x, o, y);\n"
                             + "        I:  M(x, o, y);\n"
                             + "        J:\tM(x, o, y);\n"
                             + "        K:return;\n"
                             + "    }\n"
                             + "\n"
                             + "    void N(int x)\n"
                             + "    {\n"
                             + "        goto L;\n"
                             + "        L:int z = x;\n"
                             + "    }\n"
                             + "\n"
                             + "    void O()\n"
                             + "    {\n"
                             + "        goto L;\n"
                             + "        L:[Obsolete] void F() { }\n"
                             + "    }\n"
                             + "}";
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int x, object o, int y)
                                    {
                                        goto A;
                                        A: ++x;
                                        B: (x, y) = (y, x);
                                        C: @o.ToString();
                                        D: 1.ToString();
                                        E: "a".ToString();
                                        F: $"{x}".ToString();
                                        G: lock (o)
                                            M(x, o, y);
                                        H: M(x, o, y);
                                        I: M(x, o, y);
                                        J: M(x, o, y);
                                        K: return;
                                    }

                                    void N(int x)
                                    {
                                        goto L;
                                        L: int z = x;
                                    }

                                    void O()
                                    {
                                        goto L;
                                        L: [Obsolete]
                                        void F()
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that stacked labeled statements get one space behind each colon, in front of an empty statement and in front of
    /// an invocation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void StackedLabeledStatementsGetOneSpaceBehindEachColon()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     goto D;
                                     D:C:;
                                     B:A:M(x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto D;
                                        D: C: ;
                                        B: A: M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a labeled statement that is the first statement of a switch section, which the line-break phase moves onto
    /// its own line, gets one space behind its own colon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void LabeledStatementInASwitchSectionGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 3: L: ; break;
                                     }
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
                                            case 3:
                                                L: ;
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a labeled statement inside a lambda's block body gets one space behind its colon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void LabeledStatementInALambdaBodyGetsOneSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int x)
                                 {
                                     Action a = () => { goto P; P:M(x); };
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int x)
                                    {
                                        Action a = () =>
                                                   {
                                                       goto P;
                                                       P: M(x);
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that labeled statements among top-level statements get one space behind their colon, in front of an expression
    /// statement and an empty statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void LabeledTopLevelStatementGetsOneSpace()
    {
        // Arrange
        const string input = """
                             int i = 0;
                             L:i++;
                             K:  ;
                             goto L;
                             """;
        const string expected = """
                                int i = 0;
                                L: i++;
                                K: ;
                                goto L;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the line condition: a statement on the line behind a label's colon stays there and the gap is
    /// kept, behind a labeled statement and a switch label alike, also where a comment on its own line, a <c>//</c> comment, a
    /// <c>#pragma</c>, or an <c>#if</c> with disabled text holds the line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-046")]
    public void StatementOnTheNextLineBehindALabelsColonKeepsItsLine()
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
                                         ; break;
                                     }

                                     goto H;
                                     H:
                                     M(x);
                                     K:
                                     ;
                                     G:
                                     /* c */
                                     M(x);
                                     F:
                             #pragma warning disable CS0168
                                     M(x);
                             #pragma warning restore CS0168
                                     E:
                             #if DEBUG_NEVER
                                     M(0);
                             #endif
                                     M(x);
                                     D:// c
                                     M(x);
                                     B: // c
                                     M(x);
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
                                                ; break;
                                        }

                                        goto H;
                                        H:
                                        M(x);
                                        K:
                                        ;
                                        G:

                                        /* c */
                                        M(x);
                                        F:
                                #pragma warning disable CS0168
                                        M(x);
                                #pragma warning restore CS0168
                                        E:
                                #if DEBUG_NEVER
                                        M(0);
                                #endif
                                        M(x);
                                        D: // c
                                        M(x);
                                        B: // c
                                        M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between a labeled statement's colon and an empty statement stays on the label's
    /// line, with one space inserted on each side of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void DocumentationCommentBehindTheColonGetsOneSpaceOnEachSide()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     goto J;
                                     J:/** e */;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        goto J;
                                        J: /** e */ ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that touches a labeled statement's colon gets the space it lacks, as a <c>//</c> comment
    /// does, stays on the label's line, and leaves the statement on the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-046")]
    public void SingleLineDocumentationCommentThatTouchesTheColonGetsItsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     goto H;
                                     H:/// c
                                     M(x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto H;
                                        H: /// c
                                        M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment on the line below a labeled statement's colon leaves a gap that holds a line
    /// break: the comment stays off the label's line, a blank line goes above it, and it gets only the space it lacks in front of
    /// the empty statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-046")]
    [Requirement("FMT-BLANK-011")]
    public void DocumentationCommentOnTheLineBelowTheLabelKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     goto J;
                                     J:
                                     /** e */;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        goto J;
                                        J:

                                        /** e */ ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the line condition for a block: the brace behind a labeled statement's colon gets a line of
    /// its own, so no gap on one line is left behind the colon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void BlockBehindALabeledStatementsColonGetsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     goto F;
                                     F:{ M(x); }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto F;
                                        F:
                                        {
                                            M(x);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment the label's colon carries gets one space on each side, in front of an empty statement behind a
    /// switch label and in front of an invocation behind a labeled statement, whether the author wrote none or several spaces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-013")]
    public void CommentTheColonCarriesGetsOneSpaceOnEachSide()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:/* c */; break;

                                         case 2:  /* c */  ; break;
                                     }

                                     goto G;
                                     G:/* c */M(x);
                                     F:  /* c */  M(x);
                                     E: /* c */M(x);
                                     D:/* c */ M(x);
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
                                            case 1: /* c */ ; break;

                                            case 2: /* c */ ; break;
                                        }

                                        goto G;
                                        G: /* c */ M(x);
                                        F: /* c */ M(x);
                                        E: /* c */ M(x);
                                        D: /* c */ M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment with one space on each side in the gap behind a label's colon is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void CommentWithOneSpaceOnEachSideIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* c */ ; break;
                                     }

                                     goto D;
                                     D: /* c */ M(x);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment the empty statement behind a switch label carries gets one space on each side
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-014")]
    public void DocumentationCommentTheEmptyStatementCarriesGetsOneSpaceOnEachSide()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 2:/** d */; break;

                                         case 3:  /** d */  ; break;
                                     }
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
                                            case 2: /** d */ ; break;

                                            case 3: /** d */ ; break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two comments in the gap behind a label's colon get one space in front of the first, between the two, and
    /// behind the last, whether the author wrote none or several spaces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void TwoCommentsInTheGapGetOneSpaceAroundEach()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         default:  /* c */  /* d */; break;
                                     }

                                     goto G;
                                     G:/* a *//* b */M(x);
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
                                            default: /* c */ /* d */ ; break;
                                        }

                                        goto G;
                                        G: /* a */ /* b */ M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line <c>/* */</c> comment in the gap behind a labeled statement's colon does not count as a line
    /// break of the gap: the gap gets one space on each side of the comment, and the comment's text is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void MultiLineCommentInTheGapGetsOneSpaceOnEachSide()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     goto G;
                                     G:/* a
                                       b */M(x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto G;
                                        G: /* a
                                          b */ M(x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the empty-statement condition: the semicolon of a statement that is not empty behind a label,
    /// and an empty statement behind a token that is no label's colon, get no space in front of the semicolon; the empty
    /// statement that is the body of a loop starts its own line instead, one level deeper than the loop
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-004")]
    [Requirement("FMT-BREAK-073")]
    public void SemicolonThatDoesNotFollowALabelsColonGetsNoSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     goto K;
                                     K: M(x) ;
                                     M(x); ;
                                     while (x > 0) ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        goto K;
                                        K: M(x);
                                        M(x);;

                                        while (x > 0)
                                            ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the opening brace of a block that is the first statement of a switch section and stands behind a
/// comment: it starts the line below the comments of the label's line, and stays where it stands behind any other line break
/// </summary>
[TestClass]
public class SwitchSectionBlockBehindCommentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the first example of FMT-BREAK-103: every comment belongs to the label's line, so the brace starts the
    /// line below the last comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [Requirement("FMT-BREAK-008")]
    [Requirement("SHARED-COMMENT-012")]
    public void BlockBehindCommentsOfTheLabelsLineStartsTheLineBelow()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* a */ /** b */ { A(); break; }
                                         case 2: /* c
                                             d */ { A(); break; }
                                         case 3: /** e
                                             f */ { A(); break; }
                                         default: /* g
                                             h */ /* i */ { A(); break; }
                                     }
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
                                            case 1: /* a */ /** b */
                                                {
                                                    A();

                                                    break;
                                                }

                                            case 2: /* c
                                                d */
                                                {
                                                    A();

                                                    break;
                                                }

                                            case 3: /** e
                                                f */
                                                {
                                                    A();

                                                    break;
                                                }

                                            default: /* g
                                                h */ /* i */
                                                {
                                                    A();

                                                    break;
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
    /// Verifies the second example of FMT-BREAK-103: behind a line break outside the comments' text, the brace stays
    /// where it stands
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void BlockBehindALineBreakBelowTheLabelStaysWhereItStands()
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
                                             /* a */ /** b */ { A(); break; }
                                         case 2: /* c */
                                             /* d */ { A(); break; }
                                         case 3: // e
                                             /* f
                                             g */ { A(); break; }
                                         case 4: /* h
                                             i */
                                             /* j */ { A(); break; }
                                         case 5: // k
                                             { A(); break; }
                                         default:
                             #pragma warning disable CS0168
                                             /** l
                                             m */ { A(); break; }
                                     }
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
                                                /* a */ /** b */ {
                                                    A();

                                                    break;
                                                }

                                            case 2: /* c */
                                                /* d */ {
                                                    A();

                                                    break;
                                                }

                                            case 3: // e
                                                /* f
                                                g */ {
                                                    A();

                                                    break;
                                                }

                                            case 4: /* h
                                                i */
                                                /* j */ {
                                                    A();

                                                    break;
                                                }

                                            case 5: // k
                                                {
                                                    A();

                                                    break;
                                                }

                                            default:
                                #pragma warning disable CS0168
                                                /** l
                                                m */ {
                                                    A();

                                                    break;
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
    /// Verifies that the brace starts the line below the last comment when no line break outside the comments' text stands between
    /// the label's colon and the brace, or only the one that ends the label's line
    /// </summary>
    /// <param name="gap">The text between the label's colon and the brace</param>
    /// <param name="expectedComments">The comments the formatter leaves on the label's line</param>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [DataRow(" /* a */ /* b\n                c */ ", " /* a */ /* b\n                c */", DisplayName = "Several one-line comments then a tail")]
    [DataRow(" /** a */ /* b\n                c */ ", " /** a */ /* b\n                c */", DisplayName = "Documentation comment then a tail")]
    [DataRow(" /** a\n                b */ /** c\n                d */ ", " /** a\n                b */ /** c\n                d */", DisplayName = "Two comments over several lines")]
    [DataRow(" /* a\n                b */", " /* a\n                b */", DisplayName = "Tail that touches the brace")]
    [DataRow(" /* a */", " /* a */", DisplayName = "One-line comment that touches the brace")]
    [DataRow("\t/* a\n                b */\t", "    /* a\n                b */", DisplayName = "Tabs around the comment")]
    [DataRow(" /* a\n                b */ // c\n                ", " /* a\n                b */ // c", DisplayName = "Tail in front of a line comment")]
    [DataRow(" /* a\n                b */ /// c\n                ", " /* a\n                b */ /// c", DisplayName = "Tail in front of a triple-slash comment")]
    [DataRow(" /// c\n                ", " /// c", DisplayName = "Triple-slash comment")]
    public void BraceStartsTheLineBelowTheCommentsOfTheLabelsLine(string gap, string expectedComments)
    {
        AssertGap(gap, expectedComments + "\n                ");
    }

    /// <summary>
    /// Verifies that the whitespace in front of a comment and between two comments of the label's line stays as written when the
    /// brace starts the line below them
    /// </summary>
    /// <param name="comments">The text between the label's colon and the space in front of the brace</param>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [Requirement("FMT-SPACE-001")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("    /* a\n                b */", DisplayName = "Several spaces in front of the comment")]
    [DataRow(" /* c\n                d */    /* e */", DisplayName = "Several spaces between two comments")]
    [DataRow(" /* f\n                g *//* h */", DisplayName = "Two comments without a space")]
    public void SpacingOfTheCommentsOfTheLabelsLineStaysAsWritten(string comments)
    {
        AssertGap(comments + " ", comments + "\n                ");
    }

    /// <summary>
    /// Verifies that the brace stays where it stands behind a line break outside the comments' text, and that the comments and
    /// directives in front of it stay as well
    /// </summary>
    /// <param name="gap">The text between the label's colon and the brace</param>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [DataRow("\n                /** a */ ", DisplayName = "Documentation comment on a line of its own")]
    [DataRow(" // c\n                /** a */ ", DisplayName = "Documentation comment below a line comment")]
    [DataRow("\n                /* a */ /* b\n                c */ ", DisplayName = "One-line comment in front of a tail")]
    [DataRow("\n                /* a\n                b */ /* c */ ", DisplayName = "Tail in front of a one-line comment")]
    [DataRow(" /// t\n                /* c */ ", DisplayName = "Below a triple-slash comment")]
    [DataRow("\n                /** a */\n                ", DisplayName = "Own line below a documentation comment")]
    [DataRow(" /* a\n                b */\n                ", DisplayName = "Own line below a tail of the label's line")]
    [DataRow(" /* a\n                b */\n#pragma warning disable CS0168\n                ", DisplayName = "Pragma behind a tail")]
    [DataRow(" /* a\n                b */\n#if false\n                x\n#endif\n                /* c */ ", DisplayName = "Disabled text behind a tail")]
    public void BraceBehindALineBreakOutsideTheCommentsStays(string gap)
    {
        AssertGap(gap, gap);
    }

    /// <summary>
    /// Verifies that a blank line between the label and the brace goes and does not change whether the brace stays behind the
    /// comment on its line
    /// </summary>
    /// <param name="gap">The text between the label's colon and the brace</param>
    /// <param name="expectedGap">The text the formatter leaves there</param>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [DataRow(" /* a\n                b */\n\n                /* c */ ", " /* a\n                b */\n                /* c */ ", DisplayName = "Blank line below a tail in front of a comment")]
    [DataRow(" /* a\n                b */\n\n                ", " /* a\n                b */\n                ", DisplayName = "Blank line below a tail in front of the brace")]
    [DataRow("\n\n                /* c */ ", "\n                /* c */ ", DisplayName = "Blank line below the label")]
    public void BlankLineInFrontOfTheBraceGoesAndTheBraceKeepsItsPlace(string gap, string expectedGap)
    {
        AssertGap(gap, expectedGap);
    }

    /// <summary>
    /// Verifies that the brace of a block in the active branch of a conditional group stays behind the comment on a line below the
    /// label, and that the inactive branch is kept as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void BraceInTheActiveBranchOfAConditionalGroupStaysBehindTheComment()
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
                             #if NOPE
                                             { A(); break; }
                             #else
                                             /* a
                                             b */ { A(); break; }
                             #endif
                                     }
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
                                #if NOPE
                                                { A(); break; }
                                #else
                                                /* a
                                                b */ {
                                                    A();

                                                    break;
                                                }
                                #endif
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
    /// Verifies that a brace whose block is already laid out over several lines behind the tail of a comment on the
    /// label's line starts the line below the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void LaidOutBlockBehindACommentTailStartsTheLineBelow()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* a
                                             b */ {
                                                 A();

                                                 break;
                                             }
                                     }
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
                                            case 1: /* a
                                                b */
                                                {
                                                    A();

                                                    break;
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
    /// Verifies that the brace follows the comment behind the section's last label, whatever kind of label that is, and
    /// starts its own line behind a comment in front of the last label or its colon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void CommentBehindTheLastLabelDecidesForEveryKindOfLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: case 2: case 3: /* a
                                             b */ { A(); break; }
                                         case 4: /* c
                                             d */ case 5: { A(); break; }
                                         case int y when y > 9: /* e
                                             f */ { A(); break; }
                                         case int y when y > 5 /* g
                                             h */ : { A(); break; }
                                         default: /* i
                                             j */ { A(); break; }
                                     }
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
                                            case 2:
                                            case 3: /* a
                                                b */
                                                {
                                                    A();

                                                    break;
                                                }

                                            case 4: /* c
                                                d */
                                            case 5:
                                                {
                                                    A();

                                                    break;
                                                }

                                            case int y when y > 9: /* e
                                                f */
                                                {
                                                    A();

                                                    break;
                                                }

                                            case int y when y > 5 /* g
                                                h */ :
                                                {
                                                    A();

                                                    break;
                                                }

                                            default: /* i
                                                j */
                                                {
                                                    A();

                                                    break;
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
    /// Verifies that the brace of a block with statements behind it, of an empty block, and of a block that starts with
    /// a comment starts the line below the comment on the label's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void BlockIsPlacedWhateverItHoldsAndWhateverFollowsIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* a
                                             b */ { A(); } break;
                                         case 2: /* c
                                             d */ { A(); } A(); break;
                                         case 3: /* e
                                             f */ { } break;
                                         case 4: /* g
                                             h */ { // i
                                             A(); break; }
                                     }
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
                                            case 1: /* a
                                                b */
                                                {
                                                    A();
                                                }
                                                break;

                                            case 2: /* c
                                                d */
                                                {
                                                    A();
                                                }

                                                A();
                                                break;

                                            case 3: /* e
                                                f */
                                                {
                                                }
                                                break;

                                            case 4: /* g
                                                h */
                                                { // i
                                                    A();

                                                    break;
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
    /// Verifies that the blocks of an outer and of a nested switch section both start the line below the comment on
    /// their label's line in one run
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    public void BlocksOfNestedSwitchesStartTheirLinesInOneRun()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* a
                                             b */ { switch (x) { case 2: /* c
                                             d */ { A(); break; } } break; }
                                     }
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
                                            case 1: /* a
                                                b */
                                                {
                                                    switch (x)
                                                    {
                                                        case 2: /* c
                                                d */
                                                            {
                                                                A();

                                                                break;
                                                            }
                                                    }

                                                    break;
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
    /// Verifies that a block the author wrote and a block the formatter inserts in the section next to it get the same
    /// lines behind the tail of a comment on the label's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [Requirement("FMT-SWITCH-015")]
    public void WrittenAndInsertedBlocksGetTheSameLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1: /* a
                                             b */ { A(); A(); } break;
                                         case 2: /* c
                                             d */ A(); A(); break;
                                     }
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
                                            case 1: /* a
                                                b */
                                                {
                                                    A();
                                                    A();
                                                }
                                                break;

                                            case 2: /* c
                                                d */
                                                {
                                                    A();
                                                    A();
                                                }
                                                break;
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
    /// Verifies that a block on the line of an empty statement stays there when the switch statement it holds, whose section has a
    /// block, is already formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    public void LaidOutBlockBehindAnEmptyStatementThatHoldsASectionBlockStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     ; {
                                         switch (y)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 }
                                                 break;
                                         }
                                     }
                                 }

                                 void A()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, input);
    }

    /// <summary>
    /// Verifies that a block on the line of an empty statement stays there when the first run lays out the switch statement it holds,
    /// whose section has a block, and that a second run leaves it there as well
    /// </summary>
    /// <param name="front">The text in front of the block's opening brace</param>
    /// <param name="content">The content of the block</param>
    /// <param name="expectedContent">The content the formatter leaves in the block</param>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    [DataRow("; ", "switch (y) { case 1: { A(); } break; }", "\n            switch (y)\n            {\n                case 1:\n                    {\n                        A();\n                    }\n                    break;\n            }", DisplayName = "Switch on one line")]
    [DataRow("; /* c */ ", "switch (y) { case 1: { A(); } break; }", "\n            switch (y)\n            {\n                case 1:\n                    {\n                        A();\n                    }\n                    break;\n            }", DisplayName = "Comment behind the empty statement")]
    [DataRow("; ", "switch (y) { case 1: { A(); } break; } A();", "\n            switch (y)\n            {\n                case 1:\n                    {\n                        A();\n                    }\n                    break;\n            }\n\n            A();", DisplayName = "Statement behind the switch")]
    [DataRow("; ", "if (x == 1) { switch (y) { case 1: { A(); } break; } }", "\n            if (x == 1)\n            {\n                switch (y)\n                {\n                    case 1:\n                        {\n                            A();\n                        }\n                        break;\n                }\n            }", DisplayName = "Switch in an if statement")]
    [DataRow("; ", "switch (y) { case 1: A(); A(); break; }", "\n            switch (y)\n            {\n                case 1:\n                    {\n                        A();\n                        A();\n                    }\n                    break;\n            }", DisplayName = "Section block the formatter inserts")]
    [DataRow("; ", "switch (y) { case 1: /* a */ { A(); } break; }", "\n            switch (y)\n            {\n                case 1: /* a */\n                    {\n                        A();\n                    }\n                    break;\n            }", DisplayName = "Section block behind a comment of the label's line")]
    [DataRow("; ", "switch (y) { case 1:\n/* a */ { A(); } break; }", "\n            switch (y)\n            {\n                case 1:\n                    /* a */ {\n                        A();\n                    }\n                    break;\n            }", DisplayName = "Section block behind a comment on its own line")]
    public void BlockBehindAnEmptyStatementStaysWhenTheSwitchItHoldsIsLaidOut(string front, string content, string expectedContent)
    {
        const string start = "class C\n{\n    void M(int x, int y)\n    {\n        ";
        const string end = "\n    }\n\n    void A()\n    {\n    }\n}";

        AssertRuleResult($"{start}{front}{{ {content} }}{end}",
                         $"{start}{front}{{{expectedContent}\n        }}{end}");
    }

    /// <summary>
    /// Verifies that a block behind an empty first statement of a switch section stays on that statement's line when the switch
    /// statement it holds has a section with a block of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    public void BlockBehindAnEmptyStatementOfASectionThatHoldsASectionBlockStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     switch (x)
                                     {
                                         case 2: ; { switch (y) { case 1: { A(); } break; } } break;
                                     }
                                 }

                                 void A()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        switch (x)
                                        {
                                            case 2:
                                                {
                                                    ; {
                                                        switch (y)
                                                        {
                                                            case 1:
                                                                {
                                                                    A();
                                                                }
                                                                break;
                                                        }
                                                    }
                                                }
                                                break;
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
    /// Verifies that the brace of a section's block starts the line below the comment of its label's line while the block around the
    /// switch statement stays behind the empty statement on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-103")]
    [Requirement("FMT-PIPE-004")]
    public void SectionBlockIsPlacedInABlockThatStaysBehindAnEmptyStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     ; { switch (y) { case 1: /* a
                                                 b */ { A(); } break; } }
                                 }

                                 void A()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        ; {
                                            switch (y)
                                            {
                                                case 1: /* a
                                                    b */
                                                    {
                                                        A();
                                                    }
                                                    break;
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

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Formats a switch section whose block stands behind the given gap, and asserts the gap in the output, the block's layout,
    /// and the stability of the output, under LF and CRLF line endings
    /// </summary>
    /// <param name="gap">The text between the label's colon and the brace</param>
    /// <param name="expectedGap">The text the formatter leaves there</param>
    private static void AssertGap(string gap, string expectedGap)
    {
        const string front = "class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:";
        const string behind = "\n        }\n    }\n\n    void A()\n    {\n    }\n}";

        AssertRuleResult($"{front}{gap}{{ A(); break; }}{behind}",
                         $"{front}{expectedGap}{{\n                    A();\n\n                    break;\n                }}{behind}");
    }

    #endregion // Methods
}
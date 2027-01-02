using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests that the cleanup phase alone removes the whitespace in front of a line break in a run of the formatting pipeline: the
/// documentation-comment phase, the structural transforms that give an expression-bodied method or constructor a block body,
/// and the switch-case brace phase keep that whitespace in their output, and the final output of the pipeline holds none of
/// it. Every fixture marks a
/// space as <c>·</c>, so the whitespace in front of a line break is visible in the test source
/// </summary>
[TestClass]
public class EndOfLineWhitespaceOwnerTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Name under which the pipeline observer reports the structural-transform phase
    /// </summary>
    private const string StructuralPhaseName = "StructuralTransformPhase";

    /// <summary>
    /// Name under which the pipeline observer reports the documentation-comment phase
    /// </summary>
    private const string DocumentationPhaseName = "DocumentationCommentFormattingPhase";

    /// <summary>
    /// Name under which the pipeline observer reports the switch-case brace phase
    /// </summary>
    private const string SwitchCasePhaseName = "SwitchCaseBracePhase";

    /// <summary>
    /// The boundary example of FMT-CLEAN-010: three spaces behind each closing brace, a semicolon on its own line behind the
    /// first one
    /// </summary>
    private const string BoundaryExampleInput = """
                                                class D
                                                {
                                                    int _x;
                                                }···
                                                ;

                                                class E
                                                {
                                                    int _y;
                                                }···
                                                """;

    /// <summary>
    /// The first example of FMT-CLEAN-010: three spaces behind <c>int A;</c>, in front of a single-line documentation
    /// comment, and an expression-bodied method
    /// </summary>
    private const string SpecExampleInput = """
                                            class C
                                            {
                                                int A;···/// <summary>B</summary>
                                                int B;

                                                void M() => N();

                                                void N()
                                                {
                                                }
                                            }
                                            """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the first example of FMT-CLEAN-010: the documentation-comment phase moves the comment behind <c>int A;</c> onto a
    /// line of its own and keeps the three spaces behind <c>int A;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindTheCodeInFrontOfAMovedSingleLineComment()
    {
        AssertPhaseLineEndsWith(SpecExampleInput, DocumentationPhaseName, "    int A;", "···");
    }

    /// <summary>
    /// Verifies the first example of FMT-CLEAN-010: the structural phase gives <c>M</c> a block body and keeps the space behind
    /// <c>void M()</c>, in front of the <c>{</c> that the line-break phase later moves onto a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpaceBehindTheParameterListOfAConvertedMethod()
    {
        AssertPhaseHoldsLine(SpecExampleInput, StructuralPhaseName, "    void M() {N();}");
    }

    /// <summary>
    /// Verifies the first example of FMT-CLEAN-010: the final output holds neither the spaces behind <c>int A;</c> nor the space
    /// behind <c>void M()</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void FinalOutputOfTheSpecExampleHoldsNoWhitespaceAtTheEndOfALine()
    {
        const string expected = """
                                class C
                                {
                                    int A;

                                    /// <summary>
                                    /// B
                                    /// </summary>
                                    int B;

                                    void M()
                                    {
                                        N();
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(ShowSpaces(SpecExampleInput), expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-CLEAN-010's condition for the documentation-comment phase: a single-line documentation
    /// comment written directly behind <c>int A;</c>, with no whitespace in between, leaves <c>int A;</c> at the end of its line
    /// without whitespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseAddsNoWhitespaceBehindCodeWrittenDirectlyInFrontOfAMovedComment()
    {
        const string input = """
                             class C
                             {
                                 int A;/// <inheritdoc/>
                                 int B;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "    int A;", string.Empty);
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the spaces behind <c>int A;</c> in front of a moved delimited
    /// documentation comment with the documented field behind it on its line, where the phase writes the line break into the
    /// documented field's leading trivia
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindTheCodeInFrontOfAMovedDelimitedComment()
    {
        const string input = """
                             class C
                             {
                                 int A;···/** <inheritdoc/> */ int B;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "    int A;", "···");
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the spaces behind a block comment that trails <c>int d;</c>, in front
    /// of a moved delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindATrailingBlockCommentInFrontOfAMovedDelimitedComment()
    {
        const string input = """
                             class C
                             {
                                 int d; /* x */···/** <inheritdoc/> */ int e;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "    int d; /* x */", "···");
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the space behind a block comment that trails <c>int d;</c>, in front
    /// of a moved single-line documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpaceBehindATrailingBlockCommentInFrontOfAMovedSingleLineComment()
    {
        const string input = """
                             class C
                             {
                                 int d; /* x */·/// <inheritdoc/>
                                 int e;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "    int d; /* x */", "·");
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the spaces behind a banner comment of the documented type's leading
    /// trivia, in front of the single-line documentation comment it moves onto a line of its own (FMT-DOC-002)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindABannerCommentInFrontOfAMovedSingleLineComment()
    {
        const string input = """
                             /* banner */···/// <inheritdoc/>
                             class C
                             {
                                 int A;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "/* banner */", "···");
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the spaces behind an enum member's comma in front of a moved delimited
    /// documentation comment that ends the line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindAnEnumMemberInFrontOfAMovedDelimitedComment()
    {
        const string input = """
                             enum E
                             {
                                 First,···/** doc */
                                 Second
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "    First,", "···");
    }

    /// <summary>
    /// Verifies that the documentation-comment phase keeps the spaces behind the last field that the structural phase splits off
    /// a combined field declaration, in front of a moved single-line documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void DocumentationPhaseKeepsTheSpacesBehindASplitFieldInFrontOfAMovedSingleLineComment()
    {
        const string input = """
                             class C
                             {
                                 int a, b;···/// <inheritdoc/>
                                 int c;
                             }
                             """;

        AssertPhaseLineEndsWith(input, DocumentationPhaseName, "int b;", "···");
    }

    /// <summary>
    /// Verifies that the structural phase keeps a run of spaces behind the parameter list of a converted method
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsSeveralSpacesBehindTheParameterListOfAConvertedMethod()
    {
        const string input = """
                             class C
                             {
                                 int N()···=> 1;
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    int N()···{return 1;}");
    }

    /// <summary>
    /// Verifies that the structural phase keeps the space behind the parameter list of a converted generic method, in front of
    /// its constraint clause, which the line-break phase later moves onto a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpaceBehindTheParameterListInFrontOfAConstraintClause()
    {
        const string input = """
                             class C
                             {
                                 void M<T>() where T : class => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    void M<T>() where T : class {N();}");
    }

    /// <summary>
    /// Verifies that the structural phase keeps the space behind the parameter list of a converted constructor without an
    /// initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpaceBehindTheParameterListOfAConvertedConstructor()
    {
        const string input = """
                             class C
                             {
                                 C() => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    C() {N();}");
    }

    /// <summary>
    /// Verifies that the structural phase keeps the space behind the parameter list of a converted constructor, in front of the
    /// <c>:</c> of its <c>base</c> initializer, and the space behind the initializer's argument list, in front of the created
    /// <c>{</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpacesAroundTheBaseInitializerOfAConvertedConstructor()
    {
        const string input = """
                             class C
                             {
                                 C() : base() => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    C() : base() {N();}");
    }

    /// <summary>
    /// Verifies that the structural phase keeps a run of spaces behind the argument list of a converted constructor's
    /// <c>this</c> initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsSeveralSpacesBehindTheThisInitializerOfAConvertedConstructor()
    {
        const string input = """
                             class C
                             {
                                 C(int a) : this()···=> N();

                                 C()
                                 {
                                 }

                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    C(int a) : this()···{N();}");
    }

    /// <summary>
    /// Verifies the other side of FMT-CLEAN-010's condition for the structural phase: a converted method whose parameter list is
    /// written directly in front of <c>=&gt;</c> gets no space in front of the created <c>{</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseAddsNoSpaceBehindAParameterListWrittenDirectlyInFrontOfTheArrow()
    {
        const string input = """
                             class C
                             {
                                 int Q()=> 1;
                             }
                             """;

        AssertPhaseHoldsLine(input, StructuralPhaseName, "    int Q(){return 1;}");
    }

    /// <summary>
    /// Verifies that the structural phase keeps the spaces in front of a line break that its input already holds behind the
    /// parameter list of a converted method, whose <c>=&gt;</c> stands on the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpacesInFrontOfALineBreakItsInputHoldsBehindTheParameterList()
    {
        const string input = """
                             class C
                             {
                                 void P()···
                                     => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, StructuralPhaseName, "    void P()", "···");
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind <c>int A;</c> when a run of spaces stood in front of the moved
    /// single-line documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 int A;···/// <inheritdoc/>
                                 int B;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int A;

                                    /// <inheritdoc/>
                                    int B;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind <c>int A;</c> when a run of spaces stood in front of the moved
    /// delimited documentation comment with the documented field behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 int A;···/** doc */ int B;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int A;

                                    /** doc */ int B;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind a block comment that trails a field when a run of spaces stood
    /// between it and the moved delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindATrailingBlockCommentInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 int d; /* x */···/** doc */ int e;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int d; /* x */

                                    /** doc */ int e;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind a block comment that trails a field when a space stood between
    /// it and the moved single-line documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpaceBehindATrailingBlockCommentInFrontOfAMovedSingleLineCommentIsNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 int d; /* x */·/// <inheritdoc/>
                                 int e;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int d; /* x */

                                    /// <inheritdoc/>
                                    int e;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind a banner comment when a run of spaces stood between it and the
    /// single-line documentation comment of the type behind it (FMT-DOC-002)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindABannerCommentInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             /* banner */···/// <inheritdoc/>
                             class C
                             {
                                 int A;
                             }
                             """;

        const string expected = """
                                /* banner */
                                /// <inheritdoc/>
                                class C
                                {
                                    int A;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind an enum member's comma when a run of spaces stood in front of
    /// the moved delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindAnEnumMemberInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             enum E
                             {
                                 First,···/** doc */
                                 Second
                             }
                             """;

        const string expected = """
                                enum E
                                {
                                    First,

                                    /** doc */
                                    Second
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind the last field split off a combined field declaration when a
    /// run of spaces stood in front of the moved single-line documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindASplitFieldInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 int a, b;···/// <inheritdoc/>
                                 int c;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int a;
                                    int b;

                                    /// <inheritdoc/>
                                    int c;
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind the parameter list of a converted generic method whose
    /// constraint clause the line-break phase moves onto a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpaceBehindTheParameterListInFrontOfAConstraintClauseIsNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 void M<T>() where T : class => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M<T>()
                                        where T : class
                                    {
                                        N();
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind the parameter list or the initializer of converted constructors
    /// with a <c>base</c> and a <c>this</c> initializer, the latter with a run of spaces in front of <c>=&gt;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesAroundTheInitializerOfAConvertedConstructorAreNotLeftAtTheEndOfALine()
    {
        const string input = """
                             class C
                             {
                                 C() : base() => N();

                                 C(int a) : this()···=> N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    C()
                                        : base()
                                    {
                                        N();
                                    }

                                    C(int a)
                                        : this()
                                    {
                                        N();
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind the parameter list of a converted method whose <c>=&gt;</c>
    /// stood on the next line, behind a run of spaces at the end of the parameter list's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindAParameterListInFrontOfAnArrowOnTheNextLineAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 void P()···
                                     => N();

                                 void N()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void P()
                                    {
                                        N();
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the last label of a section it gives braces, in front
    /// of the line break it writes in front of the open brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheLastLabelOfASectionItBraces()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:···
                                             K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 1:", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a comment behind the last label of a section it gives
    /// braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastLabelOfASectionItBraces()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1: /* note */···
                                             K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 1: /* note */", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the <c>default</c> label of a section it gives braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheDefaultLabelOfASectionItBraces()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         default:···
                                             K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "default:", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the last statement of the block it writes, in front of
    /// the line break it writes in front of the close brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheLastStatementOfTheBlockItWrites()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);···
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(3);", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a comment behind the last statement of the block it
    /// writes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastStatementOfTheBlockItWrites()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3); /* n */···
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(3); /* n */", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the only statement of a block it writes, which is the
    /// first and the last statement of the block at once, in a section that gets braces because another section of the switch
    /// is multi-line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheOnlyStatementOfTheBlockItWrites()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             break;
                                         case 2:
                                             K(7);···
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(7);", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a <c>return</c> that ends the block it writes, in a
    /// section without a terminal <c>break</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindAReturnThatEndsTheBlockItWrites()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             return;···
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "return;", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the terminal <c>break</c> it places behind the block,
    /// where the section ends its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheTerminalBreakOfASectionItBraces()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             break;···
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "break;", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a comment behind the terminal <c>break</c> of a section
    /// it gives braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheTerminalBreakOfASectionItBraces()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             break; /* b */···
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "break; /* b */", "···");
    }

    /// <summary>
    /// Verifies the other side of the terminal <c>break</c>: when the next label starts the line behind the <c>break</c>
    /// through a line break the line-break phase wrote into its leading trivia, the switch-case brace phase writes no line break
    /// behind the <c>break</c> and keeps the spaces behind it as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindATerminalBreakWhoseLineTheNextLabelEnds()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3); break;···case 2:
                                             K(4);
                                             K(5);
                                             return;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "break;", "···");
    }

    /// <summary>
    /// Verifies the members of a braced section the switch-case brace phase does not rebuild the trailing trivia of: the spaces
    /// behind an earlier label and behind the first statement of the block stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindAnEarlierLabelAndTheFirstStatement()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 0:···
                                         case 1:
                                             K(2);···
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 0:", "···");
        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(2);", "···");
    }

    /// <summary>
    /// Verifies the other side of FMT-CLEAN-010's condition for the switch-case brace phase: a label, a last statement, and a
    /// terminal <c>break</c> written without whitespace at the end of their lines get none from the phase
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseAddsNoWhitespaceBehindALabelStatementOrBreakWrittenWithoutIt()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 1:", string.Empty);
        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(3);", string.Empty);
        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "break;", string.Empty);
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the last label of a section it gives braces when the
    /// first statement stands on the label's line in the input, so that the line break in front of it is not in the label's
    /// trailing trivia
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:···K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 1:", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a comment behind the last label of a section it gives
    /// braces when the first statement stands on the label's line in the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1: /* l */···K(2);
                                             K(3);
                                             break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "case 1: /* l */", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the last statement of the block it writes when the
    /// terminal <c>break</c> stands on that statement's line in the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheLastStatementWhenTheTerminalBreakStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);···break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(3);", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a comment behind the last statement of the block it
    /// writes when the terminal <c>break</c> stands on that statement's line in the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastStatementWhenTheTerminalBreakStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3); /* n */···break;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "K(3); /* n */", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind a <c>return</c> that ends the block it writes when the
    /// next label stands on the <c>return</c>'s line in the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindAReturnThatEndsTheBlockWhenTheNextLabelStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             return;···case 2:
                                             K(4);
                                             K(5);
                                             return;
                                     }
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "return;", "···");
    }

    /// <summary>
    /// Verifies that the switch-case brace phase keeps the spaces behind the terminal <c>break</c> of a section it gives braces
    /// when the close brace of the switch stands on the <c>break</c>'s line in the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void SwitchCasePhaseKeepsTheSpacesBehindTheTerminalBreakWhenTheCloseBraceOfTheSwitchStandsOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3);
                                             break;···}
                                 }
                             }
                             """;

        AssertPhaseLineEndsWith(input, SwitchCasePhaseName, "break;", "···");
    }

    /// <summary>
    /// Verifies that the final output of a switch whose sections get braces holds no whitespace at the end of a line, behind
    /// every label, statement, comment, and terminal <c>break</c> that the input ended its line with spaces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindTheMembersOfABracedSwitchSectionAreNotLeftAtTheEndOfALine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 0:···
                                         case 1:···
                                             K(2);···
                                             K(3);···
                                             break;···
                                         case 2: /* note */···
                                             K(4);···
                                             K(5); /* n */···
                                             return;···
                                         case 3:···
                                             K(7);···
                                             break; /* b */···
                                         default:···
                                             K(8);···
                                             K(9);···
                                             break;···
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void K(int a)
                                    {
                                        switch (a)
                                        {
                                            case 0:
                                            case 1:
                                                {
                                                    K(2);
                                                    K(3);
                                                }
                                                break;

                                            case 2: /* note */
                                                {
                                                    K(4);
                                                    K(5); /* n */

                                                    return;
                                                }

                                            case 3:
                                                {
                                                    K(7);
                                                }
                                                break; /* b */

                                            default:
                                                {
                                                    K(8);
                                                    K(9);
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace behind a terminal <c>break</c> whose line the next label ended in the
    /// input, behind spaces in front of that label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void SpacesBehindATerminalBreakInFrontOfALabelOnItsLineAreNotLeftAtTheEndOfTheLine()
    {
        const string input = """
                             class C
                             {
                                 void K(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             K(2);
                                             K(3); break;···case 2:
                                             K(4);
                                             K(5);
                                             return;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void K(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    K(2);
                                                    K(3);
                                                }
                                                break;

                                            case 2:
                                                {
                                                    K(4);
                                                    K(5);

                                                    return;
                                                }
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(ShowSpaces(input), expected);
    }

    /// <summary>
    /// Verifies the boundary example of FMT-CLEAN-010 at the structural phase's output: the phase removes the semicolon behind
    /// <c>D</c> together with the three spaces behind its closing brace (FMT-STRUCT-031), and keeps the three spaces behind the
    /// closing brace of <c>E</c>, where it removes no token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void StructuralPhaseKeepsTheSpacesBehindAClosingBraceOnlyWhereItRemovesNoSemicolon()
    {
        const string expected = """
                                class D
                                {
                                    int _x;
                                }

                                class E
                                {
                                    int _y;
                                }···
                                """;

        AssertPhaseOutput(BoundaryExampleInput, StructuralPhaseName, expected);
    }

    /// <summary>
    /// Verifies the boundary example of FMT-CLEAN-010 at the pipeline's output: neither closing brace keeps the spaces behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public void FinalOutputOfTheBoundaryExampleHoldsNoWhitespaceBehindAClosingBrace()
    {
        const string expected = """
                                class D
                                {
                                    int _x;
                                }

                                class E
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(ShowSpaces(BoundaryExampleInput), expected);
    }

    /// <summary>
    /// Writes every <c>·</c> of the text as a space
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with spaces</returns>
    private static string ShowSpaces(string text)
    {
        return text.Replace('·', ' ');
    }

    /// <summary>
    /// Makes line breaks visible in an assertion message
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with <c>\r</c> and <c>\n</c> written as escapes</returns>
    private static string Escape(string text)
    {
        return text.Replace("\r", "\\r").Replace("\n", "\\n");
    }

    /// <summary>
    /// Formats the input through the production pipeline under the given line ending and returns the lines of the named phase's
    /// output
    /// </summary>
    /// <param name="inputWithLf">The input with LF line endings, <c>·</c> marking a space</param>
    /// <param name="endOfLine">The line ending</param>
    /// <param name="phaseName">The name under which the pipeline observer reports the phase</param>
    /// <returns>The phase's output and its lines</returns>
    private static (string Output, string[] Lines) GetPhaseLines(string inputWithLf, string endOfLine, string phaseName)
    {
        var output = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(ShowSpaces(inputWithLf), endOfLine), endOfLine, phaseName).ToFullString();

        AssertUsesLineEnding(output, endOfLine);

        return (output, output.Split(endOfLine));
    }

    /// <summary>
    /// Asserts, under LF and CRLF, that one line of the named phase's output is the given line exactly, whitespace at its end
    /// included
    /// </summary>
    /// <param name="inputWithLf">The input with LF line endings, <c>·</c> marking a space</param>
    /// <param name="phaseName">The name under which the pipeline observer reports the phase</param>
    /// <param name="expectedLine">The expected line, <c>·</c> marking a space</param>
    private static void AssertPhaseHoldsLine(string inputWithLf, string phaseName, string expectedLine)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var (output, lines) = GetPhaseLines(inputWithLf, endOfLine, phaseName);

            var line = ShowSpaces(expectedLine);

            Assert.IsGreaterThanOrEqualTo(0,
                                          Array.IndexOf(lines, line),
                                          $"The output of {phaseName} under {DescribeLineEnding(endOfLine)} line endings holds no line '{line}':{Environment.NewLine}{Escape(output)}");
        }
    }

    /// <summary>
    /// Asserts, under LF and CRLF, that the first line of the named phase's output whose text without its ending whitespace ends
    /// with the given text is followed, up to the line break, by exactly the given whitespace
    /// </summary>
    /// <param name="inputWithLf">The input with LF line endings, <c>·</c> marking a space</param>
    /// <param name="phaseName">The name under which the pipeline observer reports the phase</param>
    /// <param name="lineText">The text the line ends with in front of its ending whitespace</param>
    /// <param name="expectedWhitespace">The whitespace expected between that text and the line break, <c>·</c> marking a space</param>
    private static void AssertPhaseLineEndsWith(string inputWithLf, string phaseName, string lineText, string expectedWhitespace)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var (output, lines) = GetPhaseLines(inputWithLf, endOfLine, phaseName);

            var index = Array.FindIndex(lines, line => line.TrimEnd().EndsWith(lineText, StringComparison.Ordinal));

            Assert.IsGreaterThanOrEqualTo(0,
                                          index,
                                          $"The output of {phaseName} under {DescribeLineEnding(endOfLine)} line endings holds no line ending in '{lineText}':{Environment.NewLine}{Escape(output)}");

            var line = lines[index];

            Assert.AreEqual(ShowSpaces(expectedWhitespace),
                            line[line.TrimEnd().Length..],
                            $"Unexpected whitespace at the end of the line '{line.TrimEnd()}' in the output of {phaseName} under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{Escape(output)}");
        }
    }

    /// <summary>
    /// Asserts, under LF and CRLF, that the named phase's output is the given text exactly
    /// </summary>
    /// <param name="inputWithLf">The input with LF line endings, <c>·</c> marking a space</param>
    /// <param name="phaseName">The name under which the pipeline observer reports the phase</param>
    /// <param name="expectedWithLf">The expected output with LF line endings, <c>·</c> marking a space</param>
    private static void AssertPhaseOutput(string inputWithLf, string phaseName, string expectedWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var (output, _) = GetPhaseLines(inputWithLf, endOfLine, phaseName);

            Assert.AreEqual(Escape(NormalizeLineEndings(ShowSpaces(expectedWithLf), endOfLine)),
                            Escape(output),
                            $"Unexpected output of {phaseName} under {DescribeLineEnding(endOfLine)} line endings");
        }
    }

    #endregion // Methods
}
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the field groups — the constants, static fields, instance fields, instance field-like events, and
/// static field-like events of one accessibility: two declarations of one group get no blank line, the author's blank lines
/// between undocumented ones are removed, and a declaration with a comment in front of it gets the blank line above the comment
/// </summary>
[TestClass]
public class FieldGroupBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: constants, static fields, instance fields, instance field-like events, and static field-like
    /// events are separated from each other, each of them is split by accessibility, and <c>readonly</c> and <c>volatile</c> start
    /// no group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FiveFieldKindsAreSeparatedAndEachIsSplitByAccessibility()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public const int A = 1;
                                 private const int B = 2;
                                 private const int D = 3;
                                 public static int s_a;
                                 private static readonly int s_b = 1;
                                 private static int s_c;
                                 public int _c;
                                 private readonly int _d;
                                 private volatile int _e;
                                 public event EventHandler E1;
                                 private event EventHandler E2;
                                 private event EventHandler E3;
                                 public static event EventHandler S1;
                                 private static event EventHandler S2;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    public const int A = 1;

                                    private const int B = 2;
                                    private const int D = 3;

                                    public static int s_a;

                                    private static readonly int s_b = 1;
                                    private static int s_c;

                                    public int _c;

                                    private readonly int _d;
                                    private volatile int _e;

                                    public event EventHandler E1;

                                    private event EventHandler E2;
                                    private event EventHandler E3;

                                    public static event EventHandler S1;

                                    private static event EventHandler S2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the blank lines between undocumented fields are removed, also behind a trailing comment;
    /// a field behind a documentation comment, an ordinary comment, or a glued comment gets the blank line above the
    /// comment; the blank line the author wrote behind such a field is kept; and the fields a split creates are not
    /// separated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-018")]
    [Requirement("FMT-STRUCT-021")]
    public void BlankLinesBetweenUndocumentedFieldsAreRemovedAndCommentedFieldsAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;

                                 private int _b; // b

                                 private int _c;
                                 /// <summary>D</summary>
                                 private int _d;

                                 private int _e;
                                 // f
                                 private int _f;

                                 private int _g;
                                 /* h */ private int _h;
                                 private int _i, _j;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;
                                    private int _b; // b
                                    private int _c;

                                    /// <summary>
                                    /// D
                                    /// </summary>
                                    private int _d;

                                    private int _e;

                                    // f
                                    private int _f;

                                    private int _g;

                                    /* h */ private int _h;
                                    private int _i;
                                    private int _j;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the blank line between a field that spans several lines and a field with an attribute
    /// list is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void MultiLineFieldAndAttributedFieldAreFieldsLikeAnyOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int[] _a = new[]
                                                    {
                                                        1,
                                                        2
                                                    };

                                 [System.NonSerialized]
                                 private int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int[] _a = new[]
                                                       {
                                                           1,
                                                           2
                                                       };
                                    [System.NonSerialized]
                                    private int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: an event declared like a field is of another group than the fields around it and is
    /// separated from both
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldLikeEventIsSeparatedFromTheFieldsAroundIt()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _a;
                                 public event EventHandler E;
                                 private int _b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _a;

                                    public event EventHandler E;

                                    private int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: in a gap between two fields of one group that holds a directive, the author's blank line
    /// in front of the #if is kept and none is inserted behind the #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void DirectiveInTheGapKeepsTheAuthorsBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;

                             #if DEBUG
                                 private int _b;
                             #endif
                                 private int _c;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the spec example: the fields of a split declaration with a comment in front of it are read as written after the
    /// split, so the author's blank line behind the last of them is removed when the next field is of the same group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // The coordinates
                                 private int _x, _y;

                                 private int _first;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // The coordinates
                                    private int _x;
                                    private int _y;
                                    private int _first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the author's blank line behind the last field of a split declaration with a comment in front of
    /// it is kept when the next field has another accessibility
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherAccessibility()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // The coordinates
                                 public int X, Y;

                                 private int _first;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // The coordinates
                                    public int X;
                                    public int Y;

                                    private int _first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the author's blank line behind the last field of a split declaration with a comment in
    /// front of it is kept when the next field is of another group because it is static
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // The coordinates
                                 public int X, Y;

                                 private static int s_first;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // The coordinates
                                    public int X;
                                    public int Y;

                                    private static int s_first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Group boundaries

    /// <summary>
    /// Verifies that instance fields of one accessibility with the volatile, readonly, required, and new modifiers, and a
    /// fixed-size buffer, form one group without blank lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void VolatileReadonlyRequiredNewAndFixedSizeBufferStartNoGroup()
    {
        // Arrange
        const string input = """
                             unsafe struct S
                             {
                                 public int _a;
                                 public volatile int _b;
                                 public readonly int _c;
                                 public required int _d;
                                 public new int _e;
                                 public fixed int _buf[4];
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that instance fields, instance field-like events, static field-like events, and static fields of one accessibility
    /// are separated from each other, because the kind decides the group next to the accessibility
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldsAndFieldLikeEventsOfOneAccessibilityAreSeparatedByKind()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _a;
                                 private event EventHandler E;
                                 private static event EventHandler S;
                                 private static int s_b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _a;

                                    private event EventHandler E;

                                    private static event EventHandler S;

                                    private static int s_b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an instance field, a static field, a constant, and another static field are separated from each other,
    /// because each declaration is of another group than the one in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void GroupsAreSeparatedWhateverTheirOrder()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;
                                 private static int s_b;
                                 private const int C1 = 1;
                                 private static int s_c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;

                                    private static int s_b;

                                    private const int C1 = 1;

                                    private static int s_c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line the author wrote between two declarations of different groups is kept, not removed and
    /// not doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLineBetweenGroupsIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private const int A = 1;

                                 private static int s_b;

                                 private int _c;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a field-like event and an event declared with accessors are not of one group, so they are separated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldLikeEventIsSeparatedFromEventWithAccessors()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public event EventHandler A;
                                 public event EventHandler B
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    public event EventHandler A;

                                    public event EventHandler B
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Group boundaries

    #region Blank lines and comments between fields of one group

    /// <summary>
    /// Verifies that every blank line of a run between two undocumented fields of one group is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void RunOfBlankLinesBetweenFieldsOfOneGroupIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;


                                 private int _b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;
                                    private int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between a field with a comment in front of it and an undocumented field of
    /// its group behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void NoBlankLineIsInsertedBehindCommentedField()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // a
                                 private int _a;
                                 private int _b;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a field behind a comment glued to its first token keeps the author's blank line above the comment, and
    /// the field behind it, with a glued comment of its own, gets one above its comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-018")]
    public void GluedCommentOfSecondFieldGetsBlankLineAbove()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;

                                 /* b */ private int _b;
                                 /* c */ private int _c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;

                                    /* b */ private int _b;

                                    /* c */ private int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a field behind a delimited documentation comment that starts its line gets the blank line above the
    /// comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public void GluedDocumentationCommentOfSecondFieldGetsBlankLineAbove()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _c;
                                 /** <summary>D</summary> */ private int _d;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _c;

                                    /** <summary>D</summary> */ private int _d;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a whole conditional group whose code the build does not compile, between two fields of one group, gets
    /// no blank line on either side
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-026")]
    public void DisabledGroupBetweenFieldsOfOneGroupGetsNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;
                             #if NEVER
                                 private int _b;
                             #endif
                                 private int _c;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a region between fields of one group is framed by the blank lines of the region rules, which the field
    /// rule does not remove
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-013")]
    public void RegionBetweenFieldsOfOneGroupKeepsTheRegionRules()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;
                                 #region R
                                 private int _b;
                                 #endregion
                                 private int _c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;

                                    #region R

                                    private int _b;

                                    #endregion // R

                                    private int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Blank lines and comments between fields of one group

    #endregion // Methods
}
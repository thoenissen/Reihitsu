using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the accessibility of the field groups: two neighbouring declarations of one kind are of one group
/// when they have the same accessibility, stated or given by C#, and are separated by a blank line when they do not
/// </summary>
[TestClass]
public class FieldGroupAccessibilityBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: each of the six accessibilities is a group of its own, and <c>protected internal</c> and
    /// <c>internal protected</c> state the same one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void EachOfTheSixAccessibilitiesIsAGroupOfItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A;
                                 internal int B;
                                 protected internal int D;
                                 internal protected int E;
                                 protected int F;
                                 private protected int G;
                                 private int _h;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                    internal int B;

                                    protected internal int D;
                                    internal protected int E;

                                    protected int F;

                                    private protected int G;

                                    private int _h;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a field without an accessibility modifier is of one group with the private fields of a class
    /// and with the public fields of an interface
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldWithoutAccessibilityModifierIsPrivateInAClassAndPublicInAnInterface()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A;
                                 int _b;
                                 private int _c;
                             }

                             interface I
                             {
                                 static int S;
                                 public static int T;
                                 private static int _u;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                    int _b;
                                    private int _c;
                                }

                                interface I
                                {
                                    static int S;
                                    public static int T;

                                    private static int _u;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a gap with a directive between two fields of different accessibility gets its blank line where
    /// the gap between two groups gets it, and one is inserted behind a field with a comment in front of it as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-026")]
    public void GapWithDirectiveBetweenTwoAccessibilitiesIsAGapBetweenTwoGroups()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // about A
                                 public int A;
                                 private int _b;
                             #if !NEVER
                                 public int D;
                             #endif
                                 private int _e;
                             #pragma warning disable CS0169
                                 public int F;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // about A
                                    public int A;

                                    private int _b;

                                #if !NEVER
                                    public int D;
                                #endif

                                    private int _e;

                                #pragma warning disable CS0169
                                    public int F;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Group boundaries

    /// <summary>
    /// Verifies that instance fields and static fields whose accessibilities alternate are separated at each change and stay in the
    /// order they are written in
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void AlternatingAccessibilitiesAreSeparatedAtEachChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A;
                                 private int _b;
                                 public int D;
                                 public static int S;
                                 private static int _t;
                                 public static int U;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                    private int _b;

                                    public int D;

                                    public static int S;

                                    private static int _t;

                                    public static int U;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessibility decides the group wherever its modifiers stand: the order of <c>private</c> and
    /// <c>protected</c> and a <c>static</c> or <c>readonly</c> in front of the accessibility start no group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void ModifierOrderDoesNotDecideTheGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private protected int A;
                                 protected private int B;
                                 protected int D;
                                 public static int S;
                                 static public int T;
                                 private static int _u;
                                 readonly static private int _v;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private protected int A;
                                    protected private int B;

                                    protected int D;

                                    public static int S;
                                    static public int T;

                                    private static int _u;
                                    readonly static private int _v;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a field without an accessibility modifier is of one group with the private fields of a struct, a record, a
    /// record struct, and a union, and of another group than the public ones
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldWithoutAccessibilityModifierIsPrivateInStructsRecordsAndUnions()
    {
        // Arrange
        const string input = """
                             struct S
                             {
                                 public int A;
                                 int _b;
                                 private int _c;
                             }

                             record R
                             {
                                 public int A;
                                 int _b;
                                 private int _c;
                             }

                             record struct T
                             {
                                 public int A;
                                 int _b;
                                 private int _c;
                             }

                             union U(int, string)
                             {
                                 public static int A;
                                 static int _b;
                                 private static int _c;
                             }
                             """;
        const string expected = """
                                struct S
                                {
                                    public int A;

                                    int _b;
                                    private int _c;
                                }

                                record R
                                {
                                    public int A;

                                    int _b;
                                    private int _c;
                                }

                                record struct T
                                {
                                    public int A;

                                    int _b;
                                    private int _c;
                                }

                                union U(int, string)
                                {
                                    public static int A;

                                    static int _b;
                                    private static int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a constant and a field-like event without an accessibility modifier are of one group with the public ones of an
    /// interface, and of another group than those with another accessibility
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void ConstantsAndEventsWithoutAccessibilityModifierArePublicInAnInterface()
    {
        // Arrange
        const string input = """
                             using System;

                             interface I
                             {
                                 const int A = 1;
                                 public const int B = 2;
                                 private const int D = 3;
                                 event EventHandler E;
                                 public event EventHandler F;
                                 protected event EventHandler G;
                                 static event EventHandler H;
                                 public static event EventHandler J;
                                 private static event EventHandler K;
                             }
                             """;
        const string expected = """
                                using System;

                                interface I
                                {
                                    const int A = 1;
                                    public const int B = 2;

                                    private const int D = 3;

                                    event EventHandler E;
                                    public event EventHandler F;

                                    protected event EventHandler G;

                                    static event EventHandler H;
                                    public static event EventHandler J;

                                    private static event EventHandler K;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the type that directly contains a field decides its default accessibility: a field without an accessibility
    /// modifier in a class nested in an interface is private
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void TypeThatDirectlyContainsTheFieldDecidesItsDefaultAccessibility()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 class N
                                 {
                                     int _a;
                                     private int _b;
                                     public int C;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    class N
                                    {
                                        int _a;
                                        private int _b;

                                        public int C;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a fixed-size buffer is of one group with the instance fields of its accessibility and separated from those of
    /// another accessibility
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FixedSizeBuffersAreGroupedByAccessibility()
    {
        // Arrange
        const string input = """
                             unsafe struct S
                             {
                                 public fixed int A[4];
                                 private fixed int _b[4];
                                 private int _c;
                             }
                             """;
        const string expected = """
                                unsafe struct S
                                {
                                    public fixed int A[4];

                                    private fixed int _b[4];
                                    private int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Group boundaries

    #region Blank lines, comments, and directives between two accessibilities

    /// <summary>
    /// Verifies that the blank line the author wrote between two fields of different accessibility is kept, not doubled, and that a
    /// run of blank lines there becomes one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLinesBetweenTwoAccessibilitiesBecomeOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A;

                                 private int _b;


                                 public int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                    private int _b;

                                    public int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line between two fields of different accessibility goes behind a comment that trails the first one and
    /// above the comments in front of the second one, and that one is inserted behind a field with a comment in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void CommentsBetweenTwoAccessibilitiesKeepTheirPlace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A; // a
                                 private int _b; /* b */
                                 public int D;
                                 // e
                                 private int _e;
                                 /* f */
                                 public int F;
                                 /* g */ private int _g;
                                 /// <summary>
                                 /// H
                                 /// </summary>
                                 public int H;
                                 /** <summary>I</summary> */ private int _i;
                                 public int J;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A; // a

                                    private int _b; /* b */

                                    public int D;

                                    // e
                                    private int _e;

                                    /* f */
                                    public int F;

                                    /* g */ private int _g;

                                    /// <summary>
                                    /// H
                                    /// </summary>
                                    public int H;

                                    /** <summary>I</summary> */ private int _i;

                                    public int J;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a whole conditional group whose code the build does not compile, between two fields of different accessibility,
    /// gets a blank line on both sides
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-026")]
    public void DisabledGroupBetweenTwoAccessibilitiesIsSeparatedOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A;
                             #if NEVER
                                 private int _b;
                             #endif
                                 private int _c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                #if NEVER
                                    private int _b;
                                #endif

                                    private int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that fields written on one line start a line each and are separated where their accessibility changes, and that the
    /// blank line goes above the attribute list of the second field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void FieldsOnOneLineAreBrokenAndSeparatedByAccessibility()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int A; private int _b; private int _c;
                                 [System.NonSerialized]
                                 public int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int A;

                                    private int _b;
                                    private int _c;

                                    [System.NonSerialized]
                                    public int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Blank lines, comments, and directives between two accessibilities

    #endregion // Methods
}
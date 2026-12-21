using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank lines around a deconstruction declaration, which the statement rules count as a local
/// declaration: which deconstructions count, the run of declarations they form, the assignments exempt behind them, the
/// statements they share a line with, and the comments and directives in the gaps around them
/// </summary>
[TestClass]
public class DeconstructionDeclarationBlankLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: every deconstruction declaration is separated as a local declaration, and the
    /// two deconstructing assignments that declare nothing stay expression statements
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public void SpecExampleEveryDeconstructionDeclarationIsALocalDeclaration()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                 {
                                     a++;
                                     var (b, c) = t;
                                     var d = b + c;
                                     M(d, f, t, n);
                                     (int e, int g) = t;
                                     M(e + g, f, t, n);
                                     (var h, f) = t;
                                     M(h + f, f, t, n);
                                     (f, (var i, _)) = n;
                                     M(i, f, t, n);
                                     var (_, _) = t;
                                     M(a, f, t, n);
                                     (a, f) = t;
                                     M(a, f, t, n);
                                     (_, _) = t;
                                     M(a, f, t, n);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                    {
                                        a++;

                                        var (b, c) = t;
                                        var d = b + c;

                                        M(d, f, t, n);

                                        (int e, int g) = t;

                                        M(e + g, f, t, n);

                                        (var h, f) = t;

                                        M(h + f, f, t, n);

                                        (f, (var i, _)) = n;

                                        M(i, f, t, n);

                                        var (_, _) = t;

                                        M(a, f, t, n);
                                        (a, f) = t;
                                        M(a, f, t, n);
                                        (_, _) = t;
                                        M(a, f, t, n);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a deconstruction declaration behind a label is a labeled statement, not a local
    /// declaration, so it gets no blank line behind <c>a++;</c>, and the local declaration and the call behind it are
    /// separated
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public void SpecExampleLabeledDeconstructionDeclarationIsALabeledStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                                     L: var (b, c) = t;
                                     var d = b + c;
                                     M(d, t);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        L: var (b, c) = t;

                                        var d = b + c;

                                        M(d, t);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: deconstruction declarations are separated as local declarations, and a
    /// deconstructing assignment without a declaration behind a local declaration is exempt as an assignment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-002")]
    [Requirement("SHARED-BLANK-009")]
    public void SpecExampleDeconstructionDeclarationsAreSeparatedAsLocalDeclarations()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int f, (int, int) t)
                                 {
                                     a++;
                                     var (b, c) = t;
                                     var d = b + c;
                                     M(d, f, t);
                                     var g = a;
                                     (a, f) = t;
                                     (var h, f) = t;
                                     M(h, f, t);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        a++;

                                        var (b, c) = t;
                                        var d = b + c;

                                        M(d, f, t);

                                        var g = a;
                                        (a, f) = t;

                                        (var h, f) = t;

                                        M(h, f, t);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a run of declarations stays together whichever syntax declares its variables, that a simple, a compound,
    /// and a deconstructing assignment behind a deconstruction declaration are exempt, and that the declaration behind each
    /// such assignment is separated from it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-002")]
    [Requirement("SHARED-BLANK-009")]
    public void DeconstructionDeclarationsJoinARunOfDeclarationsAndExemptTheAssignmentBehindThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int f, (int, int) t)
                                 {
                                     var b = a;
                                     var (c, d) = t;
                                     (var h, f) = t;
                                     a = c;
                                     var (e, g) = t;
                                     a += e;
                                     var (i, j) = t;
                                     (a, f) = t;
                                     var k = a + b + d + g + h + i + j;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var b = a;
                                        var (c, d) = t;
                                        (var h, f) = t;
                                        a = c;

                                        var (e, g) = t;
                                        a += e;

                                        var (i, j) = t;
                                        (a, f) = t;

                                        var k = a + b + d + g + h + i + j;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a mixed left side whose only declaration designates a discard, a declaration expression with a
    /// parenthesized designation as a tuple element, a nested designation, and a chained deconstruction whose outer left side
    /// declares are separated on both sides, and that statements which declare a variable elsewhere than as an element of a
    /// deconstruction's left side stay expression statements
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public void NestedChainedAndDiscardDeconstructionDeclarationsAreSeparatedOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private readonly int[] _arr = new int[1];

                                 void M(int a, int f, (int, int) t, (int, (int, int)) n, string s, object o)
                                 {
                                     a++;
                                     (int _, f) = t;
                                     a++;
                                     (f, var (j, k)) = n;
                                     a++;
                                     var (l, (m, w)) = n;
                                     a++;
                                     var (b, c) = (a, f) = t;
                                     a++;
                                     (_arr[N(out var x)], f) = t;
                                     (a, f) = (N(out var y), 1);
                                     a = N(out var z);
                                     int.TryParse(s, out var p);
                                     _ = o is int q;
                                     a++;
                                 }

                                 int N(out int x)
                                 {
                                     x = 0;

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private readonly int[] _arr = new int[1];

                                    void M(int a, int f, (int, int) t, (int, (int, int)) n, string s, object o)
                                    {
                                        a++;

                                        (int _, f) = t;

                                        a++;

                                        (f, var (j, k)) = n;

                                        a++;

                                        var (l, (m, w)) = n;

                                        a++;

                                        var (b, c) = (a, f) = t;

                                        a++;
                                        (_arr[N(out var x)], f) = t;
                                        (a, f) = (N(out var y), 1);
                                        a = N(out var z);
                                        int.TryParse(s, out var p);
                                        _ = o is int q;
                                        a++;
                                    }

                                    int N(out int x)
                                    {
                                        x = 0;

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the deconstruction declarations of a switch section are separated from the statements around them,
    /// except at the start of the section
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public void DeconstructionDeclarationsInASwitchSectionAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             var (b, c) = t;
                                             a++;
                                             var (d, e) = t;
                                             M(b + c + d + e, t);
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertBlankLinesAbove(input, ("var (b, c)", false), ("a++;", true), ("var (d, e)", true), ("M(b + c + d + e, t);", true));
    }

    /// <summary>
    /// Verifies that a deconstruction declaration that spans several lines is separated on both sides like one on a single
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public void MultiLineDeconstructionDeclarationsAreSeparatedOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                                     (var o,
                                      var p) = t;
                                     M(o + p, t);
                                     var (q, r) =
                                         t;
                                     M(q + r, t);
                                 }
                             }
                             """;

        // Act & Assert
        AssertBlankLinesAbove(input, ("(var o,", true), ("M(o + p, t);", true), ("var (q, r)", true), ("M(q + r, t);", true));
    }

    /// <summary>
    /// Verifies that the blank line in front of a deconstruction declaration goes above the line a block comment in front of
    /// it starts, and that the blank lines on both sides go below the line of an end-of-line comment, which stays on its
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-002")]
    [Requirement("SHARED-BLANK-009")]
    public void BlankLinesAroundDeconstructionDeclarationKeepCommentsOnTheirLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                                     /* c */ (int e, int g) = t;
                                     a++; // d
                                     var (b, c) = t; // after
                                     M(b + c + e + g, t);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;

                                        /* c */ (int e, int g) = t;

                                        a++; // d

                                        var (b, c) = t; // after

                                        M(b + c + e + g, t);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line in front of a deconstruction declaration, and the one behind it, goes behind a
    /// <c>#pragma</c> directive, in front of the comment that leads the statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-016")]
    [Requirement("SHARED-BLANK-009")]
    public void BlankLinesAroundDeconstructionDeclarationGoBehindPragmaInFrontOfComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                             #pragma warning disable CS0168
                                     // why
                                     var (b, c) = t;
                             #pragma warning restore CS0168
                                     // then
                                     M(b + c, t);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                #pragma warning disable CS0168

                                        // why
                                        var (b, c) = t;
                                #pragma warning restore CS0168

                                        // then
                                        M(b + c, t);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a deconstruction declaration directly behind a conditional group, and an expression statement directly
    /// behind one behind a deconstruction declaration, get no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-006")]
    [Requirement("SHARED-BLANK-009")]
    public void DeconstructionDeclarationDirectlyBehindConditionalGroupGetsNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                             #if DEBUG
                                     a++;
                             #endif
                                     var (b, c) = t;
                             #if DEBUG
                                     a++;
                             #endif
                                     M(b + c, t);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: a deconstruction declaration is split from an empty statement in front of it,
    /// starts its own line below a comment that starts behind the statement in front, and so does an expression statement
    /// below a comment that starts behind a deconstruction declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("SHARED-BLANK-009")]
    public void SpecExampleDeconstructionDeclarationIsSplitFromEmptyStatementAndCommentTail()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;
                                     ; var (b, c) = t;
                                     a++; /* x
                                     */ var (d, e) = t;
                                     var (f, g) = t; /* y
                                     */ M(a + b + c + d + e + f + g, t);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        ;

                                        var (b, c) = t;

                                        a++; /* x
                                        */

                                        var (d, e) = t;
                                        var (f, g) = t; /* y
                                        */

                                        M(a + b + c + d + e + f + g, t);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty statement behind a deconstruction declaration stays on its line, because no blank-line
    /// requirement applies to an empty statement behind a declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    [Requirement("SHARED-BLANK-009")]
    public void EmptyStatementBehindDeconstructionDeclarationStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, (int, int) t)
                                 {
                                     a++;

                                     var (d, e) = t; ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;

                                        var (d, e) = t;;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
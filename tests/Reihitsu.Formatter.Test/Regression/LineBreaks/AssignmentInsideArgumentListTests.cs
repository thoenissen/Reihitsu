using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for an argument list whose only line break stood around the operator of an assignment inside one of its
/// arguments: once that line break is joined, the list is laid out on the lines its arguments have (FMT-BREAK-047)
/// </summary>
[TestClass]
public class AssignmentInsideArgumentListTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body. Every line that does not start with a directive is indented to the
    /// statement column of the method body
    /// </summary>
    /// <param name="statements">The statements, starting at column zero</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        var lines = statements.Replace("\r\n", "\n")
                              .Split('\n')
                              .Select(line => line.Length == 0 || line.StartsWith('#') ? line : "        " + line);

        return $$"""
                 class C
                 {
                     void M(int a, int b)
                     {
                     }

                     void M(int a, int b, int c)
                     {
                     }

                     void L(System.Func<int, int> f, int b)
                     {
                     }

                     void P(string a, int b)
                     {
                     }

                     void R(ref int a, int b)
                     {
                     }

                     int Q(int[] a, int b)
                     {
                         return b;
                     }

                     void N(int x, int y, string s, bool c, int[] l)
                     {
                 {{string.Join("\n", lines)}}
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a wrap in front of or behind an assignment operator inside an argument, also inside a
    /// nested call, leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SpecExampleJoinedAssignmentLeavesItsListOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                 }

                                 int Length(string s)
                                 {
                                     return s.Length;
                                 }

                                 void N(int x, int y, string s)
                                 {
                                     M(x
                                         += 1, y);
                                     M(x +=
                                         1, y);
                                     M(y, x
                                         = 2);
                                     M(Length(s
                                              ??= "a"), y);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                    }

                                    int Length(string s)
                                    {
                                        return s.Length;
                                    }

                                    void N(int x, int y, string s)
                                    {
                                        M(x += 1, y);
                                        M(x += 1, y);
                                        M(y, x = 2);
                                        M(Length(s ??= "a"), y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line break between two arguments, a comment or a directive in front of the
    /// operator, a value that spans several lines, and a collection expression wrapped inside an element keep the list one
    /// argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                 }

                                 void M(int[] a, int b)
                                 {
                                 }

                                 int Add(int a, int b)
                                 {
                                     return a + b;
                                 }

                                 void N(int x, int y)
                                 {
                                     M(x
                                         += 1,
                                       y);
                                     M(x // c
                                         += 1, y);
                                     M(x
                             #if DEBUG
                             #endif
                                         += 1, y);
                                     M(x +=
                                         Add(y,
                                             2), y);
                                     M([x
                                         += 1, y], y);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                    }

                                    void M(int[] a, int b)
                                    {
                                    }

                                    int Add(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void N(int x, int y)
                                    {
                                        M(x += 1,
                                          y);
                                        M(x // c
                                          += 1,
                                          y);
                                        M(x
                                #if DEBUG
                                #endif
                                          += 1,
                                          y);
                                        M(x += Add(y,
                                                   2),
                                          y);
                                        M([
                                              x += 1,
                                              y
                                          ],
                                          y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the argument list of an object creation, an implicit object creation, a constructor
    /// initializer, and a primary constructor's base type, and the bracketed argument list of an element access, are judged once
    /// the join is made; a comment in front of the operator keeps an element of an element access spanning two lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SpecExampleEveryArgumentListOwnerIsJudgedOnceTheJoinIsMade()
    {
        // Arrange
        const string input = """
                             class B
                             {
                                 public B(int a, int b)
                                 {
                                 }
                             }

                             class D(int x, int y) : B(x
                                 += 1, y);

                             class E : B
                             {
                                 public E(int x, int y)
                                     : base(x
                                         += 1, y)
                                 {
                                 }

                                 int this[int a, int b] => a + b;

                                 void N(int x, int y)
                                 {
                                     var d = new B(x
                                         += 1, y);
                                     B e = new(x
                                         += 1, y);
                                     var i = this[x
                                         += 1,
                                         y];
                                     var k = this[x // c
                                         += 1, y];
                                 }
                             }
                             """;
        const string expected = """
                                class B
                                {
                                    public B(int a, int b)
                                    {
                                    }
                                }

                                class D(int x, int y) : B(x += 1, y);

                                class E : B
                                {
                                    public E(int x, int y)
                                        : base(x += 1, y)
                                    {
                                    }

                                    int this[int a, int b] => a + b;

                                    void N(int x, int y)
                                    {
                                        var d = new B(x += 1, y);
                                        B e = new(x += 1, y);
                                        var i = this[x += 1, y];
                                        var k = this[x // c
                                                     += 1, y];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>this</c> constructor initializer whose only line break stood in front of a compound assignment operator
    /// is laid out on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void ThisConstructorInitializerWithJoinedAssignmentIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public E(int a, int b)
                                 {
                                 }

                                 public E(int x)
                                     : this(x
                                         *= 2, x)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public E(int a, int b)
                                    {
                                    }

                                    public E(int x)
                                        : this(x *= 2, x)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element access whose only line break stood in front of a compound assignment operator is joined onto one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void ElementAccessWithJoinedAssignmentIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 int this[int a, int b] => a + b;

                                 void N(int x, int y)
                                 {
                                     var i = this[x
                                         += 1, y];
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    int this[int a, int b] => a + b;

                                    void N(int x, int y)
                                    {
                                        var i = this[x += 1, y];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a subtraction assignment wrapped in front of its operator in the first of two arguments leaves the list on one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SubtractionAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(x
                                 -= 1, y);
                             """);
        var expected = InMethod("M(x -= 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a shift assignment wrapped behind its operator in the first of two arguments leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void ShiftAssignmentWrappedBehindOperatorLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(x <<=
                                 1, y);
                             """);
        var expected = InMethod("M(x <<= 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a coalescing assignment wrapped in front of its operator as an argument of its own list leaves the list on one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void CoalescingAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine()
    {
        var input = InMethod("""
                             P(s
                                 ??= "a", y);
                             """);
        var expected = InMethod("""P(s ??= "a", y);""");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a simple assignment wrapped in front of its operator in the first of two arguments leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SimpleAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(x
                                 = 1, y);
                             """);
        var expected = InMethod("M(x = 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a compound assignment wrapped in the middle one of three arguments leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedInMiddleArgumentLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(y, x
                                 += 1, y);
                             """);
        var expected = InMethod("M(y, x += 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two compound assignments wrapped in two arguments of one list are both joined and leave the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void TwoAssignmentsWrappedInOneListLeaveListOnOneLine()
    {
        var input = InMethod("""
                             M(x
                                 += 1, y
                                 += 2, x);
                             """);
        var expected = InMethod("M(x += 1, y += 2, x);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind the opening parenthesis, next to a wrap in front of an assignment operator, leaves the
    /// list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void LineBreakBehindOpeningParenthesisAndJoinedAssignmentLeaveListOnOneLine()
    {
        var input = InMethod("""
                             M(
                                 x
                                 += 1, y);
                             """);
        var expected = InMethod("M(x += 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break in front of the closing parenthesis stays while the arguments, joined around an assignment
    /// operator, stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void LineBreakInFrontOfClosingParenthesisStaysWhileArgumentsStayOnOneLine()
    {
        var input = InMethod("""
                             M(x
                                 += 1, y
                             );
                             """);
        var expected = InMethod("""
                                M(x += 1, y
                                  );
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment wrapped inside a parenthesized argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedInsideParenthesesLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M((x
                                 += 1), y);
                             """);
        var expected = InMethod("M((x += 1), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment wrapped in a lambda's expression body inside an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedInLambdaBodyLeavesListOnOneLine()
    {
        var input = InMethod("""
                             L(v => v
                                 += 1, y);
                             """);
        var expected = InMethod("L(v => v += 1, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment wrapped in a branch of a conditional expression inside an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedInConditionalBranchLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(c ? x
                                 += 1 : 0, y);
                             """);
        var expected = InMethod("M(c ? x += 1 : 0, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment wrapped inside an interpolation hole of an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedInInterpolationHoleLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(y, $"{x
                                 += 1}".Length);
                             """);
        var expected = InMethod("""M(y, $"{x += 1}".Length);""");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment wrapped in a named argument and one wrapped next to a <c>ref</c> argument leave their lists on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWrappedNextToNamedOrRefArgumentLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(b: y, a: x
                                 += 1);
                             R(ref x, y
                                 += 1);
                             """);
        var expected = InMethod("""
                                M(b: y, a: x += 1);
                                R(ref x, y += 1);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an assignment whose value is a collection expression, wrapped on either side of its operator, leaves the list
    /// on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void AssignmentWithCollectionExpressionValueLeavesListOnOneLine()
    {
        var input = InMethod("""
                             Q(l =
                                 [1, 2], y);
                             Q(l
                                 = [1, 2], y);
                             """);
        var expected = InMethod("""
                                Q(l = [1, 2], y);
                                Q(l = [1, 2], y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the target's line in front of the operator keeps the wrap, so the list is one argument per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void BlockCommentOnTargetLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x /* c */
                                 += 1, y);
                             """);
        var expected = InMethod("""
                                M(x /* c */
                                  += 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the operator's line in front of the operator keeps the wrap, so the list is one argument
    /// per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void BlockCommentOnOperatorLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x
                                 /* c */ += 1, y);
                             """);
        var expected = InMethod("""
                                M(x
                                  /* c */ += 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line documentation comment on the target's line in front of the operator keeps the wrap, so the list
    /// is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void DocumentationBlockCommentOnTargetLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x /** c */
                                 += 1, y);
                             """);
        var expected = InMethod("""
                                M(x /** c */
                                  += 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of the operator keeps the wrap, so the list is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void PragmaDirectiveInFrontOfOperatorKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x
                             #pragma warning disable CS0168
                                 += 1, y);
                             """);
        var expected = InMethod("""
                                M(x
                                #pragma warning disable CS0168
                                  += 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text in front of the operator keeps the wrap, so the list is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void DisabledTextInFrontOfOperatorKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x
                             #if FALSE
                             disabled
                             #endif
                                 += 1, y);
                             """);
        var expected = InMethod("""
                                M(x
                                #if FALSE
                                disabled
                                #endif
                                  += 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrapped binary operator in the value of an assignment inside an argument keeps its wrap, so the list is one
    /// argument per line, while the assignment's own wrap is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void WrappedBinaryOperatorInAssignedValueKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(x
                                 = x
                                 + 1, y);
                             """);
        var expected = InMethod("""
                                M(x = x
                                      + 1,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switch expression between the argument and the assignment lays out its own lines, so the list is one
    /// argument per line although the assignment's wrap is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-047")]
    public void SwitchExpressionAroundAssignmentKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(c switch { true => x
                                 += 1, _ => 0 }, y);
                             """);
        var expected = InMethod("""
                                M(c switch
                                  {
                                      true => x += 1, _ => 0
                                  },
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
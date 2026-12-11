using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a list that holds an index and whose element holds a lambda with an attribute list the line-break
/// phase puts on its own line (FMT-BREAK-014): the line break behind the attribute list and the splits it causes in a nested
/// list do not count, so the index list is joined whichever other line break inside the element a join removes, for each of
/// the three parents of an index list; a line break the author wrote and a comment or a directive keep the list wrapped
/// </summary>
[TestClass]
public class IndexListLambdaAttributeLineBreakTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The declarations every fixture's method uses: an attribute, the indexers the index lists call, and the methods <c>N</c>
    /// </summary>
    private const string Prefix = """
                                  using System;

                                  class A : Attribute;

                                  class C
                                  {
                                      int this[Func<int, int> f, int i]
                                      {
                                          get => i;
                                          set
                                          {
                                          }
                                      }

                                      int this[Func<int, int, int> f, int i] => i;

                                      int this[int k, int i]
                                      {
                                          get => i;
                                          set
                                          {
                                          }
                                      }

                                      int N(int x)
                                      {
                                          return x;
                                      }

                                      int N(Func<int, int> f, int i)
                                      {
                                          return i;
                                      }

                                      void M(C m)
                                      {

                                  """;

    /// <summary>
    /// The declarations the fixtures with two call lists between the index list and the lambda use: an attribute, the indexers
    /// the index lists call, and the methods <c>N</c> and <c>P</c>
    /// </summary>
    private const string NestedCallsPrefix = """
                                             using System;

                                             class A : Attribute;

                                             class C
                                             {
                                                 int this[int k, int i]
                                                 {
                                                     get => i;
                                                     set
                                                     {
                                                     }
                                                 }

                                                 int N(Func<int, int> f, int i)
                                                 {
                                                     return i;
                                                 }

                                                 int P(int a, int b)
                                                 {
                                                     return b;
                                                 }

                                                 void M(C m)
                                                 {

                                             """;

    /// <summary>
    /// The end of every fixture
    /// </summary>
    private const string Suffix = """

                                      }
                                  }
                                  """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the example of FMT-BREAK-014 in which a lambda whose attribute list the phase puts on its own line leaves a list
    /// that holds an index joined, for each of the three parents and whichever other line break inside the element a join
    /// removes, also when the lambda splits a nested argument list; a line break the author wrote between the arguments of the
    /// nested list keeps the index list wrapped, and an argument list around the lambda gets one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void SpecExampleLambdaAttributeLineBreakLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[Func<int, int> f, int i]
                                 {
                                     get => i;
                                     set { }
                                 }

                                 int this[int k, int i] => i;

                                 void M(C m)
                                 {
                                     _ = m[[A] (int x) => N(
                                         x),
                                         1];
                                     _ = m[[A] (int x) => x
                                         .GetHashCode(),
                                         1];
                                     _ = m?[[A] (int x) => N(
                                         x),
                                         1];
                                     _ = m[N(
                                         [A] (int x) => x, 1),
                                         2];
                                     _ = new C { [[A] (int x) => N(
                                         x),
                                         1] = 2 };
                                     _ = m[N([A] (int x) => x,
                                         1),
                                         2];
                                     P([A] (int x) => x, 1);
                                 }

                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 int N(Func<int, int> f, int i)
                                 {
                                     return i;
                                 }

                                 void P(Func<int, int> f, int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[Func<int, int> f, int i]
                                    {
                                        get => i;
                                        set
                                        {
                                        }
                                    }

                                    int this[int k, int i] => i;

                                    void M(C m)
                                    {
                                        _ = m[[A]
                                              (int x) => N(x), 1];
                                        _ = m[[A]
                                              (int x) => x.GetHashCode(), 1];
                                        _ = m?[[A]
                                               (int x) => N(x), 1];
                                        _ = m[N([A]
                                                (int x) => x,
                                                1), 2];
                                        _ = new C
                                            {
                                                [[A]
                                                 (int x) => N(x), 1] = 2
                                            };
                                        _ = m[N([A]
                                                (int x) => x,
                                                1),
                                              2];
                                        P([A]
                                          (int x) => x,
                                          1);
                                    }

                                    int N(int x)
                                    {
                                        return x;
                                    }

                                    int N(Func<int, int> f, int i)
                                    {
                                        return i;
                                    }

                                    void P(Func<int, int> f, int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join of a lambda parameter's attribute list onto its parameter, inside a lambda whose own attribute list
    /// the phase puts on its own line, leaves the index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ParameterAttributeJoinInsideAnAttributedLambdaLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[[A] (int x, [A]
                                           int y) => x,
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[[A]
                                                (int x, [A] int y) => x, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the chain join inside an attributed lambda leaves the list of a conditional element access and of an implicit
    /// element access joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ChainJoinInsideAnAttributedLambdaLeavesConditionalAndImplicitIndexListsJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m?[[A] (int x) => x
                                           .GetHashCode(),
                                           1];
                                       _ = new C { [[A] (int x) => x
                                           .GetHashCode(),
                                           1] = 2 };
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m?[[A]
                                                 (int x) => x.GetHashCode(), 1];
                                          _ = new C
                                              {
                                                  [[A]
                                                   (int x) => x.GetHashCode(), 1] = 2
                                              };
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed lambda that splits a nested argument list, whose opening parenthesis the phase joins, leaves the
    /// list of a conditional element access and of an implicit element access joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AttributedLambdaSplittingANestedCallLeavesConditionalAndImplicitIndexListsJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m?[N(
                                           [A] (int x) => x, 1),
                                           2];
                                       _ = new C { [N(
                                           [A] (int x) => x, 1),
                                           2] = 2 };
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m?[N([A]
                                                   (int x) => x,
                                                   1), 2];
                                          _ = new C
                                              {
                                                  [N([A]
                                                     (int x) => x,
                                                     1), 2] = 2
                                              };
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join of a closing parenthesis inside an attributed lambda leaves the index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ClosingParenthesisJoinInsideAnAttributedLambdaLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[[A] (int x) => N(x
                                           ),
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[[A]
                                                (int x) => N(x), 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index list nested in an element of another index list, whose attributed lambda holds a line break the phase
    /// joins, is joined, and so is the index list around it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void NestedIndexListWithAJoinInsideAnAttributedLambdaLeavesTheOuterIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[m[[A] (int x) => N(
                                           x), 1],
                                           2];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[m[[A]
                                                  (int x) => N(x), 1], 2];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index list nested in an element of another index list, whose attributed lambda is written on one line, is
    /// joined, and so is the index list around it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void NestedIndexListWithAnAttributedLambdaOnOneLineLeavesTheOuterIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[m[[A] (int x) => x, 1],
                                           2];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[m[[A]
                                                  (int x) => x, 1], 2];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment in front of an argument of a call inside an attributed lambda keeps that line break,
    /// and the comment between the brackets keeps the index list as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-014")]
    public void EndOfLineCommentInsideAnAttributedLambdaKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[[A] (int x) => N( // c
                                           x),
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[[A]
                                                (int x) => N( // c
                                                             x),
                                                1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of an argument of a call inside an attributed lambda keeps that line break, and
    /// the directive between the brackets keeps the index list as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-014")]
    public void PragmaDirectiveInsideAnAttributedLambdaKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[[A] (int x) => N(
                               #pragma warning disable CS0168
                                           x),
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[[A]
                                                (int x) => N(
                                  #pragma warning disable CS0168
                                                             x),
                                                1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed lambda that splits the inner of two nested argument lists leaves the index list joined: the
    /// splits it causes count at no depth, while both argument lists get one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AttributedLambdaSplittingTwoNestedCallsLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = NestedCallsPrefix
                             + """
                                       _ = m[P(N(
                                           [A] (int x) => x, 1), 2),
                                           3];
                               """
                             + Suffix;
        const string expected = NestedCallsPrefix
                                + """
                                          _ = m[P(N([A]
                                                    (int x) => x,
                                                    1),
                                                  2), 3];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed lambda that splits the inner of two nested argument lists leaves the list of a conditional
    /// element access and of an implicit element access joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AttributedLambdaSplittingTwoNestedCallsLeavesConditionalAndImplicitIndexListsJoined()
    {
        // Arrange
        const string input = NestedCallsPrefix
                             + """
                                       _ = m?[P(N(
                                           [A] (int x) => x, 1), 2),
                                           3];
                                       _ = new C { [P(N(
                                           [A] (int x) => x, 1), 2),
                                           3] = 2 };
                               """
                             + Suffix;
        const string expected = NestedCallsPrefix
                                + """
                                          _ = m?[P(N([A]
                                                     (int x) => x,
                                                     1),
                                                   2), 3];
                                          _ = new C
                                              {
                                                  [P(N([A]
                                                       (int x) => x,
                                                       1),
                                                     2), 3] = 2
                                              };
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break the author wrote between the arguments of the outer of two nested argument lists around an
    /// attributed lambda counts and keeps the index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AuthorWrittenLineBreakInTheOuterOfTwoNestedCallsKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = NestedCallsPrefix
                             + """
                                       _ = m[P(N([A] (int x) => x, 1),
                                           2),
                                           3];
                               """
                             + Suffix;
        const string expected = NestedCallsPrefix
                                + """
                                          _ = m[P(N([A]
                                                    (int x) => x,
                                                    1),
                                                  2),
                                                3];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break the author wrote between the arguments of the inner of two nested argument lists around an
    /// attributed lambda counts and keeps the index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AuthorWrittenLineBreakInTheInnerOfTwoNestedCallsKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = NestedCallsPrefix
                             + """
                                       _ = m[P(N([A] (int x) => x,
                                           1), 2),
                                           3];
                               """
                             + Suffix;
        const string expected = NestedCallsPrefix
                                + """
                                          _ = m[P(N([A]
                                                    (int x) => x,
                                                    1),
                                                  2),
                                                3];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
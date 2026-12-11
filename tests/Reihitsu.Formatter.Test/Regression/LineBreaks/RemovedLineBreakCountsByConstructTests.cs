using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for how a line break that a join of the line-break phase removes counts by the construct around it
/// (FMT-BREAK-063): it does not count for a list, an index list, a conditional expression, an array initializer, or a parameter
/// list, it counts for a collection expression and a list pattern, and a line break a comment keeps is not removed and counts
/// </summary>
[TestClass]
public class RemovedLineBreakCountsByConstructTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the example of FMT-BREAK-063 in which the removed line breaks leave an argument list, a nested argument list, an
    /// index list, a conditional expression, an array initializer, and a parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-063")]
    public void SpecExampleRemovedLineBreaksLeaveListsConditionalAndInitializerOnOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M(int[] a, int[,] g, int i, bool b)
                                 {
                                     N(a
                                         .Length, -
                                         i);
                                     N(N(
                                         i, 1), 0);
                                     _ = g[N(i
                                         ),
                                         0];

                                     var x = b ? N
                                         (i) : i
                                         ++;
                                     var y = new[] { N
                                         (i), 0 };
                                 }

                                 void P([A]
                                     int a, int b = int
                                     .MaxValue)
                                 {
                                 }

                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 int N(int x, int y)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M(int[] a, int[,] g, int i, bool b)
                                    {
                                        N(a.Length, -i);
                                        N(N(i, 1), 0);
                                        _ = g[N(i), 0];

                                        var x = b ? N(i) : i++;
                                        var y = new[] { N(i), 0 };
                                    }

                                    void P([A] int a, int b = int.MaxValue)
                                    {
                                    }

                                    int N(int x)
                                    {
                                        return x;
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-063 in which a collection expression and a list pattern still count the removed line
    /// break and get one element per line, and a collection expression in an argument makes its argument list one argument per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-063")]
    public void SpecExampleCollectionExpressionAndListPatternCountTheRemovedLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i, int[] o)
                                 {
                                     int[] z = [N
                                         (i), 0];

                                     N(Sum([N
                                         (i), 0]), 0);
                                     _ = o is [>
                                         1, 2];
                                 }

                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 int N(int x, int y)
                                 {
                                     return x;
                                 }

                                 int Sum(int[] v)
                                 {
                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i, int[] o)
                                    {
                                        int[] z = [
                                                      N(i),
                                                      0
                                                  ];

                                        N(Sum([
                                                  N(i),
                                                  0
                                              ]),
                                          0);
                                        _ = o is [
                                                     > 1,
                                                     2
                                                 ];
                                    }

                                    int N(int x)
                                    {
                                        return x;
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }

                                    int Sum(int[] v)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-063 in which a comment keeps the line break in front of the first link, which is then
    /// not removed and counts, so the argument list gets one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-063")]
    public void SpecExampleCommentKeepsTheLineBreakWhichCounts()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] a, int i)
                                 {
                                     N(a // c
                                         .Length, i);
                                 }

                                 int N(int x, int y)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] a, int i)
                                    {
                                        N(a // c
                                          .Length,
                                          i);
                                    }

                                    int N(int x, int y)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
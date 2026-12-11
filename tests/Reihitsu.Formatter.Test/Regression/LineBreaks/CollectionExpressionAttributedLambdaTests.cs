using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a collection expression whose later element is a lambda with an attribute list the line-break phase
/// puts on its own line (FMT-BREAK-022): the line break the phase writes inside the element counts as one the author wrote, so
/// the collection expression gets one element per line in the first pass, also as an argument and inside a list that holds an
/// index, where it spans several lines and keeps the index list wrapped (FMT-BREAK-014)
/// </summary>
[TestClass]
public class CollectionExpressionAttributedLambdaTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a collection expression in a declaration whose later element is an attributed lambda gets one element per
    /// line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void CollectionExpressionWithAnAttributedLambdaGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M()
                                 {
                                     Func<int, int>[] g = [null, [A] (int x) => x];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int>[] g = [
                                                                 null,
                                                                 [A]
                                                                     (int x) => x
                                                             ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression in an argument whose later element is an attributed lambda gets one element per line
    /// in the first pass, and the argument list around it one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void CollectionExpressionArgumentWithAnAttributedLambdaGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M()
                                 {
                                     P([null, [A] (int x) => x], 1);
                                 }

                                 void P(Func<int, int>[] f, int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M()
                                    {
                                        P([
                                              null,
                                              [A]
                                                  (int x) => x
                                          ],
                                          1);
                                    }

                                    void P(Func<int, int>[] f, int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression with an attributed lambda inside a wrapped list that holds an index gets one element
    /// per line in the first pass, and its line breaks keep the index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-022")]
    public void CollectionExpressionWithAnAttributedLambdaInsideAnIndexKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[Func<int, int>[] f, int i] => i;

                                 void M(C m)
                                 {
                                     _ = m[(Func<int, int>[])[null, [A] (int x) => x],
                                         1];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[Func<int, int>[] f, int i] => i;

                                    void M(C m)
                                    {
                                        _ = m[(Func<int, int>[])[
                                                                    null,
                                                                    [A]
                                                                        (int x) => x
                                                                ],
                                              1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
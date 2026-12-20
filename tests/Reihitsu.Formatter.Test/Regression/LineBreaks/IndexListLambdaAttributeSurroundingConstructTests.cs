using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a list that holds an index and whose element holds a lambda with an attribute list of its own inside
/// a conditional expression or an array initializer: the list stays on the lambda's line (FMT-BREAK-027), so the conditional and
/// the array initializer stay on one line and the index list is joined (FMT-BREAK-014), also where a line break was written
/// behind the lambda's list; a line break the phase writes in any case keeps the list wrapped
/// </summary>
[TestClass]
public class IndexListLambdaAttributeSurroundingConstructTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The declarations every fixture's method uses: an attribute, the indexer the index lists call, and the method <c>N</c>
    /// </summary>
    private const string Prefix = """
                                  using System;

                                  class A : Attribute;

                                  class C
                                  {
                                      int this[object f, int i]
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

                                      void M(C m, bool c, bool d)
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
    /// Verifies that a conditional expression and an array initializer around an attributed lambda stay on one line and leave the
    /// index list joined, for an implicit element access too, also where a line break was written behind the lambda's attribute
    /// list, while the line breaks of a conditional with a nested conditional in a branch keep their index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-027")]
    public void ConditionalAndArrayInitializerAroundAnAttributedLambdaLeaveTheIndexListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[object f, int i]
                                 {
                                     get => i;
                                     set { }
                                 }

                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 void M(C m, bool c, bool d)
                                 {
                                     _ = m[c ? [A] (int y) => N(
                                         y) : null,
                                         1];
                                     _ = m[new Func<int, int>[] { null, [A] (int y) => N(
                                         y) },
                                         1];
                                     _ = new C { [new Func<int, int>[] { null, [A] (int y) => N(
                                         y) },
                                         1] = 2 };
                                     _ = m[c ? [A]
                                         (int y) => y : null,
                                         1];
                                     _ = m[c ? d ? [A] (int y) => y : null : null,
                                         1];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[object f, int i]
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

                                    void M(C m, bool c, bool d)
                                    {
                                        _ = m[c ? [A] (int y) => N(y) : null, 1];
                                        _ = m[new Func<int, int>[] { null, [A] (int y) => N(y) }, 1];
                                        _ = new C
                                            {
                                                [new Func<int, int>[] { null, [A] (int y) => N(y) }, 1] = 2
                                            };
                                        _ = m[c ? [A] (int y) => y : null, 1];
                                        _ = m[c
                                                  ? d
                                                      ? [A] (int y) => y
                                                      : null
                                                  : null,
                                              1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional expression written on one line around an attributed lambda stays on one line and leaves the
    /// index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-027")]
    public void ConditionalWrittenOnOneLineAroundAnAttributedLambdaLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[c ? [A] (int y) => y : null,
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[c ? [A] (int y) => y : null, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer written on one line around an attributed lambda keeps its braces on its line and leaves
    /// the index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-027")]
    public void ArrayInitializerWrittenOnOneLineAroundAnAttributedLambdaLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[new Func<int, int>[] { null, [A] (int y) => y },
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[new Func<int, int>[] { null, [A] (int y) => y }, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer and a parenthesized conditional expression around an attributed lambda stay on one line
    /// and leave the list of a conditional element access joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-027")]
    public void ArrayInitializerAndConditionalAroundAnAttributedLambdaLeaveAConditionalIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m?[new Func<int, int>[] { null, [A] (int y) => N(
                                           y) },
                                           1];
                                       _ = m?[(c ? [A] (int y) => N(
                                           y) : null),
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m?[new Func<int, int>[] { null, [A] (int y) => N(y) }, 1];
                                          _ = m?[(c ? [A] (int y) => N(y) : null), 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break the author wrote behind a lambda's attribute list inside an array initializer is removed, so
    /// the array initializer stays on one line and the index list is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakWrittenBehindTheAttributeListInsideAnArrayInitializerIsRemovedAndTheIndexListJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                       _ = m[new Func<int, int>[] { null, [A]
                                           (int y) => y },
                                           1];
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                          _ = m[new Func<int, int>[] { null, [A] (int y) => y }, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
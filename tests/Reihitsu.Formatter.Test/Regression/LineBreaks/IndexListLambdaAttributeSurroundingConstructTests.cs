using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a list that holds an index and whose element holds a lambda with an attribute list the line-break
/// phase puts on its own line inside a conditional expression or an array initializer (FMT-BREAK-014): the element is judged as
/// if the lambda's attribute list stayed on the lambda's line, so the line breaks the conditional and the array initializer get
/// only because the lambda spans two lines do not count and the index list is joined; a line break the author wrote and a line
/// break the phase writes in any case keep the list wrapped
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
    /// Verifies the example of FMT-BREAK-014 in which the line breaks a lambda's attribute list causes in a conditional
    /// expression and in an array initializer around the lambda do not count, for an implicit element access too, while a line
    /// break the author wrote behind the lambda's attribute list and the line breaks of a conditional with a nested conditional
    /// in a branch keep their index lists wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void SpecExampleConditionalAndArrayInitializerAroundAnAttributedLambdaLeaveTheIndexListJoined()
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
                                        _ = m[c
                                                  ? [A]
                                              (int y) => N(y)
                                                  : null, 1];
                                        _ = m[new Func<int, int>[]
                                              {
                                                  null, [A]
                                                      (int y) => N(y)
                                              }, 1];
                                        _ = new C
                                            {
                                                [new Func<int, int>[]
                                                 {
                                                     null, [A]
                                                         (int y) => N(y)
                                                 }, 1] = 2
                                            };
                                        _ = m[c
                                                  ? [A]
                                              (int y) => y
                                                  : null,
                                              1];
                                        _ = m[c
                                                  ? d
                                                      ? [A]
                                              (int y) => y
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
    /// Verifies that a conditional expression written on one line around an attributed lambda, which the phase lays out one branch
    /// per line only because the lambda spans two lines, leaves the index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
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
                                          _ = m[c
                                                    ? [A]
                                                (int y) => y
                                                    : null, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer written on one line around an attributed lambda, whose braces the phase puts on lines of
    /// their own only because the lambda spans two lines, leaves the index list joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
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
                                          _ = m[new Func<int, int>[]
                                                {
                                                    null, [A]
                                                        (int y) => y
                                                }, 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line breaks an attributed lambda causes in an array initializer and in a parenthesized conditional
    /// expression leave the list of a conditional element access joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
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
                                          _ = m?[new Func<int, int>[]
                                                 {
                                                     null, [A]
                                                         (int y) => N(y)
                                                 }, 1];
                                          _ = m?[(c
                                                      ? [A]
                                                 (int y) => N(y)
                                                      : null), 1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break the author wrote behind a lambda's attribute list inside an array initializer counts and keeps
    /// the index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void AuthorWrittenLineBreakBehindTheAttributeListInsideAnArrayInitializerKeepsTheIndexListWrapped()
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
                                          _ = m[new Func<int, int>[]
                                                {
                                                    null, [A]
                                                        (int y) => y
                                                },
                                                1];
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
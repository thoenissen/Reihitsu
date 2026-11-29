using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that an accessor list of which only some accessors have no body is not a simple auto-property accessor list
/// (FMT-BREAK-024), so it is laid out with one accessor per line (FMT-BREAK-025)
/// </summary>
[TestClass]
public class MixedAccessorListLayoutTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a property on one line whose first accessor has no body and whose second accessor has an expression body
    /// is laid out with one accessor per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-025")]
    public void PropertyWhoseSecondAccessorHasAnExpressionBodyIsLaidOut()
    {
        const string input = """
                             class C
                             {
                                 public int Value { get; set => field = value; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int Value
                                    {
                                        get;
                                        set => field = value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property on one line whose first accessor has an expression body and whose second accessor has no body
    /// is laid out with one accessor per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-025")]
    public void PropertyWhoseFirstAccessorHasAnExpressionBodyIsLaidOut()
    {
        const string input = """
                             class C
                             {
                                 public int Value { get => field; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int Value
                                    {
                                        get => field;
                                        set;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property laid out over several lines, whose first accessor has no body and whose second accessor has an
    /// expression body, is not collapsed onto one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-025")]
    public void LaidOutPropertyWithAnExpressionBodiedAccessorIsNotCollapsed()
    {
        const string input = """
                             class C
                             {
                                 public int Value
                                 {
                                     get;
                                     set => field = value;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    #endregion // Tests
}
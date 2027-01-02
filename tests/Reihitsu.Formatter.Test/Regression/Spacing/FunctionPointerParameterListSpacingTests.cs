using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the angle brackets of a function pointer's parameter list: no whitespace on either side of the
/// <c>&lt;</c> and none in front of the <c>&gt;</c>, whatever stands in front of the <c>&lt;</c>, as for a type argument list
/// </summary>
[TestClass]
public class FunctionPointerParameterListSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the parameter list behind <c>delegate*</c>, behind a calling-convention list, and
    /// behind <c>managed</c> loses the whitespace around its <c>&lt;</c> and in front of its <c>&gt;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-005")]
    public void SpecExampleFunctionPointerParameterListIsTight()
    {
        // Arrange
        const string input = """
                             unsafe class C
                             {
                                 delegate* < int, void > _f;
                                 delegate* unmanaged[Cdecl] < int, void > _g;
                                 delegate* managed <int> _h;
                             }
                             """;
        const string expected = """
                                unsafe class C
                                {
                                    delegate*<int, void> _f;
                                    delegate* unmanaged[Cdecl]<int, void> _g;
                                    delegate* managed<int> _h;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the places the specification example does not show: a nested function pointer, whose two closing brackets come
    /// together, <c>unmanaged</c> without a calling-convention list, a local's type, a parameter's type, and a <c>typeof</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-005")]
    public void FunctionPointerParameterListsInEveryPlaceAreTight()
    {
        // Arrange
        const string input = """
                             unsafe class C
                             {
                                 delegate*<int, delegate* <int> > _n;
                                 delegate* unmanaged < int > _u;

                                 void M(delegate* < int, void > p)
                                 {
                                     delegate* < int, int > l = null;
                                     var t = typeof(delegate* < int, void >);
                                 }
                             }
                             """;
        const string expected = """
                                unsafe class C
                                {
                                    delegate*<int, delegate*<int>> _n;
                                    delegate* unmanaged<int> _u;

                                    void M(delegate*<int, void> p)
                                    {
                                        delegate*<int, int> l = null;
                                        var t = typeof(delegate*<int, void>);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
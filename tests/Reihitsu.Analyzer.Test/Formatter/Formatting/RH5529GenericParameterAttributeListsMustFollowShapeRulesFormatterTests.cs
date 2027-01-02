using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5529GenericParameterAttributeListsMustFollowShapeRulesFormatterTests : FormatterTestsBase<RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the rule violation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesRuleViolation()
    {
        const string input = """
                                internal class Example<[typevar: First] {|#0:[typevar: Second]|} T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                
                             """;
        const string fixedData = """
                                 internal class Example<[typevar: First, Second] T>;

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter gives two <c>typevar:</c> lists of a generic class a line each, without merging them, and
    /// that the rule reports neither list before or after, while the lists of the class's type parameter are merged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyFormatterPlacesTypevarListsOfAClassOnTheirOwnLinesAndTheRuleIsClean()
    {
        const string input = """
                             using System;

                             internal sealed class A : Attribute;
                             internal sealed class B : Attribute;

                             [typevar: A] [typevar: B] internal class D<[typevar: A] {|#0:[typevar: B]|} T>;
                             """;
        const string fixedData = """
                                 using System;

                                 internal sealed class A : Attribute;

                                 internal sealed class B : Attribute;

                                 [typevar: A]
                                 [typevar: B]
                                 internal class D<[typevar: A, B] T>;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}
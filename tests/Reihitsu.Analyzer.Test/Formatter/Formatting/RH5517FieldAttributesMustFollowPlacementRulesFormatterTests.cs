using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5517FieldAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5517FieldAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5517FieldAttributesMustFollowPlacementRulesAnalyzer>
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
                                internal class Example
                                {
                                    {|#0:[First]|} internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal int value;
                                 }

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a field specifier on an accessor of a single-line auto-property stays untouched
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsFieldSpecifierOnSingleLinePropertyAccessor()
    {
        const string input = """
                             internal class Example
                             {
                                 public int Value { [field: First] get; set; }
                             }

                             sealed class FirstAttribute : System.Attribute;

                             sealed class SecondAttribute : System.Attribute;
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter starts the list of a field and of an enum member behind an opening brace, a field, and a comma on its own line,
    /// which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("FMT-BREAK-027")]
    public async Task FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic()
    {
        const string input = """
                             class C { {|RH5517:[A]|}
                                 int _a; {|RH5517:[A]|}
                                 int _b;
                             }

                             enum E
                             {
                                 V, {|RH5517:[A]|}
                                 W
                             }

                             sealed class A : System.Attribute;
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     int _a;
                                     [A]
                                     int _b;
                                 }

                                 enum E
                                 {
                                     V,
                                     [A]
                                     W
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
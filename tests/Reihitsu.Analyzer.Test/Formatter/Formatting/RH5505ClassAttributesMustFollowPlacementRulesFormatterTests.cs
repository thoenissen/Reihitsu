using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5505ClassAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5505ClassAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5505ClassAttributesMustFollowPlacementRulesAnalyzer>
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
                                {|#0:[First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                
                             """;
        const string fixedData = """
                                 [First]
                                 internal class Example;

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter starts the list of a class behind a using directive, a type, and the opening brace of a namespace on its own
    /// line, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("FMT-BREAK-027")]
    public async Task FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic()
    {
        const string input = """
                             using System; {|RH5505:[A]|}
                             class C
                             {
                                 int _a;
                             } {|RH5505:[A]|}
                             class D
                             {
                                 int _a;
                             }

                             namespace N { {|RH5505:[A]|}
                                 class E
                                 {
                                     int _a;
                                 }
                             }

                             sealed class A : System.Attribute;
                             """;
        const string fixedData = """
                                 using System;

                                 [A]
                                 class C
                                 {
                                     int _a;
                                 }

                                 [A]
                                 class D
                                 {
                                     int _a;
                                 }

                                 namespace N
                                 {
                                     [A]
                                     class E
                                     {
                                         int _a;
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter starts the list of a class behind an empty top-level statement on its own line, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("FMT-BREAK-007")]
    public async Task FormatterStartsAListBehindAnEmptyTopLevelStatementOnItsOwnLineAndClearsTheDiagnostic()
    {
        const string input = """
                             int i = 0;
                             i++; ; {|RH5505:[A]|}
                             class C
                             {
                                 int _a;
                             }

                             sealed class A : System.Attribute;
                             """;
        const string fixedData = """
                                 int i = 0;
                                 i++;;

                                 [A]
                                 class C
                                 {
                                     int _a;
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFormatter(input, fixedData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    #endregion // Tests
}
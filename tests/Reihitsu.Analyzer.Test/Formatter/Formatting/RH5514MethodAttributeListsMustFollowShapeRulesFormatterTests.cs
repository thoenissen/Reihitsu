using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5514MethodAttributeListsMustFollowShapeRulesFormatterTests : FormatterTestsBase<RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer>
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
                                    {|#0:[First, Second]|}
                                    internal void M() { }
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
                                     [Second]
                                     internal void M()
                                     {
                                     }
                                 }

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits a list whose second attribute stands on the next line behind a single space
    /// into one list per line in one pass, stable on a second pass, under LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public async Task VerifyFormatterSplitsAListWithALineBreakBetweenItsAttributesInOnePass()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:[First,
                              Second]|}
                                 internal void M()
                                 {
                                 }
                             }
                             sealed class FirstAttribute : System.Attribute;
                             sealed class SecondAttribute : System.Attribute;
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     [Second]
                                     internal void M()
                                     {
                                     }
                                 }

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter merges two own attribute lists of one target of a lambda into one list on the lambda's
    /// line, which the rule does not report, so formatter and rule agree
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyFormatterMergesTheListsOfALambdaAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = [A] [B] (int x) => x;
                                    }
                                }

                                sealed class A : Attribute;

                                sealed class B : Attribute;
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = [A, B] (int x) => x;
                                     }
                                 }

                                 sealed class A : Attribute;

                                 sealed class B : Attribute;
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}
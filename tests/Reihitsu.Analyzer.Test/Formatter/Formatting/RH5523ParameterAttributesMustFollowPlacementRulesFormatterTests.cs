using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer>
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
                                    internal void M({|#0:[First]|}
                                                    int value) { }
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
                                     internal void M([First] int value)
                                     {
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute;
                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter fixes the rule violation on an interface indexer's parameter and gives the indexer its
    /// one-line accessor list in the same pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesRuleViolationOnInterfaceIndexerParameterAndKeepsTheAccessorListOnOneLine()
    {
        const string input = """
                             internal interface IExample
                             {
                                 int this[{|#0:[First]|}
                                          int value] { get; }
                             }

                             internal sealed class FirstAttribute : System.Attribute;
                             """;
        const string fixedData = """
                                 internal interface IExample
                                 {
                                     int this[[First] int value] { get; }
                                 }

                                 internal sealed class FirstAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins a <c>param:</c> list written above a method and above a setter in an accessor list
    /// over several lines onto the owner's line, which clears the rule's reports of those lists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public async Task VerifyFormatterJoinsParamListsOfAMethodAndASetterOntoTheirOwnersLines()
    {
        const string input = """
                             using System;

                             internal sealed class A : Attribute;

                             internal class C
                             {
                                 private int _v;

                                 {|#0:[param: A]|}
                                 internal void M()
                                 {
                                 }

                                 internal int P
                                 {
                                     get => _v;
                                     {|#1:[param: A]|}
                                     set => _v = value;
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 internal sealed class A : Attribute;

                                 internal class C
                                 {
                                     private int _v;

                                     [param: A] internal void M()
                                     {
                                     }

                                     internal int P
                                     {
                                         get => _v;
                                         [param: A] set => _v = value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list in front of a list of another target on the same line, with the method on the next
    /// line, is the shape the formatter leaves unchanged and the rule leaves unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public async Task VerifyFormatterKeepsAParamListInFrontOfAListOfAnotherTargetAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                internal sealed class A : Attribute;
                                internal sealed class B : Attribute;

                                internal class C
                                {
                                    [param: A] [B]
                                    internal void U()
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}
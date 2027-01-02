using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5524ParameterAttributeListsMustFollowShapeRulesFormatterTests : FormatterTestsBase<RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzer>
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
                                    internal void M([First] {|#0:[Second]|} int value) { }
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
                                     internal void M([First, Second] int value)
                                     {
                                     }
                                 }

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins a parameter separated from its merged attribute lists by a blank line onto the merged list's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterJoinsParameterWhenBlankLineFollowsTheGroup()
    {
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([First]
                                                 {|#0:[Second]|}

                                                 int id)
                                 {
                                 }
                             }

                             internal sealed class FirstAttribute : System.Attribute;

                             internal sealed class SecondAttribute : System.Attribute;
                             """;
        const string fixedData = """
                                 namespace Demo;

                                 internal class Example
                                 {
                                     internal void M([First, Second] int id)
                                     {
                                     }
                                 }

                                 internal sealed class FirstAttribute : System.Attribute;

                                 internal sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits a <c>param:</c> list with several attributes on a method and does not merge the
    /// <c>param:</c> lists of a setter in an accessor list over several lines, giving each list a line of its own, and that the
    /// rule reports none of these lists before or after
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-BREAK-032")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyFormatterSplitsParamListsOfAMethodAndASetterAndTheRuleIsClean()
    {
        const string input = """
                             using System;

                             internal sealed class A : Attribute;
                             internal sealed class B : Attribute;

                             internal class C
                             {
                                 private int _v;

                                 [param: A, B]
                                 internal void M(int a)
                                 {
                                 }

                                 internal int P
                                 {
                                     get => _v;
                                     [param: A] [param: B] set => _v = value;
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 internal sealed class A : Attribute;

                                 internal sealed class B : Attribute;

                                 internal class C
                                 {
                                     private int _v;

                                     [param: A]
                                     [param: B]
                                     internal void M(int a)
                                     {
                                     }

                                     internal int P
                                     {
                                         get => _v;
                                         [param: A]
                                         [param: B]
                                         set => _v = value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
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
    /// Verifies that the formatter places a <c>param:</c> list of a method and of a setter in an accessor list over several
    /// lines on a line of its own, with the owner on the next line, and that the rule reports neither list before or after
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyFormatterPlacesParamListsOfAMethodAndASetterOnTheirOwnLinesAndTheRuleIsClean()
    {
        const string input = """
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
        const string fixedData = """
                                 using System;

                                 internal sealed class A : Attribute;

                                 internal class C
                                 {
                                     private int _v;

                                     [param: A]
                                     internal void M()
                                     {
                                     }

                                     internal int P
                                     {
                                         get => _v;
                                         [param: A]
                                         set => _v = value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list on its own line in front of a list of another target, with the method on the line
    /// behind that list, is the shape the formatter leaves unchanged and the rule leaves unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyFormatterKeepsAParamListOnItsOwnLineInFrontOfAListOfAnotherTargetAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                internal sealed class A : Attribute;

                                internal sealed class B : Attribute;

                                internal class C
                                {
                                    [param: A]
                                    [B]
                                    internal void U()
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter joins a parameter onto the line of its attribute list's <c>]</c> when the list holds a
    /// comment between its brackets, also a line comment that keeps the <c>]</c> on a later line, and that the analyzer reports
    /// nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public async Task VerifyFormatterJoinsAParameterOntoTheLineOfAListWithACommentBetweenItsBrackets()
    {
        const string input = """
                             sealed class A : System.Attribute;

                             class C
                             {
                                 void N({|#0:[A /* c */]|}
                                        int a, int b)
                                 {
                                 }

                                 void P({|#1:[A // c
                                         ]|}
                                        int a)
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 sealed class A : System.Attribute;

                                 class C
                                 {
                                     void N([A /* c */] int a, int b)
                                     {
                                     }

                                     void P([A // c
                                             ] int a)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // Tests
}
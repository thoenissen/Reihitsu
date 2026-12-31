using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5501AssemblyAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer>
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
                                {|#0:[assembly: First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                
                             """;
        const string fixedData = """
                                 [assembly: First]

                                 internal class Example;

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the third FMT-BREAK-069 example: a file attribute list behind a file attribute list with a comment between its
    /// brackets starts its own line, the comment stays where it is, and the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public async Task VerifyFormatterStartsAFileAttributeListBehindAListWithACommentBetweenItsBracketsOnItsOwnLine()
    {
        const string input = """
                             using System;

                             {|#0:[assembly: A /* c */]|} [assembly: B]
                             [module: A /* c */] [module: B]

                             [AttributeUsage(AttributeTargets.All)]
                             class A : Attribute;

                             [AttributeUsage(AttributeTargets.All)]
                             class B : Attribute;
                             """;
        const string fixedData = """
                                 using System;

                                 [assembly: A /* c */]
                                 [assembly: B]
                                 [module: A /* c */]
                                 [module: B]

                                 [AttributeUsage(AttributeTargets.All)]
                                 class A : Attribute;

                                 [AttributeUsage(AttributeTargets.All)]
                                 class B : Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter starts a list behind a using directive on its own line, a comment between the two staying behind the
    /// directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterStartsAListBehindUsingDirectiveOnItsOwnLine()
    {
        const string input = """
                             using System; /* c */ {|RH5501:[assembly: CLSCompliant(true)]|}
                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 using System; /* c */

                                 [assembly: CLSCompliant(true)]

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
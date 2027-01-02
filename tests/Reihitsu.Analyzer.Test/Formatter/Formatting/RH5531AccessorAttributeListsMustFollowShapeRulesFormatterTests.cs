using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5531AccessorAttributeListsMustFollowShapeRulesFormatterTests : FormatterTestsBase<RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that single-line accessor attribute lists are merged into one list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterMergesSingleLineAccessorAttributeLists()
    {
        const string input = """
                             sealed class FirstAttribute : System.Attribute;
                             sealed class SecondAttribute : System.Attribute;
                             internal class Example
                             {
                                 internal int Value { [First] {|#0:[Second]|} get; set; }
                             }
                             """;

        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;

                                 internal class Example
                                 {
                                     internal int Value { [First, Second] get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter merges the lists of an accessor of a property whose object creation it lays out over
    /// several lines, keeps the accessor list on the property's line, and leaves code the analyzer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterMergesAccessorAttributeListsOfPropertyWithMultiLineInitializer()
    {
        const string input = """
                             sealed class AAttribute : System.Attribute;
                             sealed class BAttribute : System.Attribute;
                             class X
                             {
                                 public int A { get; set; }
                             }
                             class C
                             {
                                 X T { [A] {|#0:[B]|} get; set; } = new X { A = 1 };
                             }
                             """;

        const string fixedData = """
                                 sealed class AAttribute : System.Attribute;

                                 sealed class BAttribute : System.Attribute;

                                 class X
                                 {
                                     public int A { get; set; }
                                 }

                                 class C
                                 {
                                     X T { [A, B] get; set; } = new X
                                                                {
                                                                    A = 1
                                                                };
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter merges the lists of one target on an auto-property on one line whatever the target is,
    /// splits a list of an accessor with a body, keeps separate lists there apart, and that the analyzer reports nothing on
    /// the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5531-001")]
    [Requirement("RH5531-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterClearsTheDiagnosticsOfListsOfEveryTargetAndOfAccessorsWithBodies()
    {
        const string input = """
                             sealed class A : System.Attribute;

                             sealed class B : System.Attribute;

                             class C
                             {
                                 int T { [return: A] {|RH5531:[return: B]|} get; [param: A] {|RH5531:[param: B]|} set; }

                                 int R { {|RH5531:[A, B]|} get => 1; }

                                 int S { [A] [B] get => 1; }
                             }
                             """;
        const string fixedData = """
                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;

                                 class C
                                 {
                                     int T { [return: A, B] get; [param: A, B] set; }

                                     int R
                                     {
                                         [A]
                                         [B]
                                         get => 1;
                                     }

                                     int S
                                     {
                                         [A]
                                         [B]
                                         get => 1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5111AssignmentsMustHaveProperLineBreaksAnalyzer"/>
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksFormatterTests : FormatterTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer>
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the formatter keeps assignments on a single line around the equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method()
                                 {
                                     var value
                                         = "test";
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         var value = "test";
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, 5, 13, 6, 21, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter keeps property initializers on one line around the equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesPropertyInitializerViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 internal string Value { get; set; }
                                     = "test";
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal string Value { get; set; } = "test";
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, 3, 5, 4, 18, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter and analyzer agree on a parameter default value split after the equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesParameterDefaultValueSplitAfterEquals()
    {
        const string input = """
                             internal class Example
                             {
                                 internal void Method({|#0:int value =
                                     5|})
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void Method(int value = 5)
                                     {
                                     }
                                 }
                                 """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var normalizedInput = input.Replace("{|#0:", string.Empty).Replace("|}", string.Empty).Replace("\r\n", "\n").Replace("\n", endOfLine);
            var normalizedFixedData = fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine);
            var syntaxTree = CSharpSyntaxTree.ParseText(normalizedInput, cancellationToken: TestContext.CancellationToken);
            var formatted = FormattingPipeline.Execute(await syntaxTree.GetRootAsync(TestContext.CancellationToken),
                                                       new FormattingContext(endOfLine),
                                                       TestContext.CancellationToken)
                                              .Output
                                              .ToFullString();

            Assert.AreEqual(normalizedFixedData, formatted, "Formatter output should join the parameter default value.");
        }

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter and analyzer agree on an enum-member value split after the equals sign
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesEnumMemberValueSplitAfterEquals()
    {
        const string input = """
                             internal enum Values
                             {
                                 {|#0:First =
                                     1|}
                             }
                             """;
        const string fixedData = """
                                 internal enum Values
                                 {
                                     First = 1
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins an enum member whose <c>=</c> stands below its name, so the analyzer reports
    /// nothing on the formatted code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public async Task VerifyFormatterFixesEnumMemberEqualsBelowName()
    {
        const string input = """
                             internal enum Values
                             {
                                 {|#0:First
                                     = 1|},
                                 Second
                             }
                             """;
        const string fixedData = """
                                 internal enum Values
                                 {
                                     First = 1,
                                     Second
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins the opening brace of an initializer that sets members, written below the equals sign of
    /// its assignment inside an object initializer, to the equals sign, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [Requirement("FMT-BREAK-016")]
    public async Task VerifyFormatterJoinsTheBraceOfAMemberSettingInitializerBelowTheEqualsSign()
    {
        const string input = """
                             internal class Example
                             {
                                 internal Example Inner { get; set; }

                                 internal int X { get; set; }

                                 internal void Method()
                                 {
                                     var value = new Example
                                                 {
                                                     Inner =
                                                     {
                                                         X = 1
                                                     }
                                                 };
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal Example Inner { get; set; }

                                     internal int X { get; set; }

                                     internal void Method()
                                     {
                                         var value = new Example
                                                     {
                                                         Inner = {
                                                                     X = 1
                                                                 }
                                                     };
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, 11, 25, 14, 26, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins compound assignments and assignments that are the value of a declaration's <c>=</c>, which clears their diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("FMT-BREAK-016")]
    public async Task VerifyFormatterJoinsCompoundAssignmentsAndAssignmentsInDeclarations()
    {
        const string input = """
                             class C
                             {
                                 static int s;
                                 static int F = {|RH5111:s
                                     = 1|};

                                 int P { get; } = {|RH5111:s =
                                     2|};

                                 void M(int x, int? n)
                                 {
                                     {|RH5111:x
                                         += 1|};
                                     {|RH5111:n ??=
                                         1|};

                                     var b = {|RH5111:x =
                                         4|};
                                     var c = {|RH5111:x
                                         -= 1|};
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s;
                                     static int F = s = 1;

                                     int P { get; } = s = 2;

                                     void M(int x, int? n)
                                     {
                                         x += 1;
                                         n ??= 1;

                                         var b = x = 4;
                                         var c = x -= 1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
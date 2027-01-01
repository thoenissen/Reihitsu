using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer"/>
/// </summary>
[TestClass]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceFormatterTests : FormatterTestsBase<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter removes the semicolons the analyzer reports
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task VerifyFormatterRemovesTheReportedSemicolons()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }{|#0:;|}

                             enum E
                             {
                                 A
                             }
                             {|#1:;|}

                             static class X
                             {
                                 extension(int value)
                                 {
                                     public int Doubled => value * 2;
                                 }{|#2:;|}
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;
                                 }

                                 enum E
                                 {
                                     A
                                 }

                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the formatter keeps a semicolon that another build can read differently and that the analyzer does not
    /// report it
    /// </summary>
    /// <param name="source">The source text, laid out as the formatter lays it out</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class E\n{\n#if DEBUG\n    int _x;\n#endif\n    int _y;\n};", DisplayName = "conditional directive inside the declaration")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\nclass D\n#endif\n;", DisplayName = "disabled text in front of the semicolon")]
    [DataRow("class @extension\n{\n    public @extension(object c)\n    {\n    }\n}\n\nstatic class S\n{\n#if X\n    static object C = null;\n    static object _o = new\n#endif\n    extension(C)\n    {\n    };\n}\n\nclass C\n{\n    int _x;\n}", DisplayName = "extension block below a conditional directive")]
    public async Task VerifyFormatterKeepsTheSemicolonThatIsNotReported(string source)
    {
        await VerifyFormatter(source);
    }

    #endregion // Tests
}
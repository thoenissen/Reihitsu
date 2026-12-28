using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH7301RegionsShouldMatchAnalyzer"/>
/// </summary>
[TestClass]
public class RH7301RegionsShouldMatchFormatterTests : FormatterTestsBase<RH7301RegionsShouldMatchAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter synchronizes mismatched region comments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 #region Fields
                                 private readonly int _value;
                                 #endregion // Properties
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region Fields

                                     private readonly int _value;

                                     #endregion // Fields
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH7301RegionsShouldMatchAnalyzer.DiagnosticId, 5, 5, 5, 29, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter removes trailing whitespace behind the opening description of an analyzer-clean
    /// pair and keeps its canonical close, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-REGION-007")]
    public async Task VerifyFormatterRemovesTrailingOpeningWhitespaceWhenCloseIsCanonical()
    {
        const string source = """
                              internal class Example
                              {
                                  #region Fields

                                  private readonly int _value;

                                  #endregion // Fields
                              }
                              """;
        var input = source.Replace("#region Fields", "#region Fields   ");

        await VerifyFormatter(input, source);
    }

    /// <summary>
    /// Verifies that a mismatched close is canonicalized from the trimmed opening description and that the formatter
    /// removes the whitespace behind the opening description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    public async Task VerifyFormatterUsesTrimmedOpeningDescriptionForMismatchedClose()
    {
        const string source = """
                              internal class Example
                              {
                                  #region Fields

                                  private readonly int _value;

                                  {|#0:#endregion // Wrong|}
                              }
                              """;
        const string fixedSource = """
                                   internal class Example
                                   {
                                       #region Fields

                                       private readonly int _value;

                                       #endregion // Fields
                                   }
                                   """;
        var input = source.Replace("#region Fields", "#region Fields   ");

        await VerifyFormatter(input,
                              fixedSource,
                              Diagnostics(RH7301RegionsShouldMatchAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a lowercase opening description with trailing whitespace and a bare close keeps its
    /// casing, is normalized and synchronized, and is stable on a second formatter pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterCanonicalizesLowercaseTrailingOpeningAndBareClose()
    {
        const string source = """
                              internal class Example
                              {
                                  #region methods

                                  private readonly int _value;

                                  {|#0:#endregion|}
                              }
                              """;
        const string fixedSource = """
                                   internal class Example
                                   {
                                       #region methods

                                       private readonly int _value;

                                       #endregion // methods
                                   }
                                   """;
        var input = source.Replace("#region methods", "#region methods   ");

        await VerifyFormatter(input,
                              fixedSource,
                              Diagnostics(RH7301RegionsShouldMatchAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter repeats a description that starts with <c>//</c> as the rule reads it, so its output is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public async Task VerifyFormatterRepeatsDescriptionStartingWithSlashes()
    {
        const string source = """
                              class C
                              {
                                  #region // Fields

                                  private readonly int _value;

                                  {|#0:#endregion // Fields|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       #region // Fields

                                       private readonly int _value;

                                       #endregion // // Fields
                                   }
                                   """;

        await VerifyFormatter(source,
                              fixedSource,
                              Diagnostics(RH7301RegionsShouldMatchAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: the formatter keeps the reported region, whose lines are text of a string in the build that
    /// compiles the branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7301-006")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-REGION-006")]
    public async Task VerifyFormatterKeepsARegionInsideAStringOfAnotherBuild()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                    string _s = @"
                                #region Na me
                                x
                                {|RH7301:#endregion|}
                                ";
                                #endif
                                    int _a;
                                }
                                """;

        await VerifyFormatterKeepsReportedShape(testData);
    }

    #endregion // Tests
}
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer"/>
/// </summary>
[TestClass]
public class RH7304RegionDirectivesMustUseConsistentIndentationFormatterTests : FormatterTestsBase<RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter aligns region directives with the containing scope
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                             #region Fields

                                 private string _name;

                             #endregion // Fields
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region Fields

                                     private string _name;

                                     #endregion // Fields
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, 3, 1, 3, 15, MessageFormat),
                              ExpectedDiagnostic(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId,
                                                 7,
                                                 1,
                                                 7,
                                                 21,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that regions whose first line of code starts with one comment or two comments stay as written and are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyCommentLedRegionsAreNotReportedAndStayAsWritten()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    /* c */ int _a;

                                    #endregion // Fields

                                    #region Pairs

                                    /* a */ /* b */ int _f;

                                    #endregion // Pairs
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that a region whose first line of code starts with the end of a comment that spans lines is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyRegionLedByTheEndOfACommentThatSpansLinesIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Lines

                                    /* g
                                     */ int _e;

                                    #endregion // Lines
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the formatter aligns misindented region directives among the members of an extension block with
    /// the block's members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task VerifyFormatterAlignsRegionDirectivesInAnExtensionBlock()
    {
        const string input = """
                             public static class E
                             {
                                 extension(int value)
                                 {
                                 {|RH7304:#region Methods|}

                                     public int Twice()
                                     {
                                         return value * 2;
                                     }

                                         {|RH7304:#endregion // Methods|}
                                 }
                             }
                             """;
        const string fixedData = """
                                 public static class E
                                 {
                                     extension(int value)
                                     {
                                         #region Methods

                                         public int Twice()
                                         {
                                             return value * 2;
                                         }

                                         #endregion // Methods
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that aligned region directives among the members of an extension block stay as written and are not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task VerifyFormatterKeepsAlignedRegionDirectivesInAnExtensionBlock()
    {
        const string testData = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                        #region Methods

                                        public int Twice()
                                        {
                                            return value * 2;
                                        }

                                        #endregion // Methods
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}
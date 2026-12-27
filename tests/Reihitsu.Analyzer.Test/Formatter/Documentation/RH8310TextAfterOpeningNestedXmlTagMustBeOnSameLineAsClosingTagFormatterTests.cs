using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Documentation;

/// <summary>
/// Formatter validation tests for <see cref="RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer"/>
/// </summary>
[TestClass]
public class RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagFormatterTests : FormatterTestsBase<RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter lays out the nested elements the rule reports, so none of them is reported afterwards
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    public async Task FormatterFixesViolation()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// {|RH8310:<para>Only
                                  /// </para>|}
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>First
                                  /// second</item>|}
                                  /// </list>
                                  /// {|RH8310:<EM>First
                                  /// second</EM>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <para>
                                       /// First
                                       /// second
                                       /// </para>
                                       /// <para>Only</para>
                                       /// <list type="bullet">
                                       /// <item>
                                       /// First
                                       /// second
                                       /// </item>
                                       /// </list>
                                       /// <EM>
                                       /// First
                                       /// second
                                       /// </EM>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the nested elements the formatter keeps as written are neither reported nor changed: inline elements,
    /// elements inside a code element, and elements of a comment with an element without an end tag of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("RH8310-003")]
    public async Task FormatterKeepsNestedElementsThatAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// Text <b>bold
                                  /// still bold</b> and <see cref="C">the
                                  /// type</see>.
                                  /// <code>
                                  /// <Grid><Text>First
                                  /// second</Text></Grid>
                                  /// </code>
                                  /// </remarks>
                                  int A;

                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// <note>Text
                                  /// </remarks>
                                  int B;

                                  /** <remarks>
                                   * <para>First
                                   * second</para>
                                   * </remarks> */
                                  int D;
                              }
                              """;

        await VerifyFormatter(source);
    }

    #endregion // Tests
}
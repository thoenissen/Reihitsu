using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineFormatterTests : HeaderElementBlankLineFormatterTestsBase<RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter inserts the blank line next to a conditional group, which stays with the element, and the
    /// output is not reported
    /// </summary>
    /// <param name="gap">Text behind the element</param>
    /// <param name="formattedGap">Text the formatter gives behind the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "\n\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\nclass C;", "\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\n\nclass C;")]
    [Requirement("FMT-BLANK-027")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("SHARED-DIAG-010")]
    public async Task FormattedElementNextToAConditionalGroupIsNotReported(string gap, string formattedGap)
    {
        await VerifyFormatterSeparatesTheElement(gap, formattedGap);
    }

    #endregion // Tests

    #region HeaderElementBlankLineFormatterTestsBase

    /// <inheritdoc/>
    protected override string Element => "[assembly: System.CLSCompliant(true)]";

    #endregion // HeaderElementBlankLineFormatterTestsBase
}
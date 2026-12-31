using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Base class for the tests of the rules that ask for a blank line behind a block of a header — the extern alias directives, the using
/// directives, or the file attribute lists —, where a conditional group in the gap stays with the block above it
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
/// <typeparam name="TCodeFix">Type of the code fix</typeparam>
public abstract class HeaderBlockBlankLineTestsBase<TAnalyzer, TCodeFix> : HeaderElementBlankLineTestsBase<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Tests

    /// <summary>
    /// Verifies that a conditional group behind the element stays with it, whatever the group holds, and that the empty line goes
    /// behind the group's last directive; a blank line in front of the group is kept and does not stand in
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E> // note\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E> // note\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n// about C\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#endif\n\n// about C\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#endif\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\n#error E\n#endif\nclass C;", "<E>\n#if NEVER\n#error E\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\n\n#endif\nclass C;", "<E>\n#if NEVER\n\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if !NEVER\n#pragma warning disable CS0169\n#endif\nclass C;", "<E>\n#if !NEVER\n#pragma warning disable CS0169\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#else\n#endif\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#else\n#endif\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task ConditionalGroupStaysWithTheElement(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that everything in front of a conditional group stays with the element, apart from a comment directly below the
    /// element, which gets an empty line above it, and that a directive behind the group is placed as without the group
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma warning disable CS0169\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n#pragma warning disable CS0169\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n#pragma warning disable CS0169\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "<E>\n\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;", "<E>\n\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning disable CS0169\nclass C;", "<E>\n#if NEVER\nusing System.Text;\n#endif\n\n#pragma warning disable CS0169\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task DirectivesAndCommentsNextToTheGroupArePlacedByTheirSide(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a region directive below a conditional group that stays with the element gets the empty line above it, also
    /// when a blank line stands in front of the group
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#region R\nclass C;\n\n#endregion // R", "<E>\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\nclass C;\n\n#endregion // R")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task RegionDirectiveBelowTheGroupGetsTheBlankLineAboveIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when the blank line stands behind the conditional group, whether or not one
    /// stands in front of it
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n\n// c\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    public async Task ConditionalGroupWithABlankLineBehindItIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    #endregion // Tests
}
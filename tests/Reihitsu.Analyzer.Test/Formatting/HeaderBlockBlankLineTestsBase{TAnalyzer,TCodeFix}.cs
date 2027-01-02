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

    /// <summary>
    /// Verifies that the element is not reported when the parser skips a top-level <c>partial</c> and the declaration behind it: the parser
    /// fills in the parts of a declaration there, and the skipped text stands behind a part that is empty
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\npartial int x;")]
    [DataRow("<E>\npartial\nint x;")]
    [DataRow("<E>\npartial\nvar x = 1;")]
    [DataRow("<E>\npartial readonly int x;")]
    [DataRow("<E>\npartial\nstring s = \"a\";")]
    [DataRow("<E>\npartial public int X;")]
    [DataRow("<E>\npartial List<int> x = new();")]
    [DataRow("<E>\npartial int x;\nclass C;")]
    [DataRow("<E>\npartial\nint x\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task TextSkippedBehindAnEmptyPartOfADeclarationSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is not reported either when a blank line, a comment, or an invalid directive stands in the gap next to a
    /// top-level <c>partial</c> that the parser skips with the declaration behind it
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n\npartial int x;")]
    [DataRow("<E>\n\npartial\nint x\nclass C;")]
    [DataRow("<E>\n// c\npartial int x;")]
    [DataRow("<E>\npartial\n// c\nint x;")]
    [DataRow("<E>\n#error E\npartial int x;")]
    [DataRow("<E>\n#endregion\npartial int x;")]
    [DataRow("<E>\npartial\n#error E\nint x;")]
    [DataRow("<E>\npartial\n#endregion\nint x;")]
    [DataRow("<E> // note\npartial int x;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedDeclarationWithABlankLineCommentOrDirectiveInTheGapSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is reported, and its fix is offered, when the next element is an expression that lacks its operand and
    /// nothing is skipped in the gap: the part that is missing belongs to the next element
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n= 1;", "<E>\n\n= 1;")]
    [DataRow("<E>\n:: x;", "<E>\n\n:: x;")]
    [DataRow("<E>\n++;", "<E>\n\n++;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task MissingOperandOfTheNextElementChangesNothing(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    #endregion // Tests
}
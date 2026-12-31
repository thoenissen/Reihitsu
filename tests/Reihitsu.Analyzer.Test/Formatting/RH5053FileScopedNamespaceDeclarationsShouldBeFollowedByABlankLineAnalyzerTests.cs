using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer"/> and <see cref="RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider"/>:
/// the blank line behind the head of a file-scoped namespace
/// </summary>
[TestClass]
public class RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzerTests : HeaderElementBlankLineTestsBase<RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer, RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the examples of the requirement and every other kind of element that can stand behind the head
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5053:namespace N;|}\nusing System;\n\nclass C;", "namespace N;\n\nusing System;\n\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\nextern alias X;\n\nclass C;", "namespace N;\n\nextern alias X;\n\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n[System.Obsolete]\nclass C;", "namespace N;\n\n[System.Obsolete]\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\ndelegate void D();", "namespace N;\n\ndelegate void D();")]
    [DataRow("{|RH5053:namespace N;|}\nenum E;", "namespace N;\n\nenum E;")]
    [Requirement("RH5053-001")]
    [Requirement("RH5053-002")]
    public async Task EveryElementBehindTheHeadIsSeparatedFromIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the diagnostic covers the head from the <c>namespace</c> keyword to the <c>;</c>, whatever stands in front
    /// of it and whether or not it spans several lines
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using System;\n\n{|RH5053:namespace N.M;|}\nclass C;", "using System;\n\nnamespace N.M;\n\nclass C;")]
    [DataRow("// head\n{|RH5053:namespace\n    N;|}\nclass C;", "// head\nnamespace\n    N;\n\nclass C;")]
    [Requirement("RH5053-001")]
    [Requirement("SHARED-HEADER-003")]
    public async Task WholeHeadIsMarked(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies the example of the fix: behind the head, a conditional group stays with the code behind it, and so does
    /// everything below the group, so the empty line goes in front of the group; a blank line behind the group does not stand in
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5053:namespace N;|}\n#if NEVER\nusing System.Text;\n#endif\nusing System;\n\nclass C;", "namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\nusing System;\n\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;", "namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#if NEVER\nusing System.Text;\n#endif\n// about C\nclass C;", "namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n// about C\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R", "namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("{|RH5053:namespace N;|}\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "namespace N;\n\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#pragma warning restore CS0105\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "namespace N;\n#pragma warning restore CS0105\n\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#pragma warning disable CS0169\n#if NEVER\nusing System.Text;\n#endif\nclass C;", "namespace N;\n\n#pragma warning disable CS0169\n\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\n#if !NEVER\n#pragma warning disable CS0169\n#endif\nclass C;", "namespace N;\n\n#if !NEVER\n#pragma warning disable CS0169\n#endif\nclass C;")]
    [Requirement("RH5053-002")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task ConditionalGroupStaysWithTheCodeBehindTheHead(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the head is not reported when the blank line stands in front of the conditional group, also with a region
    /// directive, a directive, or a comment directly below the group
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [DataRow("namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning restore CS0105\nclass C;")]
    [DataRow("namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("namespace N;\n\n#if NEVER\nusing System.Text;\n#endif\n// about C\nclass C;")]
    [DataRow("namespace N;\n#pragma warning restore CS0105\n\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [DataRow("namespace N;\n\n// c\n#if NEVER\nusing System.Text;\n#endif\nclass C;")]
    [Requirement("RH5053-001")]
    [Requirement("SHARED-HEADER-001")]
    public async Task GroupWithABlankLineInFrontOfItIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a namespace with a body is not reported, and neither is a head with the blank line behind it
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\nclass C;")]
    [DataRow("namespace N\n{\n    class C;\n}")]
    [DataRow("namespace N {\n    class C;\n}")]
    [Requirement("RH5053-001")]
    public async Task NamespaceWithABodyIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a head with a syntax error in it, such as a missing name, is not reported
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace ;\nclass C;")]
    [DataRow("namespace N.;\nclass C;")]
    [DataRow("namespace N\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task HeadWithASyntaxErrorIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a head in front of the end of the file is not reported, whatever stands in front of it
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using System;\n\nnamespace N;")]
    [DataRow("namespace N;\n#region R\n\n#endregion // R")]
    [Requirement("SHARED-HEADER-001")]
    public async Task HeadWithNothingBehindItIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a head is not reported when the parser skips text between it and the next element, also when the skipped text stands
    /// on the line of the next element, alone or behind another syntax error
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\nx extern alias X;")]
    [DataRow("namespace N;\n#error E\nx extern alias X;")]
    [DataRow("namespace N;\n#endregion\nx extern alias X;")]
    [DataRow("namespace N;\n[assembly: A]\nx extern alias X;")]
    [DataRow("namespace N;\n;\nx extern alias X;")]
    [DataRow("namespace N;\n}\nx extern alias X;")]
    [DataRow("namespace N;\n[assembly: A]\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedTextBehindTheHeadSilencesTheRule(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a head is reported, and its fix is offered, when a syntax error at its first token is about the unfinished directive
    /// in front of it, or one at the first token of the next element is about that element
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using {|RH5053:namespace N;|}\nclass C;", "using namespace N;\n\nclass C;")]
    [DataRow("{|RH5053:namespace N;|}\nglobal class C;", "namespace N;\n\nglobal class C;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task SyntaxErrorOfANeighborChangesNothing(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a head is reported, and its fix is offered, in front of a <c>partial</c> declaration that the parser reads as a field
    /// of the namespace, so that no text is skipped
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5053:namespace N;|}\npartial int x;", "namespace N;\n\npartial int x;")]
    [DataRow("{|RH5053:namespace N;|}\npartial\nint x;", "namespace N;\n\npartial\nint x;")]
    [DataRow("{|RH5053:namespace N;|}\npartial\nstring s = \"a\";", "namespace N;\n\npartial\nstring s = \"a\";")]
    [DataRow("{|RH5053:namespace N;|}\npartial public int X;", "namespace N;\n\npartial public int X;")]
    [DataRow("{|RH5053:namespace N;|}\npartial\n#error E\nint x;", "namespace N;\n\npartial\n#error E\nint x;")]
    [DataRow("{|RH5053:namespace N;|}\npartial\nint x\nclass C;", "namespace N;\n\npartial\nint x\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task PartialDeclarationBehindTheHeadIsSeparatedFromIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the rule reports its own element, and none of the others, in a header without any blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-003")]
    public async Task OnlyTheOwnElementOfAHeaderIsReported()
    {
        const string testCode = """
                                extern alias X;
                                using System;
                                [assembly: CLSCompliant(true)]
                                {|RH5053:namespace N;|}
                                class C;
                                """;

        await VerifyReported(testCode);
    }

    #endregion // Tests

    #region HeaderElementBlankLineTestsBase

    /// <inheritdoc/>
    protected override string Element => "namespace N;";

    /// <inheritdoc/>
    protected override string UndocumentedNextElement => "using System;";

    #endregion // HeaderElementBlankLineTestsBase

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // The compiler accepts one file-scoped namespace per file, but the parser reads several, each one inside the one in front of it
        const string testCode = """
                                {|#0:namespace N;|}
                                {|#1:namespace M;|}
                                #pragma warning disable CS0169
                                // about C
                                class C;
                                """;
        const string fixedCode = """
                                 namespace N;

                                 namespace M;

                                 #pragma warning disable CS0169

                                 // about C
                                 class C;
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId,
                                              MessageFormat,
                                              2),
                                  static config =>
                                         {
                                             config.CompilerDiagnostics = CompilerDiagnostics.None;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the path classes of the text-only proof <c>scripts/proof/verify-text-only.cs</c>: which changed files that
/// are not C# it reports as text, and which as carrying behavior. Each test runs the proof itself over a fixture
/// repository; the tests do not run in parallel, so two builds of the file-based proof never race
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class TextOnlyProofPathClassTests
{
    #region Constants

    /// <summary>
    /// Start of the verdict line of a proven text-only change
    /// </summary>
    private const string PassVerdict = "TEXT-ONLY PROOF: PASS";

    /// <summary>
    /// Start of the verdict line of a change that is not proven text-only
    /// </summary>
    private const string FailVerdict = "TEXT-ONLY PROOF: FAIL";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that every changed file under <c>.claude/</c> is reported as carrying behavior and fails the proof,
    /// Markdown included: the session's permissions and hooks, its launch configuration, a hook script, and the agent
    /// and command definitions whose frontmatter selects the tools and model an agent runs with, whatever the case of
    /// the extension; and that a changed file that is not Markdown under a path that is no known non-compiled text
    /// path, among them <c>plans/</c>, carries behavior too
    /// </summary>
    /// <param name="path">Repository-relative path of the changed file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(".claude/settings.json")]
    [DataRow(".claude/launch.json")]
    [DataRow(".claude/hooks/session-start.sh")]
    [DataRow(".claude/agents/sample.md")]
    [DataRow(".claude/agents/README.md")]
    [DataRow(".claude/commands/sample.md")]
    [DataRow(".claude/README.MD")]
    [DataRow("plans/sample.txt")]
    public async Task FileUnderClaudeOrOutsideTheNonCompiledPathsCarriesBehavior(string path)
    {
        // Act
        var (exitCode, output, error) = await RunProofAsync(path);

        // Assert
        Assert.AreEqual(1, exitCode, output + error);
        Assert.Contains($"  BEHAVIORAL {path}  —  ", output);
        Assert.Contains(FailVerdict, output);
    }

    /// <summary>
    /// Verifies that changed Markdown outside <c>.claude/</c> stays text and passes the proof, also under another path
    /// whose other files carry behavior, and that a changed file that is not Markdown under the remaining known
    /// non-compiled text paths stays text too
    /// </summary>
    /// <param name="path">Repository-relative path of the changed file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("scripts/sample.md")]
    [DataRow("plans/sample.md")]
    [DataRow(".github/ISSUE_TEMPLATE/config.yml")]
    [DataRow("documentation/assets/sample.json")]
    public async Task MarkdownOutsideClaudeAndFilesUnderNonCompiledPathsAreText(string path)
    {
        // Act
        var (exitCode, output, error) = await RunProofAsync(path);

        // Assert
        Assert.AreEqual(0, exitCode, output + error);
        Assert.Contains($"  text-only  {path}  —  non-compiled text file", output);
        Assert.Contains(PassVerdict, output);
    }

    /// <summary>
    /// Verifies that one changed Markdown file under <c>.claude/</c> fails the proof of a diff whose other change is
    /// Markdown outside it, and that each file keeps its own class
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task MarkdownUnderClaudeFailsADiffWithMarkdownOutsideItNextToIt()
    {
        // Act
        var (exitCode, output, error) = await RunProofAsync("documentation/sample.md", ".claude/agents/sample.md");

        // Assert
        Assert.AreEqual(1, exitCode, output + error);
        Assert.Contains("  text-only  documentation/sample.md  —  non-compiled text file", output);
        Assert.Contains("  BEHAVIORAL .claude/agents/sample.md  —  ", output);
        Assert.Contains($"{FailVerdict} — ", output);
        Assert.Contains("1 of 2 changed file(s) carry compiled behavior", output);
    }

    /// <summary>
    /// Runs the proof over a fixture repository whose head commit modifies the given paths
    /// </summary>
    /// <param name="paths">Repository-relative paths the head commit modifies</param>
    /// <returns>The exit code and the captured output and error text of the proof</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunProofAsync(params string[] paths)
    {
        var git = TextOnlyProofFixture.RequireGit();

        using (var fixture = new TextOnlyProofFixture())
        {
            return await fixture.RunProofOverModifiedPathsAsync(git, paths, TestContext.CancellationToken);
        }
    }

    #endregion // Methods
}
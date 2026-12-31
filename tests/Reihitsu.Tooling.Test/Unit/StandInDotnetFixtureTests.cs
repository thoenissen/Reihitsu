using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the standard input of the stand-in <c>dotnet</c> of <see cref="StandInDotnetFixture"/>: like the real apps, only
/// the lane check's classifier reads it, and it reads all of it. The other tests that use the stand-in fail only now and
/// then when the classifier leaves its input unread, and not at all when another app waits for an input that is empty
/// </summary>
[TestClass]
public sealed class StandInDotnetFixtureTests
{
    #region Constants

    /// <summary>
    /// The longest time a test may take in milliseconds, far above the time its script needs when it waits for nothing
    /// </summary>
    private const int PatienceMilliseconds = 60000;

    /// <summary>
    /// Number of changed files. Together with <see cref="FileNameLength"/>, it makes the list of changed paths larger than the
    /// 64 KiB a pipe holds, so writing the list succeeds only when the reading process consumes it
    /// </summary>
    private const int FileCount = 500;

    /// <summary>
    /// Length of the name of a changed file
    /// </summary>
    private const int FileNameLength = 200;

    /// <summary>
    /// Name of the script that starts another script of its directory with a standard input that is open and never ends
    /// </summary>
    private const string OpenInputScriptName = "with-open-input.sh";

    /// <summary>
    /// Text of the script <see cref="OpenInputScriptName"/>. It holds both ends of a named pipe itself, so a process that
    /// reads the pipe waits forever
    /// </summary>
    private const string OpenInputScript = """
                                           set -e
                                           pipe="$TMPDIR/open-input"
                                           mkfifo "$pipe"
                                           exec 0<> "$pipe"
                                           exec bash "$(dirname "$0")/$1" "${@:2}"

                                           """;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the lane check succeeds when it passes the classifier more changed paths than a pipe holds, both for the
    /// query of the wording paths and for the verdict
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    public async Task LaneCheckSucceedsWithMoreChangedPathsThanAPipeHolds()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var checkout = new ScriptCheckoutFixture())
        {
            await checkout.CreateCommitAsync(TestContext.CancellationToken);
            await checkout.StageFilesAsync(Enumerable.Range(0, FileCount).Select(number => $"{number}".PadLeft(FileNameLength, 'f')),
                                           TestContext.CancellationToken);

            using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, checkout))
            {
                // Act
                var (exitCode, output, error) = await fixture.RunAsync(bash,
                                                                       "lane-check.sh",
                                                                       ["tooling", "--base", "HEAD", "--head", "worktree"],
                                                                       TestContext.CancellationToken);

                // Assert
                Assert.AreEqual(0, exitCode, $"{output}{error}");
                Assert.AreEqual(string.Empty, error);
            }
        }
    }

    /// <summary>
    /// Verifies that no script waits for the end of the standard input it was started with
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Timeout(PatienceMilliseconds, CooperativeCancellation = true)]
    [DataRow("trace.sh", new[] { "Traced.cs" })]
    [DataRow("format.sh", new[] { ".", "--check" })]
    [DataRow("compile-fixture.sh", new[] { "." })]
    [DataRow("apply-fix.sh", new[] { "RH0000", "." })]
    [DataRow("trivia-free.sh", new[] { "." })]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" })]
    [DataRow("build.sh", new string[0])]
    [DataRow("test.sh", new[] { "--project", "core" })]
    [DataRow("benchmark.sh", new string[0])]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" })]
    public async Task ScriptDoesNotWaitForTheEndOfItsStandardInput(string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var checkout = new ScriptCheckoutFixture())
        {
            await checkout.CreateCommitAsync(TestContext.CancellationToken);

            await File.WriteAllTextAsync(Path.Combine(checkout.RootDirectory, "scripts", OpenInputScriptName),
                                         OpenInputScript.ReplaceLineEndings("\n"),
                                         TestContext.CancellationToken);

            using (var fixture = new StandInDotnetFixture(isSdkInstalled: true, checkout))
            {
                // Act
                var (exitCode, output, error) = await fixture.RunAsync(bash,
                                                                       OpenInputScriptName,
                                                                       [script, .. arguments],
                                                                       TestContext.CancellationToken);

                // Assert
                Assert.AreEqual(0, exitCode, $"{output}{error}");
            }
        }
    }

    #endregion // Methods
}
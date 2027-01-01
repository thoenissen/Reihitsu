using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the arguments of <see cref="TriviaFreeCommand"/>: its corpus paths and clone URLs, the defaults it names,
/// <c>--help</c>, <c>--</c>, and the argument errors that measure nothing
/// </summary>
[TestClass]
public sealed class TriviaFreeCommandArgumentTests
{
    #region Constants

    /// <summary>
    /// A file of using directives only, which formats to the same text from its trivia-free form
    /// </summary>
    private const string PassingSource = "using System;\nusing System.IO;\n";

    /// <summary>
    /// The start of the usage text
    /// </summary>
    private const string UsageStart = "usage: trivia-free";

    /// <summary>
    /// The default local corpus
    /// </summary>
    private const string DefaultLocalCorpus = "src/";

    /// <summary>
    /// The default remote corpus
    /// </summary>
    private const string DefaultRemoteCorpus = "https://github.com/thoenissen/Scruffy";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that usage is printed on request to standard output, names both default corpora, and measures nothing
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncHelpPrintsUsageWithTheDefaultCorporaAtSuccessExitCode()
    {
        // Act
        var (exitCode, output, error) = await RunAsync(["--help"]);

        // Assert
        Assert.AreEqual(ExitCodes.Success, exitCode);
        Assert.StartsWith(UsageStart, output);
        Assert.Contains(DefaultLocalCorpus, output);
        Assert.Contains(DefaultRemoteCorpus, output);
        Assert.DoesNotContain("TRIVIA-FREE:", output);
        Assert.AreEqual(string.Empty, error);
    }

    /// <summary>
    /// Verifies that one corpus directory is measured and the measurement ends at the success exit code
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncMeasuresOneCorpusDirectory()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that several corpus directories are each measured, and the total counts the files of all of them
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncMeasuresEveryCorpusDirectoryGiven()
    {
        // Arrange
        using (var first = new TemporaryDirectoryFixture())
        {
            using (var second = new TemporaryDirectoryFixture())
            {
                first.CreateFile("A.cs", PassingSource);
                second.CreateFile("B.cs", PassingSource);
                second.CreateFile("Sub/C.cs", PassingSource);

                // Act
                var (exitCode, output, error) = await RunAsync([first.Path, second.Path]);

                // Assert
                Assert.AreEqual(ExitCodes.Success, exitCode, error);
                Assert.Contains("measured: 1", output);
                Assert.Contains("measured: 2", output);
                Assert.Contains("TRIVIA-FREE: 3 / 3 passed (100.0 %)", output);
            }
        }
    }

    /// <summary>
    /// Verifies that a clone URL is cloned and measured like a directory, and that the corpus header names the URL and the
    /// commit it measured; a <c>file://</c> URL of a local repository keeps the test off the network
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncClonesAndMeasuresACloneUrl()
    {
        // Arrange
        if (await TryRunGitAsync(AppContext.BaseDirectory, "--version") == false)
        {
            Assert.Inconclusive("git is not available in this environment.");

            return;
        }

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);

            Assert.IsTrue(await TryRunGitAsync(fixture.Path, "init", "--quiet"));
            Assert.IsTrue(await TryRunGitAsync(fixture.Path, "add", "A.cs"));
            Assert.IsTrue(await TryRunGitAsync(fixture.Path,
                                               "-c",
                                               "user.name=Test",
                                               "-c",
                                               "user.email=test@example.invalid",
                                               "-c",
                                               "commit.gpgsign=false",
                                               "commit",
                                               "--quiet",
                                               "-m",
                                               "Add A"));

            var (hasCommit, commit) = await RunGitAsync(fixture.Path, "rev-parse", "--short=12", "HEAD");

            Assert.IsTrue(hasCommit);

            var url = new Uri(fixture.Path + Path.DirectorySeparatorChar).AbsoluteUri;

            // Act
            var (exitCode, output, error) = await RunAsync([url]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains($"== {url} ({commit.Trim()}) ==", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that a clone URL that cannot be cloned is an error that names the URL
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsACloneUrlThatCannotBeCloned()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var url = new Uri(Path.Combine(fixture.Path, "missing-repository") + Path.DirectorySeparatorChar).AbsoluteUri;

            // Act
            var (exitCode, output, error) = await RunAsync([url]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("trivia-free: ", error);
            Assert.Contains(url, error);
            Assert.DoesNotContain("TRIVIA-FREE:", output);
        }
    }

    /// <summary>
    /// Verifies that a corpus path that does not exist is an argument error, also next to a corpus that exists, and nothing
    /// is measured
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAMissingCorpusPathBeforeMeasuring()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);

            var missing = Path.Combine(fixture.Path, "missing");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path, missing]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains($"trivia-free: corpus not found: {missing}", error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that a corpus directory without a C# file is an error rather than an empty measurement
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsACorpusWithoutACSharpFile()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("README.md", "# Empty\n");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("trivia-free: no C# file found under ", error);
            Assert.DoesNotContain("TRIVIA-FREE:", output);
        }
    }

    /// <summary>
    /// Verifies that an unknown option is an argument error that prints the usage and measures nothing
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAnUnknownOption()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path, "--bogus"]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("trivia-free: unknown argument '--bogus'.", error);
            Assert.Contains(UsageStart, error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that after a literal <c>--</c> an argument that looks like an option is taken as a corpus path rather than
    /// as that option
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncTreatsAnOptionLikeArgumentAfterDoubleDashAsACorpusPath()
    {
        // Act
        var (exitCode, output, error) = await RunAsync(["--", "--help"]);

        // Assert
        Assert.AreEqual(ExitCodes.Error, exitCode);
        Assert.Contains("trivia-free: corpus not found: --help", error);
        Assert.DoesNotContain(UsageStart, output);
    }

    /// <summary>
    /// Runs the command and captures its exit code and both streams
    /// </summary>
    /// <param name="arguments">Command arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await TriviaFreeCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    /// <summary>
    /// Runs git in a working directory
    /// </summary>
    /// <param name="workingDirectory">Working directory git is started in</param>
    /// <param name="arguments">Arguments passed to git</param>
    /// <returns><see langword="true"/> when git ran and exited with 0</returns>
    private async Task<bool> TryRunGitAsync(string workingDirectory, params string[] arguments)
    {
        var (succeeded, _) = await RunGitAsync(workingDirectory, arguments);

        return succeeded;
    }

    /// <summary>
    /// Runs git in a working directory and captures its standard output
    /// </summary>
    /// <param name="workingDirectory">Working directory git is started in</param>
    /// <param name="arguments">Arguments passed to git</param>
    /// <returns>Whether git ran and exited with 0, and its standard output</returns>
    private async Task<(bool Succeeded, string Output)> RunGitAsync(string workingDirectory, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("git")
                        {
                            WorkingDirectory = workingDirectory,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            using (var process = Process.Start(startInfo))
            {
                var outputTask = process.StandardOutput.ReadToEndAsync(TestContext.CancellationToken);
                var errorTask = process.StandardError.ReadToEndAsync(TestContext.CancellationToken);

                await process.WaitForExitAsync(TestContext.CancellationToken);

                var standardOutput = await outputTask;

                await errorTask;

                return (process.ExitCode == 0, standardOutput);
            }
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return (false, string.Empty);
        }
    }

    #endregion // Methods
}
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Verifies that the <c>compile-fixture</c> wrapper script passes on the outcome of the compile: success for a fixture that
/// compiles, exit code 1 and the printed error for a fixture that does not, and exit code 2 when the command cannot run, so a
/// non-compiling fixture is never confused with a failure to build or launch the tool
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class CompileFixtureWrapperExitCodeTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the wrapper exits with 0 for a fixture that compiles
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task BashExitsWithZeroForACompilingFixture()
    {
        // Arrange
        if (FindExecutable("bash") is not { } bash)
        {
            Assert.Inconclusive("bash is not available in this environment.");

            return;
        }

        using (var scope = new FixtureDirectory())
        {
            var path = scope.WriteFile("D.cs", "internal class Sample\n{\n}\n");

            // Act
            var (exitCode, output, _) = await RunAsync(bash, [FindScript("compile-fixture.sh"), path], scope.Path);

            // Assert
            Assert.AreEqual(0, exitCode);
            Assert.Contains("== D.cs == compiles", output);
        }
    }

    /// <summary>
    /// Verifies that the wrapper exits with 1 for a fixture that does not compile and prints its compiler error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task BashExitsWithOneAndPrintsTheErrorForANonCompilingFixture()
    {
        // Arrange
        if (FindExecutable("bash") is not { } bash)
        {
            Assert.Inconclusive("bash is not available in this environment.");

            return;
        }

        using (var scope = new FixtureDirectory())
        {
            var path = scope.WriteFile("D.cs", "internal class Sample\n{\n    private Missing _field;\n}\n");

            // Act
            var (exitCode, output, _) = await RunAsync(bash, [FindScript("compile-fixture.sh"), path], scope.Path);

            // Assert
            Assert.AreEqual(1, exitCode);
            Assert.Contains("D.cs(3,13): error CS0246: ", output);
        }
    }

    /// <summary>
    /// Verifies that the wrapper exits with 2 when the fixture path does not exist
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task BashExitsWithTwoForAMissingFixture()
    {
        // Arrange
        if (FindExecutable("bash") is not { } bash)
        {
            Assert.Inconclusive("bash is not available in this environment.");

            return;
        }

        using (var scope = new FixtureDirectory())
        {
            var missing = Path.Combine(scope.Path, "missing.cs");

            // Act
            var (exitCode, _, error) = await RunAsync(bash, [FindScript("compile-fixture.sh"), missing], scope.Path);

            // Assert
            Assert.AreEqual(2, exitCode);
            Assert.Contains("compile-fixture: fixture not found: ", error);
        }
    }

    /// <summary>
    /// Locates an executable on the current <c>PATH</c>
    /// </summary>
    /// <param name="name">Executable name without a platform-specific extension</param>
    /// <returns>The full path of the executable, or <see langword="null"/> when it cannot be found</returns>
    private static string FindExecutable(string name)
    {
        var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var executableName = OperatingSystem.IsWindows() ? $"{name}.exe" : name;

        foreach (var directory in pathVariable.Split(Path.PathSeparator))
        {
            if (string.IsNullOrEmpty(directory))
            {
                continue;
            }

            var candidate = Path.Combine(directory, executableName);

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Resolves the absolute path of a repository script
    /// </summary>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <returns>The absolute script path</returns>
    private static string FindScript(string scriptName)
    {
        return Path.Combine(RepositoryRoot.Find(), "scripts", scriptName);
    }

    /// <summary>
    /// Runs an executable with the provided arguments and working directory, capturing its exit code and streams
    /// </summary>
    /// <param name="fileName">Executable to run</param>
    /// <param name="arguments">Arguments passed to the executable</param>
    /// <param name="workingDirectory">Working directory the executable is started in</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string fileName, string[] arguments, string workingDirectory)
    {
        var startInfo = new ProcessStartInfo(fileName)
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

        using (var process = new Process
                             {
                                 StartInfo = startInfo
                             })
        {
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(TestContext.CancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(TestContext.CancellationToken);

            await process.WaitForExitAsync(TestContext.CancellationToken);

            return (process.ExitCode, await outputTask, await errorTask);
        }
    }

    #endregion // Methods
}
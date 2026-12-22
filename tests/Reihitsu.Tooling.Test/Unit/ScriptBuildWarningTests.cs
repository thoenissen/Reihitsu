using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the scripts that build and start an app, with real builds that report a warning per project: the warnings are on
/// standard error, and standard output starts with the report of the app. Each script runs once, because a run costs seconds;
/// <see cref="ScriptOutputStreamTests"/> compares whole outputs against a stand-in <c>dotnet</c>, and
/// <see cref="TraceScriptBuildOutputTests"/> covers <c>trace.sh</c>
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class ScriptBuildWarningTests
{
    #region Constants

    /// <summary>
    /// The environment variable that names the directory below which <c>dotnet</c> keeps the built file-based apps on Linux
    /// </summary>
    private const string DataDirectoryVariable = "XDG_DATA_HOME";

    /// <summary>
    /// The environment variable that makes the worker processes of MSBuild end with their build. A worker process that stays
    /// for the next build keeps the output streams of the script open, so the test would wait for it
    /// </summary>
    private const string DisableNodeReuseVariable = "MSBUILDDISABLENODEREUSE";

    /// <summary>
    /// Stands for the full path of the directory of the C# file in the arguments of a script
    /// </summary>
    private const string SourceDirectory = "<directory>";

    /// <summary>
    /// Stands for the full path of the C# file in the arguments of a script and in its output
    /// </summary>
    private const string SourceFile = "<file>";

    /// <summary>
    /// A file that does not compile and that the formatter changes
    /// </summary>
    private const string Source = "class C{Missing a;}";

    /// <summary>
    /// Project of the text-only proof
    /// </summary>
    private const string ProofProject = "verify-text-only";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the warnings of a script's build are on standard error and not on standard output, which starts with the
    /// report of the app, and that the exit code is that of the app
    /// </summary>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script, in front of <c>--no-install</c></param>
    /// <param name="isAppCacheEmpty">
    /// Whether the script runs without a built app from an earlier run. An app without a project
    /// reference is otherwise not built again, so its build could not report anything
    /// </param>
    /// <param name="expectedExitCode">Exit code of the script</param>
    /// <param name="expectedStart">Start of the standard output, or <see langword="null"/> when it is empty</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("apply-fix.sh", new[] { "--diagnostics-only", "RH3102", SourceDirectory }, false, 0, "RH3102 -> ")]
    [DataRow("compile-fixture.sh", new[] { SourceFile }, false, 1, "== C.cs == 1 error(s)")]
    [DataRow("trivia-free.sh", new[] { SourceDirectory }, false, 0, "== ")]
    [DataRow("lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" }, false, 0, "TEXT-ONLY PROOF: PASS")]
    [DataRow("format.sh", new[] { SourceFile, "--check" }, false, 1, "Not formatted: " + SourceFile)]
    [DataRow("benchmark.sh", new[] { "--unknown" }, true, 2, null)]
    [DataRow("verify-text-only.sh", new[] { "--base", "HEAD", "--head", "HEAD" }, true, 0, "verify-text-only: base=")]
    public async Task BuildWarningsAreOnStandardErrorOnly(string script, string[] arguments, bool isAppCacheEmpty, int expectedExitCode, string expectedStart)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile("sources/C.cs", Source);
            var diagnostic = new InjectedBuildDiagnostic(fixture, "Warning");
            var environment = new Dictionary<string, string>
                              {
                                  [InjectedBuildDiagnostic.ImportVariable] = diagnostic.TargetsPath,
                                  [DisableNodeReuseVariable] = "1"
                              };

            if (isAppCacheEmpty)
            {
                environment[DataDirectoryVariable] = Directory.CreateDirectory(Path.Combine(fixture.Path, "data")).FullName;
            }

            var scriptArguments = arguments.Select(argument => argument switch
                                                               {
                                                                   SourceDirectory => Path.GetDirectoryName(filePath),
                                                                   SourceFile => filePath,
                                                                   _ => argument
                                                               });

            // Act
            var (exitCode, output, error) = await RepositoryScriptRunner.RunAsync(bash, script, [.. scriptArguments, "--no-install"], fixture.Path, environment, TestContext.CancellationToken);

            var reportingProjects = diagnostic.GetReportingProjects();

            // Assert
            Assert.IsNotEmpty(reportingProjects, $"The build reported no warning, so the run shows nothing. {error}");
            Assert.DoesNotContain(InjectedBuildDiagnostic.Code, output);
            Assert.AreEqual(expectedExitCode, exitCode, error);

            if (expectedStart == null)
            {
                Assert.AreEqual(string.Empty, output);
                Assert.Contains("unknown argument '--unknown'", error);
            }
            else
            {
                Assert.StartsWith(expectedStart.Replace(SourceFile, filePath, StringComparison.Ordinal), output);
            }

            // The lane check keeps only the verdict line of the proof it runs, so a warning of the proof's own build is dropped
            foreach (var projectName in reportingProjects.Where(projectName => script != "lane-check.sh" || projectName.StartsWith(ProofProject, StringComparison.Ordinal) == false))
            {
                Assert.Contains($"warning {InjectedBuildDiagnostic.Code}: {InjectedBuildDiagnostic.CreateText(projectName)}", error);
            }
        }
    }

    #endregion // Methods
}
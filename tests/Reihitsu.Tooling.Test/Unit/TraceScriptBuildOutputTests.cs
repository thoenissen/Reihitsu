using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the build that <c>scripts/trace.sh</c> starts before it traces: the standard output carries the trace report
/// alone, whatever that build reports. The build is made to report a diagnostic through a targets file outside the
/// repository, which MSBuild imports because an environment variable names it
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class TraceScriptBuildOutputTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "trace.sh";

    /// <summary>
    /// The MSBuild property, read from the environment, that names a targets file every project imports
    /// </summary>
    private const string ImportVariable = "CustomBeforeMicrosoftCommonTargets";

    /// <summary>
    /// The code of the diagnostic the build reports
    /// </summary>
    private const string DiagnosticCode = "INJECTED0001";

    /// <summary>
    /// A file the first pass changes, so a one-pass trace does not end stable
    /// </summary>
    private const string UnformattedSource = "class C{int a;}";

    /// <summary>
    /// A file no phase changes
    /// </summary>
    private const string FormattedSource = "internal class C;";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a trace whose build reports warnings prints the same standard output and exits with the same code as a
    /// trace whose build reports none, for a trace that ends stable and for one that does not, and that the warning of every
    /// built project is on standard error
    /// </summary>
    /// <param name="source">Source of the traced file</param>
    /// <param name="expectedExitCode">Exit code of the trace</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(UnformattedSource, 1)]
    [DataRow(FormattedSource, 0)]
    public async Task BuildWarningsDoNotReachTheTraceReport(string source, int expectedExitCode)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile("Traced.cs", source);
            var markerDirectory = Path.Combine(fixture.Path, "reported");
            var targetsPath = CreateDiagnosticTargets(fixture, "Warning", markerDirectory);

            // Act
            var (plainExitCode, plainOutput, plainError) = await RunTraceAsync(bash, fixture, filePath, null);
            var (exitCode, output, error) = await RunTraceAsync(bash, fixture, filePath, targetsPath);

            // Assert
            Assert.IsTrue(Directory.Exists(markerDirectory), $"The build reported no warning, so the run shows nothing. {error}");
            Assert.AreEqual(expectedExitCode, plainExitCode, plainError);
            Assert.StartsWith("Tracing ", plainOutput);
            Assert.AreEqual(plainOutput, output);
            Assert.AreEqual(expectedExitCode, exitCode, error);

            foreach (var projectName in Directory.EnumerateFiles(markerDirectory).Select(Path.GetFileName))
            {
                Assert.Contains($"warning {DiagnosticCode}: {CreateDiagnosticText(projectName)}", error);
            }
        }
    }

    /// <summary>
    /// Verifies that a trace whose build fails exits with the code for unavailable tooling, names the build error on standard
    /// error, and prints nothing on standard output, since there is no report
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task BuildErrorIsReportedOnStandardError()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile("Traced.cs", UnformattedSource);
            var markerDirectory = Path.Combine(fixture.Path, "reported");
            var targetsPath = CreateDiagnosticTargets(fixture, "Error", markerDirectory);

            // Act
            var (exitCode, output, error) = await RunTraceAsync(bash, fixture, filePath, targetsPath);

            // Assert
            Assert.IsTrue(Directory.Exists(markerDirectory), $"The build reported no error, so the run shows nothing. {error}");
            Assert.AreEqual(2, exitCode, error);
            Assert.Contains(DiagnosticCode, error, $"Standard output: {output}");
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Returns the text of the diagnostic a project reports
    /// </summary>
    /// <param name="projectName">Name of the project, or the MSBuild expression that yields it</param>
    /// <returns>The text of the diagnostic</returns>
    private static string CreateDiagnosticText(string projectName)
    {
        return $"Injected build diagnostic of '{projectName}'";
    }

    /// <summary>
    /// Writes a targets file that makes every project that compiles report a diagnostic and leave a marker file with the name
    /// of the project
    /// </summary>
    /// <param name="fixture">Directory the targets file is written to</param>
    /// <param name="task">The MSBuild task that reports the diagnostic, <c>Warning</c> or <c>Error</c></param>
    /// <param name="markerDirectory">Full path of the directory of the marker files, which the build creates</param>
    /// <returns>The full path of the targets file</returns>
    private static string CreateDiagnosticTargets(TemporaryDirectoryFixture fixture, string task, string markerDirectory)
    {
        return fixture.CreateFile("Diagnostic.targets",
                                  $"""
                                   <Project>
                                     <Target Name="ReportInjectedDiagnostic" AfterTargets="CoreCompile">
                                       <WriteLinesToFile File="{markerDirectory}/$(MSBuildProjectName)" Lines="reported" />
                                       <{task} Code="{DiagnosticCode}" Text="{CreateDiagnosticText("$(MSBuildProjectName)")}" File="$(MSBuildProjectFullPath)" />
                                     </Target>
                                   </Project>
                                   """);
    }

    /// <summary>
    /// Traces one pass of a file
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="fixture">Directory the script is started in</param>
    /// <param name="filePath">Full path of the traced file</param>
    /// <param name="targetsPath">Full path of the targets file the build imports, or <see langword="null"/> for none</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private Task<(int ExitCode, string Output, string Error)> RunTraceAsync(string bash, TemporaryDirectoryFixture fixture, string filePath, string targetsPath)
    {
        var environment = new Dictionary<string, string>
                          {
                              [ImportVariable] = targetsPath
                          };

        return RepositoryScriptRunner.RunAsync(bash, Script, [filePath, "--passes", "1", "--no-install"], fixture.Path, environment, TestContext.CancellationToken);
    }

    #endregion // Methods
}
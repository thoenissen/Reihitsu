using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the repository scripts that build a project with a NuGet package, <c>src/Reihitsu.Cli</c> or
/// <c>src/Reihitsu.Analyzer.Package</c>: they succeed while another process writes that package, as a direct
/// <c>dotnet build</c> that runs at the same time does. The test takes the place of the
/// other process: it holds an outdated package open for exclusive access, in a package directory outside the repository
/// that the build reads from an environment variable
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class ScriptLockedPackageTests
{
    #region Constants

    /// <summary>
    /// The MSBuild property, read from the environment, that names the directory the package is written to
    /// </summary>
    private const string PackageDirectoryVariable = "PackageOutputPath";

    /// <summary>
    /// The environment variable that makes the worker processes of MSBuild end with their build. A worker process that stays
    /// for the next build keeps the output streams of the script open, so the test would wait for it
    /// </summary>
    private const string DisableNodeReuseVariable = "MSBUILDDISABLENODEREUSE";

    /// <summary>
    /// Stands for the full path of the fixture directory in the arguments of a script
    /// </summary>
    private const string FixtureDirectory = "<fixture>";

    /// <summary>
    /// Stands for the full path of the C# file in the fixture directory in the arguments of a script
    /// </summary>
    private const string FixtureFile = "<file>";

    /// <summary>
    /// A file that compiles and that no formatter phase changes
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
    /// Verifies that a script succeeds while the package of a project it builds is locked and out of date
    /// </summary>
    /// <param name="packageProject">Path of the project whose package is locked, relative to the repository root</param>
    /// <param name="script">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments with which the script succeeds, in front of <c>--no-install</c></param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(PackageProjectProperties.CliProjectPath, "trace.sh", new[] { FixtureFile, "--passes", "1" })]
    [DataRow(PackageProjectProperties.CliProjectPath, "format.sh", new[] { FixtureFile, "--check" })]
    [DataRow(PackageProjectProperties.CliProjectPath, "compile-fixture.sh", new[] { FixtureFile })]
    [DataRow(PackageProjectProperties.CliProjectPath, "apply-fix.sh", new[] { "--diagnostics-only", "RH3102", FixtureDirectory })]
    [DataRow(PackageProjectProperties.CliProjectPath, "trivia-free.sh", new[] { FixtureDirectory })]
    [DataRow(PackageProjectProperties.CliProjectPath, "lane-check.sh", new[] { "tooling", "--base", "HEAD", "--head", "HEAD" })]
    [DataRow(PackageProjectProperties.CliProjectPath, "build.sh", new[] { @"-t:Formatter\Reihitsu_Cli" })]
    [DataRow(PackageProjectProperties.CliProjectPath, "test.sh", new[] { "--project", "cli", "--list-tests" })]
    [DataRow(PackageProjectProperties.AnalyzerPackageProjectPath, "build.sh", new[] { @"-t:Analyzer\Reihitsu_Analyzer_Package" })]
    public async Task ScriptSucceedsWhileThePackageIsLocked(string packageProject, string script, string[] arguments)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();
        var properties = await PackageProjectProperties.EvaluateAsync(packageProject,
                                                                      [],
                                                                      ["PackageId", "PackageVersion"],
                                                                      TestContext.CancellationToken);

        using (var fixture = new TemporaryDirectoryFixture())
        {
            var filePath = fixture.CreateFile("sources/C.cs", FormattedSource);
            var packagePath = fixture.CreateFile($"packages/{properties["PackageId"]}.{properties["PackageVersion"]}.nupkg", "outdated");

            // MSBuild skips writing a package that is newer than its inputs
            File.SetLastWriteTimeUtc(packagePath, DateTime.UnixEpoch.AddYears(30));

            var environment = new Dictionary<string, string>
                              {
                                  [PackageDirectoryVariable] = Path.GetDirectoryName(packagePath) + Path.DirectorySeparatorChar,
                                  [DisableNodeReuseVariable] = "1",
                                  [TimingLogFixture.LogVariable] = null
                              };
            var scriptArguments = arguments.Select(argument => argument switch
                                                               {
                                                                   FixtureDirectory => Path.GetDirectoryName(filePath),
                                                                   FixtureFile => filePath,
                                                                   _ => argument
                                                               });

            using (new FileStream(packagePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                // Act
                var (exitCode, output, error) = await RepositoryScriptRunner.RunAsync(bash,
                                                                                      script,
                                                                                      [.. scriptArguments, "--no-install"],
                                                                                      fixture.Path,
                                                                                      environment,
                                                                                      TestContext.CancellationToken);

                // Assert
                Assert.AreEqual(0, exitCode, $"{output}{error}");
            }
        }
    }

    #endregion // Methods
}
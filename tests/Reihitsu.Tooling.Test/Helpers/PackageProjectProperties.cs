using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Reads MSBuild properties of a project that writes a NuGet package, as a build with given options evaluates them, without
/// building
/// </summary>
internal static class PackageProjectProperties
{
    #region Constants

    /// <summary>
    /// Path of the command-line tool's project, relative to the repository root
    /// </summary>
    internal const string CliProjectPath = "src/Reihitsu.Cli/Reihitsu.Cli.csproj";

    /// <summary>
    /// Path of the analyzer package's project, relative to the repository root
    /// </summary>
    internal const string AnalyzerPackageProjectPath = "src/Reihitsu.Analyzer.Package/Reihitsu.Analyzer.Package.csproj";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Evaluates properties of the project
    /// </summary>
    /// <param name="projectPath">Path of the project, relative to the repository root</param>
    /// <param name="buildOptions">Options of the <c>dotnet build</c> command</param>
    /// <param name="names">Names of the properties; at least two, since MSBuild prints a single one without its name</param>
    /// <param name="cancellationToken">Token that cancels waiting for the evaluation</param>
    /// <returns>The value of each property</returns>
    internal static async Task<IReadOnlyDictionary<string, string>> EvaluateAsync(string projectPath,
                                                                                  IEnumerable<string> buildOptions,
                                                                                  IReadOnlyList<string> names,
                                                                                  CancellationToken cancellationToken)
    {
        var (exitCode, output, error) = await RepositoryScriptRunner.RunProcessAsync(RepositoryScriptRunner.FindDotnet(),
                                                                                     [
                                                                                         "build",
                                                                                         projectPath,
                                                                                         .. buildOptions,
                                                                                         $"-getProperty:{string.Join(',', names)}"
                                                                                     ],
                                                                                     RepositoryPaths.FindRepositoryRoot(),
                                                                                     new Dictionary<string, string>(),
                                                                                     cancellationToken);

        Assert.AreEqual(0, exitCode, $"The properties of {projectPath} could not be evaluated. {output}{error}");

        using (var document = JsonDocument.Parse(output))
        {
            return document.RootElement.GetProperty("Properties")
                                       .EnumerateObject()
                                       .ToDictionary(property => property.Name, property => property.Value.GetString(), StringComparer.Ordinal);
        }
    }

    #endregion // Methods
}
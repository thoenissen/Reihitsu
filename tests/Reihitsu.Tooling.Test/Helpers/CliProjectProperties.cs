using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Reads MSBuild properties of <c>src/Reihitsu.Cli</c> as a build with given options evaluates them, without building
/// </summary>
internal static class CliProjectProperties
{
    #region Constants

    /// <summary>
    /// Path of the project, relative to the repository root
    /// </summary>
    internal const string ProjectPath = "src/Reihitsu.Cli/Reihitsu.Cli.csproj";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Evaluates properties of the project
    /// </summary>
    /// <param name="buildOptions">Options of the <c>dotnet build</c> command</param>
    /// <param name="names">Names of the properties; at least two, since MSBuild prints a single one without its name</param>
    /// <param name="cancellationToken">Token that cancels waiting for the evaluation</param>
    /// <returns>The value of each property</returns>
    internal static async Task<IReadOnlyDictionary<string, string>> EvaluateAsync(IEnumerable<string> buildOptions, IReadOnlyList<string> names, CancellationToken cancellationToken)
    {
        var (exitCode, output, error) = await RepositoryScriptRunner.RunProcessAsync(RepositoryScriptRunner.FindDotnet(),
                                                                                     ["build", ProjectPath, .. buildOptions, $"-getProperty:{string.Join(',', names)}"],
                                                                                     RepositoryPaths.FindRepositoryRoot(),
                                                                                     new Dictionary<string, string>(),
                                                                                     cancellationToken);

        Assert.AreEqual(0, exitCode, $"The properties of {ProjectPath} could not be evaluated. {output}{error}");

        using (var document = JsonDocument.Parse(output))
        {
            return document.RootElement.GetProperty("Properties")
                                       .EnumerateObject()
                                       .ToDictionary(property => property.Name, property => property.Value.GetString(), StringComparer.Ordinal);
        }
    }

    #endregion // Methods
}
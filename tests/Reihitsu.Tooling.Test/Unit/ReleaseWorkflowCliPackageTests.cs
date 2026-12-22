using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests that the release workflow still produces the NuGet package of <c>src/Reihitsu.Cli</c> it publishes
/// </summary>
[TestClass]
public sealed class ReleaseWorkflowCliPackageTests
{
    #region Constants

    /// <summary>
    /// Path of the workflow, relative to the repository root
    /// </summary>
    private const string WorkflowPath = ".github/workflows/release.yml";

    /// <summary>
    /// Directory of the CLI project, relative to the repository root
    /// </summary>
    private const string CliDirectory = "src/Reihitsu.Cli";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a <c>dotnet build</c> or <c>dotnet pack</c> command the workflow runs before it publishes writes the
    /// package, and writes it to a path that every publishing command of the CLI package matches
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ReleaseWorkflowWritesTheCliPackageWhereItPublishesItFrom()
    {
        // Arrange
        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();
        var commands = (await File.ReadAllLinesAsync(Path.Combine(repositoryRoot, WorkflowPath), TestContext.CancellationToken)).Select(line => Regex.Replace(line.Trim(), @"^(- )?run:\s*", string.Empty, RegexOptions.None, Regex.InfiniteMatchTimeout))
                                                                                                                                .ToList();
        var publishedPatterns = commands.Where(command => command.StartsWith("dotnet nuget push ", StringComparison.Ordinal))
                                        .Select(command => command.Split(' ', StringSplitOptions.RemoveEmptyEntries)[3].Trim('"'))
                                        .Where(pattern => pattern.StartsWith($"{CliDirectory}/", StringComparison.Ordinal))
                                        .ToList();
        var buildCommands = commands.TakeWhile(command => command.StartsWith("dotnet nuget push ", StringComparison.Ordinal) == false)
                                    .Where(command => command.StartsWith("dotnet build", StringComparison.Ordinal)
                                                      || command.StartsWith("dotnet pack", StringComparison.Ordinal))
                                    .ToList();

        // Act
        var packagePaths = new List<string>();

        foreach (var buildCommand in buildCommands)
        {
            if (await FindWrittenPackageAsync(buildCommand) is { } packagePath)
            {
                packagePaths.Add(packagePath);
            }
        }

        // Assert
        Assert.IsNotEmpty(publishedPatterns, $"{WorkflowPath} publishes no package of {CliDirectory}.");
        Assert.IsNotEmpty(packagePaths, $"No command of {WorkflowPath} writes the package of {CliDirectory}: {string.Join("; ", buildCommands)}");

        foreach (var pattern in publishedPatterns)
        {
            Assert.IsTrue(packagePaths.Exists(packagePath => MatchesPattern(packagePath, pattern)), $"'{pattern}' matches none of {string.Join(", ", packagePaths)}.");
        }
    }

    /// <summary>
    /// Returns whether a path matches a glob pattern in which <c>**/</c> stands for any number of directories
    /// </summary>
    /// <param name="path">Repository-relative path with forward slashes</param>
    /// <param name="pattern">The glob pattern</param>
    /// <returns><see langword="true"/> when the path matches</returns>
    private static bool MatchesPattern(string path, string pattern)
    {
        var expression = Regex.Escape(pattern)
                              .Replace(@"\*\*/", "(.*/)?", StringComparison.Ordinal)
                              .Replace(@"\*", "[^/]*", StringComparison.Ordinal);

        return Regex.IsMatch(path, $"^{expression}$", RegexOptions.None, Regex.InfiniteMatchTimeout);
    }

    /// <summary>
    /// Returns the package of the CLI project a command writes
    /// </summary>
    /// <param name="command">A <c>dotnet build</c> or <c>dotnet pack</c> command</param>
    /// <returns>The repository-relative path of the package, or <see langword="null"/> when the command writes none</returns>
    private async Task<string> FindWrittenPackageAsync(string command)
    {
        var words = command.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToList();
        var target = words.Find(word => word.Contains("Reihitsu", StringComparison.Ordinal) && word.StartsWith('-') == false);

        if (target != null
            && target.EndsWith(".sln", StringComparison.Ordinal) == false
            && target.Trim('"').TrimEnd('/') is not (CliDirectory or CliProjectProperties.ProjectPath))
        {
            return null;
        }

        var options = words.Skip(1).Where(word => word != target && word != "--no-build");
        var properties = await CliProjectProperties.EvaluateAsync(options,
                                                                  ["GeneratePackageOnBuild", "IsPackable", "PackageId", "PackageVersion", "PackageOutputPath"],
                                                                  TestContext.CancellationToken);

        if (bool.Parse(properties["IsPackable"]) == false
            || (words[0] == "build" && string.Equals(properties["GeneratePackageOnBuild"], "true", StringComparison.OrdinalIgnoreCase) == false))
        {
            return null;
        }

        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();
        var packageDirectory = Path.Combine(repositoryRoot, CliDirectory, properties["PackageOutputPath"].Replace('\\', '/'));

        return Path.GetRelativePath(repositoryRoot, Path.Combine(packageDirectory, $"{properties["PackageId"]}.{properties["PackageVersion"]}.nupkg")).Replace('\\', '/');
    }

    #endregion // Methods
}
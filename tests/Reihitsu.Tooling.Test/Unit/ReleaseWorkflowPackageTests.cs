using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests that the release workflow still produces the NuGet packages it publishes
/// </summary>
[TestClass]
public sealed class ReleaseWorkflowPackageTests
{
    #region Constants

    /// <summary>
    /// Path of the workflow, relative to the repository root
    /// </summary>
    private const string WorkflowPath = ".github/workflows/release.yml";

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
    /// package of a project, and writes it to a path that every publishing command of that package matches
    /// </summary>
    /// <param name="projectPath">Path of the project, relative to the repository root</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(PackageProjectProperties.CliProjectPath)]
    [DataRow(PackageProjectProperties.AnalyzerPackageProjectPath)]
    public async Task ReleaseWorkflowWritesThePackageWhereItPublishesItFrom(string projectPath)
    {
        // Arrange
        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();
        var projectDirectory = GetProjectDirectory(projectPath);
        var commands = (await File.ReadAllLinesAsync(Path.Combine(repositoryRoot, WorkflowPath),
                                                     TestContext.CancellationToken)).Select(line => Regex.Replace(line.Trim(),
                                                                                                                  @"^(- )?run:\s*",
                                                                                                                  string.Empty,
                                                                                                                  RegexOptions.None,
                                                                                                                  Regex.InfiniteMatchTimeout))
                                                                                    .ToList();
        var publishedPatterns = commands.Where(command => command.StartsWith("dotnet nuget push ", StringComparison.Ordinal))
                                        .Select(command => command.Split(' ', StringSplitOptions.RemoveEmptyEntries)[3].Trim('"'))
                                        .Where(pattern => pattern.StartsWith($"{projectDirectory}/", StringComparison.Ordinal))
                                        .ToList();
        var buildCommands = commands.TakeWhile(command => command.StartsWith("dotnet nuget push ", StringComparison.Ordinal) == false)
                                    .Where(command => command.StartsWith("dotnet build", StringComparison.Ordinal)
                                                      || command.StartsWith("dotnet pack", StringComparison.Ordinal))
                                    .ToList();

        // Act
        var packagePaths = new List<string>();

        foreach (var buildCommand in buildCommands)
        {
            if (await FindWrittenPackageAsync(projectPath, buildCommand) is { } packagePath)
            {
                packagePaths.Add(packagePath);
            }
        }

        // Assert
        Assert.IsNotEmpty(publishedPatterns, $"{WorkflowPath} publishes no package of {projectDirectory}.");
        Assert.IsNotEmpty(packagePaths, $"No command of {WorkflowPath} writes the package of {projectDirectory}: {string.Join("; ", buildCommands)}");

        foreach (var pattern in publishedPatterns)
        {
            Assert.IsTrue(packagePaths.Exists(packagePath => MatchesPattern(packagePath, pattern)),
                          $"'{pattern}' matches none of {string.Join(", ", packagePaths)}.");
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
    /// Returns the directory of a project
    /// </summary>
    /// <param name="projectPath">Path of the project, relative to the repository root</param>
    /// <returns>The directory, relative to the repository root, with forward slashes</returns>
    private static string GetProjectDirectory(string projectPath)
    {
        return projectPath[..projectPath.LastIndexOf('/')];
    }

    /// <summary>
    /// Returns the package of a project a command writes
    /// </summary>
    /// <param name="projectPath">Path of the project, relative to the repository root</param>
    /// <param name="command">A <c>dotnet build</c> or <c>dotnet pack</c> command</param>
    /// <returns>The repository-relative path of the package, or <see langword="null"/> when the command writes none</returns>
    private async Task<string> FindWrittenPackageAsync(string projectPath, string command)
    {
        var words = command.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToList();
        var projectDirectory = GetProjectDirectory(projectPath);
        var target = words.Find(word => word.Contains("Reihitsu", StringComparison.Ordinal) && word.StartsWith('-') == false);

        if (target != null
            && target.EndsWith(".sln", StringComparison.Ordinal) == false
            && target.Trim('"').TrimEnd('/') != projectDirectory
            && target.Trim('"') != projectPath)
        {
            return null;
        }

        var options = words.Skip(1).Where(word => word != target && word != "--no-build");
        var properties = await PackageProjectProperties.EvaluateAsync(projectPath,
                                                                      options,
                                                                      [
                                                                          "GeneratePackageOnBuild",
                                                                          "IsPackable",
                                                                          "PackageId",
                                                                          "PackageVersion",
                                                                          "PackageOutputPath"
                                                                      ],
                                                                      TestContext.CancellationToken);

        if (bool.Parse(properties["IsPackable"]) == false
            || (words[0] == "build" && string.Equals(properties["GeneratePackageOnBuild"], "true", StringComparison.OrdinalIgnoreCase) == false))
        {
            return null;
        }

        var repositoryRoot = RepositoryPaths.FindRepositoryRoot();
        var packageDirectory = Path.Combine(repositoryRoot, projectDirectory, properties["PackageOutputPath"].Replace('\\', '/'));

        return Path.GetRelativePath(repositoryRoot, Path.Combine(packageDirectory, $"{properties["PackageId"]}.{properties["PackageVersion"]}.nupkg"))
                   .Replace('\\', '/');
    }

    #endregion // Methods
}
using System.IO;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// A diagnostic that every project a build compiles reports, injected through a targets file outside the repository, which
/// MSBuild imports because an environment variable names it. Every reporting project leaves a marker file with its name, so a
/// test can tell a build that reported nothing from one whose diagnostics went elsewhere
/// </summary>
internal sealed class InjectedBuildDiagnostic
{
    #region Constants

    /// <summary>
    /// The MSBuild property, read from the environment, that names a targets file every project imports
    /// </summary>
    internal const string ImportVariable = "CustomBeforeMicrosoftCommonTargets";

    /// <summary>
    /// The code of the diagnostic the build reports
    /// </summary>
    internal const string Code = "INJECTED0001";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Full path of the directory of the marker files, which the build creates
    /// </summary>
    private readonly string _markerDirectory;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="InjectedBuildDiagnostic"/> class and writes its targets file
    /// </summary>
    /// <param name="fixture">Directory the targets file and the marker files are written to</param>
    /// <param name="task">The MSBuild task that reports the diagnostic, <c>Warning</c> or <c>Error</c></param>
    internal InjectedBuildDiagnostic(TemporaryDirectoryFixture fixture, string task)
    {
        _markerDirectory = Path.Combine(fixture.Path, "reported");

        TargetsPath = fixture.CreateFile("Diagnostic.targets",
                                         $"""
                                          <Project>
                                            <Target Name="ReportInjectedDiagnostic" AfterTargets="CoreCompile">
                                              <WriteLinesToFile File="{_markerDirectory}/$(MSBuildProjectName)" Lines="reported" />
                                              <{task} Code="{Code}" Text="{CreateText("$(MSBuildProjectName)")}" File="$(MSBuildProjectFullPath)" />
                                            </Target>
                                          </Project>
                                          """);

        // The compiler runs again for every project whose imported files are newer than its output. The target runs either way
        File.SetLastWriteTimeUtc(TargetsPath, DateTime.UnixEpoch.AddYears(30));
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Full path of the targets file, the value of <see cref="ImportVariable"/>
    /// </summary>
    internal string TargetsPath { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Returns the text of the diagnostic a project reports
    /// </summary>
    /// <param name="projectName">Name of the project, or the MSBuild expression that yields it</param>
    /// <returns>The text of the diagnostic</returns>
    internal static string CreateText(string projectName)
    {
        return $"Injected build diagnostic of '{projectName}'";
    }

    /// <summary>
    /// Returns the names of the projects that reported the diagnostic so far
    /// </summary>
    /// <returns>The project names; empty when no project reported it</returns>
    internal string[] GetReportingProjects()
    {
        return Directory.Exists(_markerDirectory)
                   ? Directory.EnumerateFiles(_markerDirectory).Select(Path.GetFileName).ToArray()
                   : [];
    }

    #endregion // Methods
}
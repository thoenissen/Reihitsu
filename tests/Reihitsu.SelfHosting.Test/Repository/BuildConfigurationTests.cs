using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.SelfHosting.Test.Utilities;

namespace Reihitsu.SelfHosting.Test.Repository;

/// <summary>
/// Verifies how the repository's own build configures the Reihitsu analyzers it runs on its code: the limits of its
/// root <c>reihitsu.json</c>, which the build and the self-hosting scan pass to every project, and the MSBuild
/// properties that tell the analyzers a test project from a production project, as the package's build files tell
/// them to every other project; the files that make an unused <c>using</c> directive (IDE0005) an error: one owner
/// of each setting, and guards against the common build settings that switch IDE0005 off; and the code-style option
/// for the body of a local function, which must prefer the block body that the formatter writes. These checks read
/// files and build nothing, so they cannot show that a build reports IDE0005 or does not report IDE0061; MSBuild and
/// Roslyn compute both, and a build setting the checks do not list can still change either result
/// </summary>
[TestClass]
public sealed class BuildConfigurationTests
{
    #region Constants

    /// <summary>
    /// File name of the configuration file the analyzers read
    /// </summary>
    private const string ConfigurationFileName = "reihitsu.json";

    /// <summary>
    /// Path of the package's build file that makes the MSBuild properties visible to the analyzers, relative to the
    /// repository root
    /// </summary>
    private const string PackageBuildFilePath = "src/Reihitsu.Analyzer.Package/buildTransitive/Reihitsu.Analyzer.targets";

    /// <summary>
    /// MSBuild property that makes the build report the code-style options of <c>.editorconfig</c>
    /// </summary>
    private const string EnforceCodeStyleProperty = "EnforceCodeStyleInBuild";

    /// <summary>
    /// MSBuild property that switches documentation generation on, without which the build skips IDE0005
    /// </summary>
    private const string GenerateDocumentationProperty = "GenerateDocumentationFile";

    /// <summary>
    /// MSBuild property that names the documentation file, which also switches documentation generation on
    /// </summary>
    private const string DocumentationFileProperty = "DocumentationFile";

    /// <summary>
    /// <c>.editorconfig</c> key of the IDE0005 severity
    /// </summary>
    private const string UnusedUsingDirectiveSeverityKey = "dotnet_diagnostic.IDE0005.severity";

    /// <summary>
    /// Diagnostic ID of an unused <c>using</c> directive
    /// </summary>
    private const string UnusedUsingDirectiveDiagnosticId = "IDE0005";

    /// <summary>
    /// Section of the root <c>.editorconfig</c> for the file-based script apps, which have no TreatWarningsAsErrors
    /// </summary>
    private const string ScriptAppsSection = "scripts/**.cs";

    /// <summary>
    /// File name of an MSBuild directory build file that holds properties
    /// </summary>
    private const string DirectoryBuildPropsFileName = "Directory.Build.props";

    /// <summary>
    /// Directory of the file-based script apps, relative to the repository root
    /// </summary>
    private const string ScriptsDirectoryName = "scripts";

    /// <summary>
    /// <c>.editorconfig</c> key of the code-style option that chooses between an expression body and a block body for a
    /// local function (IDE0061)
    /// </summary>
    private const string LocalFunctionBodyStyleKey = "csharp_style_expression_bodied_local_functions";

    /// <summary>
    /// Value of <see cref="LocalFunctionBodyStyleKey"/> that prefers a block body
    /// </summary>
    private const string BlockBodyPreference = "false";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The shipped default of every line-count limit setting of the <c>design</c> section (RH2008-001, RH2111-001)
    /// </summary>
    private static readonly Dictionary<string, int> _shippedDefaultLimits = new(StringComparer.Ordinal)
                                                                            {
                                                                                ["maximumMethodLines"] = 60,
                                                                                ["maximumTestMethodLines"] = 120,
                                                                                ["maximumTypeLines"] = 1500,
                                                                                ["maximumTestTypeLines"] = 3000
                                                                            };

    /// <summary>
    /// MSBuild properties that stop the build from running analyzers, IDE0005 included, when set to <c>false</c>
    /// </summary>
    private static readonly string[] _analyzerSwitchProperties = ["RunAnalyzers", "RunAnalyzersDuringBuild"];

    /// <summary>
    /// File extensions of the MSBuild files the repository's builds read
    /// </summary>
    private static readonly string[] _buildFileExtensions = [".csproj", ".props", ".targets"];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that the repository's root configuration holds its production types to 500 lines of code and sets
    /// nothing else
    /// </summary>
    [TestMethod]
    public void RootConfigurationSetsOnlyTheProductionTypeLimitOfFiveHundred()
    {
        // Arrange
        var configuration = LoadRootConfiguration();

        // Act
        var sections = configuration.EnumerateObject().Select(property => property.Name).ToList();
        var settings = configuration.GetProperty("design")
                                    .EnumerateObject()
                                    .Select(property => $"{property.Name}={property.Value.GetRawText()}")
                                    .ToList();

        // Assert
        Assert.AreSequenceEqual(new[] { "design" }, sections);
        Assert.AreSequenceEqual(new[] { "maximumTypeLines=500" }, settings);
    }

    /// <summary>
    /// Verifies that every line-count limit the repository's root configuration sets is lower than the shipped default
    /// of that setting, so the repository never relaxes a default it is meant to test
    /// </summary>
    [TestMethod]
    public void RootConfigurationSetsNoLimitAtOrAboveTheShippedDefault()
    {
        // Arrange
        var configuration = LoadRootConfiguration();

        // Act
        var violations = configuration.TryGetProperty("design", out var design)
                             ? design.EnumerateObject()
                                     .Where(setting => _shippedDefaultLimits.TryGetValue(setting.Name, out var shippedDefault) == false
                                                       || setting.Value.ValueKind != JsonValueKind.Number
                                                       || setting.Value.TryGetInt32(out var limit) == false
                                                       || limit >= shippedDefault)
                                     .Select(setting => $"{setting.Name}={setting.Value.GetRawText()}")
                                     .ToList()
                             : [];

        // Assert
        Assert.IsEmpty(violations, $"Settings that are no line-count limit below its shipped default: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the repository's build passes its root configuration to the analyzers it loads from
    /// <c>binaries/</c> in every project and every configuration: the root build files add the root <c>reihitsu.json</c>
    /// as one <c>AdditionalFiles</c> item, and neither the item nor an element around it carries a condition
    /// </summary>
    [TestMethod]
    public void RepositoryBuildPassesRootConfigurationToTheAnalyzers()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var rootConfigurationPath = Path.GetFullPath(Path.Combine(repositoryRoot, ConfigurationFileName));

        // Act
        var configurationItems = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => buildFile.Document.Descendants(buildFile.Document.Root.Name.Namespace
                                                                                                                           + "AdditionalFiles")
                                                                                                              .Select(item => (Item: item, IncludePath: ResolveBuildFilePath(buildFile.Path, item.Attribute("Include")?.Value ?? string.Empty))))
                                                                   .Where(entry => string.Equals(entry.IncludePath,
                                                                                                 rootConfigurationPath,
                                                                                                 StringComparison.Ordinal))
                                                                   .ToList();
        var conditionedItems = configurationItems.Where(entry => entry.Item.AncestorsAndSelf().Any(element => element.Attribute("Condition") != null))
                                                 .ToList();

        // Assert
        Assert.HasCount(1, configurationItems, $"The root build files must add {rootConfigurationPath} as one AdditionalFiles item.");
        Assert.IsEmpty(conditionedItems,
                       "The AdditionalFiles item of the root reihitsu.json must apply to every project and every configuration, so neither it nor an element around it may carry a condition.");
    }

    /// <summary>
    /// Verifies that the repository's build takes the MSBuild properties the analyzers see from the package's own build
    /// file, so the list of properties is stated once
    /// </summary>
    [TestMethod]
    public void RepositoryBuildImportsThePackageBuildFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var imports = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => buildFile.Document.Descendants(buildFile.Document.Root.Name.Namespace
                                                                                                                + "Import"))
                                                        .Select(import => import.Attribute("Project")?.Value ?? string.Empty)
                                                        .Where(project => project.Replace('\\', '/')
                                                                                 .EndsWith(PackageBuildFilePath, StringComparison.Ordinal))
                                                        .ToList();

        // Assert
        Assert.HasCount(1, imports, $"The root build files must import {PackageBuildFilePath} once.");
    }

    /// <summary>
    /// Verifies that the build gives the analyzers of a test project <c>IsTestProject</c> as <c>true</c>, and makes
    /// <c>IsTestingPlatformApplication</c> visible to them, as MSBuild wrote both into the project's generated analyzer
    /// configuration
    /// </summary>
    [TestMethod]
    public void BuildMarksTestProjectAsTestProjectForTheAnalyzers()
    {
        // Act
        var properties = ReadGeneratedBuildProperties("Reihitsu.SelfHosting.Test");

        // Assert
        Assert.AreEqual("true", properties.GetValueOrDefault("build_property.IsTestProject"), "build_property.IsTestProject");
        Assert.IsTrue(properties.ContainsKey("build_property.IsTestingPlatformApplication"),
                      "build_property.IsTestingPlatformApplication is not visible to the analyzers.");
    }

    /// <summary>
    /// Verifies that the build makes both properties visible to the analyzers of a production project, and neither is
    /// <c>true</c> there
    /// </summary>
    [TestMethod]
    public void BuildDoesNotMarkProductionProjectAsTestProjectForTheAnalyzers()
    {
        // Act
        var properties = ReadGeneratedBuildProperties("Reihitsu.Analyzer");

        // Assert
        Assert.IsTrue(properties.ContainsKey("build_property.IsTestProject"), "build_property.IsTestProject is not visible to the analyzers.");
        Assert.IsTrue(properties.ContainsKey("build_property.IsTestingPlatformApplication"),
                      "build_property.IsTestingPlatformApplication is not visible to the analyzers.");
        Assert.AreNotEqual("true", properties["build_property.IsTestProject"], true, "build_property.IsTestProject");
        Assert.AreNotEqual("true", properties["build_property.IsTestingPlatformApplication"], true, "build_property.IsTestingPlatformApplication");
    }

    /// <summary>
    /// Verifies that the root build files switch code-style enforcement on once, as <c>true</c>, and that neither the
    /// property nor an element around it carries a condition
    /// </summary>
    [TestMethod]
    public void RootBuildEnforcesCodeStyleInEveryProjectAndConfiguration()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var properties = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => FindProperties(buildFile.Document, EnforceCodeStyleProperty))
                                                           .ToList();

        // Assert
        Assert.HasCount(1, properties, $"The root build files must set {EnforceCodeStyleProperty} once.");
        Assert.AreEqual("true", properties[0].Value.Trim(), true, EnforceCodeStyleProperty);
        Assert.IsFalse(IsConditioned(properties[0]),
                       $"{EnforceCodeStyleProperty} must apply to every project and every configuration, so neither it nor an element around it may carry a condition.");
    }

    /// <summary>
    /// Verifies that no MSBuild file below <c>src</c> or <c>tests</c> — project file, props, or targets, the package's
    /// build file the root imports included — sets code-style enforcement or documentation generation, so the root
    /// build files are the one place that sets both for the projects
    /// </summary>
    [TestMethod]
    public void ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var projectSettings = LoadBuildPropertySettings(repositoryRoot).Where(setting => Array.Exists(RepositoryRoot.GetProjectContainerDirectories(repositoryRoot),
                                                                                                      directory => IsInDirectory(setting.Path,
                                                                                                                                 directory)))
                                                                       .ToList();

        // Act
        var violations = projectSettings.Where(setting => IsOwnedByTheSharedBuildFiles(setting.Name))
                                        .Select(setting => $"{Path.GetRelativePath(repositoryRoot, setting.Path)}: {setting.Name}")
                                        .ToList();

        // Assert
        Assert.IsNotEmpty(projectSettings, "No MSBuild property setting found below src or tests.");
        Assert.IsEmpty(violations,
                       $"Build files that set code-style enforcement or documentation generation themselves: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the root build files switch documentation generation on in every configuration the solution
    /// declares, because the build runs IDE0005 only when documentation generation is on
    /// </summary>
    [TestMethod]
    public void RootBuildGeneratesDocumentationInEverySolutionConfiguration()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var configurations = ReadSolutionConfigurations(repositoryRoot);
        var documentationProperties = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => FindProperties(buildFile.Document,
                                                                                                                GenerateDocumentationProperty,
                                                                                                                DocumentationFileProperty))
                                                                        .Where(SwitchesDocumentationOn)
                                                                        .ToList();

        // Act
        var configurationsWithoutDocumentation = configurations.Where(configuration => documentationProperties.Exists(property => AppliesToConfiguration(property,
                                                                                                                                                         configuration)) == false)
                                                               .ToList();

        // Assert
        Assert.IsNotEmpty(configurations, "Reihitsu.sln declares no solution configuration.");
        Assert.IsEmpty(configurationsWithoutDocumentation,
                       $"Configurations the root build files build without documentation generation, and so without IDE0005: {string.Join(", ", configurationsWithoutDocumentation)}");
    }

    /// <summary>
    /// Verifies that the root <c>.editorconfig</c> sets the IDE0005 severity once, to <c>warning</c>, in a section that
    /// matches every C# file, apart from the section of the script apps
    /// </summary>
    [TestMethod]
    public void RootEditorConfigMakesUnusedUsingDirectiveAWarningInEveryCSharpFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var entries = ReadEditorConfigEntries(Path.Combine(repositoryRoot, ".editorconfig")).Where(entry => string.Equals(entry.Key,
                                                                                                                          UnusedUsingDirectiveSeverityKey,
                                                                                                                          StringComparison.OrdinalIgnoreCase))
                                                                                            .Where(entry => string.Equals(entry.Section,
                                                                                                                          ScriptAppsSection,
                                                                                                                          StringComparison.Ordinal) == false)
                                                                                            .ToList();

        // Assert
        Assert.HasCount(1,
                        entries,
                        $"The root .editorconfig must set {UnusedUsingDirectiveSeverityKey} once, in sections: {string.Join(", ", entries.Select(entry => $"[{entry.Section}]"))}");
        Assert.AreEqual("warning", entries[0].Value, true, UnusedUsingDirectiveSeverityKey);
        Assert.IsTrue(MatchesEveryCSharpFile(entries[0].Section),
                      $"The section [{entries[0].Section}] that sets {UnusedUsingDirectiveSeverityKey} does not match every C# file.");
    }

    /// <summary>
    /// Verifies that the root <c>.editorconfig</c> makes the unused <c>using</c> directive an error in the script apps,
    /// because their build does not treat warnings as errors
    /// </summary>
    [TestMethod]
    public void RootEditorConfigMakesUnusedUsingDirectiveAnErrorInScriptApps()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var entries = ReadEditorConfigEntries(Path.Combine(repositoryRoot, ".editorconfig")).Where(entry => string.Equals(entry.Key,
                                                                                                                          UnusedUsingDirectiveSeverityKey,
                                                                                                                          StringComparison.OrdinalIgnoreCase)
                                                                                                            && string.Equals(entry.Section,
                                                                                                                             ScriptAppsSection,
                                                                                                                             StringComparison.Ordinal))
                                                                                            .ToList();

        // Assert
        Assert.HasCount(1, entries, $"The root .editorconfig must set {UnusedUsingDirectiveSeverityKey} once in [{ScriptAppsSection}]");
        Assert.AreEqual("error", entries[0].Value, true, UnusedUsingDirectiveSeverityKey);
    }

    /// <summary>
    /// Verifies that no <c>.editorconfig</c> below the repository root sets the IDE0005 severity; other
    /// <c>.editorconfig</c> keys that change which files IDE0005 reports, such as <c>generated_code</c>, are not
    /// checked, and <see cref="NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory"/> checks that no nested file
    /// cuts the root severity off
    /// </summary>
    [TestMethod]
    public void NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var violations = FindNestedEditorConfigEntries(repositoryRoot,
                                                       entry => string.Equals(entry.Key,
                                                                              UnusedUsingDirectiveSeverityKey,
                                                                              StringComparison.OrdinalIgnoreCase));

        // Assert
        Assert.IsEmpty(violations, $"Nested .editorconfig entries that override the root IDE0005 severity: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that no <c>.editorconfig</c> below the repository root stops the lookup with <c>root = true</c>, which
    /// would cut off every root setting, the IDE0005 severity and the local function body style among them, for the
    /// files below it
    /// </summary>
    [TestMethod]
    public void NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var violations = FindNestedEditorConfigEntries(repositoryRoot,
                                                       entry => entry.Section.Length == 0
                                                                && string.Equals(entry.Key, "root", StringComparison.OrdinalIgnoreCase));

        // Assert
        Assert.IsEmpty(violations, $"Nested .editorconfig entries that cut off the root settings: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the root <c>.editorconfig</c> sets the local function body style once, in a section that matches
    /// every C# file, to the block body: the formatter rewrites an expression-bodied local function into a block body,
    /// so a build that prefers the expression body would reject the formatter's own output with IDE0061
    /// </summary>
    [TestMethod]
    public void RootEditorConfigPrefersBlockBodiedLocalFunctionsInEveryCSharpFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var entries = ReadEditorConfigEntries(Path.Combine(repositoryRoot, ".editorconfig")).Where(entry => string.Equals(entry.Key,
                                                                                                                          LocalFunctionBodyStyleKey,
                                                                                                                          StringComparison.OrdinalIgnoreCase))
                                                                                            .ToList();

        // Assert
        Assert.HasCount(1,
                        entries,
                        $"The root .editorconfig must set {LocalFunctionBodyStyleKey} once, in sections: {string.Join(", ", entries.Select(entry => $"[{entry.Section}]"))}");
        Assert.AreEqual(BlockBodyPreference, GetOptionValue(entries[0].Value), true, $"{LocalFunctionBodyStyleKey} = {entries[0].Value}");
        Assert.IsTrue(MatchesEveryCSharpFile(entries[0].Section),
                      $"The section [{entries[0].Section}] that sets {LocalFunctionBodyStyleKey} does not match every C# file.");
    }

    /// <summary>
    /// Verifies that no <c>.editorconfig</c> below the repository root sets the local function body style to anything
    /// but the block body; <see cref="NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory"/> checks that no nested
    /// file cuts the root setting off
    /// </summary>
    [TestMethod]
    public void NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var violations = FindNestedEditorConfigEntries(repositoryRoot,
                                                       entry => string.Equals(entry.Key,
                                                                              LocalFunctionBodyStyleKey,
                                                                              StringComparison.OrdinalIgnoreCase)
                                                                && string.Equals(GetOptionValue(entry.Value),
                                                                                 BlockBodyPreference,
                                                                                 StringComparison.OrdinalIgnoreCase) == false);

        // Assert
        Assert.IsEmpty(violations, $"Nested .editorconfig entries that prefer expression-bodied local functions: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the directory build file of every file-based script app imports one shared file under
    /// <c>scripts</c>, the same file for every app, without a condition
    /// </summary>
    [TestMethod]
    public void EveryScriptAppImportsOneSharedCodeStyleFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var appDirectories = FindScriptAppDirectories(repositoryRoot);

        // Act
        var importsByApp = appDirectories.Select(directory => (Directory: directory, Imports: LoadScriptAppImports(directory)))
                                         .ToList();
        var appsWithoutOneImport = importsByApp.Where(app => app.Imports.Count != 1)
                                               .Select(app => $"{Path.GetRelativePath(repositoryRoot, app.Directory)} ({app.Imports.Count} imports)")
                                               .ToList();
        var conditionedImports = importsByApp.Where(app => app.Imports.Exists(import => IsConditioned(import.Element)))
                                             .Select(app => Path.GetRelativePath(repositoryRoot, app.Directory))
                                             .ToList();
        var importedFiles = importsByApp.SelectMany(app => app.Imports.Select(import => import.Path))
                                        .Distinct(StringComparer.Ordinal)
                                        .ToList();

        // Assert
        Assert.IsNotEmpty(appDirectories, "No file-based script app found under scripts.");
        Assert.IsEmpty(appsWithoutOneImport,
                       $"Script apps whose {DirectoryBuildPropsFileName} does not import exactly one file: {string.Join(", ", appsWithoutOneImport)}");
        Assert.IsEmpty(conditionedImports, $"Script apps whose import carries a condition: {string.Join(", ", conditionedImports)}");
        Assert.HasCount(1, importedFiles, $"The script apps must import one shared file, but import: {string.Join(", ", importedFiles)}");
        Assert.AreEqual(Path.GetFullPath(Path.Combine(repositoryRoot, ScriptsDirectoryName)),
                        Path.GetDirectoryName(importedFiles[0]),
                        "The shared file must lie directly under scripts, outside every app's directory.");
        Assert.IsTrue(File.Exists(importedFiles[0]), $"The shared file {importedFiles[0]} does not exist.");
    }

    /// <summary>
    /// Verifies that the shared file the script apps import sets code-style enforcement and documentation generation,
    /// each once, as <c>true</c>, without a condition, because the script apps do not import the root build files
    /// </summary>
    [TestMethod]
    public void SharedScriptFileEnforcesCodeStyleWithDocumentationGeneration()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var sharedFiles = FindScriptAppDirectories(repositoryRoot).SelectMany(LoadScriptAppImports)
                                                                  .Select(import => import.Path)
                                                                  .Distinct(StringComparer.Ordinal)
                                                                  .ToList();

        Assert.HasCount(1, sharedFiles, $"The script apps must import one shared file, but import: {string.Join(", ", sharedFiles)}");
        Assert.IsTrue(File.Exists(sharedFiles[0]), $"The shared file {sharedFiles[0]} does not exist.");

        var document = XDocument.Load(sharedFiles[0]);

        // Act
        var enforceCodeStyle = FindProperties(document, EnforceCodeStyleProperty).ToList();
        var generateDocumentation = FindProperties(document, GenerateDocumentationProperty).ToList();

        // Assert
        Assert.HasCount(1, enforceCodeStyle, $"The shared file must set {EnforceCodeStyleProperty} once.");
        Assert.AreEqual("true", enforceCodeStyle[0].Value.Trim(), true, EnforceCodeStyleProperty);
        Assert.IsFalse(IsConditioned(enforceCodeStyle[0]), $"{EnforceCodeStyleProperty} in the shared file must not carry a condition.");
        Assert.HasCount(1, generateDocumentation, $"The shared file must set {GenerateDocumentationProperty} once.");
        Assert.AreEqual("true", generateDocumentation[0].Value.Trim(), true, GenerateDocumentationProperty);
        Assert.IsFalse(IsConditioned(generateDocumentation[0]), $"{GenerateDocumentationProperty} in the shared file must not carry a condition.");
    }

    /// <summary>
    /// Verifies that no script app sets code-style enforcement or documentation generation itself, neither in an MSBuild
    /// file of its directory nor through a <c>#:property</c> line, so the shared file is the one place that sets both
    /// for the scripts
    /// </summary>
    [TestMethod]
    public void ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var appDirectories = FindScriptAppDirectories(repositoryRoot);

        // Act
        var violations = LoadBuildPropertySettings(repositoryRoot).Where(setting => appDirectories.Exists(directory => IsInDirectory(setting.Path,
                                                                                                                                     directory))
                                                                                    && IsOwnedByTheSharedBuildFiles(setting.Name))
                                                                  .Select(setting => $"{Path.GetRelativePath(repositoryRoot, setting.Path)}: {setting.Name}")
                                                                  .ToList();

        // Assert
        Assert.IsNotEmpty(appDirectories, "No file-based script app found under scripts.");
        Assert.IsEmpty(violations,
                       $"Script apps that set code-style enforcement or documentation generation themselves: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that no MSBuild file of the repository — the root build files, every project, props, and targets file
    /// below <c>src</c>, <c>tests</c>, and <c>scripts</c>, and the script apps' <c>#:property</c> lines — lists IDE0005
    /// in <c>NoWarn</c>, which would hide an unused <c>using</c> directive despite its severity <c>warning</c>, which the Release build treats as an error
    /// </summary>
    [TestMethod]
    public void NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var settings = LoadBuildPropertySettings(repositoryRoot);

        // Act
        var violations = settings.Where(setting => string.Equals(setting.Name, "NoWarn", StringComparison.OrdinalIgnoreCase)
                                                   && setting.Value.Split([';', ',', ' ', '\t', '\r', '\n'],
                                                                          StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                                                   .Contains(UnusedUsingDirectiveDiagnosticId, StringComparer.OrdinalIgnoreCase))
                                 .Select(setting => $"{Path.GetRelativePath(repositoryRoot, setting.Path)}: {setting.Name} = {setting.Value}")
                                 .ToList();

        // Assert
        Assert.IsNotEmpty(settings, "No MSBuild property setting found in the repository's build files.");
        Assert.IsEmpty(violations, $"Build files that suppress {UnusedUsingDirectiveDiagnosticId}: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that no MSBuild file of the repository, the script apps' <c>#:property</c> lines included, sets
    /// <c>RunAnalyzers</c> or <c>RunAnalyzersDuringBuild</c> to anything but <c>true</c>, because either one switched
    /// off stops the build from running IDE0005
    /// </summary>
    [TestMethod]
    public void NoBuildFileSwitchesAnalyzersOffDuringTheBuild()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var settings = LoadBuildPropertySettings(repositoryRoot);

        // Act
        var violations = settings.Where(setting => _analyzerSwitchProperties.Contains(setting.Name, StringComparer.OrdinalIgnoreCase)
                                                   && string.Equals(setting.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase) == false)
                                 .Select(setting => $"{Path.GetRelativePath(repositoryRoot, setting.Path)}: {setting.Name} = {setting.Value}")
                                 .ToList();

        // Assert
        Assert.IsNotEmpty(settings, "No MSBuild property setting found in the repository's build files.");
        Assert.IsEmpty(violations, $"Build files that switch the analyzers off during the build: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the repository has no ruleset file and that no build file or script app names one in
    /// <c>CodeAnalysisRuleSet</c>, because a ruleset entry overrides the severity of the root <c>.editorconfig</c>,
    /// which holds every rule severity
    /// </summary>
    [TestMethod]
    public void NoRuleSetIsUsed()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var referencedRuleSets = LoadBuildPropertySettings(repositoryRoot).Where(setting => string.Equals(setting.Name,
                                                                                                          "CodeAnalysisRuleSet",
                                                                                                          StringComparison.OrdinalIgnoreCase))
                                                                          .Select(setting => Path.GetRelativePath(repositoryRoot, setting.Path))
                                                                          .ToList();
        var ruleSetFiles = FindRepositoryFiles(repositoryRoot, ".ruleset").Select(path => Path.GetRelativePath(repositoryRoot, path))
                                                                          .ToList();

        // Assert
        Assert.IsEmpty(referencedRuleSets, $"Build files that name a ruleset in CodeAnalysisRuleSet: {string.Join(", ", referencedRuleSets)}");
        Assert.IsEmpty(ruleSetFiles, $"Ruleset files that override the root .editorconfig: {string.Join(", ", ruleSetFiles)}");
    }

    /// <summary>
    /// Verifies that no command line the repository builds with — a <c>Directory.Build.rsp</c>, the shell scripts under
    /// <c>scripts</c>, or a CI workflow — names IDE0005, the analyzer switches, code-style enforcement, or documentation
    /// generation; other command-line switches that turn IDE0005 off are not checked
    /// </summary>
    [TestMethod]
    public void NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var scriptsDirectory = Path.Combine(repositoryRoot, ScriptsDirectoryName);
        var workflowsDirectory = Path.Combine(repositoryRoot, ".github", "workflows");
        var responseFiles = new[] { repositoryRoot }.Concat(RepositoryRoot.GetProjectContainerDirectories(repositoryRoot))
                                                    .Append(scriptsDirectory)
                                                    .SelectMany(directory => Directory.EnumerateFiles(directory,
                                                                                                      "Directory.Build.rsp",
                                                                                                      directory == repositoryRoot
                                                                                                          ? SearchOption.TopDirectoryOnly
                                                                                                          : SearchOption.AllDirectories));
        var shellScripts = Directory.EnumerateFiles(scriptsDirectory, "*.sh", SearchOption.AllDirectories);
        var workflows = Directory.Exists(workflowsDirectory) ? Directory.EnumerateFiles(workflowsDirectory, "*", SearchOption.AllDirectories) : [];
        var commandFiles = responseFiles.Concat(shellScripts)
                                        .Concat(workflows)
                                        .Where(path => RepositoryRoot.IsInBuildOutputPath(repositoryRoot, path) == false)
                                        .ToList();
        var switchTokens = new[]
                           {
                               UnusedUsingDirectiveDiagnosticId,
                               EnforceCodeStyleProperty,
                               GenerateDocumentationProperty,
                               DocumentationFileProperty
                           }.Concat(_analyzerSwitchProperties)
                            .ToList();

        // Act
        var violations = commandFiles.SelectMany(path => File.ReadLines(path)
                                                             .SelectMany(line => switchTokens.Where(token => line.Contains(token,
                                                                                                                           StringComparison.OrdinalIgnoreCase)))
                                                             .Distinct(StringComparer.Ordinal)
                                                             .Select(token => $"{Path.GetRelativePath(repositoryRoot, path)}: {token}"))
                                     .ToList();

        // Assert
        Assert.IsNotEmpty(commandFiles, "No build command file found.");
        Assert.IsEmpty(violations, $"Build commands that name a switch of the IDE0005 check: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that the scan for nested <c>.editorconfig</c> files reads a file outside build output and <c>.git</c>
    /// when the repository itself lies below a directory of such a name
    /// </summary>
    /// <param name="directoryName">Name of the directory above the repository root</param>
    [TestMethod]
    [DataRow("bin")]
    [DataRow("obj")]
    [DataRow(".git")]
    public void NestedEditorConfigIsReadWhenTheRootLiesBelowASkippedDirectoryName(string directoryName)
    {
        // Act
        var entries = FindEntriesOfNestedEditorConfig(Path.Combine(directoryName, "Checkout"), Path.Combine("src", "Project"));

        // Assert
        Assert.HasCount(1, entries);
    }

    /// <summary>
    /// Verifies that the scan for nested <c>.editorconfig</c> files skips build output and <c>.git</c> directly below
    /// the repository root and deeper, also when the repository itself lies below a directory of such a name
    /// </summary>
    /// <param name="parentDirectoryName">Name of the directory above the repository root</param>
    /// <param name="editorConfigDirectory">Directory of the file, relative to the repository root, with forward slashes</param>
    [TestMethod]
    [DataRow("plain", "bin/Probe")]
    [DataRow("plain", "obj/Probe")]
    [DataRow("plain", ".git/Probe")]
    [DataRow("plain", "src/Project/bin")]
    [DataRow("bin", "bin")]
    [DataRow("bin", "src/Project/obj")]
    [DataRow(".git", ".git")]
    public void NestedEditorConfigInSkippedDirectoryIsNotRead(string parentDirectoryName, string editorConfigDirectory)
    {
        // Act
        var entries = FindEntriesOfNestedEditorConfig(Path.Combine(parentDirectoryName, "Checkout"),
                                                      editorConfigDirectory.Replace('/', Path.DirectorySeparatorChar));

        // Assert
        Assert.IsEmpty(entries);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Writes one <c>.editorconfig</c> into a temporary repository root and scans that root for nested files
    /// </summary>
    /// <param name="rootDirectory">Directory of the repository root, relative to the temporary directory</param>
    /// <param name="editorConfigDirectory">Directory of the file, relative to the repository root</param>
    /// <returns>The entries the scan finds; one when it reads the file, none when it skips it</returns>
    private static List<string> FindEntriesOfNestedEditorConfig(string rootDirectory, string editorConfigDirectory)
    {
        var temporaryDirectory = Path.Combine(AppContext.BaseDirectory, "ReihitsuSelfHostingTest", Guid.NewGuid().ToString("N"));

        try
        {
            var repositoryRoot = Path.Combine(temporaryDirectory, rootDirectory);
            var directory = Directory.CreateDirectory(Path.Combine(repositoryRoot, editorConfigDirectory)).FullName;

            File.WriteAllText(Path.Combine(directory, ".editorconfig"), "root = true\n");

            return FindNestedEditorConfigEntries(repositoryRoot, _ => true);
        }
        finally
        {
            Directory.Delete(temporaryDirectory, recursive: true);
        }
    }

    /// <summary>
    /// Determines whether an MSBuild property is one the shared build files own: code-style enforcement or
    /// documentation generation
    /// </summary>
    /// <param name="propertyName">Name of the property</param>
    /// <returns><see langword="true"/> for <c>EnforceCodeStyleInBuild</c>, <c>GenerateDocumentationFile</c>, or <c>DocumentationFile</c>; otherwise, <see langword="false"/></returns>
    private static bool IsOwnedByTheSharedBuildFiles(string propertyName)
    {
        return new[] { EnforceCodeStyleProperty, GenerateDocumentationProperty, DocumentationFileProperty }.Contains(propertyName,
                                                                                                                     StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether a file lies in a directory or anywhere below it
    /// </summary>
    /// <param name="path">Full path of the file</param>
    /// <param name="directory">Path of the directory</param>
    /// <returns><see langword="true"/> if the file lies below the directory; otherwise, <see langword="false"/></returns>
    private static bool IsInDirectory(string path, string directory)
    {
        return path.StartsWith(Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                               StringComparison.Ordinal);
    }

    /// <summary>
    /// Finds the files with one of the given extensions directly in the repository root and anywhere below <c>src</c>,
    /// <c>tests</c>, and <c>scripts</c>, outside build output directories
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <param name="extensions">File extensions, with the leading dot</param>
    /// <returns>The full paths of the files, in ordinal order</returns>
    private static List<string> FindRepositoryFiles(string repositoryRoot, params string[] extensions)
    {
        var rootFiles = Directory.EnumerateFiles(repositoryRoot, "*", SearchOption.TopDirectoryOnly);
        var nestedFiles = RepositoryRoot.GetProjectContainerDirectories(repositoryRoot)
                                        .Append(Path.Combine(repositoryRoot, ScriptsDirectoryName))
                                        .SelectMany(directory => Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
                                        .Where(path => RepositoryRoot.IsInBuildOutputPath(repositoryRoot, path) == false);

        return rootFiles.Concat(nestedFiles)
                        .Where(path => Array.Exists(extensions, extension => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))
                        .Select(Path.GetFullPath)
                        .OrderBy(path => path, StringComparer.Ordinal)
                        .ToList();
    }

    /// <summary>
    /// Loads every MSBuild property value the repository's builds read from its own files: each element without child
    /// elements in an MSBuild file the repository root, <c>src</c>, <c>tests</c>, or <c>scripts</c> holds, and each
    /// <c>#:property</c> line of a file-based script app
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>The settings, each with the path of the file that holds it</returns>
    private static List<(string Path, string Name, string Value)> LoadBuildPropertySettings(string repositoryRoot)
    {
        var buildFileSettings = FindRepositoryFiles(repositoryRoot, _buildFileExtensions).SelectMany(path => XDocument.Load(path)
                                                                                                                      .Descendants()
                                                                                                                      .Where(element => element.HasElements == false)
                                                                                                                      .Select(element => (Path: path, Name: element.Name.LocalName, element.Value)));
        var directiveSettings = FindScriptAppDirectories(repositoryRoot).SelectMany(directory => Directory.EnumerateFiles(directory,
                                                                                                                          "*.cs",
                                                                                                                          SearchOption.TopDirectoryOnly))
                                                                        .SelectMany(path => File.ReadLines(path)
                                                                                                .Select(line => line.Trim())
                                                                                                .Where(line => line.StartsWith("#:property",
                                                                                                                               StringComparison.Ordinal))
                                                                                                .Select(line => ParsePropertyDirective(Path.GetFullPath(path),
                                                                                                                                       line["#:property".Length..])));

        return buildFileSettings.Concat(directiveSettings)
                                .ToList();
    }

    /// <summary>
    /// Parses the text after <c>#:property</c> into a property name and value
    /// </summary>
    /// <param name="path">Path of the file that holds the directive</param>
    /// <param name="text">Text after <c>#:property</c>, in the form <c>Name=Value</c></param>
    /// <returns>The setting; the value is empty when the text holds no <c>=</c></returns>
    private static (string Path, string Name, string Value) ParsePropertyDirective(string path, string text)
    {
        var separator = text.IndexOf('=', StringComparison.Ordinal);

        return separator < 0
                   ? (path, text.Trim(), string.Empty)
                   : (path, text[..separator].Trim(), text[(separator + 1)..].Trim());
    }

    /// <summary>
    /// Finds the elements of a build file that set one of the given MSBuild properties
    /// </summary>
    /// <param name="document">Build file</param>
    /// <param name="propertyNames">Names of the properties</param>
    /// <returns>The property elements, in document order</returns>
    private static IEnumerable<XElement> FindProperties(XDocument document, params string[] propertyNames)
    {
        return document.Descendants()
                       .Where(element => element.Parent?.Name.LocalName == "PropertyGroup"
                                         && propertyNames.Contains(element.Name.LocalName, StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Determines whether an element or an element around it carries a condition
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if a condition applies to the element; otherwise, <see langword="false"/></returns>
    private static bool IsConditioned(XElement element)
    {
        return element.AncestorsAndSelf().Any(ancestor => ancestor.Attribute("Condition") != null);
    }

    /// <summary>
    /// Determines whether a documentation property switches documentation generation on: a non-empty
    /// <c>DocumentationFile</c>, or <c>GenerateDocumentationFile</c> set to <c>true</c>
    /// </summary>
    /// <param name="property">Property element</param>
    /// <returns><see langword="true"/> if the property switches documentation generation on; otherwise, <see langword="false"/></returns>
    private static bool SwitchesDocumentationOn(XElement property)
    {
        return string.Equals(property.Name.LocalName, DocumentationFileProperty, StringComparison.OrdinalIgnoreCase)
                   ? string.IsNullOrWhiteSpace(property.Value) == false
                   : string.Equals(property.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether a property applies to a configuration: every condition on it or around it is absent or
    /// selects exactly that configuration
    /// </summary>
    /// <param name="property">Property element</param>
    /// <param name="configuration">Configuration name</param>
    /// <returns><see langword="true"/> if the property applies to the configuration; otherwise, <see langword="false"/></returns>
    private static bool AppliesToConfiguration(XElement property, string configuration)
    {
        var expectedCondition = $"'$(Configuration)'=='{configuration}'";

        return property.AncestorsAndSelf()
                       .Select(element => element.Attribute("Condition")?.Value)
                       .Where(condition => condition != null)
                       .All(condition => string.Equals(string.Concat(condition.Where(character => char.IsWhiteSpace(character) == false))
                                                             .Replace('"', '\''),
                                                       expectedCondition,
                                                       StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Reads the names of the solution configurations <c>Reihitsu.sln</c> declares
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>The distinct configuration names, without their platforms</returns>
    private static List<string> ReadSolutionConfigurations(string repositoryRoot)
    {
        return File.ReadLines(Path.Combine(repositoryRoot, "Reihitsu.sln"))
                   .SkipWhile(line => line.Contains("GlobalSection(SolutionConfigurationPlatforms)", StringComparison.Ordinal) == false)
                   .Skip(1)
                   .TakeWhile(line => line.Contains("EndGlobalSection", StringComparison.Ordinal) == false)
                   .Select(line => line.Split('|')[0].Trim())
                   .Where(name => name.Length > 0)
                   .Distinct(StringComparer.Ordinal)
                   .ToList();
    }

    /// <summary>
    /// Finds the entries of every <c>.editorconfig</c> below the repository root, outside the build output and
    /// <c>.git</c>, that match a predicate
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <param name="predicate">Predicate an entry must match</param>
    /// <returns>Each matching entry, as the file's path relative to the root with the entry's key and value</returns>
    private static List<string> FindNestedEditorConfigEntries(string repositoryRoot, Func<(string Section, string Key, string Value), bool> predicate)
    {
        var rootEditorConfigPath = Path.GetFullPath(Path.Combine(repositoryRoot, ".editorconfig"));

        return Directory.EnumerateFiles(repositoryRoot, ".editorconfig", SearchOption.AllDirectories)
                        .Select(Path.GetFullPath)
                        .Where(path => string.Equals(path, rootEditorConfigPath, StringComparison.Ordinal) == false)
                        .Where(path => RepositoryRoot.IsInBuildOutputPath(repositoryRoot, path) == false)
                        .Where(path => RepositoryRoot.IsInGitDirectory(repositoryRoot, path) == false)
                        .SelectMany(path => ReadEditorConfigEntries(path).Where(predicate)
                                                                         .Select(entry => $"{Path.GetRelativePath(repositoryRoot, path)}: {entry.Key} = {entry.Value}"))
                        .ToList();
    }

    /// <summary>
    /// Reads the entries of an <c>.editorconfig</c> file with the section each one stands in
    /// </summary>
    /// <param name="path">Path of the file</param>
    /// <returns>The entries; an entry above the first section has an empty section</returns>
    private static List<(string Section, string Key, string Value)> ReadEditorConfigEntries(string path)
    {
        var entries = new List<(string Section, string Key, string Value)>();
        var section = string.Empty;

        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim().TrimStart('\uFEFF');

            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith(';'))
            {
                continue;
            }

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                section = line[1..^1].Trim();

                continue;
            }

            var separator = line.IndexOf('=', StringComparison.Ordinal);

            if (separator > 0)
            {
                entries.Add((section, line[..separator].Trim(), line[(separator + 1)..].Trim()));
            }
        }

        return entries;
    }

    /// <summary>
    /// Gets the option value of a code-style <c>.editorconfig</c> entry, without the severity suffix that follows a colon
    /// </summary>
    /// <param name="value">Value of the entry, such as <c>false:silent</c></param>
    /// <returns>The option value, such as <c>false</c></returns>
    private static string GetOptionValue(string value)
    {
        var separator = value.IndexOf(':', StringComparison.Ordinal);

        return (separator >= 0 ? value[..separator] : value).Trim();
    }

    /// <summary>
    /// Determines whether an <c>.editorconfig</c> section header of the root file matches every C# file of the
    /// repository: it names no directory, and it matches every file or every file with the <c>cs</c> extension
    /// </summary>
    /// <param name="section">Section header, without brackets</param>
    /// <returns><see langword="true"/> if the section matches every C# file; otherwise, <see langword="false"/></returns>
    private static bool MatchesEveryCSharpFile(string section)
    {
        if (section.Contains('/', StringComparison.Ordinal))
        {
            return false;
        }

        var pattern = section.StartsWith("**", StringComparison.Ordinal) ? section[1..] : section;

        if (pattern is "*" or "*.cs")
        {
            return true;
        }

        return pattern.StartsWith("*.{", StringComparison.Ordinal)
               && pattern.EndsWith('}')
               && Array.Exists(pattern[3..^1].Split(','), extension => string.Equals(extension.Trim(), "cs", StringComparison.Ordinal));
    }

    /// <summary>
    /// Finds the directories of the file-based script apps: every directory directly under <c>scripts</c> that holds a
    /// C# file
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>The full paths of the app directories</returns>
    private static List<string> FindScriptAppDirectories(string repositoryRoot)
    {
        return Directory.EnumerateDirectories(Path.Combine(repositoryRoot, ScriptsDirectoryName))
                        .Where(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.TopDirectoryOnly).Any())
                        .Select(Path.GetFullPath)
                        .OrderBy(directory => directory, StringComparer.Ordinal)
                        .ToList();
    }

    /// <summary>
    /// Loads the imports of a script app's directory build file, with the full path each one resolves to
    /// </summary>
    /// <param name="appDirectory">Directory of the script app</param>
    /// <returns>The import elements and their resolved paths; none when the app has no directory build file</returns>
    private static List<(XElement Element, string Path)> LoadScriptAppImports(string appDirectory)
    {
        var buildFilePath = Path.Combine(appDirectory, DirectoryBuildPropsFileName);

        if (File.Exists(buildFilePath) == false)
        {
            return [];
        }

        var document = XDocument.Load(buildFilePath);

        return document.Descendants(document.Root.Name.Namespace + "Import")
                       .Select(import => (import, ResolveBuildFilePath(buildFilePath, import.Attribute("Project")?.Value ?? string.Empty)))
                       .ToList();
    }

    /// <summary>
    /// Loads the repository's root configuration file
    /// </summary>
    /// <returns>The root element of the parsed configuration</returns>
    private static JsonElement LoadRootConfiguration()
    {
        var path = Path.Combine(RepositoryRoot.Find(), ConfigurationFileName);

        Assert.IsTrue(File.Exists(path), $"The repository has no root {ConfigurationFileName}.");

        using (var document = JsonDocument.Parse(File.ReadAllText(path)))
        {
            return document.RootElement.Clone();
        }
    }

    /// <summary>
    /// Loads the build files MSBuild imports into every project from the repository root
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>The build files that exist, with their paths</returns>
    private static List<(string Path, XDocument Document)> LoadRootBuildFiles(string repositoryRoot)
    {
        return new[] { "Directory.Build.props", "Directory.Build.targets" }.Select(name => Path.Combine(repositoryRoot, name))
                                                                           .Where(File.Exists)
                                                                           .Select(path => (path, XDocument.Load(path)))
                                                                           .ToList();
    }

    /// <summary>
    /// Resolves a path written in a build file — an item, an import, or a property value — to a full path, expanding
    /// <c>$(MSBuildThisFileDirectory)</c> to the build file's directory and reading a relative path from that directory,
    /// as MSBuild does
    /// </summary>
    /// <param name="buildFilePath">Path of the build file, or of the script app, the path is written in</param>
    /// <param name="itemPath">The path as written</param>
    /// <returns>The full path, or an empty string when the path is empty</returns>
    private static string ResolveBuildFilePath(string buildFilePath, string itemPath)
    {
        if (string.IsNullOrWhiteSpace(itemPath))
        {
            return string.Empty;
        }

        var buildFileDirectory = Path.GetDirectoryName(Path.GetFullPath(buildFilePath)) ?? string.Empty;
        var expandedPath = itemPath.Replace("$(MSBuildThisFileDirectory)",
                                            buildFileDirectory + Path.DirectorySeparatorChar,
                                            StringComparison.OrdinalIgnoreCase)
                                   .Replace('\\', Path.DirectorySeparatorChar)
                                   .Replace('/', Path.DirectorySeparatorChar);

        return Path.GetFullPath(Path.IsPathRooted(expandedPath) ? expandedPath : Path.Combine(buildFileDirectory, expandedPath));
    }

    /// <summary>
    /// Reads the build properties MSBuild wrote into a project's generated analyzer configuration for the configuration
    /// this test assembly was built in, which builds the project as well
    /// </summary>
    /// <param name="projectName">Name of a project this test project references, or of this test project</param>
    /// <returns>The <c>build_property.*</c> entries, by key; for a key written twice, the last value</returns>
    private static Dictionary<string, string> ReadGeneratedBuildProperties(string projectName)
    {
        var configuration = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)).Parent?.Name;
        var intermediateDirectory = Path.Combine(RepositoryRoot.FindProjectDirectory(RepositoryRoot.Find(), projectName),
                                                 "obj",
                                                 configuration ?? string.Empty);
        var files = Directory.Exists(intermediateDirectory)
                        ? Directory.GetFiles(intermediateDirectory,
                                             $"{projectName}.GeneratedMSBuildEditorConfig.editorconfig",
                                             SearchOption.AllDirectories)
                        : [];

        Assert.HasCount(1, files, $"Expected one generated analyzer configuration of {projectName} under {intermediateDirectory}.");

        var properties = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var line in File.ReadLines(files[0]))
        {
            var separator = line.IndexOf('=', StringComparison.Ordinal);

            if (line.StartsWith("build_property.", StringComparison.Ordinal) && separator > 0)
            {
                properties[line[..separator].Trim()] = line[(separator + 1)..].Trim();
            }
        }

        return properties;
    }

    #endregion // Methods
}
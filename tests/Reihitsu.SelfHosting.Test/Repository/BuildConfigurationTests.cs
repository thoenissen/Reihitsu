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
/// them to every other project; and how it makes an unused <c>using</c> directive (IDE0005) fail the build of every
/// project and every file-based script app, from one owner of the setting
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
    /// File name of an MSBuild directory build file that holds properties
    /// </summary>
    private const string DirectoryBuildPropsFileName = "Directory.Build.props";

    /// <summary>
    /// Directory of the file-based script apps, relative to the repository root
    /// </summary>
    private const string ScriptsDirectoryName = "scripts";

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
        var settings = configuration.GetProperty("design").EnumerateObject().Select(property => $"{property.Name}={property.Value.GetRawText()}").ToList();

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
        var configurationItems = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => buildFile.Document.Descendants(buildFile.Document.Root.Name.Namespace + "AdditionalFiles")
                                                                                                              .Select(item => (Item: item, IncludePath: ResolveBuildFilePath(buildFile.Path, item.Attribute("Include")?.Value ?? string.Empty))))
                                                                   .Where(entry => string.Equals(entry.IncludePath, rootConfigurationPath, StringComparison.Ordinal))
                                                                   .ToList();
        var conditionedItems = configurationItems.Where(entry => entry.Item.AncestorsAndSelf().Any(element => element.Attribute("Condition") != null))
                                                 .ToList();

        // Assert
        Assert.HasCount(1, configurationItems, $"The root build files must add {rootConfigurationPath} as one AdditionalFiles item.");
        Assert.IsEmpty(conditionedItems, "The AdditionalFiles item of the root reihitsu.json must apply to every project and every configuration, so neither it nor an element around it may carry a condition.");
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
        var imports = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => buildFile.Document.Descendants(buildFile.Document.Root.Name.Namespace + "Import"))
                                                        .Select(import => import.Attribute("Project")?.Value ?? string.Empty)
                                                        .Where(project => project.Replace('\\', '/').EndsWith(PackageBuildFilePath, StringComparison.Ordinal))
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
        Assert.IsTrue(properties.ContainsKey("build_property.IsTestingPlatformApplication"), "build_property.IsTestingPlatformApplication is not visible to the analyzers.");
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
        Assert.IsTrue(properties.ContainsKey("build_property.IsTestingPlatformApplication"), "build_property.IsTestingPlatformApplication is not visible to the analyzers.");
        Assert.AreNotEqual("true", properties["build_property.IsTestProject"], true, "build_property.IsTestProject");
        Assert.AreNotEqual("true", properties["build_property.IsTestingPlatformApplication"], true, "build_property.IsTestingPlatformApplication");
    }

    /// <summary>
    /// Verifies that the root build files switch code-style enforcement on once, as <c>true</c>, and that neither the
    /// property nor an element around it carries a condition, so every project reports code-style options in every
    /// configuration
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
        Assert.IsFalse(IsConditioned(properties[0]), $"{EnforceCodeStyleProperty} must apply to every project and every configuration, so neither it nor an element around it may carry a condition.");
    }

    /// <summary>
    /// Verifies that no project file and no directory build file below <c>src</c> or <c>tests</c> sets code-style
    /// enforcement or documentation generation, so the root build files are the one owner of both and no project can
    /// switch the IDE0005 check off
    /// </summary>
    [TestMethod]
    public void ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var buildFiles = RepositoryRoot.GetProjectContainerDirectories(repositoryRoot)
                                       .SelectMany(directory => Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
                                       .Where(path => RepositoryRoot.IsInBuildOutputPath(path) == false)
                                       .Where(path => path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
                                                      || string.Equals(Path.GetFileName(path), DirectoryBuildPropsFileName, StringComparison.OrdinalIgnoreCase)
                                                      || string.Equals(Path.GetFileName(path), "Directory.Build.targets", StringComparison.OrdinalIgnoreCase))
                                       .ToList();

        // Act
        var violations = buildFiles.SelectMany(path => FindProperties(XDocument.Load(path), EnforceCodeStyleProperty, GenerateDocumentationProperty, DocumentationFileProperty).Select(property => $"{Path.GetRelativePath(repositoryRoot, path)}: {property.Name.LocalName}"))
                                   .ToList();

        // Assert
        Assert.IsNotEmpty(buildFiles, "No project file found below src or tests.");
        Assert.IsEmpty(violations, $"Build files that set code-style enforcement or documentation generation themselves: {string.Join(", ", violations)}");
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
        var documentationProperties = LoadRootBuildFiles(repositoryRoot).SelectMany(buildFile => FindProperties(buildFile.Document, GenerateDocumentationProperty, DocumentationFileProperty))
                                                                        .Where(SwitchesDocumentationOn)
                                                                        .ToList();

        // Act
        var configurationsWithoutDocumentation = configurations.Where(configuration => documentationProperties.Any(property => AppliesToConfiguration(property, configuration)) == false)
                                                               .ToList();

        // Assert
        Assert.IsNotEmpty(configurations, "Reihitsu.sln declares no solution configuration.");
        Assert.IsEmpty(configurationsWithoutDocumentation, $"Configurations the root build files build without documentation generation, and so without IDE0005: {string.Join(", ", configurationsWithoutDocumentation)}");
    }

    /// <summary>
    /// Verifies that the root <c>.editorconfig</c> sets the IDE0005 severity once, to <c>error</c>, in a section that
    /// matches every C# file, so an unused <c>using</c> directive fails the Debug and the Release build of every
    /// project
    /// </summary>
    [TestMethod]
    public void RootEditorConfigMakesUnusedUsingDirectiveAnErrorInEveryCSharpFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var entries = ReadEditorConfigEntries(Path.Combine(repositoryRoot, ".editorconfig")).Where(entry => string.Equals(entry.Key, UnusedUsingDirectiveSeverityKey, StringComparison.OrdinalIgnoreCase))
                                                                                            .ToList();

        // Assert
        Assert.HasCount(1, entries, $"The root .editorconfig must set {UnusedUsingDirectiveSeverityKey} once, in sections: {string.Join(", ", entries.Select(entry => $"[{entry.Section}]"))}");
        Assert.AreEqual("error", entries[0].Value, true, UnusedUsingDirectiveSeverityKey);
        Assert.IsTrue(MatchesEveryCSharpFile(entries[0].Section), $"The section [{entries[0].Section}] that sets {UnusedUsingDirectiveSeverityKey} does not match every C# file.");
    }

    /// <summary>
    /// Verifies that no <c>.editorconfig</c> below the repository root sets the IDE0005 severity or stops the lookup
    /// with <c>root = true</c>, so the severity of the root file reaches every C# file, the script apps' included
    /// </summary>
    [TestMethod]
    public void NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var rootEditorConfigPath = Path.GetFullPath(Path.Combine(repositoryRoot, ".editorconfig"));
        var nestedEditorConfigs = Directory.EnumerateFiles(repositoryRoot, ".editorconfig", SearchOption.AllDirectories)
                                           .Select(Path.GetFullPath)
                                           .Where(path => string.Equals(path, rootEditorConfigPath, StringComparison.Ordinal) == false)
                                           .Where(path => RepositoryRoot.IsInBuildOutputPath(path) == false)
                                           .Where(path => path.Contains($"{Path.DirectorySeparatorChar}.git{Path.DirectorySeparatorChar}", StringComparison.Ordinal) == false)
                                           .ToList();

        // Act
        var violations = nestedEditorConfigs.SelectMany(path => ReadEditorConfigEntries(path).Where(entry => string.Equals(entry.Key, UnusedUsingDirectiveSeverityKey, StringComparison.OrdinalIgnoreCase)
                                                                                                             || (entry.Section.Length == 0 && string.Equals(entry.Key, "root", StringComparison.OrdinalIgnoreCase)))
                                                                                             .Select(entry => $"{Path.GetRelativePath(repositoryRoot, path)}: {entry.Key} = {entry.Value}"))
                                            .ToList();

        // Assert
        Assert.IsEmpty(violations, $"Nested .editorconfig entries that override or cut off the root IDE0005 severity: {string.Join(", ", violations)}");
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
        var conditionedImports = importsByApp.Where(app => app.Imports.Any(import => IsConditioned(import.Element)))
                                             .Select(app => Path.GetRelativePath(repositoryRoot, app.Directory))
                                             .ToList();
        var importedFiles = importsByApp.SelectMany(app => app.Imports.Select(import => import.Path))
                                        .Distinct(StringComparer.Ordinal)
                                        .ToList();

        // Assert
        Assert.IsNotEmpty(appDirectories, "No file-based script app found under scripts.");
        Assert.IsEmpty(appsWithoutOneImport, $"Script apps whose {DirectoryBuildPropsFileName} does not import exactly one file: {string.Join(", ", appsWithoutOneImport)}");
        Assert.IsEmpty(conditionedImports, $"Script apps whose import carries a condition: {string.Join(", ", conditionedImports)}");
        Assert.HasCount(1, importedFiles, $"The script apps must import one shared file, but import: {string.Join(", ", importedFiles)}");
        Assert.AreEqual(Path.GetFullPath(Path.Combine(repositoryRoot, ScriptsDirectoryName)), Path.GetDirectoryName(importedFiles[0]), "The shared file must lie directly under scripts, outside every app's directory.");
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
    /// Verifies that no script app sets code-style enforcement or documentation generation itself, neither in its
    /// directory build file nor through a <c>#:property</c> line, so the shared file is the one owner for the scripts
    /// </summary>
    [TestMethod]
    public void ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var appDirectories = FindScriptAppDirectories(repositoryRoot);
        var ownedProperties = new[] { EnforceCodeStyleProperty, GenerateDocumentationProperty, DocumentationFileProperty };

        // Act
        var buildFileViolations = appDirectories.Select(directory => Path.Combine(directory, DirectoryBuildPropsFileName))
                                                .Where(File.Exists)
                                                .SelectMany(path => FindProperties(XDocument.Load(path), ownedProperties).Select(property => $"{Path.GetRelativePath(repositoryRoot, path)}: {property.Name.LocalName}"));
        var directiveViolations = appDirectories.SelectMany(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.TopDirectoryOnly))
                                                .SelectMany(path => File.ReadLines(path)
                                                                        .Select(line => line.Trim())
                                                                        .Where(line => line.StartsWith("#:property", StringComparison.Ordinal)
                                                                                       && ownedProperties.Any(property => line.Contains(property, StringComparison.OrdinalIgnoreCase)))
                                                                        .Select(line => $"{Path.GetRelativePath(repositoryRoot, path)}: {line}"));
        var violations = buildFileViolations.Concat(directiveViolations)
                                            .ToList();

        // Assert
        Assert.IsNotEmpty(appDirectories, "No file-based script app found under scripts.");
        Assert.IsEmpty(violations, $"Script apps that set code-style enforcement or documentation generation themselves: {string.Join(", ", violations)}");
    }

    #endregion // Tests

    #region Methods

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
                       .All(condition => string.Equals(string.Concat(condition.Where(character => char.IsWhiteSpace(character) == false)).Replace('"', '\''), expectedCondition, StringComparison.OrdinalIgnoreCase));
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
               && pattern[3..^1].Split(',').Any(extension => string.Equals(extension.Trim(), "cs", StringComparison.Ordinal));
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
    /// Resolves an item path written in a root build file to a full path, expanding <c>$(MSBuildThisFileDirectory)</c>
    /// to the build file's directory and reading a relative path from that directory, as MSBuild does
    /// </summary>
    /// <param name="buildFilePath">Path of the build file the item is written in</param>
    /// <param name="itemPath">The item's path as written</param>
    /// <returns>The full path, or an empty string when the path is empty</returns>
    private static string ResolveBuildFilePath(string buildFilePath, string itemPath)
    {
        if (string.IsNullOrWhiteSpace(itemPath))
        {
            return string.Empty;
        }

        var buildFileDirectory = Path.GetDirectoryName(Path.GetFullPath(buildFilePath)) ?? string.Empty;
        var expandedPath = itemPath.Replace("$(MSBuildThisFileDirectory)", buildFileDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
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
        var intermediateDirectory = Path.Combine(RepositoryRoot.FindProjectDirectory(RepositoryRoot.Find(), projectName), "obj", configuration ?? string.Empty);
        var files = Directory.Exists(intermediateDirectory)
                        ? Directory.GetFiles(intermediateDirectory, $"{projectName}.GeneratedMSBuildEditorConfig.editorconfig", SearchOption.AllDirectories)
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
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the <c>--config</c> option of <see cref="CodeFixRunCommand"/>: the file it names is the Reihitsu configuration
/// file of every fixture's project, whatever its own name is, in the code-fix mode and in the diagnostics-only mode
/// </summary>
[TestClass]
public sealed class CodeFixRunCommandConfigurationTests
{
    #region Constants

    /// <summary>
    /// The option under test
    /// </summary>
    private const string ConfigurationOption = "--config";

    /// <summary>
    /// The option that selects the diagnostics-only mode
    /// </summary>
    private const string DiagnosticsOnlyOption = "--diagnostics-only";

    /// <summary>
    /// Diagnostic ID of the copyright header rule, whose analyzer and code fix read the header from the configuration file
    /// </summary>
    private const string HeaderDiagnosticId = "RH8402";

    /// <summary>
    /// A configuration with a copyright header of three lines
    /// </summary>
    private const string HeaderConfiguration = """
                                               {
                                                 "copyright": {
                                                   "copyrightText": "// <copyright file=\"{fileName}\" company=\"{company}\">\n// Copyright (c) {company}.\n// </copyright>",
                                                   "company": "Example"
                                                 }
                                               }
                                               """;

    /// <summary>
    /// A file without a copyright header
    /// </summary>
    private const string SourceWithoutHeader = "namespace N;\n\nclass C\n{\n}\n";

    /// <summary>
    /// The configured header of a file named <c>C.cs</c>
    /// </summary>
    private const string Header = "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the code fix writes the header of the given file under both line endings, whatever the file's name is and
    /// wherever the option stands among the arguments, and that neither the fixture nor the configuration file changes
    /// </summary>
    /// <param name="fileName">Name of the configuration file</param>
    /// <param name="optionFirst">Whether the option stands in front of the diagnostic ID</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("reihitsu.json", false)]
    [DataRow("reihitsu.json", true)]
    [DataRow("header.json", false)]
    public async Task ExecuteAsyncFixesTheHeaderOfTheGivenConfiguration(string fileName, bool optionFirst)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var sourcePath = fixture.CreateFile("fixtures/C.cs", SourceWithoutHeader);
            var configurationPath = fixture.CreateFile($"configuration/{fileName}", HeaderConfiguration);
            var directory = Path.GetDirectoryName(sourcePath);

            string[] arguments = optionFirst
                                     ? [ConfigurationOption, configurationPath, HeaderDiagnosticId, directory]
                                     : [HeaderDiagnosticId, directory, ConfigurationOption, configurationPath];

            // Act
            var (exitCode, output, error) = await RunAsync(arguments);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            AssertHeaderIsWritten(output);
            Assert.AreEqual(SourceWithoutHeader, await File.ReadAllTextAsync(sourcePath, TestContext.CancellationToken));
            Assert.AreEqual(HeaderConfiguration, await File.ReadAllTextAsync(configurationPath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that a relative path of the configuration file is resolved against the working directory
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncResolvesTheConfigurationAgainstTheWorkingDirectory()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var directory = Path.GetDirectoryName(fixture.CreateFile("fixtures/C.cs", SourceWithoutHeader));
            var configurationPath = fixture.CreateFile("reihitsu.json", HeaderConfiguration);

            // Act
            var (exitCode, output, error) = await RunAsync([
                                                               HeaderDiagnosticId,
                                                               directory,
                                                               ConfigurationOption,
                                                               Path.GetRelativePath(Environment.CurrentDirectory, configurationPath)
                                                           ]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            AssertHeaderIsWritten(output);
        }
    }

    /// <summary>
    /// Verifies that a file that starts with the configured header has no diagnostic
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsNoDiagnosticForAFileWithTheConfiguredHeader()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var directory = Path.GetDirectoryName(fixture.CreateFile("fixtures/C.cs", Header + SourceWithoutHeader));
            var configurationPath = fixture.CreateFile("reihitsu.json", HeaderConfiguration);

            // Act
            var (exitCode, output, error) = await RunAsync([HeaderDiagnosticId, directory, ConfigurationOption, configurationPath]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("== C.cs [LF] == no-diagnostic", output);
            Assert.Contains("== C.cs [CRLF] == no-diagnostic", output);
        }
    }

    /// <summary>
    /// Verifies that without the option no configuration is read, also when a configuration file lies among the fixtures
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncWithoutTheOptionReadsNoConfiguration()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", SourceWithoutHeader);
            fixture.CreateFile("reihitsu.json", HeaderConfiguration);

            // Act
            var (exitCode, output, error) = await RunAsync([HeaderDiagnosticId, fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("== C.cs [LF] == no-diagnostic", output);
            Assert.Contains("== C.cs [CRLF] == no-diagnostic", output);
        }
    }

    /// <summary>
    /// Verifies that the diagnostics-only mode lists the diagnostics of each rule that reports nothing without the
    /// configuration file, under both line endings. A diagnostic located in the configuration file names that file as the
    /// analyzers know it, not the fixture and not the path of the option
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="configuration">Text of the configuration file</param>
    /// <param name="expectedLocation">The expected location at the start of the listing's line</param>
    /// <param name="messageArgument">The argument of the rule's message, or <see langword="null"/> for a message without one</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("RH8402", HeaderConfiguration, "C.cs(1,1)-(1,1)", null)]
    [DataRow("RH4009", "{ \"naming\": { \"allowedNamespaceDeclarations\": [\"Allowed\"] } }", "C.cs(1,11)-(1,12)", null)]
    [DataRow("RH0001", "{\n  \"copyright\": 1\n}\n", "reihitsu.json(2,16)-(2,17)", "The 'copyright' section must be a JSON object.")]
    public async Task ExecuteAsyncListsTheDiagnosticsThatNeedTheConfiguration(string diagnosticId,
                                                                              string configuration,
                                                                              string expectedLocation,
                                                                              string messageArgument)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var directory = Path.GetDirectoryName(fixture.CreateFile("fixtures/C.cs", SourceWithoutHeader));
            var configurationPath = fixture.CreateFile("settings.json", configuration);

            // Act
            var (exitCode, output, error) = await RunAsync([DiagnosticsOnlyOption, diagnosticId, directory, ConfigurationOption, configurationPath]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);
            var expectedDiagnostic = $"{expectedLocation}: {diagnosticId}: {GetMessage(diagnosticId, messageArgument)}";

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("== C.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== C.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == expectedDiagnostic), output);
        }
    }

    /// <summary>
    /// Verifies that the option without a value and the option given twice are argument errors, reported with the usage text
    /// before the fixture directory is read
    /// </summary>
    /// <param name="options">The arguments behind the fixture directory</param>
    /// <param name="expectedMessage">The expected first line of standard error</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(new[] { "--config" }, "apply-fix: missing value for --config.")]
    [DataRow(new[] { "--config", "a.json", "--config", "b.json" }, "apply-fix: --config may only be specified once.")]
    [DataRow(new[] { "--config", "a.json", "--config" }, "apply-fix: --config may only be specified once.")]
    public async Task ExecuteAsyncInvalidConfigurationArgumentsReturnError(string[] options, string expectedMessage)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            // Act
            var (exitCode, output, error) = await RunAsync([HeaderDiagnosticId, Path.Combine(fixture.Path, "does-not-exist"), .. options]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.StartsWith($"{expectedMessage}{Environment.NewLine}usage: apply-fix ", error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that a configuration file that does not exist fails before any fixture runs, in both modes, instead of reading
    /// as a fixture without a diagnostic
    /// </summary>
    /// <param name="diagnosticsOnly">Whether the diagnostics-only mode is selected</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task ExecuteAsyncMissingConfigurationFileReturnsError(bool diagnosticsOnly)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var missingPath = Path.Combine(fixture.Path, "missing.json");

            fixture.CreateFile("C.cs", SourceWithoutHeader);

            string[] arguments = [HeaderDiagnosticId, fixture.Path, ConfigurationOption, missingPath];

            // Act
            var (exitCode, output, error) = await RunAsync(diagnosticsOnly ? [.. arguments, DiagnosticsOnlyOption] : arguments);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual($"apply-fix: configuration file not found: {missingPath}{Environment.NewLine}", error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that behind a literal <c>--</c> the option name is the fixture directory
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncConfigAfterDoubleDashIsTheFixtureDirectory()
    {
        // Act
        var (exitCode, output, error) = await RunAsync([HeaderDiagnosticId, "--", ConfigurationOption]);

        // Assert
        Assert.AreEqual(ExitCodes.Error, exitCode);
        Assert.AreEqual($"apply-fix: fixture directory not found: {ConfigurationOption}{Environment.NewLine}", error);
        Assert.AreEqual(string.Empty, output);
    }

    /// <summary>
    /// Returns the message of a rule, read from its analyzer's descriptor so the tests follow its resource text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="argument">The argument of the message; not used by a message without one</param>
    /// <returns>The message</returns>
    private static string GetMessage(string diagnosticId, string argument)
    {
        Assert.IsTrue(CodeFixTargetResolver.TryResolveAnalyzers(diagnosticId, out var analyzers, out var error), error);

        var descriptor = analyzers.SelectMany(analyzer => analyzer.SupportedDiagnostics)
                                  .First(supported => supported.Id == diagnosticId);

        return string.Format(CultureInfo.InvariantCulture, descriptor.MessageFormat.ToString(CultureInfo.InvariantCulture), argument);
    }

    /// <summary>
    /// Verifies that both arms of the fixture end as fixed after one action, with the header in front of the first line
    /// </summary>
    /// <param name="output">Standard output of the run</param>
    private static void AssertHeaderIsWritten(string output)
    {
        var addedLines = "+// <copyright file=\"C.cs\" company=\"Example\">\n+// Copyright (c) Example.\n+// </copyright>\n namespace N;\n";
        var normalized = output.Replace("\r\n", "\n", StringComparison.Ordinal);

        Assert.Contains("== C.cs [LF] == fixed (1 action(s), 1 iteration(s))\n", normalized);
        Assert.Contains("== C.cs [CRLF] == fixed (1 action(s), 1 iteration(s))\n", normalized);
        Assert.HasCount(3, normalized.Split(addedLines), output);
    }

    /// <summary>
    /// Runs the command and captures its streams
    /// </summary>
    /// <param name="arguments">The command arguments</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await CodeFixRunCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}
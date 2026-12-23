using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the arguments of <see cref="CompileFixtureCommand"/>: its one fixture path, <c>--help</c>, <c>--</c>, and
/// <c>--lang-version</c>, which takes the values <c>reihitsu-format</c> accepts, resolves them as <c>reihitsu-format</c> does,
/// and sets the language version every fixture is compiled under
/// </summary>
[TestClass]
public sealed class CompileFixtureCommandArgumentTests
{
    #region Constants

    /// <summary>
    /// A method whose non-verbatim interpolation holds an object creation written onto several lines, which parses under every
    /// version but compiles only from C# 11 on (CS8967 before)
    /// </summary>
    private const string MultiLineHoleSource = "class P\n{\n    public int A;\n    public int B;\n}\n\nclass C\n{\n    string M()\n    {\n        var a = $\"a {new P\n             {\n                 A = 1,\n                 B = 2\n             }.A} b\";\n\n        return a;\n    }\n}\n";

    /// <summary>
    /// A type without an entry point that compiles under every version
    /// </summary>
    private const string CompilingSource = "internal class Sample\n{\n}\n";

    /// <summary>
    /// The error ID of a line break inside a non-verbatim interpolation hole before C# 11
    /// </summary>
    private const string MultiLineHoleErrorId = "error CS8967: ";

    /// <summary>
    /// The first line of the usage text
    /// </summary>
    private const string UsageLine = "usage: compile-fixture <fixture-file-or-directory> [--lang-version <version>]";

    /// <summary>
    /// The second line of the usage text
    /// </summary>
    private const string HelpLine = "       compile-fixture --help";

    /// <summary>
    /// The example message of an invalid value
    /// </summary>
    private const string ExpectedVersionHint = "Expected a C# language version such as 12, 12.0, latest, or preview.";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that under a version before C# 11 the fixture is compiled for that version and reports its error, wherever
    /// the option stands among the arguments
    /// </summary>
    /// <param name="value">The language version value</param>
    /// <param name="optionFirst">Whether the option stands in front of the fixture path</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("10", false)]
    [DataRow("10", true)]
    [DataRow("10.0", false)]
    public async Task ExecuteAsyncBeforeCSharp11ReportsTheErrorOfThatVersion(string value, bool optionFirst)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", MultiLineHoleSource);

            string[] arguments = optionFirst
                                     ? ["--lang-version", value, path]
                                     : [path, "--lang-version", value];

            // Act
            var (exitCode, output, error) = await RunAsync(arguments);

            // Assert
            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.Contains(MultiLineHoleErrorId, output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that from C# 11 on the same fixture compiles
    /// </summary>
    /// <param name="value">The language version value</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("11")]
    [DataRow("latest")]
    public async Task ExecuteAsyncFromCSharp11CompilesTheFixture(string value)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", MultiLineHoleSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--lang-version", value]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("== D.cs == compiles", output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that without the option the fixture is compiled for the newest supported version
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncWithoutLangVersionCompilesForTheNewestVersion()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", MultiLineHoleSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.DoesNotContain(MultiLineHoleErrorId, output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that a value newer than the newest supported version is lowered to that version with a warning on standard
    /// error, and the fixture still compiles
    /// </summary>
    /// <param name="value">The language version value, which the warning quotes as written</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("preview")]
    [DataRow("PREVIEW")]
    public async Task ExecuteAsyncLowersPreviewToTheNewestVersionWithAWarning(string value)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", MultiLineHoleSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--lang-version", value]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("== D.cs == compiles", output);
            Assert.AreEqual($"compile-fixture: Warning: C# language version '{value}' is newer than the newest supported version 15.0; compiling for 15.0.{Environment.NewLine}",
                            error);
        }
    }

    /// <summary>
    /// Verifies that a value that is not a C# language version is an argument error that compiles nothing
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAnInvalidLangVersion()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--lang-version", "banana"]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(ArgumentError($"compile-fixture: invalid value for --lang-version: 'banana'. {ExpectedVersionHint}"), error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that the option without a value is an argument error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAMissingLangVersionValue()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--lang-version"]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(ArgumentError("compile-fixture: missing value for --lang-version."), error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that a repeated option is an argument error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsARepeatedLangVersion()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--lang-version", "10", "--lang-version", "11"]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.AreEqual(ArgumentError("compile-fixture: --lang-version may only be specified once."), error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that usage is printed on request to standard output without compiling anything
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncHelpPrintsUsageAtSuccessExitCode()
    {
        // Act
        var (exitCode, output, error) = await RunAsync(["--help"]);

        // Assert
        Assert.AreEqual(ExitCodes.Success, exitCode);
        Assert.AreEqual(UsageLine + "\n" + HelpLine + "\n", output.Replace("\r\n", "\n", StringComparison.Ordinal));
        Assert.AreEqual(string.Empty, error);
    }

    /// <summary>
    /// Verifies that a missing fixture path is an argument error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAMissingFixturePathArgument()
    {
        // Act
        var (exitCode, output, error) = await RunAsync([]);

        // Assert
        Assert.AreEqual(ExitCodes.Error, exitCode);
        Assert.Contains("compile-fixture: expected one fixture file or directory.", error);
        Assert.Contains(UsageLine, error);
        Assert.AreEqual(string.Empty, output);
    }

    /// <summary>
    /// Verifies that a second fixture path is an argument error that compiles neither
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsASecondFixturePath()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var first = fixture.CreateFile("A.cs", CompilingSource);
            var second = fixture.CreateFile("B.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([first, second]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("compile-fixture: expected exactly one fixture file or directory.", error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that an unknown option is an argument error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAnUnknownOption()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path, "--bogus"]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("compile-fixture: unknown argument '--bogus'.", error);
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that after a literal <c>--</c> an argument that looks like an option is taken as the fixture path rather than
    /// as that option
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncTreatsAnOptionLikeArgumentAfterDoubleDashAsTheFixturePath()
    {
        // Act
        var (exitCode, output, error) = await RunAsync(["--", "--help"]);

        // Assert
        Assert.AreEqual(ExitCodes.Error, exitCode);
        Assert.Contains("compile-fixture: fixture not found: --help", error);
        Assert.DoesNotContain(UsageLine, output);
    }

    /// <summary>
    /// Builds the standard error of an argument error: the message, followed by the usage text
    /// </summary>
    /// <param name="message">The message</param>
    /// <returns>The expected standard error</returns>
    private static string ArgumentError(string message)
    {
        return $"{message}{Environment.NewLine}{UsageLine}{Environment.NewLine}{HelpLine}{Environment.NewLine}";
    }

    /// <summary>
    /// Runs the command and captures its exit code and both streams
    /// </summary>
    /// <param name="arguments">Command arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await CompileFixtureCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}
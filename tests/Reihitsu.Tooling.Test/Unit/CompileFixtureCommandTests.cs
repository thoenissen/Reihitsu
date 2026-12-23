using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="CompileFixtureCommand"/>: it compiles every fixture, each in its own project, prints each fixture's
/// compiler errors — never its warnings — under the fixture's relative path, and exits non-zero when any fixture has an error
/// </summary>
[TestClass]
public sealed class CompileFixtureCommandTests
{
    #region Constants

    /// <summary>
    /// A type without an entry point that compiles
    /// </summary>
    private const string CompilingSource = "internal class Sample\n{\n    internal int M()\n    {\n        return 1;\n    }\n}\n";

    /// <summary>
    /// A type whose field refers to an unknown type (CS0246 at line 3, column 13)
    /// </summary>
    private const string UnknownTypeSource = "internal class Sample\n{\n    private Missing _field;\n}\n";

    /// <summary>
    /// A type with a declaration error ahead of a parse error: its field refers to an unknown type (CS0246 at line 3,
    /// column 13), and a later field declaration lacks its semicolon (CS1002 at line 5, column 19). The compiler reports the
    /// parse error first, so only a command that orders the errors prints them in source order
    /// </summary>
    private const string DeclarationErrorBeforeParseErrorSource = "internal class Sample\n{\n    private Missing _field;\n\n    private int _x\n}\n";

    /// <summary>
    /// A type whose field declaration lacks its semicolon (CS1002 at line 3, column 23), so it does not parse
    /// </summary>
    private const string MissingSemicolonSource = "internal class Sample\n{\n    private int _field\n}\n";

    /// <summary>
    /// A method with an unused local variable, which is a warning (CS0168) and no error
    /// </summary>
    private const string WarningOnlySource = "internal class Sample\n{\n    internal void M()\n    {\n        int unused;\n    }\n}\n";

    /// <summary>
    /// A type that uses a generic collection and a LINQ extension method, which need the framework references
    /// </summary>
    private const string FrameworkReferenceSource = "using System.Collections.Generic;\nusing System.Linq;\n\ninternal class Sample\n{\n    internal int M(List<int> values) => values.Sum();\n}\n";

    /// <summary>
    /// The error line prefix of <see cref="UnknownTypeSource"/> compiled as <c>D.cs</c>
    /// </summary>
    private const string UnknownTypeErrorPrefix = "D.cs(3,13): error CS0246: ";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a fixture file that compiles is reported as compiling, prints no error, and exits with success
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsACompilingFixtureFileAtSuccessExitCode()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("== D.cs == compiles\n", Normalize(output));
            Assert.DoesNotContain(": error ", output);
            Assert.Contains("COMPILE-FIXTURE: 1 fixture(s) — 1 compiled, 0 with errors", output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that a fixture file with a compile error prints the error with its position, ID, and message under the
    /// fixture's name, and exits with the compile-error exit code
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncPrintsTheCompileErrorOfANonCompilingFixtureFile()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", UnknownTypeSource);

            // Act
            var (exitCode, output, error) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.Contains("== D.cs == 1 error(s)\n" + UnknownTypeErrorPrefix, Normalize(output));
            Assert.Contains("'Missing'", output);
            Assert.Contains("COMPILE-FIXTURE: 1 fixture(s) — 0 compiled, 1 with errors", output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that a fixture that does not parse is a non-compiling fixture, not a failure to run: its parse error is
    /// printed like a compile error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncPrintsTheParseErrorOfAFixtureThatDoesNotParse()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", MissingSemicolonSource);

            // Act
            var (exitCode, output, _) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.Contains("D.cs(3,23): error CS1002: ", output);
        }
    }

    /// <summary>
    /// Verifies that every error of a fixture is printed, one line each, in source order, and counted in its header
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", DeclarationErrorBeforeParseErrorSource);

            // Act
            var (exitCode, output, _) = await RunAsync([path]);

            // Assert
            var errorLines = Normalize(output).Split('\n')
                                              .Where(line => line.Contains(": error ", StringComparison.Ordinal))
                                              .Select(line => line[..line.IndexOf(": error ", StringComparison.Ordinal)])
                                              .ToArray();

            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.Contains("== D.cs == 2 error(s)\nD.cs(3,13): error CS0246: ", Normalize(output));
            Assert.AreSequenceEqual(new[] { "D.cs(3,13)", "D.cs(5,19)" }, errorLines);
            Assert.Contains("D.cs(5,19): error CS1002: ", output);
        }
    }

    /// <summary>
    /// Verifies that a warning neither fails the fixture nor is printed
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncDoesNotPrintOrFailOnAWarning()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", WarningOnlySource);

            // Act
            var (exitCode, output, _) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("== D.cs == compiles\n", Normalize(output));
            Assert.DoesNotContain("CS0168", output);
            Assert.DoesNotContain("warning", output);
        }
    }

    /// <summary>
    /// Verifies that a fixture compiles against the framework references, so a generic collection and a LINQ call resolve
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCompilesAgainstTheFrameworkReferences()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", FrameworkReferenceSource);

            // Act
            var (exitCode, output, _) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("== D.cs == compiles\n", Normalize(output));
        }
    }

    /// <summary>
    /// Verifies that a fixture written with CRLF line endings reports its error at the same line and column as under LF
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsTheSamePositionForACarriageReturnLineFeedFixture()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var path = fixture.CreateFile("D.cs", UnknownTypeSource.Replace("\n", "\r\n", StringComparison.Ordinal));

            // Act
            var (exitCode, output, _) = await RunAsync([path]);

            // Assert
            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.Contains(UnknownTypeErrorPrefix, output);
        }
    }

    /// <summary>
    /// Verifies that a directory argument compiles every C# file below it, nested directories included, under forward-slash
    /// relative paths, ignores non-C# files, and exits non-zero when one fixture has an error
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCompilesEveryFixtureBelowADirectory()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", CompilingSource);
            fixture.CreateFile(Path.Combine("nested", "B.cs"), UnknownTypeSource);
            fixture.CreateFile("notes.txt", "not a fixture");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            var normalized = Normalize(output);
            var first = normalized.IndexOf("== A.cs == compiles\n", StringComparison.Ordinal);
            var second = normalized.IndexOf("== nested/B.cs == 1 error(s)\nnested/B.cs(3,13): error CS0246: ", StringComparison.Ordinal);

            Assert.AreEqual(ExitCodes.CompileErrors, exitCode);
            Assert.IsGreaterThanOrEqualTo(0, first);
            Assert.IsGreaterThan(first, second);
            Assert.DoesNotContain("notes.txt", output);
            Assert.Contains("COMPILE-FIXTURE: 2 fixture(s) — 1 compiled, 1 with errors", output);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that the fixtures of a directory are compiled and reported in ordinal path order: upper-case names sort
    /// ahead of every lower-case one, which a culture-aware or case-insensitive order, the creation order, and its reverse
    /// all place differently, and five names leave an unsorted file-system order little chance to match by accident
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsTheFixturesOfADirectoryInOrdinalPathOrder()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("a.cs", CompilingSource);
            fixture.CreateFile("c.cs", CompilingSource);
            fixture.CreateFile("e.cs", CompilingSource);
            fixture.CreateFile("B.cs", CompilingSource);
            fixture.CreateFile("D.cs", CompilingSource);

            // Act
            var (exitCode, output, _) = await RunAsync([fixture.Path]);

            // Assert
            var headers = Normalize(output).Split('\n')
                                           .Where(line => line.StartsWith("== ", StringComparison.Ordinal))
                                           .ToArray();

            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.AreSequenceEqual(new[]
                                    {
                                        "== B.cs == compiles",
                                        "== D.cs == compiles",
                                        "== a.cs == compiles",
                                        "== c.cs == compiles",
                                        "== e.cs == compiles"
                                    },
                                    headers);
        }
    }

    /// <summary>
    /// Verifies that a directory whose fixtures all compile exits with success
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsADirectoryOfCompilingFixturesAtSuccessExitCode()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", CompilingSource);
            fixture.CreateFile("B.cs", FrameworkReferenceSource.Replace("Sample", "Other", StringComparison.Ordinal));

            // Act
            var (exitCode, output, _) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.Contains("COMPILE-FIXTURE: 2 fixture(s) — 2 compiled, 0 with errors", output);
        }
    }

    /// <summary>
    /// Verifies that every fixture is compiled in its own project, so two fixtures declaring the same type do not collide
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCompilesEachFixtureInItsOwnProject()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", CompilingSource);
            fixture.CreateFile("B.cs", CompilingSource);

            // Act
            var (exitCode, output, _) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode);
            Assert.DoesNotContain("CS0101", output);
            Assert.Contains("COMPILE-FIXTURE: 2 fixture(s) — 2 compiled, 0 with errors", output);
        }
    }

    /// <summary>
    /// Verifies that a path that names neither a file nor a directory is a failure to run, not a compile result
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsAMissingFixturePath()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            var missing = Path.Combine(fixture.Path, "missing.cs");

            // Act
            var (exitCode, output, error) = await RunAsync([missing]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains($"compile-fixture: fixture not found: {missing}", error);
            Assert.DoesNotContain("COMPILE-FIXTURE:", output);
        }
    }

    /// <summary>
    /// Verifies that a directory without a C# file is a failure to run, so it never reads as a clean result
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRejectsADirectoryWithoutAFixture()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("notes.txt", "not a fixture");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("compile-fixture: no C# fixture found under ", error);
            Assert.DoesNotContain("COMPILE-FIXTURE:", output);
        }
    }

    /// <summary>
    /// Normalizes CRLF to LF, so a line-anchored assertion holds whatever line ending the writer used
    /// </summary>
    /// <param name="text">Text to normalize</param>
    /// <returns>The text with LF line endings</returns>
    private static string Normalize(string text)
    {
        return text.Replace("\r\n", "\n", StringComparison.Ordinal);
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
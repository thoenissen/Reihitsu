using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for what <see cref="TriviaFreeCommand"/> measures in a corpus: a file passes when formatting it without comments
/// gives the same text as formatting its tokens re-emitted with only the separators the lexer needs; comments, and
/// <c>#region</c>/<c>#endregion</c> in a file that has no other directive, are removed first; a file with any other directive
/// is reported separately; and the files the CLI skips are not measured
/// </summary>
[TestClass]
public sealed class TriviaFreeCommandMeasurementTests
{
    #region Constants

    /// <summary>
    /// A file of using directives only, which formats to the same text from its trivia-free form
    /// </summary>
    private const string PassingSource = "using System;\nusing System.IO;\n";

    /// <summary>
    /// An enum with an authored blank line between two members. The formatter keeps that blank line in the written file and
    /// does not insert it into the trivia-free form <c>enum E{A,B}</c>, so the two outputs differ in one gap by a missing
    /// blank line, which the measurement does not accept, as it accepts one only between statements, switch-expression arms,
    /// and collection elements. Should the formatter start to decide this gap, the test needs another gap the formatter keeps
    /// as written and the measurement does not accept.
    /// </summary>
    private const string DifferingSource = "enum E\n{\n    A,\n\n    B\n}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a file whose trivia-free form formats to the same text passes, under LF and CRLF
    /// </summary>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ExecuteAsyncPassesAFileWhoseTriviaFreeFormFormatsToTheSameText(string lineEnding)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource.Replace("\n", lineEnding, StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("measured: 1", output);
            Assert.Contains("passed: 1 / 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that a file whose trivia-free form formats differently fails, ends the measurement at the success exit code,
    /// and is reported with the kind of the differing gap, the file, and an example of the trivia-free input
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsADifferingGapWithItsKindFileAndExample()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", DifferingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 0 / 1", output);
            Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 0 accepted gaps", output);
            Assert.Contains("blank-missing in EnumDeclaration", output);
            Assert.Contains("C.cs", output);
            Assert.Contains("trivia-free input:\n        ,B\n", output);
        }
    }

    /// <summary>
    /// Verifies that the pass rate counts passing and differing files together, and is written with a period as the decimal
    /// separator whatever the current culture
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncWritesThePassRateIndependentlyOfTheCurrentCulture()
    {
        // Arrange
        var culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            using (var fixture = new TemporaryDirectoryFixture())
            {
                fixture.CreateFile("A.cs", PassingSource);
                fixture.CreateFile("C.cs", DifferingSource);

                // Act
                var (exitCode, output, error) = await RunAsync([fixture.Path]);

                // Assert
                Assert.AreEqual(ExitCodes.Success, exitCode, error);
                Assert.Contains("passed: 1 / 2", output);
                Assert.Contains("TRIVIA-FREE: 1 / 2 passed (50.0 %)", output);
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    /// <summary>
    /// Verifies that comments are removed before both outputs are formatted, so a file that differs from its trivia-free form
    /// only by comments passes: a comment on its own line, at the end of a line, and between two tokens on one line, where its
    /// removal leaves one space so the tokens stay apart; each of the four comment kinds, the single-line and the multi-line
    /// documentation comment included
    /// </summary>
    /// <param name="source">The written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("using System;\n// Note\nusing System.IO;\n")]
    [DataRow("using System; // Note\nusing System.IO;\n")]
    [DataRow("using System;\n/* Note */\nusing System.IO;\n")]
    [DataRow("using System;\n/// <summary>\n/// Note\n/// </summary>\nusing System.IO;\n")]
    [DataRow("using System;\n/** <summary>Note</summary> */\nusing System.IO;\n")]
    [DataRow("class C\n{\n    int/* c */x;\n}\n")]
    public async Task ExecuteAsyncRemovesCommentsBeforeFormatting(string source)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", source);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("measured: 1", output);
            Assert.Contains("passed: 1 / 1", output);
        }
    }

    /// <summary>
    /// Verifies that in a file whose only directives are <c>#region</c> and <c>#endregion</c> they are removed with the
    /// comments and the file is measured
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRemovesRegionsOfAFileWithoutOtherDirectivesAndMeasuresIt()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", "#region Usings\n\nusing System;\nusing System.IO;\n\n#endregion // Usings\n");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("excluded for directives: 0", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("passed: 1 / 1", output);
        }
    }

    /// <summary>
    /// Verifies that a file with a directive other than <c>#region</c>/<c>#endregion</c> is not measured but reported
    /// separately by its path, also when it holds regions too
    /// </summary>
    /// <param name="source">The written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("#pragma warning disable CS0105\nusing System;\nusing System.IO;\n")]
    [DataRow("#nullable enable\nusing System;\nusing System.IO;\n")]
    [DataRow("#if DEBUG\nusing System;\n#endif\nusing System.IO;\n")]
    [DataRow("#region Usings\n\nusing System;\n\n#endregion // Usings\n\n#nullable enable\n\nusing System.IO;\n")]
    public async Task ExecuteAsyncReportsAFileWithOtherDirectivesSeparately(string source)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("Directives.cs", source);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("excluded for directives: 1", output);
            Assert.Contains("Directives.cs", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that files below <c>bin/</c> or <c>obj/</c> and files with a generated-file name are not counted, as the CLI
    /// leaves them out
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncLeavesOutTheFilesTheCliSkips()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("bin/B.cs", DifferingSource);
            fixture.CreateFile("Sub/obj/C.cs", DifferingSource);
            fixture.CreateFile("D.g.cs", DifferingSource);
            fixture.CreateFile("E.g.i.cs", DifferingSource);
            fixture.CreateFile("F.Designer.cs", DifferingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 1", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that a corpus that is itself a <c>bin</c> or <c>obj</c> directory, or lies below one, is measured, as the CLI
    /// formats a directory argument below or named like a build-output directory: only directories below the corpus root
    /// leave files out
    /// </summary>
    /// <param name="corpus">Path of the corpus relative to the temporary directory</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("bin")]
    [DataRow("obj")]
    [DataRow("bin/Corpus")]
    [DataRow("obj/Debug/Corpus")]
    public async Task ExecuteAsyncMeasuresACorpusInsideABuildOutputDirectory(string corpus)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile(Path.Combine(corpus, "A.cs"), PassingSource);
            fixture.CreateFile(Path.Combine(corpus, "Sub", "B.cs"), PassingSource);
            fixture.CreateFile(Path.Combine(corpus, "obj", "C.cs"), DifferingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([Path.Combine(fixture.Path, corpus)]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 2", output);
            Assert.Contains("measured: 2", output);
            Assert.Contains("TRIVIA-FREE: 2 / 2 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that files below directories whose names only contain, start with, or end with <c>bin</c> or <c>obj</c> are
    /// measured, as the CLI formats them: only a directory named exactly <c>bin</c> or <c>obj</c> leaves its files out
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncMeasuresFilesBelowDirectoriesThatOnlyResembleBuildOutputNames()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("binary/A.cs", PassingSource);
            fixture.CreateFile("cabin/B.cs", PassingSource);
            fixture.CreateFile("_obj/C.cs", PassingSource);
            fixture.CreateFile("objects/D.cs", PassingSource);
            fixture.CreateFile("bin.old/E.cs", PassingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 5", output);
            Assert.Contains("measured: 5", output);
            Assert.Contains("TRIVIA-FREE: 5 / 5 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that <c>bin</c> and <c>obj</c> directories in another casing are compared with the platform's path case
    /// sensitivity, as the CLI compares them: their files are left out on Windows and measured elsewhere
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncComparesBuildOutputDirectoriesWithThePlatformCasing()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("BIN/B.cs", PassingSource);
            fixture.CreateFile("Sub/Obj/C.cs", PassingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            var expectedCount = OperatingSystem.IsWindows() ? 1 : 3;

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains($"files: {expectedCount}", output);
            Assert.Contains($"measured: {expectedCount}", output);
        }
    }

    /// <summary>
    /// Verifies that generated-file names in another casing are left out, as the CLI compares the generated names
    /// case-insensitively
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncLeavesOutGeneratedFileNamesInOtherCasing()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("B.designer.cs", DifferingSource);
            fixture.CreateFile("C.G.cs", DifferingSource);
            fixture.CreateFile("D.G.I.cs", DifferingSource);
            fixture.CreateFile("E.Generated.cs", DifferingSource);
            fixture.CreateFile("temporarygeneratedfile_F.cs", DifferingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 1", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that files whose names end like a generated-file name without its leading dot, or hold the start of one behind
    /// other text, are measured, as the CLI formats them
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncMeasuresFileNamesThatOnlyResembleGeneratedNames()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Designer.cs", PassingSource);
            fixture.CreateFile("FormDesigner.cs", PassingSource);
            fixture.CreateFile("Log.cs", PassingSource);
            fixture.CreateFile("Big.i.cs", PassingSource);
            fixture.CreateFile("Regenerated.cs", PassingSource);
            fixture.CreateFile("MyTemporaryGeneratedFile_A.cs", PassingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 6", output);
            Assert.Contains("measured: 6", output);
            Assert.Contains("TRIVIA-FREE: 6 / 6 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that the <c>generated_code</c> setting of an <c>.editorconfig</c> is not read: a file it declares generated is measured,
    /// and one it declares not generated stays left out by its name
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncDoesNotReadTheGeneratedCodeSetting()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("B.g.cs", DifferingSource);
            fixture.CreateFile(".editorconfig", "[A.cs]\ngenerated_code = true\n\n[B.g.cs]\ngenerated_code = false\n");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 1", output);
            Assert.Contains("measured: 1", output);
        }
    }

    /// <summary>
    /// Verifies that a file the formatter skips as generated by its content is counted as skipped and not measured
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCountsAFileTheFormatterSkipsAsGenerated()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("Generated.cs", "// <auto-generated/>\n" + DifferingSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 2", output);
            Assert.Contains("skipped as generated: 1", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that a file the formatter skips for syntax errors is counted under that reason, not under another skip reason,
    /// and is not measured
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCountsAFileTheFormatterSkipsForSyntaxErrors()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("Broken.cs", "class C\n{\n    void M(\n}\n");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 2", output);
            Assert.Contains("skipped as generated: 0", output);
            Assert.Contains("skipped for syntax errors: 1", output);
            Assert.Contains("skipped for hidden code: 0", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
    }

    /// <summary>
    /// Verifies that a file the formatter skips because it holds code another build configuration hides is counted under that
    /// reason, not under another skip reason, and is not measured
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCountsAFileTheFormatterSkipsForHiddenCode()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("A.cs", PassingSource);
            fixture.CreateFile("Hidden.cs", "class C\n{\n#if true\n    /*\n#endif\n    */\n#endif\n    void M( ) { }\n}\n");

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("files: 2", output);
            Assert.Contains("skipped as generated: 0", output);
            Assert.Contains("skipped for syntax errors: 0", output);
            Assert.Contains("skipped for hidden code: 1", output);
            Assert.Contains("excluded for directives: 0", output);
            Assert.Contains("measured: 1", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %)", output);
        }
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
        var exitCode = await TriviaFreeCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}
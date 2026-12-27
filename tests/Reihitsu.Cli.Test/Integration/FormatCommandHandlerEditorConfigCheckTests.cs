using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using NSubstitute;

using Reihitsu.Cli.Abstractions;
using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.Integration;

/// <summary>
/// Tests the check of the <c>.editorconfig</c> files before a run on the real file system, with a file system that records every read
/// and write and can refuse the read of a file: one that applies to a selected file and cannot be read stops the run before any C#
/// file is read (CLI-029), reported together with the problems of the <c>reihitsu.json</c> files (CLI-027)
/// </summary>
[TestClass]
public class FormatCommandHandlerEditorConfigCheckTests
{
    #region Constants

    /// <summary>
    /// An unformatted class
    /// </summary>
    private const string UnformattedSource = "class C{ int x; }";

    /// <summary>
    /// A <c>reihitsu.json</c> with a problem, from the CLI-029 example
    /// </summary>
    private const string UnknownSection = """{ "layout": 1 }""";

    /// <summary>
    /// RH0001's description of the problem of <see cref="UnknownSection"/>
    /// </summary>
    private const string UnknownSectionProblem = "Unknown configuration section 'layout'.";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the CLI-029 example in every mode: an unreadable <c>.editorconfig</c> stops the run with its line on standard error,
    /// nothing on standard output, and exit code 2, also with <c>--max-line-length</c>
    /// </summary>
    /// <param name="options">The options, separated by spaces, or an empty text for write mode</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-017")]
    [DataRow("")]
    [DataRow("--check")]
    [DataRow("--dry-run")]
    [DataRow("--force")]
    [DataRow("--check --max-line-length 100")]
    [DataRow("--max-line-length 100")]
    public async Task UnreadableFileStopsEveryModeBeforeAnyFileIsRead(string options)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);
            var configurationPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "[*.cs]\nindent_size = 4\n");
            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run([.. options.Split(' ', StringSplitOptions.RemoveEmptyEntries), Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(sourcePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that any failure of the system to read the file stops the run, with the system's message
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task OtherReadFailureStopsTheRunWithItsMessage()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("Model.cs", UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = new RecordingFileSystem();

            fileSystem.FailReadsOf(configurationPath, new IOException("read failed for the test"));

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, $"Error: {configurationPath}: the file could not be read (read failed for the test).");
        }
    }

    /// <summary>
    /// Verifies that an <c>.editorconfig</c> that is a link to a missing file cannot be read and stops the run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task LinkToAMissingFileStopsTheRun()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("Model.cs", UnformattedSource);

            var configurationPath = Path.Combine(tempDir.Path, ".editorconfig");

            File.CreateSymbolicLink(configurationPath, Path.Combine(tempDir.Path, "missing"));

            var fileSystem = new RecordingFileSystem();

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, $"Error: {configurationPath}: the file could not be read (Could not find file '{configurationPath}'.).");
        }
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> of a file the run would skip stops the run as well
    /// </summary>
    /// <param name="fileName">The name of the file</param>
    /// <param name="source">The content of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow("Model.g.cs", UnformattedSource, DisplayName = "Generated name")]
    [DataRow("Model.cs", "// <auto-generated/>\n" + UnformattedSource, DisplayName = "Marked")]
    [DataRow("Model.cs", "class C{ int x;", DisplayName = "Syntax error")]
    public async Task UnreadableFileOfAFileTheRunWouldSkipStopsTheRun(string fileName, string source)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(fileName, source);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
        }
    }

    /// <summary>
    /// Verifies the CLI-029 table of an unreadable file further up: it stops the run as long as it applies, also when a nearer file
    /// gives the setting a value or is itself passed over as global
    /// </summary>
    /// <param name="nearer">The text of the nearer file, or <see langword="null"/> for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow(null, DisplayName = "No nearer file")]
    [DataRow("[*.cs]\nindent_size = 4\n", DisplayName = "Neither root nor the setting")]
    [DataRow("[*.cs]\ngenerated_code = false\n", DisplayName = "The setting without root")]
    [DataRow("root = false\n", DisplayName = "root = false")]
    [DataRow("is_global = true\nroot = true\n", DisplayName = "Global with root = true")]
    public async Task UnreadableFileFurtherUpThatAppliesStopsTheRun(string nearer)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);

            if (nearer != null)
            {
                tempDir.CreateFile(Path.Combine("src", ".editorconfig"), nearer);
            }

            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
        }
    }

    /// <summary>
    /// Verifies that an unreadable file above one with <c>root = true</c> does not stop the run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task UnreadableFileAboveARootDoesNotStopTheRun()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "root = true\n");

            var fileSystem = CreateFileSystem(tempDir.CreateFile(".editorconfig", string.Empty));

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertNotFormatted(run, sourcePath);
        }
    }

    /// <summary>
    /// Verifies that an unreadable file above one with <c>root = true</c> stops the run when it applies to another selected file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task UnreadableFileThatAppliesToOneOfTheFilesStopsTheRun()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("a", "Model.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine("a", ".editorconfig"), "root = true\n");
            tempDir.CreateFile(Path.Combine("b", "Model.cs"), UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run(["--check", Path.Combine(tempDir.Path, "a"), Path.Combine(tempDir.Path, "b")], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
        }
    }

    /// <summary>
    /// Verifies the CLI-029 example of two unreadable files above one another: each gets its line, in path order, whether or not the
    /// nearer one holds <c>root = true</c>
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow("", DisplayName = "Without root")]
    [DataRow("root = true\n", DisplayName = "With root = true")]
    public async Task TwoUnreadableFilesAboveOneAnotherAreBothReported(string nearer)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            var upperPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var nearerPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), nearer);
            var fileSystem = CreateFileSystem(upperPath, nearerPath);

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(upperPath), UnreadableLine(nearerPath));
        }
    }

    /// <summary>
    /// Verifies that an unreadable file that applies to several selected files is named once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task UnreadableFileOfSeveralFilesIsReportedOnce()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("A.cs", UnformattedSource);
            tempDir.CreateFile("B.cs", UnformattedSource);
            tempDir.CreateFile(Path.Combine("inner", "C.cs"), UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
        }
    }

    /// <summary>
    /// Verifies the CLI-029 examples of one run with both kinds of problem: the lines are ordered together by full path, compared
    /// ordinally, and not by the kind of the file or the order of the selection
    /// </summary>
    /// <param name="editorConfigDirectory">The directory of the unreadable <c>.editorconfig</c></param>
    /// <param name="reihitsuDirectory">The directory of the <c>reihitsu.json</c> with a problem</param>
    /// <param name="isEditorConfigFirst">Whether the line of the <c>.editorconfig</c> comes first</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-027")]
    [DataRow("src", "src", true, DisplayName = "In one directory")]
    [DataRow("b", "a", false, DisplayName = "reihitsu.json in the directory that comes first")]
    [DataRow("a", "b", true, DisplayName = ".editorconfig in the directory that comes first")]
    [DataRow("a", "B", false, DisplayName = "Upper case before lower case")]
    [DataRow("src", "src-b", false, DisplayName = "A hyphen before the separator")]
    public async Task ProblemsOfBothKindsAreWrittenInOrdinalPathOrder(string editorConfigDirectory,
                                                                      string reihitsuDirectory,
                                                                      bool isEditorConfigFirst)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine(editorConfigDirectory, "Model.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine(reihitsuDirectory, "Other.cs"), UnformattedSource);

            var editorConfigPath = tempDir.CreateFile(Path.Combine(editorConfigDirectory, ".editorconfig"), string.Empty);
            var reihitsuPath = tempDir.CreateFile(Path.Combine(reihitsuDirectory, "reihitsu.json"), UnknownSection);
            var fileSystem = CreateFileSystem(editorConfigPath);
            var editorConfigLine = UnreadableLine(editorConfigPath);
            var reihitsuLine = $"Error: {reihitsuPath}: {UnknownSectionProblem}";

            var run = await Run(["--check", Path.Combine(tempDir.Path, editorConfigDirectory), Path.Combine(tempDir.Path, reihitsuDirectory)],
                                fileSystem);

            AssertStopped(run, fileSystem, isEditorConfigFirst ? [editorConfigLine, reihitsuLine] : [reihitsuLine, editorConfigLine]);
        }
    }

    /// <summary>
    /// Verifies that with <c>--max-line-length</c>, only the unreadable <c>.editorconfig</c> is reported, because no
    /// <c>reihitsu.json</c> is read
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-027")]
    public async Task MaxLineLengthLeavesOnlyTheEditorConfigLine()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("Model.cs", UnformattedSource);
            tempDir.CreateFile("reihitsu.json", UnknownSection);

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = CreateFileSystem(configurationPath);

            var run = await Run(["--check", "--max-line-length", "100", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
            Assert.IsEmpty(fileSystem.GetConfigurationFileReads(), "No reihitsu.json may be read.");
        }
    }

    /// <summary>
    /// Verifies that a write run over more than 25 files below an unreadable <c>.editorconfig</c> asks nothing
    /// </summary>
    /// <param name="isInteractive">Whether standard input is interactive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-018")]
    [DataRow(true)]
    [DataRow(false)]
    public async Task LargeWriteRunBelowAnUnreadableFileAsksNothing(bool isInteractive)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            for (var index = 0; index <= FormatCommandHandler.LargeRunConfirmationThreshold; index++)
            {
                tempDir.CreateFile($"F{index}.cs", UnformattedSource);
            }

            var configurationPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var fileSystem = CreateFileSystem(configurationPath);
            var consoleInput = Substitute.For<IConsoleInput>();

            consoleInput.IsInteractive.Returns(isInteractive);
            consoleInput.ReadLine().Returns("y");

            var run = await Run([tempDir.Path], fileSystem, consoleInput);

            AssertStopped(run, fileSystem, UnreadableLine(configurationPath));
            consoleInput.DidNotReceive().ReadLine();
        }
    }

    /// <summary>
    /// Verifies that an unreadable <c>.editorconfig</c> that applies to no selected file, only to one below <c>bin</c>, does not stop
    /// the run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task UnreadableFileOfNoSelectedFileDoesNotStopTheRun()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile("Model.cs", UnformattedSource);

            tempDir.CreateFile(Path.Combine("bin", "Other.cs"), UnformattedSource);

            var fileSystem = CreateFileSystem(tempDir.CreateFile(Path.Combine("bin", ".editorconfig"), string.Empty));

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertNotFormatted(run, sourcePath);
        }
    }

    /// <summary>
    /// Creates a file system that refuses the read of the given files, as for a file without read permission
    /// </summary>
    /// <param name="paths">The full paths of the files</param>
    /// <returns>The file system</returns>
    private static RecordingFileSystem CreateFileSystem(params string[] paths)
    {
        var fileSystem = new RecordingFileSystem();

        foreach (var path in paths)
        {
            fileSystem.FailReadsOf(path, new UnauthorizedAccessException($"Access to the path '{path}' is denied."));
        }

        return fileSystem;
    }

    /// <summary>
    /// Gets the line of a file without read permission
    /// </summary>
    /// <param name="path">The full path of the file</param>
    /// <returns>The line</returns>
    private static string UnreadableLine(string path)
    {
        return $"Error: {path}: the file could not be read (Access to the path '{path}' is denied.).";
    }

    /// <summary>
    /// Asserts that the run stopped on the check: exit code 2, the lines on standard error and nothing else on the console, no C#
    /// file read or written
    /// </summary>
    /// <param name="run">The run</param>
    /// <param name="fileSystem">The file system of the run</param>
    /// <param name="errorLines">The expected lines on standard error</param>
    private static void AssertStopped((int ExitCode, CapturedConsoleOutput Console) run, RecordingFileSystem fileSystem, params string[] errorLines)
    {
        Assert.AreSequenceEqual(errorLines, run.Console.ErrorOutput.ToArray(), $"Actual: {string.Join(" | ", run.Console.ErrorOutput)}");
        Assert.AreEqual(ExitCodes.Error, run.ExitCode);
        Assert.IsEmpty(run.Console.StandardOutput, "Nothing may be written to standard output.");
        Assert.IsEmpty(fileSystem.GetSourceFileReads(), "No C# file may be read.");
        Assert.IsEmpty(fileSystem.Writes, "No file may be written.");
    }

    /// <summary>
    /// Asserts that a <c>--check</c> run went on and named its one file as not formatted
    /// </summary>
    /// <param name="run">The run</param>
    /// <param name="sourcePath">The full path of the file</param>
    private static void AssertNotFormatted((int ExitCode, CapturedConsoleOutput Console) run, string sourcePath)
    {
        Assert.IsEmpty(run.Console.ErrorOutput);
        Assert.AreEqual(ExitCodes.FormattingNeeded, run.ExitCode);
        Assert.AreSequenceEqual(new[] { $"Not formatted: {sourcePath}", string.Empty, "1 of 1 file(s) need formatting." },
                                run.Console.StandardOutput.ToArray());
    }

    /// <summary>
    /// Runs the format command over the real file system with the real formatter
    /// </summary>
    /// <param name="arguments">The command-line arguments</param>
    /// <param name="fileSystem">The file system of the run</param>
    /// <param name="consoleInput">The console input, or <see langword="null"/> for one that is not interactive</param>
    /// <returns>The exit code and the console</returns>
    private async Task<(int ExitCode, CapturedConsoleOutput Console)> Run(IReadOnlyList<string> arguments,
                                                                          RecordingFileSystem fileSystem,
                                                                          IConsoleInput consoleInput = null)
    {
        var console = new CapturedConsoleOutput();
        var result = Program.ParseArguments([.. arguments]);
        var dependencies = new FormatCommandDependencies(fileSystem,
                                                         console,
                                                         consoleInput ?? Substitute.For<IConsoleInput>(),
                                                         new DefaultSourceFormatter(),
                                                         new DefaultDiffGenerator());

        Assert.IsNull(result.ArgumentError);

        var exitCode = await Program.CreateHandler(result, [.. result.Paths], dependencies).ExecuteAsync(TestContext.CancellationToken);

        return (exitCode, console);
    }

    #endregion // Methods
}
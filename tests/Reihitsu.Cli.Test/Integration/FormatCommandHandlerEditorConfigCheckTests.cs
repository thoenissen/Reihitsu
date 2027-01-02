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
/// and write and can refuse the read of a file: one that applies to a selected file and cannot be read, or holds a section header that
/// cannot be evaluated, stops the run before any C# file is read (CLI-029), reported together with the problems of the <c>reihitsu.json</c> files (CLI-027)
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

    /// <summary>
    /// A section whose header cannot be evaluated and is meant for no C# file, from the CLI-029 example
    /// </summary>
    private const string ReversedRange = "[[z-a].txt]\nindent_size = 4\n";

    /// <summary>
    /// The message of the header of <see cref="ReversedRange"/>
    /// </summary>
    private const string ReversedRangeMessage = @"Invalid pattern '^.*/[z-a]\.txt$' at offset 8. [x-y] range in reverse order.";

    /// <summary>
    /// The message of the header <c>[[!]]</c>
    /// </summary>
    private const string EmptySetMessage = "Invalid pattern '^.*/[^]$' at offset 8. Unterminated [] set.";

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
    /// Verifies the CLI-029 example of a section header that cannot be evaluated in every mode: it stops the run like a file without
    /// read permission, also with <c>--max-line-length</c>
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
    public async Task HeaderThatCannotBeEvaluatedStopsEveryModeBeforeAnyFileIsRead(string options)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);
            var configurationPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "[*.cs]\ngenerated_code = false\n\n" + ReversedRange);
            var fileSystem = new RecordingFileSystem();

            var run = await Run([.. options.Split(' ', StringSplitOptions.RemoveEmptyEntries), Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, HeaderLine(configurationPath, ReversedRangeMessage));
            Assert.AreEqual(UnformattedSource, await File.ReadAllTextAsync(sourcePath, TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies the CLI-029 table of headers that cannot be evaluated, for what makes the header invalid: each stops the run
    /// with one line and its message, whatever files it is meant for
    /// </summary>
    /// <param name="text">The text of the file</param>
    /// <param name="message">The message in the line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow("[[z-a].txt]\n", ReversedRangeMessage, DisplayName = "Empty section")]
    [DataRow("[[z-a].cs]\ngenerated_code = true\n", @"Invalid pattern '^.*/[z-a]\.cs$' at offset 8. [x-y] range in reverse order.", DisplayName = "Meant for C# files")]
    [DataRow("[[!]]\n", EmptySetMessage, DisplayName = "Empty negated set")]
    [DataRow("[[a-\\d].cs]\n", @"Invalid pattern '^.*/[a-\d]\.cs$' at offset 9. Cannot include class \d in character range.", DisplayName = "Class in a range")]
    [DataRow("[[\\p].cs]\n", @"Invalid pattern '^.*/[\p]\.cs$' at offset 8. Malformed \p{X} character escape.", DisplayName = "Incomplete escape")]
    public async Task HeaderThatCannotBeEvaluatedStopsTheRunWithItsMessage(string text, string message)
    {
        await AssertHeaderStopsTheRun(text, message);
    }

    /// <summary>
    /// Verifies the CLI-029 table of headers that cannot be evaluated, for what else the file holds: the run stops with one
    /// line and the message of the first of them, whether or not a section sets <c>generated_code</c>
    /// </summary>
    /// <param name="text">The text of the file</param>
    /// <param name="message">The message in the line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow(ReversedRange, ReversedRangeMessage, DisplayName = "Without the setting")]
    [DataRow("[*.cs]\ngenerated_code = true\n\n" + ReversedRange, ReversedRangeMessage, DisplayName = "Behind the setting true")]
    [DataRow(ReversedRange + "\n[*.cs]\ngenerated_code = true\n", ReversedRangeMessage, DisplayName = "In front of the setting true")]
    [DataRow("[[!]]\n\n" + ReversedRange, EmptySetMessage, DisplayName = "Two headers")]
    [DataRow(ReversedRange + "\n[[!]]\n", ReversedRangeMessage, DisplayName = "Two headers, the other way round")]
    [DataRow("[{5..1}.cs]\n\n[[!]]\n", EmptySetMessage, DisplayName = "Behind an odd header")]
    [DataRow("[[z-a].txt]\nis_global = true\n", ReversedRangeMessage, DisplayName = "is_global inside the section")]
    public async Task HeaderThatCannotBeEvaluatedStopsTheRunWhateverStandsNextToIt(string text, string message)
    {
        await AssertHeaderStopsTheRun(text, message);
    }

    /// <summary>
    /// Verifies that a header that cannot be evaluated in a file that CLI-028 passes over as global does not stop the run
    /// </summary>
    /// <param name="setting">The line in front of the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-028")]
    [DataRow("is_global = true")]
    [DataRow("is_global = false")]
    [DataRow("is_global =")]
    public async Task HeaderThatCannotBeEvaluatedInAGlobalFileDoesNotStopTheRun(string setting)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile("Model.cs", UnformattedSource);

            tempDir.CreateFile(".editorconfig", $"{setting}\n\n{ReversedRange}");

            var run = await Run(["--check", tempDir.Path], new RecordingFileSystem());

            AssertNotFormatted(run, sourcePath);
        }
    }

    /// <summary>
    /// Verifies that a header that cannot be evaluated further up stops the run as long as its file applies
    /// </summary>
    /// <param name="nearer">The text of the nearer file, or <see langword="null"/> for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [DataRow(null, DisplayName = "No nearer file")]
    [DataRow("[*.cs]\ngenerated_code = false\n", DisplayName = "The setting without root")]
    [DataRow("is_global = true\nroot = true\n\n" + ReversedRange, DisplayName = "Global with root = true and such a header")]
    public async Task HeaderThatCannotBeEvaluatedFurtherUpStopsTheRun(string nearer)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", ReversedRange);

            if (nearer != null)
            {
                tempDir.CreateFile(Path.Combine("src", ".editorconfig"), nearer);
            }

            var fileSystem = new RecordingFileSystem();

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, HeaderLine(configurationPath, ReversedRangeMessage));
        }
    }

    /// <summary>
    /// Verifies that a header that cannot be evaluated in a file above one with <c>root = true</c> does not stop the run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task HeaderThatCannotBeEvaluatedAboveARootDoesNotStopTheRun()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var sourcePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            tempDir.CreateFile(".editorconfig", ReversedRange);
            tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "root = true\n");

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], new RecordingFileSystem());

            AssertNotFormatted(run, sourcePath);
        }
    }

    /// <summary>
    /// Verifies that <c>root</c> counts in a file with a header that cannot be evaluated, as in any other: a file above it that cannot
    /// be read gets its line, in path order, unless the nearer file is the root
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <param name="isRoot">Whether the nearer file is the root, so that only its own line is written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-028")]
    [DataRow(ReversedRange, false, DisplayName = "Without root")]
    [DataRow("root = true\n\n" + ReversedRange, true, DisplayName = "root = true")]
    [DataRow("ROOT = TRUE\n\n" + ReversedRange, true, DisplayName = "ROOT = TRUE")]
    [DataRow("root: true # top\n\n" + ReversedRange, true, DisplayName = "root with a colon and a comment")]
    [DataRow("root = false\nroot = true\n\n" + ReversedRange, true, DisplayName = "root false, then true")]
    [DataRow("root = true\nroot = false\n\n" + ReversedRange, false, DisplayName = "root true, then false")]
    [DataRow("root = yes\n\n" + ReversedRange, false, DisplayName = "root = yes")]
    [DataRow(ReversedRange + "root = true\n", false, DisplayName = "root inside the section")]
    public async Task RootCountsInAFileWithAHeaderThatCannotBeEvaluated(string nearer, bool isRoot)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);

            var upperPath = tempDir.CreateFile(".editorconfig", string.Empty);
            var nearerPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), nearer);
            var fileSystem = CreateFileSystem(upperPath);
            var nearerLine = HeaderLine(nearerPath, ReversedRangeMessage);

            var run = await Run(["--check", Path.Combine(tempDir.Path, "src")], fileSystem);

            AssertStopped(run, fileSystem, isRoot ? [nearerLine] : [UnreadableLine(upperPath), nearerLine]);
        }
    }

    /// <summary>
    /// Verifies that each file with a header that cannot be evaluated is named once with its own message, in path order: the one
    /// that applies to all files of the run and those that apply to some of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    public async Task EachFileWithAHeaderThatCannotBeEvaluatedIsReportedOnce()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("a", "A.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine("a", "B.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine("b", "C.cs"), UnformattedSource);

            var upperPath = tempDir.CreateFile(".editorconfig", ReversedRange);
            var nearerPath = tempDir.CreateFile(Path.Combine("b", ".editorconfig"), "[[!]]\n");
            var fileSystem = new RecordingFileSystem();

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, HeaderLine(upperPath, ReversedRangeMessage), HeaderLine(nearerPath, EmptySetMessage));
        }
    }

    /// <summary>
    /// Verifies the CLI-029 examples of one run with a header that cannot be evaluated and a <c>reihitsu.json</c> with a problem: both
    /// are reported in path order, and only the header with <c>--max-line-length</c>
    /// </summary>
    /// <param name="editorConfigDirectory">The directory of the <c>.editorconfig</c></param>
    /// <param name="reihitsuDirectory">The directory of the <c>reihitsu.json</c></param>
    /// <param name="isEditorConfigFirst">Whether the line of the <c>.editorconfig</c> comes first</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-029")]
    [Requirement("CLI-027")]
    [DataRow("src", "src", true, DisplayName = "In one directory")]
    [DataRow("b", "a", false, DisplayName = "reihitsu.json in the directory that comes first")]
    public async Task HeaderThatCannotBeEvaluatedIsReportedWithTheReihitsuProblems(string editorConfigDirectory,
                                                                                   string reihitsuDirectory,
                                                                                   bool isEditorConfigFirst)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine(editorConfigDirectory, "Model.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine(reihitsuDirectory, "Other.cs"), UnformattedSource);

            var editorConfigPath = tempDir.CreateFile(Path.Combine(editorConfigDirectory, ".editorconfig"), ReversedRange);
            var reihitsuPath = tempDir.CreateFile(Path.Combine(reihitsuDirectory, "reihitsu.json"), UnknownSection);
            var editorConfigLine = HeaderLine(editorConfigPath, ReversedRangeMessage);
            var reihitsuLine = $"Error: {reihitsuPath}: {UnknownSectionProblem}";
            var fileSystem = new RecordingFileSystem();

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, isEditorConfigFirst ? [editorConfigLine, reihitsuLine] : [reihitsuLine, editorConfigLine]);

            var fileSystemWithLength = new RecordingFileSystem();

            var runWithLength = await Run(["--check", "--max-line-length", "100", tempDir.Path], fileSystemWithLength);

            AssertStopped(runWithLength, fileSystemWithLength, editorConfigLine);
            Assert.IsEmpty(fileSystemWithLength.GetConfigurationFileReads(), "No reihitsu.json may be read.");
        }
    }

    /// <summary>
    /// Verifies that on Windows, a file that cannot be read is named once when the run selects files through two spellings of its
    /// directory
    /// </summary>
    /// <param name="hasHeader">Whether a section header stops the run, or else the refused read</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    [Requirement("CLI-029")]
    [DataRow(false, DisplayName = "Refused read")]
    [DataRow(true, DisplayName = "Section header")]
    public async Task OnWindowsAFileReachedThroughTwoSpellingsIsReportedOnce(bool hasHeader)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var firstPath = tempDir.CreateFile(Path.Combine("src", "a.cs"), UnformattedSource);

            tempDir.CreateFile(Path.Combine("src", "b.cs"), UnformattedSource);

            var configurationPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), hasHeader ? ReversedRange : string.Empty);
            var otherSpelling = Path.Combine(tempDir.Path, "SRC", ".editorconfig");
            var fileSystem = hasHeader ? new RecordingFileSystem() : CreateFileSystem(configurationPath, otherSpelling);

            var (exitCode, console) = await Run(["--check", firstPath, Path.Combine(tempDir.Path, "SRC", "b.cs")], fileSystem);

            // Either spelling of the path names the file
            string[] lines = hasHeader
                                 ? [HeaderLine(configurationPath, ReversedRangeMessage), HeaderLine(otherSpelling, ReversedRangeMessage)]
                                 : [UnreadableLine(configurationPath), UnreadableLine(otherSpelling)];

            Assert.HasCount(1, console.ErrorOutput, $"Actual: {string.Join(" | ", console.ErrorOutput)}");
            Assert.Contains(console.ErrorOutput[0], lines);
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.IsEmpty(console.StandardOutput, "Nothing may be written to standard output.");
            Assert.IsEmpty(fileSystem.GetSourceFileReads(), "No C# file may be read.");
        }
    }

    /// <summary>
    /// Verifies that on Linux, the unreadable files of two directories whose names differ only in case are two files
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [OSCondition(OperatingSystems.Linux)]
    [Requirement("CLI-029")]
    public async Task OnLinuxUnreadableFilesOfDirectoriesDifferingOnlyInCaseAreBothReported()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("src", "Model.cs"), UnformattedSource);
            tempDir.CreateFile(Path.Combine("SRC", "Model.cs"), UnformattedSource);

            var lowerPath = tempDir.CreateFile(Path.Combine("src", ".editorconfig"), string.Empty);
            var upperPath = tempDir.CreateFile(Path.Combine("SRC", ".editorconfig"), string.Empty);
            var fileSystem = CreateFileSystem(lowerPath, upperPath);

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, UnreadableLine(upperPath), UnreadableLine(lowerPath));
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
    /// Gets the line of a file with a section header that cannot be evaluated
    /// </summary>
    /// <param name="path">The full path of the file</param>
    /// <param name="message">The message of the header</param>
    /// <returns>The line</returns>
    private static string HeaderLine(string path, string message)
    {
        return $"Error: {path}: the file could not be read ({message}).";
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
    /// Asserts that an <c>.editorconfig</c> with a header that cannot be evaluated stops the run with one line
    /// </summary>
    /// <param name="text">The text of the file</param>
    /// <param name="message">The message in the line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertHeaderStopsTheRun(string text, string message)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile("Model.cs", UnformattedSource);

            var configurationPath = tempDir.CreateFile(".editorconfig", text);
            var fileSystem = new RecordingFileSystem();

            var run = await Run(["--check", tempDir.Path], fileSystem);

            AssertStopped(run, fileSystem, HeaderLine(configurationPath, message));
        }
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
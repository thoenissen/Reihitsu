using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using NSubstitute;

using Reihitsu.Cli.Abstractions;
using Reihitsu.Cli.Test.Helpers;
using Reihitsu.Formatter;

namespace Reihitsu.Cli.Test.Integration;

/// <summary>
/// Tests the maximum line length the format command passes to the formatter for each file, on the real file system: the
/// length of <c>--max-line-length</c> (CLI-025), and otherwise the length of the nearest <c>reihitsu.json</c> (CLI-026,
/// SHARED-LIMIT-003). Every configuration file here is one RH0001 reports no problem in. A length of <see langword="null"/>
/// is the CLI passing none, for which the formatter uses its default of 150
/// </summary>
[TestClass]
public class FormatCommandHandlerMaximumLineLengthTests
{
    #region Constants

    /// <summary>
    /// A file that needs no formatting
    /// </summary>
    private const string Source = "class A\n{\n    int x;\n}";

    /// <summary>
    /// A configuration file with the maximum line length 120
    /// </summary>
    private const string Configuration120 = """{ "formatting": { "maximumLineLength": 120 } }""";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a file below no configuration file is passed no maximum line length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [Requirement("SHARED-LIMIT-003")]
    public async Task FileBelowNoConfigurationFileIsPassedNoLength()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "A.cs"), Source);
            var fileSystem = new RecordingFileSystem();

            fileSystem.HideConfigurationFilesAbove(tempDir.Path);

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path], fileSystem);

            AssertLengths(lengths, (filePath, null));
            Assert.IsEmpty(fileSystem.GetConfigurationFileReads(), "No configuration file may lie above the file.");
        }
    }

    /// <summary>
    /// Verifies that a file takes the maximum line length of a configuration file in its own directory, and of one in a
    /// directory above it
    /// </summary>
    /// <param name="configurationDirectory">Directory of the configuration file, relative to the temporary directory</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [Requirement("SHARED-LIMIT-003")]
    [DataRow("src/inner")]
    [DataRow("src")]
    [DataRow("")]
    public async Task FileTakesTheLengthOfTheNearestConfigurationFile(string configurationDirectory)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "inner", "A.cs"), Source);

            tempDir.CreateFile(Path.Combine(configurationDirectory, "reihitsu.json"), Configuration120);

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path]);

            AssertLengths(lengths, (filePath, 120));
        }
    }

    /// <summary>
    /// Verifies the examples of SHARED-LIMIT-003: a configuration file without the setting gives no length
    /// </summary>
    /// <param name="configuration">Text of the configuration file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [Requirement("SHARED-LIMIT-003")]
    [DataRow("""{ }""")]
    [DataRow("""{ "formatting": { } }""")]
    [DataRow("""{ "design": { "maximumMethodLines": 40 } }""")]
    public async Task ConfigurationFileWithoutTheSettingGivesNoLength(string configuration)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", Source);

            tempDir.CreateFile("reihitsu.json", configuration);

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path]);

            AssertLengths(lengths, (filePath, null));
        }
    }

    /// <summary>
    /// Verifies the CLI-026 example with configuration files RH0001 reports no problem in: files in different directories take
    /// the length of their own nearest configuration file in one run, a nearest file without the setting gives no length
    /// although a file further up has it, and a file outside the directory with no configuration file above it gets none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    public async Task EachFileTakesTheLengthOfItsOwnNearestConfigurationFile()
    {
        using (var work = new TemporaryDirectoryFixture())
        {
            using (var other = new TemporaryDirectoryFixture())
            {
                var aPath = work.CreateFile(Path.Combine("src", "A.cs"), Source);
                var bPath = work.CreateFile(Path.Combine("src", "legacy", "B.cs"), Source);
                var cPath = work.CreateFile(Path.Combine("tools", "C.cs"), Source);
                var dPath = other.CreateFile("D.cs", Source);

                work.CreateFile("reihitsu.json", Configuration120);
                work.CreateFile(Path.Combine("src", "legacy", "reihitsu.json"), """{ "naming": { "allowedNamespaceDeclarations": ["Legacy"] } }""");
                work.CreateFile(Path.Combine("tools", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");

                var fileSystem = new RecordingFileSystem();

                fileSystem.HideConfigurationFilesAbove(other.Path);

                var lengths = await RunAndCollectLengths(["--check", work.Path, dPath], fileSystem);

                AssertLengths(lengths, (aPath, 120), (bPath, null), (cPath, 100), (dPath, null));
                Assert.HasCount(3, fileSystem.GetConfigurationFileReads(), "No configuration file may lie above D.cs.");
            }
        }
    }

    /// <summary>
    /// Verifies the CLI-025 example: with <c>--max-line-length</c>, every file is passed the option's length, whatever
    /// configuration file lies above it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    public async Task MaxLineLengthOverridesEveryConfigurationFile()
    {
        using (var work = new TemporaryDirectoryFixture())
        {
            using (var other = new TemporaryDirectoryFixture())
            {
                var aPath = work.CreateFile(Path.Combine("src", "A.cs"), Source);
                var bPath = work.CreateFile(Path.Combine("src", "legacy", "B.cs"), Source);
                var cPath = work.CreateFile(Path.Combine("tools", "C.cs"), Source);
                var dPath = other.CreateFile("D.cs", Source);

                work.CreateFile("reihitsu.json", Configuration120);
                work.CreateFile(Path.Combine("src", "legacy", "reihitsu.json"), """{ "naming": { "allowedNamespaceDeclarations": ["Legacy"] } }""");
                work.CreateFile(Path.Combine("tools", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");

                var lengths = await RunAndCollectLengths(["--check", "--max-line-length", "80", work.Path, dPath]);

                AssertLengths(lengths, (aPath, 80), (bPath, 80), (cPath, 80), (dPath, 80));
            }
        }
    }

    /// <summary>
    /// Verifies that the last of several <c>--max-line-length</c> values is passed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-025")]
    public async Task LastMaxLineLengthIsPassed()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", Source);

            var lengths = await RunAndCollectLengths(["--check", "--max-line-length", "100", "--max-line-length", "120", filePath]);

            AssertLengths(lengths, (filePath, 120));
        }
    }

    /// <summary>
    /// Verifies that a directory named <c>reihitsu.json</c> is passed over, so the file takes the length of the configuration
    /// file further up
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    public async Task DirectoryNamedLikeTheConfigurationFileIsPassedOver()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "A.cs"), Source);

            tempDir.CreateFile("reihitsu.json", Configuration120);
            Directory.CreateDirectory(Path.Combine(tempDir.Path, "src", "reihitsu.json"));

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path]);

            AssertLengths(lengths, (filePath, 120));
        }
    }

    /// <summary>
    /// Verifies the CLI-026 example that on a case-sensitive file system a <c>Reihitsu.json</c> is not the configuration file,
    /// so the file takes the length of the <c>reihitsu.json</c> further up; the test runs on Linux, whose file systems are
    /// case-sensitive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [OSCondition(OperatingSystems.Linux)]
    public async Task FileNameDifferingInCaseIsNotTheConfigurationFile()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "A.cs"), Source);

            tempDir.CreateFile("reihitsu.json", Configuration120);
            tempDir.CreateFile(Path.Combine("src", "Reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path]);

            AssertLengths(lengths, (filePath, 120));
        }
    }

    /// <summary>
    /// Verifies that the configuration file is read as a C# file is read (CLI-009): its encoding is taken from its byte order
    /// mark, so a file saved as UTF-8 or UTF-16 with a byte order mark gives its length
    /// </summary>
    /// <param name="encodingName">Name of the encoding of the configuration file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [DataRow("utf-8")]
    [DataRow("utf-16")]
    [DataRow("utf-16BE")]
    public async Task ConfigurationFileWithByteOrderMarkGivesItsLength(string encodingName)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("A.cs", Source);
            var encoding = encodingName == "utf-8"
                               ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)
                               : Encoding.GetEncoding(encodingName);

            tempDir.CreateFile("reihitsu.json", Configuration120, encoding);

            var lengths = await RunAndCollectLengths(["--check", tempDir.Path]);

            AssertLengths(lengths, (filePath, 120));
        }
    }

    /// <summary>
    /// Verifies that a file given explicitly, also by a relative path, takes the length of its nearest configuration file as a
    /// file reached through its directory does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    public async Task FileGivenExplicitlyOrByRelativePathTakesTheLengthOfItsNearestConfigurationFile()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "A.cs"), Source);
            var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), filePath);

            tempDir.CreateFile("reihitsu.json", Configuration120);

            var explicitLengths = await RunAndCollectLengths(["--check", filePath]);
            var relativeLengths = await RunAndCollectLengths(["--check", relativePath]);

            AssertLengths(explicitLengths, (filePath, 120));
            Assert.HasCount(1, relativeLengths);
            Assert.AreEqual(120, relativeLengths.Values.Single());
        }
    }

    /// <summary>
    /// Verifies that every degree of parallelism passes every file the same length (CLI-022), also the files below no
    /// configuration file
    /// </summary>
    /// <param name="degree">The degree of parallelism</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-026")]
    [DataRow("1")]
    [DataRow("4")]
    public async Task EveryDegreeOfParallelismPassesTheSameLengths(string degree)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var expected = new List<(string Path, int? Length)>();

            for (var index = 0; index < 6; index++)
            {
                var directory = $"dir{index % 3}";

                expected.Add((tempDir.CreateFile(Path.Combine(directory, $"A{index}.cs"), Source), index % 3 == 2 ? null : 100 + (index % 3)));
            }

            tempDir.CreateFile(Path.Combine("dir0", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 100 } }""");
            tempDir.CreateFile(Path.Combine("dir1", "reihitsu.json"), """{ "formatting": { "maximumLineLength": 101 } }""");

            var fileSystem = new RecordingFileSystem();

            fileSystem.HideConfigurationFilesAbove(tempDir.Path);

            var lengths = await RunAndCollectLengths(["--check", "--max-parallelism", degree, tempDir.Path], fileSystem);

            AssertLengths(lengths, [.. expected]);
            Assert.HasCount(2, fileSystem.GetConfigurationFileReads(), "No configuration file may lie above the files of dir2.");
        }
    }

    /// <summary>
    /// Asserts the length passed for each file
    /// </summary>
    /// <param name="lengths">The collected lengths</param>
    /// <param name="expected">The expected length of each file</param>
    private static void AssertLengths(IReadOnlyDictionary<string, int?> lengths, params (string Path, int? Length)[] expected)
    {
        Assert.HasCount(expected.Length, lengths);

        foreach (var (path, length) in expected)
        {
            Assert.IsTrue(lengths.TryGetValue(path, out var actual), $"{path} was not formatted.");
            Assert.AreEqual(length, actual, $"Unexpected maximum line length for {path}.");
        }
    }

    /// <summary>
    /// Runs the format command over the real file system with a formatter that returns every file unchanged, and collects the
    /// maximum line length it is passed for each file
    /// </summary>
    /// <param name="arguments">The command-line arguments</param>
    /// <param name="fileSystem">The file system of the run, or <see langword="null"/> for the real one as it is</param>
    /// <returns>The length passed for each file, by the file path</returns>
    private async Task<IReadOnlyDictionary<string, int?>> RunAndCollectLengths(string[] arguments, IFileSystem fileSystem = null)
    {
        var lengths = new ConcurrentDictionary<string, int?>(StringComparer.Ordinal);
        var formatter = Substitute.For<ISourceFormatter>();

        formatter.FormatSyntaxTree(Arg.Any<SyntaxTree>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
                 .Returns(callInfo =>
                          {
                              var syntaxTree = callInfo.Arg<SyntaxTree>();

                              Assert.IsTrue(lengths.TryAdd(syntaxTree.FilePath, callInfo.Arg<int?>()), $"{syntaxTree.FilePath} was formatted twice.");

                              return new FormattingResult<SyntaxTree>(syntaxTree, null);
                          });

        var result = Program.ParseArguments(arguments);
        var dependencies = new FormatCommandDependencies(fileSystem ?? new DefaultFileSystem(),
                                                         new CapturedConsoleOutput(),
                                                         Substitute.For<IConsoleInput>(),
                                                         formatter,
                                                         Substitute.For<IDiffGenerator>());

        Assert.IsNull(result.ArgumentError);

        var exitCode = await Program.CreateHandler(result, [.. result.Paths], dependencies).ExecuteAsync(TestContext.CancellationToken);

        Assert.AreEqual(ExitCodes.Success, exitCode);

        return lengths;
    }

    #endregion // Methods
}
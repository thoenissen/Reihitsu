using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for the <c>.editorconfig</c> files the CLI takes <c>generated_code</c> from, and for how it reads them (CLI-028):
/// which files apply, which value counts, the encoding, and global configuration files
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliEditorConfigLookupEndToEndTests
{
    #region Constants

    /// <summary>
    /// A configuration that declares every C# file generated
    /// </summary>
    private const string AllGenerated = "[*.cs]\ngenerated_code = true\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the CLI-028 table of a nearer <c>.editorconfig</c> below one that declares every C# file generated, for the
    /// value of the setting and the section that holds it
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <param name="outcome">The outcome of an unmarked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("[*.cs]\nindent_size = 4\n", SingleFileCheck.Generated, DisplayName = "Without the setting")]
    [DataRow("[*.cs]\ngenerated_code = false\n", SingleFileCheck.NotFormatted, DisplayName = "false")]
    [DataRow("[*.cs]\ngenerated_code = maybe\n", SingleFileCheck.NotFormatted, DisplayName = "maybe")]
    [DataRow("[*.cs]\ngenerated_code =\n", SingleFileCheck.NotFormatted, DisplayName = "Empty value")]
    [DataRow("[Other.cs]\ngenerated_code = false\n", SingleFileCheck.Generated, DisplayName = "Section of another file")]
    [DataRow("[model.cs]\ngenerated_code = false\n", SingleFileCheck.Generated, DisplayName = "Section in another casing")]
    [DataRow("[*.cs]\ngenerated_code = true\n\n[Model.cs]\ngenerated_code = false\n", SingleFileCheck.NotFormatted, DisplayName = "Later section false")]
    [DataRow("[Model.cs]\ngenerated_code = false\n\n[*.cs]\ngenerated_code = true\n", SingleFileCheck.Generated, DisplayName = "Later section true")]
    [DataRow("[*.cs]\ngenerated_code = true\ngenerated_code = false\n", SingleFileCheck.NotFormatted, DisplayName = "Later value of one section")]
    [DataRow("generated_code = false\n", SingleFileCheck.Generated, DisplayName = "In front of the first section")]
    public async Task NearerFileWithOrWithoutTheSettingBelowOneThatDeclaresFilesGenerated(string nearer, string outcome)
    {
        await AssertOutcomeOfNearerFile(nearer, outcome);
    }

    /// <summary>
    /// Verifies the CLI-028 table of a nearer <c>.editorconfig</c> below one that declares every C# file generated, for
    /// <c>root</c>, its spellings, its values, and its place
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <param name="outcome">The outcome of an unmarked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("root = true\n", SingleFileCheck.NotFormatted, DisplayName = "root = true")]
    [DataRow("root = TRUE\n", SingleFileCheck.NotFormatted, DisplayName = "root = TRUE")]
    [DataRow("ROOT = true\n", SingleFileCheck.NotFormatted, DisplayName = "ROOT = true")]
    [DataRow("root: true # top\n", SingleFileCheck.NotFormatted, DisplayName = "root with a colon and a comment")]
    [DataRow("root = false\nroot = true\n", SingleFileCheck.NotFormatted, DisplayName = "root false, then true")]
    [DataRow("root = yes\n", SingleFileCheck.Generated, DisplayName = "root = yes")]
    [DataRow("root = true\nroot = false\n", SingleFileCheck.Generated, DisplayName = "root true, then false")]
    [DataRow("[*.cs]\nroot = true\n", SingleFileCheck.Generated, DisplayName = "root inside a section")]
    public async Task NearerFileWithRootBelowOneThatDeclaresFilesGenerated(string nearer, string outcome)
    {
        await AssertOutcomeOfNearerFile(nearer, outcome);
    }

    /// <summary>
    /// Verifies the CLI-028 table of a nearer <c>.editorconfig</c> below one that declares every C# file generated, for
    /// <c>is_global</c> next to <c>root</c>
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <param name="outcome">The outcome of an unmarked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("is_global = true\nroot = true\n", SingleFileCheck.Generated, DisplayName = "is_global = true and root")]
    [DataRow("is_global = false\nroot = true\n", SingleFileCheck.Generated, DisplayName = "is_global = false and root")]
    [DataRow("is_global =\nroot = true\n", SingleFileCheck.Generated, DisplayName = "Empty is_global and root")]
    [DataRow("IS_GLOBAL = true\nroot = true\n", SingleFileCheck.Generated, DisplayName = "IS_GLOBAL and root")]
    [DataRow("root = true\n\n[*.cs]\nis_global = true\n", SingleFileCheck.NotFormatted, DisplayName = "is_global inside a section")]
    public async Task NearerFileWithRootAndIsGlobalBelowOneThatDeclaresFilesGenerated(string nearer, string outcome)
    {
        await AssertOutcomeOfNearerFile(nearer, outcome);
    }

    /// <summary>
    /// Verifies that a file further up applies through directories without an <c>.editorconfig</c>, and through a directory of that
    /// name, which is passed over
    /// </summary>
    /// <param name="hasDirectory">Whether a directory named <c>.editorconfig</c> lies beside the C# file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow(false, DisplayName = "No nearer file")]
    [DataRow(true, DisplayName = "A directory of the name")]
    public async Task FileFurtherUpAppliesWithoutANearerFile(bool hasDirectory)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "inner", "Model.cs"), SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", AllGenerated);

            if (hasDirectory)
            {
                Directory.CreateDirectory(Path.Combine(tempDir.Path, "src", "inner", ".editorconfig"));
            }

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.Generated);
        }
    }

    /// <summary>
    /// Verifies the CLI-028 list of what gives no value when nothing else sets one: a <c>.globalconfig</c>, an <c>.editorconfig</c>
    /// that holds <c>is_global</c> in front of its first section, a directory of the name, and a file beside or below the C# file's
    /// directory
    /// </summary>
    /// <param name="kind">What the C# file's directory tree holds</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("globalconfig")]
    [DataRow("is-global-true")]
    [DataRow("is-global-false")]
    [DataRow("directory")]
    [DataRow("sibling")]
    [DataRow("below")]
    public async Task ConfigurationThatDoesNotApplyLeavesTheFileNotGenerated(string kind)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), SingleFileCheck.UnformattedSource);

            switch (kind)
            {
                case "globalconfig":
                    {
                        tempDir.CreateFile(".globalconfig",
                                           $"is_global = true\ngenerated_code = true\n\n[{filePath.Replace('\\', '/')}]\ngenerated_code = true\n");
                        tempDir.CreateFile(Path.Combine("src", ".globalconfig"), AllGenerated);
                    }
                    break;

                case "is-global-true":
                    {
                        tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "is_global = true\n\n" + AllGenerated);
                    }
                    break;

                case "is-global-false":
                    {
                        tempDir.CreateFile(Path.Combine("src", ".editorconfig"), "is_global = false\n\n" + AllGenerated);
                    }
                    break;

                case "directory":
                    {
                        Directory.CreateDirectory(Path.Combine(tempDir.Path, "src", ".editorconfig"));
                    }
                    break;

                case "sibling":
                    {
                        tempDir.CreateFile(Path.Combine("other", ".editorconfig"), AllGenerated);
                    }
                    break;

                case "below":
                    {
                        tempDir.CreateFile(Path.Combine("src", "inner", ".editorconfig"), AllGenerated);
                    }
                    break;

                default:
                    {
                        throw new AssertFailedException($"Unknown kind {kind}.");
                    }
            }

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.NotFormatted);
        }
    }

    /// <summary>
    /// Verifies that a file whose name differs from <c>.editorconfig</c> only in case is not read where names are case-sensitive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    public async Task FileNameInAnotherCasingIsAnotherFile()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".EditorConfig", AllGenerated);

            if (File.Exists(Path.Combine(tempDir.Path, ".editorconfig")))
            {
                Assert.Inconclusive("The file system does not distinguish names by case.");
            }

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.NotFormatted);
        }
    }

    /// <summary>
    /// Verifies that a section header with a directory is matched relative to the directory of its <c>.editorconfig</c>
    /// </summary>
    /// <param name="section">The section header</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("src/*.cs", SingleFileCheck.Generated)]
    [DataRow("/src/*.cs", SingleFileCheck.Generated)]
    [DataRow("other/*.cs", SingleFileCheck.NotFormatted)]
    public async Task SectionWithADirectoryMatchesBelowTheConfigurationFile(string section, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", $"[{section}]\ngenerated_code = true\n");

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    /// <summary>
    /// Verifies that the directories are those of the path the file is selected under: a file reached through a symbolic link takes
    /// the setting from above the link and not from above the link's target
    /// </summary>
    /// <param name="isAboveTheLink">Whether the <c>.editorconfig</c> lies above the link, or else above its target</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow(true, SingleFileCheck.Generated, DisplayName = "Above the link")]
    [DataRow(false, SingleFileCheck.NotFormatted, DisplayName = "Above the target")]
    public async Task SymbolicLinksAreNotResolved(bool isAboveTheLink, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            tempDir.CreateFile(Path.Combine("target", "real", "Model.cs"), SingleFileCheck.UnformattedSource);
            tempDir.CreateFile(Path.Combine(isAboveTheLink ? "links" : "target", ".editorconfig"), AllGenerated);

            var linkDirectory = Path.Combine(tempDir.Path, "links", "link");

            Directory.CreateDirectory(Path.Combine(tempDir.Path, "links"));
            Directory.CreateSymbolicLink(linkDirectory, Path.Combine(tempDir.Path, "target", "real"));

            await SingleFileCheck.AssertOutcome(Path.Combine(linkDirectory, "Model.cs"), outcome);
        }
    }

    /// <summary>
    /// Verifies that the setting is read in every encoding, taken from the byte order mark or UTF-8 without one, and that bytes
    /// that are not valid in it do not keep the file from being read; without the setting, such a file changes nothing
    /// </summary>
    /// <param name="encoding">The kind of the encoding</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("windows-1252")]
    [DataRow("utf-8")]
    [DataRow("utf-8-bom")]
    [DataRow("utf-16-le")]
    [DataRow("utf-16-be")]
    [DataRow("utf-32-le")]
    [DataRow("utf-16-unpaired-surrogate")]
    [DataRow("utf-16-odd-length")]
    public async Task SettingIsReadInEveryEncodingAlsoWithInvalidBytes(string encoding)
    {
        foreach (var (setting, outcome) in new[]
                                           {
                                               ("generated_code = true\n", SingleFileCheck.Generated),
                                               (string.Empty, SingleFileCheck.NotFormatted)
                                           })
        {
            using (var tempDir = new TemporaryDirectoryFixture())
            {
                var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.UnformattedSource);

                tempDir.CreateFile(".editorconfig", Encode($"# Einr\u00FCckung\n[*.cs]\n{setting}# end\n", encoding));

                await SingleFileCheck.AssertOutcome(filePath, outcome);
            }
        }
    }

    /// <summary>
    /// Verifies the CLI-028 example of a section header with a character that is not valid in the file's encoding: it matches no
    /// file whose name has the intended character, and the same header in UTF-8 does
    /// </summary>
    /// <param name="encoding">The kind of the encoding</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("windows-1252", SingleFileCheck.NotFormatted)]
    [DataRow("utf-8", SingleFileCheck.Generated)]
    public async Task SectionHeaderWithInvalidBytesDoesNotMatchTheIntendedName(string encoding, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("M\u00FC.cs", SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", Encode("[M\u00FC.cs]\ngenerated_code = true\n", encoding));

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    /// <summary>
    /// Verifies that a section header with braces that is odd but can be evaluated does not stop the run and matches what it
    /// matches for the compiler: behind a section that declares every C# file generated, its own section changes only the
    /// files it matches
    /// </summary>
    /// <param name="header">The section header</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [Requirement("CLI-029")]
    [DataRow("[{5..1}.cs]", SingleFileCheck.Generated, DisplayName = "Reversed number range")]
    [DataRow("[{1..99999999999}.cs]", SingleFileCheck.Generated, DisplayName = "Number range too large")]
    [DataRow("[{}.cs]", SingleFileCheck.Generated, DisplayName = "Empty braces")]
    [DataRow("[{Model.cs]", SingleFileCheck.Generated, DisplayName = "Unclosed brace")]
    [DataRow("[{Mo{d,x}el,Other}.cs]", SingleFileCheck.NotFormatted, DisplayName = "Nested braces")]
    public async Task OddBracesInASectionHeaderMatchWhatTheyMatchForTheCompiler(string header, string outcome)
    {
        await AssertOutcomeOfSectionHeader(header, outcome);
    }

    /// <summary>
    /// Verifies that a section header with brackets or a special character that is odd but can be evaluated does not stop the
    /// run and matches what it matches for the compiler: behind a section that declares every C# file generated, its own
    /// section changes only the files it matches
    /// </summary>
    /// <param name="header">The section header</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [Requirement("CLI-029")]
    [DataRow("[[z-a.txt]", SingleFileCheck.Generated, DisplayName = "Unclosed inner bracket")]
    [DataRow("[[Model.cs]", SingleFileCheck.Generated, DisplayName = "Unclosed inner bracket in front of the name")]
    [DataRow("[Model.cs", SingleFileCheck.NotFormatted, DisplayName = "Unclosed header")]
    [DataRow("[M[a-z]del.cs]", SingleFileCheck.NotFormatted, DisplayName = "Ordered range")]
    [DataRow("[[[:alpha:]].cs]", SingleFileCheck.Generated, DisplayName = "Character class")]
    [DataRow("[]", SingleFileCheck.NotFormatted, DisplayName = "Empty header")]
    [DataRow("[(]", SingleFileCheck.Generated, DisplayName = "Parenthesis")]
    [DataRow("[Mo\0del.cs]", SingleFileCheck.Generated, DisplayName = "NUL character")]
    public async Task OddBracketsOrCharactersInASectionHeaderMatchWhatTheyMatchForTheCompiler(string header, string outcome)
    {
        await AssertOutcomeOfSectionHeader(header, outcome);
    }

    /// <summary>
    /// Verifies that the setting is read whatever line breaks the file has, and beside a malformed key of a diagnostic
    /// </summary>
    /// <param name="text">The text of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [DataRow("root = true\r\n\r\n[*.cs]\r\ngenerated_code = true\r\n", DisplayName = "CRLF")]
    [DataRow("root = true\r\r[*.cs]\rgenerated_code = true\r", DisplayName = "CR")]
    [DataRow("[*.cs]\ndotnet_diagnostic..severity = sometimes\ngenerated_code = true\n", DisplayName = "Malformed diagnostic key")]
    public async Task SettingIsReadInUnusualText(string text)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", text);

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.Generated);
        }
    }

    /// <summary>
    /// Verifies that the setting reaches every file of a run that selects files of one directory through paths that differ in case,
    /// and the files of a run that uses one spelling throughout, although it is not the one on the disk. Where names are
    /// case-sensitive, a symbolic link gives the directory its other spelling
    /// </summary>
    /// <param name="configurationDirectory">The directory of the <c>.editorconfig</c>, as on the disk</param>
    /// <param name="firstFile">The path of the first file, whose name on the disk is in lower case</param>
    /// <param name="secondFile">The path of the second file, whose name on the disk is in lower case</param>
    /// <param name="secondArgument">The argument that selects the second file</param>
    /// <param name="value">The value of the setting</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-028")]
    [Requirement("CLI-007")]
    [DataRow("w/src", "w/src/a.cs", "w/SRC/b.cs", "w/SRC/b.cs", "true", DisplayName = "Second file in upper case")]
    [DataRow("w/src", "w/SRC/b.cs", "w/src/a.cs", "w/src/a.cs", "true", DisplayName = "First file in upper case")]
    [DataRow("w/src", "w/src/a.g.cs", "w/SRC/b.g.cs", "w/SRC/b.g.cs", "false", DisplayName = "Generated names declared not generated")]
    [DataRow("w", "w/src/x/a.cs", "W/src/y/b.cs", "W/src/y/b.cs", "true", DisplayName = "Another parent directory")]
    [DataRow("w/src", "w/src/a.cs", "w/SRC/inner/b.cs", "w/SRC/inner", "true", DisplayName = "A directory beside a file")]
    [DataRow("w/src", "w/SRC/a.cs", "w/SRC/b.cs", "w/SRC/b.cs", "true", DisplayName = "One spelling that is not the one on the disk")]
    public async Task SettingReachesFilesSelectedThroughAnySpellingOfTheirDirectory(string configurationDirectory,
                                                                                    string firstFile,
                                                                                    string secondFile,
                                                                                    string secondArgument,
                                                                                    string value)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            foreach (var file in new[] { firstFile, secondFile })
            {
                tempDir.CreateFile(ToPlatformPath(file.ToLowerInvariant()), SingleFileCheck.UnformattedSource);
            }

            tempDir.CreateFile(ToPlatformPath($"{configurationDirectory}/.editorconfig"), $"[*.cs]\ngenerated_code = {value}\n");

            foreach (var file in new[] { firstFile, secondFile })
            {
                LinkOtherSpellings(tempDir.Path, file);
            }

            await AssertBothFiles(Path.Combine(tempDir.Path, ToPlatformPath(firstFile)),
                                  Path.Combine(tempDir.Path, ToPlatformPath(secondFile)),
                                  Path.Combine(tempDir.Path, ToPlatformPath(secondArgument)),
                                  value == "true");
        }
    }

    /// <summary>
    /// Verifies that on Windows, the setting reaches the files of a run that selects them through both casings of the drive letter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    [Requirement("CLI-028")]
    [Requirement("CLI-007")]
    public async Task OnWindowsTheSettingReachesFilesSelectedThroughBothCasingsOfTheDriveLetter()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var firstPath = tempDir.CreateFile("a.cs", SingleFileCheck.UnformattedSource);
            var secondPath = tempDir.CreateFile("b.cs", SingleFileCheck.UnformattedSource);
            var driveLetter = char.IsUpper(secondPath[0]) ? char.ToLowerInvariant(secondPath[0]) : char.ToUpperInvariant(secondPath[0]);

            secondPath = driveLetter + secondPath[1..];

            tempDir.CreateFile(".editorconfig", AllGenerated);

            await AssertBothFiles(firstPath, secondPath, secondPath, isGenerated: true);
        }
    }

    /// <summary>
    /// Verifies that on Linux, two directories whose names differ only in case are two directories, each with its own setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [OSCondition(OperatingSystems.Linux)]
    [Requirement("CLI-028")]
    public async Task OnLinuxDirectoriesDifferingOnlyInCaseHaveTheirOwnSettings()
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var lowerPath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), SingleFileCheck.UnformattedSource);
            var upperPath = tempDir.CreateFile(Path.Combine("SRC", "Model.cs"), SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(Path.Combine("src", ".editorconfig"), AllGenerated);
            tempDir.CreateFile(Path.Combine("SRC", ".editorconfig"), "[*.cs]\ngenerated_code = false\n");

            var (exitCode, output, error) = await SingleFileCheck.Run("--check", "--verbose", lowerPath, upperPath);

            Assert.AreEqual(ToConsoleText($"Skipped (generated): {lowerPath}",
                                          $"Not formatted: {upperPath}",
                                          string.Empty,
                                          "1 of 1 file(s) need formatting.",
                                          "Skipped 1 generated file(s)."),
                            output);
            Assert.AreEqual(string.Empty, error);
            Assert.AreEqual(ExitCodes.FormattingNeeded, exitCode);
        }
    }

    /// <summary>
    /// Asserts the outcome of an unmarked file whose directory holds a nearer <c>.editorconfig</c> below one that declares
    /// every C# file generated
    /// </summary>
    /// <param name="nearer">The text of the nearer file</param>
    /// <param name="outcome">The outcome of an unmarked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertOutcomeOfNearerFile(string nearer, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(Path.Combine("src", "Model.cs"), SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", AllGenerated);
            tempDir.CreateFile(Path.Combine("src", ".editorconfig"), nearer);

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    /// <summary>
    /// Asserts the outcome of an unmarked file when a section with the given header, which declares its files not generated,
    /// follows a section that declares every C# file generated
    /// </summary>
    /// <param name="header">The section header</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertOutcomeOfSectionHeader(string header, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.UnformattedSource);

            tempDir.CreateFile(".editorconfig", $"{AllGenerated}\n{header}\ngenerated_code = false\n");

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    /// <summary>
    /// Runs <c>--check --verbose</c> over two unformatted files and asserts that their setting decided both of them
    /// </summary>
    /// <param name="firstPath">The full path of the first file, which selects it</param>
    /// <param name="secondPath">The full path of the second file, as the run selects it</param>
    /// <param name="secondArgument">The argument that selects the second file</param>
    /// <param name="isGenerated">The value of the setting</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertBothFiles(string firstPath, string secondPath, string secondArgument, bool isGenerated)
    {
        var (exitCode, output, error) = await SingleFileCheck.Run("--check", "--verbose", firstPath, secondArgument);
        var expected = isGenerated
                           ? ToConsoleText($"Skipped (generated): {firstPath}",
                                           $"Skipped (generated): {secondPath}",
                                           string.Empty,
                                           "0 of 0 file(s) need formatting.",
                                           "Skipped 2 generated file(s).")
                           : ToConsoleText($"Not formatted: {firstPath}",
                                           $"Not formatted: {secondPath}",
                                           string.Empty,
                                           "2 of 2 file(s) need formatting.");

        Assert.AreEqual(expected, output, $"Standard error: {error}");
        Assert.AreEqual(string.Empty, error);
        Assert.AreEqual(isGenerated ? ExitCodes.Success : ExitCodes.FormattingNeeded, exitCode);
    }

    /// <summary>
    /// Makes every directory of a path reachable in the spelling of the path: where the file system does not find it already, by a
    /// symbolic link to the directory with the name in lower case
    /// </summary>
    /// <param name="root">The full path of the directory the path starts in</param>
    /// <param name="path">The path, separated by <c>/</c></param>
    private static void LinkOtherSpellings(string root, string path)
    {
        var current = root;

        foreach (var segment in path.Split('/')[..^1])
        {
            var next = Path.Combine(current, segment);

            if (Directory.Exists(next) == false)
            {
                Directory.CreateSymbolicLink(next, Path.Combine(current, segment.ToLowerInvariant()));
            }

            current = next;
        }
    }

    /// <summary>
    /// Writes a path with the separator of the platform
    /// </summary>
    /// <param name="path">The path, separated by <c>/</c></param>
    /// <returns>The path</returns>
    private static string ToPlatformPath(string path)
    {
        return path.Replace('/', Path.DirectorySeparatorChar);
    }

    /// <summary>
    /// Joins lines as the console writes them
    /// </summary>
    /// <param name="lines">The lines</param>
    /// <returns>The text</returns>
    private static string ToConsoleText(params string[] lines)
    {
        return string.Concat(lines.Select(line => line + Environment.NewLine));
    }

    /// <summary>
    /// Encodes a text
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="encoding">The kind of the encoding</param>
    /// <returns>The bytes, with the byte order mark of the encoding</returns>
    private static byte[] Encode(string text, string encoding)
    {
        return encoding switch
               {
                   "windows-1252" => Encoding.Latin1.GetBytes(text),
                   "utf-8" => new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text),
                   "utf-8-bom" => WithByteOrderMark(new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), text),
                   "utf-16-le" => WithByteOrderMark(Encoding.Unicode, text),
                   "utf-16-be" => WithByteOrderMark(Encoding.BigEndianUnicode, text),
                   "utf-32-le" => WithByteOrderMark(Encoding.UTF32, text),
                   "utf-16-unpaired-surrogate" => WithUnpairedSurrogate(text),
                   "utf-16-odd-length" => [.. WithByteOrderMark(Encoding.Unicode, text), 0x41],
                   _ => throw new AssertFailedException($"Unknown encoding {encoding}."),
               };
    }

    /// <summary>
    /// Encodes a text behind the byte order mark of its encoding
    /// </summary>
    /// <param name="encoding">The encoding</param>
    /// <param name="text">The text</param>
    /// <returns>The bytes</returns>
    private static byte[] WithByteOrderMark(Encoding encoding, string text)
    {
        return [.. encoding.GetPreamble(), .. encoding.GetBytes(text)];
    }

    /// <summary>
    /// Encodes a text in UTF-16 and replaces the first character behind the number sign of its first comment by an unpaired surrogate
    /// </summary>
    /// <param name="text">The text, which starts with a comment</param>
    /// <returns>The bytes</returns>
    private static byte[] WithUnpairedSurrogate(string text)
    {
        List<byte> bytes = [.. WithByteOrderMark(Encoding.Unicode, text)];

        // Two bytes of the byte order mark and two of the number sign stand in front of the replaced character
        bytes[4] = 0x00;
        bytes[5] = 0xD8;

        return [.. bytes];
    }

    #endregion // Methods
}
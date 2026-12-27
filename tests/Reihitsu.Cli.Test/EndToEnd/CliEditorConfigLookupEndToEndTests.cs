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
    /// Verifies the CLI-028 table of a nearer <c>.editorconfig</c> below one that declares every C# file generated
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
    [DataRow("root = true\n", SingleFileCheck.NotFormatted, DisplayName = "root = true")]
    [DataRow("root = TRUE\n", SingleFileCheck.NotFormatted, DisplayName = "root = TRUE")]
    [DataRow("ROOT = true\n", SingleFileCheck.NotFormatted, DisplayName = "ROOT = true")]
    [DataRow("root: true # top\n", SingleFileCheck.NotFormatted, DisplayName = "root with a colon and a comment")]
    [DataRow("root = false\nroot = true\n", SingleFileCheck.NotFormatted, DisplayName = "root false, then true")]
    [DataRow("root = yes\n", SingleFileCheck.Generated, DisplayName = "root = yes")]
    [DataRow("root = true\nroot = false\n", SingleFileCheck.Generated, DisplayName = "root true, then false")]
    [DataRow("[*.cs]\nroot = true\n", SingleFileCheck.Generated, DisplayName = "root inside a section")]
    [DataRow("is_global = true\nroot = true\n", SingleFileCheck.Generated, DisplayName = "is_global = true and root")]
    [DataRow("is_global = false\nroot = true\n", SingleFileCheck.Generated, DisplayName = "is_global = false and root")]
    [DataRow("is_global =\nroot = true\n", SingleFileCheck.Generated, DisplayName = "Empty is_global and root")]
    [DataRow("IS_GLOBAL = true\nroot = true\n", SingleFileCheck.Generated, DisplayName = "IS_GLOBAL and root")]
    [DataRow("root = true\n\n[*.cs]\nis_global = true\n", SingleFileCheck.NotFormatted, DisplayName = "is_global inside a section")]
    public async Task NearerFileBelowOneThatDeclaresFilesGenerated(string nearer, string outcome)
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
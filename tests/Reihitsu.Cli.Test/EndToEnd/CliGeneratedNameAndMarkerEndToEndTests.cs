using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Test.Helpers;

namespace Reihitsu.Cli.Test.EndToEnd;

/// <summary>
/// End-to-end tests for the file names (SHARED-GEN-001) and the header markers (SHARED-GEN-002) by which <c>reihitsu-format</c> skips a
/// file as generated when no setting decides it (CLI-007)
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("E2E")]
public class CliGeneratedNameAndMarkerEndToEndTests
{
    #region Methods

    /// <summary>
    /// Verifies that the names of SHARED-GEN-001 mark an unmarked file as generated, in any casing
    /// </summary>
    /// <param name="fileName">The name of the file</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-001")]
    [DataRow("Model.g.cs", SingleFileCheck.Generated)]
    [DataRow("Model.g.i.cs", SingleFileCheck.Generated)]
    [DataRow("Model.Designer.cs", SingleFileCheck.Generated)]
    [DataRow("Model.designer.cs", SingleFileCheck.Generated)]
    [DataRow("Model.generated.cs", SingleFileCheck.Generated)]
    [DataRow("Model.Generated.cs", SingleFileCheck.Generated)]
    [DataRow("TemporaryGeneratedFile_Model.cs", SingleFileCheck.Generated)]
    [DataRow("temporarygeneratedfile_model.cs", SingleFileCheck.Generated)]
    [DataRow(".g.cs", SingleFileCheck.Generated)]
    public async Task NameOfGeneratedCodeMarksAnUnmarkedFileAsGenerated(string fileName, string outcome)
    {
        await AssertOutcomeOfName(fileName, outcome);
    }

    /// <summary>
    /// Verifies that a name that is none of those of SHARED-GEN-001, also one that only resembles them, does not mark an
    /// unmarked file as generated
    /// </summary>
    /// <param name="fileName">The name of the file</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-001")]
    [DataRow("Modelgenerated.cs", SingleFileCheck.NotFormatted)]
    [DataRow("generated.cs", SingleFileCheck.NotFormatted)]
    [DataRow("Model.generated.x.cs", SingleFileCheck.NotFormatted)]
    [DataRow("Model.g.x.cs", SingleFileCheck.NotFormatted)]
    [DataRow("MyTemporaryGeneratedFile_Model.cs", SingleFileCheck.NotFormatted)]
    [DataRow("TemporaryGeneratedFileModel.cs", SingleFileCheck.NotFormatted)]
    [DataRow("Model.cs", SingleFileCheck.NotFormatted)]
    public async Task OtherNameDoesNotMarkAnUnmarkedFileAsGenerated(string fileName, string outcome)
    {
        await AssertOutcomeOfName(fileName, outcome);
    }

    /// <summary>
    /// Verifies that the directory of a file does not count for its name
    /// </summary>
    /// <param name="directory">The name of the directory</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-001")]
    [DataRow("TemporaryGeneratedFile_Models")]
    [DataRow("Model.generated.cs")]
    public async Task DirectoryNameDoesNotMarkAFileAsGenerated(string directory)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(System.IO.Path.Combine(directory, "Model.cs"), SingleFileCheck.UnformattedSource);

            await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.NotFormatted);
        }
    }

    /// <summary>
    /// Verifies that a file with one of the names is skipped as generated whatever it holds
    /// </summary>
    /// <param name="content">The kind of the content</param>
    /// <param name="hasUtf8Bom">Whether <c>--utf8-bom</c> is given</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("CLI-008")]
    [DataRow("syntax-error", false, DisplayName = "Syntax error")]
    [DataRow("not-decodable", false, DisplayName = "Invalid bytes")]
    [DataRow("hidden-code", false, DisplayName = "Hidden code")]
    [DataRow("unsupported", false, DisplayName = "Unsupported syntax")]
    [DataRow("formatted", true, DisplayName = "Other encoding")]
    public async Task FileWithAGeneratedNameIsSkippedWhateverItHolds(string content, bool hasUtf8Bom)
    {
        foreach (var fileName in new[] { "Model.generated.cs", "TemporaryGeneratedFile_Model.cs" })
        {
            using (var tempDir = new TemporaryDirectoryFixture())
            {
                var filePath = tempDir.CreateFile(fileName, SingleFileCheck.CreateContent(content, string.Empty));

                await SingleFileCheck.AssertOutcome(filePath, SingleFileCheck.Generated, hasUtf8Bom ? ["--utf8-bom"] : []);
            }
        }
    }

    /// <summary>
    /// Verifies which first line marks an ordinary file as generated: the marker in lower case in an ordinary comment does, and in
    /// another casing or in a documentation comment it does not
    /// </summary>
    /// <param name="header">The first line</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-002")]
    [DataRow("// <auto-generated/>", SingleFileCheck.Generated)]
    [DataRow("// <autogenerated/>", SingleFileCheck.Generated)]
    [DataRow("/* <auto-generated/> */", SingleFileCheck.Generated)]
    [DataRow("// <Auto-Generated/>", SingleFileCheck.NotFormatted)]
    [DataRow("/// <auto-generated/>", SingleFileCheck.NotFormatted)]
    [DataRow("/** <auto-generated/> */", SingleFileCheck.NotFormatted)]
    public async Task HeaderDecidesWithoutNameAndSetting(string header, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile("Model.cs", $"{header}\n{SingleFileCheck.UnformattedSource}");

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    /// <summary>
    /// Verifies that a file whose marker does not count is processed like any other, whatever it holds
    /// </summary>
    /// <param name="content">The kind of the content</param>
    /// <param name="outcome">The outcome</param>
    /// <param name="hasUtf8Bom">Whether <c>--utf8-bom</c> is given</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous test</returns>
    [TestMethod]
    [Requirement("CLI-007")]
    [Requirement("SHARED-GEN-002")]
    [DataRow("syntax-error", SingleFileCheck.SyntaxErrors, false, DisplayName = "Syntax error")]
    [DataRow("not-decodable", SingleFileCheck.CouldNotDecode, false, DisplayName = "Invalid bytes")]
    [DataRow("hidden-code", SingleFileCheck.HiddenCode, false, DisplayName = "Hidden code")]
    [DataRow("unsupported", SingleFileCheck.Unsupported, false, DisplayName = "Unsupported syntax")]
    [DataRow("formatted", SingleFileCheck.NotFormatted, true, DisplayName = "Other encoding")]
    public async Task FileWhoseMarkerDoesNotCountIsProcessedLikeAnyOther(string content, string outcome, bool hasUtf8Bom)
    {
        foreach (var header in new[] { "// <Auto-Generated/>\n", "/// <auto-generated/>\n" })
        {
            using (var tempDir = new TemporaryDirectoryFixture())
            {
                var filePath = tempDir.CreateFile("Model.cs", SingleFileCheck.CreateContent(content, header));

                await SingleFileCheck.AssertOutcome(filePath, outcome, hasUtf8Bom ? ["--utf8-bom"] : []);
            }
        }
    }

    /// <summary>
    /// Asserts the outcome of an unmarked file of the given name when no setting decides it
    /// </summary>
    /// <param name="fileName">The name of the file</param>
    /// <param name="outcome">The outcome</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertOutcomeOfName(string fileName, string outcome)
    {
        using (var tempDir = new TemporaryDirectoryFixture())
        {
            var filePath = tempDir.CreateFile(fileName, SingleFileCheck.UnformattedSource);

            await SingleFileCheck.AssertOutcome(filePath, outcome);
        }
    }

    #endregion // Methods
}
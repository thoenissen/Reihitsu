using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.ArchitectureTests.Helpers;

/// <summary>
/// Tests for <see cref="TemporaryDocuments"/>, the one decision of which repository files are temporary documents.
/// The note paths are composed from <see cref="TemporaryDocuments.NotesFolder"/> so that this source does not name a
/// note itself
/// </summary>
[TestClass]
public sealed class TemporaryDocumentsTests
{
    #region Tests

    /// <summary>
    /// Verifies that every file below the runs' working folder is temporary, directly in it, in a run's folder, and
    /// deeper, and that a dated note, and any other file below the notes folder apart from its README, is temporary
    /// </summary>
    /// <param name="relativePath">Repository-relative path</param>
    [TestMethod]
    [DataRow(TemporaryDocuments.RunWorkFolder + "overview.md")]
    [DataRow(TemporaryDocuments.RunWorkFolder + "sample-run/00-lead.md")]
    [DataRow(TemporaryDocuments.RunWorkFolder + "sample-run/fixtures/Sample.cs")]
    [DataRow(TemporaryDocuments.NotesFolder + "2026-01-01-run.md")]
    [DataRow(TemporaryDocuments.NotesFolder + "draft.txt")]
    [DataRow(TemporaryDocuments.NotesFolder + "archive/README.md")]
    public void FileBelowTemporaryFolderIsTemporary(string relativePath)
    {
        // Act
        var isTemporary = TemporaryDocuments.IsTemporary(relativePath);

        // Assert
        Assert.IsTrue(isTemporary);
    }

    /// <summary>
    /// Verifies that the notes folder's README is permanent
    /// </summary>
    [TestMethod]
    public void NotesReadmeIsNotTemporary()
    {
        // Act
        var isTemporary = TemporaryDocuments.IsTemporary(TemporaryDocuments.NotesReadme);

        // Assert
        Assert.IsFalse(isTemporary);
    }

    /// <summary>
    /// Verifies that a file next to the temporary folders is permanent: one whose path only starts like a temporary
    /// folder, one in a folder of that name below another folder, and one in the folders around them
    /// </summary>
    /// <param name="relativePath">Repository-relative path</param>
    [TestMethod]
    [DataRow("sdd/workflow.md")]
    [DataRow("sdd/work-archive/run.md")]
    [DataRow("sdd/README.md")]
    [DataRow("documentation/sdd/work/page.md")]
    [DataRow("src/Sample/work/Sample.md")]
    [DataRow("squad/README.md")]
    [DataRow("squad/notes.md")]
    [DataRow("squad/notes-archive/run.md")]
    [DataRow("documentation/squad/" + TemporaryDocuments.NotesFolderName + "/run.md")]
    [DataRow("README.md")]
    public void FileOutsideTemporaryFoldersIsNotTemporary(string relativePath)
    {
        // Act
        var isTemporary = TemporaryDocuments.IsTemporary(relativePath);

        // Assert
        Assert.IsFalse(isTemporary);
    }

    #endregion // Tests
}
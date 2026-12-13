using System;

namespace Reihitsu.ArchitectureTests.Helpers;

/// <summary>
/// Decides which repository files are temporary documents that a scan of the repository's permanent files skips:
/// every file below the squad runs' working folder, which is deleted before a run's pull request is merged, and
/// every file below the squad's notes folder except its <c>README.md</c>, since notes are deleted once folded into a
/// rule while the README describes the folder and stays. Version control and build output are not documents and are
/// each scan's own decision, as <see cref="BuildOutputDirectories"/> states
/// </summary>
internal static class TemporaryDocuments
{
    #region Constants

    /// <summary>
    /// Name of the folder segment that holds the squad's notes, for a scan that matches references to a note by
    /// that segment
    /// </summary>
    internal const string NotesFolderName = "notes";

    /// <summary>
    /// The squad's notes folder relative to the repository root, with forward slashes and a trailing slash
    /// </summary>
    internal const string NotesFolder = "squad/" + NotesFolderName + "/";

    /// <summary>
    /// The permanent description of the notes folder relative to the repository root, the one file in that folder
    /// that is not temporary
    /// </summary>
    internal const string NotesReadme = NotesFolder + "README.md";

    /// <summary>
    /// Name of the folder segment that holds the squad runs' working docs, for a scan that matches references to a
    /// run folder by that segment
    /// </summary>
    internal const string RunWorkFolderName = "work";

    /// <summary>
    /// The folder of the squad runs' working docs relative to the repository root, with forward slashes and a
    /// trailing slash
    /// </summary>
    internal const string RunWorkFolder = "sdd/" + RunWorkFolderName + "/";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Determines whether a file is a temporary document
    /// </summary>
    /// <param name="relativePath">Path of the file relative to the repository root, with forward slashes</param>
    /// <returns><see langword="true"/> for a file below the runs' working folder, or below the notes folder other than its README; otherwise, <see langword="false"/></returns>
    internal static bool IsTemporary(string relativePath)
    {
        return relativePath.StartsWith(RunWorkFolder, StringComparison.Ordinal)
               || (relativePath.StartsWith(NotesFolder, StringComparison.Ordinal)
                   && string.Equals(relativePath, NotesReadme, StringComparison.Ordinal) == false);
    }

    #endregion // Methods
}
using System;
using System.Collections.Generic;

namespace Reihitsu.ArchitectureTests.Helpers;

/// <summary>
/// Locates the squad's deferred register and finds the permanent files that name one of its entries. An entry is
/// deleted once it is promoted to an issue, so no file outside the register names one; the register's
/// <c>README.md</c> describes the register and stays, so it may be named. Unlike the notes, the entries are permanent
/// documents for every other scan
/// </summary>
internal static class DeferredRegister
{
    #region Constants

    /// <summary>
    /// Name of the folder segment that holds the register, for a scan that matches references to an entry by that
    /// segment
    /// </summary>
    internal const string FolderName = "deferred";

    /// <summary>
    /// The register's folder relative to the repository root, with forward slashes and a trailing slash
    /// </summary>
    internal const string Folder = "squad/" + FolderName + "/";

    /// <summary>
    /// The permanent description of the register relative to the repository root, the one file in the folder that
    /// is not an entry
    /// </summary>
    internal const string Readme = Folder + "README.md";

    /// <summary>
    /// File name of the register's description
    /// </summary>
    private const string ReadmeFileName = "README.md";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Scans every text file under <paramref name="root"/> outside the register and outside the temporary documents
    /// for references to a register entry
    /// </summary>
    /// <param name="root">Directory to scan</param>
    /// <returns>One <c>path:line: reference</c> entry per reference, with the path relative to <paramref name="root"/></returns>
    internal static List<string> FindEntryReferences(string root)
    {
        return SquadFolderReferences.Find(root, FolderName, name => string.Equals(name, ReadmeFileName, StringComparison.Ordinal) == false);
    }

    #endregion // Methods
}
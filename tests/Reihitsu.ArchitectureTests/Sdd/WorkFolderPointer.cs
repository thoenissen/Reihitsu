namespace Reihitsu.ArchitectureTests.Sdd;

/// <summary>
/// One pointer into a squad run's working folder found by a <see cref="WorkFolderPointerTests"/> scan
/// </summary>
/// <param name="FilePath">Path of the change doc or spec carrying the pointer, relative to the scanned root, with forward slashes</param>
/// <param name="Line">One-based line number of the pointer</param>
/// <param name="MatchedText">The matched pointer text: a path into a run's working folder or a handover named by number</param>
internal readonly record struct WorkFolderPointer(string FilePath, int Line, string MatchedText);
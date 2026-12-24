namespace Reihitsu.Playground;

/// <summary>
/// One note about the cognitive complexity, shown left of the line it belongs to (PLAY-017)
/// </summary>
/// <param name="Text">The text of the note</param>
/// <param name="IsReported">Whether the note is the total of a member that RH2009 reports, which is shown in red (PLAY-020)</param>
public sealed record PlaygroundComplexityNote(string Text, bool IsReported);
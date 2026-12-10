namespace Reihitsu.Tooling.Enumerations;

/// <summary>
/// Represents how a gap between two tokens differs between the formatted written file and the formatted trivia-free form
/// </summary>
internal enum TriviaFreeGapKind
{
    /// <summary>
    /// The written file has a line break in the gap, the trivia-free form has none
    /// </summary>
    BreakMissing,

    /// <summary>
    /// The trivia-free form has a line break in the gap, the written file has none
    /// </summary>
    BreakExtra,

    /// <summary>
    /// Both have a line break in the gap, the written file more of them
    /// </summary>
    BlankMissing,

    /// <summary>
    /// Both have a line break in the gap, the trivia-free form more of them
    /// </summary>
    BlankExtra,

    /// <summary>
    /// Both have the same number of line breaks in the gap, and the next line starts in another column
    /// </summary>
    Indent,

    /// <summary>
    /// Neither has a line break in the gap, and the gap holds another number of spaces
    /// </summary>
    Space
}
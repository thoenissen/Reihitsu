namespace Reihitsu.Tooling.Enumerations;

/// <summary>
/// Represents how the trivia-free measurement ended for one file of a corpus
/// </summary>
internal enum TriviaFreeFileStatus
{
    /// <summary>
    /// The formatter skips the file because its header marks it as generated
    /// </summary>
    SkippedGenerated,

    /// <summary>
    /// The formatter skips the file because it has a syntax error
    /// </summary>
    SkippedSyntaxErrors,

    /// <summary>
    /// The formatter skips the file because it holds code another build configuration hides
    /// </summary>
    SkippedHiddenCode,

    /// <summary>
    /// The file has a directive other than <c>#region</c> and <c>#endregion</c>, so it is not measured
    /// </summary>
    ExcludedForDirectives,

    /// <summary>
    /// Removing the comments changed the file's tokens or made it fail to parse, so it is not measured
    /// </summary>
    CommentRemovalFailed,

    /// <summary>
    /// The measurement itself failed with an exception outside the formatter, so the file is not measured
    /// </summary>
    MeasurementError,

    /// <summary>
    /// Formatting the trivia-free form gives the same text as formatting the file without comments, apart from line endings,
    /// the end of the file, and accepted gaps
    /// </summary>
    Passed,

    /// <summary>
    /// Formatting the trivia-free form gives a different text than formatting the file without comments in at least one gap
    /// that is not accepted
    /// </summary>
    Differs,

    /// <summary>
    /// The formatter refused one of the two inputs as unsupported
    /// </summary>
    Unsupported,

    /// <summary>
    /// The formatter threw on one of the two inputs, or its skip check skipped one of them
    /// </summary>
    FormatterError,

    /// <summary>
    /// No trivia-free form with the file's tokens could be written
    /// </summary>
    MinifierFailed,

    /// <summary>
    /// One of the two formatted outputs does not parse, or does not have the file's tokens
    /// </summary>
    InvalidOutput
}
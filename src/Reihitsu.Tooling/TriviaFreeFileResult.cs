using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// The trivia-free measurement of one file of a corpus
/// </summary>
internal sealed class TriviaFreeFileResult
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TriviaFreeFileResult"/> class
    /// </summary>
    /// <param name="path">Path of the file relative to its corpus, with forward slashes</param>
    /// <param name="status">How the measurement ended</param>
    /// <param name="detail">What the report names next to the file: the directives, the refused shape, or the error; otherwise <see langword="null"/></param>
    /// <param name="differences">Gaps in which the two formatted outputs differ</param>
    public TriviaFreeFileResult(string path, TriviaFreeFileStatus status, string detail, IReadOnlyList<TriviaFreeGapDifference> differences)
    {
        Path = path;
        Status = status;
        Detail = detail;
        Differences = differences;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Path of the file relative to its corpus, with forward slashes
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// How the measurement ended
    /// </summary>
    public TriviaFreeFileStatus Status { get; }

    /// <summary>
    /// What the report names next to the file: the directives of an excluded file, the shape the formatter refused, or the
    /// error; otherwise <see langword="null"/>
    /// </summary>
    public string Detail { get; }

    /// <summary>
    /// Gaps in which the two formatted outputs differ; empty unless the file <see cref="TriviaFreeFileStatus.Differs"/>, or
    /// <see cref="TriviaFreeFileStatus.Passed"/> with accepted gaps only
    /// </summary>
    public IReadOnlyList<TriviaFreeGapDifference> Differences { get; }

    /// <summary>
    /// Whether the file counts in the pass rate: it reached the comparison of its two formatted outputs, or failed on the way
    /// there in the formatter or the minifier, whatever the result
    /// </summary>
    public bool IsMeasured => Status is TriviaFreeFileStatus.Passed
                                     or TriviaFreeFileStatus.Differs
                                     or TriviaFreeFileStatus.Unsupported
                                     or TriviaFreeFileStatus.FormatterError
                                     or TriviaFreeFileStatus.MinifierFailed
                                     or TriviaFreeFileStatus.InvalidOutput;

    #endregion // Properties
}
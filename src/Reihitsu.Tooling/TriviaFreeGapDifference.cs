using Reihitsu.Tooling.Enumerations;

namespace Reihitsu.Tooling;

/// <summary>
/// One gap between two tokens in which the formatted written file and the formatted trivia-free form differ
/// </summary>
internal sealed class TriviaFreeGapDifference
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TriviaFreeGapDifference"/> class
    /// </summary>
    /// <param name="kind">How the gap differs</param>
    /// <param name="ownerKind">Kind of the smallest syntax node that holds both tokens of the gap</param>
    /// <param name="isAccepted">Whether the gap is an accepted gap, which does not fail the file</param>
    /// <param name="line">One-based line of the gap's right token in the formatted written file</param>
    /// <param name="triviaFreeExample">Fragment around the gap in the trivia-free form</param>
    /// <param name="triviaFreeFormattedExample">Fragment around the gap in the formatted trivia-free form</param>
    /// <param name="writtenFormattedExample">Fragment around the gap in the formatted written file</param>
    public TriviaFreeGapDifference(TriviaFreeGapKind kind,
                                   string ownerKind,
                                   bool isAccepted,
                                   int line,
                                   string triviaFreeExample,
                                   string triviaFreeFormattedExample,
                                   string writtenFormattedExample)
    {
        Kind = kind;
        OwnerKind = ownerKind;
        IsAccepted = isAccepted;
        Line = line;
        TriviaFreeExample = triviaFreeExample;
        TriviaFreeFormattedExample = triviaFreeFormattedExample;
        WrittenFormattedExample = writtenFormattedExample;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// How the gap differs
    /// </summary>
    public TriviaFreeGapKind Kind { get; }

    /// <summary>
    /// Kind of the smallest syntax node that holds both tokens of the gap, which decides the gap's class in the report
    /// </summary>
    public string OwnerKind { get; }

    /// <summary>
    /// Whether the gap is an accepted gap: an authored layout the formatter rightly keeps and cannot derive from the trivia-free
    /// form, which the report lists apart from the differing gaps and which does not fail the file
    /// </summary>
    public bool IsAccepted { get; }

    /// <summary>
    /// One-based line of the gap's right token in the formatted written file
    /// </summary>
    public int Line { get; }

    /// <summary>
    /// Fragment around the gap in the trivia-free form
    /// </summary>
    public string TriviaFreeExample { get; }

    /// <summary>
    /// Fragment around the gap in the formatted trivia-free form
    /// </summary>
    public string TriviaFreeFormattedExample { get; }

    /// <summary>
    /// Fragment around the gap in the formatted written file
    /// </summary>
    public string WrittenFormattedExample { get; }

    #endregion // Properties
}
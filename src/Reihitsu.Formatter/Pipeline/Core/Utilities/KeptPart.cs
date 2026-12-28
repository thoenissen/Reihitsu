using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// One part of a target and its kept code
/// </summary>
internal sealed class KeptPart
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="tokenCount">The number of tokens of the part</param>
    /// <param name="span">The span of the part in its document</param>
    /// <param name="keepsLinesAbove">Whether the lines above the part stay with it (FMT-PIPE-037)</param>
    public KeptPart(int tokenCount, TextSpan span, bool keepsLinesAbove)
    {
        Span = span;
        KeepsLinesAbove = keepsLinesAbove;
        OriginalColumns = new int[tokenCount];
        StartsLine = new bool[tokenCount];
        LeadingTrivia = new (SyntaxKind Kind, string Text, bool IsInactive)[tokenCount][];
        TrailingTrivia = new (SyntaxKind Kind, string Text, bool IsInactive)[tokenCount][];
        Joined = new bool[System.Math.Max(0, tokenCount - 1)];
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The span of the part in its document
    /// </summary>
    public TextSpan Span { get; }

    /// <summary>
    /// The column of each token in the document
    /// </summary>
    public int[] OriginalColumns { get; }

    /// <summary>
    /// Whether each token starts its line in the document
    /// </summary>
    public bool[] StartsLine { get; }

    /// <summary>
    /// The kept leading trivia of each token, as the values of each trivia (<see cref="KeptParts.ToValues"/>, FMT-PIPE-024)
    /// </summary>
    public (SyntaxKind Kind, string Text, bool IsInactive)[][] LeadingTrivia { get; }

    /// <summary>
    /// The kept trailing trivia of each token, as the values of each trivia (<see cref="KeptParts.ToValues"/>, FMT-PIPE-024)
    /// </summary>
    public (SyntaxKind Kind, string Text, bool IsInactive)[][] TrailingTrivia { get; }

    /// <summary>
    /// Whether a join removed the line break of each gap between two tokens
    /// </summary>
    public bool[] Joined { get; }

    /// <summary>
    /// Whether the lines above the part stay with it (FMT-PIPE-037)
    /// </summary>
    public bool KeepsLinesAbove { get; }

    /// <summary>
    /// The kept lines above the part, from the first that holds text through the last in front of the part's first line, each
    /// as the values of each of its trivia (FMT-PIPE-024); <see langword="null"/> when the part keeps none
    /// </summary>
    public (SyntaxKind Kind, string Text, bool IsInactive)[][] LinesAbove { get; set; }

    #endregion // Properties
}
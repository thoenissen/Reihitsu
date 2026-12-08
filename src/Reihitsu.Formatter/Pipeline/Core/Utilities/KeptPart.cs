using Microsoft.CodeAnalysis;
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
    public KeptPart(int tokenCount, TextSpan span)
    {
        Span = span;
        OriginalColumns = new int[tokenCount];
        StartsLine = new bool[tokenCount];
        LeadingTrivia = new (SyntaxKind Kind, string Text)[tokenCount][];
        TrailingTrivia = new (SyntaxKind Kind, string Text)[tokenCount][];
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
    /// The kept leading trivia of each token, as the kind and the text of each trivia (FMT-PIPE-024)
    /// </summary>
    public (SyntaxKind Kind, string Text)[][] LeadingTrivia { get; }

    /// <summary>
    /// The kept trailing trivia of each token, as the kind and the text of each trivia (FMT-PIPE-024)
    /// </summary>
    public (SyntaxKind Kind, string Text)[][] TrailingTrivia { get; }

    /// <summary>
    /// Whether a join removed the line break of each gap between two tokens
    /// </summary>
    public bool[] Joined { get; }

    #endregion // Properties
}
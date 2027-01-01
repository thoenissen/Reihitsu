using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// The inputs that every step of one placement of the kept parts shares (<see cref="KeptPartLayout"/>), and the leftmost
/// later line of the part that is being placed
/// </summary>
internal sealed class KeptPartPlacement
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="root">The root of the indentation phase</param>
    /// <param name="model">The layout model</param>
    /// <param name="context">The formatting context, which holds the parts</param>
    /// <param name="recordsFailures">Whether a part that cannot keep its lines is recorded</param>
    public KeptPartPlacement(SyntaxNode root, LayoutModel model, FormattingContext context, bool recordsFailures)
    {
        Root = root;
        Text = root.SyntaxTree.GetText();
        LineStarts = LineStartIndex.For(root.SyntaxTree);
        Model = model;
        KeptParts = context.KeptParts;
        RootLineStartColumn = context.RootLineStartColumn;
        RootFirstTokenColumn = context.RootFirstTokenColumn;
        EmbeddedStatementStart = context.AddsBraces
                                     ? default
                                     : SyntaxNodeUtilities.GetEmbeddedStatement(root)?.GetFirstToken() ?? default;
        RecordsFailures = recordsFailures;
        KeepsInactiveDirectives = context.KeepsInactiveDirectives(root);
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The root of the indentation phase
    /// </summary>
    public SyntaxNode Root { get; }

    /// <summary>
    /// The text of the root
    /// </summary>
    public SourceText Text { get; }

    /// <summary>
    /// The line starts of the root
    /// </summary>
    public LineStartIndex LineStarts { get; }

    /// <summary>
    /// The layout model
    /// </summary>
    public LayoutModel Model { get; }

    /// <summary>
    /// The parts
    /// </summary>
    public KeptParts KeptParts { get; }

    /// <summary>
    /// The column of the line on which the target starts, or <see langword="null"/> when the caller supplies none
    /// </summary>
    public int? RootLineStartColumn { get; }

    /// <summary>
    /// The column of the target's first token in its document, or <see langword="null"/> when the caller supplies none
    /// </summary>
    public int? RootFirstTokenColumn { get; }

    /// <summary>
    /// The first token of the target's embedded statement when the caller passes that statement as a part of its own
    /// (FMT-PIPE-045), or <see langword="default"/>
    /// </summary>
    public SyntaxToken EmbeddedStatementStart { get; }

    /// <summary>
    /// Whether a part that cannot keep its lines is recorded
    /// </summary>
    public bool RecordsFailures { get; }

    /// <summary>
    /// Whether the lines of inactive directives stay as written, their column included (FMT-PIPE-044)
    /// </summary>
    public bool KeepsInactiveDirectives { get; }

    /// <summary>
    /// The number of columns the first token of the part that is being placed moves
    /// </summary>
    public int PartShift { get; private set; }

    /// <summary>
    /// The leftmost column, as written, of the later lines counted so far of the part that is being placed
    /// (<see cref="CountLaterLine"/>), or <see langword="null"/> when none is counted
    /// </summary>
    public int? LeftmostLaterLineColumn { get; private set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Starts the placement of a part, of which no later line is counted yet
    /// </summary>
    /// <param name="partShift">The number of columns the part's first token moves</param>
    public void StartPart(int partShift)
    {
        PartShift = partShift;
        LeftmostLaterLineColumn = null;
    }

    /// <summary>
    /// Counts a later line of the part that is being placed when it moves by as many columns as the part's first token. A line
    /// that moves by another number, with a token a join moves, is not written from the part's first token alone and does not
    /// count (RH5120-009)
    /// </summary>
    /// <param name="writtenColumn">The column the line is written in</param>
    /// <param name="delta">The number of columns the line moves</param>
    public void CountLaterLine(int writtenColumn, int delta)
    {
        if (delta == PartShift)
        {
            LeftmostLaterLineColumn = Math.Min(LeftmostLaterLineColumn ?? writtenColumn, writtenColumn);
        }
    }

    #endregion // Methods
}
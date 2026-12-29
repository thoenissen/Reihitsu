using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// The inputs that every step of one placement of the kept parts shares (<see cref="KeptPartLayout"/>)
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
    /// Whether a part that cannot keep its lines is recorded
    /// </summary>
    public bool RecordsFailures { get; }

    /// <summary>
    /// Whether the lines of inactive directives stay as written, their column included (FMT-PIPE-044)
    /// </summary>
    public bool KeepsInactiveDirectives { get; }

    #endregion // Properties
}
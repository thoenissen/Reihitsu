using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Data;

/// <summary>
/// Carries state through the formatting pipeline.
/// Immutable — a single shared instance is passed to every phase — apart from the parts of the layout-only mode
/// (<see cref="KeptParts"/>), which record what the phases did to them
/// </summary>
internal record FormattingContext
{
    #region Constants

    /// <summary>
    /// Indentation unit: 4 spaces (non-configurable)
    /// </summary>
    public const int IndentSize = SyntaxIndentationUtilities.IndentSize;

    /// <summary>
    /// The maximum line length a run takes when its caller passes none: the default of the setting
    /// <c>formatting.maximumLineLength</c> (SHARED-LIMIT-003, FMT-PIPE-040)
    /// </summary>
    public const int DefaultMaximumLineLength = 150;

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="endOfLine">End-of-line sequence</param>
    /// <param name="baseIndentLevel">The base indentation level for isolated node formatting</param>
    /// <param name="languageVersion">
    /// The C# language version the source targets. It is resolved through <see cref="LanguageVersionResolver.Resolve(Microsoft.CodeAnalysis.CSharp.LanguageVersion)"/>,
    /// so <see cref="LanguageVersion.Default"/> stands for <see cref="LanguageVersionResolver.MaxSupportedLanguageVersion"/>
    /// </param>
    public FormattingContext(string endOfLine, int baseIndentLevel = 0, LanguageVersion languageVersion = LanguageVersion.Default)
    {
        EndOfLine = endOfLine;
        BaseIndentLevel = baseIndentLevel;
        LanguageVersion = LanguageVersionResolver.Resolve(languageVersion);
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// End-of-line sequence
    /// </summary>
    public string EndOfLine { get; }

    /// <summary>
    /// The depth of the formatting root, in indentation levels. A node-level entry point formats its root without a parent
    /// (FMT-PIPE-023), so this level stands for the scopes around the root that the root no longer reaches: the depth the
    /// indentation phase gives the root's first token at its position in its document (FMT-PIPE-012)
    /// </summary>
    public int BaseIndentLevel { get; }

    /// <summary>
    /// Whether node-scoped formatting should preserve one serialized line break before documentation at the formatting-root boundary
    /// </summary>
    public bool PreserveRootDocumentationBoundary { get; init; }

    /// <summary>
    /// The configurable structural transforms this run must skip. Every transform runs unless it is listed here
    /// </summary>
    public ConfigurableStructuralTransforms DisabledStructuralTransforms { get; init; } = ConfigurableStructuralTransforms.None;

    /// <summary>
    /// Whether the phases add braces the author left out: around an unbraced body (FMT-STRUCT-001), around the statements of a
    /// switch section (FMT-SWITCH-001), and as the block body of an expression-bodied local function (FMT-STRUCT-004). Only the
    /// layout-only mode of <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/>
    /// sets it to <see langword="false"/>, when the target's embedded statement is a part (FMT-PIPE-045)
    /// </summary>
    public bool AddsBraces { get; init; } = true;

    /// <summary>
    /// The concrete C# language version the source targets, never newer than <see cref="LanguageVersionResolver.MaxSupportedLanguageVersion"/>
    /// and never a symbolic value such as <see cref="LanguageVersion.Latest"/> or <see cref="LanguageVersion.Preview"/>.
    /// Version-dependent rules read it instead of a node's parse options, which an earlier rewrite can reset to the defaults
    /// </summary>
    public LanguageVersion LanguageVersion { get; }

    /// <summary>
    /// The column of the formatting root's first token in its document (FMT-PIPE-017). The indentation phase lays out the
    /// root with the columns it gives the root at its depth, shifted so that the first token keeps this column, and nothing
    /// moves a line after the last phase. Only <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/> and
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> supply it. Every other entry point leaves it at
    /// <see langword="null"/>, which lays out the root at its depth
    /// </summary>
    public int? RootFirstTokenColumn { get; init; }

    /// <summary>
    /// The fact about the code above the formatting root that the member-access chain rule reads (FMT-PIPE-024): whether
    /// the root's parent continues the root's chain. The rule
    /// (<see cref="FluentChain.IsOutermostChainNode(Microsoft.CodeAnalysis.SyntaxNode, FluentChainBoundary)"/>) reads it for
    /// the root itself only. Only <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/> supplies it. Every other entry
    /// point leaves it at <see langword="default"/>, which decides the root as a chain of its own
    /// </summary>
    public FluentChainBoundary RootChainBoundary { get; init; }

    /// <summary>
    /// The facts about the construct the formatting root stands in in its document (FMT-PIPE-024): one flag for each decision
    /// of the line-break phase that reads the root's ancestors, which a root without a parent does not reach. Only
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/> and
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> supply them. Every other entry point leaves them at
    /// <see cref="RootConstructs.None"/>, which decides the root as a construct of its own
    /// </summary>
    public RootConstructs RootConstruct { get; init; }

    /// <summary>
    /// Whether the region phase applies the region requirements (FMT-REGION) to <c>#region</c> and <c>#endregion</c>
    /// directives. It defaults to <see langword="true"/>, so every context built without setting it keeps it, among them
    /// those of <see cref="ReihitsuFormatter.FormatDocumentAsync"/> and <see cref="ReihitsuFormatter.FormatSyntaxTree"/>.
    /// The three node-level entry points serve code fixes, which change only the code their diagnostic is about, so they
    /// set it to <see langword="false"/> and apply no region requirement (FMT-PIPE-028)
    /// </summary>
    public bool FormatsRegionDirectives { get; init; } = true;

    /// <summary>
    /// Whether the line ends of disabled text are normalized, unless the text can hold a string that spans lines
    /// (<see cref="LineEndingUtilities.KeepsDisabledText"/>). It defaults to <see langword="true"/>, as
    /// <see cref="FormatsRegionDirectives"/> does, and the three node-level entry points set it to <see langword="false"/>: a
    /// code fix leaves the code of another build as written (FMT-PIPE-043)
    /// </summary>
    public bool NormalizesDisabledText { get; init; } = true;

    /// <summary>
    /// Whether the document around the formatting root keeps the lines of its inactive directives as written, because some of
    /// its disabled text, wherever it stands, holds the opening of a string that can span lines
    /// (<see cref="LineEndingUtilities.KeepsDisabledText"/>, FMT-PIPE-044). Only
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/> and
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> supply it; for every other entry point, the root alone
    /// decides. The phases read it through <see cref="KeepsInactiveDirectives"/>
    /// </summary>
    public bool IsRootInDocumentKeepingInactiveDirectives { get; init; }

    /// <summary>
    /// The annotation that marks the first token of the target inside the formatting root, part of the target-position fact
    /// (FMT-PIPE-024). Only <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> supplies it, for the target
    /// it formats within its context; every other entry point leaves it at <see langword="null"/>
    /// </summary>
    public SyntaxAnnotation TargetAnnotation { get; init; }

    /// <summary>
    /// The column of the target's first token in its document (FMT-PIPE-017), part of the target-position fact
    /// (FMT-PIPE-024). The indentation phase lays out the target's other lines as if that token stood in this column,
    /// wherever the phases leave it in the root. Only <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>
    /// supplies it; every other entry point leaves it at <see langword="null"/>
    /// </summary>
    public int? TargetFirstTokenColumn { get; init; }

    /// <summary>
    /// The line-start column (FMT-PIPE-024): the column, in its document, of the first token or comment on the line on which
    /// the formatting root's first token stands. The indentation phase measures a continuation line whose construct starts on
    /// that line from it (FMT-INDENT-034). Only <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/>, for its target, and
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>, for its context, supply it; every other entry
    /// point leaves it at <see langword="null"/>, which measures that line from the root's first token
    /// </summary>
    public int? RootLineStartColumn { get; init; }

    /// <summary>
    /// The depth-anchor fact (FMT-PIPE-024): the column, in its document, from which the indentation phase lays out the lines
    /// it places by the depth instead of from <see cref="RootFirstTokenColumn"/>. It is the line-start column when the
    /// formatting root is the <c>if</c> statement of an <c>else</c> clause whose <c>else</c> keyword stands on the line on
    /// which the root's first token stands (FMT-PIPE-036), and the column of the first label on that line when the root is
    /// the statement of a labeled statement whose label's colon stands on that line (FMT-PIPE-041). Only <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/>
    /// supplies it, for its target; every other entry point leaves it at <see langword="null"/>
    /// </summary>
    public int? RootDepthAnchorColumn { get; init; }

    /// <summary>
    /// Whether disabled text lies, in the document, in front of the token behind the formatting root's last token. The empty-type
    /// conversion reads it for an empty type whose next token lies outside the root, so such a type keeps its braces where the
    /// whole document keeps them (FMT-STRUCT-018). Only <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Collections.Generic.IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, System.Threading.CancellationToken)"/>,
    /// for its target, and <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>, for its context, supply it;
    /// every other entry point leaves it at <see langword="false"/>
    /// </summary>
    public bool IsRootFollowedByDisabledText { get; init; }

    /// <summary>
    /// Whether an <c>#if</c> stands, in the document, between the formatting root's last token and the next token. The brace
    /// transform reads it for an unbraced body at the end of the root, so such a body is decided as in the whole document
    /// (FMT-STRUCT-003). It differs from <see cref="IsRootFollowedByDisabledText"/>: a later branch of a group that starts in
    /// front of the root does not count, and an <c>#if</c> whose code is compiled does. The same entry points supply it; every
    /// other one leaves it at <see langword="false"/>
    /// </summary>
    public bool IsRootFollowedByIfDirective { get; init; }

    /// <summary>
    /// The parts of the target that keep their code in the layout-only mode of
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, SyntaxNode, IReadOnlyList{Microsoft.CodeAnalysis.Text.TextSpan}, int, CancellationToken)"/>
    /// (FMT-PIPE-035). The pipeline puts them back behind every phase that may change them, and the indentation phase moves
    /// their later lines. Every other entry point leaves it at <see langword="null"/>, which lays out the whole root
    /// </summary>
    public KeptParts KeptParts { get; init; }

    /// <summary>
    /// The maximum line length the caller of the entry point passes, or <see cref="DefaultMaximumLineLength"/> when it passes
    /// none. Every copy of the context carries it. No phase reads it: the wrap by width does, between two runs of the phases, when
    /// a whole document is formatted (FMT-PIPE-040, FMT-PIPE-042)
    /// </summary>
    public int MaximumLineLength { get; init; } = DefaultMaximumLineLength;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether this run leaves the line of every inactive directive as written, from its first character through its
    /// line break (FMT-PIPE-044): the root or the document around it holds, in disabled text, the opening of a string that can
    /// span lines. It reads the whole root, so a phase asks once
    /// </summary>
    /// <param name="root">The root the phase receives</param>
    /// <returns><see langword="true"/> if the lines of inactive directives stay as written; otherwise, <see langword="false"/></returns>
    public bool KeepsInactiveDirectives(SyntaxNode root)
    {
        return IsRootInDocumentKeepingInactiveDirectives
               || LineEndingUtilities.KeepsDisabledText(root);
    }

    /// <summary>
    /// Creates a copy of this context that formats around the given parts (FMT-PIPE-035) and carries every other value of this
    /// context, the maximum line length included (FMT-PIPE-040)
    /// </summary>
    /// <param name="keptParts">The parts that keep their code, or <see langword="null"/> to lay out the whole root</param>
    /// <returns>The copy</returns>
    public FormattingContext WithKeptParts(KeptParts keptParts)
    {
        return this with
                    {
                        KeptParts = keptParts
                    };
    }

    /// <summary>
    /// Determines whether the given configurable structural transform runs in this formatting run
    /// </summary>
    /// <param name="transform">The transform to check</param>
    /// <returns><see langword="true"/> if the transform runs; otherwise, <see langword="false"/></returns>
    public bool IsStructuralTransformEnabled(ConfigurableStructuralTransforms transform)
    {
        return (DisabledStructuralTransforms & transform) == ConfigurableStructuralTransforms.None;
    }

    #endregion // Methods
}
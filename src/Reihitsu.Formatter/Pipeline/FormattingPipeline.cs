using System.Collections.Generic;

using Microsoft.CodeAnalysis;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines;
using Reihitsu.Formatter.Pipeline.Cleanup;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.Core.WidthWrap;
using Reihitsu.Formatter.Pipeline.DocumentationComments;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;
using Reihitsu.Formatter.Pipeline.HorizontalSpacing;
using Reihitsu.Formatter.Pipeline.Indentation;
using Reihitsu.Formatter.Pipeline.LineBreaks;
using Reihitsu.Formatter.Pipeline.LineEndings;
using Reihitsu.Formatter.Pipeline.Precheck;
using Reihitsu.Formatter.Pipeline.Preparation;
using Reihitsu.Formatter.Pipeline.RegionFormatting;
using Reihitsu.Formatter.Pipeline.StructuralTransforms;
using Reihitsu.Formatter.Pipeline.SwitchCaseBraces;
using Reihitsu.Formatter.Pipeline.UsingDirectives;

namespace Reihitsu.Formatter.Pipeline;

/// <summary>
/// Executes the formatting pipeline by running all phases in order
/// </summary>
internal static class FormattingPipeline
{
    #region Fields

    /// <summary>
    /// The observer of the contexts the phases receive in the current asynchronous flow, or <see langword="null"/> when none
    /// is open (<see cref="ObserveContexts"/>)
    /// </summary>
    private static readonly AsyncLocal<Action<FormattingContext>> _contextObserver = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Applies the full formatting pipeline to a syntax node
    /// </summary>
    /// <param name="node">The syntax node to format</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The formatted syntax node, or the node unchanged with the unsupported shape it is refused for</returns>
    public static FormattingResult<SyntaxNode> Execute(SyntaxNode node, FormattingContext context, CancellationToken cancellationToken)
    {
        return Execute(node, context, phaseObserver: null, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Passes the context every phase receives to an observer, for every run that starts in the current asynchronous flow while
    /// the returned scope is open, so a test can check what each entry point passes its phases (FMT-PIPE-040). The scope is
    /// bound to the asynchronous flow, so runs in other flows are not observed
    /// </summary>
    /// <param name="observer">The observer</param>
    /// <returns>The scope; disposing it restores the observer that was open before</returns>
    internal static IDisposable ObserveContexts(Action<FormattingContext> observer)
    {
        var previous = _contextObserver.Value;

        _contextObserver.Value = observer;

        return new FormattingContextObserverScope(() => _contextObserver.Value = previous);
    }

    /// <summary>
    /// Applies the full formatting pipeline to a syntax node and observes every completed phase
    /// </summary>
    /// <param name="node">The syntax node to format</param>
    /// <param name="context">The formatting context</param>
    /// <param name="phaseObserver">Observer that receives the phase name and its input and output nodes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The formatted syntax node, or the node unchanged with the unsupported shape it is refused for</returns>
    internal static FormattingResult<SyntaxNode> Execute(SyntaxNode node,
                                                         FormattingContext context,
                                                         Action<string, SyntaxNode, SyntaxNode> phaseObserver,
                                                         CancellationToken cancellationToken)
    {
        return ExecutePhases(node, context, CreatePhases(), phaseObserver, cancellationToken);
    }

    /// <summary>
    /// Applies the full formatting pipeline to a whole document and wraps its lines over the maximum line length: behind each
    /// complete run of the phases, the wrap by width breaks such lines, and the phases lay the wrapped document out again,
    /// until no such line has a break point left (FMT-PIPE-042). A later run may keep the line breaks of an <c>orderby</c>
    /// clause or a <c>for</c> header through a mark on the construct, which the output no longer carries
    /// </summary>
    /// <param name="node">The root of the document</param>
    /// <param name="context">The formatting context</param>
    /// <param name="phaseObserver">Observer that receives the phase name and its input and output nodes, in every run of the phases, or <see langword="null"/></param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The formatted document, or the document unchanged with the unsupported shape it is refused for</returns>
    internal static FormattingResult<SyntaxNode> ExecuteDocument(SyntaxNode node,
                                                                 FormattingContext context,
                                                                 Action<string, SyntaxNode, SyntaxNode> phaseObserver,
                                                                 CancellationToken cancellationToken)
    {
        var result = Execute(node, context, phaseObserver, cancellationToken);

        while (result.Unsupported == null
               && WrapByWidth(result.Output, context, cancellationToken) is { } wrapped)
        {
            result = Execute(wrapped, context, phaseObserver, cancellationToken);
        }

        return result.Unsupported == null
                   ? new FormattingResult<SyntaxNode>(WidthWrapMarks.UnmarkAll(result.Output), null)
                   : new FormattingResult<SyntaxNode>(node, result.Unsupported);
    }

    /// <summary>
    /// Executes an explicit phase sequence through the same observer and exception boundary as the production pipeline.
    /// The preparation phase runs as its sub-phases, each observed under its sub-phase name; a sub-phase in the sequence is
    /// observed under the same name. A phase that refuses its input, the precheck included, ends the run: the input is
    /// returned unchanged with the shape it is refused for, also under an observer, and no later phase runs (FMT-UNSUP-001,
    /// FMT-UNSUP-006). This is the one place a refusal becomes the unsupported outcome
    /// </summary>
    /// <param name="node">The syntax node to format</param>
    /// <param name="context">The formatting context</param>
    /// <param name="phases">Phases to execute in the supplied order</param>
    /// <param name="phaseObserver">Observer that receives the phase name and its input and output nodes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The formatted syntax node, or the node unchanged with the unsupported shape it is refused for</returns>
    internal static FormattingResult<SyntaxNode> ExecutePhases(SyntaxNode node,
                                                               FormattingContext context,
                                                               IReadOnlyList<IFormattingPhase> phases,
                                                               Action<string, SyntaxNode, SyntaxNode> phaseObserver,
                                                               CancellationToken cancellationToken)
    {
        var current = node;

        try
        {
            foreach (var phase in phases)
            {
                if (phase is PreparationPhase preparationPhase)
                {
                    foreach (var subPhase in preparationPhase.SubPhases)
                    {
                        current = ExecutePhase(current, context, subPhase, phaseObserver, cancellationToken);
                    }
                }
                else
                {
                    current = ExecutePhase(current, context, phase, phaseObserver, cancellationToken);
                }
            }
        }
        catch (SyntaxNotSupportedException exception)
        {
            return new FormattingResult<SyntaxNode>(node, exception.Unsupported);
        }

        return new FormattingResult<SyntaxNode>(current, null);
    }

    /// <summary>
    /// Wraps the lines over the maximum line length once, with the documentation comments that document nothing laid out as the
    /// ordinary comments they are (FMT-DOC-014)
    /// </summary>
    /// <param name="node">The root of the document</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The wrapped document, or <see langword="null"/> when no line has a break point left</returns>
    private static SyntaxNode WrapByWidth(SyntaxNode node, FormattingContext context, CancellationToken cancellationToken)
    {
        var settledNode = KeptDocumentationComments.Settle(node, context, static _ => false, cancellationToken);

        return WidthWrapper.Wrap(settledNode, context, cancellationToken) is { } wrapped
                   ? KeptDocumentationComments.Restore(wrapped)
                   : null;
    }

    /// <summary>
    /// Executes one reported phase and passes its input and output to the observer
    /// </summary>
    /// <param name="node">The syntax node the phase receives</param>
    /// <param name="context">The formatting context</param>
    /// <param name="phase">The phase to execute</param>
    /// <param name="phaseObserver">Observer that receives the phase name and its input and output nodes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax node the phase returns</returns>
    private static SyntaxNode ExecutePhase(SyntaxNode node,
                                           FormattingContext context,
                                           IFormattingPhase phase,
                                           Action<string, SyntaxNode, SyntaxNode> phaseObserver,
                                           CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var phaseName = PreparationPhase.GetSubPhaseName(phase) ?? phase.GetType().Name;
        SyntaxNode output;

        _contextObserver.Value?.Invoke(context);

        try
        {
            output = LaysOutKeptDocumentationComments(phase)
                         ? KeptDocumentationComments.Rewrite(node,
                                                             context,
                                                             static _ => false,
                                                             settledNode => phase.Execute(settledNode, context, cancellationToken),
                                                             cancellationToken)
                         : phase.Execute(node, context, cancellationToken);
        }
        catch (Exception exception) when (phaseObserver != null && exception is not (OperationCanceledException or SyntaxNotSupportedException))
        {
            throw new InvalidOperationException($"Formatting phase '{phaseName}' failed.", exception);
        }

        if (context.KeptParts != null)
        {
            output = KeepParts(phase, node, output, context.KeptParts);
        }

        phaseObserver?.Invoke(phaseName, node, output);

        return output;
    }

    /// <summary>
    /// Determines whether a phase lays out the documentation comments that document nothing as the ordinary comments they are
    /// (FMT-DOC-014). The phases up to the structural transforms and the documentation-comment phase read them as parsed, and
    /// the structural-transform and using-directive phases settle them on their own
    /// </summary>
    /// <param name="phase">The phase</param>
    /// <returns><see langword="true"/> if the phase runs on settled comments</returns>
    private static bool LaysOutKeptDocumentationComments(IFormattingPhase phase)
    {
        return phase is RegionFormattingPhase
                     or LineBreakPhase
                     or SwitchCaseBracePhase
                     or BlankLinePhase
                     or HorizontalSpacingPhase
                     or IndentationPhase
                     or CleanupPhase;
    }

    /// <summary>
    /// Keeps the parts of the layout-only mode behind a phase (FMT-PIPE-035), so the next phase sees and decides on the parts
    /// as kept. The tab replacement is undone inside a part, whose code keeps its tabs; the code the line-ending normalization
    /// returns is what the parts keep from then on, so a line break a part keeps gets the detected line ending; the structural
    /// transforms and the switch-case braces visit no part (<see cref="Core.Rewriter.KeptPartSkippingRewriter"/>); the
    /// line-break phase keeps the parts behind each of its rewriters itself; the blank-line phase keeps the blank lines between two parts; and every other phase up to the indentation phase
    /// changes no code inside a part. The indentation phase moves the later lines of a part itself, and the cleanup phase only
    /// removes whitespace at the end of a line
    /// </summary>
    /// <param name="phase">The phase that ran</param>
    /// <param name="input">The root the phase received</param>
    /// <param name="output">The root the phase returned</param>
    /// <param name="keptParts">The parts</param>
    /// <returns>The root with the parts kept</returns>
    private static SyntaxNode KeepParts(IFormattingPhase phase, SyntaxNode input, SyntaxNode output, KeptParts keptParts)
    {
        switch (phase)
        {
            case PrecheckPhase or IndentationPhase or CleanupPhase:
                {
                    return output;
                }

            case LineEndingNormalizationPhase:
                {
                    keptParts.Snapshot(output);

                    return output;
                }

            case BlankLinePhase:
                {
                    return keptParts.KeepBlankLinesBetweenParts(input, output);
                }

            default:
                {
                    return keptParts.Restore(output);
                }
        }
    }

    /// <summary>
    /// Creates the ordered list of formatting phases.
    /// Order: precheck → preparation (tab replacement, then line endings) → structural transforms → region formatting →
    /// documentation comments → using directives → line breaks → switch-case braces → blank lines → horizontal spacing →
    /// indentation (including the move of raw string literal lines) → cleanup.
    /// No phase computes a column from a move or replacement that a later phase applies, and no phase decides a line break
    /// or a blank line from one a later phase writes
    /// </summary>
    /// <returns>The ordered list of phases to execute</returns>
    private static IReadOnlyList<IFormattingPhase> CreatePhases()
    {
        return [
                   new PrecheckPhase(),
                   new PreparationPhase(),
                   new StructuralTransformPhase(),
                   new RegionFormattingPhase(),
                   new DocumentationCommentFormattingPhase(),
                   new UsingDirectiveOrderingPhase(),
                   new LineBreakPhase(),
                   new SwitchCaseBracePhase(),
                   new BlankLinePhase(),
                   new HorizontalSpacingPhase(),
                   new IndentationPhase(),
                   new CleanupPhase(),
               ];
    }

    #endregion // Methods
}
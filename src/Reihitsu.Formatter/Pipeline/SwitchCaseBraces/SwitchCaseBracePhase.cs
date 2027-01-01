using Microsoft.CodeAnalysis;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.SwitchCaseBraces.Rewriter;

namespace Reihitsu.Formatter.Pipeline.SwitchCaseBraces;

/// <summary>
/// Adds braces to switch case sections based on multi-line detection.
/// If any section in a switch statement is multi-line, its sections get braces, except where a guard keeps the switch or a section as written.
/// If all sections are single-line, the switch is left as written; braces are never removed.
/// A run that adds no braces (<see cref="FormattingContext.AddsBraces"/>) leaves every switch as written (FMT-PIPE-045)
/// </summary>
internal sealed class SwitchCaseBracePhase : IFormattingPhase
{
    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        return context.AddsBraces
                   ? new SwitchCaseBraceRewriter(context, cancellationToken).Visit(root)
                   : root;
    }

    #endregion // IFormattingPhase
}
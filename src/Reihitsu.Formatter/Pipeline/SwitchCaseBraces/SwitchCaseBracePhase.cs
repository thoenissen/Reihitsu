using Microsoft.CodeAnalysis;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.SwitchCaseBraces.Rewriter;

namespace Reihitsu.Formatter.Pipeline.SwitchCaseBraces;

/// <summary>
/// Adds braces to switch case sections based on multi-line detection.
/// If any section in a switch statement is multi-line, its sections get braces, except where a guard keeps the switch or a section as written.
/// If all sections are single-line, the switch is left as written; braces are never removed
/// </summary>
internal sealed class SwitchCaseBracePhase : IFormattingPhase
{
    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        return new SwitchCaseBraceRewriter(context, cancellationToken).Visit(root);
    }

    #endregion // IFormattingPhase
}
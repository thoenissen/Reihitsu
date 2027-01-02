using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineEndings;

/// <summary>
/// Second sub-phase of the preparation phase, run before every phase that decides layout. Normalizes end-of-line
/// trivia, the line breaks that end directives, and documentation XML newline tokens to the formatter context value
/// through <see cref="LineEndingUtilities.NormalizeLineEndings"/>, the rewrite the mixed-line-ending code fix shares,
/// so no later phase receives another line ending (FMT-PIPE-019). The line breaks inside block comments, and those inside
/// disabled text where the context and the text allow it (FMT-PIPE-043), are rewritten here, because that code fix leaves
/// them as written. Line breaks inside literals keep their characters, and so do those that end the lines of inactive
/// directives where <see cref="FormattingContext.KeepsInactiveDirectives"/> keeps them (FMT-PIPE-044). Without a line break to rewrite, the input node
/// itself is returned. A node-level root already has no parent (FMT-PIPE-023), so whether the phase returns
/// its input or a copy is not visible to the phases after it
/// </summary>
internal sealed class LineEndingNormalizationPhase : IFormattingPhase
{
    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var normalizedRoot = LineEndingUtilities.NormalizeLineEndings(root, context.EndOfLine, context.KeepsInactiveDirectives(root));
        var triviaToRewrite = LineEndingUtilities.GetTriviaWithLineBreaksInText(normalizedRoot)
                                                 .Where(trivia => (context.NormalizesDisabledText
                                                                   || trivia.IsKind(SyntaxKind.DisabledTextTrivia) == false)
                                                                  && WriteLineBreaks(trivia.ToString()) != trivia.ToString())
                                                 .ToArray();

        return triviaToRewrite.Length == 0
                   ? normalizedRoot
                   : normalizedRoot.ReplaceTrivia(triviaToRewrite, (original, _) => TriviaListUtilities.ChangeText(original, WriteLineBreaks));

        string WriteLineBreaks(string text)
        {
            return LineEndingUtilities.WriteLineBreaks(text, context.EndOfLine);
        }
    }

    #endregion // IFormattingPhase
}
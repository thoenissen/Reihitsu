using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter;

/// <summary>
/// Formatting of a target around the parts that keep their code
/// </summary>
public static partial class ReihitsuFormatter
{
    #region Methods

    /// <summary>
    /// Formats a target around its parts. A part that cannot keep its code, such as one with a later line that would start left
    /// of the target's line, is laid out as if it were no part, so the target is laid out again without it, until every part that is left keeps its code
    /// (FMT-PIPE-035). Where the lines above the parts stay with them, a part one of whose moving lines above it would start
    /// left of the target's line keeps its code, and the target is laid out again with the lines above that part left to
    /// the phases (FMT-PIPE-037)
    /// </summary>
    /// <param name="targetNode">The target</param>
    /// <param name="partSpans">The spans of the parts</param>
    /// <param name="keepsLinesAboveParts">Whether the lines above each part stay with the part</param>
    /// <param name="keepsLineBreaksInParts">Whether every line break inside a part stays in its gap (FMT-PIPE-038)</param>
    /// <param name="context">The formatting context</param>
    /// <param name="lastTokenAnnotation">The annotation of the target's last token, or <see langword="null"/> for the root</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The detached target of the last run and the result of that run</returns>
    private static async Task<(SyntaxNode DetachedTarget, FormattingResult<SyntaxNode> Result)> FormatAroundPartsAsync(SyntaxNode targetNode,
                                                                                                                       IReadOnlyList<TextSpan> partSpans,
                                                                                                                       bool keepsLinesAboveParts,
                                                                                                                       bool keepsLineBreaksInParts,
                                                                                                                       FormattingContext context,
                                                                                                                       SyntaxAnnotation lastTokenAnnotation,
                                                                                                                       CancellationToken cancellationToken)
    {
        HashSet<TextSpan> linesAboveSpans = keepsLinesAboveParts ? [.. partSpans] : [];

        while (true)
        {
            KeptParts keptParts = null;
            var markedTarget = targetNode;

            if (partSpans.Count > 0)
            {
                var markedTree = CSharpSyntaxTree.Create((CSharpSyntaxNode)KeptParts.Mark(targetNode,
                                                                                          partSpans,
                                                                                          linesAboveSpans,
                                                                                          keepsLineBreaksInParts,
                                                                                          out keptParts),
                                                         targetNode.SyntaxTree.Options as CSharpParseOptions);

                markedTarget = await markedTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
            }

            var detachedTarget = DetachWithAnnotatedLastToken(markedTarget, lastTokenAnnotation, cancellationToken);
            var result = FormattingPipeline.Execute(detachedTarget, context.WithKeptParts(keptParts), cancellationToken);

            if (keptParts == null
                || result.Unsupported != null
                || (keptParts.FailedParts.Count == 0
                    && keptParts.FailedLinesAbove.Count == 0))
            {
                return (detachedTarget, result);
            }

            var spans = keptParts.GetSpans();

            partSpans = spans.Where((_, partIndex) => keptParts.FailedParts.Contains(partIndex) == false).ToList();
            linesAboveSpans.ExceptWith(spans.Where((_, partIndex) => keptParts.FailedLinesAbove.Contains(partIndex)));
        }
    }

    #endregion // Methods
}
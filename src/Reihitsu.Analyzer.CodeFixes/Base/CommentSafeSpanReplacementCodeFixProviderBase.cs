using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base class for code fixes that replace a text span. The fix is withheld when the inspected guard
/// span contains a comment or a preprocessor directive, so applying it can never delete a comment,
/// glue it to a token, or drop a directive and leave the code non-compiling
/// </summary>
public abstract class CommentSafeSpanReplacementCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    private readonly string _diagnosticId;

    /// <summary>
    /// Code fix title
    /// </summary>
    private readonly string _title;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="title">Code fix title</param>
    protected CommentSafeSpanReplacementCodeFixProviderBase(string diagnosticId, string title)
    {
        _diagnosticId = diagnosticId;
        _title = title;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Computes the edit that removes the whole gap between a token and its neighbor on each side that carries unwanted
    /// whitespace. The other side is neither changed nor guarded, so a line break or a comment there keeps the fix
    /// (SHARED-SPACING-002, SHARED-GAP-001)
    /// </summary>
    /// <param name="token">Reported token</param>
    /// <param name="hasLeadingSpace">Whether the gap in front of the token is removed</param>
    /// <param name="hasTrailingSpace">Whether the gap behind the token is removed</param>
    /// <param name="guardSpan">Span inspected for comments and directives</param>
    /// <param name="replacementSpan">Span to replace</param>
    /// <param name="replacementText">Replacement text</param>
    /// <returns><see langword="true"/> when a gap is removed; otherwise <see langword="false"/></returns>
    protected static bool TryGetAdjacentGapRemoval(SyntaxToken token,
                                                   bool hasLeadingSpace,
                                                   bool hasTrailingSpace,
                                                   out TextSpan guardSpan,
                                                   out TextSpan replacementSpan,
                                                   out string replacementText)
    {
        var start = hasLeadingSpace ? token.GetPreviousToken().Span.End : token.SpanStart;
        var end = hasTrailingSpace ? token.GetNextToken().SpanStart : token.Span.End;

        guardSpan = replacementSpan = TextSpan.FromBounds(start, end);
        replacementText = token.Text;

        return hasLeadingSpace || hasTrailingSpace;
    }

    /// <summary>
    /// Computes the edit that puts exactly one space on each side of a token that
    /// <see cref="AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing"/>, which the analyzers read as well, does not
    /// count as spaced. The other side is neither changed nor guarded, so a line break or a comment there keeps the fix
    /// (SHARED-SPACING-002, SHARED-GAP-001)
    /// </summary>
    /// <param name="token">Reported token</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="guardSpan">Span inspected for comments and directives</param>
    /// <param name="replacementSpan">Span to replace</param>
    /// <param name="replacementText">Replacement text</param>
    /// <returns><see langword="true"/> when a side is not spaced; otherwise <see langword="false"/></returns>
    protected static bool TryGetAdjacentGapSpacing(SyntaxToken token,
                                                   SourceText sourceText,
                                                   out TextSpan guardSpan,
                                                   out TextSpan replacementSpan,
                                                   out string replacementText)
    {
        var (isLeadingSideSpaced, isTrailingSideSpaced) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);
        var start = isLeadingSideSpaced ? token.SpanStart : AdjacentTokenSpacingUtilities.GetWhitespaceRunInFront(token, sourceText).Start;
        var end = isTrailingSideSpaced ? token.Span.End : AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind(token, sourceText).End;
        var leadingText = isLeadingSideSpaced ? string.Empty : " ";
        var trailingText = isTrailingSideSpaced ? string.Empty : " ";

        guardSpan = replacementSpan = TextSpan.FromBounds(start, end);
        replacementText = $"{leadingText}{token.Text}{trailingText}";

        return isLeadingSideSpaced == false || isTrailingSideSpaced == false;
    }

    /// <summary>
    /// Computes the edit for a diagnostic
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <param name="guardSpan">Span inspected for comments and directives; the fix is withheld when it contains one</param>
    /// <param name="replacementSpan">Span to replace</param>
    /// <param name="replacementText">Replacement text</param>
    /// <returns><see langword="true"/> when the fix should be offered; otherwise <see langword="false"/></returns>
    protected abstract bool TryGetReplacement(SyntaxNode root,
                                              SourceText sourceText,
                                              TextSpan diagnosticSpan,
                                              out TextSpan guardSpan,
                                              out TextSpan replacementSpan,
                                              out string replacementText);

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="replacementSpan">Span to replace</param>
    /// <param name="replacementText">Replacement text</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          TextSpan replacementSpan,
                                                          string replacementText,
                                                          CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(sourceText.Replace(replacementSpan, replacementText));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (TryGetReplacement(root,
                                  sourceText,
                                  diagnostic.Location.SourceSpan,
                                  out var guardSpan,
                                  out var replacementSpan,
                                  out var replacementText) == false
                || SyntaxNodeUtilities.SpanContainsCommentOrDirective(root, guardSpan))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(_title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                             replacementSpan,
                                                                                             replacementText,
                                                                                             cancellationToken),
                                                      GetType().Name),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
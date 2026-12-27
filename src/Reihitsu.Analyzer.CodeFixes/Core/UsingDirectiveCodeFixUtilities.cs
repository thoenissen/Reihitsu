using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Shared helpers for code fixes that only reorganize using directives within a single scope
/// </summary>
internal static class UsingDirectiveCodeFixUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the using directives of a scope can be reorganized by a code fix: the block may be reordered
    /// (SHARED-USING-009), and its text holds no line break other than the line ending of the document (SHARED-USING-012),
    /// which the fix would keep next to the line breaks it creates
    /// </summary>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="scope">Compilation unit or namespace declaration that holds at least one using directive</param>
    /// <returns><see langword="true"/> if the fix can be offered; otherwise, <see langword="false"/></returns>
    internal static bool CanOrganizeScopeUsings(SyntaxNode root, SyntaxNode scope)
    {
        var usingDirectives = UsingDirectiveOrderingUtilities.GetUsings(scope);

        if (UsingDirectiveOrderingSafety.CanSafelyReorder(usingDirectives) == false)
        {
            return false;
        }

        var blockSpan = usingDirectives.FullSpan;

        // The parser gives a documentation comment behind the last directive to the token behind the block
        if (usingDirectives.Last().GetTrailingTrivia().Any(SyntaxTriviaUtilities.EndsLine) == false)
        {
            blockSpan = TextSpan.FromBounds(blockSpan.Start, root.FindToken(blockSpan.End).SpanStart);
        }

        return LineEndingUtilities.HoldsOtherLineBreak(root.SyntaxTree.GetText(), blockSpan, LineEndingUtilities.DetectEndOfLine(root)) == false;
    }

    /// <summary>
    /// Reorganizes the using directives of a single scope without formatting unrelated nodes, through
    /// <see cref="ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync"/> (FMT-PIPE-030), for a block of at least two
    /// directives that may be reordered (SHARED-USING-009)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="scope">Compilation unit or namespace declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    internal static async Task<Document> OrganizeScopeUsingsAsync(Document document, SyntaxNode scope, CancellationToken cancellationToken)
    {
        var usingDirectives = UsingDirectiveOrderingUtilities.GetUsings(scope);

        if (usingDirectives.Count < 2 || UsingDirectiveOrderingSafety.CanSafelyReorder(usingDirectives) == false)
        {
            return document;
        }

        return await ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync(document, scope, cancellationToken).ConfigureAwait(false);
    }

    #endregion // Methods
}
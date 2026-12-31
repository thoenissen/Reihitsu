using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;
using Reihitsu.Formatter.Pipeline.UsingDirectives.Utilities;

namespace Reihitsu.Formatter.Pipeline.UsingDirectives.Rewriter;

/// <summary>
/// Rewrites using directive scopes into canonical grouped order with every directive on its own line.
/// It is thin glue that reads each scope, orders the directives via <see cref="UsingGrouping"/>,
/// restitches their leading trivia via <see cref="UsingLeadingTriviaBuilder"/> and their trailing trivia
/// via <see cref="UsingTrailingTriviaBuilder"/>, and writes the result back with <c>WithUsings</c>
/// </summary>
internal sealed class UsingDirectiveOrderingRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// Preferred end-of-line sequence
    /// </summary>
    private readonly string _endOfLine;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="endOfLine">Preferred line ending</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public UsingDirectiveOrderingRewriter(string endOfLine, CancellationToken cancellationToken)
    {
        _endOfLine = endOfLine;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Organizes the using directives of one scope, see <see cref="OrganizeUsingDirectives"/>, and leaves the directives of
    /// nested scopes as they are. A line break that the organized block starts with is given to the token in front of the
    /// block, where the parser gives it, and replaces the whitespace behind that token (FMT-USING-013)
    /// </summary>
    /// <typeparam name="TScope">Type of the scope</typeparam>
    /// <param name="scope">Compilation unit or namespace declaration</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The scope with its directives organized, or the scope itself when it holds fewer than two</returns>
    internal static TScope OrganizeScope<TScope>(TScope scope, string endOfLine, CancellationToken cancellationToken)
        where TScope : SyntaxNode
    {
        var usingDirectives = UsingDirectiveOrderingUtilities.GetUsings(scope);

        if (usingDirectives.Count < 2)
        {
            return scope;
        }

        var tokenInFrontOfBlock = usingDirectives.First().GetFirstToken().GetPreviousToken();
        var organizedDirectives = OrganizeUsingDirectives(usingDirectives, endOfLine, cancellationToken);
        var organizedFirst = organizedDirectives.First();
        var firstLeadingTrivia = organizedFirst.GetLeadingTrivia();

        if (tokenInFrontOfBlock.IsKind(SyntaxKind.None) == false
            && UsingTrailingTriviaBuilder.ContainsLineBreak(tokenInFrontOfBlock.TrailingTrivia) == false
            && firstLeadingTrivia.IndexOf(SyntaxKind.EndOfLineTrivia) == 0)
        {
            var endedTrailingTrivia = UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia(tokenInFrontOfBlock.TrailingTrivia)
                                                                .Add(firstLeadingTrivia.First());

            organizedDirectives = organizedDirectives.Replace(organizedFirst, organizedFirst.WithLeadingTrivia(firstLeadingTrivia.RemoveAt(0)));
            scope = scope.ReplaceToken(tokenInFrontOfBlock, tokenInFrontOfBlock.WithTrailingTrivia(endedTrailingTrivia));
        }

        return (TScope)UsingDirectiveOrderingUtilities.WithUsings(scope, organizedDirectives);
    }

    /// <summary>
    /// Organizes the provided using directives into grouped canonical order, with one blank line between two
    /// groups and none within a group other than one kept above a comment that leads a directive, where one
    /// stood in the source (FMT-USING-010), and one that keeps two <c>///</c> comments apart, see
    /// <see cref="JoinOrSeparateDocumentationComments"/>. A comment that leads the new first directive starts its line, see
    /// <see cref="StartLineOfFirstComment"/>. A block that cannot be
    /// reordered safely keeps its order and blank lines, and only has directives that share a line
    /// separated, see <see cref="SeparateDirectivesSharingALine"/>
    /// </summary>
    /// <param name="usingDirectives">Using directives to organize</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The organized directives</returns>
    internal static SyntaxList<UsingDirectiveSyntax> OrganizeUsingDirectives(SyntaxList<UsingDirectiveSyntax> usingDirectives,
                                                                             string endOfLine,
                                                                             CancellationToken cancellationToken)
    {
        if (usingDirectives.Count <= 1)
        {
            return usingDirectives;
        }

        var originalFirst = usingDirectives.First();
        var tokenInFrontOfBlock = originalFirst.GetFirstToken().GetPreviousToken();
        var firstLeadingTriviaPrefix = UsingLeadingTriviaBuilder.GetWhitespacePrefix(originalFirst.GetLeadingTrivia());
        var scopeIndentation = GetScopeIndentation(originalFirst);

        if (UsingDirectiveOrderingSafety.CanSafelyReorder(usingDirectives) == false)
        {
            return SeparateDirectivesSharingALine(usingDirectives, scopeIndentation, endOfLine, cancellationToken);
        }

        var directivesStartingTheirLine = new HashSet<UsingDirectiveSyntax>(usingDirectives.Where(UsingDirectiveOrderingUtilities.StartsItsLine));
        var (sourceIndices, directivesWithBlankLineAboveComment) = GetSourceLayout(usingDirectives);

        var canonical = UsingGrouping.ComputeCanonicalOrder(usingDirectives);

        DetachHeaderOfOriginalFirst(originalFirst,
                                    scopeIndentation,
                                    ref firstLeadingTriviaPrefix,
                                    ref canonical,
                                    directivesStartingTheirLine,
                                    sourceIndices,
                                    directivesWithBlankLineAboveComment);

        if (sourceIndices[canonical[0]] > 0)
        {
            StartLineOfFirstComment(canonical[0],
                                    tokenInFrontOfBlock,
                                    directivesWithBlankLineAboveComment.Contains(canonical[0]),
                                    endOfLine,
                                    ref firstLeadingTriviaPrefix,
                                    ref scopeIndentation);
        }

        var tokenBehindBlock = usingDirectives.Last().GetLastToken().GetNextToken(includeZeroWidth: true);

        LeadLastDirectiveWithItsDocumentationComments(tokenBehindBlock,
                                                      scopeIndentation,
                                                      canonical,
                                                      directivesStartingTheirLine,
                                                      sourceIndices,
                                                      directivesWithBlankLineAboveComment,
                                                      endOfLine);

        var originalLastToken = usingDirectives.Last().GetLastToken();
        var codeBehindBlock = SyntaxTokenNavigationUtilities.GetNextToken(originalLastToken);
        var isFollowedByCode = codeBehindBlock.IsKind(SyntaxKind.None) == false
                               && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(originalLastToken, codeBehindBlock) == false;
        var originalBlockEnd = (UsingTrailingTriviaBuilder.GetTrailingLayoutTrivia(originalLastToken.TrailingTrivia), isFollowedByCode);
        var result = RestitchTrivia(canonical,
                                    (sourceIndices, directivesStartingTheirLine, directivesWithBlankLineAboveComment),
                                    originalBlockEnd,
                                    firstLeadingTriviaPrefix,
                                    scopeIndentation,
                                    endOfLine,
                                    cancellationToken);

        return JoinOrSeparateDocumentationComments(result, tokenInFrontOfBlock, tokenBehindBlock, endOfLine);
    }

    /// <summary>
    /// Writes the leading and trailing trivia of the directives in canonical order
    /// </summary>
    /// <param name="canonical">The directives in canonical order</param>
    /// <param name="sourceLayout">The source index of every directive, the directives that started their line, and the ones with a blank line above their comment</param>
    /// <param name="originalBlockEnd">The layout trivia behind the last directive of the source, and whether code follows on its line</param>
    /// <param name="firstLeadingTriviaPrefix">The leading trivia that the first position starts with, the header included</param>
    /// <param name="scopeIndentation">The scope's indentation</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The directives with their trivia written</returns>
    private static List<UsingDirectiveSyntax> RestitchTrivia(List<UsingDirectiveSyntax> canonical,
                                                             (Dictionary<UsingDirectiveSyntax, int> SourceIndices, HashSet<UsingDirectiveSyntax> DirectivesStartingTheirLine, HashSet<UsingDirectiveSyntax> DirectivesWithBlankLineAboveComment) sourceLayout,
                                                             (SyntaxTriviaList TerminalTrivia, bool IsFollowedByCode) originalBlockEnd,
                                                             SyntaxTriviaList firstLeadingTriviaPrefix,
                                                             SyntaxTriviaList scopeIndentation,
                                                             string endOfLine,
                                                             CancellationToken cancellationToken)
    {
        var (sourceIndices, directivesStartingTheirLine, directivesWithBlankLineAboveComment) = sourceLayout;
        var result = new List<UsingDirectiveSyntax>();

        for (var usingIndex = 0; usingIndex < canonical.Count; usingIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var current = canonical[usingIndex];
            var trailingTrivia = CreateTrailingTrivia(canonical, usingIndex, sourceIndices, originalBlockEnd, endOfLine);

            if (usingIndex == 0)
            {
                result.Add(current.WithLeadingTrivia(UsingLeadingTriviaBuilder.CreateLeadingTrivia(current,
                                                                                                   firstLeadingTriviaPrefix,
                                                                                                   startsNewGroup: false,
                                                                                                   isFirst: true,
                                                                                                   lineIndentation: null,
                                                                                                   endOfLine))
                                  .WithTrailingTrivia(trailingTrivia));

                continue;
            }

            var startsNewGroup = UsingGrouping.AreInSameGroup(canonical[usingIndex - 1], current) == false;
            var beginsLine = startsNewGroup || UsingTrailingTriviaBuilder.ContainsLineBreak(result[usingIndex - 1].GetTrailingTrivia());
            var leadingTrivia = CreateLeadingTriviaOfLaterDirective(current,
                                                                    firstLeadingTriviaPrefix,
                                                                    startsNewGroup,
                                                                    beginsLine,
                                                                    directivesStartingTheirLine.Contains(current) ? null : scopeIndentation,
                                                                    directivesWithBlankLineAboveComment.Contains(current),
                                                                    endOfLine);

            result.Add(current.WithLeadingTrivia(leadingTrivia)
                              .WithTrailingTrivia(trailingTrivia));
        }

        return result;
    }

    /// <summary>
    /// Settles what becomes of two <c>///</c> comments that the reorder brought directly below each other. This is the only
    /// place that joins or separates such comments (FMT-USING-010, FMT-PIPE-021). Two that lead the same directive become one
    /// where the first starts its line, see <see cref="JoinDocumentationComments"/>. One behind another token is
    /// kept apart by a blank line, because the parser would otherwise take the lines below it from what they lead, except
    /// behind an opening brace, where no blank line stands (FMT-BLANK-007)
    /// </summary>
    /// <param name="directives">The organized directives</param>
    /// <param name="tokenInFrontOfBlock">The token in front of the block</param>
    /// <param name="tokenBehindBlock">The token behind the block</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <returns>The organized directives with the comments joined or separated</returns>
    private static SyntaxList<UsingDirectiveSyntax> JoinOrSeparateDocumentationComments(List<UsingDirectiveSyntax> directives,
                                                                                        SyntaxToken tokenInFrontOfBlock,
                                                                                        SyntaxToken tokenBehindBlock,
                                                                                        string endOfLine)
    {
        var triviaInFront = tokenInFrontOfBlock.IsKind(SyntaxKind.OpenBraceToken)
                                ? SyntaxFactory.TriviaList()
                                : tokenInFrontOfBlock.TrailingTrivia;

        for (var usingIndex = 0; usingIndex < directives.Count; usingIndex++)
        {
            var leadingTrivia = JoinDocumentationComments(directives[usingIndex].GetLeadingTrivia());

            if (ContinuesDocumentationComment(triviaInFront, leadingTrivia))
            {
                leadingTrivia = leadingTrivia.Insert(0, SyntaxFactory.EndOfLine(endOfLine));
            }

            directives[usingIndex] = directives[usingIndex].WithLeadingTrivia(leadingTrivia);
            triviaInFront = directives[usingIndex].GetTrailingTrivia();
        }

        if (ContinuesDocumentationComment(triviaInFront, tokenBehindBlock.LeadingTrivia))
        {
            directives[directives.Count - 1] = directives[directives.Count - 1].WithTrailingTrivia(triviaInFront.Add(SyntaxFactory.EndOfLine(endOfLine)));
        }

        return SyntaxFactory.List(directives);
    }

    /// <summary>
    /// Makes one comment of <c>///</c> comments with nothing but whitespace between them, where the first one starts its line.
    /// Below one behind another comment on its line, such as <c>/** */ ///</c>, a comment stays on its own, because the later
    /// lines of such a comment keep their columns instead of being laid out (FMT-DOC-003). The settled comments are restored first
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of a directive</param>
    /// <returns>The trivia with its comments restored and joined</returns>
    private static SyntaxTriviaList JoinDocumentationComments(SyntaxTriviaList leadingTrivia)
    {
        var result = new List<SyntaxTrivia>(leadingTrivia.Count);

        foreach (var trivia in KeptDocumentationComments.RestoreComments(leadingTrivia))
        {
            var contentIndex = result.FindLastIndex(static previous => previous.IsKind(SyntaxKind.WhitespaceTrivia) == false);

            if (contentIndex >= 0
                && trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                && result[contentIndex].IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                && result.Take(contentIndex)
                         .Reverse()
                         .SkipWhile(static previous => previous.IsKind(SyntaxKind.WhitespaceTrivia))
                         .Take(1)
                         .All(SyntaxTriviaUtilities.EndsLine))
            {
                var text = string.Concat(result.Skip(contentIndex).Append(trivia).Select(static line => line.ToFullString()));

                result.RemoveRange(contentIndex, result.Count - contentIndex);
                result.AddRange(SyntaxFactory.ParseLeadingTrivia(text));
            }
            else
            {
                result.Add(trivia);
            }
        }

        return SyntaxFactory.TriviaList(result);
    }

    /// <summary>
    /// Determines whether the parser would read the first comment that leads a token as further lines of the <c>///</c> comment
    /// behind the token in front
    /// </summary>
    /// <param name="triviaInFront">The trailing trivia of the token in front, with its documentation comments settled</param>
    /// <param name="leadingTrivia">The leading trivia of the token</param>
    /// <returns><see langword="true"/> if both comments are <c>///</c> comments without a blank line between them; otherwise, <see langword="false"/></returns>
    private static bool ContinuesDocumentationComment(SyntaxTriviaList triviaInFront, SyntaxTriviaList leadingTrivia)
    {
        var commentInFront = triviaInFront.LastOrDefault(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                                          && trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false);

        return KeptDocumentationComments.IsSingleLineDocumentationComment(commentInFront)
               && KeptDocumentationComments.IsSingleLineDocumentationComment(leadingTrivia.FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false));
    }

    /// <summary>
    /// Creates the trailing trivia of a directive of the organized block. A directive in front of another one gets a line break
    /// of its own where <see cref="UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak"/> asks for it, which it decides from
    /// the gap between the two, their groups, and whether they were neighbours in the source. The directive that was the last one
    /// before keeps its trailing trivia
    /// </summary>
    /// <param name="canonical">The directives in canonical order</param>
    /// <param name="usingIndex">The index of the directive in the canonical order</param>
    /// <param name="sourceIndices">The source index of every directive</param>
    /// <param name="originalBlockEnd">The layout trivia behind the last directive of the source, and whether code follows on its line</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <returns>The trailing trivia</returns>
    private static SyntaxTriviaList CreateTrailingTrivia(List<UsingDirectiveSyntax> canonical,
                                                         int usingIndex,
                                                         Dictionary<UsingDirectiveSyntax, int> sourceIndices,
                                                         (SyntaxTriviaList TerminalTrivia, bool IsFollowedByCode) originalBlockEnd,
                                                         string endOfLine)
    {
        var current = canonical[usingIndex];
        var isLast = usingIndex == canonical.Count - 1;

        // What stands behind the block was written behind this directive
        if (isLast && sourceIndices[current] == usingIndex)
        {
            return current.GetTrailingTrivia();
        }

        var requiresSeparatingLineBreak = false;

        if (isLast == false)
        {
            var next = canonical[usingIndex + 1];

            requiresSeparatingLineBreak = UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak(current.GetTrailingTrivia(),
                                                                                                 next.GetLeadingTrivia(),
                                                                                                 UsingGrouping.AreInSameGroup(current, next) == false,
                                                                                                 sourceIndices[next] == sourceIndices[current] + 1);
        }

        return UsingTrailingTriviaBuilder.CreateTrailingTrivia(current,
                                                               isLast,
                                                               requiresSeparatingLineBreak,
                                                               originalBlockEnd,
                                                               endOfLine);
    }

    /// <summary>
    /// Creates the leading trivia of a directive that is not the first of the organized block. A directive that shared a
    /// line before the rebuild is placed at the scope's indentation once it begins a line, and a directive that continues its
    /// group gets no blank line here other than the one kept above the comment that leads it (FMT-USING-010)
    /// </summary>
    /// <param name="current">The directive</param>
    /// <param name="firstLeadingTriviaPrefix">The leading trivia that the first position starts with, the header included</param>
    /// <param name="startsNewGroup">Whether the directive starts a new group</param>
    /// <param name="beginsLine">Whether the directive begins a line, behind a line break or behind its group separator</param>
    /// <param name="scopeIndentation">The scope's indentation, or <see langword="null"/> when the directive started its line in the source</param>
    /// <param name="hasBlankLineAboveComment">Whether a blank line stood directly above the comment that leads the directive in the source</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <returns>The leading trivia of the directive</returns>
    private static SyntaxTriviaList CreateLeadingTriviaOfLaterDirective(UsingDirectiveSyntax current,
                                                                        SyntaxTriviaList firstLeadingTriviaPrefix,
                                                                        bool startsNewGroup,
                                                                        bool beginsLine,
                                                                        SyntaxTriviaList? scopeIndentation,
                                                                        bool hasBlankLineAboveComment,
                                                                        string endOfLine)
    {
        // A directive that shared a line before the rebuild has no indentation of its own; once it
        // begins a line - behind a line break or behind its group separator - it is placed at the
        // scope's indentation instead
        var lineIndentation = beginsLine
                                  ? scopeIndentation
                                  : null;

        var leadingTrivia = UsingLeadingTriviaBuilder.CreateLeadingTrivia(current,
                                                                          firstLeadingTriviaPrefix,
                                                                          startsNewGroup,
                                                                          isFirst: false,
                                                                          lineIndentation,
                                                                          endOfLine);

        // A directive that continues its group gets no blank line, except the one kept above the comment that
        // leads it when a blank line stood directly above that comment in the source - however many stood
        // there, exactly one is written (FMT-USING-010)
        if (startsNewGroup == false
            && hasBlankLineAboveComment)
        {
            leadingTrivia = leadingTrivia.Insert(0, SyntaxFactory.EndOfLine(endOfLine));
        }

        return leadingTrivia;
    }

    /// <summary>
    /// Separates directives that share a line in a block that cannot be reordered safely. The order, the
    /// blank lines and every leading trivia — which holds every preprocessor directive — stay as they
    /// are; only a directive whose successor would otherwise share its line, as decided by
    /// <see cref="UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak"/>, has the whitespace at the end
    /// of its trailing trivia replaced by a line break, and its successor is placed at the scope's
    /// indentation
    /// </summary>
    /// <param name="usingDirectives">Using directives to separate</param>
    /// <param name="scopeIndentation">Indentation of the scope's using directives</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The separated directives</returns>
    private static SyntaxList<UsingDirectiveSyntax> SeparateDirectivesSharingALine(SyntaxList<UsingDirectiveSyntax> usingDirectives,
                                                                                   SyntaxTriviaList scopeIndentation,
                                                                                   string endOfLine,
                                                                                   CancellationToken cancellationToken)
    {
        var result = new List<UsingDirectiveSyntax>();
        var followsInsertedLineBreak = false;

        for (var usingIndex = 0; usingIndex < usingDirectives.Count; usingIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var current = usingDirectives[usingIndex];

            if (followsInsertedLineBreak)
            {
                current = current.WithLeadingTrivia(scopeIndentation.AddRange(current.GetLeadingTrivia()));
            }

            followsInsertedLineBreak = usingIndex < usingDirectives.Count - 1
                                       && UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak(current.GetTrailingTrivia(),
                                                                                                 usingDirectives[usingIndex + 1].GetLeadingTrivia(),
                                                                                                 successorStartsNewGroup: false,
                                                                                                 wereSourceNeighbors: true);

            if (followsInsertedLineBreak)
            {
                current = current.WithTrailingTrivia(UsingTrailingTriviaBuilder.CreateTrailingTrivia(current,
                                                                                                     isLast: false,
                                                                                                     requiresSeparatingLineBreak: true,
                                                                                                     originalBlockEnd: default,
                                                                                                     endOfLine));
            }

            result.Add(current);
        }

        return SyntaxFactory.List(result);
    }

    /// <summary>
    /// Gets, for every directive of the block, its index in the source, and the directives that are led by a comment with
    /// a blank line directly above that comment in the source (FMT-USING-010)
    /// </summary>
    /// <param name="usingDirectives">Using directives as written</param>
    /// <returns>The source index of every directive, and the directives with a blank line above their leading comment</returns>
    private static (Dictionary<UsingDirectiveSyntax, int> SourceIndices, HashSet<UsingDirectiveSyntax> DirectivesWithBlankLineAboveComment) GetSourceLayout(SyntaxList<UsingDirectiveSyntax> usingDirectives)
    {
        var sourceIndices = new Dictionary<UsingDirectiveSyntax, int>();
        var directivesWithBlankLineAboveComment = new HashSet<UsingDirectiveSyntax>();

        for (var sourceIndex = 0; sourceIndex < usingDirectives.Count; sourceIndex++)
        {
            sourceIndices[usingDirectives[sourceIndex]] = sourceIndex;

            if (sourceIndex > 0
                && UsingDirectiveOrderingUtilities.IsLedByComment(usingDirectives[sourceIndex])
                && UsingDirectiveOrderingUtilities.HasBlankLineAbove(usingDirectives[sourceIndex - 1], usingDirectives[sourceIndex]))
            {
                directivesWithBlankLineAboveComment.Add(usingDirectives[sourceIndex]);
            }
        }

        return (sourceIndices, directivesWithBlankLineAboveComment);
    }

    /// <summary>
    /// Detaches the header trivia of the original first directive when another directive takes the first position: the
    /// header joins the leading trivia of the first position, and the original first directive moves away with the rest of
    /// its leading trivia, keeping its source index and whether it starts its line or has a blank line above its comment
    /// </summary>
    /// <param name="originalFirst">The first directive as written</param>
    /// <param name="scopeIndentation">The indentation of the scope that holds the directives</param>
    /// <param name="firstLeadingTriviaPrefix">The leading trivia that the first position starts with</param>
    /// <param name="canonical">The directives in canonical order</param>
    /// <param name="directivesStartingTheirLine">The directives that start their line in the source</param>
    /// <param name="sourceIndices">The source index of every directive</param>
    /// <param name="directivesWithBlankLineAboveComment">The directives with a blank line above their leading comment</param>
    private static void DetachHeaderOfOriginalFirst(UsingDirectiveSyntax originalFirst,
                                                    SyntaxTriviaList scopeIndentation,
                                                    ref SyntaxTriviaList firstLeadingTriviaPrefix,
                                                    ref List<UsingDirectiveSyntax> canonical,
                                                    HashSet<UsingDirectiveSyntax> directivesStartingTheirLine,
                                                    Dictionary<UsingDirectiveSyntax, int> sourceIndices,
                                                    HashSet<UsingDirectiveSyntax> directivesWithBlankLineAboveComment)
    {
        if (ReferenceEquals(canonical[0], originalFirst))
        {
            return;
        }

        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(originalFirst.GetLeadingTrivia());

        if (header.Count > 0)
        {
            firstLeadingTriviaPrefix = firstLeadingTriviaPrefix.AddRange(header);

            // A header that ends its line leaves the directive taking the first position on a line of its
            // own, which starts at the whitespace of the original first directive's line (FMT-USING-011);
            // that whitespace stays in the remainder for the directive moving away from the top
            if (SyntaxTriviaUtilities.EndsLine(header.Last()))
            {
                firstLeadingTriviaPrefix = firstLeadingTriviaPrefix.AddRange(scopeIndentation);
            }

            var detachedFirst = originalFirst.WithLeadingTrivia(remainder);

            if (directivesStartingTheirLine.Contains(originalFirst))
            {
                directivesStartingTheirLine.Add(detachedFirst);
            }

            sourceIndices[detachedFirst] = sourceIndices[originalFirst];

            // The header ends with a blank line, so when a comment is left to lead the directive that moves
            // away from the top, that blank line stood directly above the comment
            if (UsingDirectiveOrderingUtilities.IsLedByComment(detachedFirst))
            {
                directivesWithBlankLineAboveComment.Add(detachedFirst);
            }

            canonical = canonical.ConvertAll(current => ReferenceEquals(current, originalFirst) ? detachedFirst : current);
        }
    }

    /// <summary>
    /// Writes a line break between the text that stays in front of the block's first position and the comment that leads the
    /// directive taking that position, where that text does not end its line (FMT-USING-013). The text is the header, or,
    /// without one, the token in front of the block with the comments that trail it. The line break replaces the whitespace
    /// at the end of the header; <see cref="OrganizeScope"/> does the same behind the token. A blank line above the comment
    /// stays as exactly one, except below an opening brace. The comment then starts the block, so its whitespace becomes the
    /// scope's indentation (FMT-USING-011)
    /// </summary>
    /// <param name="newFirst">The directive that takes the first position from another one</param>
    /// <param name="tokenInFrontOfBlock">The token in front of the block</param>
    /// <param name="hasBlankLineAboveComment">Whether a blank line stood directly above the comment that leads the directive in the source</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    /// <param name="firstLeadingTriviaPrefix">The leading trivia that the first position starts with, the header included</param>
    /// <param name="scopeIndentation">The indentation of the scope that holds the directives</param>
    private static void StartLineOfFirstComment(UsingDirectiveSyntax newFirst,
                                                SyntaxToken tokenInFrontOfBlock,
                                                bool hasBlankLineAboveComment,
                                                string endOfLine,
                                                ref SyntaxTriviaList firstLeadingTriviaPrefix,
                                                ref SyntaxTriviaList scopeIndentation)
    {
        var lastTriviaInFront = tokenInFrontOfBlock.TrailingTrivia
                                                   .Concat(firstLeadingTriviaPrefix)
                                                   .LastOrDefault(static trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia) == false);
        var hasTextInFront = tokenInFrontOfBlock.IsKind(SyntaxKind.None) == false
                             || lastTriviaInFront.IsKind(SyntaxKind.None) == false;

        if (hasTextInFront == false
            || SyntaxTriviaUtilities.EndsLine(lastTriviaInFront)
            || UsingDirectiveOrderingUtilities.IsLedByComment(newFirst) == false)
        {
            return;
        }

        var header = UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia(firstLeadingTriviaPrefix);
        var isBelowOpeningBrace = header.Count == 0
                                  && tokenInFrontOfBlock.IsKind(SyntaxKind.OpenBraceToken);

        scopeIndentation = UsingLeadingTriviaBuilder.GetFirstLineIndentation(newFirst.GetLeadingTrivia());
        firstLeadingTriviaPrefix = header.Add(SyntaxFactory.EndOfLine(endOfLine));

        if (hasBlankLineAboveComment
            && isBelowOpeningBrace == false)
        {
            firstLeadingTriviaPrefix = firstLeadingTriviaPrefix.Add(SyntaxFactory.EndOfLine(endOfLine));
        }

        firstLeadingTriviaPrefix = firstLeadingTriviaPrefix.AddRange(scopeIndentation);
    }

    /// <summary>
    /// Places each documentation comment behind a directive that sorting makes the last one on a line of its own above that
    /// directive when the comment would document the type behind the block there (FMT-USING-006, FMT-DOC-015). Every other
    /// comment stays behind the directive. The first comment that leads the directive gets a blank line above it; behind
    /// comments on lines of their own that already lead the directive, no blank line is added
    /// </summary>
    /// <param name="tokenBehindBlock">The token behind the block</param>
    /// <param name="scopeIndentation">The indentation of the scope that holds the directives</param>
    /// <param name="canonical">The directives in canonical order</param>
    /// <param name="directivesStartingTheirLine">The directives that start their line in the source</param>
    /// <param name="sourceIndices">The source index of every directive</param>
    /// <param name="directivesWithBlankLineAboveComment">The directives with a blank line above their leading comment</param>
    /// <param name="endOfLine">Preferred end-of-line sequence</param>
    private static void LeadLastDirectiveWithItsDocumentationComments(SyntaxToken tokenBehindBlock,
                                                                      SyntaxTriviaList scopeIndentation,
                                                                      List<UsingDirectiveSyntax> canonical,
                                                                      HashSet<UsingDirectiveSyntax> directivesStartingTheirLine,
                                                                      Dictionary<UsingDirectiveSyntax, int> sourceIndices,
                                                                      HashSet<UsingDirectiveSyntax> directivesWithBlankLineAboveComment,
                                                                      string endOfLine)
    {
        var last = canonical[canonical.Count - 1];
        var trailingTrivia = last.GetTrailingTrivia();

        if (sourceIndices[last] == canonical.Count - 1
            || trailingTrivia.Any(KeptDocumentationComments.IsDocumentationComment) == false
            || DocumentingCommentUtilities.GetDeclarationStartingWith(tokenBehindBlock) == null)
        {
            return;
        }

        // Only a documentation comment that stays in front of the type detaches one behind the directive from it. Without one,
        // every comment behind the directive would document the type once those behind it have moved
        var firstDocumentingIndex = tokenBehindBlock.LeadingTrivia.Any(KeptDocumentationComments.IsDocumentationComment)
                                        ? DocumentingCommentUtilities.GetFirstDocumentingIndex(trailingTrivia.AddRange(tokenBehindBlock.LeadingTrivia),
                                                                                               KeptDocumentationComments.IsDocumentationComment)
                                        : 0;
        var documentationComments = trailingTrivia.Skip(firstDocumentingIndex)
                                                  .Where(KeptDocumentationComments.IsDocumentationComment)
                                                  .ToList();

        if (documentationComments.Count == 0)
        {
            return;
        }

        var lead = UsingLeadingTriviaBuilder.InsertDocumentationLines(last.GetLeadingTrivia(),
                                                                      documentationComments,
                                                                      directivesStartingTheirLine.Contains(last) ? null : scopeIndentation,
                                                                      endOfLine,
                                                                      out var isLedByInsertedLine);
        var ledDirective = last.WithLeadingTrivia(lead)
                               .WithTrailingTrivia(UsingTrailingTriviaBuilder.RemoveComments(trailingTrivia, documentationComments));

        if (directivesStartingTheirLine.Contains(last))
        {
            directivesStartingTheirLine.Add(ledDirective);
        }

        if (isLedByInsertedLine
            || directivesWithBlankLineAboveComment.Contains(last))
        {
            directivesWithBlankLineAboveComment.Add(ledDirective);
        }

        sourceIndices[ledDirective] = sourceIndices[last];
        canonical[canonical.Count - 1] = ledDirective;
    }

    /// <summary>
    /// Gets the indentation of a scope's using directives as trivia, see
    /// <see cref="UsingDirectiveOrderingUtilities.GetLineIndentation"/>
    /// </summary>
    /// <param name="firstUsingDirective">First using directive of the scope</param>
    /// <returns>The indentation trivia; empty when the line has no indentation</returns>
    private static SyntaxTriviaList GetScopeIndentation(UsingDirectiveSyntax firstUsingDirective)
    {
        var indentation = UsingDirectiveOrderingUtilities.GetLineIndentation(firstUsingDirective);

        return indentation.Length == 0
                   ? SyntaxFactory.TriviaList()
                   : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(indentation));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitCompilationUnit(CompilationUnitSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (CompilationUnitSyntax)base.VisitCompilationUnit(node);

        return node == null
                   ? null
                   : OrganizeScope(node, _endOfLine, _cancellationToken);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (FileScopedNamespaceDeclarationSyntax)base.VisitFileScopedNamespaceDeclaration(node);

        return node == null
                   ? null
                   : OrganizeScope(node, _endOfLine, _cancellationToken);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node);

        return node == null
                   ? null
                   : OrganizeScope(node, _endOfLine, _cancellationToken);
    }

    #endregion // CSharpSyntaxVisitor
}
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Organization;

/// <summary>
/// Code fix provider for <see cref="RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider))]
public class RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the <c>break</c> leaves the block with the lines of its leading trivia that move with it,
    /// lined up with the block's closing brace, while the lines that stay are kept in front of the closing brace as written
    /// and the run of blank lines between them is removed
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="breakStatement">Break statement</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, BreakStatementSyntax breakStatement, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || TryGetFixableNodes(breakStatement, out var block, out var switchSection) == false)
        {
            return document;
        }

        SplitLeadingTrivia(breakStatement.GetLeadingTrivia(), out var stayingTrivia, out var movingTrivia);

        var updatedBreakStatement = breakStatement.WithLeadingTrivia(UpdateLeadingTriviaIndentation(movingTrivia,
                                                                                                    GetIndentationTrivia(sourceText,
                                                                                                                         block.CloseBraceToken)));
        var updatedCloseBraceToken = block.CloseBraceToken.WithLeadingTrivia(stayingTrivia.Concat(block.CloseBraceToken.LeadingTrivia));
        var updatedBlock = block.WithStatements(block.Statements.Remove(breakStatement))
                                .WithCloseBraceToken(updatedCloseBraceToken);
        var updatedSwitchSection = switchSection.WithStatements(switchSection.Statements.Replace(block, updatedBlock)
                                                                                        .Add(updatedBreakStatement));

        return document.WithSyntaxRoot(root.ReplaceNode(switchSection, updatedSwitchSection));
    }

    /// <summary>
    /// Gets the indentation trivia from the current line of a token that starts its line
    /// (<see cref="SyntaxTokenPositionUtilities.StartsLine"/>), so the text in front of it is whitespace
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="token">Token</param>
    /// <returns>The line indentation trivia</returns>
    private static SyntaxTriviaList GetIndentationTrivia(SourceText sourceText, SyntaxToken token)
    {
        var line = sourceText.Lines.GetLineFromPosition(token.SpanStart);
        var indentation = sourceText.ToString(TextSpan.FromBounds(line.Start, token.SpanStart));

        return string.IsNullOrEmpty(indentation)
                   ? []
                   : SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(indentation));
    }

    /// <summary>
    /// Determines whether the <c>break</c> can move behind the block without rearranging a line, separating a directive,
    /// or changing the text of a comment: the <c>break</c> keyword is the first token on its line, so not even the block's
    /// opening brace precedes it there, the block's closing brace starts its line
    /// (<see cref="SyntaxTokenPositionUtilities.StartsLine"/>, so only whitespace stands in front of it there, neither a
    /// comment nor the last line of one) and ends its line (its trailing trivia hold a trivia that ends the line,
    /// <see cref="SyntaxTriviaUtilities.EndsLine"/>, so no token follows it there, not even behind a comment that spans
    /// several lines), no directive and no code that <c>#if</c> excludes lies
    /// between the token in front of the <c>break</c> and the closing brace, no comment that moves with the <c>break</c>
    /// spans several lines (<see cref="SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines"/> over the trivia that move
    /// and the <c>break</c> statement), and no documentation comment of either form, <c>///</c> or <c>/** */</c>, in every
    /// documentation mode (<see cref="DocumentingCommentUtilities.IsDocumentationComment"/>), stands behind the token in front
    /// of the <c>break</c> on its line, on a line that moves with it, inside the <c>break</c> statement, behind it on its
    /// line, or behind the closing brace on its line
    /// </summary>
    /// <param name="breakStatement">Break statement</param>
    /// <param name="block">Containing block</param>
    /// <returns><see langword="true"/> if the <c>break</c> can be moved</returns>
    private static bool CanMoveBreak(BreakStatementSyntax breakStatement, BlockSyntax block)
    {
        var previousToken = breakStatement.GetFirstToken().GetPreviousToken();
        var lastBreakToken = breakStatement.GetLastToken();
        var closeBraceToken = block.CloseBraceToken;
        var sourceText = breakStatement.SyntaxTree.GetText();

        if (sourceText.Lines.GetLineFromPosition(previousToken.Span.End).LineNumber
            == sourceText.Lines.GetLineFromPosition(breakStatement.SpanStart).LineNumber
            || SyntaxTokenPositionUtilities.StartsLine(closeBraceToken) == false
            || closeBraceToken.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine) == false)
        {
            return false;
        }

        var trivia = previousToken.TrailingTrivia
                                  .Concat(breakStatement.DescendantTokens().SelectMany(token => token.LeadingTrivia.Concat(token.TrailingTrivia)))
                                  .Concat(closeBraceToken.LeadingTrivia);

        if (trivia.Any(currentTrivia => currentTrivia.IsDirective || currentTrivia.IsKind(SyntaxKind.DisabledTextTrivia)))
        {
            return false;
        }

        SplitLeadingTrivia(breakStatement.GetLeadingTrivia(), out _, out var movingTrivia);

        var movingSpan = TextSpan.FromBounds(movingTrivia.Count > 0
                                                 ? movingTrivia[0].FullSpan.Start
                                                 : breakStatement.SpanStart,
                                             breakStatement.FullSpan.End);

        if (SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines(breakStatement, movingSpan).Any())
        {
            return false;
        }

        var breakStatementTrivia = breakStatement.DescendantTokens()
                                                 .SelectMany(token => token == breakStatement.GetFirstToken()
                                                                          ? token.TrailingTrivia
                                                                          : token.LeadingTrivia.Concat(token.TrailingTrivia));

        return GetTriviaBehindTokenOnItsLine(previousToken).Concat(movingTrivia)
                                                           .Concat(breakStatementTrivia)
                                                           .Concat(GetTriviaBehindTokenOnItsLine(lastBreakToken))
                                                           .Concat(GetTriviaBehindTokenOnItsLine(closeBraceToken))
                                                           .Any(DocumentingCommentUtilities.IsDocumentationComment) == false;
    }

    /// <summary>
    /// Gets the trivia behind a token on its line: its trailing trivia and, when they end no line, the trivia of the next
    /// token's leading trivia up to the first line end. A parsed documentation comment, <c>///</c> or <c>/** */</c>, behind
    /// code on its line is the leading trivia of the token behind it, so it is found there
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The trivia behind the token on its line</returns>
    private static IEnumerable<SyntaxTrivia> GetTriviaBehindTokenOnItsLine(SyntaxToken token)
    {
        if (token.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine))
        {
            return token.TrailingTrivia;
        }

        return token.TrailingTrivia.Concat(SplitIntoLines(token.GetNextToken().LeadingTrivia)[0]);
    }

    /// <summary>
    /// Splits trivia into lines: each line ends with a trivia that ends its line
    /// (<see cref="SyntaxTriviaUtilities.EndsLine"/>), and the trivia behind the last line end form a last line of their own
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns>The lines</returns>
    private static List<List<SyntaxTrivia>> SplitIntoLines(IEnumerable<SyntaxTrivia> trivia)
    {
        List<List<SyntaxTrivia>> lines = [];
        List<SyntaxTrivia> currentLine = [];

        foreach (var currentTrivia in trivia)
        {
            currentLine.Add(currentTrivia);

            if (SyntaxTriviaUtilities.EndsLine(currentTrivia))
            {
                lines.Add(currentLine);
                currentLine = [];
            }
        }

        lines.Add(currentLine);

        return lines;
    }

    /// <summary>
    /// Splits the leading trivia of the <c>break</c> at the last blank line in front of the <c>break</c> keyword's line.
    /// Without a blank line, every line moves with the <c>break</c>. Otherwise the lines behind the last blank line and the
    /// <c>break</c> keyword's line move, the run of blank lines that ends with the last blank line is dropped, and the lines
    /// in front of that run stay in the block. A blank line holds only whitespace (<see cref="TokenGapAnalysis.IsBlankLine"/>),
    /// so an empty line inside a comment that spans several lines is not one
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia of the <c>break</c></param>
    /// <param name="stayingTrivia">The trivia that stay in the block, in front of its closing brace</param>
    /// <param name="movingTrivia">The trivia that move with the <c>break</c></param>
    private static void SplitLeadingTrivia(SyntaxTriviaList leadingTrivia, out List<SyntaxTrivia> stayingTrivia, out List<SyntaxTrivia> movingTrivia)
    {
        var lines = SplitIntoLines(leadingTrivia);

        // The last line is the break keyword's own line, so only the lines in front of it are candidates.
        var lastBlankLineIndex = lines.Count - 2;

        while (lastBlankLineIndex >= 0
               && TokenGapAnalysis.IsBlankLine(lines[lastBlankLineIndex]) == false)
        {
            lastBlankLineIndex--;
        }

        if (lastBlankLineIndex < 0)
        {
            stayingTrivia = [];
            movingTrivia = [.. leadingTrivia];

            return;
        }

        var blankLineRunStartIndex = lastBlankLineIndex;

        while (blankLineRunStartIndex > 0
               && TokenGapAnalysis.IsBlankLine(lines[blankLineRunStartIndex - 1]))
        {
            blankLineRunStartIndex--;
        }

        stayingTrivia = [.. lines.Take(blankLineRunStartIndex).SelectMany(line => line)];
        movingTrivia = [.. lines.Skip(lastBlankLineIndex + 1).SelectMany(line => line)];
    }

    /// <summary>
    /// Tries to get the nodes required for a safe code fix
    /// </summary>
    /// <param name="breakStatement">Break statement</param>
    /// <param name="block">Containing block</param>
    /// <param name="switchSection">Containing switch section</param>
    /// <returns><see langword="true"/> if the common fixable pattern was found; otherwise, <see langword="false"/></returns>
    private static bool TryGetFixableNodes(BreakStatementSyntax breakStatement, out BlockSyntax block, out SwitchSectionSyntax switchSection)
    {
        block = null;
        switchSection = null;

        if (breakStatement.Parent is not BlockSyntax breakBlock
            || breakBlock.Parent is not SwitchSectionSyntax containingSwitchSection
            || breakBlock.Statements.Count == 0
            || breakBlock.Statements[breakBlock.Statements.Count - 1] != breakStatement
            || containingSwitchSection.Statements.Count == 0
            || containingSwitchSection.Statements[containingSwitchSection.Statements.Count - 1] != breakBlock
            || CanMoveBreak(breakStatement, breakBlock) == false)
        {
            return false;
        }

        block = breakBlock;
        switchSection = containingSwitchSection;

        return true;
    }

    /// <summary>
    /// Updates indentation in leading trivia to match the target indentation: every line starts with the target
    /// indentation, replacing the whitespace it started with. A line ends with a trivia that ends its line
    /// (<see cref="SyntaxTriviaUtilities.EndsLine"/>)
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia</param>
    /// <param name="indentationTrivia">Target indentation</param>
    /// <returns>The updated leading trivia</returns>
    private static SyntaxTriviaList UpdateLeadingTriviaIndentation(IReadOnlyList<SyntaxTrivia> leadingTrivia, SyntaxTriviaList indentationTrivia)
    {
        List<SyntaxTrivia> updatedLeadingTrivia = [];
        var isAtLineStart = true;

        if (leadingTrivia.Count == 0)
        {
            updatedLeadingTrivia.AddRange(indentationTrivia);

            return SyntaxFactory.TriviaList(updatedLeadingTrivia);
        }

        foreach (var trivia in leadingTrivia)
        {
            if (isAtLineStart)
            {
                if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
                {
                    updatedLeadingTrivia.AddRange(indentationTrivia);
                    isAtLineStart = false;

                    continue;
                }

                if (SyntaxTriviaUtilities.EndsLine(trivia) == false)
                {
                    updatedLeadingTrivia.AddRange(indentationTrivia);
                }
            }

            updatedLeadingTrivia.Add(trivia);
            isAtLineStart = SyntaxTriviaUtilities.EndsLine(trivia);
        }

        return SyntaxFactory.TriviaList(updatedLeadingTrivia);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var breakStatement = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<BreakStatementSyntax>();

                if (breakStatement != null
                    && TryGetFixableNodes(breakStatement, out _, out _))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7501Title,
                                                              token => ApplyCodeFixAsync(context.Document, breakStatement, token),
                                                              nameof(RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
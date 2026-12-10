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
using Reihitsu.Analyzer.Core;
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

        var updatedBreakStatement = breakStatement.WithLeadingTrivia(UpdateLeadingTriviaIndentation(movingTrivia, GetIndentationTrivia(sourceText, block.CloseBraceToken)));
        var updatedCloseBraceToken = block.CloseBraceToken.WithLeadingTrivia(stayingTrivia.Concat(block.CloseBraceToken.LeadingTrivia));
        var updatedBlock = block.WithStatements(block.Statements.Remove(breakStatement))
                                .WithCloseBraceToken(updatedCloseBraceToken);
        var updatedSwitchSection = switchSection.WithStatements(switchSection.Statements.Replace(block, updatedBlock)
                                                                                        .Add(updatedBreakStatement));

        return document.WithSyntaxRoot(root.ReplaceNode(switchSection, updatedSwitchSection));
    }

    /// <summary>
    /// Gets the indentation trivia from a token's current line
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
    /// opening brace precedes it there, the block's closing brace is the first token on its line, no directive and no code
    /// that <c>#if</c> excludes lies between the token in front of the <c>break</c> and the closing brace, and no comment
    /// that moves with the <c>break</c> spans several lines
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

        if (sourceText.Lines.GetLineFromPosition(previousToken.Span.End).LineNumber == sourceText.Lines.GetLineFromPosition(breakStatement.SpanStart).LineNumber
            || sourceText.Lines.GetLineFromPosition(lastBreakToken.Span.End).LineNumber == sourceText.Lines.GetLineFromPosition(closeBraceToken.SpanStart).LineNumber)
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

        var breakStatementTrivia = breakStatement.DescendantTokens()
                                                 .SelectMany(token => token == breakStatement.GetFirstToken()
                                                                          ? token.TrailingTrivia
                                                                          : token.LeadingTrivia.Concat(token.TrailingTrivia));

        return movingTrivia.Concat(breakStatementTrivia).Any(SpansSeveralLines) == false
               && HoldsConsecutiveDocumentationCommentLines(movingTrivia) == false;
    }

    /// <summary>
    /// Determines whether two lines in a row of a trivia list each hold a <c>///</c> documentation comment line read as
    /// text, whatever the documentation mode: when documentation comments are not parsed, Roslyn reads each such line as a
    /// single-line comment of its own, while the lines together form one documentation comment that spans several lines
    /// </summary>
    /// <param name="trivia">Trivia whose lines are inspected</param>
    /// <returns><see langword="true"/> if two consecutive lines each hold a <c>///</c> comment line</returns>
    private static bool HoldsConsecutiveDocumentationCommentLines(IReadOnlyList<SyntaxTrivia> trivia)
    {
        var previousLineIsDocumentationCommentLine = false;

        foreach (var line in SplitIntoLines(trivia))
        {
            var isDocumentationCommentLine = line.Any(IsDocumentationCommentLine);

            if (previousLineIsDocumentationCommentLine
                && isDocumentationCommentLine)
            {
                return true;
            }

            previousLineIsDocumentationCommentLine = isDocumentationCommentLine;
        }

        return false;
    }

    /// <summary>
    /// Determines whether a trivia is a <c>///</c> documentation comment line read as text: a parsed single-line
    /// documentation comment, or a single-line comment that starts with exactly three slashes
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a <c>///</c> comment line</returns>
    private static bool IsDocumentationCommentLine(SyntaxTrivia trivia)
    {
        if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
        {
            return true;
        }

        return trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
               && DocumentationAnalysisUtilities.IsDocumentationLine(trivia.ToString());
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
    /// Determines whether a comment spans several lines: a line break lies inside its text. The line break that ends a
    /// single-line documentation comment is not inside it, so a <c>///</c> comment of one line does not span several lines,
    /// while consecutive <c>///</c> lines parsed as one documentation comment do
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a comment that spans several lines</returns>
    private static bool SpansSeveralLines(SyntaxTrivia trivia)
    {
        if (SyntaxTriviaUtilities.IsCommentTrivia(trivia) == false)
        {
            return false;
        }

        var text = trivia.ToFullString();

        if (SyntaxTriviaUtilities.EndsWithLineBreak(trivia))
        {
            var length = text.Length;

            while (length > 0
                   && LineEndingUtilities.IsLineTerminator(text[length - 1]))
            {
                length--;
            }

            text = text.Substring(0, length);
        }

        return LineEndingUtilities.ContainsLineTerminator(text);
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
    /// (<see cref="SyntaxTriviaUtilities.EndsLine"/>), a <c>///</c> documentation comment that carries its own line break
    /// included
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
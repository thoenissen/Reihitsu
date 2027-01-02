using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8302: Element documentation headers must not be followed by blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8302";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the indices of the lines of every <c>///</c> comment that documents nothing (SHARED-COMMENT-001). The blank lines
    /// behind it are those behind an ordinary comment, which the formatter keeps (FMT-BLANK-010), so they are not reported
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>The line indices</returns>
    private static HashSet<int> GetLineIndicesOfOrdinaryComments(SyntaxNode root, SourceText sourceText)
    {
        var lineIndices = new HashSet<int>();

        foreach (var span in root.DescendantTrivia()
                                 .Where(static trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                                                         && DocumentingCommentUtilities.IsDocumentationOfNothing(trivia))
                                 .Select(static trivia => trivia.FullSpan))
        {
            var lastLineIndex = sourceText.Lines.GetLineFromPosition(span.End - 1).LineNumber;

            for (var lineIndex = sourceText.Lines.GetLineFromPosition(span.Start).LineNumber; lineIndex <= lastLineIndex; lineIndex++)
            {
                lineIndices.Add(lineIndex);
            }
        }

        return lineIndices;
    }

    /// <summary>
    /// Tries to get the complete contiguous run of blank lines beginning at the specified line
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="firstLineIndex">Index of the first possible blank line</param>
    /// <param name="blankLineRun">Span of the complete blank-line run</param>
    /// <returns><see langword="true"/> if a blank-line run was found; otherwise, <see langword="false"/></returns>
    private static bool TryGetBlankLineRun(SourceText sourceText,
                                           int firstLineIndex,
                                           out TextSpan blankLineRun)
    {
        blankLineRun = default;

        if (firstLineIndex >= sourceText.Lines.Count
            || FormattingTextAnalysisUtilities.IsBlankLine(sourceText, firstLineIndex) == false)
        {
            return false;
        }

        var firstLine = sourceText.Lines[firstLineIndex];

        if (firstLine.EndIncludingLineBreak == firstLine.End)
        {
            return false;
        }

        var lastLineIndex = firstLineIndex;

        while (lastLineIndex + 1 < sourceText.Lines.Count
               && FormattingTextAnalysisUtilities.IsBlankLine(sourceText, lastLineIndex + 1))
        {
            lastLineIndex++;
        }

        blankLineRun = TextSpan.FromBounds(firstLine.Start,
                                           sourceText.Lines[lastLineIndex].EndIncludingLineBreak);

        return true;
    }

    /// <summary>
    /// Determines whether the line directly behind a run of blank lines starts with an active <c>#region</c> or
    /// <c>#endregion</c> directive, whose blank line above belongs to the directive (SHARED-BLANK-005)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="blankLineRun">Span of the blank-line run</param>
    /// <returns><see langword="true"/> when a region directive follows the run</returns>
    private static bool IsFollowedByRegionDirective(SyntaxNode root, SourceText sourceText, TextSpan blankLineRun)
    {
        if (blankLineRun.End >= sourceText.Length)
        {
            return false;
        }

        var nextLine = sourceText.Lines.GetLineFromPosition(blankLineRun.End);
        var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, nextLine);
        var directiveStart = nextLine.Start + lineText.Length - lineText.TrimStart().Length;

        if (directiveStart >= nextLine.End)
        {
            return false;
        }

        var trivia = root.FindTrivia(directiveStart);

        return trivia.GetStructure() is RegionDirectiveTriviaSyntax { IsActive: true } or EndRegionDirectiveTriviaSyntax { IsActive: true };
    }

    /// <summary>
    /// Reports a diagnostic for the complete blank-line run that begins at the specified line, unless a region directive
    /// follows it
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="firstLineIndex">Index of the first possible blank line</param>
    private void ReportFollowingBlankLineRun(SyntaxTreeAnalysisContext context,
                                             SyntaxNode root,
                                             SourceText sourceText,
                                             int firstLineIndex)
    {
        if (TryGetBlankLineRun(sourceText, firstLineIndex, out var blankLineRun)
            && IsFollowedByRegionDirective(root, sourceText, blankLineRun) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, blankLineRun)));
        }
    }

    /// <summary>
    /// Reports blank lines that immediately follow multi-line documentation comments, apart from those behind a comment that
    /// documents nothing (SHARED-COMMENT-001)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="root">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    private void AnalyzeMultiLineDocumentationComments(SyntaxTreeAnalysisContext context,
                                                       SyntaxNode root,
                                                       SourceText sourceText)
    {
        foreach (var token in root.DescendantTokens())
        {
            foreach (var documentationComment in token.LeadingTrivia)
            {
                if (documentationComment.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) == false
                    || DocumentingCommentUtilities.IsDocumentationOfNothing(documentationComment))
                {
                    continue;
                }

                var commentEnd = documentationComment.FullSpan.End;
                var commentEndLine = sourceText.Lines.GetLineFromPosition(commentEnd - 1);

                if (string.IsNullOrWhiteSpace(sourceText.ToString(TextSpan.FromBounds(commentEnd, commentEndLine.End))) == false)
                {
                    continue;
                }

                var nextLineIndex = commentEndLine.LineNumber + 1;

                ReportFollowingBlankLineRun(context, root, sourceText, nextLineIndex);
            }
        }
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);
        var nonFormattableLineIndices = FormattingTextAnalysisUtilities.GetNonFormattableLineIndices(root, sourceText);

        // The first line of a comment written behind code is judged as if the comment started its own line (SHARED-DOC-004)
        var lineIndicesBehindCode = DocumentationAnalysisUtilities.GetDocumentationCommentsBehindCode(root, sourceText, context.CancellationToken)
                                                                  .Select(trivia => sourceText.Lines.GetLineFromPosition(trivia.FullSpan.Start).LineNumber)
                                                                  .ToImmutableHashSet();

        var ordinaryCommentLineIndices = GetLineIndicesOfOrdinaryComments(root, sourceText);
        var lineIndex = 0;

        while (lineIndex < sourceText.Lines.Count - 1)
        {
            if (nonFormattableLineIndices.Contains(lineIndex)
                || ordinaryCommentLineIndices.Contains(lineIndex))
            {
                lineIndex++;

                continue;
            }

            var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, sourceText.Lines[lineIndex]);

            if (DocumentationAnalysisUtilities.IsDocumentationLine(lineText) == false
                && lineIndicesBehindCode.Contains(lineIndex) == false)
            {
                lineIndex++;

                continue;
            }

            var nextLineIndex = lineIndex + 1;

            while (nextLineIndex < sourceText.Lines.Count
                   && nonFormattableLineIndices.Contains(nextLineIndex) == false
                   && DocumentationAnalysisUtilities.IsDocumentationLine(FormattingTextAnalysisUtilities.GetLineText(sourceText,
                                                                                                                     sourceText.Lines[nextLineIndex])))
            {
                nextLineIndex++;
            }

            ReportFollowingBlankLineRun(context, root, sourceText, nextLineIndex);

            lineIndex = nextLineIndex;
        }

        AnalyzeMultiLineDocumentationComments(context, root, sourceText);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeActionWithDocumentationModeCheck(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5104: Comments must be on their own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5104CommentsMustBeOnTheirOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5104";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5104CommentsMustBeOnTheirOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the ordinary comments in the trivia of a token: every comment except those that document the declaration the
    /// token starts. Which comment is a <c>///</c> or <c>/** */</c> comment is read from the parsed tree, so a comment that
    /// starts with <c>/***</c> is a <c>/* */</c> comment, as the compiler reads it
    /// </summary>
    /// <param name="token">Token of a tree whose documentation comments are parsed</param>
    /// <returns>The ordinary comments of the token</returns>
    private static IEnumerable<SyntaxTrivia> GetOrdinaryComments(SyntaxToken token)
    {
        var documentationStartIndex = CommentPositionUtilities.GetDocumentationStartIndex(token, SyntaxTriviaUtilities.IsDocumentationCommentTrivia);

        return token.LeadingTrivia
                    .Where((trivia, triviaIndex) => triviaIndex < documentationStartIndex
                                                    || SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia) == false)
                    .Concat(token.TrailingTrivia)
                    .Where(SyntaxTriviaUtilities.IsCommentTrivia);
    }

    /// <summary>
    /// Determines whether the comment stands between the first and the last token of an interpolated string that spans
    /// several lines, and so inside one of its interpolations. Relocating such a comment to its own line would insert text
    /// into the string's literal content and silently change its runtime value, so it is exempt. This checks every enclosing
    /// interpolated string, not just the innermost one, so a comment inside a single-line interpolated string that is itself
    /// nested in a hole of an outer multi-line string is still exempt. A comment in front of the first or behind the last
    /// token belongs to the trivia of the string, but stands outside it
    /// </summary>
    /// <param name="comment">Comment trivia</param>
    /// <returns><see langword="true"/> if the comment is inside such an interpolated string</returns>
    private static bool IsInsideMultiLineInterpolatedString(SyntaxTrivia comment)
    {
        return comment.Token.Parent?.AncestorsAndSelf()
                                   .OfType<InterpolatedStringExpressionSyntax>()
                                   .Any(interpolatedString => interpolatedString.Span.Contains(comment.FullSpan.Start)
                                                              && SyntaxNodeUtilities.IsSingleLine(interpolatedString) == false) == true;
    }

    /// <summary>
    /// Determines which lines hold code. A line holds code when a token overlaps it; whitespace, comments, and directives do
    /// not count
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>For each line, whether it holds code</returns>
    private static bool[] GetCodeLines(SyntaxNode syntaxRoot, SourceText sourceText)
    {
        var codeLines = new bool[sourceText.Lines.Count];

        foreach (var tokenSpan in syntaxRoot.DescendantTokens().Select(token => token.Span))
        {
            if (tokenSpan.IsEmpty == false)
            {
                var (startLine, endLine) = GetLineRange(sourceText, tokenSpan);

                for (var lineIndex = startLine; lineIndex <= endLine; lineIndex++)
                {
                    codeLines[lineIndex] = true;
                }
            }
        }

        return codeLines;
    }

    /// <summary>
    /// Determines whether a comment shares any of the lines it spans with code. Other comments around it do not count, so
    /// several comments on a line without code are all on their own line
    /// </summary>
    /// <param name="commentSpan">Span of the comment</param>
    /// <param name="codeLines">For each line, whether it holds code</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the comment is not on its own line</returns>
    private static bool SharesLineWithCode(TextSpan commentSpan, bool[] codeLines, SourceText sourceText)
    {
        var (startLine, endLine) = GetLineRange(sourceText, commentSpan);

        for (var lineIndex = startLine; lineIndex <= endLine; lineIndex++)
        {
            if (codeLines[lineIndex])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the indexes of the first and the last line that hold a character of the span
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="span">Span that is not empty</param>
    /// <returns>The indexes of the first and the last line</returns>
    private static (int StartLine, int EndLine) GetLineRange(SourceText sourceText, TextSpan span)
    {
        return (sourceText.Lines.IndexOf(span.Start), sourceText.Lines.IndexOf(span.End - 1));
    }

    /// <summary>
    /// Analyzes the syntax tree. Its comments are read from the text parsed with documentation comments, so the diagnostics
    /// do not depend on the documentation mode. Comments inside preprocessor directives belong to structured trivia and are
    /// not visited
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = DocumentationAnalysisUtilities.GetRootWithParsedDocumentation(context.Tree, context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);
        var codeLines = GetCodeLines(syntaxRoot, sourceText);

        // Skipped tokens are visited, because the comments next to a syntax error belong to them
        var tokens = syntaxRoot.DescendantTokens(static node => node is not StructuredTriviaSyntax or SkippedTokensTriviaSyntax,
                                                 descendIntoTrivia: true);

        foreach (var comment in tokens.SelectMany(GetOrdinaryComments))
        {
            // Each line of a run of /// lines is a comment of its own
            var reportedSpans = CommentPositionUtilities.GetCommentLocations(comment)
                                                        .Select(location => location.SourceSpan)
                                                        .Where(commentSpan => SharesLineWithCode(commentSpan, codeLines, sourceText)
                                                                              && IsInsideMultiLineInterpolatedString(comment) == false);

            foreach (var commentSpan in reportedSpans)
            {
                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, commentSpan)));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
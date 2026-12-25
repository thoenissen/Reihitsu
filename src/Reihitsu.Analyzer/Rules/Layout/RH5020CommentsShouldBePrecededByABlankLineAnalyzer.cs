using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5020: Comments should be preceded by a blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5020CommentsShouldBePrecededByABlankLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5020";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5020CommentsShouldBePrecededByABlankLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the comment is the first content behind an opening token or of a switch section: the token in
    /// front of its owning token is missing, opens content (<see cref="SyntaxTriviaUtilities.IsContentOpeningToken"/>), or
    /// is the colon of a switch label (RH5020-002)
    /// </summary>
    /// <param name="commentTrivia">The comment trivia</param>
    /// <returns><see langword="true"/> if the comment is the first content behind an opening token or of a switch section</returns>
    private static bool IsFirstCommentBehindOpeningToken(SyntaxTrivia commentTrivia)
    {
        var previousToken = commentTrivia.Token.GetPreviousToken();

        return previousToken.RawKind == 0
               || SyntaxTriviaUtilities.IsContentOpeningToken(previousToken)
               || (previousToken.IsKind(SyntaxKind.ColonToken)
                   && previousToken.Parent?.Kind() is SyntaxKind.CaseSwitchLabel
                                                   or SyntaxKind.CasePatternSwitchLabel
                                                   or SyntaxKind.DefaultSwitchLabel);
    }

    /// <summary>
    /// Determines whether the comment belongs to the line of the token in front of it, as the later lines of a <c>///</c>
    /// comment behind that token do (RH5020-001), or directly follows another comment or a directive that comes after that
    /// line (RH5020-003)
    /// </summary>
    /// <param name="commentTrivia">The comment trivia</param>
    /// <returns><see langword="true"/> when the comment continues an earlier comment or follows a directive; otherwise, <see langword="false"/></returns>
    private static bool ContinuesCommentOrDirective(SyntaxTrivia commentTrivia)
    {
        var leadingTrivia = commentTrivia.Token.LeadingTrivia;
        var commentIndex = leadingTrivia.IndexOf(commentTrivia);

        var previousLineCount = CommentLineUtilities.CountLeadingTriviaOnPreviousLine(commentTrivia.Token, true);

        if (commentIndex >= 0
            && commentIndex < previousLineCount)
        {
            return true;
        }

        for (var index = commentIndex - 1; index >= previousLineCount; index--)
        {
            var trivia = leadingTrivia[index];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                || trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                continue;
            }

            return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                   || trivia.IsDirective;
        }

        return false;
    }

    /// <summary>
    /// Analyzes ordinary comments for missing separating blank lines
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var trivia in syntaxRoot.DescendantTrivia(descendIntoTrivia: true).Where(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            var commentStart = sourceText.Lines.GetLinePosition(trivia.FullSpan.Start);
            var commentLineIndex = commentStart.Line;

            if (commentLineIndex == 0)
            {
                continue;
            }

            var commentLine = sourceText.Lines[commentLineIndex];
            var commentLineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, commentLine);
            var commentColumnIndex = Math.Min(commentStart.Character, commentLineText.Length);

            if (string.IsNullOrWhiteSpace(commentLineText.Substring(0, commentColumnIndex)) == false)
            {
                continue;
            }

            var previousNonBlankLineIndex = FormattingTextAnalysisUtilities.FindPreviousNonBlankLineIndex(sourceText, commentLineIndex);

            if (previousNonBlankLineIndex < 0
                || commentLineIndex - previousNonBlankLineIndex > 1
                || ContinuesCommentOrDirective(trivia)
                || IsFirstCommentBehindOpeningToken(trivia)
                || DocumentingCommentUtilities.IsDocumentingComment(trivia, DocumentingCommentUtilities.IsDocumentationComment))
            {
                continue;
            }

            // Each line of a /// comment is a comment of its own, and the later ones follow the first
            context.ReportDiagnostic(CreateDiagnostic(CommentPositionUtilities.GetCommentLocations(trivia).First()));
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
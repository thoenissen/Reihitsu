using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5034: Comments must not be placed between a documentation comment and its declaration
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer : CommentPositionAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5034";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer()
        : base(DiagnosticId)
    {
    }

    #endregion // Constructor

    #region CommentPositionAnalyzerBase

    /// <inheritdoc/>
    protected override bool IsMisplaced(SyntaxTrivia comment, SyntaxToken previousToken, SyntaxToken nextToken)
    {
        if (comment.Token != nextToken)
        {
            return false;
        }

        var leadingTrivia = nextToken.LeadingTrivia;
        var commentIndex = leadingTrivia.IndexOf(comment);

        for (var triviaIndex = 0; triviaIndex < commentIndex; triviaIndex++)
        {
            if (DocumentingCommentUtilities.IsDocumentingComment(leadingTrivia[triviaIndex], DocumentingCommentUtilities.IsDocumentationComment))
            {
                return true;
            }
        }

        return false;
    }

    #endregion // CommentPositionAnalyzerBase
}
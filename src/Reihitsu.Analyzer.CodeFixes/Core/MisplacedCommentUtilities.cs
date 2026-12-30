using System.Collections.Immutable;

using Microsoft.CodeAnalysis;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// Finds a comment that another rule forbids at its place, for the code fixes that such a comment withholds (SHARED-FIX-019).
/// The verdict is that of the rules themselves
/// </summary>
internal static class MisplacedCommentUtilities
{
    #region Properties

    /// <summary>
    /// Every rule that reports a comment because of the code on both sides of it. RH5048 is left out, because it reports only
    /// comments in front of a link of a chain, which starts no construct a fix lays out
    /// </summary>
    internal static ImmutableArray<CommentPositionAnalyzerBase> CommentPositionRules { get; } = [
                                                                                                    new RH5033CommentsMustNotBePlacedBetweenAttributesAndDeclarationAnalyzer(),
                                                                                                    new RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer(),
                                                                                                    new RH5035CommentsMustNotBePlacedInsideParameterListAnalyzer(),
                                                                                                    new RH5036CommentsMustNotBePlacedBetweenStatementHeaderAndBodyAnalyzer(),
                                                                                                    new RH5037CommentsMustNotBePlacedBeforeContinuationClauseAnalyzer(),
                                                                                                    new RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer(),
                                                                                                    new RH5039CommentsMustNotBePlacedInsideStatementHeaderAnalyzer(),
                                                                                                    new RH5040CommentsMustNotBePlacedAroundExpressionBodyArrowAnalyzer(),
                                                                                                    new RH5041CommentsMustNotBePlacedInsideDeclaratorListAnalyzer(),
                                                                                                    new RH5042CommentsMustNotBePlacedAroundAssignmentOperatorAnalyzer(),
                                                                                                    new RH5043CommentsMustNotBePlacedInsideBaseListAnalyzer(),
                                                                                                    new RH5044CommentsMustNotBePlacedInsideAttributeListAnalyzer(),
                                                                                                    new RH5045CommentsMustNotBePlacedInsideConditionalExpressionAnalyzer(),
                                                                                                    new RH5046CommentsMustNotBePlacedInsideTypeParameterTypeArgumentOrTupleListAnalyzer(),
                                                                                                    new RH5047CommentsMustNotBePlacedInsideAutoPropertyAccessorListAnalyzer(),
                                                                                                    new RH5049CommentsMustNotBePlacedAfterBinaryOperatorAnalyzer()
                                                                                                ];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether a comment that another rule forbids at its place stands between a token and the token in front of
    /// it, whatever the configuration of that rule (SHARED-FIX-019)
    /// </summary>
    /// <param name="token">First token of the construct a fix lays out</param>
    /// <returns><see langword="true"/> if such a comment stands in front of the token</returns>
    internal static bool StandsBehindMisplacedComment(SyntaxToken token)
    {
        return token.GetPreviousToken()
                    .TrailingTrivia
                    .Concat(token.LeadingTrivia)
                    .Any(static trivia => CommentPositionRules.Any(rule => rule.IsReportedComment(trivia)));
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Puts one space on each side of a query clause's keyword (FMT-SPACE-030): in every gap next to a keyword of the innermost
/// query clause that holds both tokens, the gaps the line-break phase joins (FMT-BREAK-048), and in the gap between the
/// last token of a clause and the keyword that starts the next clause or a query continuation. The gap in front of a
/// query's first <c>from</c> lies in front of the query and is not decided by this rule
/// </summary>
internal sealed class QueryKeywordSpacingRule : ISpacingRule
{
    #region Methods

    /// <summary>
    /// Determines whether a token is the keyword that starts a query clause or a query continuation, other than the
    /// <c>from</c> of a query's first clause: the token in front of such a keyword is the last token of the clause in front
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token starts a clause behind another clause; otherwise, <see langword="false"/></returns>
    private static bool IsKeywordStartingALaterClause(SyntaxToken token)
    {
        return token.Parent switch
               {
                   FromClauseSyntax fromClause => token == fromClause.FromKeyword
                                                  && fromClause.Parent is QueryBodySyntax,
                   JoinClauseSyntax joinClause => token == joinClause.JoinKeyword,
                   LetClauseSyntax letClause => token == letClause.LetKeyword,
                   WhereClauseSyntax whereClause => token == whereClause.WhereKeyword,
                   OrderByClauseSyntax orderByClause => token == orderByClause.OrderByKeyword,
                   SelectClauseSyntax selectClause => token == selectClause.SelectKeyword,
                   GroupClauseSyntax groupClause => token == groupClause.GroupKeyword,
                   QueryContinuationSyntax continuation => token == continuation.IntoKeyword,
                   _ => false
               };
    }

    #endregion // Methods

    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (JoinedGapUtilities.IsQueryKeywordGap(left, right)
            || IsKeywordStartingALaterClause(right))
        {
            return 1;
        }

        return null;
    }

    #endregion // ISpacingRule
}
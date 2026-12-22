using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Aligns every clause of a query expression that starts a line — a <c>from</c>, <c>let</c>, <c>where</c>, <c>join</c>,
/// <c>orderby</c>, <c>select</c>, or <c>group</c> clause, or the <c>into</c> of a query continuation — with the first token of
/// the query expression the clause belongs to, wherever the query stands (FMT-INDENT-035). The clauses behind an <c>into</c>
/// belong to the query expression that holds the continuation. The later orderings of an <c>orderby</c> clause that start a
/// line align with the first token of the clause's first ordering (FMT-INDENT-041). A line inside a clause that starts at
/// another token of the clause is a continuation line of that clause (FMT-INDENT-034)
/// </summary>
internal sealed class QueryClauseContributor : ILayoutContributor
{
    #region Constants

    /// <summary>
    /// The source identifier for layout entries contributed by this class
    /// </summary>
    private const string QueryClauseSource = "QueryClause";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Aligns every ordering behind the first one of an <c>orderby</c> clause that starts a line with the first token of the
    /// first ordering (FMT-INDENT-041)
    /// </summary>
    /// <param name="orderByClause">The <c>orderby</c> clause</param>
    /// <param name="model">The layout model</param>
    private static void AlignLaterOrderings(OrderByClauseSyntax orderByClause, LayoutModel model)
    {
        var anchorToken = orderByClause.Orderings[0].GetFirstToken();
        var column = LayoutComputer.GetAdjustedColumn(anchorToken, model);

        foreach (var ordering in orderByClause.Orderings.Skip(1))
        {
            LayoutComputer.SetIfFirstOnLine(ordering.GetFirstToken(), column, QueryClauseSource, model, anchorToken);
        }
    }

    #endregion // Methods

    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is OrderByClauseSyntax orderByClause)
        {
            AlignLaterOrderings(orderByClause, model);

            return;
        }

        if (node is not QueryExpressionSyntax queryExpression)
        {
            return;
        }

        var anchorToken = queryExpression.GetFirstToken();
        var column = LayoutComputer.GetAdjustedColumn(anchorToken, model);

        for (var body = queryExpression.Body; body != null; body = body.Continuation?.Body)
        {
            foreach (var clause in body.Clauses)
            {
                LayoutComputer.SetIfFirstOnLine(clause.GetFirstToken(), column, QueryClauseSource, model, anchorToken);
            }

            if (body.SelectOrGroup != null)
            {
                LayoutComputer.SetIfFirstOnLine(body.SelectOrGroup.GetFirstToken(), column, QueryClauseSource, model, anchorToken);
            }

            if (body.Continuation != null)
            {
                LayoutComputer.SetIfFirstOnLine(body.Continuation.GetFirstToken(), column, QueryClauseSource, model, anchorToken);
            }
        }
    }

    #endregion // ILayoutContributor
}
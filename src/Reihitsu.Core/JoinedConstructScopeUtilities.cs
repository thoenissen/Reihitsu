using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// The one statement of which code belongs to a construct whose authored line breaks the formatter joins: the header of a
/// <c>for</c> statement (FMT-BREAK-099), and a tuple expression, a tuple type, and the parenthesized names behind a <c>var</c>
/// (FMT-BREAK-100). The code between the braces of a block, of an initializer that always stands on several lines, or of a switch
/// expression is no part of the construct around the braces and is laid out as anywhere else
/// </summary>
public static class JoinedConstructScopeUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a node lies inside the header of a <c>for</c> statement or inside a tuple, with no braces between whose
    /// code is laid out as anywhere else: the joined-construct fact (FMT-PIPE-024), which the RH5309 analyzer reads as well
    /// (RH5309-004)
    /// </summary>
    /// <param name="node">The node, still part of its document</param>
    /// <returns><see langword="true"/> if the node lies in such a construct; otherwise, <see langword="false"/></returns>
    public static bool IsInJoinedConstruct(SyntaxNode node)
    {
        // A statement or a member declaration ends the search: it stands in no header, and in a tuple only behind the braces of a block
        for (var current = node; current.Parent != null && current is not (StatementSyntax or MemberDeclarationSyntax); current = current.Parent)
        {
            if (IsBetweenBraces(current))
            {
                return false;
            }

            if (current.Parent is ForStatementSyntax || IsTuple(current.Parent))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a node is a tuple expression, a tuple type, or the parenthesized names behind a <c>var</c>
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node is one of them; a positional pattern is not</returns>
    public static bool IsTuple(SyntaxNode node)
    {
        return node is TupleExpressionSyntax or TupleTypeSyntax or ParenthesizedVariableDesignationSyntax;
    }

    /// <summary>
    /// Determines whether a node stands between the braces of the node around it, whose code is laid out as anywhere else
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node stands between such braces</returns>
    public static bool IsBetweenBraces(SyntaxNode node)
    {
        return node.Parent switch
               {
                   SwitchExpressionSyntax => node is SwitchExpressionArmSyntax,
                   AnonymousObjectCreationExpressionSyntax => node is AnonymousObjectMemberDeclaratorSyntax,
                   { } parent => HoldsCodeBetweenBraces(parent),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a node holds, between its braces, code that is laid out as anywhere else
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node is a block, an initializer that always stands on several lines (FMT-BREAK-021), or a switch expression</returns>
    public static bool HoldsCodeBetweenBraces(SyntaxNode node)
    {
        return node.Kind() is SyntaxKind.Block
                           or SyntaxKind.SwitchExpression
                           or SyntaxKind.ObjectInitializerExpression
                           or SyntaxKind.CollectionInitializerExpression
                           or SyntaxKind.WithInitializerExpression
                           or SyntaxKind.AnonymousObjectCreationExpression;
    }

    #endregion // Methods
}
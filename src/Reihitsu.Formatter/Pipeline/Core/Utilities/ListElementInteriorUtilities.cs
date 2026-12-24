using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Core.Utilities;

/// <summary>
/// Shared decisions about the interior of an element of an argument-, parameter-, attribute-, tuple-, or
/// type-argument-like list: which nodes are such elements, and which tokens inside an element stand between the
/// delimiters of a nested construct that lays out its own lines. The line-break phase decides with them which interior
/// wraps it joins, for the tokens of a document and for those of a node-level formatting root alike
/// </summary>
internal static class ListElementInteriorUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a node is an element of a list whose element interiors are joined and aligned with the
    /// element
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if the node is such a list element; otherwise, <see langword="false"/></returns>
    internal static bool IsListElement(SyntaxNode node)
    {
        return node switch
               {
                   ArgumentSyntax => true,
                   AttributeArgumentSyntax => true,
                   ParameterSyntax { Parent: BaseParameterListSyntax } => true,
                   TypeParameterSyntax => true,
                   FunctionPointerParameterSyntax => true,
                   TupleElementSyntax => true,
                   AttributeSyntax => true,
                   TypeSyntax { Parent: TypeArgumentListSyntax } => true,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a node is, or lies inside, a list element (<see cref="IsListElement"/>) and its
    /// first token does not stand between the delimiters of a construct inside that element
    /// (<see cref="StandsInsideConstruct"/>). A construct whose delimiters stand behind the first token, the node's own
    /// included, does not count. This is the fact a node-level entry point captures for its formatting root, which has no parent, so that the
    /// interior wraps of the root are joined as they are joined in its document
    /// </summary>
    /// <param name="node">The node, still part of its document</param>
    /// <returns><see langword="true"/> if the node's interior wraps belong to the list element around it</returns>
    internal static bool LiesInListElement(SyntaxNode node)
    {
        var element = node.FirstAncestorOrSelf<SyntaxNode>(IsListElement);

        return element != null
               && StandsInsideConstruct(node.GetFirstToken(), element) == false;
    }

    /// <summary>
    /// Determines whether a token of a list element stands between the delimiters of a construct inside the element that lays
    /// out its own lines, as decided by <see cref="ConstructDelimiterUtilities.StandsBetweenDelimiters"/>
    /// </summary>
    /// <param name="token">The token</param>
    /// <param name="element">The list element containing the token, or the formatting root that stands for it and can be such a construct itself</param>
    /// <returns><see langword="true"/> if a construct lays out the token's line; otherwise, <see langword="false"/></returns>
    internal static bool StandsInsideConstruct(SyntaxToken token, SyntaxNode element)
    {
        for (var node = token.Parent; node != null; node = node.Parent)
        {
            if (ConstructDelimiterUtilities.StandsBetweenDelimiters(node, token))
            {
                return true;
            }

            if (node == element)
            {
                break;
            }
        }

        return false;
    }

    #endregion // Methods
}
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Defines which parameter lists the rules about the line breaks of a parameter list check (SHARED-JOIN-004): every list in
/// parentheses, and the bracketed list of an indexer without an expression body
/// </summary>
internal static class ParameterListLayoutPolicy
{
    #region Properties

    /// <summary>
    /// Kinds of the parameter lists to register for; <see cref="GetCheckedParameterList"/> decides which of them are checked
    /// </summary>
    internal static ImmutableArray<SyntaxKind> ParameterListKinds { get; } = [SyntaxKind.ParameterList, SyntaxKind.BracketedParameterList];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets the parameter list to check. The list of an indexer with an expression body is left out, because RH5419 reports
    /// the whole indexer when that list is wrapped
    /// </summary>
    /// <param name="node">Node of one of the <see cref="ParameterListKinds"/></param>
    /// <returns>The parameter list, or <see langword="null"/> when the node is not a list to check</returns>
    internal static BaseParameterListSyntax GetCheckedParameterList(SyntaxNode node)
    {
        return node is ParameterListSyntax or BracketedParameterListSyntax { Parent: IndexerDeclarationSyntax { ExpressionBody: null } }
                   ? (BaseParameterListSyntax)node
                   : null;
    }

    #endregion // Methods
}
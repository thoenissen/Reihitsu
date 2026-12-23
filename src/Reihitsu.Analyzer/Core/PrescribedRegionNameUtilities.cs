using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The one owner of which region names the grouping rules RH7401 to RH7404 and RH7409 to RH7412 prescribe, so the rules
/// that read a region's name leave them out (SHARED-REGGROUP-007, SHARED-REGGROUP-008)
/// </summary>
internal static class PrescribedRegionNameUtilities
{
    #region Fields

    /// <summary>
    /// Prescribed names per type, so a type with many regions has its members walked once. The table holds a type weakly
    /// and its names are plain strings, so no entry outlives the compilation of its type
    /// </summary>
    private static readonly ConditionalWeakTable<INamedTypeSymbol, HashSet<string>> _prescribedNames = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Determines whether the description of a region directive is a name that a member of the directive's type prescribes
    /// (SHARED-REGGROUP-007)
    /// </summary>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="description">Description of the directive</param>
    /// <param name="semanticModel">Semantic model of the directive's tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the name is prescribed</returns>
    internal static bool IsPrescribed(DirectiveTriviaSyntax directive,
                                      string description,
                                      SemanticModel semanticModel,
                                      CancellationToken cancellationToken)
    {
        return GetDirectiveType(directive, semanticModel, cancellationToken) is { } typeSymbol
               && GetPrescribedNames(typeSymbol, cancellationToken).Contains(description);
    }

    /// <summary>
    /// Determines whether the description of a region directive is a name that a member of the directive's type prescribes
    /// (SHARED-REGGROUP-007) or, for a directive in a branch the build excludes, the name of any base type or interface of
    /// that type (SHARED-REGGROUP-008)
    /// </summary>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="description">Description of the directive</param>
    /// <param name="semanticModel">Semantic model of the directive's tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the name is prescribed or may be prescribed in the excluded branch</returns>
    internal static bool IsPrescribedInAnyBranch(DirectiveTriviaSyntax directive,
                                                 string description,
                                                 SemanticModel semanticModel,
                                                 CancellationToken cancellationToken)
    {
        return IsPrescribed(directive, description, semanticModel, cancellationToken)
               || (directive.IsActive == false
                   && RegionCategoryUtilities.GetRegionCategory(GetDirectiveType(directive, semanticModel, cancellationToken), description)
                      != RegionCategory.Custom);
    }

    /// <summary>
    /// Gets the type a directive belongs to: the innermost type declaration whose braces enclose it. A directive in front
    /// of a type, in its parameter list, or in its base list belongs to the type around that one
    /// </summary>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="semanticModel">Semantic model of the directive's tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The type, or <see langword="null"/> when no braces of a type enclose the directive</returns>
    private static INamedTypeSymbol GetDirectiveType(DirectiveTriviaSyntax directive,
                                                     SemanticModel semanticModel,
                                                     CancellationToken cancellationToken)
    {
        for (var node = directive.ParentTrivia.Token.Parent; node != null; node = node.Parent)
        {
            if (node is BaseTypeDeclarationSyntax typeDeclaration
                && directive.SpanStart >= typeDeclaration.OpenBraceToken.Span.End
                && directive.SpanStart < typeDeclaration.CloseBraceToken.SpanStart)
            {
                return semanticModel.GetDeclaredSymbol(typeDeclaration, cancellationToken);
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the region names the members of a type prescribe
    /// </summary>
    /// <param name="typeSymbol">Type symbol</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The region names</returns>
    private static HashSet<string> GetPrescribedNames(INamedTypeSymbol typeSymbol, CancellationToken cancellationToken)
    {
        return _prescribedNames.GetValue(typeSymbol, currentType => CollectPrescribedNames(currentType, cancellationToken));
    }

    /// <summary>
    /// Collects the region names the members of a type prescribe: the names the grouping rules ask for, for every member
    /// they check in any declaration of the type
    /// </summary>
    /// <param name="typeSymbol">Type symbol</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The region names, none for a type whose declarations the grouping rules do not check (SHARED-REGGROUP-001)</returns>
    private static HashSet<string> CollectPrescribedNames(INamedTypeSymbol typeSymbol, CancellationToken cancellationToken)
    {
        if (typeSymbol.TypeKind is not (TypeKind.Class or TypeKind.Struct))
        {
            return [];
        }

        var checkedMembers = typeSymbol.GetMembers()
                                       .Where(member => IsCheckedByGroupingRule(member, cancellationToken))
                                       .ToList();
        var names = OverrideMemberUtilities.GetOverrideRegionNames(checkedMembers);

        foreach (var member in checkedMembers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            names.UnionWith(InterfaceImplementationUtilities.GetInterfaceRegionNames(member));
        }

        return names;
    }

    /// <summary>
    /// Determines whether one of the grouping rules checks a member. They check method, property, indexer, and event
    /// declarations, so the property of a positional record parameter, a member the compiler synthesizes, and an operator
    /// are not checked
    /// </summary>
    /// <param name="member">Member</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if a grouping rule checks the member</returns>
    private static bool IsCheckedByGroupingRule(ISymbol member, CancellationToken cancellationToken)
    {
        return member switch
               {
                   IEventSymbol => true,
                   IMethodSymbol
                   or IPropertySymbol => member.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax(cancellationToken) is MethodDeclarationSyntax
                                                                                                                                  or PropertyDeclarationSyntax
                                                                                                                                  or IndexerDeclarationSyntax),
                   _ => false
               };
    }

    #endregion // Methods
}
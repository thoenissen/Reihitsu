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

    /// <summary>
    /// Positions of the directives <see cref="GetDirectivesAroundExcludedBranches"/> collects per tree, so a tree with many
    /// regions has its directives walked once. The table holds a tree weakly and its positions are plain numbers
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, HashSet<int>> _directivesAroundExcludedBranches = new();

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
    /// (SHARED-REGGROUP-007) or, for a directive in a branch the build excludes or of a region around such a branch, the
    /// name of any base type or interface of that type (SHARED-REGGROUP-008)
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
               || (RegionCategoryUtilities.GetRegionCategory(GetDirectiveType(directive, semanticModel, cancellationToken), description)
                   != RegionCategory.Custom
                   && (directive.IsActive == false
                       || IsAroundExcludedBranch(directive, cancellationToken)));
    }

    /// <summary>
    /// Gets the type a directive belongs to (<see cref="RegionDirectiveUtilities.GetOwningTypeDeclaration"/>)
    /// </summary>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="semanticModel">Semantic model of the directive's tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The type, or <see langword="null"/> when the directive belongs to no type declaration</returns>
    private static INamedTypeSymbol GetDirectiveType(DirectiveTriviaSyntax directive,
                                                     SemanticModel semanticModel,
                                                     CancellationToken cancellationToken)
    {
        return RegionDirectiveUtilities.GetOwningTypeDeclaration(directive.ParentTrivia) is { } typeDeclaration
                   ? semanticModel.GetDeclaredSymbol(typeDeclaration, cancellationToken)
                   : null;
    }

    /// <summary>
    /// Determines whether a branch the build excludes lies between the two directives of the region a directive opens or closes
    /// </summary>
    /// <param name="directive">Region or endregion directive</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the region encloses an excluded branch</returns>
    private static bool IsAroundExcludedBranch(DirectiveTriviaSyntax directive, CancellationToken cancellationToken)
    {
        return _directivesAroundExcludedBranches.GetValue(directive.SyntaxTree,
                                                          tree => GetDirectivesAroundExcludedBranches(tree.GetRoot(cancellationToken)))
                                                .Contains(directive.ParentTrivia.SpanStart);
    }

    /// <summary>
    /// Gets the positions of the directives of every region that encloses a branch the build excludes. A branch counts by
    /// the directive that opens it, so an empty one counts as well
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <returns>Start positions of the region and endregion directives</returns>
    private static HashSet<int> GetDirectivesAroundExcludedBranches(SyntaxNode syntaxRoot)
    {
        var positions = new HashSet<int>();
        var excludedBranches = syntaxRoot.DescendantTrivia(static node => node.ContainsDirectives)
                                         .Where(static trivia => trivia.IsDirective
                                                                 && trivia.GetStructure() is BranchingDirectiveTriviaSyntax { BranchTaken: false })
                                         .Select(static trivia => trivia.SpanStart)
                                         .ToList();

        if (excludedBranches.Count == 0)
        {
            return positions;
        }

        foreach (var (region, endRegion) in RegionDirectiveUtilities.GetRegionPairs(syntaxRoot, includeDirective: null))
        {
            // No branch starts where a region does, so the search returns the complement of the next branch behind it
            var nextBranch = ~excludedBranches.BinarySearch(region.SpanStart);

            if (nextBranch < excludedBranches.Count
                && excludedBranches[nextBranch] < endRegion.SpanStart)
            {
                positions.Add(region.SpanStart);
                positions.Add(endRegion.SpanStart);
            }
        }

        return positions;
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
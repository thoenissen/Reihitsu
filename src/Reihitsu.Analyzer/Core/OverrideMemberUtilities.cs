using System.Collections.Generic;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Shared helpers for override-member analysis
/// </summary>
internal static class OverrideMemberUtilities
{
    #region Methods

    /// <summary>
    /// Gets the names of the regions an override belongs in: the name of the type that introduced the member it overrides
    /// (SHARED-REGGROUP-003)
    /// </summary>
    /// <param name="memberSymbol">Symbol of a method, property, indexer, or event</param>
    /// <returns>The one name, or no name when the member overrides nothing</returns>
    internal static IReadOnlyList<string> GetOverrideRegionNames(ISymbol memberSymbol)
    {
        return memberSymbol switch
               {
                   IMethodSymbol { OverriddenMethod: not null } methodSymbol => [GetOriginalDeclaringTypeName(methodSymbol)],
                   IPropertySymbol { OverriddenProperty: not null } propertySymbol => [GetOriginalDeclaringTypeName(propertySymbol)],
                   IEventSymbol { OverriddenEvent: not null } eventSymbol => [GetOriginalDeclaringTypeName(eventSymbol)],
                   _ => []
               };
    }

    /// <summary>
    /// Gets the names of the regions the overrides among the given members belong in: the names of the types that introduced
    /// a member that one of them overrides, whatever the member's kind. For all members of a type, these are the names of
    /// its override regions (SHARED-REGGROUP-006)
    /// </summary>
    /// <param name="members">Members of one type; those the compiler synthesizes and methods that are no ordinary methods, such as accessors, are left out</param>
    /// <returns>The region names</returns>
    internal static HashSet<string> GetOverrideRegionNames(IEnumerable<ISymbol> members)
    {
        var overrideRegionNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var member in members)
        {
            if (member.IsImplicitlyDeclared
                || member is IMethodSymbol { MethodKind: not MethodKind.Ordinary })
            {
                continue;
            }

            overrideRegionNames.UnionWith(GetOverrideRegionNames(member));
        }

        return overrideRegionNames;
    }

    /// <summary>
    /// Gets the type name that introduced the original method in the override chain
    /// </summary>
    /// <param name="methodSymbol">Method symbol</param>
    /// <returns>Containing type name of the first declaration in the chain</returns>
    internal static string GetOriginalDeclaringTypeName(IMethodSymbol methodSymbol)
    {
        while (methodSymbol.OverriddenMethod != null)
        {
            methodSymbol = methodSymbol.OverriddenMethod;
        }

        return methodSymbol.ContainingType.Name;
    }

    /// <summary>
    /// Gets the type name that introduced the original property or indexer in the override chain
    /// </summary>
    /// <param name="propertySymbol">Property symbol</param>
    /// <returns>Containing type name of the first declaration in the chain</returns>
    internal static string GetOriginalDeclaringTypeName(IPropertySymbol propertySymbol)
    {
        while (propertySymbol.OverriddenProperty != null)
        {
            propertySymbol = propertySymbol.OverriddenProperty;
        }

        return propertySymbol.ContainingType.Name;
    }

    /// <summary>
    /// Gets the type name that introduced the original event in the override chain
    /// </summary>
    /// <param name="eventSymbol">Event symbol</param>
    /// <returns>Containing type name of the first declaration in the chain</returns>
    internal static string GetOriginalDeclaringTypeName(IEventSymbol eventSymbol)
    {
        while (eventSymbol.OverriddenEvent != null)
        {
            eventSymbol = eventSymbol.OverriddenEvent;
        }

        return eventSymbol.ContainingType.Name;
    }

    #endregion // Methods
}
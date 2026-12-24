using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Shared helpers for target-based attribute formatting
/// </summary>
internal static class AttributeTargetFormattingShared
{
    #region Methods

    /// <summary>
    /// Resolves the expected placement mode for an attribute list based on its layout target
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>Expected placement mode</returns>
    internal static TargetAttributePlacementMode ResolvePlacementMode(AttributeListSyntax attributeList)
    {
        return UsesParameterLayout(attributeList)
                   ? TargetAttributePlacementMode.SingleLine
                   : TargetAttributePlacementMode.SeparateLine;
    }

    /// <summary>
    /// Resolves the expected list-shape mode for an attribute list based on its layout target
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>Expected list-shape mode</returns>
    internal static TargetAttributeListShapeMode ResolveListShapeMode(AttributeListSyntax attributeList)
    {
        return UsesParameterLayout(attributeList)
                   ? TargetAttributeListShapeMode.MergedList
                   : TargetAttributeListShapeMode.SplitLists;
    }

    /// <summary>
    /// Determines whether an attribute list follows the parameter layout: it stays on its owner's line and keeps its
    /// attributes in one list. That applies to every list whose layout target is a parameter or a type parameter, to a
    /// list on a parameter or type parameter whose specifier is not recognized at all, because a parameter or
    /// type-parameter list has no valid layout for an attribute list on a line of its own, and to every one of a
    /// lambda's own lists, whatever its specifier, because a lambda is an expression and its lists stay on its line
    /// (FMT-BREAK-027, FMT-STRUCT-029). The node a list is attached to decides, not its specifier: a <c>param:</c> or
    /// <c>typevar:</c> list on any other owner resolves to that owner's target and follows the declaration layout like
    /// every other list of that owner
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the list follows the parameter layout; otherwise, <see langword="false"/></returns>
    private static bool UsesParameterLayout(AttributeListSyntax attributeList)
    {
        if (AttributeTargetUtilities.IsLambdaAttributeList(attributeList))
        {
            return true;
        }

        return AttributeTargetUtilities.TryResolveLayoutTarget(attributeList, out var target)
                   ? target is AttributeTargets.Parameter or AttributeTargets.GenericParameter
                   : attributeList.Parent is ParameterSyntax or TypeParameterSyntax;
    }

    #endregion // Methods
}
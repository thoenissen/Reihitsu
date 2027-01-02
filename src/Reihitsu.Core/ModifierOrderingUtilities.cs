using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Core;

/// <summary>
/// Helper methods for modifier ordering analyzers and code fixes
/// </summary>
public static class ModifierOrderingUtilities
{
    #region Constants

    /// <summary>
    /// Text of the preview <c>safe</c> modifier, whose syntax kind Roslyn marks as experimental
    /// </summary>
    private const string SafeModifierText = "safe";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Syntax kinds of the declarations whose modifier lists the modifier ordering rules check (SHARED-MODORDER-001):
    /// every type and member declaration that carries modifiers, local functions, and accessors. The analyzers register
    /// exactly these kinds, and the fix finds its target among them, so an accessor's modifiers are judged and fixed
    /// apart from the property or indexer that holds the accessor
    /// </summary>
    public static readonly ImmutableArray<SyntaxKind> CheckedDeclarationKinds = [
                                                                                    SyntaxKind.ClassDeclaration,
                                                                                    SyntaxKind.StructDeclaration,
                                                                                    SyntaxKind.InterfaceDeclaration,
                                                                                    SyntaxKind.RecordDeclaration,
                                                                                    SyntaxKind.RecordStructDeclaration,
                                                                                    SyntaxKind.UnionDeclaration,
                                                                                    SyntaxKind.EnumDeclaration,
                                                                                    SyntaxKind.DelegateDeclaration,
                                                                                    SyntaxKind.FieldDeclaration,
                                                                                    SyntaxKind.ConstructorDeclaration,
                                                                                    SyntaxKind.DestructorDeclaration,
                                                                                    SyntaxKind.PropertyDeclaration,
                                                                                    SyntaxKind.EventDeclaration,
                                                                                    SyntaxKind.EventFieldDeclaration,
                                                                                    SyntaxKind.MethodDeclaration,
                                                                                    SyntaxKind.IndexerDeclaration,
                                                                                    SyntaxKind.OperatorDeclaration,
                                                                                    SyntaxKind.ConversionOperatorDeclaration,
                                                                                    SyntaxKind.LocalFunctionStatement,
                                                                                    SyntaxKind.GetAccessorDeclaration,
                                                                                    SyntaxKind.SetAccessorDeclaration,
                                                                                    SyntaxKind.InitAccessorDeclaration,
                                                                                    SyntaxKind.AddAccessorDeclaration,
                                                                                    SyntaxKind.RemoveAccessorDeclaration
                                                                                ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Checks whether the node is a declaration whose modifier list the modifier ordering rules check
    /// (<see cref="CheckedDeclarationKinds"/>)
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the rules check the node's modifiers</returns>
    public static bool IsCheckedDeclaration(SyntaxNode node)
    {
        return CheckedDeclarationKinds.Contains(node.Kind());
    }

    /// <summary>
    /// Finds the checked declaration whose modifier a modifier ordering diagnostic reports: the nearest declaration
    /// around the reported token whose kind is one of <see cref="CheckedDeclarationKinds"/>. A modifier of an accessor
    /// or a local function resolves to the accessor or the local function, not to the declaration that holds it
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if a declaration was found</returns>
    public static bool TryGetCheckedDeclaration(SyntaxNode root, Diagnostic diagnostic, out SyntaxNode declaration)
    {
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

        declaration = diagnosticNode?.AncestorsAndSelf()
                                    .FirstOrDefault(IsCheckedDeclaration);

        return declaration != null;
    }

    /// <summary>
    /// Tries to find the token that violates RH7105
    /// </summary>
    /// <param name="modifiers">Modifiers</param>
    /// <param name="diagnosticToken">Diagnostic token</param>
    /// <returns><see langword="true"/> if the modifier order is invalid</returns>
    public static bool TryGetRh7105Violation(SyntaxTokenList modifiers, out SyntaxToken diagnosticToken)
    {
        diagnosticToken = default;

        if (modifiers.Count < 2)
        {
            return false;
        }

        var orderedModifiers = OrderModifiersForRh7105(modifiers);

        for (var modifierIndex = 0; modifierIndex < modifiers.Count; modifierIndex++)
        {
            if (modifiers[modifierIndex].RawKind != orderedModifiers[modifierIndex].RawKind)
            {
                diagnosticToken = modifiers[modifierIndex];

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Orders modifiers according to RH7105
    /// </summary>
    /// <param name="modifiers">Modifiers</param>
    /// <returns>The ordered modifiers</returns>
    public static SyntaxTokenList OrderModifiersForRh7105(SyntaxTokenList modifiers)
    {
        return SyntaxFactory.TokenList(modifiers.Select((modifier, modifierIndex) => new
                                                                                     {
                                                                                         Modifier = modifier,
                                                                                         ModifierIndex = modifierIndex,
                                                                                     })
                                                .OrderBy(obj => GetRh7105Rank(obj.Modifier))
                                                .ThenBy(obj => obj.ModifierIndex)
                                                .Select(obj => obj.Modifier));
    }

    /// <summary>
    /// Writes a declaration's modifiers in a new order (SHARED-MODORDER-002). The trivia in front of the first written
    /// modifier stays in front of the new first modifier, and each modifier is followed by a single space, so the
    /// modifiers stand on one line. A comment, a directive, or code that a directive excludes between two modifiers
    /// keeps its place between the modifiers written in front of it and those written behind it, and one between the
    /// last modifier and the token behind them keeps its place in front of that token; a modifier that the new order
    /// adds at such a place is written behind it. The modifiers cannot be written so when the new order
    /// puts a modifier written in front of such trivia behind one written behind it, because the trivia would have
    /// to move next to another keyword
    /// </summary>
    /// <param name="modifiers">Modifiers as written</param>
    /// <param name="nextToken">Token behind the modifiers</param>
    /// <param name="orderedModifiers">
    /// The modifiers in the new order: every written modifier, matched to the written one of its kind in the order
    /// they were written, and every modifier the new order adds
    /// </param>
    /// <param name="rewrittenModifiers">The rewritten modifiers</param>
    /// <param name="nextTokenLeadingTrivia">The leading trivia of the token behind the modifiers</param>
    /// <returns><see langword="true"/> if the modifiers could be written in the new order</returns>
    public static bool TryWriteModifiersInOrder(SyntaxTokenList modifiers,
                                                SyntaxToken nextToken,
                                                SyntaxTokenList orderedModifiers,
                                                out SyntaxTokenList rewrittenModifiers,
                                                out SyntaxTriviaList nextTokenLeadingTrivia)
    {
        rewrittenModifiers = default;
        nextTokenLeadingTrivia = nextToken.LeadingTrivia;

        if (TryGetWrittenIndices(modifiers, orderedModifiers, out var writtenIndices) == false)
        {
            return false;
        }

        if (TryGetGapBehindModifier(modifiers, nextToken, orderedModifiers, writtenIndices, out var gapBehindModifier) == false)
        {
            return false;
        }

        var rewrittenTokens = new List<SyntaxToken>(orderedModifiers.Count);
        var leadingTrivia = modifiers.Count > 0
                                ? modifiers[0].LeadingTrivia
                                : nextToken.LeadingTrivia;

        if (modifiers.Count == 0 && orderedModifiers.Count > 0)
        {
            nextTokenLeadingTrivia = default;
        }

        for (var orderedIndex = 0; orderedIndex < orderedModifiers.Count; orderedIndex++)
        {
            var trailingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Space);
            var nextLeadingTrivia = default(SyntaxTriviaList);

            if (gapBehindModifier[orderedIndex] is { } gapIndex)
            {
                trailingTrivia = modifiers[gapIndex - 1].TrailingTrivia;

                if (orderedIndex + 1 < orderedModifiers.Count)
                {
                    nextLeadingTrivia = GetLeadingTriviaBehindGap(modifiers, nextToken, gapIndex);

                    if (gapIndex == modifiers.Count)
                    {
                        nextTokenLeadingTrivia = default;
                    }
                }
            }

            rewrittenTokens.Add(orderedModifiers[orderedIndex].WithLeadingTrivia(leadingTrivia)
                                                              .WithTrailingTrivia(trailingTrivia));

            leadingTrivia = nextLeadingTrivia;
        }

        rewrittenModifiers = SyntaxFactory.TokenList(rewrittenTokens);

        return true;
    }

    /// <summary>
    /// Tries to find the token that violates RH7106
    /// </summary>
    /// <param name="modifiers">Modifiers</param>
    /// <param name="diagnosticToken">Diagnostic token</param>
    /// <returns><see langword="true"/> if the compound accessibility order is invalid</returns>
    public static bool TryGetRh7106Violation(SyntaxTokenList modifiers, out SyntaxToken diagnosticToken)
    {
        diagnosticToken = default;

        var protectedTokenIndex = GetModifierIndex(modifiers, SyntaxKind.ProtectedKeyword);
        var internalTokenIndex = GetModifierIndex(modifiers, SyntaxKind.InternalKeyword);
        var privateTokenIndex = GetModifierIndex(modifiers, SyntaxKind.PrivateKeyword);

        if (internalTokenIndex >= 0
            && protectedTokenIndex >= 0
            && internalTokenIndex < protectedTokenIndex)
        {
            diagnosticToken = modifiers[protectedTokenIndex];

            return true;
        }

        if (privateTokenIndex >= 0
            && protectedTokenIndex >= 0
            && protectedTokenIndex < privateTokenIndex)
        {
            diagnosticToken = modifiers[privateTokenIndex];

            return true;
        }

        return false;
    }

    /// <summary>
    /// Reorders only the compound accessibility pair for RH7106
    /// </summary>
    /// <param name="modifiers">Modifiers</param>
    /// <returns>The updated modifiers</returns>
    public static SyntaxTokenList OrderModifiersForRh7106(SyntaxTokenList modifiers)
    {
        var updatedModifiers = modifiers.ToList();
        var protectedTokenIndex = GetModifierIndex(modifiers, SyntaxKind.ProtectedKeyword);
        var internalTokenIndex = GetModifierIndex(modifiers, SyntaxKind.InternalKeyword);
        var privateTokenIndex = GetModifierIndex(modifiers, SyntaxKind.PrivateKeyword);

        if (internalTokenIndex >= 0
            && protectedTokenIndex >= 0
            && internalTokenIndex < protectedTokenIndex)
        {
            (updatedModifiers[internalTokenIndex], updatedModifiers[protectedTokenIndex]) = (updatedModifiers[protectedTokenIndex], updatedModifiers[internalTokenIndex]);
        }
        else if (privateTokenIndex >= 0
                 && protectedTokenIndex >= 0
                 && protectedTokenIndex < privateTokenIndex)
        {
            (updatedModifiers[protectedTokenIndex], updatedModifiers[privateTokenIndex]) = (updatedModifiers[privateTokenIndex], updatedModifiers[protectedTokenIndex]);
        }

        return SyntaxFactory.TokenList(updatedModifiers);
    }

    /// <summary>
    /// Gets the ranking used by RH7105
    /// </summary>
    /// <param name="modifier">Modifier token</param>
    /// <returns>The ordering rank</returns>
    /// <remarks>
    /// The two highest ranks are dictated by the C# grammar rather than by style: <see langword="ref"/> has to
    /// follow every other modifier and <see langword="partial"/> has to be last, so a ref struct reads
    /// <c>public readonly ref partial struct</c>.
    /// <para>
    /// <c>closed</c> shares the rank of <see langword="sealed"/>, which it replaces on a type, and the preview
    /// <c>safe</c> shares the rank of <see langword="unsafe"/>, its alternative; C# allows neither pair on one
    /// declaration, so a shared rank never has to order them. <c>safe</c> is recognized by its text, because
    /// Roslyn marks its syntax kind as experimental
    /// </para>
    /// <para>
    /// The default rank sorts behind <see langword="ref"/> and <see langword="partial"/>, which is correct for the
    /// two unranked modifiers that reach this switch: <see langword="const"/> and <see langword="fixed"/> also
    /// have to come last on the declarations that allow them (<c>public const int Value = 1</c>,
    /// <c>public unsafe fixed int Buffer[4]</c>), and neither can combine with <see langword="ref"/> or
    /// <see langword="partial"/>. A modifier that must precede any ranked one, on the other hand, would be
    /// reordered into a declaration that no longer compiles, so new modifiers have to be checked against the
    /// grammar and given an explicit rank where the default does not hold
    /// </para>
    /// </remarks>
    private static int GetRh7105Rank(SyntaxToken modifier)
    {
        return modifier.Kind() switch
               {
                   SyntaxKind.FileKeyword => 0,
                   SyntaxKind.PublicKeyword => 0,
                   SyntaxKind.PrivateKeyword => 0,
                   SyntaxKind.ProtectedKeyword => 0,
                   SyntaxKind.InternalKeyword => 0,
                   SyntaxKind.StaticKeyword => 1,
                   SyntaxKind.AbstractKeyword => 2,
                   SyntaxKind.VirtualKeyword => 3,
                   SyntaxKind.SealedKeyword => 4,
                   SyntaxKind.ClosedKeyword => 4,
                   SyntaxKind.OverrideKeyword => 5,
                   SyntaxKind.NewKeyword => 6,
                   SyntaxKind.ReadOnlyKeyword => 7,
                   SyntaxKind.VolatileKeyword => 8,
                   SyntaxKind.AsyncKeyword => 9,
                   SyntaxKind.ExternKeyword => 10,
                   SyntaxKind.UnsafeKeyword => 11,
                   SyntaxKind.RequiredKeyword => 12,
                   SyntaxKind.RefKeyword => 13,
                   SyntaxKind.PartialKeyword => 14,
                   _ when modifier.Text == SafeModifierText => 11,
                   _ => 100,
               };
    }

    /// <summary>
    /// Gets the index of the given modifier
    /// </summary>
    /// <param name="modifiers">Modifiers</param>
    /// <param name="syntaxKind">Modifier kind</param>
    /// <returns>The index, or -1 if not present</returns>
    private static int GetModifierIndex(SyntaxTokenList modifiers, SyntaxKind syntaxKind)
    {
        for (var modifierIndex = 0; modifierIndex < modifiers.Count; modifierIndex++)
        {
            if (modifiers[modifierIndex].IsKind(syntaxKind))
            {
                return modifierIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds, for every modifier of the new order, the gap whose trivia is written behind it: gap g lies between the
    /// written modifiers g - 1 and g, and the last gap between the last modifier and the token behind them. Only a gap
    /// that holds a comment or a directive is written behind a modifier, behind the last modifier written in front of it
    /// </summary>
    /// <param name="modifiers">Modifiers as written</param>
    /// <param name="nextToken">Token behind the modifiers</param>
    /// <param name="orderedModifiers">The modifiers in the new order</param>
    /// <param name="writtenIndices">The written index of every modifier of the new order, or a negative value for one the new order adds</param>
    /// <param name="gapBehindModifier">The gap written behind each modifier of the new order, or <see langword="null"/> for none</param>
    /// <returns><see langword="false"/> if a gap that holds a comment or a directive would have to move across a modifier</returns>
    private static bool TryGetGapBehindModifier(SyntaxTokenList modifiers,
                                                SyntaxToken nextToken,
                                                SyntaxTokenList orderedModifiers,
                                                int[] writtenIndices,
                                                out int?[] gapBehindModifier)
    {
        gapBehindModifier = new int?[orderedModifiers.Count];

        for (var gapIndex = 1; gapIndex <= modifiers.Count; gapIndex++)
        {
            if (HoldsCommentOrDirective(modifiers[gapIndex - 1].TrailingTrivia) == false
                && HoldsCommentOrDirective(GetLeadingTriviaBehindGap(modifiers, nextToken, gapIndex)) == false)
            {
                continue;
            }

            var lastIndexInFront = -1;
            var firstIndexBehind = orderedModifiers.Count;

            for (var orderedIndex = 0; orderedIndex < orderedModifiers.Count; orderedIndex++)
            {
                if (writtenIndices[orderedIndex] < 0)
                {
                    continue;
                }

                if (writtenIndices[orderedIndex] < gapIndex)
                {
                    lastIndexInFront = orderedIndex;
                }
                else if (orderedIndex < firstIndexBehind)
                {
                    firstIndexBehind = orderedIndex;
                }
            }

            if (firstIndexBehind < lastIndexInFront)
            {
                return false;
            }

            gapBehindModifier[lastIndexInFront] = gapIndex;
        }

        return true;
    }

    /// <summary>
    /// Matches every modifier of the new order to the written modifier of its kind, in the order they were written
    /// </summary>
    /// <param name="modifiers">Modifiers as written</param>
    /// <param name="orderedModifiers">Modifiers in the new order</param>
    /// <param name="writtenIndices">
    /// The index of the written modifier for each modifier of the new order, -1 for a modifier the new order adds
    /// </param>
    /// <returns><see langword="true"/> if the new order holds every written modifier</returns>
    private static bool TryGetWrittenIndices(SyntaxTokenList modifiers, SyntaxTokenList orderedModifiers, out int[] writtenIndices)
    {
        writtenIndices = new int[orderedModifiers.Count];

        var isMatched = new bool[modifiers.Count];

        for (var orderedIndex = 0; orderedIndex < orderedModifiers.Count; orderedIndex++)
        {
            writtenIndices[orderedIndex] = -1;

            for (var writtenIndex = 0; writtenIndex < modifiers.Count; writtenIndex++)
            {
                if (isMatched[writtenIndex] == false
                    && modifiers[writtenIndex].RawKind == orderedModifiers[orderedIndex].RawKind)
                {
                    isMatched[writtenIndex] = true;
                    writtenIndices[orderedIndex] = writtenIndex;

                    break;
                }
            }
        }

        return Array.TrueForAll(isMatched, obj => obj);
    }

    /// <summary>
    /// Gets the leading trivia of the token behind a gap between the written modifiers: the written modifier behind
    /// it, or the token behind the modifiers for the last gap
    /// </summary>
    /// <param name="modifiers">Modifiers as written</param>
    /// <param name="nextToken">Token behind the modifiers</param>
    /// <param name="gapIndex">Index of the gap, which lies in front of the written modifier of that index</param>
    /// <returns>The leading trivia</returns>
    private static SyntaxTriviaList GetLeadingTriviaBehindGap(SyntaxTokenList modifiers, SyntaxToken nextToken, int gapIndex)
    {
        return gapIndex < modifiers.Count
                   ? modifiers[gapIndex].LeadingTrivia
                   : nextToken.LeadingTrivia;
    }

    /// <summary>
    /// Determines whether the trivia holds a comment, a directive, or code that a directive excludes
    /// </summary>
    /// <param name="triviaList">Trivia</param>
    /// <returns><see langword="true"/> if the trivia holds a comment, a directive, or excluded code</returns>
    private static bool HoldsCommentOrDirective(SyntaxTriviaList triviaList)
    {
        return triviaList.Any(trivia => SyntaxNodeUtilities.IsCommentOrDirective(trivia)
                                        || trivia.IsKind(SyntaxKind.DisabledTextTrivia));
    }

    #endregion // Methods
}
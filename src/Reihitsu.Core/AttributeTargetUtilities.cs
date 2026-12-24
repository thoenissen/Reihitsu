using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core.Enumerations;

namespace Reihitsu.Core;

/// <summary>
/// Shared helpers for attribute-target analysis and rewrites
/// </summary>
public static class AttributeTargetUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether the attribute list is attached to an accessor of a single-line property, judged without its
    /// attribute lists and without what follows its accessor list, such as an initializer
    /// (<see cref="SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists"/>). Accessor attributes on a single-line
    /// property stay on the same line, whereas all other accessor attributes follow the rule's default placement
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> if the attribute list belongs to a single-line property accessor; otherwise, <see langword="false"/></returns>
    public static bool IsAttributeListOnSingleLinePropertyAccessor(AttributeListSyntax attributeList)
    {
        return attributeList.Parent is AccessorDeclarationSyntax accessorDeclaration
               && accessorDeclaration.Parent?.Parent is BasePropertyDeclarationSyntax basePropertyDeclaration
               && SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(basePropertyDeclaration);
    }

    /// <summary>
    /// Determines whether the attribute list is attached to an accessor that the formatter keeps on a single-line
    /// property's line. That holds only when the property is single-line, no accessor has a body or an expression
    /// body, and the accessor list itself contains no comment or directive — otherwise the formatter expands the
    /// accessor list and lays out the attribute lists by their target's default policy. The accessor-list test is the one
    /// the formatter applies (<see cref="SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective"/>),
    /// so trivia outside the accessor list, such as a comment after its closing brace, does not count
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> if the formatter keeps the attribute list inline on its property's line; otherwise, <see langword="false"/></returns>
    public static bool IsAttributeListOnInlineAutoPropertyAccessor(AttributeListSyntax attributeList)
    {
        return IsAttributeListOnSingleLinePropertyAccessor(attributeList)
               && attributeList.Parent?.Parent is AccessorListSyntax accessorList
               && SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(accessorList);
    }

    /// <summary>
    /// Determines whether an attribute list belongs to a lambda itself, in front of its parameter list: an attribute list
    /// whose parent is the lambda expression, whatever its specifier. Such a list is part of an expression, not of a
    /// declaration: the formatter keeps it on the lambda's line and merges its lists of one target (FMT-BREAK-027,
    /// FMT-STRUCT-029), and no attribute-target rule checks it (SHARED-ATTR-027). The lists of the lambda's parameters
    /// and of a local function inside it have another parent and are not such lists
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> if the list is one of a lambda's own attribute lists; otherwise, <see langword="false"/></returns>
    public static bool IsLambdaAttributeList(AttributeListSyntax attributeList)
    {
        return attributeList.Parent is LambdaExpressionSyntax;
    }

    /// <summary>
    /// Gets attribute lists attached to an owner node
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <returns>Attribute lists</returns>
    public static IReadOnlyList<AttributeListSyntax> GetAttributeLists(SyntaxNode owner)
    {
        return owner switch
               {
                   CompilationUnitSyntax compilationUnit => compilationUnit.AttributeLists,
                   MemberDeclarationSyntax memberDeclaration => memberDeclaration.AttributeLists,
                   AccessorDeclarationSyntax accessorDeclaration => accessorDeclaration.AttributeLists,
                   LocalFunctionStatementSyntax localFunctionStatement => localFunctionStatement.AttributeLists,
                   LambdaExpressionSyntax lambdaExpression => lambdaExpression.AttributeLists,
                   ParameterSyntax parameter => parameter.AttributeLists,
                   TypeParameterSyntax typeParameter => typeParameter.AttributeLists,
                   _ => []
               };
    }

    /// <summary>
    /// Replaces attribute lists on an owner node
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <param name="attributeLists">Replacement attribute lists</param>
    /// <returns>Updated owner node</returns>
    public static SyntaxNode WithAttributeLists(SyntaxNode owner, SyntaxList<AttributeListSyntax> attributeLists)
    {
        return owner switch
               {
                   CompilationUnitSyntax compilationUnit => compilationUnit.WithAttributeLists(attributeLists),
                   MemberDeclarationSyntax memberDeclaration => memberDeclaration.WithAttributeLists(attributeLists),
                   AccessorDeclarationSyntax accessorDeclaration => accessorDeclaration.WithAttributeLists(attributeLists),
                   LocalFunctionStatementSyntax localFunctionStatement => localFunctionStatement.WithAttributeLists(attributeLists),
                   LambdaExpressionSyntax lambdaExpression => lambdaExpression.WithAttributeLists(attributeLists),
                   ParameterSyntax parameter => parameter.WithAttributeLists(attributeLists),
                   TypeParameterSyntax typeParameter => typeParameter.WithAttributeLists(attributeLists),
                   _ => owner
               };
    }

    /// <summary>
    /// Tries to resolve an attribute target from an attribute list
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="target">Resolved target</param>
    /// <returns><see langword="true"/> when a supported target was resolved</returns>
    public static bool TryResolveTarget(AttributeListSyntax attributeList, out AttributeTargets target)
    {
        var explicitTarget = attributeList.Target?.Identifier.ValueText;

        if (string.IsNullOrWhiteSpace(explicitTarget)
            || explicitTarget == "type")
        {
            return TryResolveImplicitTarget(attributeList.Parent, out target);
        }

        AttributeTargets? resolvedTarget = explicitTarget switch
                                           {
                                               "assembly" => AttributeTargets.Assembly,
                                               "module" => AttributeTargets.Module,
                                               "field" => AttributeTargets.Field,
                                               "event" => AttributeTargets.Event,
                                               "method" => AttributeTargets.Method,
                                               "param" => AttributeTargets.Parameter,
                                               "property" => AttributeTargets.Property,
                                               "return" => AttributeTargets.ReturnValue,
                                               "typevar" => AttributeTargets.GenericParameter,
                                               _ => null
                                           };

        target = resolvedTarget.GetValueOrDefault();

        return resolvedTarget != null;
    }

    /// <summary>
    /// Tries to resolve the target whose layout rules govern an attribute list. A list attached to a parameter or a
    /// type parameter sits inside a parameter or type-parameter list, where the declaration-level layout its explicit
    /// specifier names (for example <c>property:</c> on a positional record parameter) has no valid form, so such a
    /// list follows its owner's layout rules instead: <see cref="AttributeTargets.Parameter"/> for a parameter and
    /// <see cref="AttributeTargets.GenericParameter"/> for a type parameter. A <c>param:</c> specifier on a parameter and a
    /// <c>typevar:</c> specifier on a type parameter name that owner's own target (SHARED-ATTR-003), and a crossed specifier
    /// (<c>typevar:</c> on a parameter, <c>param:</c> on a type parameter) keeps the target it names (SHARED-ATTR-028). A <c>param:</c> or <c>typevar:</c> list attached
    /// to any other node resolves to no layout target: it is laid out like every other list of its owner, and no
    /// attribute-target rule checks it (FMT-BREAK-027, SHARED-ATTR-028). Every other list keeps the target
    /// <see cref="TryResolveTarget"/> resolves
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="target">Resolved layout target</param>
    /// <returns><see langword="true"/> when a supported layout target was resolved</returns>
    public static bool TryResolveLayoutTarget(AttributeListSyntax attributeList, out AttributeTargets target)
    {
        if (TryResolveTarget(attributeList, out target) == false)
        {
            return false;
        }

        if (target is AttributeTargets.Parameter or AttributeTargets.GenericParameter)
        {
            return attributeList.Parent is ParameterSyntax or TypeParameterSyntax;
        }

        target = attributeList.Parent switch
                 {
                     ParameterSyntax => AttributeTargets.Parameter,
                     TypeParameterSyntax => AttributeTargets.GenericParameter,
                     _ => target
                 };

        return true;
    }

    /// <summary>
    /// Determines whether two attribute lists resolve to the same attribute target. Only such lists may be merged
    /// into one list, because the merged list keeps the first list's specifier and would otherwise silently apply
    /// the other list's attributes to a different target. A <c>type:</c> list on an owner that is not a type
    /// declaration never qualifies: the compiler ignores it there, so merging it with any other list would change
    /// which attributes apply
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="otherAttributeList">Other attribute list</param>
    /// <returns><see langword="true"/> when both lists resolve to the same supported target</returns>
    public static bool HaveSameTarget(AttributeListSyntax attributeList, AttributeListSyntax otherAttributeList)
    {
        return IsIgnoredTypeTarget(attributeList) == false
               && IsIgnoredTypeTarget(otherAttributeList) == false
               && TryResolveTarget(attributeList, out var target)
               && TryResolveTarget(otherAttributeList, out var otherTarget)
               && target == otherTarget;
    }

    /// <summary>
    /// Determines whether a group of attribute lists on one owner can be merged without touching user-authored trivia.
    /// A comment or directive inside the group would be dropped or moved by the merge, and so would a comment that
    /// leads the token following a member: that token only starts its own line because the member ended the line
    /// before it, so removing the member would pull the comment up onto the merged list's line
    /// </summary>
    /// <param name="group">The owner's attribute lists to merge, in document order</param>
    /// <returns><see langword="true"/> when the group has more than one member and can be merged safely</returns>
    public static bool CanMergeAttributeListGroup(IReadOnlyList<AttributeListSyntax> group)
    {
        return group.Count > 1
               && SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(group) == false
               && Array.Exists(GetGapTokens(group), token => token.LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia)) == false;
    }

    /// <summary>
    /// Merges a group of attribute lists on an owner into the group's first list, writing the separators the code fixes
    /// write (<see cref="AttributeListMergeSeparators.Spaced"/>)
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <param name="group">The owner's attribute lists to merge, in document order</param>
    /// <returns>Updated owner node</returns>
    public static SyntaxNode MergeAttributeListGroup(SyntaxNode owner, IReadOnlyList<AttributeListSyntax> group)
    {
        return MergeAttributeListGroup(owner, group, AttributeListMergeSeparators.Spaced);
    }

    /// <summary>
    /// Merges a group of attribute lists on an owner into the group's first list. The first list keeps its
    /// specifier and leading trivia, the attributes of every later member are appended to it, and the later members
    /// are removed together with their trivia. Removing a member that ended its line, or joining the first list with
    /// what follows it, would otherwise leave the old line indentation of the next token behind as a run of spaces
    /// on the merged line, and a blank line in front of that token would leave the merged line ending in the space
    /// before it. So the token's leading whitespace and line breaks are dropped whenever the token no longer starts a
    /// line. The same holds for the merged list's closing bracket, which no longer starts a line once the attributes in
    /// front of it lose their trivia. With <see cref="AttributeListMergeSeparators.Spaced"/> and
    /// <see cref="AttributeListMergeSeparators.SpacedBehindList"/>, one space follows the merged list, and a single space
    /// is added after the token before a joined token when that token would otherwise touch it; the merged list's
    /// attributes are separated by commas with elastic trivia with <see cref="AttributeListMergeSeparators.Spaced"/>, and
    /// by commas without any trivia otherwise. With <see cref="AttributeListMergeSeparators.None"/>, the merge writes no
    /// whitespace and no elastic trivia. A line break directly behind the first member's opening bracket
    /// stays there, with that bracket. Otherwise, when the author wrote a line break anywhere between the first member's
    /// opening bracket and the token behind the last member — inside the first member included, whose attributes and
    /// commas the merge rebuilds — and the merge leaves none between the merged list and that token, the first such line
    /// break is carried over behind the merged list. The caller is responsible for choosing a group whose
    /// members share one target and that <see cref="CanMergeAttributeListGroup"/> accepts
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <param name="group">The owner's attribute lists to merge, in document order</param>
    /// <param name="separators">The separators the merge writes</param>
    /// <returns>Updated owner node</returns>
    public static SyntaxNode MergeAttributeListGroup(SyntaxNode owner,
                                                     IReadOnlyList<AttributeListSyntax> group,
                                                     AttributeListMergeSeparators separators)
    {
        var lists = GetAttributeLists(owner);
        var groupIndices = group.Select(list => IndexOf(lists, list)).ToArray();
        var annotation = new SyntaxAnnotation();
        var tokenAfterGroupAnnotation = new SyntaxAnnotation();
        var tokenAfterGroup = SyntaxTokenNavigationUtilities.GetNextToken(group[group.Count - 1].CloseBracketToken);
        var writtenLineBreak = separators == AttributeListMergeSeparators.None
                               && group[0].OpenBracketToken.TrailingTrivia.Any(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)) == false
                                   ? FindLineBreak(owner, group[0].OpenBracketToken, tokenAfterGroup)
                                   : default;

        owner = owner.ReplaceTokens(GetGapTokens(group),
                                    (original, rewritten) =>
                                    {
                                        rewritten = rewritten.WithAdditionalAnnotations(annotation);

                                        return original == tokenAfterGroup
                                                   ? rewritten.WithAdditionalAnnotations(tokenAfterGroupAnnotation)
                                                   : rewritten;
                                    });
        lists = GetAttributeLists(owner);

        var firstList = lists[groupIndices[0]];
        var spacesBehindList = separators != AttributeListMergeSeparators.None;
        var mergedList = BuildMergedList(lists, groupIndices, firstList, separators);
        var updatedLists = lists.Where((_, index) => index == groupIndices[0] || groupIndices.Contains(index) == false)
                                .Select(list => ReferenceEquals(list, firstList) ? mergedList : list);

        owner = WithAttributeLists(owner, SyntaxFactory.List(updatedLists));

        // Deliberately an allowlist: any other leading trivia kind, such as skipped tokens, keeps the token in place
        var joinedTokens = owner.GetAnnotatedTokens(annotation)
                                .Where(token => StartsLine(token) == false
                                                && token.LeadingTrivia.All(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                                                                                     || trivia.IsKind(SyntaxKind.EndOfLineTrivia)))
                                .ToArray();
        var unseparatedTokens = spacesBehindList
                                    ? joinedTokens.Select(SyntaxTokenNavigationUtilities.GetPreviousToken)
                                                  .Where(token => token.TrailingTrivia.Count == 0)
                                                  .ToArray()
                                    : [];

        owner = owner.ReplaceTokens(joinedTokens.Concat(unseparatedTokens),
                                    (original, rewritten) =>
                                    {
                                        if (joinedTokens.Contains(original))
                                        {
                                            rewritten = rewritten.WithLeadingTrivia(SyntaxFactory.TriviaList());
                                        }

                                        return unseparatedTokens.Contains(original)
                                                   ? rewritten.WithTrailingTrivia(SyntaxFactory.Space)
                                                   : rewritten;
                                    });

        if (writtenLineBreak.IsKind(SyntaxKind.EndOfLineTrivia))
        {
            owner = KeepLineBreakBehindMergedList(owner, groupIndices[0], tokenAfterGroupAnnotation, writtenLineBreak);
        }

        owner = owner.ReplaceTokens(owner.GetAnnotatedTokens(tokenAfterGroupAnnotation),
                                    (_, rewritten) => rewritten.WithoutAnnotations(tokenAfterGroupAnnotation));

        return owner.ReplaceTokens(owner.GetAnnotatedTokens(annotation), (_, rewritten) => rewritten.WithoutAnnotations(annotation));
    }

    /// <summary>
    /// Creates the single-attribute lists that replace a multi-attribute list, one per attribute in their order. This is the
    /// one construction of what a list created by a split holds; which lists are split is the caller's decision. The first
    /// created list keeps the original opening bracket with its leading trivia, the last one the original closing bracket
    /// with its trailing trivia, and every list keeps the original specifier as written from its target name through the
    /// trivia behind its colon. The trivia behind the original opening bracket and everything between two attributes — the
    /// comma and the whitespace, line breaks, and blank lines in front of it and behind it — belong to no created list.
    /// The brackets the split creates carry only the separator: its trivia up to and including its first line break, or all
    /// of it when it holds none, stand behind each created closing bracket but the last, and the rest in front of each
    /// created opening bracket but the first. With <paramref name="keepsTriviaAroundTheAttributes"/>, the first attribute keeps its leading trivia
    /// behind a specifier, the last attribute its trailing trivia, and the last closing bracket its leading trivia, so a
    /// later phase that places the lists sees them; otherwise each created list holds nothing between its brackets but the
    /// specifier and the attribute from its first token through its last
    /// </summary>
    /// <param name="attributeList">The multi-attribute list to split</param>
    /// <param name="separator">The trivia between two created lists</param>
    /// <param name="keepsTriviaAroundTheAttributes">Whether the trivia in front of the first and behind the last attribute stays inside the created lists</param>
    /// <returns>The created attribute lists, in the order of their attributes</returns>
    public static IReadOnlyList<AttributeListSyntax> CreateSplitAttributeLists(AttributeListSyntax attributeList,
                                                                               SyntaxTriviaList separator,
                                                                               bool keepsTriviaAroundTheAttributes)
    {
        var lastIndex = attributeList.Attributes.Count - 1;
        var target = attributeList.Target?.WithLeadingTrivia(SyntaxFactory.TriviaList());
        var lineBreakIndex = separator.IndexOf(SyntaxKind.EndOfLineTrivia);
        var trailingTriviaCount = lineBreakIndex < 0 ? separator.Count : lineBreakIndex + 1;
        var triviaBehindCreatedCloseBracket = SyntaxFactory.TriviaList(separator.Take(trailingTriviaCount));
        var triviaInFrontOfCreatedOpenBracket = SyntaxFactory.TriviaList(separator.Skip(trailingTriviaCount));
        var createdLists = new List<AttributeListSyntax>(attributeList.Attributes.Count);

        for (var index = 0; index <= lastIndex; index++)
        {
            var attribute = attributeList.Attributes[index];

            if (keepsTriviaAroundTheAttributes == false
                || index > 0
                || target == null)
            {
                attribute = attribute.WithLeadingTrivia(SyntaxFactory.TriviaList());
            }

            if (keepsTriviaAroundTheAttributes == false
                || index < lastIndex)
            {
                attribute = attribute.WithTrailingTrivia(SyntaxFactory.TriviaList());
            }

            var openBracket = index == 0
                                  ? attributeList.OpenBracketToken.WithTrailingTrivia(SyntaxFactory.TriviaList())
                                  : SyntaxFactory.Token(triviaInFrontOfCreatedOpenBracket, SyntaxKind.OpenBracketToken, SyntaxFactory.TriviaList());
            var closeBracket = index == lastIndex
                                   ? attributeList.CloseBracketToken
                                   : SyntaxFactory.Token(SyntaxFactory.TriviaList(), SyntaxKind.CloseBracketToken, triviaBehindCreatedCloseBracket);

            if (index == lastIndex
                && keepsTriviaAroundTheAttributes == false)
            {
                closeBracket = closeBracket.WithLeadingTrivia(SyntaxFactory.TriviaList());
            }

            createdLists.Add(SyntaxFactory.AttributeList(openBracket, target, SyntaxFactory.SingletonSeparatedList(attribute), closeBracket));
        }

        return createdLists;
    }

    /// <summary>
    /// Tries to resolve the token after an attribute list
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="token">Resolved token</param>
    /// <returns><see langword="true"/> when token was resolved</returns>
    public static bool TryGetTokenAfterAttributeList(AttributeListSyntax attributeList, out SyntaxToken token)
    {
        token = SyntaxTokenNavigationUtilities.GetNextToken(attributeList.CloseBracketToken);

        return token.IsKind(SyntaxKind.None) == false;
    }

    /// <summary>
    /// Builds the merged attribute list from the group's attributes, reusing the first list's brackets
    /// </summary>
    /// <param name="lists">The owner's attribute lists</param>
    /// <param name="groupIndices">Indices of the group's lists</param>
    /// <param name="firstList">The first list of the group</param>
    /// <param name="separators">The separators the merge writes</param>
    /// <returns>The merged attribute list</returns>
    private static AttributeListSyntax BuildMergedList(IReadOnlyList<AttributeListSyntax> lists,
                                                       int[] groupIndices,
                                                       AttributeListSyntax firstList,
                                                       AttributeListMergeSeparators separators)
    {
        var mergedAttributes = groupIndices.SelectMany(index => lists[index].Attributes)
                                           .Select(attribute => attribute.WithLeadingTrivia(SyntaxFactory.TriviaList())
                                                                         .WithTrailingTrivia(SyntaxFactory.TriviaList()))
                                           .ToArray();
        var mergedAttributeList = separators == AttributeListMergeSeparators.Spaced
                                      ? SyntaxFactory.SeparatedList(mergedAttributes)
                                      : SyntaxFactory.SeparatedList(mergedAttributes,
                                                                    mergedAttributes.Skip(1)
                                                                                    .Select(_ => SyntaxFactory.Token(SyntaxFactory.TriviaList(),
                                                                                                                     SyntaxKind.CommaToken,
                                                                                                                     SyntaxFactory.TriviaList())));
        var closeBracket = firstList.CloseBracketToken;

        // The merged attributes carry no trailing trivia, so the closing bracket no longer starts a line; the same allowlist as for the tokens MergeAttributeListGroup joins applies
        if (closeBracket.LeadingTrivia.All(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                                                     || trivia.IsKind(SyntaxKind.EndOfLineTrivia)))
        {
            closeBracket = closeBracket.WithLeadingTrivia(SyntaxFactory.TriviaList());
        }

        return firstList.WithAttributes(mergedAttributeList)
                        .WithCloseBracketToken(closeBracket)
                        .WithTrailingTrivia(separators != AttributeListMergeSeparators.None
                                                ? SyntaxFactory.TriviaList(SyntaxFactory.Space)
                                                : SyntaxFactory.TriviaList());
    }

    /// <summary>
    /// Finds the first line break the author wrote between two tokens of an owner
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <param name="first">The token in front of the stretch</param>
    /// <param name="last">The token behind the stretch</param>
    /// <returns>The first end-of-line trivia of the stretch, or <see langword="default"/> when it holds none</returns>
    private static SyntaxTrivia FindLineBreak(SyntaxNode owner, SyntaxToken first, SyntaxToken last)
    {
        return owner.DescendantTrivia(TextSpan.FromBounds(first.Span.End, last.SpanStart))
                    .FirstOrDefault(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)
                                              && trivia.Span.Start >= first.Span.End
                                              && trivia.Span.End <= last.SpanStart);
    }

    /// <summary>
    /// Carries a line break the author wrote in the stretch a merge rewrote over behind the merged list, unless the merge
    /// already left one between the merged list and the token behind the last merged list
    /// </summary>
    /// <param name="owner">Owner node after the merge</param>
    /// <param name="mergedListIndex">Index of the merged list among the owner's attribute lists</param>
    /// <param name="tokenAfterGroupAnnotation">The annotation on the token behind the last merged list</param>
    /// <param name="lineBreak">The line break the author wrote</param>
    /// <returns>Updated owner node</returns>
    private static SyntaxNode KeepLineBreakBehindMergedList(SyntaxNode owner,
                                                            int mergedListIndex,
                                                            SyntaxAnnotation tokenAfterGroupAnnotation,
                                                            SyntaxTrivia lineBreak)
    {
        var closeBracket = GetAttributeLists(owner)[mergedListIndex].CloseBracketToken;
        var tokenAfterGroup = owner.GetAnnotatedTokens(tokenAfterGroupAnnotation).FirstOrDefault();

        if (tokenAfterGroup.IsKind(SyntaxKind.None)
            || FindLineBreak(owner, closeBracket, tokenAfterGroup).IsKind(SyntaxKind.EndOfLineTrivia))
        {
            return owner;
        }

        return owner.ReplaceToken(closeBracket, closeBracket.WithTrailingTrivia(lineBreak));
    }

    /// <summary>
    /// Determines whether an attribute list names the <c>type:</c> target on an owner that is not a type declaration,
    /// where the compiler ignores the list
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the list's <c>type:</c> specifier does not apply to its owner</returns>
    private static bool IsIgnoredTypeTarget(AttributeListSyntax attributeList)
    {
        return attributeList.Target?.Identifier.ValueText == "type"
               && attributeList.Parent is not (BaseTypeDeclarationSyntax or DelegateDeclarationSyntax);
    }

    /// <summary>
    /// Gets the tokens whose leading gap a merge closes: the token after each member of the group, except where that
    /// token opens the next member, which the merge removes
    /// </summary>
    /// <param name="group">The owner's attribute lists to merge, in document order</param>
    /// <returns>The gap tokens</returns>
    private static SyntaxToken[] GetGapTokens(IReadOnlyList<AttributeListSyntax> group)
    {
        var memberOpenBrackets = group.Skip(1)
                                      .Select(list => list.OpenBracketToken)
                                      .ToArray();

        return group.Select(list => SyntaxTokenNavigationUtilities.GetNextToken(list.CloseBracketToken))
                    .Where(token => memberOpenBrackets.Contains(token) == false)
                    .ToArray();
    }

    /// <summary>
    /// Determines whether a token starts a line, that is, whether the token before it ends with a line break
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> when the token starts a line</returns>
    private static bool StartsLine(SyntaxToken token)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        return previousToken.IsKind(SyntaxKind.None)
               || previousToken.TrailingTrivia.Any(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia));
    }

    /// <summary>
    /// Gets the index of an attribute list among an owner's attribute lists
    /// </summary>
    /// <param name="lists">The owner's attribute lists</param>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>Zero-based index of the list</returns>
    private static int IndexOf(IReadOnlyList<AttributeListSyntax> lists, AttributeListSyntax attributeList)
    {
        for (var index = 0; index < lists.Count; index++)
        {
            if (ReferenceEquals(lists[index], attributeList))
            {
                return index;
            }
        }

        throw new ArgumentException("The attribute list does not belong to the owner.", nameof(attributeList));
    }

    /// <summary>
    /// Tries to infer a target from an owner node
    /// </summary>
    /// <param name="parent">Owner node</param>
    /// <param name="target">Resolved target</param>
    /// <returns><see langword="true"/> when target was resolved</returns>
    private static bool TryResolveImplicitTarget(SyntaxNode parent, out AttributeTargets target)
    {
        AttributeTargets? resolvedTarget = parent switch
                                           {
                                               ClassDeclarationSyntax => AttributeTargets.Class,
                                               StructDeclarationSyntax or UnionDeclarationSyntax => AttributeTargets.Struct,
                                               RecordDeclarationSyntax recordDeclaration => recordDeclaration.ClassOrStructKeyword.IsKind(SyntaxKind.StructKeyword)
                                                                                                ? AttributeTargets.Struct
                                                                                                : AttributeTargets.Class,
                                               InterfaceDeclarationSyntax => AttributeTargets.Interface,
                                               EnumDeclarationSyntax => AttributeTargets.Enum,
                                               DelegateDeclarationSyntax => AttributeTargets.Delegate,
                                               MethodDeclarationSyntax
                                               or OperatorDeclarationSyntax
                                               or ConversionOperatorDeclarationSyntax
                                               or DestructorDeclarationSyntax
                                               or LocalFunctionStatementSyntax
                                               or LambdaExpressionSyntax
                                               or AccessorDeclarationSyntax => AttributeTargets.Method,
                                               ConstructorDeclarationSyntax => AttributeTargets.Constructor,
                                               PropertyDeclarationSyntax or IndexerDeclarationSyntax => AttributeTargets.Property,
                                               FieldDeclarationSyntax or EnumMemberDeclarationSyntax => AttributeTargets.Field,
                                               EventDeclarationSyntax or EventFieldDeclarationSyntax => AttributeTargets.Event,
                                               ParameterSyntax => AttributeTargets.Parameter,
                                               TypeParameterSyntax => AttributeTargets.GenericParameter,
                                               _ => null
                                           };

        target = resolvedTarget.GetValueOrDefault();

        return resolvedTarget != null;
    }

    #endregion // Methods
}
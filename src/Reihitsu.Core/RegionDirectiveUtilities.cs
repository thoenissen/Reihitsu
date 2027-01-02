using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Provides helpers for working with region directives
/// </summary>
public static class RegionDirectiveUtilities
{
    #region Fields

    /// <summary>
    /// The region pairs of each file whose types were asked for their regions (<see cref="ReadFileRegions"/>), collected once per
    /// file, so a file with many types is not read again for each of them
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, Dictionary<int, (int EndRegionStart, bool IsAmongStatements)>> _fileRegions = new();

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Determines whether the token in front of which a directive stands puts the directive inside an element
    /// (SHARED-TYPEREGION-005) or a top-level statement. This reads the directive alone, as for a directive without a
    /// partner; <see cref="GetDirectivesInsideElements"/> also reads the partner
    /// </summary>
    /// <param name="directiveTrivia">Directive trivia</param>
    /// <returns><see langword="true"/> if the directive is inside an element or a top-level statement</returns>
    public static bool IsInsideElementOrTopLevelStatement(SyntaxTrivia directiveTrivia)
    {
        return IsInsideElement(directiveTrivia.Token)
               || directiveTrivia.Token.Parent?.FirstAncestorOrSelf<GlobalStatementSyntax>() != null;
    }

    /// <summary>
    /// Determines whether a directive in the leading trivia of a token stands between declarations because of the token
    /// (SHARED-TYPEREGION-005): the token is the end of the file, the closing brace of a type, an extension block, an enum, or
    /// a namespace, or the first token of an element. The comma behind a member of an enum and the tokens of a top-level
    /// statement are left to the caller, since the formatter and the rules decide them differently. The node a token begins or
    /// closes contains the token, so the decision reads only the token's ancestors. An ancestor that starts where the one below it
    /// starts has the same first token, which is therefore not looked up again for each of many nested nodes
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token's leading trivia stands between declarations</returns>
    public static bool StandsBetweenDeclarations(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.EndOfFileToken))
        {
            return true;
        }

        if (token.IsKind(SyntaxKind.CloseBraceToken))
        {
            return token.Parent is BaseTypeDeclarationSyntax or NamespaceDeclarationSyntax;
        }

        var start = -1;

        for (var ancestor = token.Parent; ancestor != null; ancestor = ancestor.Parent)
        {
            if (ancestor.FullSpan.Start != start)
            {
                if (ancestor.GetFirstToken() != token)
                {
                    return false;
                }

                start = ancestor.FullSpan.Start;
            }

            if (ancestor is GlobalStatementSyntax)
            {
                return false;
            }

            if (IsElement(ancestor))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets every region directive of a file that lies inside an element (SHARED-TYPEREGION-005), judged with its partner: both
    /// directives of a pair that holds, splits, or stands between top-level statements (SHARED-TYPEREGION-008) and the
    /// <c>#endregion</c> directly behind the element its <c>#region</c> lies in (SHARED-TYPEREGION-007) are inside as well
    /// </summary>
    /// <param name="syntaxRoot">Syntax root of the file</param>
    /// <param name="pairs">Every region pair of the file (<see cref="GetRegionPairs"/>)</param>
    /// <returns>The directives inside an element</returns>
    public static HashSet<SyntaxTrivia> GetDirectivesInsideElements(SyntaxNode syntaxRoot,
                                                                    IReadOnlyList<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> pairs)
    {
        var insideDirectives = new HashSet<SyntaxTrivia>();
        var pairedDirectives = new HashSet<SyntaxTrivia>();
        var statementRange = GetTopLevelStatementRange(syntaxRoot);

        foreach (var pair in pairs)
        {
            var isAmongStatements = IsAmongTopLevelStatements(pair, statementRange);
            var isRegionInside = isAmongStatements || IsInsideElement(pair.Region.Token);

            pairedDirectives.Add(pair.Region);
            pairedDirectives.Add(pair.EndRegion);

            if (isRegionInside)
            {
                insideDirectives.Add(pair.Region);
            }

            if (isAmongStatements
                || IsInsideElement(pair.EndRegion.Token)
                || (isRegionInside && StandsDirectlyBehindElement(syntaxRoot, pair.EndRegion.Token, GetInnermostElement(pair.Region.Token))))
            {
                insideDirectives.Add(pair.EndRegion);
            }
        }

        insideDirectives.UnionWith(syntaxRoot.DescendantTrivia(descendIntoTrivia: true)
                                             .Where(trivia => (SyntaxTriviaUtilities.IsRegionDirective(trivia) || IsUnopenedEndRegion(trivia))
                                                              && pairedDirectives.Contains(trivia) == false
                                                              && IsInsideElementOrTopLevelStatement(trivia)));

        return insideDirectives;
    }

    /// <summary>
    /// Gets the description of a region directive: the text written behind the <c>region</c> keyword, trimmed, with a
    /// leading <c>//</c> kept as part of it
    /// </summary>
    /// <param name="directive">Directive</param>
    /// <returns>Description text, or an empty string when only whitespace follows the keyword</returns>
    public static string GetRegionDescription(RegionDirectiveTriviaSyntax directive)
    {
        // Text that starts with // is parsed as a comment behind the keyword, any other text as a message in front of the end of the directive
        var descriptionTrivia = directive.RegionKeyword
                                         .TrailingTrivia
                                         .Concat(directive.EndOfDirectiveToken.LeadingTrivia)
                                         .FirstOrDefault(static trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                                                                          || trivia.IsKind(SyntaxKind.PreprocessingMessageTrivia));

        return descriptionTrivia == default
                   ? string.Empty
                   : descriptionTrivia.ToString().Trim();
    }

    /// <summary>
    /// Gets the text written behind the <c>endregion</c> keyword of an endregion directive, trimmed, with a leading
    /// <c>//</c> kept as written
    /// </summary>
    /// <param name="directive">Directive</param>
    /// <returns>The trimmed text, or an empty string when only whitespace follows the keyword</returns>
    public static string GetEndRegionText(EndRegionDirectiveTriviaSyntax directive)
    {
        return $"{directive.EndRegionKeyword.TrailingTrivia.ToFullString()}{directive.EndOfDirectiveToken.LeadingTrivia.ToFullString()}".Trim();
    }

    /// <summary>
    /// Gets the description of an endregion directive: its text (<see cref="GetEndRegionText"/>) without a leading <c>//</c>
    /// </summary>
    /// <param name="directive">Directive</param>
    /// <returns>Description text</returns>
    public static string GetEndRegionDescription(EndRegionDirectiveTriviaSyntax directive)
    {
        var description = GetEndRegionText(directive);

        if (description.StartsWith("//", StringComparison.Ordinal))
        {
            description = description.Substring(2).TrimStart();
        }

        return description;
    }

    /// <summary>
    /// Creates canonical <c>#endregion // Description</c> trivia while preserving the directive's exterior trivia
    /// </summary>
    /// <param name="directive">Endregion directive to rewrite</param>
    /// <param name="description">Normalized description to write</param>
    /// <returns>Canonical replacement trivia</returns>
    public static SyntaxTrivia CreateCanonicalEndRegionTrivia(EndRegionDirectiveTriviaSyntax directive, string description)
    {
        var replacementDirective = directive.WithEndRegionKeyword(directive.EndRegionKeyword.WithTrailingTrivia(SyntaxFactory.Space,
                                                                                                                SyntaxFactory.Comment($"// {description}")))
                                            .WithEndOfDirectiveToken(directive.EndOfDirectiveToken.WithLeadingTrivia());

        return SyntaxFactory.Trivia(replacementDirective);
    }

    /// <summary>
    /// Enumerates region directives once and pairs included directives using LIFO matching
    /// </summary>
    /// <param name="syntaxRoot">Syntax root whose directives should be paired</param>
    /// <param name="includeDirective">Optional policy applied to each directive before pairing</param>
    /// <returns>Matched pairs in closing-directive traversal order; unmatched directives are omitted</returns>
    public static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> GetRegionPairs(SyntaxNode syntaxRoot, Func<SyntaxTrivia, bool> includeDirective)
    {
        return GetRegionPairsWithDepth(syntaxRoot, includeDirective).Select(pair => (pair.Region, pair.EndRegion))
                                                                    .ToList();
    }

    /// <summary>
    /// Gets the top-level region pairs declared for the current type. A pair that starts in the type's header and ends between
    /// its members counts only for some rules, so the caller states whether it does (SHARED-TYPEREGION-006)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="includeHeaderRegions">Whether a pair that starts in the type's header and ends between its members counts</param>
    /// <returns>Region pairs</returns>
    public static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> GetTopLevelRegions(TypeDeclarationSyntax typeDeclaration,
                                                                                         bool includeHeaderRegions = false)
    {
        return ReadTypeRegions(typeDeclaration, includeHeaderRegions).Where(pair => pair.NestingDepth == 1)
                                                                     .Select(pair => (pair.Region, pair.EndRegion))
                                                                     .ToList();
    }

    /// <summary>
    /// Gets every region pair by whose description the members of the current type are judged: its top-level regions and the
    /// regions nested in them, each with its nesting depth, <c>1</c> for a top-level region. A pair that starts in the type's
    /// header and ends between its members counts (SHARED-TYPEREGION-006)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns>Region pairs with their nesting depth in closing-directive traversal order</returns>
    public static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion, int NestingDepth)> GetTypeRegions(TypeDeclarationSyntax typeDeclaration)
    {
        return ReadTypeRegions(typeDeclaration, includeHeaderRegions: true);
    }

    /// <summary>
    /// Gets the declaration a region directive belongs to: the innermost base type declaration (class, struct, interface,
    /// record, record struct, union, enum, or extension block) whose span holds the directive
    /// </summary>
    /// <param name="directiveTrivia">Directive trivia</param>
    /// <returns>The declaration, or <see langword="null"/> when no type declaration holds the directive</returns>
    public static BaseTypeDeclarationSyntax GetOwningTypeDeclaration(SyntaxTrivia directiveTrivia)
    {
        for (var node = directiveTrivia.Token.Parent; node != null; node = node.Parent)
        {
            if (node is BaseTypeDeclarationSyntax typeDeclaration
                && typeDeclaration.Span.Contains(directiveTrivia.SpanStart))
            {
                return typeDeclaration;
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether the member is contained in any of the provided regions
    /// </summary>
    /// <param name="memberDeclaration">Member declaration</param>
    /// <param name="regions">Region pairs</param>
    /// <returns><see langword="true"/> if contained in a region</returns>
    public static bool IsWithinRegion(MemberDeclarationSyntax memberDeclaration, IReadOnlyList<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> regions)
    {
        return regions.Any(obj => Contains(obj, memberDeclaration));
    }

    /// <summary>
    /// Tries to find the region that judges a member by its description: the innermost region that encloses the member,
    /// when the member lies in a top-level region
    /// </summary>
    /// <param name="memberDeclaration">Member declaration</param>
    /// <param name="regions">Region pairs of the member's type with their nesting depth (<see cref="GetTypeRegions"/>)</param>
    /// <param name="region">Innermost enclosing region pair</param>
    /// <returns><see langword="true"/> if the member lies in a top-level region</returns>
    public static bool TryFindInnermostContainingRegion(MemberDeclarationSyntax memberDeclaration,
                                                        IReadOnlyList<(SyntaxTrivia Region, SyntaxTrivia EndRegion, int NestingDepth)> regions,
                                                        out (SyntaxTrivia Region, SyntaxTrivia EndRegion) region)
    {
        region = default;

        var containingRegions = regions.Where(currentRegion => Contains((currentRegion.Region, currentRegion.EndRegion), memberDeclaration))
                                       .ToList();

        if (containingRegions.Exists(currentRegion => currentRegion.NestingDepth == 1) == false)
        {
            return false;
        }

        var innermostRegion = containingRegions.OrderByDescending(currentRegion => currentRegion.NestingDepth)
                                               .First();

        region = (innermostRegion.Region, innermostRegion.EndRegion);

        return true;
    }

    /// <summary>
    /// Gets the index of the containing top-level region for the member declaration, or <c>-1</c> if the
    /// member is not contained in any of the provided regions. The index is stable for the given region
    /// list and can be used as a region-scope key
    /// </summary>
    /// <param name="memberDeclaration">Member declaration</param>
    /// <param name="regions">Region pairs</param>
    /// <returns>Index of the containing region, or <c>-1</c> if the member is outside any region</returns>
    public static int GetContainingRegionIndex(MemberDeclarationSyntax memberDeclaration,
                                               IReadOnlyList<(SyntaxTrivia Region, SyntaxTrivia EndRegion)> regions)
    {
        for (var index = 0; index < regions.Count; index++)
        {
            if (Contains(regions[index], memberDeclaration))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>
    /// Tries to find the matching region directive
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <param name="directiveTrivia">Directive trivia</param>
    /// <param name="matchingDirectiveTrivia">Matching directive trivia</param>
    /// <returns><see langword="true"/> if a matching directive was found</returns>
    public static bool TryFindMatchingDirective(SyntaxNode syntaxRoot, SyntaxTrivia directiveTrivia, out SyntaxTrivia matchingDirectiveTrivia)
    {
        matchingDirectiveTrivia = default;

        if (syntaxRoot == null || SyntaxTriviaUtilities.IsRegionDirective(directiveTrivia) == false)
        {
            return false;
        }

        foreach (var (region, endRegion) in GetRegionPairs(syntaxRoot, includeDirective: null))
        {
            if (region == directiveTrivia)
            {
                matchingDirectiveTrivia = endRegion;

                return true;
            }

            if (endRegion == directiveTrivia)
            {
                matchingDirectiveTrivia = region;

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a node is an element: an entry of a list of declarations or directives that a file, a namespace, a
    /// type, an extension block, or an enum holds, apart from a top-level statement (SHARED-TYPEREGION-005)
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is an element</returns>
    private static bool IsElement(SyntaxNode node)
    {
        return node is (MemberDeclarationSyntax and not GlobalStatementSyntax)
                    or UsingDirectiveSyntax
                    or ExternAliasDirectiveSyntax
                    or AttributeListSyntax { Parent: CompilationUnitSyntax };
    }

    /// <summary>
    /// Gets the innermost element that holds a token
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>The element, or <see langword="null"/> when no element holds the token</returns>
    private static SyntaxNode GetInnermostElement(SyntaxToken token)
    {
        return token.Parent?.FirstAncestorOrSelf<SyntaxNode>(IsElement);
    }

    /// <summary>
    /// Determines whether a directive in front of a token is inside an element because of the token (SHARED-TYPEREGION-005): an
    /// element holds the token, and the token neither begins an element, nor ends the list of declarations of one, nor is the
    /// comma behind a member of an enum
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token's leading trivia is inside an element</returns>
    private static bool IsInsideElement(SyntaxToken token)
    {
        return StandsBetweenDeclarations(token) == false
               && IsEnumMemberComma(token) == false
               && GetInnermostElement(token) != null;
    }

    /// <summary>
    /// Determines whether a token is the comma behind a member of an enum
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token is such a comma</returns>
    private static bool IsEnumMemberComma(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.CommaToken)
               && token.Parent is EnumDeclarationSyntax;
    }

    /// <summary>
    /// Determines whether a token directly follows an element, or the comma behind an element that is a member of an enum
    /// (SHARED-TYPEREGION-007)
    /// </summary>
    /// <param name="syntaxRoot">Syntax root of the file</param>
    /// <param name="token">Token</param>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if nothing but such a comma stands between the element and the token</returns>
    private static bool StandsDirectlyBehindElement(SyntaxNode syntaxRoot, SyntaxToken token, SyntaxNode element)
    {
        // Looking a token up by its position, unlike asking a token for the one in front of it, does not walk its siblings
        var previousToken = syntaxRoot.FindToken(token.FullSpan.Start - 1);

        if (IsEnumMemberComma(previousToken))
        {
            previousToken = syntaxRoot.FindToken(previousToken.FullSpan.Start - 1);
        }

        return previousToken.FullSpan.End == element.FullSpan.End;
    }

    /// <summary>
    /// Determines whether a trivia is an <c>#endregion</c> that no <c>#region</c> opens, which the parser files as a bad directive
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is such a directive</returns>
    private static bool IsUnopenedEndRegion(SyntaxTrivia trivia)
    {
        return trivia.IsKind(SyntaxKind.BadDirectiveTrivia)
               && trivia.GetStructure() is BadDirectiveTriviaSyntax directive
               && directive.Identifier.IsKind(SyntaxKind.EndRegionKeyword);
    }

    /// <summary>
    /// Gets the start of the first token of the first top-level statement of a file and the start of the last token of the last one
    /// </summary>
    /// <param name="syntaxRoot">Syntax root of the file</param>
    /// <returns>The two positions, or <see langword="null"/> when the file has no top-level statement</returns>
    private static (int FirstTokenStart, int LastTokenStart)? GetTopLevelStatementRange(SyntaxNode syntaxRoot)
    {
        var statements = (syntaxRoot as CompilationUnitSyntax)?.Members.OfType<GlobalStatementSyntax>().ToList();

        return statements is { Count: > 0 }
                   ? (statements[0].SpanStart, statements[statements.Count - 1].GetLastToken().SpanStart)
                   : null;
    }

    /// <summary>
    /// Reads every region pair of a file for the types in it: where its <c>#endregion</c> starts, and whether the pair is inside
    /// the top-level statements (<see cref="IsAmongTopLevelStatements"/>)
    /// </summary>
    /// <param name="syntaxRoot">Syntax root of the file</param>
    /// <returns>The pairs by the start of their <c>#region</c></returns>
    private static Dictionary<int, (int EndRegionStart, bool IsAmongStatements)> ReadFileRegions(SyntaxNode syntaxRoot)
    {
        var statementRange = GetTopLevelStatementRange(syntaxRoot);

        return GetRegionPairs(syntaxRoot, includeDirective: null).ToDictionary(static pair => pair.Region.SpanStart,
                                                                               pair => (pair.EndRegion.SpanStart, IsAmongTopLevelStatements(pair, statementRange)));
    }

    /// <summary>
    /// Reads every region pair that belongs to a type (<see cref="GetOwningTypeDeclaration"/>), each with its nesting depth. A
    /// pair with one directive elsewhere is left out as a whole, so it neither closes nor nests a region of the type, while a
    /// <c>#region</c> inside the type's braces that nothing in the file closes nests everything behind it. A pair that starts in
    /// the type's header and ends between its members is such a pair with one directive elsewhere, unless the caller includes it
    /// (SHARED-TYPEREGION-006)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="includeHeaderRegions">Whether a pair that starts in the type's header and ends between its members counts</param>
    /// <returns>Region pairs with their nesting depth in closing-directive traversal order</returns>
    private static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion, int NestingDepth)> ReadTypeRegions(TypeDeclarationSyntax typeDeclaration,
                                                                                                         bool includeHeaderRegions)
    {
        var ownDirectives = typeDeclaration.DescendantTrivia(descendIntoTrivia: true)
                                           .Where(trivia => SyntaxTriviaUtilities.IsRegionDirective(trivia)
                                                            && GetOwningTypeDeclaration(trivia) == typeDeclaration
                                                            && (IsInsideElement(trivia.Token) == false
                                                                || (includeHeaderRegions && IsRegionInHeader(trivia, typeDeclaration))))
                                           .ToList();

        if (ownDirectives.Count == 0)
        {
            return [];
        }

        var fileRegions = _fileRegions.GetValue(typeDeclaration.SyntaxTree, static syntaxTree => ReadFileRegions(syntaxTree.GetRoot()));
        var ownPositions = new HashSet<int>(ownDirectives.Select(static trivia => trivia.SpanStart));
        var includedPositions = new HashSet<int>();

        foreach (var region in ownDirectives.Where(static trivia => trivia.IsKind(SyntaxKind.RegionDirectiveTrivia)))
        {
            var regionStart = region.SpanStart;

            if (fileRegions.TryGetValue(regionStart, out var fileRegion) == false)
            {
                // An unclosed #region encloses what is behind it only when it stands inside the braces
                if (IsRegionInHeader(region, typeDeclaration) == false)
                {
                    includedPositions.Add(regionStart);
                }
            }
            else if (fileRegion.IsAmongStatements == false && ownPositions.Contains(fileRegion.EndRegionStart))
            {
                includedPositions.Add(regionStart);
                includedPositions.Add(fileRegion.EndRegionStart);
            }
        }

        return GetRegionPairsWithDepth(typeDeclaration, trivia => includedPositions.Contains(trivia.SpanStart));
    }

    /// <summary>
    /// Determines whether a directive that belongs to a type is a <c>#region</c> in the type's header, in front of its opening brace
    /// </summary>
    /// <param name="directiveTrivia">Directive that belongs to the type (<see cref="GetOwningTypeDeclaration"/>)</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if the directive is such a <c>#region</c></returns>
    private static bool IsRegionInHeader(SyntaxTrivia directiveTrivia, TypeDeclarationSyntax typeDeclaration)
    {
        return directiveTrivia.IsKind(SyntaxKind.RegionDirectiveTrivia)
               && directiveTrivia.SpanStart < typeDeclaration.OpenBraceToken.SpanStart;
    }

    /// <summary>
    /// Determines whether a region pair holds a top-level statement or a part of one, or stands between two of them
    /// (SHARED-TYPEREGION-008)
    /// </summary>
    /// <param name="pair">Region pair</param>
    /// <param name="statementRange">Range of the file's top-level statements (<see cref="GetTopLevelStatementRange"/>)</param>
    /// <returns><see langword="true"/> if the pair is inside the top-level statements</returns>
    private static bool IsAmongTopLevelStatements((SyntaxTrivia Region, SyntaxTrivia EndRegion) pair,
                                                  (int FirstTokenStart, int LastTokenStart)? statementRange)
    {
        return statementRange is { } range
               && pair.Region.SpanStart < range.LastTokenStart
               && pair.EndRegion.SpanStart > range.FirstTokenStart;
    }

    /// <summary>
    /// Determines whether the member declaration sits between the region's <c>#region</c> and
    /// <c>#endregion</c> directives
    /// </summary>
    /// <param name="region">Region pair</param>
    /// <param name="memberDeclaration">Member declaration</param>
    /// <returns><see langword="true"/> if the member is contained in the region</returns>
    private static bool Contains((SyntaxTrivia Region, SyntaxTrivia EndRegion) region, MemberDeclarationSyntax memberDeclaration)
    {
        return memberDeclaration.SpanStart >= region.Region.Span.End
               && memberDeclaration.Span.End <= region.EndRegion.SpanStart;
    }

    /// <summary>
    /// Enumerates included region directives once and retains each matched pair's opening depth
    /// </summary>
    /// <param name="syntaxRoot">Syntax root whose directives should be paired</param>
    /// <param name="includeDirective">Optional policy applied to each directive before pairing</param>
    /// <returns>Matched pairs with their opening depth in closing-directive traversal order</returns>
    private static List<(SyntaxTrivia Region, SyntaxTrivia EndRegion, int NestingDepth)> GetRegionPairsWithDepth(SyntaxNode syntaxRoot,
                                                                                                                 Func<SyntaxTrivia, bool> includeDirective)
    {
        var pairs = new List<(SyntaxTrivia Region, SyntaxTrivia EndRegion, int NestingDepth)>();

        if (syntaxRoot == null)
        {
            return pairs;
        }

        var regionStack = new Stack<SyntaxTrivia>();

        foreach (var directiveTrivia in syntaxRoot.DescendantTrivia(descendIntoTrivia: true))
        {
            if (SyntaxTriviaUtilities.IsRegionDirective(directiveTrivia) == false
                || (includeDirective != null && includeDirective(directiveTrivia) == false))
            {
                continue;
            }

            if (directiveTrivia.IsKind(SyntaxKind.RegionDirectiveTrivia))
            {
                regionStack.Push(directiveTrivia);
            }
            else if (regionStack.Count > 0)
            {
                var nestingDepth = regionStack.Count;

                pairs.Add((regionStack.Pop(), directiveTrivia, nestingDepth));
            }
        }

        return pairs;
    }

    #endregion // Methods
}
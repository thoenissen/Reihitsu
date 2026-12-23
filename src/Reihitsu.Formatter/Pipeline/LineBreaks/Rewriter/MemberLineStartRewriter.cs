using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Ensures every member of a member declaration list (compilation unit, namespace, file-scoped namespace, and type
/// bodies) starts its own line instead of sharing a line with the token that precedes it, and that every extern alias
/// directive, using directive, and file attribute list of a header starts its own line behind the <c>;</c> of the
/// directive or file-scoped namespace head in front of it (FMT-BREAK-064), and that every enum member starts its own line
/// behind the comma of the member in front of it (FMT-BREAK-065)
/// </summary>
internal sealed class MemberLineStartRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The end-of-line sequence to emit when inserting line breaks
    /// </summary>
    private readonly string _endOfLine;

    /// <summary>
    /// The token gap normalizer
    /// </summary>
    private readonly TokenGapNormalizer _gapNormalizer;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="gapNormalizer">The token gap normalizer</param>
    /// <param name="endOfLine">The end-of-line sequence to emit when inserting line breaks</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public MemberLineStartRewriter(TokenGapNormalizer gapNormalizer,
                                   string endOfLine,
                                   CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        _endOfLine = endOfLine;
        _gapNormalizer = gapNormalizer;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a member is an empty top-level statement (a stray <c>;</c>)
    /// </summary>
    /// <param name="member">The member to inspect</param>
    /// <returns><see langword="true"/> if the member is an empty global statement; otherwise, <see langword="false"/></returns>
    private static bool IsEmptyGlobalStatement(MemberDeclarationSyntax member)
    {
        return member is GlobalStatementSyntax { Statement: EmptyStatementSyntax };
    }

    /// <summary>
    /// Determines whether a header element follows a token whose line it must leave (FMT-BREAK-064): the <c>;</c> that ends
    /// an extern alias directive, a file-scoped namespace's head, or a using directive. A using directive behind another
    /// using directive is left to the using phase (FMT-USING-003)
    /// </summary>
    /// <param name="element">The extern alias directive, using directive, or file attribute list</param>
    /// <param name="previousToken">The token in front of the element</param>
    /// <returns><see langword="true"/> if the element must start its own line behind that token; otherwise, <see langword="false"/></returns>
    private static bool FollowsHeaderSemicolon(SyntaxNode element, SyntaxToken previousToken)
    {
        if (previousToken.IsKind(SyntaxKind.SemicolonToken) == false)
        {
            return false;
        }

        return previousToken.Parent switch
               {
                   ExternAliasDirectiveSyntax => true,
                   FileScopedNamespaceDeclarationSyntax => true,
                   UsingDirectiveSyntax => element is not UsingDirectiveSyntax,
                   _ => false
               };
    }

    /// <summary>
    /// Moves every element of a list whose first token shares a line with its preceding token onto a new line
    /// </summary>
    /// <typeparam name="TElement">The element type of the list</typeparam>
    /// <param name="elements">The list</param>
    /// <param name="isMoved">Decides, from the element and the token in front of it, whether the element is moved</param>
    /// <param name="modified">Set to <see langword="true"/> when an element was moved</param>
    /// <returns>The updated elements</returns>
    /// <remarks>
    /// The preceding token is the element's actual token predecessor, which may lie in front of the list. The inserted break
    /// carries no blank line; any comment in the gap stays on the preceding line, and a gap that already contains a line
    /// break — including one inside a multi-line comment — is left untouched
    /// </remarks>
    private TElement[] EnsureElementsStartOnSeparateLines<TElement>(SyntaxList<TElement> elements,
                                                                    Func<TElement[], int, SyntaxToken, bool> isMoved,
                                                                    ref bool modified)
        where TElement : SyntaxNode
    {
        var elementArray = elements.ToArray();

        for (var elementIndex = 0; elementIndex < elementArray.Length; elementIndex++)
        {
            var currentToken = elementArray[elementIndex].GetFirstToken();
            var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(currentToken);

            if (previousToken.IsKind(SyntaxKind.None)
                || TokenGapUtilities.HasLineBreakBetween(previousToken, currentToken)
                || isMoved(elementArray, elementIndex, previousToken) == false)
            {
                continue;
            }

            elementArray[elementIndex] = _gapNormalizer.NormalizeGapBeforeToken(elementArray[elementIndex], currentToken);
            modified = true;
        }

        return elementArray;
    }

    /// <summary>
    /// Moves every member whose first token shares a line with its preceding token onto a new line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type owning the member list</typeparam>
    /// <param name="node">The node owning the member list</param>
    /// <param name="getMembers">Function that reads the member list from the owner</param>
    /// <param name="withMembers">Function that replaces the member list on the owner</param>
    /// <returns>The updated node</returns>
    /// <remarks>
    /// The preceding token is the member's actual token predecessor, so the first member is also covered when it
    /// follows a using directive, an extern alias, a file attribute list, or a file-scoped namespace header. In namespace
    /// and type bodies whose braces have a brace-placement owner, the first member already starts a line after the opening
    /// brace, and this rewriter leaves it in place. An empty top-level statement and the member that directly follows one
    /// are left in place, matching the statement-list rule in <see cref="LineBreakBlockRewriter"/>
    /// </remarks>
    private TNode EnsureMembersStartOnSeparateLines<TNode>(TNode node,
                                                           Func<TNode, SyntaxList<MemberDeclarationSyntax>> getMembers,
                                                           Func<TNode, SyntaxList<MemberDeclarationSyntax>, TNode> withMembers)
        where TNode : SyntaxNode
    {
        var modified = false;
        var members = EnsureElementsStartOnSeparateLines(getMembers(node),
                                                         static (elements, index, _) => IsEmptyGlobalStatement(elements[index]) == false
                                                                                        && (index == 0
                                                                                            || IsEmptyGlobalStatement(elements[index - 1]) == false),
                                                         ref modified);

        return modified
                   ? withMembers(node, SyntaxFactory.List(members))
                   : node;
    }

    /// <summary>
    /// Moves every extern alias directive and every using directive of a header that shares a line with the <c>;</c> of
    /// the extern alias directive, using directive, or file-scoped namespace head in front of it onto a new line
    /// (FMT-BREAK-064)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type owning the header</typeparam>
    /// <param name="node">The compilation unit, namespace, or file-scoped namespace</param>
    /// <param name="getExterns">Function that reads the extern alias directives from the owner</param>
    /// <param name="withExterns">Function that replaces the extern alias directives on the owner</param>
    /// <param name="getUsings">Function that reads the using directives from the owner</param>
    /// <param name="withUsings">Function that replaces the using directives on the owner</param>
    /// <returns>The updated node</returns>
    /// <remarks>
    /// A using directive behind another using directive is the using phase's (FMT-USING-003), and an element behind a
    /// namespace's opening brace is the brace placement's (FMT-BREAK-002); both are left in place here
    /// </remarks>
    private TNode EnsureHeaderDirectivesStartOnSeparateLines<TNode>(TNode node,
                                                                    Func<TNode, SyntaxList<ExternAliasDirectiveSyntax>> getExterns,
                                                                    Func<TNode, SyntaxList<ExternAliasDirectiveSyntax>, TNode> withExterns,
                                                                    Func<TNode, SyntaxList<UsingDirectiveSyntax>> getUsings,
                                                                    Func<TNode, SyntaxList<UsingDirectiveSyntax>, TNode> withUsings)
        where TNode : SyntaxNode
    {
        var externsModified = false;
        var externs = EnsureElementsStartOnSeparateLines(getExterns(node),
                                                         static (elements, index, previousToken) => FollowsHeaderSemicolon(elements[index],
                                                                                                                           previousToken),
                                                         ref externsModified);

        if (externsModified)
        {
            node = withExterns(node, SyntaxFactory.List(externs));
        }

        var usingsModified = false;
        var usings = EnsureElementsStartOnSeparateLines(getUsings(node),
                                                        static (elements, index, previousToken) => FollowsHeaderSemicolon(elements[index],
                                                                                                                          previousToken),
                                                        ref usingsModified);

        return usingsModified
                   ? withUsings(node, SyntaxFactory.List(usings))
                   : node;
    }

    /// <summary>
    /// Moves every file attribute list (<c>assembly:</c> or <c>module:</c>) that shares a line with the <c>;</c> of the
    /// extern alias directive or using directive in front of it onto a new line (FMT-BREAK-064)
    /// </summary>
    /// <param name="node">The compilation unit</param>
    /// <returns>The updated compilation unit</returns>
    /// <remarks>
    /// A file attribute list behind another file attribute list starts its line under the attribute-list placement
    /// (<see cref="AttributeTargetFormattingRewriter"/>), which places the token behind every attribute list
    /// </remarks>
    private CompilationUnitSyntax EnsureFileAttributeListsStartOnSeparateLines(CompilationUnitSyntax node)
    {
        var modified = false;
        var attributeLists = EnsureElementsStartOnSeparateLines(node.AttributeLists,
                                                                static (elements, index, previousToken) => FollowsHeaderSemicolon(elements[index],
                                                                                                                                  previousToken),
                                                                ref modified);

        return modified
                   ? node.WithAttributeLists(SyntaxFactory.List(attributeLists))
                   : node;
    }

    /// <summary>
    /// Moves every enum member behind the first one onto a line of its own (FMT-BREAK-065)
    /// </summary>
    /// <param name="node">The enum declaration</param>
    /// <returns>The updated enum declaration</returns>
    /// <remarks>
    /// A comma that starts a line between two members, or behind the last member, first moves behind the member in front of
    /// it (FMT-BREAK-038). Then each member whose first token — the <c>[</c> of its first attribute list, or its name — does
    /// not start its line, counted as SHARED-BLANK-008 counts line breaks, gets a line break in front of the first content of
    /// its line (<see cref="TokenGapNormalizer.StartLineOfToken"/>): the comma and every comment that trails it stay on the
    /// line of the member in front of it, and a member behind the <c>*/</c> of a multi-line comment starts a new line. The
    /// inserted line break carries no blank line. The first member follows the opening brace, which the brace placement
    /// puts on a line of its own (FMT-BREAK-002). Every member is placed in one rewrite of the enum, so the cost grows in
    /// proportion to the number of members
    /// </remarks>
    private EnumDeclarationSyntax EnsureEnumMembersStartOnSeparateLines(EnumDeclarationSyntax node)
    {
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node, static enumDeclaration => enumDeclaration.Members, _endOfLine);

        var replacements = new Dictionary<SyntaxToken, SyntaxToken>();

        // Each placement reads the member's first token and the trailing trivia of the comma in front of it, and writes only
        // the leading trivia of that first token, so every placement is computed from the same tree
        for (var memberIndex = 1; memberIndex < node.Members.Count; memberIndex++)
        {
            var firstToken = node.Members[memberIndex].GetFirstToken();
            var placedToken = _gapNormalizer.StartLineOfToken(firstToken);

            if (placedToken != firstToken)
            {
                replacements[firstToken] = placedToken;
            }
        }

        if (replacements.Count == 0)
        {
            return node;
        }

        return (EnumDeclarationSyntax)TokenRewriter.RewriteTokens(node,
                                                                  token => replacements.TryGetValue(token, out var replacement)
                                                                               ? replacement
                                                                               : token);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitEnumDeclaration(EnumDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (EnumDeclarationSyntax)base.VisitEnumDeclaration(node);

        return EnsureEnumMembersStartOnSeparateLines(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitCompilationUnit(CompilationUnitSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (CompilationUnitSyntax)base.VisitCompilationUnit(node);
        node = EnsureHeaderDirectivesStartOnSeparateLines(node,
                                                          static owner => owner.Externs,
                                                          static (owner, externs) => owner.WithExterns(externs),
                                                          static owner => owner.Usings,
                                                          static (owner, usings) => owner.WithUsings(usings));
        node = EnsureFileAttributeListsStartOnSeparateLines(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node);
        node = EnsureHeaderDirectivesStartOnSeparateLines(node,
                                                          static owner => owner.Externs,
                                                          static (owner, externs) => owner.WithExterns(externs),
                                                          static owner => owner.Usings,
                                                          static (owner, usings) => owner.WithUsings(usings));

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (FileScopedNamespaceDeclarationSyntax)base.VisitFileScopedNamespaceDeclaration(node);
        node = EnsureHeaderDirectivesStartOnSeparateLines(node,
                                                          static owner => owner.Externs,
                                                          static (owner, externs) => owner.WithExterns(externs),
                                                          static owner => owner.Usings,
                                                          static (owner, usings) => owner.WithUsings(usings));

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ClassDeclarationSyntax)base.VisitClassDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (StructDeclarationSyntax)base.VisitStructDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (InterfaceDeclarationSyntax)base.VisitInterfaceDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (RecordDeclarationSyntax)base.VisitRecordDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitUnionDeclaration(UnionDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (UnionDeclarationSyntax)base.VisitUnionDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitExtensionBlockDeclaration(ExtensionBlockDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ExtensionBlockDeclarationSyntax)base.VisitExtensionBlockDeclaration(node);

        return EnsureMembersStartOnSeparateLines(node, static owner => owner.Members, static (owner, members) => owner.WithMembers(members));
    }

    #endregion // CSharpSyntaxVisitor
}
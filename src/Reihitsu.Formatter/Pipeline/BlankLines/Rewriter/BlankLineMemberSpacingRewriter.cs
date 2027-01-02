using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines.Utilities;

namespace Reihitsu.Formatter.Pipeline.BlankLines.Rewriter;

/// <summary>
/// Subphase that separates two members of a member list by a blank line (FMT-BLANK-021), keeps two fields of one group
/// together (FMT-BLANK-022), and separates the extern alias directives (FMT-BLANK-028), the using block (FMT-BLANK-023), the
/// file attribute lists (FMT-BLANK-027), and the head of a file-scoped namespace (FMT-BLANK-024) from the element behind them.
/// Where the gap holds a directive, <see cref="GapSeparationPoints"/> names the gap's separation points, at which the blank
/// lines go (FMT-BLANK-026). Each member is decided against its preceding sibling; a
/// formatting root that is itself a member has no sibling in front of it, and the node-level entry points write back its
/// leading trivia as it stands in the document (FMT-PIPE-010)
/// </summary>
internal sealed class BlankLineMemberSpacingRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// Formatting context, which carries the detected line ending
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Shared blank-line query and edit collaborator
    /// </summary>
    private readonly BlankLineEditor _editor;

    /// <summary>
    /// Cancellation token of the current blank-line subphase
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="editor">Shared blank-line query and edit collaborator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public BlankLineMemberSpacingRewriter(FormattingContext context, BlankLineEditor editor, CancellationToken cancellationToken)
    {
        _context = context;
        _editor = editor;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether two declarations are of one field group (FMT-BLANK-022): both fields or both field-like events,
    /// with the same <see langword="const"/> and <see langword="static"/> modifiers and the same accessibility, stated or
    /// by default. No other modifier starts a group
    /// </summary>
    /// <param name="first">The first declaration</param>
    /// <param name="second">The declaration behind it</param>
    /// <returns><see langword="true"/> if both declarations are of one field group</returns>
    private static bool AreOfOneFieldGroup(MemberDeclarationSyntax first, MemberDeclarationSyntax second)
    {
        var kind = OrderingDeclarationUtilities.GetMemberKind(first);

        return kind is OrderingMemberKindGroup.Field or OrderingMemberKindGroup.EventField
               && kind == OrderingDeclarationUtilities.GetMemberKind(second)
               && OrderingDeclarationUtilities.IsConst(first) == OrderingDeclarationUtilities.IsConst(second)
               && OrderingDeclarationUtilities.IsStatic(first) == OrderingDeclarationUtilities.IsStatic(second)
               && OrderingDeclarationUtilities.GetOrderingAccessibilityGroup(first)
                  == OrderingDeclarationUtilities.GetOrderingAccessibilityGroup(second);
    }

    /// <summary>
    /// Determines whether the trailing trivia of a token ends its line
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns><see langword="true"/> if the token's trailing trivia ends its line</returns>
    private static bool EndsLine(SyntaxToken token)
    {
        return token.TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine);
    }

    /// <summary>
    /// Decides the blank lines between two declarations of one field group (FMT-BLANK-022). A gap that holds a directive or
    /// disabled text is left as written. Where a comment in front of the second declaration starts its line, one blank line
    /// goes above the first comment of the gap; a documentation comment that continues the first declaration's line starts
    /// none and gets no blank line (FMT-BLANK-012). Where a comment stands only in front of the first declaration, the
    /// author's blank lines are kept; otherwise the blank lines between the two are removed
    /// </summary>
    /// <param name="previous">The first declaration</param>
    /// <param name="firstToken">The first token of the second declaration</param>
    /// <returns>The updated first token of the second declaration</returns>
    private SyntaxToken ApplyFieldGroupSpacing(MemberDeclarationSyntax previous, SyntaxToken firstToken)
    {
        var leadingTrivia = firstToken.LeadingTrivia;
        var previousTokenEndsLine = EndsLine(previous.GetLastToken());

        if (leadingTrivia.Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia))
        {
            return firstToken;
        }

        if (new GapSeparationPoints(leadingTrivia, 0, previousTokenEndsLine).HasCommentStartingItsLine())
        {
            return _editor.EnsureBlankLinesAtSeparationPoints(firstToken, previousTokenEndsLine);
        }

        if (previous.GetFirstToken().LeadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            return firstToken;
        }

        return BlankLineTokenCleanupRewriter.CollapseLeadingBlankLines(firstToken,
                                                                       _context.EndOfLine,
                                                                       keepSingleLineBreak: previousTokenEndsLine == false);
    }

    /// <summary>
    /// Decides the blank lines in front of a member behind another member of the same list: two top-level statements are
    /// left to the statement rules, two declarations of one field group get none (FMT-BLANK-022), and every other pair is
    /// separated by a blank line (FMT-BLANK-021), at every separation point of a gap that holds a directive (FMT-BLANK-026)
    /// </summary>
    /// <param name="previous">The member in front</param>
    /// <param name="member">The member behind it</param>
    /// <returns>The member with its blank lines decided, or the original if nothing changes</returns>
    private MemberDeclarationSyntax SeparateFromPreviousMember(MemberDeclarationSyntax previous, MemberDeclarationSyntax member)
    {
        if (previous is GlobalStatementSyntax
            && member is GlobalStatementSyntax)
        {
            return member;
        }

        var firstToken = member.GetFirstToken();
        var updatedToken = AreOfOneFieldGroup(previous, member)
                               ? ApplyFieldGroupSpacing(previous, firstToken)
                               : _editor.EnsureBlankLinesAtSeparationPoints(firstToken, EndsLine(previous.GetLastToken()));

        return updatedToken == firstToken
                   ? member
                   : member.ReplaceToken(firstToken, updatedToken);
    }

    /// <summary>
    /// Decides the blank lines between every two members of a member list
    /// </summary>
    /// <param name="members">The member list</param>
    /// <returns>The updated member list and whether it changed</returns>
    private (SyntaxList<MemberDeclarationSyntax> Members, bool Modified) SeparateMembers(SyntaxList<MemberDeclarationSyntax> members)
    {
        if (members.Count <= 1)
        {
            return (members, false);
        }

        var modified = false;
        var newMembers = new MemberDeclarationSyntax[members.Count];

        newMembers[0] = members[0];

        for (var memberIndex = 1; memberIndex < members.Count; memberIndex++)
        {
            newMembers[memberIndex] = SeparateFromPreviousMember(members[memberIndex - 1], members[memberIndex]);
            modified |= newMembers[memberIndex] != members[memberIndex];
        }

        return (SyntaxFactory.List(newMembers), modified);
    }

    /// <summary>
    /// Decides the blank lines between the members of a type or an extension block
    /// </summary>
    /// <param name="node">The type or extension block</param>
    /// <returns>The updated node</returns>
    private TypeDeclarationSyntax SeparateTypeMembers(TypeDeclarationSyntax node)
    {
        var result = SeparateMembers(node.Members);

        return result.Modified
                   ? node.WithMembers(result.Members)
                   : node;
    }

    /// <summary>
    /// Ensures the blank lines behind a header element in front of the element behind it: the last directive or list of a
    /// block of the header, or the head of a file-scoped namespace
    /// </summary>
    /// <typeparam name="TNode">The type of the scope</typeparam>
    /// <param name="node">The compilation unit or namespace</param>
    /// <param name="lastToken">The last token of the header element, or <see langword="default"/> when the scope holds no such element</param>
    /// <param name="nextElement">The element behind the header element, or <see langword="null"/> when none follows it</param>
    /// <returns>The updated scope</returns>
    private TNode SeparateHeaderElement<TNode>(TNode node, SyntaxToken lastToken, SyntaxNode nextElement)
        where TNode : SyntaxNode
    {
        if (lastToken.IsKind(SyntaxKind.None)
            || nextElement == null)
        {
            return node;
        }

        var firstToken = nextElement.GetFirstToken();
        var updatedToken = _editor.EnsureBlankLinesBehindHeaderElement(firstToken,
                                                                       EndsLine(lastToken),
                                                                       lastToken.Parent is FileScopedNamespaceDeclarationSyntax);

        return updatedToken == firstToken
                   ? node
                   : node.ReplaceToken(firstToken, updatedToken);
    }

    /// <summary>
    /// Ensures the blank lines behind the extern alias directives (FMT-BLANK-028), the using block (FMT-BLANK-023), and the
    /// head (FMT-BLANK-024) of a namespace; a namespace with a body has no such head
    /// </summary>
    /// <param name="node">The namespace</param>
    /// <returns>The updated namespace</returns>
    private BaseNamespaceDeclarationSyntax SeparateNamespaceHeader(BaseNamespaceDeclarationSyntax node)
    {
        node = SeparateHeaderElement(node, node.Usings.LastOrDefault()?.SemicolonToken ?? default, node.Members.FirstOrDefault());
        node = SeparateHeaderElement(node,
                                     node.Externs.LastOrDefault()?.SemicolonToken ?? default,
                                     (SyntaxNode)node.Usings.FirstOrDefault() ?? node.Members.FirstOrDefault());

        return node is FileScopedNamespaceDeclarationSyntax fileScopedNamespace
                   ? SeparateHeaderElement(node,
                                           fileScopedNamespace.SemicolonToken,
                                           (SyntaxNode)node.Externs.FirstOrDefault()
                                               ?? (SyntaxNode)node.Usings.FirstOrDefault()
                                               ?? node.Members.FirstOrDefault())
                   : node;
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc />
    public override SyntaxNode VisitCompilationUnit(CompilationUnitSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (CompilationUnitSyntax)base.VisitCompilationUnit(node);

        var result = SeparateMembers(node.Members);

        if (result.Modified)
        {
            node = node.WithMembers(result.Members);
        }

        node = SeparateHeaderElement(node, node.AttributeLists.LastOrDefault()?.CloseBracketToken ?? default, node.Members.FirstOrDefault());
        node = SeparateHeaderElement(node,
                                     node.Usings.LastOrDefault()?.SemicolonToken ?? default,
                                     (SyntaxNode)node.AttributeLists.FirstOrDefault() ?? node.Members.FirstOrDefault());

        return SeparateHeaderElement(node,
                                     node.Externs.LastOrDefault()?.SemicolonToken ?? default,
                                     (SyntaxNode)node.Usings.FirstOrDefault()
                                         ?? (SyntaxNode)node.AttributeLists.FirstOrDefault()
                                         ?? node.Members.FirstOrDefault());
    }

    /// <inheritdoc />
    public override SyntaxNode VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (NamespaceDeclarationSyntax)base.VisitNamespaceDeclaration(node);

        var result = SeparateMembers(node.Members);

        if (result.Modified)
        {
            node = node.WithMembers(result.Members);
        }

        return SeparateNamespaceHeader(node);
    }

    /// <inheritdoc />
    public override SyntaxNode VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (FileScopedNamespaceDeclarationSyntax)base.VisitFileScopedNamespaceDeclaration(node);

        var result = SeparateMembers(node.Members);

        if (result.Modified)
        {
            node = node.WithMembers(result.Members);
        }

        return SeparateNamespaceHeader(node);
    }

    /// <inheritdoc />
    public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((ClassDeclarationSyntax)base.VisitClassDeclaration(node));
    }

    /// <inheritdoc />
    public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((StructDeclarationSyntax)base.VisitStructDeclaration(node));
    }

    /// <inheritdoc />
    public override SyntaxNode VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((InterfaceDeclarationSyntax)base.VisitInterfaceDeclaration(node));
    }

    /// <inheritdoc />
    public override SyntaxNode VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((RecordDeclarationSyntax)base.VisitRecordDeclaration(node));
    }

    /// <inheritdoc />
    public override SyntaxNode VisitUnionDeclaration(UnionDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((UnionDeclarationSyntax)base.VisitUnionDeclaration(node));
    }

    /// <inheritdoc />
    public override SyntaxNode VisitExtensionBlockDeclaration(ExtensionBlockDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return SeparateTypeMembers((ExtensionBlockDeclarationSyntax)base.VisitExtensionBlockDeclaration(node));
    }

    #endregion // CSharpSyntaxVisitor
}
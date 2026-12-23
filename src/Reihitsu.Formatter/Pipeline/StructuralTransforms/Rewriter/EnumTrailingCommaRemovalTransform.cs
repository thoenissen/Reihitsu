using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Removes trailing commas from final enum members while preserving attached trivia
/// </summary>
internal sealed class EnumTrailingCommaRemovalTransform : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public EnumTrailingCommaRemovalTransform(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitEnumDeclaration(EnumDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (EnumDeclarationSyntax)base.VisitEnumDeclaration(node);

        if (node == null || node.Members.Count == 0 || node.Members.SeparatorCount != node.Members.Count)
        {
            return node;
        }

        var lastSeparator = node.Members.GetSeparator(node.Members.SeparatorCount - 1);
        var gap = TextSpan.FromBounds(lastSeparator.Span.End, node.CloseBraceToken.SpanStart);

        if (SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary(node, gap))
        {
            return node;
        }

        var lastMember = node.Members[node.Members.Count - 1];

        TrailingCommaRemovalUtilities.PreserveSeparatorTrivia(lastMember,
                                                              lastSeparator,
                                                              node.CloseBraceToken,
                                                              out var updatedLastMember,
                                                              out var updatedCloseBraceToken);

        var updatedMembers = node.Members.Replace(lastMember, updatedLastMember);
        var updatedMembersAndSeparators = updatedMembers.GetWithSeparators().RemoveAt(updatedMembers.GetWithSeparators().Count - 1);

        return node.WithMembers(SyntaxFactory.SeparatedList<EnumMemberDeclarationSyntax>(updatedMembersAndSeparators))
                   .WithCloseBraceToken(updatedCloseBraceToken);
    }

    #endregion // CSharpSyntaxVisitor
}
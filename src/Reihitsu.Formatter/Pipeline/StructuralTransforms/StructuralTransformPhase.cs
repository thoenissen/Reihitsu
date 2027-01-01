using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Pipeline.DocumentationComments.Utilities;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms;

/// <summary>
/// Structural transforms that convert expression-bodied members to block body, single-statement
/// property and indexer accessors to expression body, and get-only properties and indexers to
/// expression-bodied members, remove the semicolon behind a declaration's closing brace (FMT-STRUCT-031), split field
/// declarations, and shape attribute lists (FMT-STRUCT-028, FMT-STRUCT-029). Runs every enabled structural transform rewriter
/// sequentially
/// </summary>
internal sealed class StructuralTransformPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Creates the ordered structural transform rewriters
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The ordered list of rewriters to execute</returns>
    /// <remarks>
    /// <see cref="AccessorExpressionBodyTransform"/> and <see cref="GetOnlyMemberExpressionBodyTransform"/> are the
    /// configurable transforms: both are left out when the context disables
    /// <see cref="ConfigurableStructuralTransforms.AccessorExpressionBody"/>. The accessor-level transform additionally
    /// requires C# 7.0, which introduced expression-bodied accessors and throw expressions, and the member-level
    /// transform requires C# 6.0, which introduced expression-bodied properties and indexers. The member-level
    /// transform converts a block-bodied getter itself through the accessor-level conversion, so it does not depend on
    /// running after the accessor-level transform and still lifts a getter in C# 6.0, where that transform is absent.
    /// Version gates read <see cref="FormattingContext.LanguageVersion"/> rather than a node's parse options: a node that
    /// an earlier rewriter replaced belongs to a new tree whose options fall back to the defaults, which would silently
    /// lift the gate. <see cref="DeclarationClosingBraceSemicolonRemovalTransform"/> runs in front of
    /// <see cref="EmptyTypeDeclarationSemicolonTransform"/>, so an empty type is converted as the same declaration written without
    /// the semicolon behind its closing brace (FMT-STRUCT-017, FMT-STRUCT-031).
    /// <see cref="ControlFlowBraceTransform"/> and <see cref="ExpressionBodiedLocalFunctionTransform"/>, the transforms that
    /// add braces inside a statement, are left out when <see cref="FormattingContext.AddsBraces"/> is
    /// <see langword="false"/> (FMT-PIPE-045)
    /// </remarks>
    private static List<CSharpSyntaxRewriter> CreateRewriters(FormattingContext context, CancellationToken cancellationToken)
    {
        var rewriters = new List<CSharpSyntaxRewriter>();

        if (context.AddsBraces)
        {
            rewriters.Add(new ControlFlowBraceTransform(context, cancellationToken));
        }

        rewriters.AddRange([
                               new ExpressionBodiedMethodTransform(cancellationToken),
                               new ExpressionBodiedConstructorTransform(cancellationToken),
                               new ExpressionBodiedOperatorTransform(cancellationToken)
                           ]);

        if (context.IsStructuralTransformEnabled(ConfigurableStructuralTransforms.AccessorExpressionBody))
        {
            if (context.LanguageVersion >= LanguageVersion.CSharp7)
            {
                rewriters.Add(new AccessorExpressionBodyTransform(context, cancellationToken));
            }

            if (context.LanguageVersion >= LanguageVersion.CSharp6)
            {
                rewriters.Add(new GetOnlyMemberExpressionBodyTransform(context, cancellationToken));
            }
        }

        rewriters.AddRange([
                               new ExpressionBodiedConversionTransform(cancellationToken),
                               new ExpressionBodiedFinalizerTransform(cancellationToken)
                           ]);

        if (context.AddsBraces)
        {
            rewriters.Add(new ExpressionBodiedLocalFunctionTransform(cancellationToken));
        }

        rewriters.AddRange([
                               new DeclarationClosingBraceSemicolonRemovalTransform(cancellationToken),
                               new EmptyTypeDeclarationSemicolonTransform(context, cancellationToken),
                               new EnumTrailingCommaRemovalTransform(cancellationToken),
                               new InitializerTrailingCommaRemovalTransform(cancellationToken),
                               new FieldDeclarationSplitTransform(cancellationToken),
                               new AttributeListSplitTransform(cancellationToken),
                               new AttributeListMergeTransform(cancellationToken),
                           ]);

        return rewriters;
    }

    /// <summary>
    /// Determines whether a transform may remove the token a comment stands in front of: the closing brace of an accessor
    /// list or of an accessor block, behind a statement of its own, or a semicolon. The comments there stay as parsed until
    /// the transforms have run, because a conversion refuses to delete a brace that holds one (FMT-STRUCT-012,
    /// FMT-STRUCT-015), and a comment in front of a removed semicolon documents the declaration behind it (FMT-STRUCT-031,
    /// FMT-DOC-001)
    /// </summary>
    /// <param name="token">The token behind the comment</param>
    /// <returns><see langword="true"/> if the documentation-comment phase decides the comments</returns>
    private static bool IsRemovableToken(SyntaxToken token)
    {
        return token.Kind() switch
               {
                   SyntaxKind.SemicolonToken => true,
                   SyntaxKind.CloseBraceToken => token.Parent is AccessorListSyntax
                                                 || (token.Parent is BlockSyntax { Parent: AccessorDeclarationSyntax } block
                                                     && token.GetPreviousToken().Parent?.Parent == block),
                   _ => false
               };
    }

    /// <summary>
    /// Runs every transform on a root in order
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The transformed root</returns>
    private static SyntaxNode Transform(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        var current = root;

        foreach (var rewriter in CreateRewriters(context, cancellationToken))
        {
            current = rewriter.Visit(current);

            cancellationToken.ThrowIfCancellationRequested();
        }

        return current;
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root, FormattingContext context, CancellationToken cancellationToken)
    {
        // A brace the transforms insert goes behind a comment that documents nothing, as behind an ordinary one (FMT-STRUCT-026)
        return KeptDocumentationComments.Rewrite(root,
                                                 context,
                                                 IsRemovableToken,
                                                 settledRoot => Transform(settledRoot, context, cancellationToken),
                                                 cancellationToken);
    }

    #endregion // IFormattingPhase
}
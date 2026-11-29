using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for initializer and object creation expressions, collection expressions, and list, property,
/// positional, and parenthesized patterns, including the move of a comma that starts a line behind the element in front of it
/// (FMT-BREAK-038) and the join of a positional pattern clause onto the line of its type (FMT-BREAK-043)
/// </summary>
internal sealed class LineBreakInitializerRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// The token gap normalizer
    /// </summary>
    private readonly TokenGapNormalizer _gapNormalizer;

    /// <summary>
    /// The brace placer
    /// </summary>
    private readonly BracePlacer _bracePlacer;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="gapNormalizer">The token gap normalizer</param>
    /// <param name="bracePlacer">The brace placer</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public LineBreakInitializerRewriter(FormattingContext context,
                                        TokenGapNormalizer gapNormalizer,
                                        BracePlacer bracePlacer,
                                        CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
        _gapNormalizer = gapNormalizer;
        _bracePlacer = bracePlacer;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether an initializer is a collection initializer on the right of an assignment, whose opening brace
    /// stays on the assignment's line. The formatting root has no parent, so for the root the facts the entry point
    /// captured from the document answer instead
    /// </summary>
    /// <param name="node">The initializer, as it entered the rewriter</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <returns><see langword="true"/> if the initializer is an assigned collection initializer</returns>
    internal static bool IsAssignedCollectionInitializer(InitializerExpressionSyntax node, RootConstruct rootConstruct)
    {
        return node.IsKind(SyntaxKind.CollectionInitializerExpression)
               && (node.Parent is AssignmentExpressionSyntax
                   || rootConstruct.IsRootIn(node, RootConstruct.AssignedCollectionInitializer));
    }

    /// <summary>
    /// Ensures each element in a multi-line list starts on its own line
    /// </summary>
    /// <typeparam name="TNode">The owning syntax node type</typeparam>
    /// <typeparam name="TElement">The element type</typeparam>
    /// <param name="node">The node owning the elements</param>
    /// <param name="selectElements">Selects the element list from the current node</param>
    /// <returns>The node with each element on a separate line</returns>
    private TNode EnsureElementsOnSeparateLines<TNode, TElement>(TNode node,
                                                                 Func<TNode, SeparatedSyntaxList<TElement>> selectElements)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        var elementCount = selectElements(node).Count;

        for (var elementIndex = 0; elementIndex < elementCount; elementIndex++)
        {
            var firstToken = selectElements(node)[elementIndex].GetFirstToken();

            if (LineBreakTriviaUtilities.HasLeadingEndOfLine(firstToken) == false)
            {
                node = LineBreakTriviaUtilities.MoveTokenToNewLine(node, firstToken, _context.EndOfLine);
            }
        }

        return node;
    }

    /// <summary>
    /// Lays out a delimited list (FMT-BREAK-022): a comma that starts a line moves behind the element in front of it
    /// (FMT-BREAK-038), and a list that spans several lines gets every element on its own line, the first one on the line
    /// after the opening delimiter, and the closing delimiter on its own line. A list whose delimiters stand on one line keeps
    /// its layout. This is the one implementation of that layout for collection expressions, list patterns, and positional
    /// pattern clauses
    /// </summary>
    /// <typeparam name="TNode">The delimited list's syntax node type</typeparam>
    /// <typeparam name="TElement">The element type</typeparam>
    /// <param name="node">The delimited list</param>
    /// <param name="selectElements">Selects the element list from the current node</param>
    /// <param name="getOpenToken">Selects the opening delimiter from the current node</param>
    /// <param name="getCloseToken">Selects the closing delimiter from the current node</param>
    /// <param name="withCloseToken">Replaces the closing delimiter on the node</param>
    /// <returns>The laid-out list</returns>
    private TNode LayOutDelimitedList<TNode, TElement>(TNode node,
                                                       Func<TNode, SeparatedSyntaxList<TElement>> selectElements,
                                                       Func<TNode, SyntaxToken> getOpenToken,
                                                       Func<TNode, SyntaxToken> getCloseToken,
                                                       Func<TNode, SyntaxToken, TNode> withCloseToken)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node, selectElements, _context.EndOfLine);

        if (LineBreakTriviaUtilities.SpansMultipleLines(getOpenToken(node), getCloseToken(node)) == false)
        {
            return node;
        }

        if (selectElements(node).Count > 1)
        {
            node = EnsureElementsOnSeparateLines(node, selectElements);
        }

        node = _bracePlacer.EnsureFirstContentOnNewLine(node, getOpenToken(node));

        return _gapNormalizer.NormalizeGapBeforeOwnedToken(node, getCloseToken(node), withCloseToken);
    }

    /// <summary>
    /// Ensures the opening brace of a recursive pattern's property clause starts on its own line.
    /// Unlike the close brace, the token preceding the open brace (the <c>is</c> keyword, a pattern
    /// type, or the containing subpattern's name) lives outside this rebuilt pattern node, so the
    /// gap normalizer would no-op and leave the brace in place. <see cref="LineBreakTriviaUtilities.MoveTokenToNewLine{TNode}"/>
    /// — the same helper used to split subpatterns onto their own lines — handles that cross-node case
    /// and keeps the layout idempotent for nested patterns
    /// </summary>
    /// <param name="node">The recursive pattern</param>
    /// <returns>The recursive pattern with the opening brace on its own line</returns>
    private RecursivePatternSyntax EnsureOpenBraceOnOwnLine(RecursivePatternSyntax node)
    {
        var openBrace = node.PropertyPatternClause.OpenBraceToken;

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(openBrace))
        {
            return node;
        }

        return LineBreakTriviaUtilities.MoveTokenToNewLine(node, openBrace, _context.EndOfLine);
    }

    /// <summary>
    /// Lays out the positional pattern clause of a recursive pattern. Its opening parenthesis joins the line of the pattern's
    /// type (FMT-BREAK-043), unless a comment, a directive, or disabled text stands in that gap (FMT-BREAK-001); a comma that
    /// starts a line moves behind the subpattern in front of it (FMT-BREAK-038); and a clause that spans several lines gets
    /// every subpattern on its own line, the first one on the line after the opening parenthesis, and the closing parenthesis
    /// on its own line (FMT-BREAK-022). Without a type, the opening parenthesis follows the <c>is</c>, <c>not</c>, or
    /// combinator in front of it, which other joins own (FMT-BREAK-017, FMT-BREAK-041)
    /// </summary>
    /// <param name="node">The recursive pattern with a positional pattern clause</param>
    /// <returns>The recursive pattern with its positional pattern clause laid out</returns>
    private RecursivePatternSyntax LayOutPositionalClause(RecursivePatternSyntax node)
    {
        if (node.Type != null
            && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(node.Type.GetLastToken(), node.PositionalPatternClause.OpenParenToken))
        {
            node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, node.PositionalPatternClause.OpenParenToken);
        }

        return node.WithPositionalPatternClause(LayOutDelimitedList(node.PositionalPatternClause,
                                                                    static clause => clause.Subpatterns,
                                                                    static clause => clause.OpenParenToken,
                                                                    static clause => clause.CloseParenToken,
                                                                    static (clause, token) => clause.WithCloseParenToken(token)));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitInitializerExpression(InitializerExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var isAssignedCollectionInitializer = IsAssignedCollectionInitializer(node, _context.RootConstruct);

        node = (InitializerExpressionSyntax)base.VisitInitializerExpression(node);

        if (node == null)
        {
            return null;
        }

        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node, static initializer => initializer.Expressions, _context.EndOfLine);

        if (node.IsKind(SyntaxKind.ArrayInitializerExpression))
        {
            return node;
        }

        if (node.IsKind(SyntaxKind.ComplexElementInitializerExpression))
        {
            if (LineBreakTriviaUtilities.SpansMultipleLines(node.OpenBraceToken, node.CloseBraceToken) == false)
            {
                return node;
            }

            if (node.Expressions.Count > 1)
            {
                node = EnsureElementsOnSeparateLines(node, static initializer => initializer.Expressions);
            }

            node = _bracePlacer.EnsureBraceOnOwnLine(node, owner => owner.OpenBraceToken, (owner, token) => owner.WithOpenBraceToken(token), owner => owner.CloseBraceToken, (owner, token) => owner.WithCloseBraceToken(token));
            node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.OpenBraceToken);

            return node;
        }

        if (node.Expressions.Count > 1)
        {
            node = EnsureElementsOnSeparateLines(node, static initializer => initializer.Expressions);
        }

        if (isAssignedCollectionInitializer)
        {
            // A comment or directive in front of the brace keeps its own line, and the blank lines around it are the
            // blank-line phase's (FMT-BREAK-030), so the brace's leading trivia is then left as it is
            if (SyntaxTriviaUtilities.ContainsUnjoinableTrivia(node.OpenBraceToken.LeadingTrivia) == false)
            {
                node = node.WithOpenBraceToken(LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(node.OpenBraceToken));
            }

            if (node.CloseBraceToken.IsMissing == false && LineBreakTriviaUtilities.HasLeadingEndOfLine(node.CloseBraceToken) == false)
            {
                node = node.WithCloseBraceToken(LineBreakTriviaUtilities.PrependEndOfLine(node.CloseBraceToken, _context.EndOfLine));
            }
        }
        else
        {
            node = _bracePlacer.EnsureBraceOnOwnLine(node, owner => owner.OpenBraceToken, (owner, token) => owner.WithOpenBraceToken(token), owner => owner.CloseBraceToken, (owner, token) => owner.WithCloseBraceToken(token));
        }

        node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.OpenBraceToken);

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitObjectCreationExpression(ObjectCreationExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ObjectCreationExpressionSyntax)base.VisitObjectCreationExpression(node);

        if (node == null)
        {
            return null;
        }

        if (node.Initializer != null)
        {
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.Initializer.OpenBraceToken, static (owner, token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
            node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.Initializer.OpenBraceToken);
        }

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitImplicitObjectCreationExpression(ImplicitObjectCreationExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ImplicitObjectCreationExpressionSyntax)base.VisitImplicitObjectCreationExpression(node);

        if (node == null)
        {
            return null;
        }

        if (node.Initializer != null)
        {
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.Initializer.OpenBraceToken, static (owner, token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
            node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.Initializer.OpenBraceToken);
        }

        return node;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The initializer's own visit cannot reach the <c>with</c> keyword in front of its brace once an earlier edit of that
    /// visit has replaced the initializer, so the brace is placed here as well, from the expression that owns both
    /// </remarks>
    public override SyntaxNode VisitWithExpression(WithExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (WithExpressionSyntax)base.VisitWithExpression(node);

        if (node == null)
        {
            return null;
        }

        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.Initializer.OpenBraceToken, static (owner, token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
        node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.Initializer.OpenBraceToken);

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitAnonymousObjectCreationExpression(AnonymousObjectCreationExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (AnonymousObjectCreationExpressionSyntax)base.VisitAnonymousObjectCreationExpression(node);

        if (node == null)
        {
            return null;
        }

        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node, static creation => creation.Initializers, _context.EndOfLine);

        if (node.Initializers.Count > 1)
        {
            node = EnsureElementsOnSeparateLines(node, static creation => creation.Initializers);
        }

        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.OpenBraceToken, (owner, token) => owner.WithOpenBraceToken(token));
        node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.OpenBraceToken);
        node = _gapNormalizer.NormalizeGapBeforeToken(node, node.CloseBraceToken);

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitCollectionExpression(CollectionExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (CollectionExpressionSyntax)base.VisitCollectionExpression(node);

        if (node == null)
        {
            return null;
        }

        return LayOutDelimitedList(node,
                                   static collection => collection.Elements,
                                   static collection => collection.OpenBracketToken,
                                   static collection => collection.CloseBracketToken,
                                   static (collection, token) => collection.WithCloseBracketToken(token));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitListPattern(ListPatternSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ListPatternSyntax)base.VisitListPattern(node);

        if (node == null)
        {
            return null;
        }

        return LayOutDelimitedList(node,
                                   static pattern => pattern.Patterns,
                                   static pattern => pattern.OpenBracketToken,
                                   static pattern => pattern.CloseBracketToken,
                                   static (pattern, token) => pattern.WithCloseBracketToken(token));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitRecursivePattern(RecursivePatternSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        // A pattern a case label introduces keeps its open brace on the line it is written on (FMT-BREAK-022). This is
        // determined before the rewrite because the parent is unreachable once the node is rebuilt
        var keepOpenBraceInline = PatternLineStartUtilities.IsIntroducedByCaseLabel(node, _context.RootConstruct);

        node = (RecursivePatternSyntax)base.VisitRecursivePattern(node);

        if (node == null)
        {
            return null;
        }

        if (node.PositionalPatternClause != null)
        {
            node = LayOutPositionalClause(node);
        }

        var propertyClause = node.PropertyPatternClause;

        if (propertyClause == null)
        {
            return node;
        }

        propertyClause = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(propertyClause, static clause => clause.Subpatterns, _context.EndOfLine);
        node = node.WithPropertyPatternClause(propertyClause);

        if (LineBreakTriviaUtilities.SpansMultipleLines(propertyClause.OpenBraceToken, propertyClause.CloseBraceToken) == false)
        {
            return node;
        }

        if (propertyClause.Subpatterns.Count > 1)
        {
            var updatedClause = EnsureElementsOnSeparateLines(propertyClause, static clause => clause.Subpatterns);

            node = node.WithPropertyPatternClause(updatedClause);
        }

        if (keepOpenBraceInline == false)
        {
            node = EnsureOpenBraceOnOwnLine(node);
        }

        node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.PropertyPatternClause.OpenBraceToken);
        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.PropertyPatternClause.CloseBraceToken, static (owner, token) => owner.WithPropertyPatternClause(owner.PropertyPatternClause.WithCloseBraceToken(token)));

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitParenthesizedPattern(ParenthesizedPatternSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ParenthesizedPatternSyntax)base.VisitParenthesizedPattern(node);

        if (node == null)
        {
            return null;
        }

        if (LineBreakTriviaUtilities.SpansMultipleLines(node.OpenParenToken, node.CloseParenToken) == false)
        {
            return node;
        }

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(node.OpenParenToken) == false)
        {
            node = LineBreakTriviaUtilities.MoveTokenToNewLine(node, node.OpenParenToken, _context.EndOfLine);
        }

        node = _bracePlacer.EnsureFirstContentOnNewLine(node, node.OpenParenToken);
        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.CloseParenToken, static (owner, token) => owner.WithCloseParenToken(token));

        return node;
    }

    #endregion // CSharpSyntaxVisitor
}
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
/// Applies line-break rules for initializer and object creation expressions, collection expressions, the arms of a switch
/// expression, and list, property, positional, and parenthesized patterns, including the move of a comma that starts a line
/// behind the element in front of it (FMT-BREAK-038) and the join of a positional pattern clause onto the line of its type (FMT-BREAK-043)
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
    /// Determines whether an initializer is a collection initializer on the right of an assignment. The formatting root
    /// has no parent, so for the root the facts the entry point captured from the document answer instead. This is the
    /// check the entry point captures the root fact with; the layout of an initializer inside the tree is decided by
    /// <see cref="IsAssignedInitializer"/>, which holds for every kind of initializer on the right of an assignment
    /// </summary>
    /// <param name="node">The initializer, as it entered the rewriter</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <returns><see langword="true"/> if the initializer is an assigned collection initializer</returns>
    internal static bool IsAssignedCollectionInitializer(InitializerExpressionSyntax node, RootConstructs rootConstruct)
    {
        return node.IsKind(SyntaxKind.CollectionInitializerExpression)
               && (node.Parent is AssignmentExpressionSyntax
                   || rootConstruct.IsRootIn(node, RootConstructs.AssignedCollectionInitializer));
    }

    /// <summary>
    /// Determines whether an initializer stands on the right of an assignment, so that its opening brace stays on the
    /// assignment's line, where the assignment's line-break rules put it (FMT-BREAK-016). Inside the tree this holds for
    /// every kind of initializer, whatever it holds — elements, members, entries through an index, or nothing. The
    /// formatting root has no parent, so for the root only the root fact the entry point captured answers, and that fact
    /// recognizes only a collection initializer (<see cref="IsAssignedCollectionInitializer"/>)
    /// </summary>
    /// <param name="node">The initializer, as it entered the rewriter</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <returns><see langword="true"/> if the initializer is the right operand of an assignment</returns>
    private static bool IsAssignedInitializer(InitializerExpressionSyntax node, RootConstructs rootConstruct)
    {
        return node.Parent is AssignmentExpressionSyntax
               || IsAssignedCollectionInitializer(node, rootConstruct);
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
    /// Lays out the delimiters of a construct that spans several lines (FMT-BREAK-022): its first content starts the line
    /// after the opening delimiter, and its closing delimiter starts a line of its own. The caller has checked that the
    /// delimiters do not stand on one line. This is the one implementation of those two steps, for every delimited list
    /// (<see cref="LayOutDelimitedList{TNode, TElement}"/>) and for the parenthesized pattern
    /// </summary>
    /// <typeparam name="TNode">The construct's syntax node type</typeparam>
    /// <param name="node">The construct</param>
    /// <param name="getOpenToken">Selects the opening delimiter from the current node</param>
    /// <param name="getCloseToken">Selects the closing delimiter from the current node</param>
    /// <param name="withCloseToken">Replaces the closing delimiter on the node</param>
    /// <returns>The construct with its delimiters laid out</returns>
    private TNode LayOutDelimiters<TNode>(TNode node,
                                          Func<TNode, SyntaxToken> getOpenToken,
                                          Func<TNode, SyntaxToken> getCloseToken,
                                          Func<TNode, SyntaxToken, TNode> withCloseToken)
        where TNode : SyntaxNode
    {
        node = _bracePlacer.EnsureFirstContentOnNewLine(node, getOpenToken(node));

        return _gapNormalizer.NormalizeGapBeforeOwnedToken(node, getCloseToken(node), withCloseToken);
    }

    /// <summary>
    /// Lays out a delimited list (FMT-BREAK-022): a comma that starts a line moves behind the element in front of it
    /// (FMT-BREAK-038), and a list that spans several lines gets every element on its own line, the first one on the line
    /// after the opening delimiter, and the closing delimiter on its own line. A list whose delimiters stand on one line keeps
    /// its layout. This is the one implementation of that layout for collection expressions, list patterns, positional and
    /// property pattern clauses, and complex element initializers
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

        return LayOutDelimiters(node, getOpenToken, getCloseToken, withCloseToken);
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
    /// <remarks>
    /// The opening brace of an initializer on the right of an assignment stays where the assignment's line-break rules put
    /// it, on the line of the <c>=</c> (FMT-BREAK-016); every other initializer that is not an array initializer or a complex
    /// element initializer gets its opening brace on a line of its own (FMT-BREAK-021). Either way its elements start lines of
    /// their own, and its closing brace is placed by the same step as every other initializer's, the gap normalizer, which puts
    /// the line break in front of the brace and so keeps a comment that trailed the previous token on that token's line
    /// (FMT-BREAK-001, FMT-BREAK-021). A complex element initializer is a delimited list (FMT-BREAK-022); the line of its
    /// opening brace is decided by the enclosing collection initializer, which puts every element on a line of its own
    /// </remarks>
    public override SyntaxNode VisitInitializerExpression(InitializerExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var isAssignedInitializer = IsAssignedInitializer(node, _context.RootConstruct);

        node = (InitializerExpressionSyntax)base.VisitInitializerExpression(node);

        if (node == null)
        {
            return null;
        }

        if (node.IsKind(SyntaxKind.ComplexElementInitializerExpression))
        {
            return LayOutDelimitedList(node,
                                       static initializer => initializer.Expressions,
                                       static initializer => initializer.OpenBraceToken,
                                       static initializer => initializer.CloseBraceToken,
                                       static (initializer, token) => initializer.WithCloseBraceToken(token));
        }

        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static initializer => initializer.Expressions,
                                                                                _context.EndOfLine);

        if (node.IsKind(SyntaxKind.ArrayInitializerExpression))
        {
            return node;
        }

        if (node.Expressions.Count > 1)
        {
            node = EnsureElementsOnSeparateLines(node, static initializer => initializer.Expressions);
        }

        if (isAssignedInitializer == false)
        {
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.OpenBraceToken, static (owner, token) => owner.WithOpenBraceToken(token));
        }

        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node, node.CloseBraceToken, static (owner, token) => owner.WithCloseBraceToken(token));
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
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node,
                                                               node.Initializer.OpenBraceToken,
                                                               static (owner,
                                                                       token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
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
            node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node,
                                                               node.Initializer.OpenBraceToken,
                                                               static (owner,
                                                                       token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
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

        node = _gapNormalizer.NormalizeGapBeforeOwnedToken(node,
                                                           node.Initializer.OpenBraceToken,
                                                           static (owner,
                                                                   token) => owner.WithInitializer(owner.Initializer.WithOpenBraceToken(token)));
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
    /// <remarks>
    /// A comma that starts a line between two arms, or behind the last arm, moves behind the arm in front of it
    /// (FMT-BREAK-038), and every arm then starts its own line (FMT-BREAK-060): the line break goes in front of the arm's
    /// first content, so the comma and a comment that trails it stay on the line on which the arm in front ends. An arm
    /// that already starts its own line keeps it. The braces of the switch expression are placed by
    /// <see cref="LineBreakBlockRewriter"/> (FMT-BREAK-008)
    /// </remarks>
    public override SyntaxNode VisitSwitchExpression(SwitchExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (SwitchExpressionSyntax)base.VisitSwitchExpression(node);

        if (node == null)
        {
            return null;
        }

        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static switchExpression => switchExpression.Arms,
                                                                                _context.EndOfLine);

        for (var armIndex = 1; armIndex < node.Arms.Count; armIndex++)
        {
            node = _gapNormalizer.NormalizeGapBeforeToken(node, node.Arms[armIndex].GetFirstToken());
        }

        return node;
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

        // A pattern a case label introduces, and a pattern that starts a slice's pattern (the slice's pattern or its left
        // operands through and/or), keep their open brace on the line it is written on (FMT-BREAK-022, FMT-BREAK-072). This is
        // determined before the rewrite because the parent is unreachable once the node is rebuilt
        var keepOpenBraceInline = PatternLineStartUtilities.KeepsOpeningDelimiterOnItsLine(node,
                                                                                           _context.RootConstruct.HasFlag(RootConstructs.CaseLabelPattern));

        node = (RecursivePatternSyntax)base.VisitRecursivePattern(node);

        if (node == null)
        {
            return null;
        }

        if (node.PositionalPatternClause != null)
        {
            node = LayOutPositionalClause(node);
        }

        if (node.PropertyPatternClause == null)
        {
            return node;
        }

        node = node.WithPropertyPatternClause(LayOutDelimitedList(node.PropertyPatternClause,
                                                                  static clause => clause.Subpatterns,
                                                                  static clause => clause.OpenBraceToken,
                                                                  static clause => clause.CloseBraceToken,
                                                                  static (clause, token) => clause.WithCloseBraceToken(token)));

        // The token in front of the opening brace lies outside the clause, so the brace is placed on the pattern; the
        // layout of the clause adds line breaks only, so a clause that spans several lines still does
        if (keepOpenBraceInline == false
            && LineBreakTriviaUtilities.SpansMultipleLines(node.PropertyPatternClause.OpenBraceToken, node.PropertyPatternClause.CloseBraceToken))
        {
            node = EnsureOpenBraceOnOwnLine(node);
        }

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitParenthesizedPattern(ParenthesizedPatternSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        // A pattern a case label introduces, and a pattern that starts a slice's pattern (the slice's pattern or its left
        // operands through and/or), keep their open parenthesis on the line it is written on (FMT-BREAK-022, FMT-BREAK-072). This is
        // determined before the rewrite because the parent is unreachable once the node is rebuilt
        var keepOpenParenInline = PatternLineStartUtilities.KeepsOpeningDelimiterOnItsLine(node,
                                                                                           _context.RootConstruct.HasFlag(RootConstructs.CaseLabelPattern));

        node = (ParenthesizedPatternSyntax)base.VisitParenthesizedPattern(node);

        if (node == null)
        {
            return null;
        }

        if (LineBreakTriviaUtilities.SpansMultipleLines(node.OpenParenToken, node.CloseParenToken) == false)
        {
            return node;
        }

        if (keepOpenParenInline == false
            && LineBreakTriviaUtilities.HasLeadingEndOfLine(node.OpenParenToken) == false)
        {
            node = LineBreakTriviaUtilities.MoveTokenToNewLine(node, node.OpenParenToken, _context.EndOfLine);
        }

        return LayOutDelimiters(node,
                                static pattern => pattern.OpenParenToken,
                                static pattern => pattern.CloseParenToken,
                                static (pattern, token) => pattern.WithCloseParenToken(token));
    }

    #endregion // CSharpSyntaxVisitor
}
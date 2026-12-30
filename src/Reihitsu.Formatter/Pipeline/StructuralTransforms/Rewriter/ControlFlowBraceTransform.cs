using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Inserts the missing braces of the unbraced bodies of <c>if</c>, <c>else</c>, <c>while</c>, <c>for</c>, <c>foreach</c>,
/// <c>using</c>, <c>lock</c>, <c>fixed</c>, and <c>do</c> statements (FMT-STRUCT-001)
/// </summary>
internal sealed class ControlFlowBraceTransform : KeptPartSkippingRewriter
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

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public ControlFlowBraceTransform(FormattingContext context,
                                     CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Wraps a statement in a block. The block's braces carry only the separators the text needs to parse
    /// back to the block and to hold no shape the formatter refuses (FMT-STRUCT-026): a line break behind the
    /// opening brace when a comment leads the statement, a line break at the end of the statement's trailing trivia when it
    /// ends without one behind a single-line comment or behind a comment that spans several lines (FMT-UNSUP-005), and a line
    /// break behind the closing brace when a comment or a directive leads the token that follows it. The statement keeps the
    /// comments around it together with the whitespace and line breaks the author wrote in front of and between them
    /// </summary>
    /// <param name="statement">The statement to wrap</param>
    /// <param name="nextToken">The token that follows the inserted closing brace, read from the original tree, whose leading trivia decides whether the closing brace needs a line break behind it; <see langword="default"/> when another inserted closing brace follows it</param>
    /// <param name="endOfLine">The end-of-line sequence of a separator line break</param>
    /// <returns>The block that holds the statement</returns>
    private static BlockSyntax WrapWithBraces(StatementSyntax statement,
                                              SyntaxToken nextToken,
                                              string endOfLine)
    {
        // The statement carries its comments as written; the later phases lay out the line breaks in front of the first
        // comment's line, and the closing brace starts a new line exactly when the author ended the statement's line or a
        // comment at its end needs the line break
        var leadingTrivia = BlockWrapTriviaUtilities.GetCarriedLeadingTrivia(statement.GetLeadingTrivia(), keepBlankLinesAboveFirstComment: false);
        var normalizedStatement = statement.WithLeadingTrivia(leadingTrivia)
                                           .WithTrailingTrivia(BlockWrapTriviaUtilities.GetCarriedTrailingTrivia(statement.GetTrailingTrivia(),
                                                                                                                 SyntaxFactory.EndOfLine(endOfLine),
                                                                                                                 endsLine: false));

        // A comment behind the opening brace on its line would trail the brace once the text is parsed again, so the
        // brace's line ends in front of the statement's first comment
        var openBraceTrailingTrivia = leadingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia)
                                          ? SyntaxFactory.TriviaList(SyntaxFactory.EndOfLine(endOfLine))
                                          : default;

        // The comment or directive in front of the next token starts its line in the original text; behind the closing
        // brace on its line, a comment would trail the brace and a directive would not start a line
        var closeBraceTrailingTrivia = StartsWithCommentOrDirective(nextToken.LeadingTrivia)
                                           ? SyntaxFactory.TriviaList(SyntaxFactory.EndOfLine(endOfLine))
                                           : default;

        // The braces are built with explicit trivia, so they carry no elastic trivia (FMT-STRUCT-026)
        return SyntaxFactory.Block(SyntaxFactory.Token(default, SyntaxKind.OpenBraceToken, openBraceTrailingTrivia),
                                   SyntaxFactory.SingletonList(normalizedStatement),
                                   SyntaxFactory.Token(default, SyntaxKind.CloseBraceToken, closeBraceTrailingTrivia));
    }

    /// <summary>
    /// Determines whether a body stays unbraced because an interpolation that contains it
    /// cannot hold a line break in the language version and holds a documentation comment anywhere between its braces
    /// (FMT-BREAK-044). Such a comment can lead a token on the line, and the separator in front of it would be a line break
    /// (FMT-STRUCT-026), so the whole interpolation is refused instead of deciding each brace. An interpolation that holds the
    /// comment and stands inside one that cannot hold a line break counts as well, since that one holds the comment too
    /// </summary>
    /// <param name="body">The body of the original tree</param>
    /// <param name="languageVersion">Effective language version the code is compiled with</param>
    /// <returns><see langword="true"/> if the body stays unbraced; otherwise, <see langword="false"/></returns>
    private static bool IsInSingleLineInterpolationWithDocumentationComment(StatementSyntax body, LanguageVersion languageVersion)
    {
        return StringInterpolationUtilities.IsInsideSingleLineInterpolation(body, languageVersion)
               && body.Ancestors()
                      .OfType<InterpolationSyntax>()
                      .Any(interpolation => interpolation.DescendantTrivia().Any(SyntaxTriviaUtilities.IsDocumentationCommentTrivia)
                                            && StringInterpolationUtilities.IsInsideSingleLineInterpolation(interpolation, languageVersion));
    }

    /// <summary>
    /// Determines whether a comment, a directive, or disabled text is the first trivia on the line a leading trivia list
    /// starts on, in front of any line break
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the token that follows the braced statement</param>
    /// <returns><see langword="true"/> if the first trivia other than whitespace, in front of any line break, is a comment, a directive, or disabled text; otherwise, <see langword="false"/></returns>
    private static bool StartsWithCommentOrDirective(SyntaxTriviaList leadingTrivia)
    {
        foreach (var trivia in leadingTrivia)
        {
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                   || SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia(trivia);
        }

        return false;
    }

    /// <summary>
    /// Determines whether a <c>while (…) ;</c> can be the footer of a <c>do</c> in another build, because a conditional directive
    /// stands directly in front of it or in the statement in front of it. Where that statement is a <c>while (…) ;</c> as well, it
    /// can be the footer of a nested <c>do</c>, so the statement in front of it is read too (FMT-STRUCT-003)
    /// </summary>
    /// <param name="whileStatement">The statement of the original tree, whose body is an empty statement and holds no conditional directive, like its header</param>
    /// <returns><see langword="true"/> if such a directive stands there; otherwise, <see langword="false"/></returns>
    private static bool CanBeFooterOfDo(WhileStatementSyntax whileStatement)
    {
        StatementSyntax statement = whileStatement;

        while (statement != null)
        {
            if (ContainsConditionalDirective(statement, statement.FullSpan))
            {
                return true;
            }

            statement = statement is WhileStatementSyntax { Statement: EmptyStatementSyntax }
                            ? GetStatementInFront(statement)
                            : null;
        }

        return false;
    }

    /// <summary>
    /// Gets the outermost statement that ends with the token in front of another statement
    /// </summary>
    /// <param name="statement">The statement of the original tree</param>
    /// <returns>The statement in front, or <see langword="null"/> when none ends there</returns>
    private static StatementSyntax GetStatementInFront(StatementSyntax statement)
    {
        var previousToken = statement.GetFirstToken().GetPreviousToken();

        return previousToken.Parent
                            ?.AncestorsAndSelf()
                            .TakeWhile(node => node.Span.End == previousToken.Span.End)
                            .OfType<StatementSyntax>()
                            .LastOrDefault();
    }

    /// <summary>
    /// Determines whether a conditional directive stands in a span of a node. A node without any directive is not searched
    /// </summary>
    /// <param name="node">The node of the original tree</param>
    /// <param name="span">The span of the node to search</param>
    /// <returns><see langword="true"/> if the span holds a conditional directive; otherwise, <see langword="false"/></returns>
    private static bool ContainsConditionalDirective(SyntaxNode node, TextSpan span)
    {
        return node.ContainsDirectives
               && SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary(node, span);
    }

    /// <summary>
    /// Determines whether a body ends in a statement that code behind it can continue: an <c>if</c> without <c>else</c>, or a
    /// <c>try</c>, which is the body or lies in it and ends with the body's last token (FMT-STRUCT-003)
    /// </summary>
    /// <param name="body">The body of the original tree</param>
    /// <returns><see langword="true"/> if the body ends in such a statement; otherwise, <see langword="false"/></returns>
    private static bool EndsInContinuableStatement(StatementSyntax body)
    {
        // Every node between the last token and the body ends with that token
        return body.GetLastToken()
                   .Parent
                   .AncestorsAndSelf()
                   .TakeWhile(node => node != body.Parent)
                   .Any(static node => node is IfStatementSyntax { Else: null } or TryStatementSyntax);
    }

    /// <summary>
    /// Determines whether the body of a statement or an <c>else</c> gets braces. A block needs none, and the <c>if</c> of an
    /// <c>else if</c> stays in its chain (FMT-STRUCT-001). A preprocessor directive or disabled text in the
    /// statement's trivia would be discarded or end up on a line the directive does not own (what the wrap carries is
    /// owned by <c>BlockWrapTriviaUtilities</c>), silently changing which code compiles under which configuration, so
    /// such a statement stays unbraced. A conditional directive marks a place where another build has other code, so the
    /// statement also stays unbraced where the braces could change that build: behind a header with such a directive, with one
    /// inside the statement, in front of an <c>#if</c> when the statement ends in one that code there can continue, and as the
    /// <c>;</c> of a <c>while</c> that can be the footer of a <c>do</c>. What a conditional group contains is not read
    /// (FMT-STRUCT-003)
    /// </summary>
    /// <param name="statement">The body of the original tree</param>
    /// <returns><see langword="true"/> if the statement is wrapped in braces; otherwise, <see langword="false"/></returns>
    private bool CanWrap(StatementSyntax statement)
    {
        return statement is not BlockSyntax
               && statement is not IfStatementSyntax { Parent: ElseClauseSyntax }
               && statement.GetLeadingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia) == false
               && statement.GetTrailingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia) == false
               && ContainsConditionalDirective(statement.Parent,
                                               TextSpan.FromBounds(statement.Parent.GetFirstToken().Span.End, statement.Span.End)) == false
               && (IsFollowedByIfDirective(statement) == false || EndsInContinuableStatement(statement) == false)
               && (statement is not EmptyStatementSyntax
                   || statement.Parent is not WhileStatementSyntax whileStatement
                   || CanBeFooterOfDo(whileStatement) == false);
    }

    /// <summary>
    /// Determines whether an <c>#if</c> stands directly behind a body. Where the tree's root ends with the body, the fact about
    /// its document decides
    /// </summary>
    /// <param name="body">The body of the original tree</param>
    /// <returns><see langword="true"/> if an <c>#if</c> stands there; otherwise, <see langword="false"/></returns>
    private bool IsFollowedByIfDirective(StatementSyntax body)
    {
        var nextToken = body.GetLastToken().GetNextToken(includeZeroWidth: true);

        return nextToken.IsKind(SyntaxKind.None)
                   ? _context.IsRootFollowedByIfDirective
                   : ReihitsuFormatterHelpers.StartsConditionalGroup(nextToken);
    }

    /// <summary>
    /// Gets the token that follows a body once the transform has braced the bodies around it, read from the original tree:
    /// the <c>else</c> keyword behind an <c>if</c> body, the <c>while</c> keyword behind a <c>do</c> body, or the token
    /// behind the whole statement that owns the body
    /// </summary>
    /// <param name="body">The body of the original tree</param>
    /// <returns>The token that follows the body, or <see langword="default"/> when an inserted closing brace follows it</returns>
    private SyntaxToken GetTokenBehindBody(StatementSyntax body)
    {
        return body.Parent switch
               {
                   IfStatementSyntax { Else: not null } ifStatement => ifStatement.Else.ElseKeyword,
                   DoStatementSyntax doStatement => doStatement.WhileKeyword,
                   ElseClauseSyntax { Parent: IfStatementSyntax ifStatement } => GetTokenBehindOwner(ifStatement),
                   StatementSyntax owner => GetTokenBehindOwner(owner),
                   _ => body.GetLastToken().GetNextToken(includeZeroWidth: true)
               };
    }

    /// <summary>
    /// Gets the token that follows a statement that owns a body, once the transform has braced the bodies around it, read
    /// from the original tree. A statement that is itself a body is followed by its own inserted closing brace when it gets
    /// braces, and otherwise, as the <c>if</c> of an <c>else if</c>, by what follows that body. The method recurses once per
    /// surrounding body without braces, so it checks the execution stack on every level: an <c>else if</c> ladder too long
    /// for the stack throws a catchable <see cref="InsufficientExecutionStackException"/> instead of terminating the process
    /// </summary>
    /// <param name="owner">The statement of the original tree that owns a body</param>
    /// <returns>The token that follows the statement, or <see langword="default"/> when an inserted closing brace follows it</returns>
    private SyntaxToken GetTokenBehindOwner(StatementSyntax owner)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        // A statement of a block or behind a label is not a body; every other statement or else clause owns the statement in it
        if (owner.Parent is not (ElseClauseSyntax or (StatementSyntax and not BlockSyntax and not LabeledStatementSyntax)))
        {
            return owner.GetLastToken().GetNextToken(includeZeroWidth: true);
        }

        return CanWrap(owner)
                   ? default
                   : GetTokenBehindBody(owner);
    }

    /// <summary>
    /// Braces the body of a statement or an <c>else</c> unless it stays unbraced. Whether it does, and which token follows
    /// the inserted closing brace, is read from the original tree, because the visited body is detached from it. In an
    /// interpolation that cannot hold a line break and holds a documentation comment, no body is braced, at any depth
    /// (FMT-BREAK-044), and neither is a body that belongs to a part that keeps its code in the layout-only mode, also where
    /// the part is a run of the target's own tokens, such as the header of the target (FMT-PIPE-035)
    /// </summary>
    /// <param name="body">The body of the original tree</param>
    /// <param name="visitedBody">The same body with the bodies inside it already braced</param>
    /// <returns>The braced body, or <paramref name="visitedBody"/> when it stays as it is</returns>
    private StatementSyntax BraceBody(StatementSyntax body, StatementSyntax visitedBody)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        if (CanWrap(body) == false
            || KeptParts.IsInKeptNode(body)
            || IsInSingleLineInterpolationWithDocumentationComment(body, _context.LanguageVersion))
        {
            return visitedBody;
        }

        return WrapWithBraces(visitedBody, GetTokenBehindBody(body), _context.EndOfLine);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitIfStatement(IfStatementSyntax node)
    {
        var visited = (IfStatementSyntax)base.VisitIfStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitElseClause(ElseClauseSyntax node)
    {
        var visited = (ElseClauseSyntax)base.VisitElseClause(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitWhileStatement(WhileStatementSyntax node)
    {
        var visited = (WhileStatementSyntax)base.VisitWhileStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitDoStatement(DoStatementSyntax node)
    {
        var visited = (DoStatementSyntax)base.VisitDoStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitForStatement(ForStatementSyntax node)
    {
        var visited = (ForStatementSyntax)base.VisitForStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitForEachStatement(ForEachStatementSyntax node)
    {
        var visited = (ForEachStatementSyntax)base.VisitForEachStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitForEachVariableStatement(ForEachVariableStatementSyntax node)
    {
        var visited = (ForEachVariableStatementSyntax)base.VisitForEachVariableStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitUsingStatement(UsingStatementSyntax node)
    {
        var visited = (UsingStatementSyntax)base.VisitUsingStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitLockStatement(LockStatementSyntax node)
    {
        var visited = (LockStatementSyntax)base.VisitLockStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitFixedStatement(FixedStatementSyntax node)
    {
        var visited = (FixedStatementSyntax)base.VisitFixedStatement(node);

        return visited.WithStatement(BraceBody(node.Statement, visited.Statement));
    }

    #endregion // CSharpSyntaxVisitor
}
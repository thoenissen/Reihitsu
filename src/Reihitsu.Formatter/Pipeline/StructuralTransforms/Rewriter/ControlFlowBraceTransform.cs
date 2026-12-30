using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;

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
    /// Determines whether disabled text of a conditional group that starts behind a token stands there, with no code outside such
    /// groups in between. Disabled text in a later branch of a group that starts in front of the token does not count, because no
    /// build holds both. Where a node-level root ends first, the given fact about its document decides, and a group still open there
    /// counts, because its later branches lie outside the root
    /// </summary>
    /// <param name="lastToken">The last token of the code whose surroundings are read</param>
    /// <param name="isRootFollowed">What this method gives for the last token of the tree's root in its document</param>
    /// <returns><see langword="true"/> if such disabled text stands behind the token; otherwise, <see langword="false"/></returns>
    public static bool IsFollowedByDisabledTextOfLaterGroup(SyntaxToken lastToken, bool isRootFollowed)
    {
        var root = lastToken.SyntaxTree.GetRoot();
        var openGroups = 0;
        var isInOtherBranch = false;

        // One enumeration keeps the cost linear in the tokens read; asking each token for the next one searches its siblings again
        foreach (var token in root.DescendantTokens(TextSpan.FromBounds(lastToken.FullSpan.End, root.FullSpan.End)))
        {
            foreach (var trivia in token.LeadingTrivia)
            {
                switch (trivia.Kind())
                {
                    case SyntaxKind.IfDirectiveTrivia:
                        {
                            openGroups++;
                        }
                        break;

                    case SyntaxKind.ElifDirectiveTrivia or SyntaxKind.ElseDirectiveTrivia when openGroups == 0:
                        {
                            isInOtherBranch = true;
                        }
                        break;

                    case SyntaxKind.EndIfDirectiveTrivia when openGroups == 0:
                        {
                            isInOtherBranch = false;
                        }
                        break;

                    case SyntaxKind.EndIfDirectiveTrivia:
                        {
                            openGroups--;
                        }
                        break;

                    case SyntaxKind.DisabledTextTrivia when isInOtherBranch == false:
                        {
                            return true;
                        }
                }
            }

            if (openGroups == 0)
            {
                return false;
            }
        }

        return isRootFollowed || openGroups > 0;
    }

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
    /// Determines whether a body holds disabled text that can end it in front of its last token in another build: every
    /// statement ends with a semicolon or a closing brace, so the text counts when it contains one of the two characters and
    /// stands outside every pair of braces inside the body. What the text means is not read (FMT-STRUCT-003)
    /// </summary>
    /// <param name="body">The body of the original tree, with no disabled text in front of its first token</param>
    /// <returns><see langword="true"/> if the body holds such disabled text; otherwise, <see langword="false"/></returns>
    private static bool ContainsDisabledTextThatCanEndIt(StatementSyntax body)
    {
        if (body.ContainsDirectives == false)
        {
            return false;
        }

        var openBraces = 0;

        foreach (var token in body.DescendantTokens())
        {
            if (openBraces == 0
                && token.LeadingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                                                            && trivia.ToString().IndexOfAny([';', '}']) >= 0))
            {
                return true;
            }

            if (token.IsKind(SyntaxKind.OpenBraceToken))
            {
                openBraces++;
            }
            else if (token.IsKind(SyntaxKind.CloseBraceToken))
            {
                openBraces--;
            }
        }

        return false;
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
    /// such a statement stays unbraced. A conditional directive between two of the statement's tokens whose group does not
    /// lie wholly inside the statement would leave one of the braces in one branch only, so such a statement
    /// stays unbraced as well. So does a statement that disabled text can end earlier or continue behind its end, because the
    /// braces would change what belongs to it in the build that compiles that text (FMT-STRUCT-003)
    /// </summary>
    /// <param name="statement">The body of the original tree</param>
    /// <returns><see langword="true"/> if the statement is wrapped in braces; otherwise, <see langword="false"/></returns>
    private bool CanWrap(StatementSyntax statement)
    {
        return statement is not BlockSyntax
               && statement is not IfStatementSyntax { Parent: ElseClauseSyntax }
               && statement.GetLeadingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia) == false
               && statement.GetTrailingTrivia().Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia) == false
               && SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives(statement, statement.Span) == false
               && ContainsDisabledTextThatCanEndIt(statement) == false
               && (IsFollowedByDisabledTextOfLaterGroup(statement.GetLastToken(), _context.IsRootFollowedByDisabledTextOfLaterGroup) == false
                   || EndsInContinuableStatement(statement) == false);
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
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for ternary conditional operator placement
/// </summary>
/// <remarks>
/// The phase runs it twice. The first run spreads only a conditional that holds a nested conditional (FMT-BREAK-018), which
/// is spread however it is written, before the initializer and list rewriters, so a list or an initializer whose element holds
/// one is decided on the lines the spread conditional takes (FMT-BREAK-013, FMT-BREAK-022). The second run spreads every
/// conditional that spans several lines too; it runs after the joins, binary-operator, and chain rewriters, so a conditional is
/// judged on the lines they leave
/// </remarks>
internal sealed class TernaryLineBreakRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// Whether this run spreads only a conditional that holds a nested conditional, and leaves one that only spans several
    /// lines to the later run
    /// </summary>
    private readonly bool _spreadsOnlyNestedConditionals;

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
    /// <param name="spreadsOnlyNestedConditionals">Whether this run spreads only a conditional that holds a nested conditional, and leaves one that only spans several lines to the later run</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public TernaryLineBreakRewriter(FormattingContext context,
                                    bool spreadsOnlyNestedConditionals,
                                    CancellationToken cancellationToken)
    {
        _context = context;
        _spreadsOnlyNestedConditionals = spreadsOnlyNestedConditionals;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Strips a branch's first token of its leading end-of-line and whitespace trivia so it joins the operator's line, and
    /// writes the minimal separator between the operator and the branch (FMT-BREAK-031) — shared by the <c>?</c> and
    /// <c>:</c> joins so both branches land on the operator's line the same way. The spaces of the joined gap are the
    /// horizontal-spacing phase's
    /// </summary>
    /// <param name="operatorToken">The <c>?</c> or <c>:</c> the branch moves behind</param>
    /// <param name="branchFirstToken">The first token of the branch being moved onto the operator's line</param>
    /// <returns>The token with its leading trivia rebuilt for same-line placement</returns>
    private static SyntaxToken MoveTokenOntoOperatorLine(SyntaxToken operatorToken, SyntaxToken branchFirstToken)
    {
        var newToken = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(branchFirstToken);

        return newToken.WithLeadingTrivia(LineBreakTriviaUtilities.CreateJoinSeparator(operatorToken, branchFirstToken)
                                                                  .AddRange(newToken.LeadingTrivia));
    }

    /// <summary>
    /// Gets the conditional a branch holds as a nested conditional (FMT-BREAK-018): the branch itself, once the parenthesized
    /// expressions that wrap it are taken away, when that is a conditional expression. A conditional anywhere else inside the
    /// branch — in an operand, an argument, or a lambda body — is not nested in it
    /// </summary>
    /// <param name="branch">The true or the false branch of a conditional expression</param>
    /// <returns>The nested conditional, or <see langword="null"/> when the branch holds none</returns>
    private static ConditionalExpressionSyntax GetNestedConditional(ExpressionSyntax branch)
    {
        while (branch is ParenthesizedExpressionSyntax parenthesized)
        {
            branch = parenthesized.Expression;
        }

        return branch as ConditionalExpressionSyntax;
    }

    /// <summary>
    /// Determines whether a branch of the conditional holds a nested conditional (<see cref="GetNestedConditional"/>)
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <returns><see langword="true"/> if the true or the false branch holds a nested conditional; otherwise, <see langword="false"/></returns>
    private static bool HasNestedConditional(ConditionalExpressionSyntax node)
    {
        return GetNestedConditional(node.WhenTrue) != null
               || GetNestedConditional(node.WhenFalse) != null;
    }

    /// <summary>
    /// Normalizes ternary operator placement. A conditional is broken across lines when it contains a nested conditional
    /// or, outside the run that spreads only nested conditionals, already spans multiple lines, so that the outer and every
    /// nested conditional are formatted consistently regardless of how the input was wrapped. The nested check comes first:
    /// it is constant work, while the line check measures the rewritten node's text, which would cost every level of a deep
    /// chain the size of the chain below it
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <returns>The conditional expression with ternary operators on new lines</returns>
    private ConditionalExpressionSyntax NormalizeTernaryOperatorPosition(ConditionalExpressionSyntax node)
    {
        if (HasNestedConditional(node) == false
            && (_spreadsOnlyNestedConditionals
                || LineBreakDetection.IsMultiLine(node) == false))
        {
            return node;
        }

        return BreakOperatorsOntoOwnLines(node);
    }

    /// <summary>
    /// Places each <c>?</c> and <c>:</c> token of the conditional onto its own line and breaks a nested conditional in a
    /// branch, also one in parentheses, even when the input kept it on a single line. The rewriter visits conditionals
    /// bottom-up, so a nested conditional that holds a nested conditional of its own has already been broken by its own
    /// visit; only a nested conditional without one still needs breaking here. Descending no further keeps the work per
    /// conditional constant, so a deep chain costs time in proportion to its depth
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <returns>The conditional expression with every operator on its own line</returns>
    private ConditionalExpressionSyntax BreakOperatorsOntoOwnLines(ConditionalExpressionSyntax node)
    {
        node = NormalizeQuestionTokenPosition(node);
        node = NormalizeColonTokenPosition(node);
        node = node.WithWhenTrue(BreakNestedConditional(node.WhenTrue));

        return node.WithWhenFalse(BreakNestedConditional(node.WhenFalse));
    }

    /// <summary>
    /// Breaks the nested conditional a branch holds (<see cref="GetNestedConditional"/>) when it holds no nested conditional
    /// of its own, rebuilding the parenthesized expressions that wrap it
    /// </summary>
    /// <param name="branch">The true or the false branch of a conditional expression</param>
    /// <returns>The branch with its nested conditional broken, or the branch itself when there is nothing to break</returns>
    private ExpressionSyntax BreakNestedConditional(ExpressionSyntax branch)
    {
        switch (branch)
        {
            case ParenthesizedExpressionSyntax parenthesized:
                {
                    var expression = BreakNestedConditional(parenthesized.Expression);

                    return expression == parenthesized.Expression
                               ? parenthesized
                               : parenthesized.WithExpression(expression);
                }

            case ConditionalExpressionSyntax nested when HasNestedConditional(nested) == false:
                {
                    return BreakOperatorsOntoOwnLines(nested);
                }

            default:
                {
                    return branch;
                }
        }
    }

    /// <summary>
    /// Normalizes placement of the <c>?</c> token in a ternary expression
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <returns>The updated conditional expression</returns>
    private ConditionalExpressionSyntax NormalizeQuestionTokenPosition(ConditionalExpressionSyntax node)
    {
        var questionToken = node.QuestionToken;

        if (LineBreakTriviaUtilities.HasTrailingEndOfLine(questionToken))
        {
            return MoveQuestionTokenToNextLine(node, questionToken);
        }

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(questionToken))
        {
            return node;
        }

        return node.WithQuestionToken(LineBreakTriviaUtilities.PrependEndOfLine(questionToken, _context.EndOfLine));
    }

    /// <summary>
    /// Moves the ternary <c>?</c> token from line-end position to line-start position. A line break that already separates
    /// the condition from the <c>?</c> stays the gap's only one (FMT-BREAK-030)
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <param name="questionToken">The question mark token</param>
    /// <returns>The updated conditional expression</returns>
    private ConditionalExpressionSyntax MoveQuestionTokenToNextLine(ConditionalExpressionSyntax node,
                                                                    SyntaxToken questionToken)
    {
        var conditionLastToken = node.Condition.GetLastToken();

        var newQuestionTrailing = LineBreakTriviaUtilities.RemoveTrailingWhitespace(LineBreakTriviaUtilities.RemoveTrailingEndOfLineTrivia(questionToken.TrailingTrivia));
        var newConditionTrailing = LineBreakTriviaUtilities.EndLineInFrontOf(conditionLastToken, questionToken, _context.EndOfLine);
        var newConditionLastToken = conditionLastToken.WithTrailingTrivia(newConditionTrailing);
        var newQuestionToken = questionToken.WithTrailingTrivia(newQuestionTrailing);
        var whenTrueFirstToken = node.WhenTrue.GetFirstToken();
        var newWhenTrueFirstToken = MoveTokenOntoOperatorLine(questionToken, whenTrueFirstToken);

        return node.ReplaceTokens([conditionLastToken, questionToken, whenTrueFirstToken],
                                  (original, _) =>
                                  {
                                      if (original == conditionLastToken)
                                      {
                                          return newConditionLastToken;
                                      }

                                      if (original == questionToken)
                                      {
                                          return newQuestionToken;
                                      }

                                      return newWhenTrueFirstToken;
                                  });
    }

    /// <summary>
    /// Normalizes placement of the <c>:</c> token in a ternary expression. When the <c>:</c> ends its line, it moves to the
    /// start of the next line, and a line break that already separates the true branch from it stays the gap's only one
    /// (FMT-BREAK-030)
    /// </summary>
    /// <param name="node">The conditional expression node</param>
    /// <returns>The updated conditional expression</returns>
    private ConditionalExpressionSyntax NormalizeColonTokenPosition(ConditionalExpressionSyntax node)
    {
        var colonToken = node.ColonToken;

        if (LineBreakTriviaUtilities.HasTrailingEndOfLine(colonToken))
        {
            var whenTrueLastToken = node.WhenTrue.GetLastToken();
            var newColonTrailing = LineBreakTriviaUtilities.RemoveTrailingWhitespace(LineBreakTriviaUtilities.RemoveTrailingEndOfLineTrivia(colonToken.TrailingTrivia));
            var newWhenTrueTrailing = LineBreakTriviaUtilities.EndLineInFrontOf(whenTrueLastToken, colonToken, _context.EndOfLine);
            var newWhenTrueLastToken = whenTrueLastToken.WithTrailingTrivia(newWhenTrueTrailing);
            var newColonToken = colonToken.WithTrailingTrivia(newColonTrailing);
            var whenFalseFirstToken = node.WhenFalse.GetFirstToken();
            var newWhenFalseFirstToken = MoveTokenOntoOperatorLine(colonToken, whenFalseFirstToken);

            return node.ReplaceTokens([whenTrueLastToken, colonToken, whenFalseFirstToken],
                                      (original, _) =>
                                      {
                                          if (original == whenTrueLastToken)
                                          {
                                              return newWhenTrueLastToken;
                                          }

                                          if (original == colonToken)
                                          {
                                              return newColonToken;
                                          }

                                          return newWhenFalseFirstToken;
                                      });
        }

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(colonToken))
        {
            return node;
        }

        return node.WithColonToken(LineBreakTriviaUtilities.PrependEndOfLine(colonToken, _context.EndOfLine));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitConditionalExpression(ConditionalExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ConditionalExpressionSyntax)base.VisitConditionalExpression(node);

        if (node == null)
        {
            return null;
        }

        return NormalizeTernaryOperatorPosition(node);
    }

    #endregion // CSharpSyntaxVisitor
}
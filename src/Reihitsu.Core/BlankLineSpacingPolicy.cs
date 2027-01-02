using System.Collections.Generic;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Core;

/// <summary>
/// Shared policy for the blank lines between statements: the statement shapes that are exempt from a blank-line rule,
/// which statements count as local declarations, and the rules that require a blank line behind a closing brace and between
/// statements, depending on the kinds of the statements
/// </summary>
public static class BlankLineSpacingPolicy
{
    #region Methods

    /// <summary>
    /// Determines whether a break statement is the terminal statement owned directly by a switch section. A
    /// non-terminal direct break and a break inside a block owned by the section are not exempt
    /// </summary>
    /// <param name="statement">Statement to inspect</param>
    /// <returns><see langword="true"/> if the statement is the terminal break owned directly by a switch section</returns>
    public static bool IsTerminalDirectSwitchSectionBreak(StatementSyntax statement)
    {
        return statement is BreakStatementSyntax { Parent: SwitchSectionSyntax section }
               && section.Statements.Count > 0
               && section.Statements[section.Statements.Count - 1] == statement;
    }

    /// <summary>
    /// Determines whether a block is a block statement that follows another statement of the same block or switch section.
    /// The opening brace of such a block starts a statement and continues no header above it, so the blank lines above it
    /// are decided by the rules between statements (FMT-BLANK-017, RH5025-005). The first statement of a list and a block
    /// that stands in no statement list are not such a block
    /// </summary>
    /// <param name="block">Block to inspect</param>
    /// <returns><see langword="true"/> if the block follows another statement of its block or switch section</returns>
    public static bool IsBlockStatementAfterStatement(BlockSyntax block)
    {
        switch (block.Parent)
        {
            case BlockSyntax parentBlock:
                {
                    return parentBlock.Statements.IndexOf(block) > 0;
                }

            case SwitchSectionSyntax section:
                {
                    return section.Statements.IndexOf(block) > 0;
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Determines whether a statement needs a blank line in front of it because the statement before it in the same list
    /// ends with a closing brace (FMT-BLANK-005, RH5030). The terminal <see langword="break"/> owned directly by a switch
    /// section is exempt
    /// </summary>
    /// <param name="previousLastTokenKind">The kind of the last token of the preceding statement</param>
    /// <param name="isTerminalDirectSwitchSectionBreak">Whether the statement is the terminal <see langword="break"/> directly inside its switch section</param>
    /// <returns><see langword="true"/> if the statement follows a closing brace and needs a blank line</returns>
    public static bool RequiresBlankLineBehindClosingBrace(SyntaxKind previousLastTokenKind, bool isTerminalDirectSwitchSectionBreak)
    {
        return previousLastTokenKind == SyntaxKind.CloseBraceToken
               && isTerminalDirectSwitchSectionBreak == false;
    }

    /// <summary>
    /// Determines whether a statement counts as a local declaration for the blank-line rules (SHARED-BLANK-009): a local
    /// declaration statement, a <see langword="const"/> or <see langword="using"/> declaration included, or a deconstruction
    /// declaration, which is an expression statement whose expression is a simple assignment whose left side is a declaration
    /// expression, or a tuple expression that holds one as an element, directly or inside a nested tuple expression. What the
    /// declaration expression designates does not matter, so a left side of discards in a declaration form counts. A labeled
    /// statement is not a local declaration, whatever statement it holds
    /// </summary>
    /// <param name="statement">Statement to inspect</param>
    /// <returns><see langword="true"/> if the statement is a local declaration</returns>
    public static bool IsLocalDeclaration(StatementSyntax statement)
    {
        switch (statement)
        {
            case LocalDeclarationStatementSyntax:
                return true;

            case ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment }:
                return assignment.Kind() == SyntaxKind.SimpleAssignmentExpression
                       && HoldsDeclarationExpression(assignment.Left);

            default:
                return false;
        }
    }

    /// <summary>
    /// Determines whether a statement needs a blank line in front of it because of its own kind and the statement before it in
    /// the same list (FMT-BLANK-001 to FMT-BLANK-004). Which statements are local declarations is
    /// <see cref="IsLocalDeclaration"/>'s decision, for both statements alike (SHARED-BLANK-009)
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="previousStatement">The preceding statement</param>
    /// <param name="isTerminalDirectSwitchSectionBreak">Whether the statement is the terminal <see langword="break"/> directly inside its switch section</param>
    /// <returns><see langword="true"/> if a blank line is required in front of the statement</returns>
    public static bool RequiresBlankLineForStatementKind(StatementSyntax statement,
                                                         StatementSyntax previousStatement,
                                                         bool isTerminalDirectSwitchSectionBreak)
    {
        if (IsLocalDeclaration(statement))
        {
            return IsLocalDeclaration(previousStatement) == false;
        }

        switch (statement)
        {
            case TryStatementSyntax:
            case IfStatementSyntax:
            case WhileStatementSyntax:
            case DoStatementSyntax:
            case UsingStatementSyntax:
            case CommonForEachStatementSyntax:
            case ForStatementSyntax:
            case ReturnStatementSyntax:
            case GotoStatementSyntax:
            case ContinueStatementSyntax:
            case ThrowStatementSyntax:
            case SwitchStatementSyntax:
            case CheckedStatementSyntax:
            case FixedStatementSyntax:
            case LockStatementSyntax:
                return true;

            case BreakStatementSyntax:
                return isTerminalDirectSwitchSectionBreak == false;

            case YieldStatementSyntax:
                return previousStatement is not YieldStatementSyntax;

            case ExpressionStatementSyntax expressionStatement:
                return IsLocalDeclaration(previousStatement)
                       && expressionStatement.Expression is AssignmentExpressionSyntax == false;

            default:
                return false;
        }
    }

    /// <summary>
    /// Determines whether a statement rule asks for a blank line between a statement and the statement before it in the same
    /// list, either because of the statement's kind or because the statement before it ends with a closing brace. Directives
    /// and existing blank lines in the gap are not considered: the result is the rule, read from the syntax alone
    /// </summary>
    /// <param name="previousStatement">The preceding statement</param>
    /// <param name="statement">The statement</param>
    /// <returns><see langword="true"/> if a statement rule separates the two statements by a blank line</returns>
    public static bool RequiresBlankLineBetweenStatements(StatementSyntax previousStatement, StatementSyntax statement)
    {
        var isTerminalDirectSwitchSectionBreak = IsTerminalDirectSwitchSectionBreak(statement);

        return RequiresBlankLineBehindClosingBrace(previousStatement.GetLastToken().Kind(), isTerminalDirectSwitchSectionBreak)
               || RequiresBlankLineForStatementKind(statement, previousStatement, isTerminalDirectSwitchSectionBreak);
    }

    /// <summary>
    /// Determines whether a blank line is required between a statement that ends with a closing brace and the
    /// statement that follows it in the same list. The rule itself is <see cref="RequiresBlankLineBehindClosingBrace"/>
    /// (the statement ends with a closing brace and the following statement is not a terminal break owned directly by a
    /// switch section); on top of it, no blank line is required when one already separates the two or when both share a line
    /// </summary>
    /// <param name="statement">Statement to inspect</param>
    /// <param name="nextStatement">Statement that follows <paramref name="statement"/> in the same list</param>
    /// <returns><see langword="true"/> if a blank line must be inserted after the closing brace of <paramref name="statement"/></returns>
    public static bool RequiresBlankLineAfterClosingBrace(StatementSyntax statement, StatementSyntax nextStatement)
    {
        var lastToken = statement.GetLastToken();

        if (RequiresBlankLineBehindClosingBrace(lastToken.Kind(), IsTerminalDirectSwitchSectionBreak(nextStatement)) == false)
        {
            return false;
        }

        var nextFirstToken = nextStatement.GetFirstToken();

        if (TokenGapAnalysis.Between(lastToken, nextFirstToken).BlankLineCount > 0)
        {
            return false;
        }

        var lastLine = lastToken.GetLocation().GetLineSpan().EndLinePosition.Line;
        var nextLine = nextFirstToken.GetLocation().GetLineSpan().StartLinePosition.Line;

        // Pairs on the same line (e.g. inline blocks like if (x) { } Consume();) are left alone
        return lastLine < nextLine;
    }

    /// <summary>
    /// Determines whether the left side of a simple assignment is a declaration expression or a tuple expression that holds one
    /// as an element, directly or inside a nested tuple expression. The nested tuples are walked with an explicit stack, so a
    /// deeply nested left side costs no call depth
    /// </summary>
    /// <param name="left">Left side of the assignment</param>
    /// <returns><see langword="true"/> if the left side declares</returns>
    private static bool HoldsDeclarationExpression(ExpressionSyntax left)
    {
        if (left is DeclarationExpressionSyntax)
        {
            return true;
        }

        if (left is not TupleExpressionSyntax tuple)
        {
            return false;
        }

        var pendingTuples = new Stack<TupleExpressionSyntax>();

        pendingTuples.Push(tuple);

        while (pendingTuples.Count > 0)
        {
            foreach (var argument in pendingTuples.Pop().Arguments)
            {
                switch (argument.Expression)
                {
                    case DeclarationExpressionSyntax:
                        return true;

                    case TupleExpressionSyntax nestedTuple:
                        pendingTuples.Push(nestedTuple);
                        break;
                }
            }
        }

        return false;
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5308: Conditional expressions should be formatted correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5308";

    /// <summary>
    /// The number of spaces the <c>?</c> and <c>:</c> tokens are indented relative to the condition
    /// </summary>
    private const int IndentSize = 4;

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Returns the location of the first misplaced <c>?</c> or <c>:</c> token of the conditional
    /// and every conditional nested in it, in parentheses or not, or <see langword="null"/> when all of
    /// them are laid out correctly
    /// </summary>
    /// <param name="conditional">The conditional expression to check</param>
    /// <param name="operatorColumn">The column the <c>?</c> and <c>:</c> tokens must start at</param>
    /// <returns>The location of the first misplaced operator token, or <see langword="null"/></returns>
    private static Location FindFirstMisalignment(ConditionalExpressionSyntax conditional, int operatorColumn)
    {
        var questionMisalignment = GetMisalignment(conditional.QuestionToken,
                                                   conditional.Condition.GetLastToken(),
                                                   conditional.WhenTrue,
                                                   operatorColumn);

        if (questionMisalignment != null)
        {
            return questionMisalignment;
        }

        var colonMisalignment = GetMisalignment(conditional.ColonToken, conditional.WhenTrue.GetLastToken(), conditional.WhenFalse, operatorColumn);

        if (colonMisalignment != null)
        {
            return colonMisalignment;
        }

        return FindFirstMisalignmentInBranch(conditional.WhenTrue, operatorColumn)
                   ?? FindFirstMisalignmentInBranch(conditional.WhenFalse, operatorColumn);
    }

    /// <summary>
    /// Returns the location of the first misplaced <c>?</c> or <c>:</c> token of the conditional nested in a branch. Its
    /// operators stand one further step to the right of those around it, or, when it is in parentheses, are indented from its
    /// own condition, just like the formatter lays them out
    /// </summary>
    /// <param name="branch">The true or the false branch of a conditional expression</param>
    /// <param name="operatorColumn">The column of the <c>?</c> and <c>:</c> tokens of the conditional that has the branch</param>
    /// <returns>The location of the first misplaced operator token, or <see langword="null"/></returns>
    private static Location FindFirstMisalignmentInBranch(ExpressionSyntax branch, int operatorColumn)
    {
        var nested = SyntaxNodeUtilities.GetNestedConditional(branch);

        if (nested == null)
        {
            return null;
        }

        return FindFirstMisalignment(nested, nested == branch ? operatorColumn + IndentSize : GetOperatorColumn(nested));
    }

    /// <summary>
    /// Gets the column of the <c>?</c> and <c>:</c> tokens of a conditional that is indented from its own condition: an
    /// outermost one, or a nested one in parentheses
    /// </summary>
    /// <param name="conditional">The conditional expression</param>
    /// <returns>The column the operators must start at</returns>
    private static int GetOperatorColumn(ConditionalExpressionSyntax conditional)
    {
        return conditional.Condition.GetFirstToken().GetLocation().GetLineSpan().StartLinePosition.Character + IndentSize;
    }

    /// <summary>
    /// Returns the operator token's location when it does not start its own line, is not indented to the
    /// expected column, or does not have the start of its branch on its line, otherwise
    /// <see langword="null"/>
    /// </summary>
    /// <param name="operatorToken">The <c>?</c> or <c>:</c> token</param>
    /// <param name="previousToken">The last token of the preceding operand</param>
    /// <param name="branch">The branch behind the operator token</param>
    /// <param name="operatorColumn">The column the operator token must start at</param>
    /// <returns>The misplaced token's location, or <see langword="null"/></returns>
    private static Location GetMisalignment(SyntaxToken operatorToken, SyntaxToken previousToken, ExpressionSyntax branch, int operatorColumn)
    {
        var previousEndLine = previousToken.GetLocation().GetLineSpan().EndLinePosition.Line;
        var operatorLine = operatorToken.GetLocation().GetLineSpan().StartLinePosition.Line;

        if (operatorLine == previousEndLine)
        {
            return operatorToken.GetLocation();
        }

        // Only the start is read: finding a branch's end on every level of a nesting costs quadratic time
        var branchLine = branch.SyntaxTree.GetLineSpan(new TextSpan(branch.SpanStart, 0)).StartLinePosition.Line;

        if (branchLine > operatorLine)
        {
            return operatorToken.GetLocation();
        }

        if (CommentPositionUtilities.GetLineStartColumn(operatorToken) != operatorColumn)
        {
            return operatorToken.GetLocation();
        }

        return null;
    }

    /// <summary>
    /// Analyzing conditional (ternary) expressions for correct formatting
    /// </summary>
    /// <param name="context">Context</param>
    private void OnConditionalExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ConditionalExpressionSyntax conditional)
        {
            return;
        }

        // Only process the outermost conditional; nested conditionals, in parentheses or not, are reached
        // by recursion, so they share its diagnostic and are checked even when they fit on one line.
        if (SyntaxNodeUtilities.GetOuterConditional(conditional) != null)
        {
            return;
        }

        // An outermost conditional that fits on a single line is never reported; only multi-line layout matters.
        if (SyntaxNodeUtilities.IsSingleLine(conditional))
        {
            return;
        }

        // A single diagnostic is reported per outermost conditional so the code fix can re-lay out the
        // whole expression once without conflicting fixes for the '?' and ':' of the same expression.
        var location = FindFirstMisalignment(conditional, GetOperatorColumn(conditional));

        if (location != null)
        {
            context.ReportDiagnostic(CreateDiagnostic(location));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnConditionalExpression, SyntaxKind.ConditionalExpression);
    }

    #endregion // DiagnosticAnalyzer
}
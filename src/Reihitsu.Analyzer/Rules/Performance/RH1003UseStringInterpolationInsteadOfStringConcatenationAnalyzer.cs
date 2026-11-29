using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Performance;

/// <summary>
/// RH1003: Use string interpolation instead of string concatenation
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH1003";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Performance)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Count the individual segments that make up a concatenation chain
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of concatenation chain segments</returns>
    private static int CountSegments(BinaryExpressionSyntax addExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return EnumerateChainSegments(addExpression, semanticModel, cancellationToken).Count();
    }

    /// <summary>
    /// Determine whether the chain contains a non-constant segment
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the chain contains a non-constant segment</returns>
    private static bool ContainsNonConstantSegment(BinaryExpressionSyntax addExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        foreach (var segment in EnumerateChainSegments(addExpression, semanticModel, cancellationToken))
        {
            if (semanticModel.GetConstantValue(segment, cancellationToken).HasValue == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Enumerate the individual segments that make up a concatenation chain. Parentheses and nested additions whose own type is
    /// <see cref="string"/> are flattened; an addition of another type, such as an <see cref="int"/> addition, is one segment
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Concatenation chain segments</returns>
    private static IEnumerable<ExpressionSyntax> EnumerateChainSegments(ExpressionSyntax expressionSyntax, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (expressionSyntax is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            foreach (var segment in EnumerateChainSegments(parenthesizedExpression.Expression, semanticModel, cancellationToken))
            {
                yield return segment;
            }

            yield break;
        }

        if (expressionSyntax is BinaryExpressionSyntax binaryExpression
            && binaryExpression.IsKind(SyntaxKind.AddExpression)
            && IsStringExpression(binaryExpression, semanticModel, cancellationToken))
        {
            foreach (var segment in EnumerateChainSegments(binaryExpression.Left, semanticModel, cancellationToken))
            {
                yield return segment;
            }

            foreach (var segment in EnumerateChainSegments(binaryExpression.Right, semanticModel, cancellationToken))
            {
                yield return segment;
            }

            yield break;
        }

        yield return expressionSyntax;
    }

    /// <summary>
    /// Determine whether the expression is nested inside a larger string concatenation chain
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the expression is nested inside a larger string concatenation chain</returns>
    private static bool IsNestedInsideLargerStringConcatenationChain(BinaryExpressionSyntax addExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        ExpressionSyntax currentExpression = addExpression;

        while (currentExpression.Parent is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            currentExpression = parenthesizedExpression;
        }

        return currentExpression.Parent is BinaryExpressionSyntax parentBinaryExpression
               && parentBinaryExpression.IsKind(SyntaxKind.AddExpression)
               && IsStringExpression(parentBinaryExpression, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Determine whether the expression's own type, before any conversion its context applies, is <see cref="string"/>.
    /// For an addition this is the result type of its <c>+</c> operator, so a string chain converted to <see cref="object"/>
    /// counts as a string, and an <see cref="int"/> addition used as an operand of a string concatenation does not
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the expression's own type is <see cref="string"/></returns>
    private static bool IsStringExpression(ExpressionSyntax expressionSyntax, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var expressionType = semanticModel.GetTypeInfo(expressionSyntax, cancellationToken).Type;

        return expressionType?.SpecialType == SpecialType.System_String;
    }

    /// <summary>
    /// Analyze add expressions
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAddExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not BinaryExpressionSyntax addExpression)
        {
            return;
        }

        if (IsNestedInsideLargerStringConcatenationChain(addExpression, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        if (IsStringExpression(addExpression, context.SemanticModel, context.CancellationToken) == false)
        {
            return;
        }

        if (CountSegments(addExpression, context.SemanticModel, context.CancellationToken) < 3)
        {
            return;
        }

        if (context.SemanticModel.GetConstantValue(addExpression, context.CancellationToken).HasValue)
        {
            return;
        }

        if (ContainsNonConstantSegment(addExpression, context.SemanticModel, context.CancellationToken))
        {
            context.ReportDiagnostic(CreateDiagnostic(addExpression.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAddExpression, SyntaxKind.AddExpression);
    }

    #endregion // DiagnosticAnalyzer
}
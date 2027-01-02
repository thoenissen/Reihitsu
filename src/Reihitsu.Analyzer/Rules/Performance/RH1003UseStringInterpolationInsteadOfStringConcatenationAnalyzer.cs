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
    /// <param name="headExpression">Head of the chain</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of concatenation chain segments</returns>
    private static int CountSegments(BinaryExpressionSyntax headExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return EnumerateChainSegments(headExpression, semanticModel, cancellationToken).Count();
    }

    /// <summary>
    /// Determine whether the chain contains a non-constant segment
    /// </summary>
    /// <param name="headExpression">Head of the chain</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the chain contains a non-constant segment</returns>
    private static bool ContainsNonConstantSegment(BinaryExpressionSyntax headExpression,
                                                   SemanticModel semanticModel,
                                                   CancellationToken cancellationToken)
    {
        foreach (var segment in EnumerateChainSegments(headExpression, semanticModel, cancellationToken))
        {
            if (semanticModel.GetConstantValue(segment, cancellationToken).HasValue == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Enumerate the individual segments that make up the chain of the given head. The head's own operands are always split;
    /// below it, parentheses and nested additions that <see cref="IsFlattenableAddition"/> accepts are flattened, and any
    /// other expression, such as an <see cref="int"/> addition, is one segment
    /// </summary>
    /// <param name="headExpression">Head of the chain</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Concatenation chain segments</returns>
    private static IEnumerable<ExpressionSyntax> EnumerateChainSegments(BinaryExpressionSyntax headExpression,
                                                                        SemanticModel semanticModel,
                                                                        CancellationToken cancellationToken)
    {
        foreach (var segment in EnumerateOperandSegments(headExpression.Left, semanticModel, cancellationToken))
        {
            yield return segment;
        }

        foreach (var segment in EnumerateOperandSegments(headExpression.Right, semanticModel, cancellationToken))
        {
            yield return segment;
        }
    }

    /// <summary>
    /// Enumerate the segments of one operand of a chain addition. Parentheses and nested additions that
    /// <see cref="IsFlattenableAddition"/> accepts are flattened; any other expression is one segment
    /// </summary>
    /// <param name="expressionSyntax">Operand expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Concatenation chain segments</returns>
    private static IEnumerable<ExpressionSyntax> EnumerateOperandSegments(ExpressionSyntax expressionSyntax,
                                                                          SemanticModel semanticModel,
                                                                          CancellationToken cancellationToken)
    {
        if (expressionSyntax is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            foreach (var segment in EnumerateOperandSegments(parenthesizedExpression.Expression, semanticModel, cancellationToken))
            {
                yield return segment;
            }

            yield break;
        }

        if (expressionSyntax is BinaryExpressionSyntax binaryExpression
            && IsFlattenableAddition(binaryExpression, semanticModel, cancellationToken))
        {
            foreach (var segment in EnumerateChainSegments(binaryExpression, semanticModel, cancellationToken))
            {
                yield return segment;
            }

            yield break;
        }

        yield return expressionSyntax;
    }

    /// <summary>
    /// Get the outermost expression that consists of the given expression and the parentheses around it
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <returns>The outermost parenthesized expression, or the expression itself</returns>
    private static ExpressionSyntax GetOutermostParenthesizedExpression(ExpressionSyntax expressionSyntax)
    {
        while (expressionSyntax.Parent is ParenthesizedExpressionSyntax parenthesizedExpression)
        {
            expressionSyntax = parenthesizedExpression;
        }

        return expressionSyntax;
    }

    /// <summary>
    /// Get the addition that directly encloses the given addition as an operand, looking through parentheses
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <returns>The enclosing addition, or <see langword="null"/> if the addition is no operand of an addition</returns>
    private static BinaryExpressionSyntax GetEnclosingAddition(BinaryExpressionSyntax addExpression)
    {
        return GetOutermostParenthesizedExpression(addExpression).Parent is BinaryExpressionSyntax parentBinaryExpression
               && parentBinaryExpression.IsKind(SyntaxKind.AddExpression)
                   ? parentBinaryExpression
                   : null;
    }

    /// <summary>
    /// Determine whether the addition is flattened into the chain of an enclosing addition: it is flattenable
    /// (<see cref="IsFlattenableAddition"/>), and the addition enclosing it is part of a chain
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the addition is flattened into an enclosing chain</returns>
    private static bool IsFlattenedIntoEnclosingChain(BinaryExpressionSyntax addExpression,
                                                      SemanticModel semanticModel,
                                                      CancellationToken cancellationToken)
    {
        var enclosingAddition = GetEnclosingAddition(addExpression);

        return enclosingAddition != null
               && IsFlattenableAddition(addExpression, semanticModel, cancellationToken)
               && IsPartOfChain(enclosingAddition, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Determine whether the addition is part of a chain: it is flattened into an enclosing chain, or it is the head of a chain
    /// by its type (<see cref="HasChainHeadType"/>)
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the addition is part of a chain</returns>
    private static bool IsPartOfChain(BinaryExpressionSyntax addExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return IsFlattenedIntoEnclosingChain(addExpression, semanticModel, cancellationToken)
               || HasChainHeadType(addExpression, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Determine whether the addition has the type of a chain head: its own type, the result type of its <c>+</c> operator, is
    /// <see cref="string"/>, whatever its context converts it to; or its own type is not <see cref="string"/> and its context
    /// converts it to <see cref="string"/> implicitly, as an assignment, a <see langword="return"/>, or an expression body does
    /// for a <see langword="dynamic"/> chain. An explicit cast is a node of its own and gives the addition no such conversion
    /// </summary>
    /// <param name="addExpression">Add expression</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the addition has the type of a chain head</returns>
    private static bool HasChainHeadType(BinaryExpressionSyntax addExpression, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (semanticModel.GetTypeInfo(addExpression, cancellationToken).Type?.SpecialType == SpecialType.System_String)
        {
            return true;
        }

        var convertedType = semanticModel.GetTypeInfo(GetOutermostParenthesizedExpression(addExpression), cancellationToken).ConvertedType;

        return convertedType?.SpecialType == SpecialType.System_String;
    }

    /// <summary>
    /// Determine whether the expression is an addition that is flattened when it is nested in a chain: its own type, the
    /// result type of its <c>+</c> operator before any conversion the enclosing addition applies, is <see cref="string"/> or
    /// <see langword="dynamic"/>. An addition of another type, such as an <see cref="int"/> addition, is one part of the chain
    /// </summary>
    /// <param name="expressionSyntax">Expression syntax</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the expression is a flattenable addition</returns>
    private static bool IsFlattenableAddition(BinaryExpressionSyntax expressionSyntax,
                                              SemanticModel semanticModel,
                                              CancellationToken cancellationToken)
    {
        if (expressionSyntax.IsKind(SyntaxKind.AddExpression) == false)
        {
            return false;
        }

        var expressionType = semanticModel.GetTypeInfo(expressionSyntax, cancellationToken).Type;

        return expressionType?.SpecialType == SpecialType.System_String
               || expressionType?.TypeKind == TypeKind.Dynamic;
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

        if (IsFlattenedIntoEnclosingChain(addExpression, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        if (HasChainHeadType(addExpression, context.SemanticModel, context.CancellationToken) == false)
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
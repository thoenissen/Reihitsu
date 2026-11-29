using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Utilities for detecting explicitly supplied equality comparers, and the owner of the transparency of parentheses,
/// <c>!</c>, and <see langword="throw"/> branches (SHARED-DIAG-005) that every judgement of a comparer argument or an
/// initial value of the struct equality rules uses
/// </summary>
internal static class EqualityComparerArgumentUtilities
{
    #region Methods

    /// <summary>
    /// Gets the expression an expression stands for once its transparent wrappers are removed: parentheses and the
    /// null-forgiving operator <c>!</c> change neither the value nor its type (SHARED-DIAG-005)
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The innermost expression that is not a transparent wrapper</returns>
    internal static ExpressionSyntax SkipTransparentWrappers(ExpressionSyntax expression)
    {
        while (GetTransparentOperand(expression) is { } operand)
        {
            expression = operand;
        }

        return expression;
    }

    /// <summary>
    /// Gets the outermost transparent wrapper around an expression, as <see cref="SkipTransparentWrappers"/> defines
    /// transparency, so that a walk upward from the expression continues at the node that holds its value
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The outermost parentheses or <c>!</c> around the expression, or the expression itself</returns>
    internal static ExpressionSyntax GetOutermostTransparentWrapper(ExpressionSyntax expression)
    {
        while (expression.Parent is ExpressionSyntax parent
               && GetTransparentOperand(parent) == expression)
        {
            expression = parent;
        }

        return expression;
    }

    /// <summary>
    /// Determines whether every branch of a conditional expression or arm of a <see langword="switch"/> expression that
    /// produces a value satisfies a predicate. A <see langword="throw"/> branch or arm produces no value, so the other
    /// branches alone decide; without any branch that produces a value, the predicate is not satisfied (SHARED-DIAG-005)
    /// </summary>
    /// <typeparam name="TBranch">Type of the branch representation</typeparam>
    /// <param name="branches">Branches or arms that can be taken</param>
    /// <param name="getSyntax">Gets the syntax of a branch</param>
    /// <param name="predicate">Predicate each branch that produces a value must satisfy</param>
    /// <returns><see langword="true"/> if at least one branch produces a value and every such branch satisfies the predicate</returns>
    internal static bool DoValueBranchesSatisfy<TBranch>(IEnumerable<TBranch> branches, Func<TBranch, SyntaxNode> getSyntax, Func<TBranch, bool> predicate)
    {
        var hasValueBranch = false;

        foreach (var branch in branches)
        {
            if (getSyntax(branch) is ExpressionSyntax expression
                && SkipTransparentWrappers(expression) is ThrowExpressionSyntax)
            {
                continue;
            }

            if (predicate(branch) == false)
            {
                return false;
            }

            hasValueBranch = true;
        }

        return hasValueBranch;
    }

    /// <summary>
    /// Determines whether an argument list passes a custom <see cref="System.Collections.Generic.IEqualityComparer{T}"/>
    /// argument to a comparer parameter that compares the type the operation compares. The value comparer of a
    /// dictionary never counts, whatever its argument (SHARED-EQUAL-004)
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="argumentList">Argument list</param>
    /// <param name="parameters">Parameters of the bound method or constructor</param>
    /// <returns><see langword="true"/> if a custom equality comparer is explicitly supplied</returns>
    internal static bool HasExplicitEqualityComparerArgument(SemanticModel semanticModel, BaseArgumentListSyntax argumentList, ImmutableArray<IParameterSymbol> parameters)
    {
        var comparerType = semanticModel.Compilation.GetTypeByMetadataName("System.Collections.Generic.IEqualityComparer`1")?.ConstructUnboundGenericType();

        if (comparerType == null
            || argumentList == null)
        {
            return false;
        }

        var positionalIndex = 0;

        foreach (var argument in argumentList.Arguments)
        {
            IParameterSymbol parameter;

            if (argument.NameColon != null)
            {
                parameter = FindParameterByName(parameters, argument.NameColon.Name.Identifier.ValueText);
            }
            else
            {
                parameter = positionalIndex < parameters.Length
                                ? parameters[positionalIndex]
                                : null;
            }

            // A named argument in its natural position still occupies that ordinal slot (C# 7.2+ non-trailing
            // named arguments), so every argument advances the positional count, named or not
            positionalIndex++;

            if (parameter is { Name: not "valueComparer", Type: INamedTypeSymbol { IsGenericType: true } parameterType }
                && SymbolEqualityComparer.Default.Equals(parameterType.ConstructUnboundGenericType(), comparerType)
                && IsDefinitelyNonCustomEqualityComparerExpression(semanticModel, argument.Expression) == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the operand of a transparent wrapper: the expression inside parentheses or behind the null-forgiving
    /// operator <c>!</c>
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The wrapped operand, or <see langword="null"/> if the expression is no transparent wrapper</returns>
    private static ExpressionSyntax GetTransparentOperand(ExpressionSyntax expression)
    {
        return expression switch
               {
                   ParenthesizedExpressionSyntax parenthesized => parenthesized.Expression,
                   PostfixUnaryExpressionSyntax postfixUnary when postfixUnary.IsKind(SyntaxKind.SuppressNullableWarningExpression) => postfixUnary.Operand,
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether an expression can only produce <see langword="null"/> or the framework's
    /// <c>EqualityComparer&lt;T&gt;.Default</c>, neither of which bypasses the compared type's equality behavior.
    /// The expression is judged as the expression inside its transparent wrappers
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="expression">Expression</param>
    /// <returns><see langword="true"/> if every represented comparer value is non-custom</returns>
    private static bool IsDefinitelyNonCustomEqualityComparerExpression(SemanticModel semanticModel, ExpressionSyntax expression)
    {
        var equalityComparerType = semanticModel.Compilation.GetTypeByMetadataName("System.Collections.Generic.EqualityComparer`1")?.ConstructUnboundGenericType();

        return IsDefinitelyNonCustomEqualityComparerOperation(semanticModel.GetOperation(SkipTransparentWrappers(expression)), equalityComparerType);
    }

    /// <summary>
    /// Determines whether an operation can only produce <see langword="null"/> or the framework's default equality
    /// comparer, including when different branches produce different non-custom values
    /// </summary>
    /// <param name="operation">Operation</param>
    /// <param name="equalityComparerType">Unbound <c>EqualityComparer&lt;T&gt;</c> type</param>
    /// <returns><see langword="true"/> if every represented comparer value is non-custom</returns>
    private static bool IsDefinitelyNonCustomEqualityComparerOperation(IOperation operation, INamedTypeSymbol equalityComparerType)
    {
        if (IsNullLikeOperation(operation)
            || IsFrameworkDefaultEqualityComparerOperation(operation, equalityComparerType))
        {
            return true;
        }

        operation = UnwrapOperation(operation);

        return operation switch
               {
                   ICoalesceOperation coalesce => IsDefinitelyNonCustomEqualityComparerOperation(coalesce.Value, equalityComparerType)
                                                  && IsDefinitelyNonCustomEqualityComparerOperation(coalesce.WhenNull, equalityComparerType),
                   IConditionalOperation or ISwitchExpressionOperation => DoValueBranchesSatisfy(GetReachableBranches(operation), static branch => branch.Syntax, branch => IsDefinitelyNonCustomEqualityComparerOperation(branch, equalityComparerType)),
                   IConditionalAccessOperation conditionalAccess => IsNullLikeOperation(conditionalAccess.Operation)
                                                                    || IsDefinitelyNonCustomEqualityComparerOperation(conditionalAccess.WhenNotNull, equalityComparerType),
                   _ => false
               };
    }

    /// <summary>
    /// Gets the branches of a conditional operation that can be taken — only the chosen one when its condition is a
    /// constant — or the arm values of a <see langword="switch"/> expression
    /// </summary>
    /// <param name="operation">Conditional or <see langword="switch"/> expression operation</param>
    /// <returns>The branches that can produce the value of the operation</returns>
    private static IEnumerable<IOperation> GetReachableBranches(IOperation operation)
    {
        return operation switch
               {
                   IConditionalOperation { Condition.ConstantValue: { HasValue: true, Value: bool conditionValue } } conditional => [conditionValue ? conditional.WhenTrue : conditional.WhenFalse],
                   IConditionalOperation conditional => [conditional.WhenTrue, conditional.WhenFalse],
                   ISwitchExpressionOperation switchExpression => switchExpression.Arms.Select(static arm => arm.Value),
                   _ => []
               };
    }

    /// <summary>
    /// Determines whether an operation evaluates to <see langword="null"/> after unwrapping semantics-preserving
    /// parentheses and built-in conversions
    /// </summary>
    /// <param name="operation">Operation</param>
    /// <returns><see langword="true"/> if the operation is null-like</returns>
    private static bool IsNullLikeOperation(IOperation operation)
    {
        operation = UnwrapOperation(operation);

        if (operation == null)
        {
            return false;
        }

        if (operation.ConstantValue.HasValue)
        {
            return operation.ConstantValue.Value == null;
        }

        return operation switch
               {
                   IDefaultValueOperation defaultValue => IsNullLikeDefaultType(defaultValue.Type),
                   ICoalesceOperation coalesce => IsNullLikeOperation(coalesce.Value) && IsNullLikeOperation(coalesce.WhenNull),
                   IConditionalOperation or ISwitchExpressionOperation => DoValueBranchesSatisfy(GetReachableBranches(operation), static branch => branch.Syntax, IsNullLikeOperation),
                   IConditionalAccessOperation conditionalAccess => IsNullLikeOperation(conditionalAccess.Operation)
                                                                    || IsNullLikeOperation(conditionalAccess.WhenNotNull),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an operation necessarily produces the framework's default equality comparer
    /// </summary>
    /// <param name="operation">Operation</param>
    /// <param name="equalityComparerType">Unbound <c>EqualityComparer&lt;T&gt;</c> type, or <see langword="null"/> when the compilation lacks it</param>
    /// <returns><see langword="true"/> if the operation produces the framework default comparer</returns>
    private static bool IsFrameworkDefaultEqualityComparerOperation(IOperation operation, INamedTypeSymbol equalityComparerType)
    {
        if (equalityComparerType == null)
        {
            return false;
        }

        operation = UnwrapOperation(operation);

        return operation switch
               {
                   IPropertyReferenceOperation
                   {
                       Property:
                       {
                           IsStatic: true,
                           Name: "Default",
                           ContainingType: { IsGenericType: true } containingType
                       }
                   } => SymbolEqualityComparer.Default.Equals(containingType.ConstructUnboundGenericType(), equalityComparerType),
                   ICoalesceOperation coalesce => IsFrameworkDefaultEqualityComparerOperation(coalesce.Value, equalityComparerType)
                                                  || (IsNullLikeOperation(coalesce.Value)
                                                      && IsFrameworkDefaultEqualityComparerOperation(coalesce.WhenNull, equalityComparerType)),
                   IConditionalOperation or ISwitchExpressionOperation => DoValueBranchesSatisfy(GetReachableBranches(operation), static branch => branch.Syntax, branch => IsFrameworkDefaultEqualityComparerOperation(branch, equalityComparerType)),
                   _ => false
               };
    }

    /// <summary>
    /// Removes the built-in conversions that do not change comparer semantics. Parentheses and <c>!</c> produce no
    /// operation of their own in C#, so an operation is already the value inside them
    /// </summary>
    /// <param name="operation">Operation to unwrap</param>
    /// <returns>The first operation whose wrapper can affect comparer semantics</returns>
    private static IOperation UnwrapOperation(IOperation operation)
    {
        while (operation is IConversionOperation { Conversion.IsUserDefined: false } conversionOperation)
        {
            operation = conversionOperation.Operand;
        }

        return operation;
    }

    /// <summary>
    /// Determines whether the default value of a type produces <see langword="null"/> when converted to the
    /// comparer parameter. A type parameter does so only when it is known to be a reference type, because any other
    /// type parameter can be a struct comparer (SHARED-EQUAL-005); a non-nullable value type is boxed as a real
    /// comparer, while reference types, nullable value types, and types that cannot be resolved remain null-like
    /// </summary>
    /// <param name="type">Type of the default value</param>
    /// <returns><see langword="true"/> if the default value is null-like</returns>
    private static bool IsNullLikeDefaultType(ITypeSymbol type)
    {
        return type switch
               {
                   null => true,
                   ITypeParameterSymbol typeParameter => IsKnownReferenceType(typeParameter),
                   INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } => true,
                   _ => type.IsValueType == false
               };
    }

    /// <summary>
    /// Determines whether a type parameter is known to be a reference type: constrained with <c>class</c> or
    /// <c>class?</c>, with a class type, or with another type parameter that is known to be a reference type
    /// </summary>
    /// <param name="typeParameter">Type parameter</param>
    /// <returns><see langword="true"/> if the type parameter is known to be a reference type</returns>
    private static bool IsKnownReferenceType(ITypeParameterSymbol typeParameter)
    {
        return typeParameter.IsReferenceType
               || typeParameter.ConstraintTypes.OfType<ITypeParameterSymbol>().Any(IsKnownReferenceType);
    }

    /// <summary>
    /// Finds a parameter by name
    /// </summary>
    /// <param name="parameters">Parameters</param>
    /// <param name="name">Parameter name</param>
    /// <returns>The matching parameter, or <see langword="null"/> if none is found</returns>
    private static IParameterSymbol FindParameterByName(ImmutableArray<IParameterSymbol> parameters, string name)
    {
        foreach (var parameter in parameters)
        {
            if (parameter.Name == name)
            {
                return parameter;
            }
        }

        return null;
    }

    #endregion // Methods
}
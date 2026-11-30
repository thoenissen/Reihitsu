using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// RH3106: Unnecessary delegate parentheses should be removed
/// </summary>
[Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer(Microsoft.CodeAnalysis.LanguageNames.CSharp)]
public class RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer : EmptyParenthesesAnalyzerBase<AnonymousMethodExpressionSyntax>
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH3106";

    /// <summary>
    /// Name of the parameter that gives the anonymous method another natural type when its position is decided
    /// </summary>
    private const string ProbeParameterName = "reihitsuNaturalTypeProbe";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Clarity, SyntaxKind.AnonymousMethodExpression)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the anonymous method takes its natural type: no delegate type is its target, and no overload,
    /// user-defined operator, collection initializer <c>Add</c> method, or type inference chooses among candidates for
    /// it. Without a parameter list, an anonymous method has no natural type, so the list cannot be removed there. The
    /// decision is made on the outcome, wherever the anonymous method stands: the anonymous method is bound again with a
    /// parameter list that gives it another natural type, and it takes its natural type exactly when the code around it
    /// still binds as before with that type, and the anonymous method then converts to that other type, where it
    /// converted to a delegate type, or still to the same type that is not a delegate type. A delegate type as its target
    /// rejects the other type or keeps it from following, and a choice among candidates picks another one or none. An
    /// anonymous method whose position is an element of an implicitly typed array creation is decided by the elements of
    /// that array alone, before the code around the array is bound again, because the code that consumes the array's
    /// element type would reject the other type as a target would
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the anonymous method takes its natural type</returns>
    private static bool TakesNaturalType(AnonymousMethodExpressionSyntax node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (TakesNaturalTypeInImplicitlyTypedArray(node, semanticModel, cancellationToken))
        {
            return true;
        }

        var probe = node.WithParameterList(SyntaxFactory.ParameterList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Parameter(SyntaxFactory.Identifier(ProbeParameterName))
                                                                                                                         .WithType(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.IntKeyword))))));

        if (RewriteBindingUtilities.BindsAsBefore(semanticModel, node, probe, out var probeConvertedType, cancellationToken) == false)
        {
            return false;
        }

        var convertedType = semanticModel.GetTypeInfo(node, cancellationToken).ConvertedType;

        // A delegate type the anonymous method converts to came from the anonymous method itself only when it follows
        // the other natural type; a type that is not a delegate type has to stay the one it converts to
        return IsDelegateType(convertedType)
                   ? IsDelegateType(probeConvertedType) && SymbolEqualityComparer.Default.Equals(probeConvertedType, convertedType) == false
                   : SymbolEqualityComparer.Default.Equals(probeConvertedType, convertedType);
    }

    /// <summary>
    /// Determines whether the anonymous method takes its natural type as an element of an implicitly typed array
    /// creation: its position, passed on through parentheses, a branch of a conditional expression, an arm of a switch
    /// expression, and the expression a lambda or anonymous method returns, is an element of the array, and the array
    /// creation, bound alone without the anonymous method's parameter list, has no delegate type as its element type.
    /// An implicitly typed array takes its element type from its elements alone, never from the code that uses it, so
    /// without a delegate type from its other elements the array keeps no element type, or no delegate type, once the
    /// list is gone, wherever the array creation or a value taken from it stands
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the anonymous method is such an element and the array keeps no delegate element type without its parameter list</returns>
    private static bool TakesNaturalTypeInImplicitlyTypedArray(AnonymousMethodExpressionSyntax node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var arrayCreation = GetImplicitlyTypedArrayCreation(node);

        if (arrayCreation == null)
        {
            return false;
        }

        var arrayCreationWithoutList = arrayCreation.ReplaceNode(node, node.WithParameterList(null));
        var arrayType = semanticModel.GetSpeculativeTypeInfo(arrayCreation.SpanStart, arrayCreationWithoutList, SpeculativeBindingOption.BindAsExpression).Type as IArrayTypeSymbol;

        return IsDelegateType(arrayType?.ElementType) == false;
    }

    /// <summary>
    /// Gets the implicitly typed array creation whose element the anonymous method's position is. Parentheses, a branch
    /// of a conditional expression, an arm of a switch expression, and the expression an anonymous function returns, as
    /// its expression body or in a <see langword="return"/> statement, pass the position on; any other node ends it
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <returns>The array creation, or <see langword="null"/> when the position is no element of one</returns>
    private static ImplicitArrayCreationExpressionSyntax GetImplicitlyTypedArrayCreation(AnonymousMethodExpressionSyntax node)
    {
        SyntaxNode position = node;

        while (true)
        {
            switch (position.Parent)
            {
                case ParenthesizedExpressionSyntax parenthesized:
                    {
                        position = parenthesized;
                    }
                    break;

                case ConditionalExpressionSyntax conditional when conditional.Condition != position:
                    {
                        position = conditional;
                    }
                    break;

                case SwitchExpressionArmSyntax { Parent: SwitchExpressionSyntax switchExpression } arm when arm.Expression == position:
                    {
                        position = switchExpression;
                    }
                    break;

                case AnonymousFunctionExpressionSyntax function when function.ExpressionBody == position:
                    {
                        position = function;
                    }
                    break;

                case ReturnStatementSyntax returnStatement when returnStatement.Expression == position:
                    {
                        var function = returnStatement.FirstAncestorOrSelf<SyntaxNode>(static ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax);

                        if (function is not AnonymousFunctionExpressionSyntax)
                        {
                            return null;
                        }

                        position = function;
                    }
                    break;

                case InitializerExpressionSyntax initializer when initializer.IsKind(SyntaxKind.ArrayInitializerExpression):
                    {
                        var outerInitializer = initializer;

                        while (outerInitializer.Parent is InitializerExpressionSyntax parentInitializer
                               && parentInitializer.IsKind(SyntaxKind.ArrayInitializerExpression))
                        {
                            outerInitializer = parentInitializer;
                        }

                        return outerInitializer.Parent as ImplicitArrayCreationExpressionSyntax;
                    }

                default:
                    {
                        return null;
                    }
            }
        }
    }

    /// <summary>
    /// Determines whether the type is a delegate type
    /// </summary>
    /// <param name="type">Type</param>
    /// <returns><see langword="true"/> for a delegate type</returns>
    private static bool IsDelegateType(ITypeSymbol type)
    {
        return type?.TypeKind == TypeKind.Delegate;
    }

    #endregion // Methods

    #region EmptyParenthesesAnalyzerBase

    /// <inheritdoc/>
    protected override bool HasUnnecessaryParentheses(AnonymousMethodExpressionSyntax node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return node.ParameterList is { Parameters.Count: 0 }
               && TakesNaturalType(node, semanticModel, cancellationToken) == false;
    }

    /// <inheritdoc/>
    protected override Location GetDiagnosticLocation(AnonymousMethodExpressionSyntax node)
    {
        return node.ParameterList?.GetLocation() ?? node.GetLocation();
    }

    #endregion // EmptyParenthesesAnalyzerBase
}
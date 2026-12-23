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
    /// decision is made on the outcome, wherever the anonymous method stands. First, the code around it is bound again
    /// without its parameter list: when it binds as before and the anonymous method still converts to the same type, that
    /// type came from the code around it, because without the list the anonymous method has no type of its own, so it does
    /// not take its natural type. This outcome is read before any stand-in, because a stand-in also changes the type of an
    /// expression around the anonymous method that takes its type from it and another operand, such as a conditional or
    /// switch expression whose other branch or arm has a delegate type, and the code around that expression can then
    /// follow the stand-in where the anonymous method itself does not. Otherwise, the anonymous method is bound again with
    /// a parameter list that gives it another natural type, and it takes its natural type exactly when the code around it
    /// still binds as before with that type, and the anonymous method then converts to that other type, where it
    /// converted to a delegate type, or still to the same type that is not a delegate type. A delegate type as its target
    /// rejects the other type or keeps it from following, and a choice among candidates picks another one or none. An
    /// anonymous method whose position is an element of an implicitly typed array creation, and whose element keeps no
    /// delegate type of its own without the parameter list, is decided by the elements of that array alone, before the
    /// code around the array is bound again with the other type, because the code that consumes the array's element type
    /// would reject the other type as a target would
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the anonymous method takes its natural type</returns>
    private static bool TakesNaturalType(AnonymousMethodExpressionSyntax node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType(semanticModel, node, node.WithParameterList(null), cancellationToken))
        {
            return false;
        }

        if (TakesNaturalTypeInImplicitlyTypedArray(node, semanticModel))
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
    /// expression, and the expression a lambda or anonymous method returns, is an element of the array; that element,
    /// bound alone without the anonymous method's parameter list, has no delegate type; and the array creation, bound
    /// alone without the list, has no delegate type as its element type. An element that keeps a delegate type without
    /// the list got it from a conditional's other branch, a switch expression's other arm, or the declared or other
    /// returned type of an anonymous function between it and the anonymous method, which is the anonymous method's
    /// target whatever element type the array takes, so the code around the anonymous method decides it as anywhere else. An implicitly
    /// typed array takes its element type from its elements alone, never from the code that uses it, so without a
    /// delegate type from its other elements the array keeps no element type, or no delegate type, once the list is
    /// gone, wherever the array creation or a value taken from it stands
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <returns><see langword="true"/> if the anonymous method is such an element and neither the element nor the array keeps a delegate type without its parameter list</returns>
    private static bool TakesNaturalTypeInImplicitlyTypedArray(AnonymousMethodExpressionSyntax node, SemanticModel semanticModel)
    {
        var arrayCreation = GetImplicitlyTypedArrayCreation(node, out var element);

        if (arrayCreation == null)
        {
            return false;
        }

        var nodeWithoutList = node.WithParameterList(null);
        var elementWithoutList = element == node
                                     ? nodeWithoutList
                                     : element.ReplaceNode(node, nodeWithoutList);

        // The binder states no type for a lambda bound alone, so the element is bound as the only element of an
        // implicitly typed array, whose element type is then the element's own type, a lambda's natural type included
        var elementArrayWithoutList = SyntaxFactory.ImplicitArrayCreationExpression(SyntaxFactory.InitializerExpression(SyntaxKind.ArrayInitializerExpression,
                                                                                                                        SyntaxFactory.SingletonSeparatedList(elementWithoutList)));

        if (IsDelegateType(GetSpeculativeElementType(arrayCreation.SpanStart, elementArrayWithoutList, semanticModel)))
        {
            return false;
        }

        return IsDelegateType(GetSpeculativeElementType(arrayCreation.SpanStart,
                                                        arrayCreation.ReplaceNode(node, nodeWithoutList),
                                                        semanticModel)) == false;
    }

    /// <summary>
    /// Gets the element type of an implicitly typed array creation bound as an expression at a position
    /// </summary>
    /// <param name="position">Position whose binder binds the array creation</param>
    /// <param name="arrayCreation">Array creation</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <returns>The element type, or <see langword="null"/> when the array creation has no array type</returns>
    private static ITypeSymbol GetSpeculativeElementType(int position,
                                                         ImplicitArrayCreationExpressionSyntax arrayCreation,
                                                         SemanticModel semanticModel)
    {
        return (semanticModel.GetSpeculativeTypeInfo(position,
                                                     arrayCreation,
                                                     SpeculativeBindingOption.BindAsExpression).Type as IArrayTypeSymbol)?.ElementType;
    }

    /// <summary>
    /// Gets the implicitly typed array creation whose element the anonymous method's position is. Parentheses, a branch
    /// of a conditional expression, an arm of a switch expression, and the expression an anonymous function returns, as
    /// its expression body or in a <see langword="return"/> statement, pass the position on; any other node ends it
    /// </summary>
    /// <param name="node">Anonymous method</param>
    /// <param name="element">The element of the array the position reaches: the anonymous method itself, or the expression it passed its position on to</param>
    /// <returns>The array creation, or <see langword="null"/> when the position is no element of one</returns>
    private static ImplicitArrayCreationExpressionSyntax GetImplicitlyTypedArrayCreation(AnonymousMethodExpressionSyntax node,
                                                                                         out ExpressionSyntax element)
    {
        ExpressionSyntax position = node;

        element = null;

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
                        var function = returnStatement.FirstAncestorOrSelf<SyntaxNode>(static ancestor => ancestor is AnonymousFunctionExpressionSyntax
                                                                                                                   or LocalFunctionStatementSyntax
                                                                                                                   or MemberDeclarationSyntax
                                                                                                                   or AccessorDeclarationSyntax);

                        if (function is not AnonymousFunctionExpressionSyntax anonymousFunction)
                        {
                            return null;
                        }

                        position = anonymousFunction;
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

                        element = position;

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
    protected override bool HasUnnecessaryParentheses(AnonymousMethodExpressionSyntax node,
                                                      SemanticModel semanticModel,
                                                      CancellationToken cancellationToken)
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
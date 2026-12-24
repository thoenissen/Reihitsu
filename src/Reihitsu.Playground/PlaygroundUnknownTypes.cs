using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Core;

namespace Reihitsu.Playground;

/// <summary>
/// Decides which names and types of a code the compiler does not know (PLAY-022). It is the one place that tells an undeclared
/// type from a stand-in, which the compiler gives to an expression whose type it could not infer
/// </summary>
internal sealed class PlaygroundUnknownTypes
{
    #region Fields

    /// <summary>
    /// The semantic model of the code
    /// </summary>
    private readonly SemanticModel _semanticModel;

    /// <summary>
    /// The result of <see cref="IsInferredFromUnknown"/> for each symbol asked for, because variables are declared with each
    /// other
    /// </summary>
    private readonly Dictionary<ISymbol, bool> _inferredSymbols = [];

    /// <summary>
    /// The result of <see cref="IsLeftOpen"/> for each symbol and type parameter asked for, because variables are declared
    /// with each other
    /// </summary>
    private readonly Dictionary<(ISymbol Symbol, ITypeParameterSymbol Parameter), bool> _openSymbols = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="semanticModel">The semantic model of the code</param>
    internal PlaygroundUnknownTypes(SemanticModel semanticModel)
    {
        _semanticModel = semanticModel;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a type is one the code names and the compiler finds no declaration for. The compiler also gives an
    /// expression it knows nothing about an error type without a name, and a variable declared with <c>var</c> whose type it
    /// cannot infer one named <c>var</c>; both name no type of the code
    /// </summary>
    /// <param name="type">The type</param>
    /// <returns><see langword="true"/> for an undeclared type; otherwise <see langword="false"/></returns>
    internal static bool IsUndeclaredType(ITypeSymbol type)
    {
        return type is IErrorTypeSymbol
               && type.Name is not ("" or "var");
    }

    /// <summary>
    /// Gets the parameter an argument of a call belongs to when the call reaches a method
    /// </summary>
    /// <param name="argument">The argument</param>
    /// <param name="index">The index of the argument</param>
    /// <param name="parameters">The parameters of the method</param>
    /// <returns>The parameter; <see langword="null"/> when there is none</returns>
    internal static IParameterSymbol GetParameter(ArgumentSyntax argument, int index, IReadOnlyList<IParameterSymbol> parameters)
    {
        if (argument.NameColon != null)
        {
            return parameters.FirstOrDefault(parameter => parameter.Name == argument.NameColon.Name.Identifier.ValueText);
        }

        if (index < parameters.Count)
        {
            return parameters[index];
        }

        return parameters.Count > 0 && parameters[parameters.Count - 1].IsParams
                   ? parameters[parameters.Count - 1]
                   : null;
    }

    /// <summary>
    /// Determines whether a type stands in for one the compiler could not infer, so that it says nothing about the expression:
    /// an error type that names no type of the code, or the type parameter of a generic method whose type argument stayed open.
    /// Every decision that reads the type of an expression asks this first
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <param name="expression">The expression the compiler gives the type, or one built from it</param>
    /// <returns><see langword="true"/> for a stand-in; otherwise <see langword="false"/></returns>
    internal bool IsStandIn(ITypeSymbol type, ExpressionSyntax expression)
    {
        return type switch
               {
                   IErrorTypeSymbol => IsUndeclaredType(type) == false,
                   ITypeParameterSymbol parameter => IsInScope(parameter, expression) == false || IsLeftOpen(parameter, expression),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an expression holds a name the compiler finds no declaration for, or more than one that it cannot
    /// choose between, or a name whose type depends on such a name (PLAY-022). A name with declarations that do not fit, such
    /// as a method called with a wrong argument, is known
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> when the expression holds an unknown name; otherwise <see langword="false"/></returns>
    internal bool HasUnknownName(ExpressionSyntax expression)
    {
        return expression.DescendantNodesAndSelf()
                         .OfType<SimpleNameSyntax>()
                         .Any(IsUnknownName);
    }

    /// <summary>
    /// Determines whether the compiler does not know a name or its type
    /// </summary>
    /// <param name="name">The name</param>
    /// <returns><see langword="true"/> for an unknown name; otherwise <see langword="false"/></returns>
    internal bool IsUnknownName(SimpleNameSyntax name)
    {
        // The name of an argument or of a member of an anonymous type refers to nothing by itself
        if (name.Parent is NameColonSyntax or NameEqualsSyntax)
        {
            return false;
        }

        var symbolInfo = _semanticModel.GetSymbolInfo(name);
        var type = _semanticModel.GetTypeInfo(name).Type;

        if (symbolInfo.Symbol != null)
        {
            // The compiler gives the name of a method or of a type no type of its own
            type ??= symbolInfo.Symbol switch
                     {
                         IMethodSymbol method => method.ReturnType,
                         var symbol => symbol as ITypeSymbol
                     };

            return HasType(type, IsUndeclaredType)
                   || (IsUnknownType(type, name) && IsInferredFromUnknown(symbolInfo.Symbol));
        }

        // A member of a dynamic value has no symbol either
        return type?.TypeKind != TypeKind.Dynamic
               && (symbolInfo.CandidateSymbols.IsEmpty || symbolInfo.CandidateReason == CandidateReason.Ambiguous);
    }

    /// <summary>
    /// Determines whether the type a member is called on is unknown, or has an unknown base type. The base class itself never
    /// leads back to the member
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <returns><see langword="true"/> for an unknown receiver; otherwise <see langword="false"/></returns>
    internal bool IsUnknownReceiver(ExpressionSyntax receiver)
    {
        if (receiver is BaseExpressionSyntax)
        {
            return false;
        }

        var type = _semanticModel.GetTypeInfo(receiver).Type;

        return HasUnknownMembers(type)
               || ((type == null || IsUnknownType(type, receiver)) && HasUnknownName(receiver));
    }

    /// <summary>
    /// Determines whether it depends on an unknown name if an argument fits: the argument or its parameter has an unknown type.
    /// A lambda expression or an anonymous method never fits a parameter that takes no delegate
    /// </summary>
    /// <param name="expression">The argument's expression</param>
    /// <param name="parameter">The parameter the argument belongs to, or <see langword="null"/></param>
    /// <returns><see langword="true"/> for an argument that an unknown name keeps from binding; otherwise <see langword="false"/></returns>
    internal bool IsUnknownArgument(ExpressionSyntax expression, IParameterSymbol parameter)
    {
        if (parameter != null
            && HasType(parameter.Type, static part => part is IErrorTypeSymbol))
        {
            return true;
        }

        if (expression is AnonymousFunctionExpressionSyntax
            && (parameter == null || TakesLambda(parameter.Type) == false))
        {
            return false;
        }

        return (_semanticModel.GetTypeInfo(expression).Type is not { } type || IsUnknownType(type, expression))
               && HasUnknownName(expression);
    }

    /// <summary>
    /// Determines whether a type, or one it is built from, meets a condition
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <param name="condition">The condition</param>
    /// <returns><see langword="true"/> when one of the types meets the condition; otherwise <see langword="false"/></returns>
    private static bool HasType(ITypeSymbol type, Func<ITypeSymbol, bool> condition)
    {
        return type != null
               && (condition(type)
                   || type switch
                      {
                          IArrayTypeSymbol array => HasType(array.ElementType, condition),
                          IPointerTypeSymbol pointer => HasType(pointer.PointedAtType, condition),
                          INamedTypeSymbol named => named.TypeArguments.Any(argument => HasType(argument, condition))
                                                    || HasType(named.ContainingType, condition),
                          _ => false
                      });
    }

    /// <summary>
    /// Determines whether a known type is built from an undeclared one or has such a base type, so that it can have members the
    /// compiler does not see
    /// </summary>
    /// <param name="type">The type</param>
    /// <returns><see langword="true"/> when the known type can have unknown members; otherwise <see langword="false"/></returns>
    private static bool HasUnknownMembers(ITypeSymbol type)
    {
        if (type is IErrorTypeSymbol)
        {
            return false;
        }

        for (var current = type; current != null; current = current.BaseType)
        {
            if (HasType(current, IsUndeclaredType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a type parameter is declared by the code around an expression, so that the code can name it there
    /// </summary>
    /// <param name="parameter">The type parameter</param>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for a type parameter in scope; otherwise <see langword="false"/></returns>
    private static bool IsInScope(ITypeParameterSymbol parameter, ExpressionSyntax expression)
    {
        return parameter.DeclaringSyntaxReferences.Any(reference => reference.SyntaxTree == expression.SyntaxTree
                                                                    && reference.GetSyntax().Parent.Parent.Span.Contains(expression.Span));
    }

    /// <summary>
    /// Determines whether the compiler can infer the type of a symbol: that of a variable, or of a member of an anonymous type.
    /// The code writes the type of any other symbol
    /// </summary>
    /// <param name="symbol">The symbol</param>
    /// <returns><see langword="true"/> for a symbol whose type can be inferred; otherwise <see langword="false"/></returns>
    private static bool CanBeInferred(ISymbol symbol)
    {
        return symbol is ILocalSymbol
                      or IParameterSymbol
                      or IRangeVariableSymbol
                      or IPropertySymbol { ContainingType.IsAnonymousType: true };
    }

    /// <summary>
    /// Gets the expression the compiler infers the type of a symbol from
    /// </summary>
    /// <param name="symbol">The symbol</param>
    /// <returns>The initializer, or the collection of a <c>foreach</c>; <see langword="null"/> for a symbol declared in another way</returns>
    private static ExpressionSyntax GetSource(ISymbol symbol)
    {
        return symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() switch
               {
                   VariableDeclaratorSyntax declarator => declarator.Initializer?.Value,
                   ForEachStatementSyntax loop => loop.Expression,
                   AnonymousObjectMemberDeclaratorSyntax member => member.Expression,
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether a lambda expression can convert to a type: a delegate, an expression tree, or a type parameter
    /// </summary>
    /// <param name="type">The type</param>
    /// <returns><see langword="true"/> when a lambda expression can convert to the type; otherwise <see langword="false"/></returns>
    private static bool TakesLambda(ITypeSymbol type)
    {
        return type.TypeKind is TypeKind.Delegate or TypeKind.TypeParameter
               || (type is INamedTypeSymbol { Name: "Expression" } named
                   && named.TypeArguments.Any(argument => argument.TypeKind == TypeKind.Delegate));
    }

    /// <summary>
    /// Determines whether the type of an expression is one the compiler does not know, or is built from one: an undeclared type
    /// or a stand-in
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <param name="expression">The expression the compiler gives the type</param>
    /// <returns><see langword="true"/> for a type that depends on an unknown one; otherwise <see langword="false"/></returns>
    private bool IsUnknownType(ITypeSymbol type, ExpressionSyntax expression)
    {
        return HasType(type, part => IsUndeclaredType(part) || IsStandIn(part, expression));
    }

    /// <summary>
    /// Determines whether an expression has a type parameter in its type because a generic method calls itself and the compiler
    /// cannot infer the type argument, which leaves the type parameter that is also in scope: such a call is in the expression,
    /// or in the declaration of a variable in it
    /// </summary>
    /// <param name="parameter">The type parameter</param>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> when the type argument stayed open; otherwise <see langword="false"/></returns>
    private bool IsLeftOpen(ITypeParameterSymbol parameter, ExpressionSyntax expression)
    {
        return parameter.DeclaringMethod is { } method
               && expression.DescendantNodesAndSelf()
                            .Any(node => node switch
                                         {
                                             InvocationExpressionSyntax invocation => LeavesOpen(invocation, method, parameter),
                                             IdentifierNameSyntax name => IsSymbolLeftOpen(parameter, name),
                                             _ => false
                                         });
    }

    /// <summary>
    /// Determines whether a name has a type parameter in its type because of the expression that type is inferred from, as
    /// <see cref="IsLeftOpen"/> describes
    /// </summary>
    /// <param name="parameter">The type parameter</param>
    /// <param name="name">The name</param>
    /// <returns><see langword="true"/> when the type argument stayed open; otherwise <see langword="false"/></returns>
    private bool IsSymbolLeftOpen(ITypeParameterSymbol parameter, IdentifierNameSyntax name)
    {
        if (_semanticModel.GetSymbolInfo(name).Symbol is not { } symbol
            || CanBeInferred(symbol) == false)
        {
            return false;
        }

        // The entry made first ends the search in a declaration that uses its own variable
        if (_openSymbols.TryAdd((symbol, parameter), false)
            && HasType(_semanticModel.GetTypeInfo(name).Type, part => SymbolEqualityComparer.Default.Equals(part, parameter))
            && GetSource(symbol) is { } source)
        {
            _openSymbols[(symbol, parameter)] = IsLeftOpen(parameter, source);
        }

        return _openSymbols[(symbol, parameter)];
    }

    /// <summary>
    /// Determines whether a call does not bind to a generic method and neither names the type argument nor has an argument of a
    /// known type to infer it from
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <param name="method">The generic method</param>
    /// <param name="parameter">The type parameter of the method</param>
    /// <returns><see langword="true"/> when the type argument stays open; otherwise <see langword="false"/></returns>
    private bool LeavesOpen(InvocationExpressionSyntax invocation, IMethodSymbol method, ITypeParameterSymbol parameter)
    {
        var symbolInfo = _semanticModel.GetSymbolInfo(invocation);

        if (symbolInfo.Symbol != null
            || CognitiveComplexityWalker.GetInvokedName(invocation.Expression).Parent is GenericNameSyntax
            || symbolInfo.CandidateSymbols
                         .OfType<IMethodSymbol>()
                         .FirstOrDefault(candidate => CognitiveComplexityWalker.IsSameMethod(candidate, method)) is not { } called)
        {
            return false;
        }

        var parameters = method.Parameters;

        // An extension method called on a value takes the value as its first argument, whose type is known when there is a
        // candidate
        if (called.ReducedFrom != null)
        {
            if (HasTypeParameter(parameters[0].Type))
            {
                return false;
            }

            parameters = parameters.RemoveAt(0);
        }

        return invocation.ArgumentList
                         .Arguments
                         .Index()
                         .All(entry => GetParameter(entry.Item, entry.Index, parameters) is not { } target
                                       || HasTypeParameter(target.Type) == false
                                       || IsUnknownArgument(entry.Item.Expression, target));

        bool HasTypeParameter(ITypeSymbol type)
        {
            return HasType(type, part => SymbolEqualityComparer.Default.Equals(part, parameter));
        }
    }

    /// <summary>
    /// Determines whether the compiler could not infer the type of a symbol because of an unknown name in its declaration. A
    /// symbol declared without an expression of its own, as by <c>out var</c>, counts as such
    /// </summary>
    /// <param name="symbol">The symbol, whose type is a stand-in or is built from one</param>
    /// <returns><see langword="true"/> for a symbol declared with an unknown name; otherwise <see langword="false"/></returns>
    private bool IsInferredFromUnknown(ISymbol symbol)
    {
        // Only the receiver or the arguments can bring a stand-in into a written type, and their names are looked at on their own
        if (CanBeInferred(symbol) == false)
        {
            return false;
        }

        // The entry made first ends the search in a declaration that uses its own variable
        if (_inferredSymbols.TryAdd(symbol, false))
        {
            _inferredSymbols[symbol] = GetSource(symbol) is not { } source || HasUnknownName(source);
        }

        return _inferredSymbols[symbol];
    }

    #endregion // Methods
}
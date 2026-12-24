using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Core;

namespace Reihitsu.Playground;

/// <summary>
/// Decides whether a name the compiler does not know can change the total of a judged member (PLAY-024): it looks for the
/// operators and calls that do not bind because of such a name and could bind with a declaration of it, and lets the shared
/// counting count the member again as if they did
/// </summary>
internal sealed class PlaygroundUnknownNames
{
    #region Fields

    /// <summary>
    /// The semantic model of the code
    /// </summary>
    private readonly SemanticModel _semanticModel;

    /// <summary>
    /// The result of <see cref="CanBeBoolean"/> for each operand asked for, because the operators of a sequence hold each
    /// other
    /// </summary>
    private readonly Dictionary<ExpressionSyntax, (bool CanBeBoolean, HashSet<string> Unknown)> _operands = [];

    /// <summary>
    /// The result of <see cref="IsPartOfNumericTest"/> for each operator asked for, because an operator belongs to the test
    /// of the operator around it
    /// </summary>
    private readonly Dictionary<BinaryExpressionSyntax, bool> _numericTests = [];

    /// <summary>
    /// The result of <see cref="GetUndeclaredType"/> for each operator asked for, because the operators of a sequence hold
    /// each other
    /// </summary>
    private readonly Dictionary<BinaryExpressionSyntax, string> _undeclaredTypes = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="semanticModel">The semantic model of the code</param>
    private PlaygroundUnknownNames(SemanticModel semanticModel)
    {
        _semanticModel = semanticModel;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether an unknown name can change the total of a member. Each operator or call that could bind needs the
    /// expressions with unknown names below it to have a fitting type. For each of them, everything that binds once these
    /// expressions fit is counted, so operators that join into one sequence are seen together. An operator on enum flags is
    /// left out, or fits only together with the operator it is an operand of
    /// </summary>
    /// <param name="judgment">The judged member</param>
    /// <returns><see langword="true"/> when a declaration of an unknown name can give another total; otherwise <see langword="false"/></returns>
    internal static bool CanChangeTotal(CognitiveComplexityJudgment judgment)
    {
        var names = new PlaygroundUnknownNames(judgment.SemanticModel);
        var candidates = new Dictionary<SyntaxNode, HashSet<string>>();

        // A local function in the body is judged on its own
        foreach (var node in judgment.Body.DescendantNodesAndSelf(static node => node is not LocalFunctionStatementSyntax))
        {
            if (node is BinaryExpressionSyntax binary
                && names.IsUnboundBitwiseOperator(binary))
            {
                if (names.IsPartOfNumericTest(binary)
                    || names.CanBeBoolean(binary, out var unknown) == false
                    || unknown.Count == 0)
                {
                    continue;
                }

                if (names.GetUndeclaredType(binary) == null)
                {
                    candidates.Add(node, unknown);
                }
                else if (candidates.TryGetValue(GetOutermostInParentheses(binary).Parent, out var enclosing))
                {
                    candidates.Add(node, enclosing);
                }
            }
            else if (node is InvocationExpressionSyntax invocation
                     && judgment.Member != null
                     && names.CanBeRecursion(invocation, judgment.Member))
            {
                candidates.Add(node, [GetKey(invocation)]);
            }
        }

        return candidates.Values
                         .Distinct(HashSet<string>.CreateSetComparer())
                         .Any(fitting =>
                              {
                                  var assumed = candidates.Where(candidate => candidate.Value.IsSubsetOf(fitting))
                                                          .Select(candidate => candidate.Key)
                                                          .ToHashSet();

                                  return CognitiveComplexityWalker.Compute(judgment.Body,
                                                                           judgment.SemanticModel,
                                                                           judgment.Member,
                                                                           CancellationToken.None,
                                                                           assumed).Total != judgment.Complexity.Total;
                              });
    }

    /// <summary>
    /// Gets the text that identifies an expression with an unknown name, so the same expression has the same type wherever it
    /// stands in the member
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns>The text</returns>
    private static string GetKey(ExpressionSyntax expression)
    {
        return expression.ToString();
    }

    /// <summary>
    /// Gets an expression with every pair of parentheses around it
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns>The outermost parentheses; the expression itself when it stands in none</returns>
    private static ExpressionSyntax GetOutermostInParentheses(ExpressionSyntax expression)
    {
        while (expression.Parent is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized;
        }

        return expression;
    }

    /// <summary>
    /// Determines whether a type is one the compiler does not know, or is built from one
    /// </summary>
    /// <param name="type">The type</param>
    /// <returns><see langword="true"/> for a type that depends on an unknown one; otherwise <see langword="false"/></returns>
    private static bool IsUnknownType(ITypeSymbol type)
    {
        return type switch
               {
                   IErrorTypeSymbol => true,
                   IArrayTypeSymbol array => IsUnknownType(array.ElementType),
                   IPointerTypeSymbol pointer => IsUnknownType(pointer.PointedAtType),
                   INamedTypeSymbol named => named.TypeArguments.Any(IsUnknownType),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a type or one of its base types is unknown, so that it can have members the compiler does not see
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <returns><see langword="true"/> when the type can have unknown members; otherwise <see langword="false"/></returns>
    private static bool HasUnknownMembers(ITypeSymbol type)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            if (IsUnknownType(current))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the expression a member is called on
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <returns>The receiver; <see langword="null"/> for a call by the name alone</returns>
    private static ExpressionSyntax GetReceiver(InvocationExpressionSyntax invocation)
    {
        return CognitiveComplexityWalker.StripParentheses(invocation.Expression) switch
               {
                   MemberAccessExpressionSyntax memberAccess => memberAccess.Expression,
                   MemberBindingExpressionSyntax => invocation.Ancestors()
                                                              .OfType<ConditionalAccessExpressionSyntax>()
                                                              .First(access => access.WhenNotNull.Span.Contains(invocation.Span))
                                                              .Expression,
                   _ => null
               };
    }

    /// <summary>
    /// Gets the parameter an argument of a call belongs to when the call reaches a method
    /// </summary>
    /// <param name="argument">The argument</param>
    /// <param name="index">The index of the argument</param>
    /// <param name="parameters">The parameters of the method</param>
    /// <returns>The parameter; <see langword="null"/> when there is none</returns>
    private static IParameterSymbol GetParameter(ArgumentSyntax argument, int index, IReadOnlyList<IParameterSymbol> parameters)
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
    /// Creates an expression that names a parameter of the judged member, which has exactly the type the parameter needs
    /// </summary>
    /// <param name="parameter">The parameter</param>
    /// <returns>The expression</returns>
    private static ExpressionSyntax CreateParameterReference(IParameterSymbol parameter)
    {
        return SyntaxFactory.IdentifierName(SyntaxFactory.VerbatimIdentifier(default, parameter.Name, parameter.Name, default));
    }

    /// <summary>
    /// Creates a member access
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <param name="name">The name of the member</param>
    /// <returns>The member access</returns>
    private static MemberAccessExpressionSyntax CreateMemberAccess(ExpressionSyntax receiver, SimpleNameSyntax name)
    {
        return SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, receiver, name);
    }

    /// <summary>
    /// Determines whether an expression is a <c>&amp;</c>, <c>|</c>, or <c>^</c> the compiler does not bind
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for an operator that does not bind; otherwise <see langword="false"/></returns>
    private bool IsUnboundBitwiseOperator(ExpressionSyntax expression)
    {
        return expression.Kind() is SyntaxKind.BitwiseAndExpression
                                 or SyntaxKind.BitwiseOrExpression
                                 or SyntaxKind.ExclusiveOrExpression
               && _semanticModel.GetSymbolInfo(expression).Symbol == null;
    }

    /// <summary>
    /// Determines whether an operator is a test of enum flags against a number, or is itself an operand of one: directly or
    /// through parentheses, <c>~</c>, and other such operators. One inside a call, an index, or a lambda in an operand is not
    /// </summary>
    /// <param name="binary">The operator</param>
    /// <returns><see langword="true"/> when the result of the operator, or of one it is an operand of, is compared with a number; otherwise <see langword="false"/></returns>
    private bool IsPartOfNumericTest(BinaryExpressionSyntax binary)
    {
        if (_numericTests.TryGetValue(binary, out var isPart) == false)
        {
            var parent = binary.Parent;

            while (parent.Kind() is SyntaxKind.ParenthesizedExpression or SyntaxKind.BitwiseNotExpression)
            {
                parent = parent.Parent;
            }

            isPart = IsComparedWithNumber(binary)
                     || (parent is BinaryExpressionSyntax enclosing
                         && IsUnboundBitwiseOperator(enclosing)
                         && IsPartOfNumericTest(enclosing));

            _numericTests.Add(binary, isPart);
        }

        return isPart;
    }

    /// <summary>
    /// Determines whether an expression is compared with a number: by a comparison operator, or by an <c>is</c> or
    /// <c>is not</c> with a constant
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for a comparison with a number; otherwise <see langword="false"/></returns>
    private bool IsComparedWithNumber(ExpressionSyntax expression)
    {
        var compared = GetOutermostInParentheses(expression);

        return compared.Parent switch
               {
                   BinaryExpressionSyntax
                   {
                       RawKind: (int)SyntaxKind.EqualsExpression
                                or (int)SyntaxKind.NotEqualsExpression
                                or (int)SyntaxKind.LessThanExpression
                                or (int)SyntaxKind.LessThanOrEqualExpression
                                or (int)SyntaxKind.GreaterThanExpression
                                or (int)SyntaxKind.GreaterThanOrEqualExpression
                   } comparison => IsNumber(comparison.Left == compared ? comparison.Right : comparison.Left),

                   // A constant that is a name parses as a type
                   BinaryExpressionSyntax { RawKind: (int)SyntaxKind.IsExpression } test => _semanticModel.GetConstantValue(test.Right).HasValue
                                                                                            && IsNumber(test.Right),
                   IsPatternExpressionSyntax { Pattern: ConstantPatternSyntax constant } => IsNumber(constant.Expression),
                   IsPatternExpressionSyntax { Pattern: UnaryPatternSyntax { Pattern: ConstantPatternSyntax constant } } => IsNumber(constant.Expression),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an expression is a number, or a nullable one
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for a number; otherwise <see langword="false"/></returns>
    private bool IsNumber(ExpressionSyntax expression)
    {
        var type = CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(expression).Type);

        return type?.SpecialType is SpecialType.System_SByte
                                 or SpecialType.System_Byte
                                 or SpecialType.System_Int16
                                 or SpecialType.System_UInt16
                                 or SpecialType.System_Int32
                                 or SpecialType.System_UInt32
                                 or SpecialType.System_Int64
                                 or SpecialType.System_UInt64
                                 or SpecialType.System_IntPtr
                                 or SpecialType.System_UIntPtr
                                 or SpecialType.System_Decimal
                                 or SpecialType.System_Single
                                 or SpecialType.System_Double;
    }

    /// <summary>
    /// Gets the undeclared type an expression is a value of, as an enum in another file is: the compiler gives the expression
    /// this type, or the code writes it as a member of the type. <c>~</c> on such a value, and a <c>&amp;</c>, <c>|</c>, or
    /// <c>^</c> on two of them, gives such a value again
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns>The type as the code writes it; <see langword="null"/> when nothing names an undeclared type</returns>
    private string GetUndeclaredType(ExpressionSyntax expression)
    {
        expression = CognitiveComplexityWalker.StripParentheses(expression);

        if (expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.BitwiseNotExpression } complement)
        {
            return GetUndeclaredType(complement.Operand);
        }

        if (expression is BinaryExpressionSyntax binary
            && IsUnboundBitwiseOperator(binary))
        {
            if (_undeclaredTypes.TryGetValue(binary, out var type) == false)
            {
                type = GetUndeclaredType(binary.Left);
                type = type == GetUndeclaredType(binary.Right) ? type : null;

                _undeclaredTypes.Add(binary, type);
            }

            return type;
        }

        // The compiler gives an expression it knows nothing about a type without a name, and a variable declared with var whose
        // type it cannot infer a type named var
        if (CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(expression).Type) is IErrorTypeSymbol undeclared
            && undeclared.Name is not ("" or "var"))
        {
            return undeclared.ToDisplayString();
        }

        return expression is MemberAccessExpressionSyntax memberAccess
               && _semanticModel.GetSymbolInfo(memberAccess.Expression).Symbol is not INamespaceOrTypeSymbol
               && CanNameType(memberAccess.Expression)
                   ? memberAccess.Expression.ToString()
                   : null;
    }

    /// <summary>
    /// Determines whether the receiver of a member can be the name of a type: it is one, or no part of it is declared as
    /// something else, except as a value that has the name of its type
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <returns><see langword="true"/> when the receiver can name a type; otherwise <see langword="false"/></returns>
    private bool CanNameType(ExpressionSyntax receiver)
    {
        return _semanticModel.GetSymbolInfo(receiver).Symbol switch
               {
                   INamespaceOrTypeSymbol => true,
                   null => receiver switch
                           {
                               SimpleNameSyntax name => IsUnknownName(name),
                               MemberAccessExpressionSyntax memberAccess => IsUnknownName(memberAccess.Name) && CanNameType(memberAccess.Expression),
                               _ => receiver is AliasQualifiedNameSyntax
                           },
                   var value => _semanticModel.GetTypeInfo(receiver).Type is IErrorTypeSymbol type
                                && type.Name == value.Name
                                && receiver is IdentifierNameSyntax
               };
    }

    /// <summary>
    /// Determines whether an expression is a <c>bool</c>, or can be one with a declaration of the unknown names in it
    /// </summary>
    /// <param name="expression">The operand of a <c>&amp;</c>, <c>|</c>, or <c>^</c>, or such an operator itself</param>
    /// <param name="unknown">The texts of the operands with an unknown name that have to be a <c>bool</c> for it</param>
    /// <returns><see langword="true"/> when the expression can be a <c>bool</c>; otherwise <see langword="false"/></returns>
    private bool CanBeBoolean(ExpressionSyntax expression, out HashSet<string> unknown)
    {
        expression = CognitiveComplexityWalker.StripParentheses(expression);

        if (_operands.TryGetValue(expression, out var result) == false)
        {
            if (expression is BinaryExpressionSyntax binary
                && IsUnboundBitwiseOperator(binary))
            {
                // The operator of bool needs a bool on both sides
                var canLeftBeBoolean = CanBeBoolean(binary.Left, out var left);
                var canRightBeBoolean = CanBeBoolean(binary.Right, out var right);

                result = (canLeftBeBoolean && canRightBeBoolean, [.. left, .. right]);
            }
            else
            {
                var isUnknown = HasUnknownName(expression);

                result = (CanOperandBeBoolean(expression, isUnknown), isUnknown ? [GetKey(expression)] : []);
            }

            _operands.Add(expression, result);
        }

        unknown = result.Unknown;

        return result.CanBeBoolean;
    }

    /// <summary>
    /// Determines whether an operand that is no unbound operator itself is a <c>bool</c>, or can be one
    /// </summary>
    /// <param name="operand">The operand</param>
    /// <param name="isUnknown">Whether the operand holds an unknown name</param>
    /// <returns><see langword="true"/> when the operand can be a <c>bool</c>; otherwise <see langword="false"/></returns>
    private bool CanOperandBeBoolean(ExpressionSyntax operand, bool isUnknown)
    {
        if (operand.Kind() is SyntaxKind.NullLiteralExpression or SyntaxKind.DefaultLiteralExpression)
        {
            return true;
        }

        return CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(operand).Type) switch
               {
                   null or IErrorTypeSymbol => isUnknown,
                   var type => CognitiveComplexityWalker.IsBooleanOrNullableBoolean(type)
               };
    }

    /// <summary>
    /// Determines whether an expression holds a name the compiler finds no declaration for, or more than one that it cannot
    /// choose between, or a name whose type depends on such a name (PLAY-022). A name with declarations that do not fit, such
    /// as a method called with a wrong argument, is known
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> when the expression holds an unknown name; otherwise <see langword="false"/></returns>
    private bool HasUnknownName(ExpressionSyntax expression)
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
    private bool IsUnknownName(SimpleNameSyntax name)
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
            return IsUnknownType(type ?? symbolInfo.Symbol as ITypeSymbol);
        }

        // A member of a dynamic value has no symbol either
        return type?.TypeKind != TypeKind.Dynamic
               && (symbolInfo.CandidateSymbols.IsEmpty || symbolInfo.CandidateReason == CandidateReason.Ambiguous);
    }

    /// <summary>
    /// Determines whether a call that does not bind can reach the judged member with a declaration of an unknown name: the
    /// compiler binds the call to the member once every part of an unknown type has a fitting one
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <param name="member">The judged member</param>
    /// <returns><see langword="true"/> when the call can be recursion; otherwise <see langword="false"/></returns>
    private bool CanBeRecursion(InvocationExpressionSyntax invocation, IMethodSymbol member)
    {
        if (CognitiveComplexityWalker.GetInvokedName(invocation.Expression) is not { Parent: SimpleNameSyntax name }
            || name.Identifier.ValueText != member.Name
            || _semanticModel.GetSymbolInfo(invocation).Symbol != null)
        {
            return false;
        }

        // The parameter of a generic method has the type parameter as its type, which fits only where the call names or infers
        // no other type; a default value fits there
        return CanBind(invocation, name, member, CreateParameterReference)
               || CanBind(invocation, name, member, static _ => SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression));
    }

    /// <summary>
    /// Determines whether the compiler binds a call to the judged member once every part of an unknown type has a fitting one
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <param name="name">The name of the called method</param>
    /// <param name="member">The judged member</param>
    /// <param name="createArgument">Creates the argument that fits a parameter</param>
    /// <returns><see langword="true"/> when the call binds to the member; otherwise <see langword="false"/></returns>
    private bool CanBind(InvocationExpressionSyntax invocation,
                         SimpleNameSyntax name,
                         IMethodSymbol member,
                         Func<IParameterSymbol, ExpressionSyntax> createArgument)
    {
        return CreateFittingCall(invocation, name, member, createArgument) is { } call
               && _semanticModel.GetSpeculativeSymbolInfo(invocation.SpanStart,
                                                          call,
                                                          SpeculativeBindingOption.BindAsExpression).Symbol is IMethodSymbol method
               && CognitiveComplexityWalker.IsSameMethod(method, member);
    }

    /// <summary>
    /// Creates the call that a declaration of the unknown names in a call would make possible: each argument of an unknown
    /// type is one that fits the parameter it belongs to, and a receiver of an unknown type is one that has the member
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <param name="name">The name of the called method</param>
    /// <param name="member">The judged member</param>
    /// <param name="createArgument">Creates the argument that fits a parameter</param>
    /// <returns>The call; <see langword="null"/> when nothing in it is unknown or no declaration can make it reach the member</returns>
    private InvocationExpressionSyntax CreateFittingCall(InvocationExpressionSyntax invocation,
                                                         SimpleNameSyntax name,
                                                         IMethodSymbol member,
                                                         Func<IParameterSymbol, ExpressionSyntax> createArgument)
    {
        var receiver = GetReceiver(invocation);
        var isReceiverValue = receiver != null && IsValue(receiver);
        var isExtensionCall = member.IsExtensionMethod && isReceiverValue;
        var arguments = GetFittingArguments(invocation.ArgumentList,
                                            isExtensionCall ? member.Parameters.RemoveAt(0) : member.Parameters,
                                            createArgument);

        if (arguments == null)
        {
            return null;
        }

        if (receiver == null || IsUnknownReceiver(receiver) == false)
        {
            if (arguments == invocation.ArgumentList)
            {
                return null;
            }

            // The part of a conditional access behind its question mark cannot be bound alone
            return SyntaxFactory.InvocationExpression(invocation.Expression is MemberBindingExpressionSyntax
                                                          ? CreateMemberAccess(receiver, name)
                                                          : invocation.Expression,
                                                      arguments);
        }

        if (isExtensionCall)
        {
            var extended = SyntaxFactory.Argument(CreateParameterReference(member.Parameters[0]));

            return SyntaxFactory.InvocationExpression(name, arguments.WithArguments(arguments.Arguments.Insert(0, extended)));
        }

        if (member.ContainingType.ExtensionParameter is { Name.Length: > 0 } extensionParameter)
        {
            return SyntaxFactory.InvocationExpression(CreateMemberAccess(CreateParameterReference(extensionParameter), name), arguments);
        }

        // A static member cannot be called on a value; any other member of the type can be called by its name alone
        return member.IsStatic && isReceiverValue
                   ? null
                   : SyntaxFactory.InvocationExpression(name, arguments);
    }

    /// <summary>
    /// Determines whether the type a member is called on is unknown, or has an unknown base type. The base class itself never
    /// leads back to the member
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <returns><see langword="true"/> for an unknown receiver; otherwise <see langword="false"/></returns>
    private bool IsUnknownReceiver(ExpressionSyntax receiver)
    {
        if (receiver is BaseExpressionSyntax)
        {
            return false;
        }

        return _semanticModel.GetTypeInfo(receiver).Type is { } type
                   ? HasUnknownMembers(type) && (type is not IErrorTypeSymbol || HasUnknownName(receiver))
                   : HasUnknownName(receiver);
    }

    /// <summary>
    /// Determines whether a receiver is certainly a value and not a type, so that no static member can be called on it
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <returns><see langword="true"/> for a value; <see langword="false"/> for a type or a name that can be one</returns>
    private bool IsValue(ExpressionSyntax receiver)
    {
        var current = receiver;

        while (current is MemberAccessExpressionSyntax memberAccess
               && _semanticModel.GetSymbolInfo(current).Symbol == null)
        {
            current = memberAccess.Expression;
        }

        return current is not NameSyntax
               || _semanticModel.GetSymbolInfo(current).Symbol is not (null or INamespaceOrTypeSymbol);
    }

    /// <summary>
    /// Determines whether it depends on an unknown name if an argument fits: the argument or its parameter has an unknown type.
    /// A lambda expression or an anonymous method never fits a parameter that takes no delegate
    /// </summary>
    /// <param name="expression">The argument's expression</param>
    /// <param name="parameter">The parameter the argument belongs to, or <see langword="null"/></param>
    /// <returns><see langword="true"/> for an argument that an unknown name keeps from binding; otherwise <see langword="false"/></returns>
    private bool IsUnknownArgument(ExpressionSyntax expression, IParameterSymbol parameter)
    {
        if (parameter != null
            && IsUnknownType(parameter.Type))
        {
            return true;
        }

        if (expression is AnonymousFunctionExpressionSyntax
            && (parameter == null || TakesLambda(parameter.Type) == false))
        {
            return false;
        }

        return (_semanticModel.GetTypeInfo(expression).Type is not { } type || IsUnknownType(type))
               && HasUnknownName(expression);
    }

    /// <summary>
    /// Replaces each argument that is of an unknown type, or belongs to a parameter of one, by an argument that fits this
    /// parameter
    /// </summary>
    /// <param name="argumentList">The arguments</param>
    /// <param name="parameters">The parameters</param>
    /// <param name="createArgument">Creates the argument that fits a parameter</param>
    /// <returns>The arguments, the same list when nothing is unknown; <see langword="null"/> when an argument of an unknown type has no parameter</returns>
    private ArgumentListSyntax GetFittingArguments(ArgumentListSyntax argumentList,
                                                   IReadOnlyList<IParameterSymbol> parameters,
                                                   Func<IParameterSymbol, ExpressionSyntax> createArgument)
    {
        var replacements = new Dictionary<ExpressionSyntax, ExpressionSyntax>();

        foreach (var (index, argument) in argumentList.Arguments.Index())
        {
            var parameter = GetParameter(argument, index, parameters);

            if (IsUnknownArgument(argument.Expression, parameter) == false)
            {
                continue;
            }

            if (parameter == null)
            {
                return null;
            }

            var replacement = createArgument(parameter);

            // More arguments than parameters are the elements of a parameter collection
            if (parameter.IsParams
                && replacement is IdentifierNameSyntax
                && argumentList.Arguments.Count > parameters.Count)
            {
                var firstIndex = SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(0));

                replacement = SyntaxFactory.ElementAccessExpression(replacement,
                                                                    SyntaxFactory.BracketedArgumentList([SyntaxFactory.Argument(firstIndex)]));
            }

            replacements.Add(argument.Expression, replacement);
        }

        return replacements.Count == 0
                   ? argumentList
                   : argumentList.ReplaceNodes(replacements.Keys, (original, _) => replacements[original]);
    }

    #endregion // Methods
}
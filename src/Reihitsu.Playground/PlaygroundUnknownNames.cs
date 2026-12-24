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
    /// Decides which names and types of the code are unknown
    /// </summary>
    private readonly PlaygroundUnknownTypes _types;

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
        _types = new PlaygroundUnknownTypes(semanticModel);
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

        var expressionType = CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(expression).Type);

        if (PlaygroundUnknownTypes.IsUndeclaredType(expressionType))
        {
            return expressionType.ToDisplayString();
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
                               SimpleNameSyntax name => _types.IsUnknownName(name),
                               MemberAccessExpressionSyntax memberAccess => _types.IsUnknownName(memberAccess.Name)
                                                                            && CanNameType(memberAccess.Expression),
                               _ => receiver is AliasQualifiedNameSyntax
                           },
                   var value => _semanticModel.GetTypeInfo(receiver).Type is { } type
                                && PlaygroundUnknownTypes.IsUndeclaredType(type)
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
                var isUnknown = _types.HasUnknownName(expression);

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

        var type = CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(operand).Type);

        return type == null || PlaygroundUnknownTypes.IsUndeclaredType(type) || _types.IsStandIn(type, operand)
                   ? isUnknown
                   : CognitiveComplexityWalker.IsBooleanOrNullableBoolean(type);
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

        if (receiver == null || _types.IsUnknownReceiver(receiver) == false)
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
            var parameter = PlaygroundUnknownTypes.GetParameter(argument, index, parameters);

            if (_types.IsUnknownArgument(argument.Expression, parameter) == false)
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
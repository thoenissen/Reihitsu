using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Core;

namespace Reihitsu.Playground;

/// <summary>
/// Decides whether the page says that a total can differ (PLAY-024): the code uses an unknown name, and a judged member holds
/// an operator or a call by its own name that the compiler does not resolve. It reads what the compiler reports and how the
/// code is written, and never what a missing declaration would change
/// </summary>
internal sealed class PlaygroundUnknownNames
{
    #region Fields

    /// <summary>
    /// The semantic model of the code
    /// </summary>
    private readonly SemanticModel _semanticModel;

    /// <summary>
    /// The result of <see cref="ReadOperand"/> for each unresolved operator, because the operators of a sequence hold each
    /// other
    /// </summary>
    private readonly Dictionary<ExpressionSyntax, (bool CannotBeBoolean, string UndeclaredType)> _operators = [];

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
    /// Determines whether a total can differ from the one RH2009 computes in the project
    /// </summary>
    /// <param name="judgments">The judged members of one code</param>
    /// <returns><see langword="true"/> when the page shows the line; otherwise <see langword="false"/></returns>
    internal static bool CanTotalDiffer(IReadOnlyList<CognitiveComplexityJudgment> judgments)
    {
        if (judgments.Count == 0)
        {
            return false;
        }

        var names = new PlaygroundUnknownNames(judgments[0].SemanticModel);

        return judgments.Any(names.HasUnresolvedPart)
               && names.UsesUnknownName();
    }

    /// <summary>
    /// Gets the <c>&amp;</c>, <c>|</c>, or <c>^</c> an expression is an operand of, directly or through parentheses and
    /// <c>~</c>
    /// </summary>
    /// <param name="operand">The expression</param>
    /// <returns>The operator; <see langword="null"/> when the expression is no such operand</returns>
    private static BinaryExpressionSyntax GetEnclosingOperator(ExpressionSyntax operand)
    {
        var parent = operand.Parent;

        while (parent.Kind() is SyntaxKind.ParenthesizedExpression or SyntaxKind.BitwiseNotExpression)
        {
            parent = parent.Parent;
        }

        return parent is BinaryExpressionSyntax binary && IsBitwiseOperator(binary)
                   ? binary
                   : null;
    }

    /// <summary>
    /// Gets the name an error is about. The compiler marks the name itself, or it with what stands in front of it: <c>.Name</c>
    /// behind a <c>?</c>, the namespace of a type in an expression, or the whole operand. Where a type is written, it marks the name
    /// itself, but the whole <c>T.Item</c> for a member of a type parameter, which gives no name here
    /// </summary>
    /// <param name="node">The node the compiler marks</param>
    /// <returns>The last name of the node; <see langword="null"/> when the node is no simple name and no access to a member</returns>
    private static SimpleNameSyntax GetMarkedName(SyntaxNode node)
    {
        return node switch
               {
                   SimpleNameSyntax name => name,
                   MemberBindingExpressionSyntax memberBinding => memberBinding.Name,
                   MemberAccessExpressionSyntax memberAccess => memberAccess.Name,
                   ParenthesizedExpressionSyntax parenthesized => GetMarkedName(parenthesized.Expression),
                   PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppression => GetMarkedName(suppression.Operand),
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether an expression is a <c>&amp;</c>, <c>|</c>, or <c>^</c>
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for one of the three operators; otherwise <see langword="false"/></returns>
    private static bool IsBitwiseOperator(ExpressionSyntax expression)
    {
        return expression.Kind() is SyntaxKind.BitwiseAndExpression
                                 or SyntaxKind.BitwiseOrExpression
                                 or SyntaxKind.ExclusiveOrExpression;
    }

    /// <summary>
    /// Determines whether a type is one of the numeric types of C#
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <returns><see langword="true"/> for a numeric type; otherwise <see langword="false"/></returns>
    private static bool IsNumeric(ITypeSymbol type)
    {
        return type?.SpecialType is (>= SpecialType.System_SByte and <= SpecialType.System_Double)
                                 or SpecialType.System_IntPtr
                                 or SpecialType.System_UIntPtr;
    }

    /// <summary>
    /// Determines whether a type is one that the code names and the compiler finds no declaration for. Where the compiler cannot
    /// infer a type, it reports an error type without a name or one named <c>var</c>
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/></param>
    /// <returns><see langword="true"/> for an undeclared type; otherwise <see langword="false"/></returns>
    private static bool IsUndeclaredType(ITypeSymbol type)
    {
        return type is IErrorTypeSymbol { Name: not ("" or "var") };
    }

    /// <summary>
    /// Determines whether the scored part of a member holds an operator or a call by the member's own name that the compiler
    /// does not resolve and that is under no exception
    /// </summary>
    /// <param name="judgment">The judged member</param>
    /// <returns><see langword="true"/> when the member holds one; otherwise <see langword="false"/></returns>
    private bool HasUnresolvedPart(CognitiveComplexityJudgment judgment)
    {
        // The increment of a recursion is the only one for a name. It counts once, however many calls there are
        var calledName = judgment.Complexity.Increments.Any(increment => increment.Token.IsKind(SyntaxKind.IdentifierToken))
                             ? null
                             : judgment.Member?.Name;

        // A local function in the body is judged on its own
        return judgment.Body
                       .DescendantNodesAndSelf(static node => node is not LocalFunctionStatementSyntax)
                       .Any(node => node switch
                                    {
                                        BinaryExpressionSyntax binary => IsUnresolvedOperator(binary)
                                                                         && ReadOperand(binary) is (false, null)
                                                                         && IsPartOfNumericTest(binary) == false,
                                        InvocationExpressionSyntax invocation => IsUnresolvedCall(invocation, calledName),
                                        _ => false
                                    });
    }

    /// <summary>
    /// Determines whether the code uses an unknown name anywhere, which takes an error of the compiler. Without one, a name
    /// needs no declaration, as <c>nameof</c>, or belongs to a value whose type the compiler cannot infer
    /// </summary>
    /// <returns><see langword="true"/> when the code uses an unknown name; otherwise <see langword="false"/></returns>
    private bool UsesUnknownName()
    {
        return _semanticModel.GetDiagnostics()
                             .Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error
                                                && IsAboutUnknownName(diagnostic));
    }

    /// <summary>
    /// Determines whether an error is about an unknown name. The name is asked for a declaration, whatever the error says: where
    /// a <c>lock</c> or <c>using</c> holds an unknown member, the compiler reports only that its type does not fit
    /// </summary>
    /// <param name="diagnostic">The error</param>
    /// <returns><see langword="true"/> for an error about an unknown name; otherwise <see langword="false"/></returns>
    private bool IsAboutUnknownName(Diagnostic diagnostic)
    {
        var root = _semanticModel.SyntaxTree.GetRoot();
        var span = diagnostic.Location.SourceSpan;

        switch (diagnostic.Id)
        {
            // The name stands in a declaration, which has a symbol of its own: no member to override, no such extern alias, no
            // such member of the interface. An indexer or operator has no name
            case "CS0115":
            case "CS0430":
            case "CS0539":
                {
                    return root.FindToken(span.Start).IsKind(SyntaxKind.IdentifierToken);
                }

            // A positional pattern gives a name that the type does not have. The compiler gives the parameter at its position
            case "CS8517":
                {
                    return true;
                }

            // A call or an extension property has more than one declaration. The compiler gives them as unfit ones
            case "CS0121":
            case "CS9339":
                {
                    return GetMarkedName(root.FindNode(span, getInnermostNodeForTie: true)) is { } name
                           && _semanticModel.GetSymbolInfo(name).Symbol == null;
                }

            default:
                {
                    return GetMarkedName(root.FindNode(span, getInnermostNodeForTie: true)) is { } name
                           && IsUnknown(name);
                }
        }
    }

    /// <summary>
    /// Determines whether the compiler finds no declaration for a name, or more than one that it cannot choose between
    /// (PLAY-022)
    /// </summary>
    /// <param name="name">The name</param>
    /// <returns><see langword="true"/> for an unknown name; otherwise <see langword="false"/></returns>
    private bool IsUnknown(SimpleNameSyntax name)
    {
        var symbolInfo = _semanticModel.GetSymbolInfo(name);

        return symbolInfo.Symbol == null
               && (symbolInfo.CandidateSymbols.IsEmpty || symbolInfo.CandidateReason == CandidateReason.Ambiguous);
    }

    /// <summary>
    /// Determines whether the compiler reports the operator or method that is used, or leaves the choice to run time
    /// </summary>
    /// <param name="expression">The operator or call</param>
    /// <returns><see langword="true"/> when it is resolved; otherwise <see langword="false"/></returns>
    private bool IsResolved(ExpressionSyntax expression)
    {
        var symbolInfo = _semanticModel.GetSymbolInfo(expression);

        return symbolInfo.Symbol != null || symbolInfo.CandidateReason == CandidateReason.LateBound;
    }

    /// <summary>
    /// Determines whether an expression is a <c>&amp;</c>, <c>|</c>, or <c>^</c> that the compiler does not resolve
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for an unresolved operator; otherwise <see langword="false"/></returns>
    private bool IsUnresolvedOperator(ExpressionSyntax expression)
    {
        return IsBitwiseOperator(expression) && IsResolved(expression) == false;
    }

    /// <summary>
    /// Determines whether a call has a name, is not on <c>base</c>, and is not resolved
    /// </summary>
    /// <param name="invocation">The call</param>
    /// <param name="name">The name, or <see langword="null"/> when no call counts</param>
    /// <returns><see langword="true"/> for such a call; otherwise <see langword="false"/></returns>
    private bool IsUnresolvedCall(InvocationExpressionSyntax invocation, string name)
    {
        return CognitiveComplexityWalker.GetInvokedName(invocation.Expression).ValueText == name
               && CognitiveComplexityWalker.StripParentheses(invocation.Expression) is not MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax }
               && IsResolved(invocation) == false;
    }

    /// <summary>
    /// Gets the type the compiler reports for an expression
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns>The type, <c>T</c> for a <c>T?</c>; <see langword="null"/> when there is none</returns>
    private ITypeSymbol GetReportedType(ExpressionSyntax expression)
    {
        return CognitiveComplexityWalker.StripNullable(_semanticModel.GetTypeInfo(expression).Type);
    }

    /// <summary>
    /// Reads off an operand what two of the exceptions need. <c>~</c> on an operand, and an unresolved operator, are judged by
    /// their own operands
    /// </summary>
    /// <param name="expression">The operand of a <c>&amp;</c>, <c>|</c>, or <c>^</c>, or such an operator itself</param>
    /// <returns>Whether the operand cannot be a <c>bool</c>, because it has another built-in type or a known enum, and the undeclared type it is a value of, by the name the compiler reports or the code writes, <see langword="null"/> when nothing names one</returns>
    private (bool CannotBeBoolean, string UndeclaredType) ReadOperand(ExpressionSyntax expression)
    {
        expression = CognitiveComplexityWalker.StripParentheses(expression);

        if (expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.BitwiseNotExpression } complement)
        {
            return ReadOperand(complement.Operand);
        }

        if (IsUnresolvedOperator(expression) == false)
        {
            return (HasOtherBuiltInType(expression), GetUndeclaredType(expression));
        }

        if (_operators.TryGetValue(expression, out var result) == false)
        {
            var binary = (BinaryExpressionSyntax)expression;
            var left = ReadOperand(binary.Left);
            var right = ReadOperand(binary.Right);

            result = (left.CannotBeBoolean || right.CannotBeBoolean, left.UndeclaredType == right.UndeclaredType ? left.UndeclaredType : null);

            _operators.Add(expression, result);
        }

        return result;
    }

    /// <summary>
    /// Determines whether the compiler reports a built-in type other than <c>bool</c>, or an enum it knows, for an expression
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for such a type or its nullable form; otherwise <see langword="false"/></returns>
    private bool HasOtherBuiltInType(ExpressionSyntax expression)
    {
        var type = GetReportedType(expression);

        return IsNumeric(type)
               || type?.SpecialType is SpecialType.System_Char or SpecialType.System_String or SpecialType.System_Object
               || type?.TypeKind is TypeKind.Enum or TypeKind.Dynamic;
    }

    /// <summary>
    /// Gets the undeclared type an expression is a value of, as an enum in another file is: the compiler reports this type, or
    /// the code writes the value as a member of the type
    /// </summary>
    /// <param name="expression">The expression, which is none of the three operators and no <c>~</c></param>
    /// <returns>The type, by the name the compiler reports or the code writes; <see langword="null"/> when nothing names an undeclared type</returns>
    private string GetUndeclaredType(ExpressionSyntax expression)
    {
        var type = GetReportedType(expression);

        if (IsUndeclaredType(type))
        {
            return type.ToDisplayString();
        }

        return expression is MemberAccessExpressionSyntax memberAccess
               && NamesUndeclaredType(memberAccess.Expression)
                   ? memberAccess.Expression.ToString()
                   : null;
    }

    /// <summary>
    /// Determines whether the receiver of a member is written as the name of an undeclared type: its last name is unknown and
    /// no name in front of it is a value, or it is a value that has the name of its type
    /// </summary>
    /// <param name="receiver">The receiver</param>
    /// <returns><see langword="true"/> for the name of an undeclared type; otherwise <see langword="false"/></returns>
    private bool NamesUndeclaredType(ExpressionSyntax receiver)
    {
        return receiver switch
               {
                   IdentifierNameSyntax name when _semanticModel.GetSymbolInfo(name).Symbol is { } value => GetReportedType(name) is var type
                                                                                                            && IsUndeclaredType(type)
                                                                                                            && type.Name == value.Name,
                   SimpleNameSyntax name => IsUnknown(name),
                   AliasQualifiedNameSyntax name => IsUnknown(name.Name),
                   MemberAccessExpressionSyntax memberAccess => IsUnknown(memberAccess.Name)
                                                                && (_semanticModel.GetSymbolInfo(memberAccess.Expression).Symbol is INamespaceOrTypeSymbol
                                                                    || NamesUndeclaredType(memberAccess.Expression)),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the result of an operator is compared with a number, or the operator is an operand of one whose
    /// result is
    /// </summary>
    /// <param name="binary">The operator</param>
    /// <returns><see langword="true"/> for a part of such a test; otherwise <see langword="false"/></returns>
    private bool IsPartOfNumericTest(BinaryExpressionSyntax binary)
    {
        for (var current = binary; current != null; current = GetEnclosingOperator(current))
        {
            if (IsComparedWithNumber(current))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether an expression is compared with a number: by a comparison operator, or by an <c>is</c> or
    /// <c>is not</c> with a constant
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns><see langword="true"/> for a comparison with a number; otherwise <see langword="false"/></returns>
    private bool IsComparedWithNumber(ExpressionSyntax expression)
    {
        while (expression.Parent is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized;
        }

        return expression.Parent switch
               {
                   BinaryExpressionSyntax
                   {
                       RawKind: (int)SyntaxKind.EqualsExpression
                                or (int)SyntaxKind.NotEqualsExpression
                                or (int)SyntaxKind.LessThanExpression
                                or (int)SyntaxKind.LessThanOrEqualExpression
                                or (int)SyntaxKind.GreaterThanExpression
                                or (int)SyntaxKind.GreaterThanOrEqualExpression
                   } comparison => IsNumber(comparison.Left == expression ? comparison.Right : comparison.Left),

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
        return IsNumeric(GetReportedType(expression));
    }

    #endregion // Methods
}
using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Computes the cognitive complexity of a judged body as the list of its increments (RH2009-003) and whether one of its
/// structures with a nesting increment lies in the nested part of a nesting construct other than a lambda expression or an
/// anonymous method (RH2009-004). Local functions declared in the body are left out; the bodies of lambda expressions and anonymous
/// methods count one nesting level deeper (RH2009-005). Code that a conditional directive excludes is disabled text,
/// which the walk does not visit (SHARED-DIAG-008)
/// </summary>
internal sealed class CognitiveComplexityWalker : CSharpSyntaxWalker
{
    #region Fields

    /// <summary>
    /// Name that a call of the judged member uses, or <see langword="null"/> for a member that no call reaches by its name
    /// </summary>
    private readonly string _ownName;

    /// <summary>
    /// Whether a call on <c>this</c> reaches the judged member: it reaches a method and never a local function
    /// </summary>
    private readonly bool _isCalledOnThis;

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// Increments counted so far, recursion left out
    /// </summary>
    private readonly List<CognitiveComplexityIncrement> _increments = [];

    /// <summary>
    /// Number of nesting constructs whose nested part contains the current node
    /// </summary>
    private int _nesting;

    /// <summary>
    /// Number of nesting constructs other than lambda expressions and anonymous methods whose nested part contains the
    /// current node
    /// </summary>
    private int _structuralNesting;

    /// <summary>
    /// Whether the combinators of the current pattern are counted: those of the pattern of an <c>is</c> expression are,
    /// those of a case label and of a switch expression arm are not
    /// </summary>
    private bool _countsPatternCombinators;

    /// <summary>
    /// The name in the call by the judged member's own name whose name comes first in the source, or <see langword="null"/>
    /// when no such call was found so far
    /// </summary>
    private SyntaxToken? _recursion;

    /// <summary>
    /// Whether a structure with a nesting increment lies in the nested part of a nesting construct other than a lambda
    /// expression or an anonymous method
    /// </summary>
    private bool _hasNestedStructure;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="member">Declaration of the judged member</param>
    /// <param name="cancellationToken">Cancellation token</param>
    private CognitiveComplexityWalker(SyntaxNode member, CancellationToken cancellationToken)
    {
        // No call by its name reaches an explicit interface implementation
        _ownName = member switch
                   {
                       MethodDeclarationSyntax { ExplicitInterfaceSpecifier: null } method => method.Identifier.ValueText,
                       LocalFunctionStatementSyntax localFunction => localFunction.Identifier.ValueText,
                       _ => null
                   };
        _isCalledOnThis = member is MethodDeclarationSyntax;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Computes the cognitive complexity of a judged body
    /// </summary>
    /// <param name="body">Block body, the expression of an expression body, or the value of a field, event, or property initializer</param>
    /// <param name="member">Declaration of the judged member; the calls by the own name of a method or local function count as recursion</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Cognitive complexity</returns>
    internal static CognitiveComplexity Compute(SyntaxNode body, SyntaxNode member, CancellationToken cancellationToken)
    {
        var walker = new CognitiveComplexityWalker(member, cancellationToken);

        walker.Visit(body);

        if (walker._recursion != null)
        {
            walker.AddIncrement(walker._recursion.Value);
        }

        return new CognitiveComplexity(walker._increments, walker._hasNestedStructure);
    }

    /// <summary>
    /// Strips the parentheses around an expression
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The expression inside every pair of parentheses</returns>
    private static ExpressionSyntax StripParentheses(ExpressionSyntax expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        return expression;
    }

    /// <summary>
    /// Strips what changes neither which name an expression calls nor on what: every pair of parentheses and every
    /// null-forgiving <c>!</c> around it
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns>The expression inside</returns>
    private static ExpressionSyntax StripParenthesesAndNullForgiving(ExpressionSyntax expression)
    {
        expression = StripParentheses(expression);

        while (expression.IsKind(SyntaxKind.SuppressNullableWarningExpression))
        {
            expression = StripParentheses(((PostfixUnaryExpressionSyntax)expression).Operand);
        }

        return expression;
    }

    /// <summary>
    /// Determines whether a binary expression is a binary logical operator, <c>&amp;&amp;</c> or <c>||</c>. The operators
    /// <c>&amp;</c>, <c>|</c>, and <c>^</c> never are, whatever their operands
    /// </summary>
    /// <param name="expression">Binary expression</param>
    /// <returns><see langword="true"/> for a binary logical operator; otherwise <see langword="false"/></returns>
    private static bool IsLogicalOperator(BinaryExpressionSyntax expression)
    {
        return expression.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression;
    }

    /// <summary>
    /// Collects the operators of a tree of binary logical operators joined directly or through parentheses, in source
    /// order
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <param name="operators">Collected operators</param>
    private static void CollectLogicalOperators(ExpressionSyntax expression, List<SyntaxToken> operators)
    {
        if (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            CollectLogicalOperators(parenthesized.Expression, operators);
        }
        else if (expression is BinaryExpressionSyntax binary
                 && IsLogicalOperator(binary))
        {
            CollectLogicalOperators(binary.Left, operators);
            operators.Add(binary.OperatorToken);
            CollectLogicalOperators(binary.Right, operators);
        }
    }

    /// <summary>
    /// Determines whether a binary logical operator is the root of its tree: no binary logical operator holds it
    /// directly or through parentheses
    /// </summary>
    /// <param name="expression">Binary logical operator</param>
    /// <returns><see langword="true"/> for the root of a tree; otherwise <see langword="false"/></returns>
    private static bool IsLogicalTreeRoot(ExpressionSyntax expression)
    {
        var parent = expression.Parent;

        while (parent is ParenthesizedExpressionSyntax)
        {
            parent = parent.Parent;
        }

        return parent is not BinaryExpressionSyntax binary
               || IsLogicalOperator(binary) == false;
    }

    /// <summary>
    /// Collects the combinators of a tree of binary patterns joined directly or through parenthesized patterns, in
    /// source order
    /// </summary>
    /// <param name="pattern">Pattern</param>
    /// <param name="operators">Collected combinators</param>
    private static void CollectCombinators(PatternSyntax pattern, List<SyntaxToken> operators)
    {
        switch (pattern)
        {
            case BinaryPatternSyntax binary:
                {
                    CollectCombinators(binary.Left, operators);
                    operators.Add(binary.OperatorToken);
                    CollectCombinators(binary.Right, operators);
                }
                break;

            case ParenthesizedPatternSyntax parenthesized:
                {
                    CollectCombinators(parenthesized.Pattern, operators);
                }
                break;
        }
    }

    /// <summary>
    /// Adds an increment of 1 without nesting points
    /// </summary>
    /// <param name="token">Token the increment is for</param>
    private void AddIncrement(SyntaxToken token)
    {
        _increments.Add(new CognitiveComplexityIncrement(token, 0));
    }

    /// <summary>
    /// Adds an increment for each sequence of one tree of operators: for the first operator in source order and for each
    /// operator that differs from the operator before it
    /// </summary>
    /// <param name="operators">Operators of the tree in source order</param>
    private void AddSequences(List<SyntaxToken> operators)
    {
        for (var index = 0; index < operators.Count; index++)
        {
            if (index == 0
                || operators[index].RawKind != operators[index - 1].RawKind)
            {
                AddIncrement(operators[index]);
            }
        }
    }

    /// <summary>
    /// Adds the increment of a structure with a nesting increment: 1 plus the nesting level
    /// </summary>
    /// <param name="token">Token the increment is for</param>
    private void AddNestingStructure(SyntaxToken token)
    {
        _increments.Add(new CognitiveComplexityIncrement(token, _nesting));

        if (_structuralNesting > 0)
        {
            _hasNestedStructure = true;
        }
    }

    /// <summary>
    /// Visits the nested part of a nesting construct one nesting level deeper
    /// </summary>
    /// <param name="node">Node of the nested part, or <see langword="null"/></param>
    /// <param name="isLambda">Whether the construct is a lambda expression or an anonymous method</param>
    private void VisitNested(SyntaxNode node, bool isLambda = false)
    {
        if (node == null)
        {
            return;
        }

        _nesting++;

        if (isLambda == false)
        {
            _structuralNesting++;
        }

        Visit(node);

        if (isLambda == false)
        {
            _structuralNesting--;
        }

        _nesting--;
    }

    /// <summary>
    /// Visits a pattern, counting its combinators or not
    /// </summary>
    /// <param name="pattern">Pattern</param>
    /// <param name="countsCombinators">Whether the combinators of the pattern are counted</param>
    private void VisitPattern(PatternSyntax pattern, bool countsCombinators)
    {
        var previous = _countsPatternCombinators;

        _countsPatternCombinators = countsCombinators;

        Visit(pattern);

        _countsPatternCombinators = previous;
    }

    /// <summary>
    /// Determines whether an invocation is a call by the judged member's own name: with no receiver or, for a method, on
    /// <c>this</c>. The name and the receiver alone decide, not what the call binds to (RH2009-008)
    /// </summary>
    /// <param name="node">Invocation</param>
    /// <param name="name">The called name</param>
    /// <returns><see langword="true"/> for a call by the own name; otherwise <see langword="false"/></returns>
    private bool IsCallByOwnName(InvocationExpressionSyntax node, out SyntaxToken name)
    {
        var (called, receiver) = StripParenthesesAndNullForgiving(node.Expression) switch
                                 {
                                     SimpleNameSyntax simpleName => (simpleName, null),
                                     MemberAccessExpressionSyntax memberAccess when _isCalledOnThis => (memberAccess.Name, memberAccess.Expression),
                                     MemberBindingExpressionSyntax memberBinding when _isCalledOnThis => (memberBinding.Name, FluentChainAnalysisHelper.GetConditionalAccess(memberBinding).Expression),
                                     _ => ((SimpleNameSyntax)null, (ExpressionSyntax)null)
                                 };

        name = called?.Identifier ?? default;

        return called != null
               && name.ValueText == _ownName
               && (receiver == null || StripParenthesesAndNullForgiving(receiver) is ThisExpressionSyntax);
    }

    /// <summary>
    /// Visits an <c>if</c> statement with its <c>else</c> clauses as one nesting construct
    /// </summary>
    /// <param name="node">The <c>if</c> statement that starts the chain</param>
    private void VisitIfChain(IfStatementSyntax node)
    {
        AddNestingStructure(node.IfKeyword);

        while (true)
        {
            Visit(node.Condition);
            VisitNested(node.Statement);

            if (node.Else == null)
            {
                return;
            }

            AddIncrement(node.Else.ElseKeyword);

            if (node.Else.Statement is IfStatementSyntax elseIf)
            {
                node = elseIf;

                continue;
            }

            VisitNested(node.Else.Statement);

            return;
        }
    }

    /// <summary>
    /// Visits a conditional expression with the conditional expressions that continue its chain as one nesting construct
    /// </summary>
    /// <param name="node">The conditional expression that starts the chain</param>
    private void VisitConditionalChain(ConditionalExpressionSyntax node)
    {
        AddNestingStructure(node.QuestionToken);

        while (true)
        {
            Visit(node.Condition);
            VisitNested(node.WhenTrue);

            if (StripParentheses(node.WhenFalse) is ConditionalExpressionSyntax continuation)
            {
                AddIncrement(continuation.QuestionToken);
                node = continuation;

                continue;
            }

            VisitNested(node.WhenFalse);

            return;
        }
    }

    /// <summary>
    /// Visits a lambda expression or an anonymous method: its body one nesting level deeper, the rest at the level where
    /// it is written
    /// </summary>
    /// <param name="node">Lambda expression or anonymous method</param>
    private void VisitAnonymousFunction(AnonymousFunctionExpressionSyntax node)
    {
        foreach (var child in node.ChildNodes())
        {
            if (child == node.Body)
            {
                VisitNested(child, true);
            }
            else
            {
                Visit(child);
            }
        }
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override void Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        base.Visit(node);
    }

    /// <inheritdoc/>
    public override void VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
    {
        // A local function is judged on its own and does not count toward the body that holds it (RH2009-005)
    }

    /// <inheritdoc/>
    public override void VisitIfStatement(IfStatementSyntax node)
    {
        VisitIfChain(node);
    }

    /// <inheritdoc/>
    public override void VisitConditionalExpression(ConditionalExpressionSyntax node)
    {
        VisitConditionalChain(node);
    }

    /// <inheritdoc/>
    public override void VisitSwitchStatement(SwitchStatementSyntax node)
    {
        AddNestingStructure(node.SwitchKeyword);

        Visit(node.Expression);

        foreach (var section in node.Sections)
        {
            VisitNested(section);
        }
    }

    /// <inheritdoc/>
    public override void VisitCasePatternSwitchLabel(CasePatternSwitchLabelSyntax node)
    {
        VisitPattern(node.Pattern, false);
        Visit(node.WhenClause);
    }

    /// <inheritdoc/>
    public override void VisitSwitchExpression(SwitchExpressionSyntax node)
    {
        AddNestingStructure(node.SwitchKeyword);

        Visit(node.GoverningExpression);

        foreach (var arm in node.Arms)
        {
            VisitNested(arm);
        }
    }

    /// <inheritdoc/>
    public override void VisitSwitchExpressionArm(SwitchExpressionArmSyntax node)
    {
        VisitPattern(node.Pattern, false);
        Visit(node.WhenClause);
        Visit(node.Expression);
    }

    /// <inheritdoc/>
    public override void VisitIsPatternExpression(IsPatternExpressionSyntax node)
    {
        Visit(node.Expression);
        VisitPattern(node.Pattern, true);
    }

    /// <inheritdoc/>
    public override void VisitBinaryPattern(BinaryPatternSyntax node)
    {
        var parent = node.Parent;

        while (parent is ParenthesizedPatternSyntax)
        {
            parent = parent.Parent;
        }

        if (_countsPatternCombinators
            && parent is not BinaryPatternSyntax)
        {
            var operators = new List<SyntaxToken>();

            CollectCombinators(node, operators);

            AddSequences(operators);
        }

        base.VisitBinaryPattern(node);
    }

    /// <inheritdoc/>
    public override void VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        if (IsLogicalOperator(node)
            && IsLogicalTreeRoot(node))
        {
            var operators = new List<SyntaxToken>();

            CollectLogicalOperators(node, operators);

            AddSequences(operators);
        }

        base.VisitBinaryExpression(node);
    }

    /// <inheritdoc/>
    public override void VisitForStatement(ForStatementSyntax node)
    {
        AddNestingStructure(node.ForKeyword);

        Visit(node.Declaration);

        foreach (var initializer in node.Initializers)
        {
            Visit(initializer);
        }

        Visit(node.Condition);

        foreach (var incrementor in node.Incrementors)
        {
            Visit(incrementor);
        }

        VisitNested(node.Statement);
    }

    /// <inheritdoc/>
    public override void VisitForEachStatement(ForEachStatementSyntax node)
    {
        AddNestingStructure(node.ForEachKeyword);

        Visit(node.Expression);
        VisitNested(node.Statement);
    }

    /// <inheritdoc/>
    public override void VisitForEachVariableStatement(ForEachVariableStatementSyntax node)
    {
        AddNestingStructure(node.ForEachKeyword);

        Visit(node.Variable);
        Visit(node.Expression);
        VisitNested(node.Statement);
    }

    /// <inheritdoc/>
    public override void VisitWhileStatement(WhileStatementSyntax node)
    {
        AddNestingStructure(node.WhileKeyword);

        Visit(node.Condition);
        VisitNested(node.Statement);
    }

    /// <inheritdoc/>
    public override void VisitDoStatement(DoStatementSyntax node)
    {
        AddNestingStructure(node.DoKeyword);

        VisitNested(node.Statement);
        Visit(node.Condition);
    }

    /// <inheritdoc/>
    public override void VisitCatchClause(CatchClauseSyntax node)
    {
        AddNestingStructure(node.CatchKeyword);

        Visit(node.Declaration);
        Visit(node.Filter);
        VisitNested(node.Block);
    }

    /// <inheritdoc/>
    public override void VisitGotoStatement(GotoStatementSyntax node)
    {
        AddIncrement(node.GotoKeyword);

        base.VisitGotoStatement(node);
    }

    /// <inheritdoc/>
    public override void VisitInvocationExpression(InvocationExpressionSyntax node)
    {
        // The walk reaches the call at the end of a chain before the calls in front of it
        if (_ownName != null
            && IsCallByOwnName(node, out var name)
            && (_recursion == null || name.SpanStart < _recursion.Value.SpanStart))
        {
            _recursion = name;
        }

        base.VisitInvocationExpression(node);
    }

    /// <inheritdoc/>
    public override void VisitSimpleLambdaExpression(SimpleLambdaExpressionSyntax node)
    {
        VisitAnonymousFunction(node);
    }

    /// <inheritdoc/>
    public override void VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node)
    {
        VisitAnonymousFunction(node);
    }

    /// <inheritdoc/>
    public override void VisitAnonymousMethodExpression(AnonymousMethodExpressionSyntax node)
    {
        VisitAnonymousFunction(node);
    }

    #endregion // CSharpSyntaxVisitor
}
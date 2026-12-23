using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Analyzer.Rules.Spacing;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5111: Assignments must have proper line breaks
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5111AssignmentsMustHaveProperLineBreaksAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5111";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5111AssignmentsMustHaveProperLineBreaksAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzing all <see cref="AssignmentExpressionSyntax"/> occurrences, whichever operator they have and wherever they
    /// stand
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAssignmentExpression(SyntaxNodeAnalysisContext context)
    {
        var assignment = (AssignmentExpressionSyntax)context.Node;

        CheckAssignment(context, assignment.Left, assignment.OperatorToken, assignment.Right, assignment.GetLocation());
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.VariableDeclaration"/> occurrences
    /// </summary>
    /// <param name="context">Context</param>
    private void OnVariableDeclaration(SyntaxNodeAnalysisContext context)
    {
        var declaration = (VariableDeclarationSyntax)context.Node;

        foreach (var variable in declaration.Variables)
        {
            if (variable.Initializer != null)
            {
                var identifier = variable.Identifier;

                CheckAssignment(context, identifier, variable.Initializer.EqualsToken, variable.Initializer.Value, variable.GetLocation());
            }
        }
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.PropertyDeclaration"/> occurrences
    /// </summary>
    /// <param name="context">Context</param>
    private void OnPropertyDeclaration(SyntaxNodeAnalysisContext context)
    {
        var property = (PropertyDeclarationSyntax)context.Node;

        if (property.Initializer != null)
        {
            var target = property.AccessorList == null
                             ? (SyntaxNodeOrToken)property.Identifier
                             : property.AccessorList.CloseBraceToken;

            CheckAssignment(context, target, property.Initializer.EqualsToken, property.Initializer.Value, property.GetLocation());
        }
    }

    /// <summary>
    /// Analyzes a parameter default value
    /// </summary>
    /// <param name="context">Context</param>
    private void OnParameter(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is ParameterSyntax { Default: { } defaultValue } parameter)
        {
            CheckAssignment(context, parameter.Identifier, defaultValue.EqualsToken, defaultValue.Value, parameter.GetLocation());
        }
    }

    /// <summary>
    /// Analyzes an enum-member equals value
    /// </summary>
    /// <param name="context">Context</param>
    private void OnEnumMemberDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is EnumMemberDeclarationSyntax { EqualsValue: { } equalsValue } enumMember)
        {
            CheckAssignment(context, enumMember.Identifier, equalsValue.EqualsToken, equalsValue.Value, enumMember.GetLocation());
        }
    }

    /// <summary>
    /// Checks if an assignment has proper line breaks
    /// </summary>
    /// <param name="context">Analysis context</param>
    /// <param name="target">The assignment target (left-hand side) - can be a token or node</param>
    /// <param name="operatorToken">The assignment operator, or the <c>=</c> in front of an initializer, a default value, or an enum member's value</param>
    /// <param name="value">The value expression (right-hand side)</param>
    /// <param name="location">Location for diagnostic reporting</param>
    private void CheckAssignment(SyntaxNodeAnalysisContext context,
                                 SyntaxNodeOrToken target,
                                 SyntaxToken operatorToken,
                                 ExpressionSyntax value,
                                 Location location)
    {
        // The gaps around the operator are judged as the analyzed build compiles them; a conditional directive there
        // does not keep the assignment from being reported, and the fix withholds itself (RH5111-005, SHARED-DIAG-008)
        var targetEndLine = target.GetLocation()?.GetLineSpan().EndLinePosition.Line;
        var operatorLine = operatorToken.GetLocation().GetLineSpan().StartLinePosition.Line;
        var valueStartLine = value.GetLocation().GetLineSpan().StartLinePosition.Line;

        // Rule 1: The assignment target and operator must be on the same line
        if (targetEndLine != operatorLine)
        {
            context.ReportDiagnostic(CreateDiagnostic(location));

            return;
        }

        // Rule 2: The operator and the start of the value must be on the same line
        if (operatorLine != valueStartLine)
        {
            context.ReportDiagnostic(CreateDiagnostic(location));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAssignmentExpression, RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.AssignmentExpressionKinds);
        context.RegisterSyntaxNodeAction(OnVariableDeclaration, SyntaxKind.VariableDeclaration);
        context.RegisterSyntaxNodeAction(OnPropertyDeclaration, SyntaxKind.PropertyDeclaration);
        context.RegisterSyntaxNodeAction(OnParameter, SyntaxKind.Parameter);
        context.RegisterSyntaxNodeAction(OnEnumMemberDeclaration, SyntaxKind.EnumMemberDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
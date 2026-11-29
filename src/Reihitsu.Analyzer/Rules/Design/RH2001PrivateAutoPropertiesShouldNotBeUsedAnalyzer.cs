using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Analyzer.Extensions;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2001: Private auto-implemented properties should not be used
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2001";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Checks whether the declaration adds nothing to reading and writing the property's backing field: it carries no
    /// attribute list, neither on the property nor on an accessor, it is not <see langword="partial"/>, and its expression
    /// body and every accessor add no logic
    /// </summary>
    /// <param name="declaration">Property declaration</param>
    /// <returns><see langword="true"/> if a field could replace the property without losing logic</returns>
    private static bool AddsNoLogic(PropertyDeclarationSyntax declaration)
    {
        if (declaration.AttributeLists.Count > 0
            || declaration.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return false;
        }

        if (declaration.ExpressionBody != null)
        {
            return declaration.ExpressionBody.Expression.IsKind(SyntaxKind.FieldExpression);
        }

        return declaration.AccessorList != null
               && declaration.AccessorList.Accessors.All(AccessorAddsNoLogic);
    }

    /// <summary>
    /// Checks whether the accessor adds no logic: it has no attribute list, and it either has no body, or it is a getter
    /// that only returns <see langword="field"/>, or a setter or init accessor that only assigns <see langword="value"/>
    /// to <see langword="field"/>, written in exactly one of the expression-bodied or single-statement block forms
    /// </summary>
    /// <param name="accessor">Accessor</param>
    /// <returns><see langword="true"/> if the accessor adds no logic</returns>
    private static bool AccessorAddsNoLogic(AccessorDeclarationSyntax accessor)
    {
        if (accessor.AttributeLists.Count > 0)
        {
            return false;
        }

        if (SyntaxNodeUtilities.IsAccessorWithoutBody(accessor))
        {
            return true;
        }

        switch (accessor.Kind())
        {
            case SyntaxKind.GetAccessorDeclaration:
                {
                    if (accessor.ExpressionBody != null)
                    {
                        return accessor.ExpressionBody.Expression.IsKind(SyntaxKind.FieldExpression);
                    }

                    return accessor.Body?.Statements.Count == 1
                           && accessor.Body.Statements[0] is ReturnStatementSyntax { Expression: { } expression }
                           && expression.IsKind(SyntaxKind.FieldExpression);
                }

            case SyntaxKind.SetAccessorDeclaration:
            case SyntaxKind.InitAccessorDeclaration:
                {
                    if (accessor.ExpressionBody != null)
                    {
                        return IsFieldAssignedValue(accessor.ExpressionBody.Expression);
                    }

                    return accessor.Body?.Statements.Count == 1
                           && accessor.Body.Statements[0] is ExpressionStatementSyntax statement
                           && IsFieldAssignedValue(statement.Expression);
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Checks whether the expression is exactly <c>field = value</c>, where the setter's parameter is compared by its value,
    /// so <c>@value</c> and <c>\u0076alue</c> are <see langword="value"/> as well
    /// </summary>
    /// <param name="expression">Expression</param>
    /// <returns><see langword="true"/> if the expression assigns <see langword="value"/> to <see langword="field"/></returns>
    private static bool IsFieldAssignedValue(ExpressionSyntax expression)
    {
        return expression is AssignmentExpressionSyntax { Left: var left, Right: IdentifierNameSyntax right } assignment
               && assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
               && left.IsKind(SyntaxKind.FieldExpression)
               && right.Identifier.ValueText == "value";
    }

    /// <summary>
    /// Analyzing all <see cref="SymbolKind.Property"/> symbols
    /// </summary>
    /// <param name="context">Context</param>
    private void OnPropertySymbol(SymbolAnalysisContext context)
    {
        if (context.Symbol is IPropertySymbol { DeclaredAccessibility: Accessibility.Private } symbol
            && symbol.ExplicitInterfaceImplementations.IsEmpty
            && symbol.IsAutoProperty()
            && symbol.DeclaringSyntaxReferences.Length == 1
            && symbol.DeclaringSyntaxReferences[0].GetSyntax(context.CancellationToken) is PropertyDeclarationSyntax declaration
            && AddsNoLogic(declaration))
        {
            context.ReportDiagnostic(CreateDiagnostic(symbol.Locations));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSymbolAction(OnPropertySymbol, SymbolKind.Property);
    }

    #endregion // DiagnosticAnalyzer
}
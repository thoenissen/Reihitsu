using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8501: Code analysis suppression must have justification
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8501";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The placeholders Roslyn's suppression code fix writes as the justification: <c>&lt;Pending&gt;</c> and its translations into
    /// the IDE's display languages
    /// </summary>
    private static readonly HashSet<string> _placeholderJustifications = [
                                                                             with(StringComparer.Ordinal),
                                                                             "<Pending>",
                                                                             "<Čeká>",
                                                                             "<Ausstehend>",
                                                                             "<pendiente>",
                                                                             "<En attente>",
                                                                             "<In sospeso>",
                                                                             "<保留中>",
                                                                             "<보류 중>",
                                                                             "<Oczekujące>",
                                                                             "<Pendente>",
                                                                             "<Ожидание>",
                                                                             "<bekleyen>",
                                                                             "<挂起>",
                                                                             "<暫止>"
                                                                         ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determine whether the attribute resolves to <see cref="System.Diagnostics.CodeAnalysis.SuppressMessageAttribute"/> or to
    /// <c>System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute</c>, compared by full name, so a source-declared
    /// copy of either type in that namespace counts too
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="attributeSyntax">Attribute syntax</param>
    /// <returns><see langword="true"/> if the attribute is a suppression attribute</returns>
    private static bool IsSuppressMessageAttribute(SyntaxNodeAnalysisContext context, AttributeSyntax attributeSyntax)
    {
        var symbolInfo = context.SemanticModel.GetSymbolInfo(attributeSyntax, context.CancellationToken);
        var constructorSymbol = symbolInfo.Symbol as IMethodSymbol ?? symbolInfo.CandidateSymbols.OfType<IMethodSymbol>().FirstOrDefault();

        return constructorSymbol?.ContainingType.ToDisplayString() is "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute"
                                                                   or "System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute";
    }

    /// <summary>
    /// Determine whether the justification states no reason: it is <see langword="null"/>, empty, white space, or exactly one of
    /// the placeholders the IDE's suppression code fix writes, compared ordinally
    /// </summary>
    /// <param name="justification">Constant value of the justification</param>
    /// <returns><see langword="true"/> if the justification states no reason</returns>
    private static bool IsJustificationWithoutReason(string justification)
    {
        return string.IsNullOrWhiteSpace(justification)
               || _placeholderJustifications.Contains(justification);
    }

    /// <summary>
    /// Try to get the justification argument
    /// </summary>
    /// <param name="attributeSyntax">Attribute syntax</param>
    /// <param name="justificationArgument">Justification argument</param>
    /// <returns><see langword="true"/> if the argument exists</returns>
    private static bool TryGetJustificationArgument(AttributeSyntax attributeSyntax, out AttributeArgumentSyntax justificationArgument)
    {
        foreach (var attributeArgument in attributeSyntax.ArgumentList?.Arguments ?? [])
        {
            if (attributeArgument.NameEquals?.Name.Identifier.ValueText == "Justification")
            {
                justificationArgument = attributeArgument;

                return true;
            }
        }

        justificationArgument = null;

        return false;
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.Attribute"/> nodes
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAttribute(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not AttributeSyntax attributeSyntax)
        {
            return;
        }

        if (IsSuppressMessageAttribute(context, attributeSyntax) == false)
        {
            return;
        }

        if (TryGetJustificationArgument(attributeSyntax, out var justificationArgument) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(attributeSyntax.Name.GetLocation()));

            return;
        }

        var justificationValue = context.SemanticModel.GetConstantValue(justificationArgument.Expression, context.CancellationToken);

        if (justificationValue.HasValue == false
            || justificationValue.Value is not string justification
            || IsJustificationWithoutReason(justification))
        {
            context.ReportDiagnostic(CreateDiagnostic(attributeSyntax.Name.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAttribute, SyntaxKind.Attribute);
    }

    #endregion // DiagnosticAnalyzer
}
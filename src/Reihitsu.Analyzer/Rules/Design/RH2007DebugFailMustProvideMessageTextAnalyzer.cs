using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2007: Debug.Fail must provide message text
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2007DebugFailMustProvideMessageTextAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2007";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2007DebugFailMustProvideMessageTextAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the invocation syntactically calls a method with the specified name
    /// </summary>
    /// <param name="invocationExpression">Invocation expression</param>
    /// <param name="methodName">Method name</param>
    /// <returns><see langword="true"/> if the called method has the specified simple name</returns>
    private static bool IsCalledMethodNamed(InvocationExpressionSyntax invocationExpression, string methodName)
    {
        return invocationExpression.Expression switch
               {
                   MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.ValueText == methodName,
                   MemberBindingExpressionSyntax memberBinding => memberBinding.Name.Identifier.ValueText == methodName,
                   IdentifierNameSyntax identifierName => identifierName.Identifier.ValueText == methodName,
                   _ => false
               };
    }

    /// <summary>
    /// Determine whether the invocation targets <see cref="System.Diagnostics.Debug.Fail(string)"/>
    /// </summary>
    /// <param name="methodSymbol">Method symbol</param>
    /// <returns><see langword="true"/> if the invocation targets <see cref="System.Diagnostics.Debug.Fail(string)"/></returns>
    private static bool IsDebugFail(IMethodSymbol methodSymbol)
    {
        return methodSymbol.Name == "Fail"
               && methodSymbol.ContainingType.ToDisplayString() == "System.Diagnostics.Debug";
    }

    /// <summary>
    /// Determine whether the message argument is present and has no text on any path (SHARED-DEBUG)
    /// </summary>
    /// <param name="invocationExpression">Invocation expression</param>
    /// <param name="methodSymbol">Method symbol</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the invocation should be reported</returns>
    private static bool ShouldReport(InvocationExpressionSyntax invocationExpression,
                                     IMethodSymbol methodSymbol,
                                     SemanticModel semanticModel,
                                     CancellationToken cancellationToken)
    {
        var messageParameter = methodSymbol.Parameters.FirstOrDefault(parameter => parameter.Name == "message");

        if (messageParameter == null)
        {
            return false;
        }

        var arguments = invocationExpression.ArgumentList.Arguments;
        var messageArgument = arguments.FirstOrDefault(argument => argument.NameColon?.Name.Identifier.ValueText == "message")
                                  ?? (arguments.Count > messageParameter.Ordinal ? arguments[messageParameter.Ordinal] : null);

        return messageArgument != null
               && DebugMessageTextAnalysisUtilities.IsMessageWithoutText(messageArgument.Expression, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.InvocationExpression"/> nodes
    /// </summary>
    /// <param name="context">Context</param>
    private void OnInvocationExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not InvocationExpressionSyntax invocationExpression)
        {
            return;
        }

        // Cheap syntactic pre-filter before the semantic binding below
        if (IsCalledMethodNamed(invocationExpression, "Fail") == false)
        {
            return;
        }

        var symbolInfo = context.SemanticModel.GetSymbolInfo(invocationExpression, context.CancellationToken);
        var methodSymbol = symbolInfo.Symbol as IMethodSymbol ?? symbolInfo.CandidateSymbols.OfType<IMethodSymbol>().FirstOrDefault();

        if (methodSymbol == null
            || IsDebugFail(methodSymbol) == false
            || ShouldReport(invocationExpression, methodSymbol, context.SemanticModel, context.CancellationToken) == false)
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(invocationExpression.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnInvocationExpression, SyntaxKind.InvocationExpression);
    }

    #endregion // DiagnosticAnalyzer
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5118: Closing parenthesis must be on line of last argument
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5118";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the closing parenthesis of an argument list or an attribute argument list when it is not on the line on which
    /// the last argument ends, or, in a list without arguments, on the line of the opening parenthesis (RH5118-001)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var closingToken = context.Node is AttributeArgumentListSyntax attributeArgumentList
                               ? attributeArgumentList.CloseParenToken
                               : ((ArgumentListSyntax)context.Node).CloseParenToken;

        // The last token of the last argument, or the opening parenthesis of a list without arguments
        var previousToken = closingToken.GetPreviousToken();

        if (closingToken.GetLocation().GetLineSpan().StartLinePosition.Line == previousToken.GetLocation().GetLineSpan().EndLinePosition.Line)
        {
            return;
        }

        // The formatter refuses to pull the closing parenthesis onto the last argument's line when a comment or
        // directive sits in the gap, so flagging that shape would leave a permanent diagnostic.
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, closingToken))
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax, so the verdict covers the entire tree
        // rather than the analyzed argument list.
        if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(closingToken.GetLocation()));
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnArgumentList(nodeContext, errorVerdicts),
                                         SyntaxKind.ArgumentList,
                                         SyntaxKind.AttributeArgumentList);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}
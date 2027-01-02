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
/// RH5126: The first attribute argument should be on the same line as the opening parenthesis
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5126";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports the first argument of an attribute argument list when a line break separates it from the opening parenthesis and
    /// the gap between the two holds nothing but whitespace and line breaks (RH5126-001 to RH5126-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnAttributeArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var argumentList = (AttributeArgumentListSyntax)context.Node;

        if (argumentList.Arguments.Count == 0)
        {
            return;
        }

        var firstArgument = argumentList.Arguments[0];
        var firstToken = firstArgument.GetFirstToken();

        // The formatter keeps the first argument below a comment or a directive, so a report there would ask for a layout
        // the formatter decided against (RH5126-002)
        if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(argumentList.OpenParenToken, firstToken) == false
            || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(argumentList.OpenParenToken, firstToken))
        {
            return;
        }

        // The rule withholds itself for a whole file with malformed syntax (RH5126-006), so the verdict covers the entire
        // tree rather than the analyzed argument list
        if (errorVerdicts.ContainsError(argumentList.SyntaxTree, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(firstArgument.GetLocation()));
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnAttributeArgumentList(nodeContext, errorVerdicts),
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
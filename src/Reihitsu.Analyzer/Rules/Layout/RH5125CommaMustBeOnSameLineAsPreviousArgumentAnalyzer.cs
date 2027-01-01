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
/// RH5125: Comma must be on same line as previous argument
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5125";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Reports every comma of an argument list or an attribute argument list that a line break outside the text of a comment
    /// separates from the argument in front of it, whatever else the gap holds (RH5125-001 to RH5125-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnArgumentList(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        var elements = context.Node is AttributeArgumentListSyntax attributeArgumentList
                           ? attributeArgumentList.Arguments.GetWithSeparators()
                           : ((ArgumentListSyntax)context.Node).Arguments.GetWithSeparators();
        SyntaxNode previousArgument = null;

        foreach (var element in elements)
        {
            if (element.IsNode)
            {
                previousArgument = element.AsNode();

                continue;
            }

            var comma = element.AsToken();

            if (previousArgument == null
                || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousArgument.GetLastToken(), comma) == false)
            {
                continue;
            }

            // The rule withholds itself for a whole file with malformed syntax (SHARED-JOIN-002), so the verdict covers the
            // entire tree rather than the analyzed argument list.
            if (errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken))
            {
                return;
            }

            context.ReportDiagnostic(CreateDiagnostic(comma.GetLocation()));
        }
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
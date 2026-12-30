using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5306: List patterns should be formatted correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5306";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.ListPattern"/> occurrences
    /// </summary>
    /// <param name="context">Context</param>
    private void OnListPattern(SyntaxNodeAnalysisContext context)
    {
        var listPattern = (ListPatternSyntax)context.Node;

        if (BracketedListLayoutUtilities.IsLaidOutCorrectly(listPattern.OpenBracketToken,
                                                            listPattern.Patterns,
                                                            listPattern.CloseBracketToken) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(listPattern.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnListPattern, SyntaxKind.ListPattern);
    }

    #endregion // DiagnosticAnalyzer
}
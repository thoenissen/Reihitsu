using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Organization;

/// <summary>
/// RH7302: The description of a #region should start with an uppercase letter
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH7302";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Organization)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Checks if the region name is valid
    /// </summary>
    /// <param name="description">Description of the region, without whitespace around it</param>
    /// <returns>Is the name valid?</returns>
    private static bool IsRegionNameValid(string description)
    {
        // The description is only invalid when its first character is a letter that has a distinct uppercase form (i.e. a
        // lowercase letter). Digits, symbols and already-uppercase letters are accepted so the diagnostic never flags a
        // shape that the code fix cannot capitalize
        return description.Length == 0
               || char.ToUpperInvariant(description[0]) == description[0];
    }

    /// <summary>
    /// Analyzes start-region directives. A region name that a grouping rule prescribes is not reported (RH7302-006)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnStartRegion(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is RegionDirectiveTriviaSyntax node)
        {
            var description = RegionDirectiveUtilities.GetRegionDescription(node);

            if (IsRegionNameValid(description) == false
                && PrescribedRegionNameUtilities.IsPrescribedInAnyBranch(node,
                                                                         description,
                                                                         context.SemanticModel,
                                                                         context.CancellationToken) == false)
            {
                context.ReportDiagnostic(CreateDiagnostic(node.GetLocation()));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterStructuredTriviaAction(OnStartRegion, SyntaxKind.RegionDirectiveTrivia);
    }

    #endregion // DiagnosticAnalyzer
}
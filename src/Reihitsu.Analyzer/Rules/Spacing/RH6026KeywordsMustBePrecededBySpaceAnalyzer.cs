using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6026: Keywords must be preceded by exactly one space
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6026KeywordsMustBePrecededBySpaceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6026";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6026KeywordsMustBePrecededBySpaceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the keyword of a switch expression, a <c>with</c> expression, a <c>when</c> clause, or a <c>catch</c> filter
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns>The keyword</returns>
    private static SyntaxToken GetKeyword(SyntaxNode node)
    {
        return node switch
               {
                   SwitchExpressionSyntax switchExpression => switchExpression.SwitchKeyword,
                   WithExpressionSyntax withExpression => withExpression.WithKeyword,
                   WhenClauseSyntax whenClause => whenClause.WhenKeyword,
                   CatchFilterClauseSyntax catchFilter => catchFilter.WhenKeyword,
                   _ => default
               };
    }

    /// <summary>
    /// Analyzes the gap in front of the node's keyword
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxNode(SyntaxNodeAnalysisContext context)
    {
        var token = GetKeyword(context.Node);

        if (AdjacentTokenSpacingUtilities.IsSpacedInFront(token, context.Node.SyntaxTree.GetText(context.CancellationToken)) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(token.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSyntaxNode,
                                         SyntaxKind.SwitchExpression,
                                         SyntaxKind.WithExpression,
                                         SyntaxKind.WhenClause,
                                         SyntaxKind.CatchFilterClause);
    }

    #endregion // DiagnosticAnalyzer
}
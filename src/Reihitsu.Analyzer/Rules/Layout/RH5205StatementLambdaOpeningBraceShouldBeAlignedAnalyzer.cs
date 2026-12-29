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
/// RH5205: Statement lambda opening braces should be aligned
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5205";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a statement lambda block
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="block">Block body</param>
    /// <param name="anchorToken">Anchor token</param>
    private void AnalyzeBlock(SyntaxNodeAnalysisContext context, BlockSyntax block, SyntaxToken anchorToken)
    {
        var openBraceToken = block.OpenBraceToken;
        var previousToken = openBraceToken.GetPreviousToken();

        if (previousToken.RawKind == 0)
        {
            return;
        }

        var openBraceLineSpan = openBraceToken.GetLocation().GetLineSpan();
        var previousLine = previousToken.GetLocation().GetLineSpan().EndLinePosition.Line;

        if (openBraceLineSpan.StartLinePosition.Line <= previousLine)
        {
            return;
        }

        var expectedColumn = anchorToken.GetLocation().GetLineSpan().StartLinePosition.Character;

        if (CommentPositionUtilities.GetLineStartColumn(openBraceToken) != expectedColumn)
        {
            context.ReportDiagnostic(CreateDiagnostic(openBraceToken.GetLocation()));
        }
    }

    /// <summary>
    /// Analyzing lambda expressions
    /// </summary>
    /// <param name="context">Context</param>
    private void OnLambdaExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not LambdaExpressionSyntax lambda
            || lambda.Block == null)
        {
            return;
        }

        AnalyzeBlock(context, lambda.Block, SyntaxTokenPositionUtilities.GetBlockAnchorToken(lambda));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnLambdaExpression, SyntaxKind.SimpleLambdaExpression, SyntaxKind.ParenthesizedLambdaExpression);
    }

    #endregion // DiagnosticAnalyzer
}
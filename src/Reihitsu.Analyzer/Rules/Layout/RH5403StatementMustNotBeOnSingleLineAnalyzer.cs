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
/// RH5403: Statement must not be on a single line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5403StatementMustNotBeOnSingleLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5403";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5403StatementMustNotBeOnSingleLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a block is reported: a block of a covered statement whose braces stand on one line, whether it holds
    /// statements or not (RH5403-001). A block inside an interpolation that cannot hold a line break is not reported, because
    /// its braces cannot be placed on their own lines there (RH5403-004)
    /// </summary>
    /// <param name="block">Block to inspect</param>
    /// <returns><see langword="true"/> if the block is reported; otherwise, <see langword="false"/></returns>
    internal static bool IsReported(BlockSyntax block)
    {
        return StatementBlockParentPolicy.IsCovered(block)
               && SyntaxTokenPositionUtilities.GetLine(block.OpenBraceToken) == SyntaxTokenPositionUtilities.GetLine(block.CloseBraceToken)
               && StringInterpolationUtilities.IsInsideSingleLineInterpolation(block) == false;
    }

    /// <summary>
    /// Analyzes a block
    /// </summary>
    /// <param name="context">Context</param>
    private void OnBlock(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is BlockSyntax block
            && IsReported(block))
        {
            context.ReportDiagnostic(CreateDiagnostic(block.OpenBraceToken.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnBlock, SyntaxKind.Block);
    }

    #endregion // DiagnosticAnalyzer
}
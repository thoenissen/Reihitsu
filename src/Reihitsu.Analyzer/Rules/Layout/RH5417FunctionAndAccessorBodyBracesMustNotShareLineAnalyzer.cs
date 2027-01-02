using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5417: Function and accessor body braces must not share a line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5417";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a block is reported: a covered body whose braces stand on one line, unless an interpolation that
    /// cannot hold a line break contains it
    /// </summary>
    /// <param name="block">Block to inspect</param>
    /// <returns><see langword="true"/> if the block is reported; otherwise, <see langword="false"/></returns>
    internal static bool IsReported(BlockSyntax block)
    {
        return IsCoveredBody(block)
               && block.OpenBraceToken.IsMissing == false
               && block.CloseBraceToken.IsMissing == false
               && SyntaxTokenPositionUtilities.GetLine(block.OpenBraceToken) == SyntaxTokenPositionUtilities.GetLine(block.CloseBraceToken)
               && StringInterpolationUtilities.IsInsideSingleLineInterpolation(block) == false;
    }

    /// <summary>
    /// Determines whether the block is a directly owned function or accessor body covered by RH5417
    /// </summary>
    /// <param name="block">Block to inspect</param>
    /// <returns><see langword="true"/> when the direct parent is covered; otherwise, <see langword="false"/></returns>
    private static bool IsCoveredBody(BlockSyntax block)
    {
        return block.Parent is MethodDeclarationSyntax
                            or ConstructorDeclarationSyntax
                            or DestructorDeclarationSyntax
                            or OperatorDeclarationSyntax
                            or ConversionOperatorDeclarationSyntax
                            or AccessorDeclarationSyntax
                            or LocalFunctionStatementSyntax
                            or SimpleLambdaExpressionSyntax
                            or ParenthesizedLambdaExpressionSyntax
                            or AnonymousMethodExpressionSyntax;
    }

    /// <summary>
    /// Analyzes a block for a covered single-line function or accessor body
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
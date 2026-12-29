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
/// RH5207: Anonymous method opening braces should be aligned
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5207";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether an opening brace starts its line in the column of the anchor. A comment that starts and ends on the
    /// line is judged in place of the brace (SHARED-COMMENT-011); a brace behind the last line of a comment that spans lines
    /// does not start its line (SHARED-COMMENT-012), whether that comment starts on the line of the token in front of the
    /// brace or on a later one
    /// </summary>
    /// <param name="openBraceToken">Opening brace</param>
    /// <param name="anchorToken">Anchor token</param>
    /// <returns><see langword="true"/> if the brace starts its line in the column of the anchor</returns>
    private static bool IsAligned(SyntaxToken openBraceToken, SyntaxToken anchorToken)
    {
        return SyntaxTokenPositionUtilities.IsFirstOnLine(openBraceToken)
               && SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail(openBraceToken) == false
               && CommentPositionUtilities.GetLineStartColumn(openBraceToken) == SyntaxTokenPositionUtilities.GetColumn(anchorToken);
    }

    /// <summary>
    /// Analyzing anonymous methods
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAnonymousMethodExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not AnonymousMethodExpressionSyntax anonymousMethod)
        {
            return;
        }

        var openBraceToken = anonymousMethod.Block.OpenBraceToken;
        var closeBraceToken = anonymousMethod.Block.CloseBraceToken;

        // A block on one line is reported by RH5417 (RH5207-002)
        if (openBraceToken.IsMissing
            || closeBraceToken.IsMissing
            || SyntaxTokenPositionUtilities.GetLine(openBraceToken) == SyntaxTokenPositionUtilities.GetLine(closeBraceToken))
        {
            return;
        }

        if (IsAligned(openBraceToken, SyntaxTokenPositionUtilities.GetBlockAnchorToken(anonymousMethod)) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(openBraceToken.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAnonymousMethodExpression, SyntaxKind.AnonymousMethodExpression);
    }

    #endregion // DiagnosticAnalyzer
}
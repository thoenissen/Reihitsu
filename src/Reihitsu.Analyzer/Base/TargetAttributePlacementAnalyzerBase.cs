using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base analyzer for attribute placement rules by <see cref="AttributeTargets"/>
/// </summary>
public abstract class TargetAttributePlacementAnalyzerBase : AttributeTargetRuleAnalyzerBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="target">Target analyzed by this rule</param>
    /// <param name="placementMode">Placement mode</param>
    protected TargetAttributePlacementAnalyzerBase(string diagnosticId,
                                                   AttributeTargets target,
                                                   TargetAttributePlacementMode placementMode)
        : base(diagnosticId, target)
    {
        PlacementMode = placementMode;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Placement the rule requires, which its code fix writes
    /// </summary>
    internal TargetAttributePlacementMode PlacementMode { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether a token starts on the line of the token in front of it, whatever stands between the two
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="tokenBefore">Token in front of <paramref name="token"/></param>
    /// <returns><see langword="true"/> when there is a token in front and both stand on one line</returns>
    internal static bool SharesLineWithTokenInFront(SyntaxToken token, out SyntaxToken tokenBefore)
    {
        tokenBefore = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        return tokenBefore.IsKind(SyntaxKind.None) == false
               && SyntaxTokenPositionUtilities.GetLine(tokenBefore) == SyntaxTokenPositionUtilities.GetLine(token);
    }

    /// <summary>
    /// Determines whether the gap behind an attribute list breaks the rule: the list has to stand on its own line and shares
    /// the line of its closing bracket with the token behind it, or it has to share that line and does not
    /// (SHARED-ATTR-004). A list that has to stand on its own line does not break the rule inside an interpolation that
    /// cannot hold a line break, because the token after it cannot start a new line there (SHARED-ATTR-024)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="tokenAfter">Token behind the list</param>
    /// <returns><see langword="true"/> when the token behind the list is not placed as the rule requires</returns>
    internal bool HasViolationBehindList(AttributeListSyntax attributeList, out SyntaxToken tokenAfter)
    {
        if (AttributeTargetUtilities.TryGetTokenAfterAttributeList(attributeList, out tokenAfter) == false)
        {
            return false;
        }

        var sharesLine = SyntaxTokenPositionUtilities.GetLine(attributeList.CloseBracketToken) == SyntaxTokenPositionUtilities.GetLine(tokenAfter);
        var hasViolation = PlacementMode == TargetAttributePlacementMode.SeparateLine
                               ? sharesLine
                                 && StringInterpolationUtilities.IsInsideSingleLineInterpolation(attributeList) == false
                               : sharesLine == false;

        // Both placements rewrite the gap between the closing bracket and the member token: the fix overwrites the
        // bracket's trailing trivia and clears the member token's leading trivia, so it would destroy unjoinable trivia in
        // that gap, separate-line placement no less than single-line. Reporting here would leave a diagnostic that no fix
        // can clear. Trivia between the list's brackets is outside that gap and stays where it is
        return hasViolation
               && SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(attributeList.CloseBracketToken, tokenAfter) == false;
    }

    /// <summary>
    /// Determines whether an attribute list that has to stand on its own line starts on the line of the token in front of it,
    /// whatever stands between the two and behind the list (SHARED-ATTR-031). A list of the file counts only behind the
    /// semicolon of a directive. Of the lists of a declaration, only the first one counts, and only behind a token that is
    /// neither the end of another list, whose own gap that is, nor the colon of a label the formatter keeps the declaration
    /// behind. As behind the list, nothing is required inside an interpolation that cannot hold a line break (SHARED-ATTR-024)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="tokenBefore">Token in front of the list</param>
    /// <returns><see langword="true"/> when the list shares the line of the token in front of it</returns>
    internal bool HasViolationInFrontOfList(AttributeListSyntax attributeList, out SyntaxToken tokenBefore)
    {
        tokenBefore = default;

        if (PlacementMode != TargetAttributePlacementMode.SeparateLine
            || SharesLineWithTokenInFront(attributeList.OpenBracketToken, out tokenBefore) == false)
        {
            return false;
        }

        if (Target is AttributeTargets.Assembly or AttributeTargets.Module)
        {
            return attributeList.Parent is CompilationUnitSyntax
                   && SyntaxTokenPositionUtilities.EndsHeaderElement(tokenBefore);
        }

        return attributeList.Parent is MemberDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax
               && attributeList.SpanStart == attributeList.Parent.SpanStart
               && tokenBefore.Parent is not (AttributeListSyntax or LabeledStatementSyntax)
               && StringInterpolationUtilities.IsInsideSingleLineInterpolation(attributeList) == false;
    }

    /// <summary>
    /// Analyzes an attribute list. A list that breaks the rule on both of its sides is reported once (SHARED-ATTR-007)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnAttributeList(SyntaxNodeAnalysisContext context)
    {
        var attributeList = (AttributeListSyntax)context.Node;

        if (IsAttributeListInScope(attributeList)
            && (HasViolationBehindList(attributeList, out _)
                || HasViolationInFrontOfList(attributeList, out _)))
        {
            context.ReportDiagnostic(CreateDiagnostic(attributeList.GetLocation()));
        }
    }

    #endregion // Methods

    #region AttributeTargetRuleAnalyzerBase

    /// <inheritdoc/>
    /// <remarks>
    /// The formatter keeps every attribute list of an inline auto-property accessor on the property's line, whatever its
    /// explicit target, so no placement is required there (SHARED-ATTR-006)
    /// </remarks>
    protected internal override bool IsAttributeListInScope(AttributeListSyntax attributeList)
    {
        return base.IsAttributeListInScope(attributeList)
               && AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList) == false;
    }

    #endregion // AttributeTargetRuleAnalyzerBase

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnAttributeList, SyntaxKind.AttributeList);
    }

    #endregion // DiagnosticAnalyzer
}
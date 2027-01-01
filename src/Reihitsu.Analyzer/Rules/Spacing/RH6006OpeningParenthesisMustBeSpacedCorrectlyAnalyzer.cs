using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6006: Opening parenthesis must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6006";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the parenthesis belongs to the name, the type, or the keyword in front of it: it opens an argument
    /// list, a parameter list, or the list of a <c>new()</c> constraint, or it is the parenthesis of a <c>typeof</c>,
    /// <c>default</c>, <c>sizeof</c>, <c>checked</c>, or <c>unchecked</c> expression. The parenthesis of <c>__makeref</c>,
    /// <c>__reftype</c>, and <c>__refvalue</c> is as tight for the formatter, but this rule does not report it
    /// </summary>
    /// <param name="token">Opening parenthesis to inspect</param>
    /// <returns><see langword="true"/> if the parenthesis belongs to what it follows; otherwise, <see langword="false"/></returns>
    private static bool BelongsToTokenInFront(SyntaxToken token)
    {
        return AttachedPartGapUtilities.StartsAttachedPart(token)
               || TightTokenUtilities.OpensListOfTypeOrDeclaration(token)
               || TightTokenUtilities.OpensDelimiterOfNew(token)
               || (TightTokenUtilities.OpensKeywordParenthesis(token)
                   && token.Parent is not (MakeRefExpressionSyntax or RefTypeExpressionSyntax or RefValueExpressionSyntax));
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var token in root.DescendantTokens().Where(currentToken => currentToken.IsKind(SyntaxKind.OpenParenToken)))
        {
            if (BelongsToTokenInFront(token)
                && SameLinePrecedingWhitespaceAnalysis.GetSpanBehindPreviousToken(sourceText, token) is { } leadingSpan)
            {
                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, leadingSpan)));
            }

            if (AdjacentTokenSpacingUtilities.GetWhitespaceBehind(token, sourceText) is { } trailingSpan)
            {
                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, trailingSpan)));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        // An opening parenthesis token is owned by dozens of distinct parameter-list, argument-list, cast and
        // parenthesized-construct node kinds, and Roslyn offers no syntax-token action; there is no closed
        // node-kind set that would narrow this scan rather than merely rename it.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
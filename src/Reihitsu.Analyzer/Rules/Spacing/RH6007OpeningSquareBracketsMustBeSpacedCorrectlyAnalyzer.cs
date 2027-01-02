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
/// RH6007: Opening square brackets must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6007";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the bracket belongs to the expression, the type, or the name in front of it: it opens the argument
    /// list of an element access, or a list of a type or a declaration. The bracket of <c>new[]</c> and the one behind the
    /// <c>?</c> of a conditional element access are as tight for the formatter, but RH6022 and RH6016 report them
    /// </summary>
    /// <param name="token">Opening square bracket to inspect</param>
    /// <returns><see langword="true"/> if the bracket belongs to what it follows; otherwise, <see langword="false"/></returns>
    private static bool BelongsToTokenInFront(SyntaxToken token)
    {
        return AttachedPartGapUtilities.StartsAttachedPart(token)
               || TightTokenUtilities.OpensListOfTypeOrDeclaration(token);
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var token in root.DescendantTokens()
                                  .Where(currentToken => currentToken.IsKind(SyntaxKind.OpenBracketToken)
                                                         && currentToken.Parent is AttributeListSyntax == false))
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

        // An opening square bracket token (once attribute lists are excluded) is still owned by array types,
        // array creation expressions, element-access expressions and indexers alike, and Roslyn offers no
        // syntax-token action; there is no closed node-kind set that would narrow this scan rather than merely
        // rename it.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
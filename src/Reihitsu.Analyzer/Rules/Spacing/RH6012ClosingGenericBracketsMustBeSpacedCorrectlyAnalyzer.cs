using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6012: Closing generic brackets must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6012";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the closing generic bracket for type argument and type parameter lists
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns>The <c>&gt;</c> token, or <see langword="default"/> if the node is not a generic list</returns>
    private static SyntaxToken GetGreaterThanToken(SyntaxNode node)
    {
        return node switch
               {
                   TypeArgumentListSyntax typeArgumentList => typeArgumentList.GreaterThanToken,
                   TypeParameterListSyntax typeParameterList => typeParameterList.GreaterThanToken,
                   _ => default
               };
    }

    /// <summary>
    /// Analyzes a type argument or type parameter list
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxNode(SyntaxNodeAnalysisContext context)
    {
        // Documentation-comment cref syntax (e.g. <see cref="List{T}"/>) parses its generic argument list into
        // the same TypeArgumentListSyntax shape as ordinary code, so it must be excluded explicitly: the
        // formatter never rewrites inside a cref, and this rule must not report a diagnostic there either.
        if (context.Node.IsPartOfStructuredTrivia())
        {
            return;
        }

        var token = GetGreaterThanToken(context.Node);

        if (token == default)
        {
            return;
        }

        var sourceText = context.Node.SyntaxTree.GetText(context.CancellationToken);

        if (SameLinePrecedingWhitespaceAnalysis.GetSpan(sourceText, token) is { } whitespaceSpan)
        {
            context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Node.SyntaxTree, whitespaceSpan)));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSyntaxNode, SyntaxKind.TypeArgumentList, SyntaxKind.TypeParameterList);
    }

    #endregion // DiagnosticAnalyzer
}
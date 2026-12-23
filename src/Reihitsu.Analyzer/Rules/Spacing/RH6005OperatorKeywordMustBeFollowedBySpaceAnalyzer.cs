using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6005: Operator keyword must be followed by space
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6005";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the operator keyword token of an operator or conversion operator declaration. Both declaration
    /// kinds are the only node kinds that own an <c>operator</c> keyword outside trivia; an
    /// <c>OperatorMemberCref</c>/<c>ConversionOperatorMemberCref</c> inside a documentation-comment
    /// <c>cref</c> also owns one, but those node kinds are deliberately not registered below, so they never
    /// reach this method
    /// </summary>
    /// <param name="node">Node to inspect</param>
    /// <returns>The operator keyword token</returns>
    private static SyntaxToken GetOperatorKeyword(SyntaxNode node)
    {
        return node switch
               {
                   OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.OperatorKeyword,
                   ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => conversionOperatorDeclaration.OperatorKeyword,
                   _ => default
               };
    }

    /// <summary>
    /// Analyzes an operator or conversion operator declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxNode(SyntaxNodeAnalysisContext context)
    {
        var token = GetOperatorKeyword(context.Node);

        if (token.IsKind(SyntaxKind.OperatorKeyword) == false)
        {
            return;
        }

        // A line break behind the keyword - also the one that ends a `///` comment behind it (SHARED-BLANK-008) - leaves
        // the following token on the next line, so no space is missing. A comment that touches the keyword leaves the side
        // unreported (SHARED-SPACING-001)
        if (token.TrailingTrivia.Any(SyntaxKind.WhitespaceTrivia)
            || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, token.GetNextToken())
            || AdjacentTokenSpacingUtilities.TouchesCommentBehind(token, context.Node.SyntaxTree.GetText(context.CancellationToken)))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(token.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSyntaxNode, SyntaxKind.OperatorDeclaration, SyntaxKind.ConversionOperatorDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
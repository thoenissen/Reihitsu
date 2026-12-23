using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6002: Commas must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6002CommasMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6002";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6002CommasMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the formatter-owned trivia gaps directly adjacent to a comma. A side on which a line
    /// break or a comment ends the whitespace next to the comma stays as written (RH6002-004)
    /// </summary>
    /// <param name="token">Comma token</param>
    /// <param name="sourceText">Source text backing the token</param>
    /// <returns>The previous token together with the normalized previous and comma tokens</returns>
    internal static (SyntaxToken PreviousToken, SyntaxToken NormalizedPreviousToken, SyntaxToken NormalizedCommaToken) AnalyzeSpacing(SyntaxToken token,
                                                                                                                                      SourceText sourceText)
    {
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);
        var normalizedPreviousToken = previousToken;

        if (previousToken.RawKind != 0
            && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token) == false
            && AdjacentTokenSpacingUtilities.TouchesCommentInFront(token, sourceText) == false)
        {
            normalizedPreviousToken = SyntaxTriviaUtilities.SetTrailingWhitespace(previousToken, 0);
        }

        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(token);
        var normalizedCommaToken = token;

        if (nextToken.RawKind != 0
            && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, nextToken) == false
            && AdjacentTokenSpacingUtilities.TouchesCommentBehind(token, sourceText) == false)
        {
            normalizedCommaToken = SyntaxTriviaUtilities.SetTrailingWhitespace(token, CommaSpacingUtilities.GetDesiredSpacesAfter(token));
        }

        return (previousToken, normalizedPreviousToken, normalizedCommaToken);
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var token in root.DescendantTokens().Where(currentToken => currentToken.IsKind(SyntaxKind.CommaToken)))
        {
            if (CommaSpacingUtilities.IsSpacingExempt(token))
            {
                continue;
            }

            var (previousToken, normalizedPreviousToken, normalizedCommaToken) = AnalyzeSpacing(token, sourceText);

            if (previousToken == normalizedPreviousToken
                && token == normalizedCommaToken)
            {
                continue;
            }

            context.ReportDiagnostic(CreateDiagnostic(token.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        // A comma token is owned by dozens of distinct list and initializer node kinds across the grammar, and
        // Roslyn offers no syntax-token action; registering the node-kind set that can contain a comma would
        // not narrow this scan, only rename it.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Analyzer.Extensions;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6001: Keywords must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6001KeywordsMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6001";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6001KeywordsMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var token in root.DescendantTokens())
        {
            if (token.IsAnyKindOf(SyntaxKind.IfKeyword,
                                  SyntaxKind.WhileKeyword,
                                  SyntaxKind.ForKeyword,
                                  SyntaxKind.ForEachKeyword,
                                  SyntaxKind.SwitchKeyword,
                                  SyntaxKind.CatchKeyword,
                                  SyntaxKind.FixedKeyword,
                                  SyntaxKind.LockKeyword,
                                  SyntaxKind.UsingKeyword,
                                  SyntaxKind.ReturnKeyword,
                                  SyntaxKind.ThrowKeyword,
                                  SyntaxKind.WhenKeyword) == false)
            {
                continue;
            }

            var nextToken = token.GetNextToken();

            // A line break before the parenthesis - also the one that ends a `///` comment behind the keyword
            // (SHARED-BLANK-008) - separates the keyword, so no space is missing (RH6001-002). A comment that touches the
            // keyword leaves the side unreported (SHARED-SPACING-001)
            if (nextToken.IsKind(SyntaxKind.OpenParenToken) == false
                || token.TrailingTrivia.Any(SyntaxKind.WhitespaceTrivia)
                || SyntaxTriviaUtilities.AreSeparatedByEndOfLine(token, nextToken)
                || AdjacentTokenSpacingUtilities.TouchesCommentBehind(token, sourceText))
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

        // No closed set of node kinds owns "a keyword token immediately followed by '('" for all the
        // statement keywords and the `when` this rule inspects; enumerating every statement shape that carries one of
        // them, with Roslyn offering no syntax-token action, would replace this scan with a hand-maintained
        // node-kind list at least as wide as the tree it walks today.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
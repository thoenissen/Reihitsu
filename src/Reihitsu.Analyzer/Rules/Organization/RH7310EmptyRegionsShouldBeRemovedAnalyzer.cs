using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Organization;

/// <summary>
/// RH7310: Empty regions should be removed
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH7310EmptyRegionsShouldBeRemovedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH7310";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH7310EmptyRegionsShouldBeRemovedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Organization)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a trivia is content of the region around it: a comment, conditionally-excluded code, a nested
    /// <c>#region</c>, or a directive other than a region directive
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if a region that holds the trivia is not empty</returns>
    private static bool IsContent(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsCommentTrivia(trivia)
               || trivia.IsKind(SyntaxKind.DisabledTextTrivia)
               || (trivia.IsDirective && trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia) == false);
    }

    /// <summary>
    /// Gets where the code tokens and the other content (<see cref="IsContent"/>) of a file start
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <returns>The positions in ascending order</returns>
    private static List<int> GetContentPositions(SyntaxNode root)
    {
        var tokenPositions = root.DescendantTokens()
                                 .Where(static token => token.Span.Length > 0)
                                 .Select(static token => token.SpanStart);
        var triviaPositions = root.DescendantTrivia(descendIntoTrivia: true)
                                  .Where(IsContent)
                                  .Select(static trivia => trivia.SpanStart);

        return tokenPositions.Concat(triviaPositions)
                             .OrderBy(static position => position)
                             .ToList();
    }

    /// <summary>
    /// Analyzes the region pairs of a file. The directives are paired and the content is read once for all of them: the pairs come
    /// in the order of their <c>#endregion</c>, so the last content in front of it is found by moving forward only, and the region is
    /// empty when that content stands in front of its <c>#region</c>
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var pairs = RegionDirectiveUtilities.GetRegionPairs(root, includeDirective: null);

        if (pairs.Count == 0)
        {
            return;
        }

        var insideDirectives = RegionDirectiveUtilities.GetDirectivesInsideElements(root, pairs);
        var contentPositions = GetContentPositions(root);
        var contentCount = 0;

        foreach (var (regionTrivia, endRegionTrivia) in pairs)
        {
            while (contentCount < contentPositions.Count
                   && contentPositions[contentCount] < endRegionTrivia.SpanStart)
            {
                contentCount++;
            }

            var isEmpty = contentCount == 0
                          || contentPositions[contentCount - 1] < regionTrivia.Span.End;

            if (isEmpty && insideDirectives.Contains(regionTrivia) == false)
            {
                context.ReportDiagnostic(CreateDiagnostic(regionTrivia.GetLocation()));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
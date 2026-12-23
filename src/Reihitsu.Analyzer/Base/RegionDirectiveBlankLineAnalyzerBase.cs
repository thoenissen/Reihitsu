using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Analyzer base class for checking that <c>#region</c> and <c>#endregion</c> directives are separated from the
/// surrounding code by a blank line on one side
/// </summary>
public abstract class RegionDirectiveBlankLineAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Whether the analyzer checks for a blank line preceding the directive (otherwise a blank line following it)
    /// </summary>
    private readonly bool _requirePrecedingBlankLine;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">The diagnostic ID</param>
    /// <param name="requirePrecedingBlankLine">Whether the analyzer checks for a blank line preceding the directive</param>
    private protected RegionDirectiveBlankLineAnalyzerBase(string diagnosticId, bool requirePrecedingBlankLine)
        : base(diagnosticId, DiagnosticCategory.Layout)
    {
        _requirePrecedingBlankLine = requirePrecedingBlankLine;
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
        var regionDirectives = root.DescendantTrivia(descendIntoTrivia: true)
                                   .Where(static trivia => trivia.GetStructure() is RegionDirectiveTriviaSyntax { IsActive: true }
                                                                                 or EndRegionDirectiveTriviaSyntax { IsActive: true })
                                   .ToList();

        if (regionDirectives.Count == 0)
        {
            return;
        }

        var sourceText = context.Tree.GetText(context.CancellationToken);
        var openBraceEndLineIndices = FormattingTextAnalysisUtilities.GetLineIndicesEndingWithToken(root,
                                                                                                    sourceText,
                                                                                                    static token => token.IsKind(SyntaxKind.OpenBraceToken));
        var closeBraceStartLineIndices = FormattingTextAnalysisUtilities.GetLineIndicesBeginningWithToken(root,
                                                                                                          sourceText,
                                                                                                          static token => token.IsKind(SyntaxKind.CloseBraceToken));

        foreach (var trivia in regionDirectives)
        {
            var directiveLine = sourceText.Lines.GetLineFromPosition(trivia.SpanStart);
            var directiveLineIndex = directiveLine.LineNumber;
            var isMissing = _requirePrecedingBlankLine
                                ? RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineBefore(sourceText,
                                                                                                     directiveLineIndex,
                                                                                                     openBraceEndLineIndices)
                                : RegionDirectiveBlankLineUtilities.IsMissingRequiredBlankLineAfter(sourceText,
                                                                                                    directiveLineIndex,
                                                                                                    trivia.GetStructure() is EndRegionDirectiveTriviaSyntax,
                                                                                                    closeBraceStartLineIndices);

            if (isMissing)
            {
                var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, directiveLine);
                var contentStart = directiveLine.Start + FormattingTextAnalysisUtilities.GetLeadingWhitespace(lineText).Length;
                var contentEnd = directiveLine.Start + FormattingTextAnalysisUtilities.GetTrailingWhitespaceStart(lineText);

                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, TextSpan.FromBounds(contentStart, contentEnd))));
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
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5602: Code must not contain trailing whitespace
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5602CodeMustNotContainTrailingWhitespaceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5602";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5602CodeMustNotContainTrailingWhitespaceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the lines of the inactive directives that the formatter keeps as written (FMT-PIPE-044). The directives are read once
    /// for the whole file, because finding the directive of each line on its own walks all trivia in front of it
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="sourceText">Text of the document</param>
    /// <returns>The numbers of the lines; none when the disabled text holds no opening of a string that can span lines</returns>
    private static HashSet<int> GetKeptDirectiveLines(SyntaxNode root, SourceText sourceText)
    {
        if (LineEndingUtilities.KeepsDisabledText(root) == false)
        {
            return [];
        }

        var lineNumbers = root.DescendantTrivia()
                              .Where(SyntaxTriviaUtilities.IsInactiveDirective)
                              .Select(trivia => sourceText.Lines.GetLineFromPosition(trivia.SpanStart).LineNumber);

        return new HashSet<int>(lineNumbers);
    }

    /// <summary>
    /// Analyzes the syntax tree for trailing whitespace. A run of whitespace is reported unless it is part of the text of
    /// a literal: the whitespace behind a literal's end and the whitespace inside an interpolation hole are code
    /// (SHARED-DIAG-003), whether or not a literal touches the line. The end of an inactive directive's line is not reported
    /// where the formatter keeps these lines as written (<see cref="LineEndingUtilities.KeepsDisabledText"/>, RH5602-005)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        var keptDirectiveLines = new Lazy<HashSet<int>>(() => GetKeptDirectiveLines(root, sourceText));

        foreach (var line in sourceText.Lines)
        {
            var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, line);

            if (lineText.Length == 0)
            {
                continue;
            }

            var trailingWhitespaceStart = FormattingTextAnalysisUtilities.GetTrailingWhitespaceStart(lineText);

            if (trailingWhitespaceStart >= lineText.Length)
            {
                continue;
            }

            var diagnosticStart = line.Start + trailingWhitespaceStart;

            if (FormattingTextAnalysisUtilities.IsInsideLiteralText(root.FindToken(diagnosticStart), diagnosticStart)
                || keptDirectiveLines.Value.Contains(line.LineNumber)
                || SyntaxTriviaUtilities.IsInsideCommentOrDisabledText(root, diagnosticStart))
            {
                continue;
            }

            var diagnosticSpan = TextSpan.FromBounds(diagnosticStart, line.End);

            context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, diagnosticSpan)));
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
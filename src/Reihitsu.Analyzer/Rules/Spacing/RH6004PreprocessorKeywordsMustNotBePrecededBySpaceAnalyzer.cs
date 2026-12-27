using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6004: Preprocessor keywords must not be preceded by space
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6004";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the indentation of a directive is never reported: the directive is inactive, or it is a
    /// <c>#region</c> or <c>#endregion</c>, which its keyword decides, whatever whitespace stands behind the <c>#</c>
    /// </summary>
    /// <param name="directive">Directive to inspect</param>
    /// <returns><see langword="true"/> if the directive is not checked; otherwise, <see langword="false"/></returns>
    private static bool IsExempt(DirectiveTriviaSyntax directive)
    {
        return directive.IsActive == false
               || directive.DirectiveNameToken.Kind() is SyntaxKind.RegionKeyword or SyntaxKind.EndRegionKeyword;
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);
        var nonFormattableLineIndices = FormattingTextAnalysisUtilities.GetNonFormattableLineIndices(root, sourceText);

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true)
                                   .Where(static trivia => trivia.GetStructure() is DirectiveTriviaSyntax directive
                                                           && IsExempt(directive)))
        {
            nonFormattableLineIndices.Add(sourceText.Lines.GetLineFromPosition(trivia.SpanStart).LineNumber);
        }

        foreach (var line in sourceText.Lines)
        {
            if (nonFormattableLineIndices.Contains(line.LineNumber))
            {
                continue;
            }

            var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, line);
            var trimmed = lineText.TrimStart();

            if (trimmed.StartsWith("#", StringComparison.Ordinal) == false)
            {
                continue;
            }

            var indentLength = lineText.Length - trimmed.Length;

            if (indentLength > 0)
            {
                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, TextSpan.FromBounds(line.Start, line.Start + indentLength))));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        // This rule's unit of work is a source line whose trimmed text starts with '#', inspected directly
        // through source text and trivia rather than through any syntax node; no node kind corresponds to
        // "a line", so there is nothing to register a node or token action against.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
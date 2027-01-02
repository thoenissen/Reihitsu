using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8308: No content should appear after closing XML tags
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8308";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the specified node is a direct XML documentation element
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is an element</returns>
    private static bool IsDirectElement(XmlNodeSyntax node)
    {
        return node is XmlElementSyntax or XmlEmptyElementSyntax;
    }

    /// <summary>
    /// Determines whether two positions occupy the same source line
    /// </summary>
    /// <param name="previousNode">Previous node</param>
    /// <param name="currentPosition">Current position</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if both positions share a line</returns>
    private static bool SharesLine(XmlNodeSyntax previousNode, int currentPosition, SourceText sourceText)
    {
        var previousEnd = previousNode.Span.End == previousNode.Span.Start ? previousNode.Span.End : previousNode.Span.End - 1;
        var previousEndLine = sourceText.Lines.GetLineFromPosition(previousEnd).LineNumber;
        var currentLine = sourceText.Lines.GetLineFromPosition(currentPosition).LineNumber;

        return previousEndLine == currentLine;
    }

    /// <summary>
    /// Attempts to get the span of the first meaningful text inside the XML text node: from its first character that is
    /// not white space to the end of the text on that line. Character and entity references are tokens of their own
    /// inside the text, so the span runs through every token up to the line break or the end of the text node
    /// </summary>
    /// <param name="textSyntax">XML text syntax</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <param name="span">Span of the first meaningful text</param>
    /// <returns><see langword="true"/> if meaningful text was found</returns>
    private static bool TryGetFirstMeaningfulTextSpan(XmlTextSyntax textSyntax, CancellationToken cancellationToken, out TextSpan span)
    {
        span = default;

        var start = -1;

        foreach (var token in textSyntax.TextTokens)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (start >= 0)
            {
                if (token.IsKind(SyntaxKind.XmlTextLiteralNewLineToken))
                {
                    break;
                }

                span = TextSpan.FromBounds(start, token.Span.End);

                continue;
            }

            var tokenText = token.Text;

            for (var index = 0; index < tokenText.Length; index++)
            {
                if (char.IsWhiteSpace(tokenText[index]) == false)
                {
                    start = token.SpanStart + index;
                    span = TextSpan.FromBounds(start, token.Span.End);

                    break;
                }
            }
        }

        return start >= 0;
    }

    /// <summary>
    /// Analyzes a documentation comment
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDocumentationCommentTrivia(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not DocumentationCommentTriviaSyntax documentationComment)
        {
            return;
        }

        // A comment that documents nothing is an ordinary comment, whose text the formatter leaves as written (FMT-DOC-003)
        if (DocumentingCommentUtilities.IsDocumentationOfNothing(documentationComment.ParentTrivia))
        {
            return;
        }

        var sourceText = context.Node.SyntaxTree.GetText(context.CancellationToken);
        XmlNodeSyntax previousElement = null;

        foreach (var node in documentationComment.Content)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (node is XmlTextSyntax textSyntax)
            {
                if (TryGetFirstMeaningfulTextSpan(textSyntax, context.CancellationToken, out var span))
                {
                    if (previousElement != null
                        && SharesLine(previousElement, span.Start, sourceText))
                    {
                        context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Node.SyntaxTree, span)));
                    }

                    previousElement = null;
                }

                continue;
            }

            previousElement = IsDirectElement(node) ? node : null;
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterStructuredTriviaActionWithDocumentationModeCheck(OnDocumentationCommentTrivia,
                                                                         SyntaxKind.SingleLineDocumentationCommentTrivia);
    }

    #endregion // DiagnosticAnalyzer
}
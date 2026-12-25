using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8307: Text after opening XML tag must be on same line as closing tag
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8307";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the specified element violates the rule: its content starts on the line on which its start tag
    /// starts, and its end tag is on another line
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the element violates the rule</returns>
    private static bool ViolatesRule(XmlElementSyntax element, CancellationToken cancellationToken)
    {
        if (DocumentationCommentUtilities.GetContentSpan(element) is not { } contentSpan)
        {
            return false;
        }

        var sourceText = element.SyntaxTree.GetText(cancellationToken);
        var startTagLine = sourceText.Lines.GetLineFromPosition(element.StartTag.Span.Start).LineNumber;
        var firstContentLine = sourceText.Lines.GetLineFromPosition(contentSpan.Start).LineNumber;
        var endTagLine = sourceText.Lines.GetLineFromPosition(element.EndTag.Span.Start).LineNumber;

        return startTagLine == firstContentLine
               && firstContentLine != endTagLine;
    }

    /// <summary>
    /// Determines whether the specified element belongs to a <c>///</c> comment that the formatter leaves as written:
    /// one stranded behind code, or one that holds an element without an end tag of its own
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the element's comment is left as written</returns>
    private static bool IsInCommentLeftAsWritten(XmlElementSyntax element, CancellationToken cancellationToken)
    {
        var documentationComment = element.FirstAncestorOrSelf<DocumentationCommentTriviaSyntax>();

        return documentationComment != null
               && DocumentationCommentUtilities.IsLeftAsWritten(documentationComment.ParentTrivia, element.SyntaxTree.GetText(cancellationToken));
    }

    /// <summary>
    /// Analyzes an XML documentation element
    /// </summary>
    /// <param name="context">Context</param>
    private void OnXmlElement(SyntaxNodeAnalysisContext context)
    {
        // Only the top-level elements of a single-line documentation comment are judged: an element nested inside
        // another element is part of that element's content, and the formatter never rewrites a delimited comment. An
        // inline element keeps its line breaks, because the formatter leaves it as written
        if (context.Node is not XmlElementSyntax element
            || element.Parent?.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) != true
            || DocumentationCommentUtilities.IsInlineElement(element)
            || ViolatesRule(element, context.CancellationToken) == false
            || IsInCommentLeftAsWritten(element, context.CancellationToken))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(element.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterStructuredTriviaActionWithDocumentationModeCheck(OnXmlElement, SyntaxKind.XmlElement);
    }

    #endregion // DiagnosticAnalyzer
}
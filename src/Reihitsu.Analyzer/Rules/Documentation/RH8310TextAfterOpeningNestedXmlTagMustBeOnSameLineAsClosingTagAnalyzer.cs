using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8310: Content after opening tag of nested XML element must be on same line as closing tag
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8310";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a single-line documentation comment. The comment is analyzed as a whole, so that its elements are visited
    /// once and the question whether the formatter leaves the comment as written is asked once for all of them
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDocumentationCommentTrivia(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not DocumentationCommentTriviaSyntax documentationComment)
        {
            return;
        }

        // RH8307 judges the elements at the top level of the comment
        var sourceText = context.Node.SyntaxTree.GetText(context.CancellationToken);
        var violatingElements = DocumentationCommentUtilities.GetLaidOutElements(documentationComment)
                                                             .OfType<XmlElementSyntax>()
                                                             .Where(element => element.Parent is XmlElementSyntax
                                                                               && DocumentationAnalysisUtilities.IsContentHalfWrapped(element,
                                                                                                                                      sourceText))
                                                             .ToList();

        // The formatter keeps a comment that documents nothing, or one with an element without an end tag of its own, as
        // written, so the fix would change nothing and the diagnostic would stay for good
        if (violatingElements.Count == 0
            || DocumentationCommentUtilities.IsLeftAsWritten(documentationComment.ParentTrivia))
        {
            return;
        }

        foreach (var element in violatingElements)
        {
            context.ReportDiagnostic(CreateDiagnostic(element.GetLocation()));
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
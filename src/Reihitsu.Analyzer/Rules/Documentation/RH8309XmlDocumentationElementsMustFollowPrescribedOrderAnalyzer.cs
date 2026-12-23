using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8309: XML documentation elements must follow a prescribed order
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8309";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the first top-level element of a documentation comment that stands after an element coming later in the
    /// prescribed order
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <returns>The element, or <see langword="null"/> if the elements follow the order</returns>
    private static XmlNodeSyntax GetFirstElementOutOfOrder(DocumentationCommentTriviaSyntax documentationComment)
    {
        var highestRank = -1;

        foreach (var node in documentationComment.Content)
        {
            if (node is not (XmlElementSyntax or XmlEmptyElementSyntax))
            {
                continue;
            }

            var rank = XmlDocumentationElementOrderingUtilities.GetCanonicalElementRank(XmlDocumentationElementOrderingUtilities.GetTagName(node));

            // Unknown or custom elements are tolerated and do not constrain the order
            if (rank == XmlDocumentationElementOrderingUtilities.UnknownElementRank)
            {
                continue;
            }

            if (rank < highestRank)
            {
                return node;
            }

            highestRank = rank;
        }

        return null;
    }

    /// <summary>
    /// Analyzes the documentation comments that document a declaration. The tree is analyzed as a whole, so that the
    /// position the documentation of a declaration starts at is looked up once for all comments in front of it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = context.Tree.GetRoot(context.CancellationToken);

        foreach (var token in syntaxRoot.DescendantTokens())
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (token.HasLeadingTrivia == false
                || CommentPositionUtilities.GetDocumentingCommentsStart(token,
                                                                        SyntaxTriviaUtilities.IsDocumentationCommentTrivia) is not int documentingCommentsStart)
            {
                continue;
            }

            foreach (var trivia in token.LeadingTrivia)
            {
                if (trivia.FullSpan.Start >= documentingCommentsStart
                    && trivia.GetStructure() is DocumentationCommentTriviaSyntax documentationComment
                    && GetFirstElementOutOfOrder(documentationComment) is { } element)
                {
                    context.ReportDiagnostic(CreateDiagnostic(element.GetLocation()));
                }
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeActionWithDocumentationModeCheck(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
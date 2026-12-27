using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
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
    /// Gets the first top-level element in the documentation comments of a declaration that stands after an element coming
    /// later in the prescribed order, in the same comment or in an earlier one (RH8309-003)
    /// </summary>
    /// <param name="documentationComments">Documentation comments of the declaration in source order</param>
    /// <returns>The element, or <see langword="null"/> if the elements follow the order</returns>
    private static XmlNodeSyntax GetFirstElementOutOfOrder(ImmutableArray<DocumentationCommentTriviaSyntax> documentationComments)
    {
        var highestRank = -1;

        foreach (var node in documentationComments.SelectMany(static comment => comment.Content))
        {
            var rank = XmlDocumentationElementOrderingUtilities.GetCanonicalElementRank(node);

            // Text and unknown or custom elements are tolerated and do not constrain the order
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
    /// comments that document a declaration are looked up once for all comments in front of it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = context.Tree.GetRoot(context.CancellationToken);

        foreach (var documentationComments in DocumentingCommentUtilities.GetDocumentingCommentsOfDeclarations(syntaxRoot, context.CancellationToken))
        {
            if (GetFirstElementOutOfOrder(documentationComments) is { } element)
            {
                context.ReportDiagnostic(CreateDiagnostic(element.GetLocation()));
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
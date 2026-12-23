using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8203: &lt;inheritdoc&gt; must be used with inheriting class
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8203";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Get the <c>inheritdoc</c> elements of a part of a partial member. Each part of a partial member is judged by its own
    /// documentation (SHARED-DIAG-004). The part's documentation is expanded only when one of its comments holds an include
    /// element. Later comments are read from the part's syntax when there is none, or when the expansion holds no
    /// <c>inheritdoc</c> element
    /// </summary>
    /// <param name="declaration">Declaration of the part</param>
    /// <param name="context">Context</param>
    /// <param name="laterInheritdocNode">The first direct <c>inheritdoc</c> tag of a later documentation comment of the part, when the later comments are read from the syntax</param>
    /// <returns>The first <c>inheritdoc</c> element of the part's expanded documentation, or <see langword="null"/> when it is not expanded or holds none</returns>
    private static XElement GetInheritdocOfPart(MemberDeclarationSyntax declaration,
                                                SyntaxNodeAnalysisContext context,
                                                out XmlNodeSyntax laterInheritdocNode)
    {
        var documentationComments = DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration);

        laterInheritdocNode = documentationComments.Skip(1)
                                                   .Select(obj => DirectDocumentationSyntaxChecker.GetFirstDirectTag(obj, "inheritdoc"))
                                                   .FirstOrDefault(obj => obj != null);

        if (documentationComments.Any(obj => DirectDocumentationSyntaxChecker.GetTagsIncludingNested(obj, "include").Length > 0) == false)
        {
            return null;
        }

        var expandedDocumentation = XmlDocumentationExpander.GetExpandedDocumentation(declaration, context.SemanticModel, context.CancellationToken);
        var expandedInheritdocElement = XmlDocumentationExpander.GetFirstExpandedElement(expandedDocumentation, "inheritdoc");

        // Documentation that cannot be expanded, such as malformed XML, yields no element from a later comment either
        if (expandedDocumentation == null || expandedInheritdocElement != null)
        {
            laterInheritdocNode = null;
        }

        return expandedInheritdocElement;
    }

    /// <summary>
    /// Analyze a declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MemberDeclarationSyntax declaration
            || DocumentationAnalysisUtilities.IsUnjudgedUnion(declaration, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        var documentationComment = DirectDocumentationSyntaxChecker.GetDocumentationComment(declaration);

        if (documentationComment == null)
        {
            return;
        }

        var inheritdocNode = DirectDocumentationSyntaxChecker.GetFirstDirectTag(documentationComment, "inheritdoc");

        XElement expandedInheritdocElement;
        XmlNodeSyntax laterInheritdocNode = null;

        if (PartialMemberUtilities.TryGetParts(declaration, context.SemanticModel, context.CancellationToken, out _, out _))
        {
            expandedInheritdocElement = GetInheritdocOfPart(declaration, context, out laterInheritdocNode);
        }
        else
        {
            expandedInheritdocElement = XmlDocumentationExpander.GetFirstExpandedElement(XmlDocumentationExpander.GetExpandedDocumentation(declaration,
                                                                                                                                           context.SemanticModel,
                                                                                                                                           context.CancellationToken),
                                                                                         "inheritdoc");
        }

        if (inheritdocNode == null
            && laterInheritdocNode == null
            && expandedInheritdocElement == null)
        {
            return;
        }

        if ((inheritdocNode != null && DocumentationAnalysisUtilities.HasCrefAttribute(inheritdocNode))
            || (laterInheritdocNode != null && DocumentationAnalysisUtilities.HasCrefAttribute(laterInheritdocNode))
            || (expandedInheritdocElement != null && DocumentationAnalysisUtilities.HasCrefAttribute(expandedInheritdocElement)))
        {
            return;
        }

        if (DocumentationAnalysisUtilities.CanInheritDocumentation(declaration, context.SemanticModel, context.CancellationToken))
        {
            return;
        }

        var diagnosticLocation = inheritdocNode?.GetLocation() ?? DocumentationAnalysisUtilities.GetDiagnosticLocation(declaration);

        context.ReportDiagnostic(CreateDiagnostic(diagnosticLocation));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDeclaration, DocumentationAnalysisUtilities.DocumentableDeclarationKinds);
    }

    #endregion // DiagnosticAnalyzer
}
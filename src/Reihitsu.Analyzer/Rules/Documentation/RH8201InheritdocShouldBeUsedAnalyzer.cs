using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8201: The &lt;inheritdoc&gt; Tag should be used if possible
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8201InheritdocShouldBeUsedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8201";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8201InheritdocShouldBeUsedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the member inherits documentation from an overridden or implemented member
    /// </summary>
    /// <param name="node">Member declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the member overrides a base member or implements an interface member</returns>
    /// <remarks>
    /// The <see langword="override"/> modifier is checked syntactically before any semantic lookup. A field-like event
    /// only qualifies when every declarator inherits, because the code fix replaces the documentation shared by all of
    /// them. The interfaces and interface members are judged as the analyzed build compiles them, also when an
    /// <c>#if</c> directive could change them in another build; the code fix withholds itself there (RH8201-003,
    /// SHARED-DIAG-008)
    /// </remarks>
    private static bool InheritsDocumentation(MemberDeclarationSyntax node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return node.Modifiers.Any(SyntaxKind.OverrideKeyword)
               || DocumentationAnalysisUtilities.CanInheritDocumentation(node, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Analyzes documentation comments on members that override a base member or implement an interface member and
    /// reports the first one when none of them holds an &lt;inheritdoc&gt; tag, at the top level or nested
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDocumentationCommentTrivia(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is MemberDeclarationSyntax node)
        {
            var documentationComment = DirectDocumentationSyntaxChecker.GetDocumentationComment(node);

            if (documentationComment != null
                && DirectDocumentationSyntaxChecker.HasNestedTag(node, "inheritdoc") == false
                && InheritsDocumentation(node, context.SemanticModel, context.CancellationToken))
            {
                context.ReportDiagnostic(CreateDiagnostic(documentationComment.ParentTrivia.GetLocation()));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.PropertyDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.EventDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.EventFieldDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.IndexerDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.OperatorDeclaration);
        context.RegisterSyntaxNodeActionWithDocumentationModeCheck(OnDocumentationCommentTrivia, SyntaxKind.ConversionOperatorDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
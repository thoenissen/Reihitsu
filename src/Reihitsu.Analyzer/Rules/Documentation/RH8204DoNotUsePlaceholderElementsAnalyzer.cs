using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8204: Do not use placeholder elements
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8204DoNotUsePlaceholderElementsAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8204";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8204DoNotUsePlaceholderElementsAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the node is a placeholder element. No documentation tool looks for the name, so it marks text that
    /// is still to be written in any letter case and in any XML namespace (RH8204-001)
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is a placeholder element</returns>
    private static bool IsPlaceholder(XmlNodeSyntax node)
    {
        return string.Equals(XmlDocumentationElementOrderingUtilities.GetTagName(node), "placeholder", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Analyzes the documentation comments that document a declaration. The tree is analyzed as a whole, so that the
    /// comments that document a declaration are looked up once for all comments in front of it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = context.Tree.GetRoot(context.CancellationToken);

        foreach (var placeholder in DocumentingCommentUtilities.GetDocumentingCommentsOfDeclarations(syntaxRoot, context.CancellationToken)
                                                               .SelectMany(static comments => comments)
                                                               .SelectMany(static comment => comment.DescendantNodes())
                                                               .OfType<XmlNodeSyntax>()
                                                               .Where(IsPlaceholder))
        {
            context.ReportDiagnostic(CreateDiagnostic(placeholder.GetLocation()));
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
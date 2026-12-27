using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6025: Comments must not touch code
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6025CommentsMustNotTouchCodeAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6025";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6025CommentsMustNotTouchCodeAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the syntax tree. Its comments are read from the text parsed with documentation comments, so the diagnostics
    /// do not depend on the documentation mode. Comments inside preprocessor directives belong to structured trivia and are
    /// not visited
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var syntaxRoot = DocumentationAnalysisUtilities.GetRootWithParsedDocumentation(context.Tree, context.CancellationToken);

        foreach (var comment in syntaxRoot.DescendantTokens().SelectMany(CommentPositionUtilities.GetOrdinaryCommentsOfParsedTree))
        {
            var (isMissingInFront, isMissingBehind) = CommentTouchUtilities.GetMissingSpaces(comment);

            if (isMissingInFront || isMissingBehind)
            {
                // Of a run of /// lines, each line is a comment of its own, and only the first one can touch code
                var location = CommentPositionUtilities.GetCommentLocations(comment).First();

                context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, location.SourceSpan)));
            }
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
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// RH3201: Comments must contain text
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH3201CommentsMustContainTextAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH3201";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH3201CommentsMustContainTextAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Clarity)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze the syntax tree. The lines are examined only when the file holds an empty comment
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        CommentBlockLines lines = null;

        foreach (var trivia in root.DescendantTrivia(descendIntoTrivia: true))
        {
            foreach (var emptyComment in CommentBlockLines.GetEmptyComments(trivia))
            {
                lines ??= new CommentBlockLines(root, context.Tree.GetText(context.CancellationToken), context.CancellationToken);

                if (lines.IsParagraphBreak(emptyComment) == false)
                {
                    context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, emptyComment)));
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

        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
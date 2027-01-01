using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5310: Braces of multi-line array initializers should be on their own lines
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5310";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the opening brace of a multi-line array initializer shares its line with the code it has to be
    /// separated from (RH5310-001): with the code in front of it, unless it is the value of a declaration's <c>=</c>, or with
    /// the first element
    /// </summary>
    /// <param name="initializer">Array initializer</param>
    /// <returns><see langword="true"/> if the brace is out of place</returns>
    private static bool IsOpenBraceMisplaced(InitializerExpressionSyntax initializer)
    {
        return (initializer.Parent is not EqualsValueClauseSyntax
                && CommentPositionUtilities.StartsLine(initializer.OpenBraceToken) == false)
               || (initializer.Expressions.Count > 0
                   && CommentPositionUtilities.StartsLine(initializer.Expressions[0].GetFirstToken()) == false);
    }

    /// <summary>
    /// Determines whether the closing brace of a multi-line array initializer shares its line with the code in front of it or,
    /// behind a row, with the next element (RH5310-002)
    /// </summary>
    /// <param name="initializer">Array initializer</param>
    /// <param name="nextElement">The element behind the initializer when it is a row, or <see langword="null"/> when there is none</param>
    /// <returns><see langword="true"/> if the brace is out of place</returns>
    private static bool IsCloseBraceMisplaced(InitializerExpressionSyntax initializer, ExpressionSyntax nextElement)
    {
        return CommentPositionUtilities.StartsLine(initializer.CloseBraceToken) == false
               || (nextElement != null
                   && CommentPositionUtilities.StartsLine(nextElement.GetFirstToken()) == false);
    }

    /// <summary>
    /// Reports the misplaced braces of an array initializer and of its rows. An initializer on one line holds only rows on one
    /// line, so nothing in it is reported (RH5310-003)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="initializer">Array initializer</param>
    /// <param name="nextElement">The element behind the initializer when it is a row, or <see langword="null"/> when there is none</param>
    private void ReportMisplacedBraces(SyntaxNodeAnalysisContext context, InitializerExpressionSyntax initializer, ExpressionSyntax nextElement)
    {
        if (ArrayInitializerUtilities.SpansSeveralLines(initializer) == false)
        {
            return;
        }

        if (IsOpenBraceMisplaced(initializer))
        {
            context.ReportDiagnostic(CreateDiagnostic(initializer.OpenBraceToken.GetLocation()));
        }

        if (IsCloseBraceMisplaced(initializer, nextElement))
        {
            context.ReportDiagnostic(CreateDiagnostic(initializer.CloseBraceToken.GetLocation()));
        }

        var elements = initializer.Expressions;

        for (var elementIndex = 0; elementIndex < elements.Count; elementIndex++)
        {
            if (ArrayInitializerUtilities.IsRow(elements[elementIndex]))
            {
                ReportMisplacedBraces(context,
                                      (InitializerExpressionSyntax)elements[elementIndex],
                                      elementIndex + 1 < elements.Count
                                          ? elements[elementIndex + 1]
                                          : null);
            }
        }
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.ArrayInitializerExpression"/> occurrences. A row is analyzed with the initializer
    /// around it, which knows the element behind the row without searching for it. Nothing is reported in a file with a syntax
    /// error (SHARED-JOIN-002)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="errorVerdicts">Syntax error verdict per tree</param>
    private void OnArrayInitializer(SyntaxNodeAnalysisContext context, SyntaxTreeErrorVerdictCache errorVerdicts)
    {
        if (ArrayInitializerUtilities.IsRow(context.Node) == false
            && errorVerdicts.ContainsError(context.Node.SyntaxTree, context.CancellationToken) == false)
        {
            ReportMisplacedBraces(context, (InitializerExpressionSyntax)context.Node, null);
        }
    }

    /// <summary>
    /// Starts the analysis of a compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var errorVerdicts = new SyntaxTreeErrorVerdictCache();

        context.RegisterSyntaxNodeAction(nodeContext => OnArrayInitializer(nodeContext, errorVerdicts),
                                         SyntaxKind.ArrayInitializerExpression);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}
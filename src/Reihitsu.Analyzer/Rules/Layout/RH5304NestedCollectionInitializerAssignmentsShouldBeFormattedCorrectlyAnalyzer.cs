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
/// RH5304: Nested collection initializer assignments should be formatted correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5304";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzing the collection initializer assignments within every <see cref="SyntaxKind.ObjectInitializerExpression"/>,
    /// whether it belongs to an object creation or is itself assigned inside another object initializer (RH5304-001)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnObjectInitializerExpression(SyntaxNodeAnalysisContext context)
    {
        var objectInitializer = (InitializerExpressionSyntax)context.Node;

        foreach (var memberInitializer in objectInitializer.Expressions.OfType<AssignmentExpressionSyntax>())
        {
            // Only analyze assignments where the value is a collection initializer
            if (memberInitializer.Right is not InitializerExpressionSyntax collectionInitializer)
            {
                continue;
            }

            // Verify it's a collection initializer (has braces)
            if (collectionInitializer.Kind() != SyntaxKind.CollectionInitializerExpression)
            {
                continue;
            }

            CheckNestedCollectionInitializerAssignment(context, memberInitializer, collectionInitializer);
        }
    }

    /// <summary>
    /// Checks if a nested collection initializer assignment has proper formatting
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="assignment">The assignment expression</param>
    /// <param name="collectionInitializer">The collection initializer</param>
    private void CheckNestedCollectionInitializerAssignment(SyntaxNodeAnalysisContext context,
                                                            AssignmentExpressionSyntax assignment,
                                                            InitializerExpressionSyntax collectionInitializer)
    {
        var assignmentTargetPosition = assignment.Left.GetLocation().GetLineSpan().StartLinePosition;
        var equalsTokenPosition = assignment.OperatorToken.GetLocation().GetLineSpan().StartLinePosition;
        var openBracePosition = collectionInitializer.OpenBraceToken.GetLocation().GetLineSpan().StartLinePosition;
        var closeBracePosition = collectionInitializer.CloseBraceToken.GetLocation().GetLineSpan().StartLinePosition;

        // Rule 1: Assignment target and equals must be on the same line
        if (assignmentTargetPosition.Line != equalsTokenPosition.Line)
        {
            context.ReportDiagnostic(CreateDiagnostic(assignment.GetLocation()));

            return;
        }

        // Rule 2: The opening brace must be on the same line as the equals sign
        if (equalsTokenPosition.Line != openBracePosition.Line)
        {
            context.ReportDiagnostic(CreateDiagnostic(assignment.GetLocation()));

            return;
        }

        var isSingleLineCollection = openBracePosition.Line == closeBracePosition.Line;

        // Rule 3: Single-line nested collection initializers are always allowed, because every item is
        // necessarily on the brace line when the opening and closing braces share that line.
        if (isSingleLineCollection)
        {
            return;
        }

        // Rule 4: In multi-line form, the closing brace must be the first code on its line, in the column of the opening brace.
        if (InitializerLayoutAnalysisUtilities.IsAlignedAt(collectionInitializer.CloseBraceToken, openBracePosition.Character) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(assignment.GetLocation()));

            return;
        }

        // Rule 5: In multi-line form, every collection element must be the first code on its line, one level deeper than
        // the opening brace.
        foreach (var expression in collectionInitializer.Expressions)
        {
            if (InitializerLayoutAnalysisUtilities.IsAlignedAt(expression.GetFirstToken(),
                                                               openBracePosition.Character + SyntaxIndentationUtilities.IndentSize) == false)
            {
                context.ReportDiagnostic(CreateDiagnostic(assignment.GetLocation()));

                return;
            }

            if (expression is InitializerExpressionSyntax complexElement
                && complexElement.IsKind(SyntaxKind.ComplexElementInitializerExpression)
                && InitializerLayoutAnalysisUtilities.FindFirstComplexElementMisalignment(complexElement,
                                                                                          openBracePosition.Character
                                                                                          + SyntaxIndentationUtilities.IndentSize) != null)
            {
                context.ReportDiagnostic(CreateDiagnostic(assignment.GetLocation()));

                return;
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnObjectInitializerExpression, SyntaxKind.ObjectInitializerExpression);
    }

    #endregion // DiagnosticAnalyzer
}
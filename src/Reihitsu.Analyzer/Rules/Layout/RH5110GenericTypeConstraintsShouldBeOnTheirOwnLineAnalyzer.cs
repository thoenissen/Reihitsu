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
/// RH5110: Generic type constraints should be on their own line with proper indentation
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5110";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes constraint clauses for a declaration. The clauses of a declaration inside an interpolation that cannot
    /// hold a line break are not reported, because they cannot start their own lines there (RH5110-004). The clauses of a
    /// declaration whose first token has a comment in front of it on its line are not reported either, because the expected
    /// column is measured from that token while the formatter indents the clauses from the line's start (RH5110-006)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="declaration">Declaration</param>
    /// <param name="constraintClauses">Constraint clauses</param>
    private void AnalyzeConstraintClauses(SyntaxNodeAnalysisContext context, SyntaxNode declaration, SyntaxList<TypeParameterConstraintClauseSyntax> constraintClauses)
    {
        var firstToken = declaration.GetFirstToken();

        if (constraintClauses.Count == 0
            || StringInterpolationUtilities.IsInsideSingleLineInterpolation(declaration)
            || CommentPositionUtilities.TryGetLineStartComment(firstToken, true, out _))
        {
            return;
        }

        var expectedColumn = firstToken.GetLocation().GetLineSpan().StartLinePosition.Character
                             + SyntaxIndentationUtilities.IndentSize;

        foreach (var whereKeyword in constraintClauses.Select(constraintClause => constraintClause.WhereKeyword))
        {
            var previousToken = whereKeyword.GetPreviousToken();

            if (previousToken.RawKind == 0)
            {
                continue;
            }

            var whereLineSpan = whereKeyword.GetLocation().GetLineSpan();
            var previousLineSpan = previousToken.GetLocation().GetLineSpan();
            var isOnOwnLine = whereLineSpan.StartLinePosition.Line > previousLineSpan.EndLinePosition.Line;
            var hasExpectedIndentation = CommentPositionUtilities.GetLineStartColumn(whereKeyword) == expectedColumn;

            if (isOnOwnLine == false
                || hasExpectedIndentation == false)
            {
                context.ReportDiagnostic(CreateDiagnostic(whereKeyword.GetLocation()));

                break;
            }
        }
    }

    /// <summary>
    /// Analyzes class declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnClassDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ClassDeclarationSyntax classDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, classDeclaration, classDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes delegate declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDelegateDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not DelegateDeclarationSyntax delegateDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, delegateDeclaration, delegateDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes extension block declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnExtensionBlockDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ExtensionBlockDeclarationSyntax extensionBlock)
        {
            return;
        }

        AnalyzeConstraintClauses(context, extensionBlock, extensionBlock.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes interface declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnInterfaceDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not InterfaceDeclarationSyntax interfaceDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, interfaceDeclaration, interfaceDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes local function statements
    /// </summary>
    /// <param name="context">Context</param>
    private void OnLocalFunctionStatement(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not LocalFunctionStatementSyntax localFunctionStatement)
        {
            return;
        }

        AnalyzeConstraintClauses(context, localFunctionStatement, localFunctionStatement.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes method declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnMethodDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MethodDeclarationSyntax methodDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, methodDeclaration, methodDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes record declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnRecordDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not RecordDeclarationSyntax recordDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, recordDeclaration, recordDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes struct declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnStructDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not StructDeclarationSyntax structDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, structDeclaration, structDeclaration.ConstraintClauses);
    }

    /// <summary>
    /// Analyzes union declarations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnUnionDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not UnionDeclarationSyntax unionDeclaration)
        {
            return;
        }

        AnalyzeConstraintClauses(context, unionDeclaration, unionDeclaration.ConstraintClauses);
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnClassDeclaration, SyntaxKind.ClassDeclaration);
        context.RegisterSyntaxNodeAction(OnStructDeclaration, SyntaxKind.StructDeclaration);
        context.RegisterSyntaxNodeAction(OnInterfaceDeclaration, SyntaxKind.InterfaceDeclaration);
        context.RegisterSyntaxNodeAction(OnRecordDeclaration, SyntaxKind.RecordDeclaration);
        context.RegisterSyntaxNodeAction(OnUnionDeclaration, SyntaxKind.UnionDeclaration);
        context.RegisterSyntaxNodeAction(OnExtensionBlockDeclaration, SyntaxKind.ExtensionBlockDeclaration);
        context.RegisterSyntaxNodeAction(OnMethodDeclaration, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeAction(OnDelegateDeclaration, SyntaxKind.DelegateDeclaration);
        context.RegisterSyntaxNodeAction(OnLocalFunctionStatement, SyntaxKind.LocalFunctionStatement);
    }

    #endregion // DiagnosticAnalyzer
}
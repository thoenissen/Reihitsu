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
    /// Determines whether the first token of a declaration does not start its line and what stands directly in front of it
    /// on that line, with only whitespace between, is comment text or the colon of the declaration's own label
    /// (RH5110-006). The comment text may be owned by the first token's leading trivia or by the trailing trivia of the
    /// token in front of it, or be the last line of a multi-line comment that ends on that line
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="firstToken">First token of the declaration</param>
    /// <returns><see langword="true"/> if comment text or the declaration's own label stands directly in front of its first token</returns>
    private static bool IsDirectlyBehindCommentOrOwnLabel(SyntaxNode declaration, SyntaxToken firstToken)
    {
        if (SyntaxTokenPositionUtilities.StartsLine(firstToken))
        {
            return false;
        }

        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(firstToken);

        if (TryGetCommentDecision(firstToken.LeadingTrivia, out var isBehindComment)
            || (previousToken.IsKind(SyntaxKind.None) == false
                && TryGetCommentDecision(previousToken.TrailingTrivia, out isBehindComment)))
        {
            return isBehindComment;
        }

        return declaration.Parent is LabeledStatementSyntax labeledStatement
               && labeledStatement.Statement == declaration
               && previousToken == labeledStatement.ColonToken;
    }

    /// <summary>
    /// Decides from the end of a trivia list whether comment text is the last content in it: whitespace is skipped, a
    /// comment that does not end its line decides <see langword="true"/>, and any other trivia, including a comment that
    /// ends its line, decides <see langword="false"/>
    /// </summary>
    /// <param name="triviaList">Trivia list</param>
    /// <param name="isComment">Whether the last content of the list is comment text</param>
    /// <returns><see langword="true"/> if the list holds content other than whitespace, so the decision is taken</returns>
    private static bool TryGetCommentDecision(SyntaxTriviaList triviaList, out bool isComment)
    {
        for (var triviaIndex = triviaList.Count - 1; triviaIndex >= 0; triviaIndex--)
        {
            var trivia = triviaList[triviaIndex];

            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                continue;
            }

            isComment = SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                        && SyntaxTriviaUtilities.EndsLine(trivia) == false;

            return true;
        }

        isComment = false;

        return false;
    }

    /// <summary>
    /// Analyzes constraint clauses for a declaration. The clauses of a declaration inside an interpolation that cannot
    /// hold a line break are not reported, because they cannot start their own lines there (RH5110-004). The clauses of a
    /// declaration directly behind comment text or its own label on its line are not reported either, because the expected
    /// column is measured from its first token while formatting may keep the declaration behind that text and indent the
    /// clauses from the line's start (RH5110-006)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="declaration">Declaration</param>
    /// <param name="constraintClauses">Constraint clauses</param>
    private void AnalyzeConstraintClauses(SyntaxNodeAnalysisContext context,
                                          SyntaxNode declaration,
                                          SyntaxList<TypeParameterConstraintClauseSyntax> constraintClauses)
    {
        var firstToken = declaration.GetFirstToken();

        if (constraintClauses.Count == 0
            || StringInterpolationUtilities.IsInsideSingleLineInterpolation(declaration)
            || IsDirectlyBehindCommentOrOwnLabel(declaration, firstToken))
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
    /// Analyzes record class and record struct declarations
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
        context.RegisterSyntaxNodeAction(OnRecordDeclaration, SyntaxKind.RecordDeclaration, SyntaxKind.RecordStructDeclaration);
        context.RegisterSyntaxNodeAction(OnUnionDeclaration, SyntaxKind.UnionDeclaration);
        context.RegisterSyntaxNodeAction(OnExtensionBlockDeclaration, SyntaxKind.ExtensionBlockDeclaration);
        context.RegisterSyntaxNodeAction(OnMethodDeclaration, SyntaxKind.MethodDeclaration);
        context.RegisterSyntaxNodeAction(OnDelegateDeclaration, SyntaxKind.DelegateDeclaration);
        context.RegisterSyntaxNodeAction(OnLocalFunctionStatement, SyntaxKind.LocalFunctionStatement);
    }

    #endregion // DiagnosticAnalyzer
}
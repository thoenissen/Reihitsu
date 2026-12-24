using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2009: Methods should not exceed the complexity limit
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2009";

    /// <summary>
    /// Default limit of the cognitive complexity of a member's body
    /// </summary>
    private const int DefaultLimit = 15;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Receives each judged member, reported or not, or <see langword="null"/>
    /// </summary>
    private readonly Action<CognitiveComplexityJudgment> _onJudged;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    /// <summary>
    /// Constructor. The analyzer also hands over each member it judges, so a caller that shows the cognitive complexity
    /// takes from the rule itself which members it judges and what it decides about them
    /// </summary>
    /// <param name="onJudged">Receives each judged member, reported or not</param>
    internal RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer(Action<CognitiveComplexityJudgment> onJudged)
        : this()
    {
        _onJudged = onJudged;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a node is a member that has a body or an initializer to judge (RH2009-002, RH2009-005,
    /// RH2009-007). The compiler can still keep the analyzer from judging it, as code it treats as generated
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> when the member has a body or an initializer to judge; otherwise <see langword="false"/></returns>
    internal static bool HasJudgedPart(SyntaxNode node)
    {
        return MemberBodyUtilities.TryGetBody(node, out _, out _, out _)
               || TryGetInitializer(node, out _, out _);
    }

    /// <summary>
    /// Tries to get the initializer of a field (a <c>const</c> field included), of a field-like event, or of a property,
    /// and the token that names the member (RH2009-007). Each variable of a field or event declaration is a member of its
    /// own; a variable of a local declaration, or of a <c>for</c>, <c>using</c>, or <c>fixed</c> statement, is not
    /// </summary>
    /// <param name="node">Variable declarator or property declaration</param>
    /// <param name="initializer">Initializer, or <see langword="null"/></param>
    /// <param name="nameToken">Identifier of the member</param>
    /// <returns><see langword="true"/> when the node is a field, event, or property with an initializer; otherwise <see langword="false"/></returns>
    private static bool TryGetInitializer(SyntaxNode node, out EqualsValueClauseSyntax initializer, out SyntaxToken nameToken)
    {
        (initializer, nameToken) = node switch
                                   {
                                       VariableDeclaratorSyntax
                                       {
                                           Parent.Parent: FieldDeclarationSyntax
                                                          or EventFieldDeclarationSyntax
                                       } variable => (variable.Initializer, variable.Identifier),
                                       PropertyDeclarationSyntax property => (property.Initializer, property.Identifier),
                                       _ => ((EqualsValueClauseSyntax)null, default(SyntaxToken))
                                   };

        return initializer != null;
    }

    /// <summary>
    /// Start of the compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var limit = ConfiguredLimitUtilities.ResolveLimit(ConfiguredLimitUtilities.GetDesignSection(context.Options),
                                                          design => design.MaximumMethodComplexity,
                                                          DefaultLimit);

        context.RegisterSyntaxNodeAction(analysisContext => OnMember(analysisContext, limit), MemberBodyUtilities.MemberKinds);
        context.RegisterSyntaxNodeAction(analysisContext => OnInitializer(analysisContext, limit),
                                         SyntaxKind.VariableDeclarator,
                                         SyntaxKind.PropertyDeclaration);
    }

    /// <summary>
    /// Judges a body, reports the member when its cognitive complexity exceeds the limit, and hands the judgment over
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="body">Block body, the expression of an expression body, or the value of an initializer</param>
    /// <param name="member">The judged method or local function, whose invocations count as recursion, or <see langword="null"/> for a member that cannot be invoked</param>
    /// <param name="nameToken">Token that names the member</param>
    /// <param name="limit">Limit that applies</param>
    private void Judge(SyntaxNodeAnalysisContext context, SyntaxNode body, IMethodSymbol member, SyntaxToken nameToken, int limit)
    {
        var complexity = CognitiveComplexityWalker.Compute(body, context.SemanticModel, member, context.CancellationToken);
        var judgment = new CognitiveComplexityJudgment(nameToken, body, member, context.SemanticModel, complexity, limit);

        if (judgment.IsReported)
        {
            context.ReportDiagnostic(CreateDiagnostic(nameToken.GetLocation(), complexity.Total, limit));
        }

        _onJudged?.Invoke(judgment);
    }

    /// <summary>
    /// Analyzing a judged member
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="limit">Limit that applies</param>
    private void OnMember(SyntaxNodeAnalysisContext context, int limit)
    {
        if (MemberBodyUtilities.TryGetBody(context.Node, out var body, out var expressionBody, out var nameToken) == false)
        {
            return;
        }

        var member = context.Node is MethodDeclarationSyntax or LocalFunctionStatementSyntax
                         ? context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) as IMethodSymbol
                         : null;

        Judge(context, (SyntaxNode)body ?? expressionBody.Expression, member, nameToken, limit);
    }

    /// <summary>
    /// Analyzing the initializer of a field, an event, or a property, judged like the expression of a property's
    /// expression body and without recursion (RH2009-007)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="limit">Limit that applies</param>
    private void OnInitializer(SyntaxNodeAnalysisContext context, int limit)
    {
        if (TryGetInitializer(context.Node, out var initializer, out var nameToken) == false)
        {
            return;
        }

        Judge(context, initializer.Value, null, nameToken, limit);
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
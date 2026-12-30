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
    /// Receives each judged member, above the limit or not, or <see langword="null"/>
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
    /// Constructor for a caller that shows the cognitive complexity of every judged member. The analyzer hands over each
    /// member it judges and reports a diagnostic on each, above the limit or not, so the caller takes from the rule itself
    /// what it decides, and from the diagnostics that come back which members the compiler lets it report: the compiler
    /// also runs the analyzer on some code it treats as generated and drops the diagnostics afterwards
    /// </summary>
    /// <param name="onJudged">Receives each judged member, above the limit or not</param>
    internal RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer(Action<CognitiveComplexityJudgment> onJudged)
        : this()
    {
        _onJudged = onJudged;
    }

    #endregion // Constructor

    #region Methods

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
    /// Judges a body, reports the member when RH2009 objects to it or a caller receives every judgment, and hands the
    /// judgment over
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="body">Block body, the expression of an expression body, or the value of an initializer</param>
    /// <param name="nameToken">Token that names the member</param>
    /// <param name="limit">Limit that applies</param>
    private void Judge(SyntaxNodeAnalysisContext context, SyntaxNode body, SyntaxToken nameToken, int limit)
    {
        var complexity = CognitiveComplexityWalker.Compute(body, context.Node, context.CancellationToken);
        var judgment = new CognitiveComplexityJudgment(nameToken, complexity, limit);

        if (judgment.IsReported
            || _onJudged != null)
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

        Judge(context, (SyntaxNode)body ?? expressionBody.Expression, nameToken, limit);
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

        Judge(context, initializer.Value, nameToken, limit);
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
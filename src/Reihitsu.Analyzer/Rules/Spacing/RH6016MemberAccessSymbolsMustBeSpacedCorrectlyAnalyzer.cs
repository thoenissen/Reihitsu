using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Spacing;

/// <summary>
/// RH6016: Member access symbols must be spaced correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH6016";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Spacing)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the token is a symbol whose spacing this rule owns: a member-access symbol
    /// (<see cref="TightTokenUtilities.IsMemberAccessToken"/>) or the <c>::</c> of an alias-qualified name
    /// </summary>
    /// <param name="token">Token to inspect</param>
    /// <returns><see langword="true"/> if the token is such a symbol; otherwise, <see langword="false"/></returns>
    private static bool IsMemberAccessSymbol(SyntaxToken token)
    {
        return TightTokenUtilities.IsMemberAccessToken(token)
               || TightTokenUtilities.IsAliasQualifier(token);
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);

        foreach (var token in root.DescendantTokens().Where(IsMemberAccessSymbol))
        {
            var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

            if (hasLeadingSpace || hasTrailingSpace)
            {
                context.ReportDiagnostic(CreateDiagnostic(token.GetLocation()));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        // The dot token alone is owned by member access, qualified name, using-directive and member-binding
        // node kinds alike, and Roslyn offers no syntax-token action; there is no closed node-kind set that
        // would narrow this scan rather than merely rename it.
        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}
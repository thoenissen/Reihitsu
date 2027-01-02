using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5120: Embedded statements must start on their own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5120";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a statement that owns an embedded statement. The embedded statement is reported when it starts on the line on
    /// which the owner's header ends (RH5120-001), unless it is a block or only <c>;</c> (RH5120-002) or stands inside an
    /// interpolation that cannot hold a line break (RH5120-007)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnOwner(SyntaxNodeAnalysisContext context)
    {
        var statement = SyntaxNodeUtilities.GetEmbeddedStatement(context.Node);

        if (statement is null or BlockSyntax or EmptyStatementSyntax)
        {
            return;
        }

        var headerEnd = statement.GetFirstToken().GetPreviousToken();

        if (SyntaxNodeUtilities.IsSingleLineSpan(statement.SyntaxTree, TextSpan.FromBounds(headerEnd.Span.End, statement.SpanStart))
            && StringInterpolationUtilities.IsInsideSingleLineInterpolation(statement) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(statement.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnOwner,
                                         SyntaxKind.WhileStatement,
                                         SyntaxKind.ForStatement,
                                         SyntaxKind.ForEachStatement,
                                         SyntaxKind.ForEachVariableStatement,
                                         SyntaxKind.UsingStatement,
                                         SyntaxKind.LockStatement,
                                         SyntaxKind.FixedStatement,
                                         SyntaxKind.DoStatement);
    }

    #endregion // DiagnosticAnalyzer
}
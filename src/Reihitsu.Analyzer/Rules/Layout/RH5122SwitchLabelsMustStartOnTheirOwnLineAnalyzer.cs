using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5122: Switch labels must start on their own line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5122";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a label stands behind other code: its keyword stands on the line of the token in front of it, which
    /// is the opening brace of the <c>switch</c> statement, the colon of another label, or the last token of a statement
    /// (RH5122-001)
    /// </summary>
    /// <param name="label">Label to inspect</param>
    /// <returns><see langword="true"/> if the label stands behind other code on its line; otherwise, <see langword="false"/></returns>
    internal static bool StandsBehindOtherCode(SwitchLabelSyntax label)
    {
        return StandsBehindOtherCode(label, label.Keyword.GetPreviousToken());
    }

    /// <summary>
    /// Determines whether a label stands behind other code, as <see cref="StandsBehindOtherCode(SwitchLabelSyntax)"/> does, for
    /// a caller that knows the token in front of the label
    /// </summary>
    /// <param name="label">Label to inspect</param>
    /// <param name="previousToken">Token in front of the label</param>
    /// <returns><see langword="true"/> if the label stands behind other code on its line; otherwise, <see langword="false"/></returns>
    private static bool StandsBehindOtherCode(SwitchLabelSyntax label, SyntaxToken previousToken)
    {
        return SyntaxTokenPositionUtilities.GetLine(previousToken) == SyntaxTokenPositionUtilities.GetLine(label.Keyword);
    }

    /// <summary>
    /// Analyzes the labels of a <c>switch</c> statement. A label is reported when it stands behind other code on its line,
    /// unless it stands inside an interpolation that cannot hold a line break (RH5122-006). The labels are walked in order
    /// with the token in front of each, because finding that token from a label costs time in proportion to the number of
    /// its siblings
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSwitchStatement(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not SwitchStatementSyntax switchStatement)
        {
            return;
        }

        var previousToken = switchStatement.OpenBraceToken;

        foreach (var section in switchStatement.Sections)
        {
            foreach (var label in section.Labels)
            {
                if (StandsBehindOtherCode(label, previousToken)
                    && StringInterpolationUtilities.IsInsideSingleLineInterpolation(label) == false)
                {
                    context.ReportDiagnostic(CreateDiagnostic(label.GetLocation()));
                }

                previousToken = label.GetLastToken();
            }

            previousToken = section.GetLastToken();
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnSwitchStatement, SyntaxKind.SwitchStatement);
    }

    #endregion // DiagnosticAnalyzer
}
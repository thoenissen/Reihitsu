using System.Collections.Immutable;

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
/// RH5301: Object initializer should be formatted correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5301";

    /// <summary>
    /// Key of the diagnostic property that marks a diagnostic about a misplaced member. Without it, the diagnostic is about
    /// a misplaced brace. An assignment can be reported for either reason at the same location, and the code fix lays out
    /// the initializer around a misplaced member (RH5301-004)
    /// </summary>
    internal const string MisplacedMemberPropertyKey = "MisplacedMember";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Properties of a diagnostic about a misplaced member
    /// </summary>
    private static readonly ImmutableDictionary<string, string> _misplacedMemberProperties = ImmutableDictionary<string, string>.Empty.Add(MisplacedMemberPropertyKey,
                                                                                                                                           bool.TrueString);

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Tries to get the column the layout of an object initializer is measured from: the column of the <c>new</c> keyword for
    /// the initializer of an object creation, and the column the opening brace stands in for an initializer assigned inside
    /// another object initializer. An assigned initializer whose braces stand on one line has no layout to check (RH5301-005)
    /// </summary>
    /// <param name="objectInitializer">Object initializer</param>
    /// <param name="anchorColumn">Column of the anchor</param>
    /// <returns><see langword="true"/> when the layout of the initializer is checked</returns>
    private static bool TryGetAnchorColumn(InitializerExpressionSyntax objectInitializer, out int anchorColumn)
    {
        switch (objectInitializer.Parent)
        {
            case BaseObjectCreationExpressionSyntax objectCreation:
                {
                    anchorColumn = SyntaxTokenPositionUtilities.GetColumn(objectCreation.NewKeyword);

                    return true;
                }

            case AssignmentExpressionSyntax:
                {
                    anchorColumn = SyntaxTokenPositionUtilities.GetColumn(objectInitializer.OpenBraceToken);

                    return SyntaxTokenPositionUtilities.GetLine(objectInitializer.OpenBraceToken)
                           != SyntaxTokenPositionUtilities.GetLine(objectInitializer.CloseBraceToken);
                }

            default:
                {
                    anchorColumn = 0;

                    return false;
                }
        }
    }

    /// <summary>
    /// Determines whether a brace of an object initializer is misplaced. The opening brace of an assigned initializer is the
    /// anchor itself, so only its closing brace can be (RH5301-001)
    /// </summary>
    /// <param name="objectInitializer">Object initializer</param>
    /// <param name="anchorColumn">Column of the initializer's anchor</param>
    /// <returns><see langword="true"/> when a brace is misplaced</returns>
    private static bool HasMisplacedBrace(InitializerExpressionSyntax objectInitializer, int anchorColumn)
    {
        return (objectInitializer.Parent is BaseObjectCreationExpressionSyntax
                && InitializerLayoutAnalysisUtilities.IsAlignedAt(objectInitializer.OpenBraceToken, anchorColumn) == false)
               || InitializerLayoutAnalysisUtilities.IsAlignedAt(objectInitializer.CloseBraceToken, anchorColumn) == false;
    }

    /// <summary>
    /// Determines whether a member assignment does not start one level deeper than the anchor of its initializer
    /// </summary>
    /// <param name="memberInitializer">Member assignment</param>
    /// <param name="anchorColumn">Column of the initializer's anchor</param>
    /// <returns><see langword="true"/> when the member is misplaced</returns>
    private static bool IsMisplacedMember(AssignmentExpressionSyntax memberInitializer, int anchorColumn)
    {
        return InitializerLayoutAnalysisUtilities.IsAlignedAt(memberInitializer.GetFirstToken(),
                                                              anchorColumn + SyntaxIndentationUtilities.IndentSize) == false;
    }

    /// <summary>
    /// Determines whether the initializer around an assigned initializer reports the assignment as a misplaced member, which
    /// then gets no second diagnostic for its own braces (RH5301-003)
    /// </summary>
    /// <param name="objectInitializer">Object initializer</param>
    /// <returns><see langword="true"/> when the initializer is assigned by a member that is reported as misplaced</returns>
    private static bool IsReportedAsMisplacedMember(InitializerExpressionSyntax objectInitializer)
    {
        return objectInitializer.Parent is AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax outerInitializer } assignment
               && TryGetAnchorColumn(outerInitializer, out var outerAnchorColumn)
               && HasMisplacedBrace(outerInitializer, outerAnchorColumn) == false
               && IsMisplacedMember(assignment, outerAnchorColumn);
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.ObjectInitializerExpression"/> occurrences, each on its own: a misplaced brace is
    /// reported on the object creation or the assignment the initializer belongs to, and otherwise each misplaced member on
    /// that member. An initializer inside an interpolation that cannot hold a line break is not reported, because its braces
    /// cannot start their own lines there (SHARED-INIT-003)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnObjectInitializerExpression(SyntaxNodeAnalysisContext context)
    {
        var objectInitializer = (InitializerExpressionSyntax)context.Node;

        if (StringInterpolationUtilities.IsInsideSingleLineInterpolation(objectInitializer)
            || TryGetAnchorColumn(objectInitializer, out var anchorColumn) == false)
        {
            return;
        }

        if (HasMisplacedBrace(objectInitializer, anchorColumn))
        {
            if (IsReportedAsMisplacedMember(objectInitializer) == false)
            {
                context.ReportDiagnostic(CreateDiagnostic(objectInitializer.Parent.GetLocation()));
            }

            return;
        }

        foreach (var memberInitializer in objectInitializer.Expressions
                                                           .OfType<AssignmentExpressionSyntax>()
                                                           .Where(memberInitializer => IsMisplacedMember(memberInitializer, anchorColumn)))
        {
            // Report at the offending member so multiple misaligned members do not produce duplicate
            // diagnostics that all share the span of the whole object creation or assignment
            context.ReportDiagnostic(CreateDiagnostic(memberInitializer.GetLocation(), _misplacedMemberProperties));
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
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;
using Reihitsu.Core.Enumerations;

namespace Reihitsu.Analyzer.Rules.Organization;

/// <summary>
/// RH7103: Static elements must appear before instance elements
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH7103";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Organization)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyze the type declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnTypeDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not TypeDeclarationSyntax typeDeclaration)
        {
            return;
        }

        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);
        var seenInstanceGroups = new HashSet<(int RegionIndex, OrderingMemberKindGroup MemberKind, OrderingAccessibilityGroup AccessibilityGroup)>();

        foreach (var memberDeclaration in typeDeclaration.Members)
        {
            // A constant is not compared, and neither is a declaration in no accessibility group (SHARED-ORDACC-005,
            // SHARED-ORDACC-006); constructors share one group whatever their accessibility (RH7103-009)
            if (OrderingDeclarationUtilities.IsConst(memberDeclaration)
                || OrderingDeclarationUtilities.TryGetStaticOrderingAccessibilityGroup(memberDeclaration, out var accessibilityGroup) == false)
            {
                continue;
            }

            var group = (RegionDirectiveUtilities.GetContainingRegionIndex(memberDeclaration, regions),
                         OrderingDeclarationUtilities.GetMemberKind(memberDeclaration),
                         accessibilityGroup);

            if (OrderingDeclarationUtilities.IsStatic(memberDeclaration))
            {
                // The modifiers are judged as the analyzed build compiles them, also when a conditional directive
                // splits them; the fix withholds itself there (RH7103-001, SHARED-DIAG-008)
                if (seenInstanceGroups.Contains(group))
                {
                    context.ReportDiagnostic(CreateDiagnostic(OrderingDeclarationUtilities.GetDiagnosticLocation(memberDeclaration)));
                }

                continue;
            }

            seenInstanceGroups.Add(group);
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnTypeDeclaration,
                                         SyntaxKind.ClassDeclaration,
                                         SyntaxKind.StructDeclaration,
                                         SyntaxKind.InterfaceDeclaration,
                                         SyntaxKind.RecordDeclaration,
                                         SyntaxKind.RecordStructDeclaration,
                                         SyntaxKind.UnionDeclaration,
                                         SyntaxKind.ExtensionBlockDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
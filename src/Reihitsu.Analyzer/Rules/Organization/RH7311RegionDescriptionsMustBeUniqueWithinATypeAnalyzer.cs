using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Organization;

/// <summary>
/// RH7311: Region descriptions must be unique within a type
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH7311";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Organization)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes the type declaration
    /// </summary>
    /// <param name="context">Context</param>
    private void OnTypeDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not TypeDeclarationSyntax typeDeclaration)
        {
            return;
        }

        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration, includeHeaderRegions: true);

        if (regions.Count < 2)
        {
            return;
        }

        var describedRegions = new List<(RegionDirectiveTriviaSyntax Directive, string Description)>();

        foreach (var regionTrivia in regions.Select(region => region.Region))
        {
            // The regions are judged as the analyzed build compiles them: a region in the compiled branch of a conditional
            // directive is compared with the other regions, and one in an excluded branch is not active, so two branches
            // are never compared with each other (RH7311-001, SHARED-DIAG-008)
            if (regionTrivia.GetStructure() is not RegionDirectiveTriviaSyntax { IsActive: true } regionDirective)
            {
                continue;
            }

            var description = RegionDirectiveUtilities.GetRegionDescription(regionDirective);

            if (string.IsNullOrEmpty(description) == false)
            {
                describedRegions.Add((regionDirective, description));
            }
        }

        foreach (var sameNameRegions in describedRegions.GroupBy(region => region.Description, StringComparer.OrdinalIgnoreCase)
                                                        .Where(group => group.Skip(1).Any()))
        {
            ReportRepeatedDescriptions(context, sameNameRegions);
        }
    }

    /// <summary>
    /// Reports every region that repeats the description of an earlier one. Two prescribed names that differ in casing do
    /// not repeat each other (RH7311-004)
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="regions">Regions of the type whose descriptions are equal when casing is ignored, in document order</param>
    private void ReportRepeatedDescriptions(SyntaxNodeAnalysisContext context,
                                            IEnumerable<(RegionDirectiveTriviaSyntax Directive, string Description)> regions)
    {
        var seenDescriptions = new HashSet<string>(StringComparer.Ordinal);
        var hasSeenUnprescribedName = false;

        foreach (var (directive, description) in regions)
        {
            var isPrescribed = PrescribedRegionNameUtilities.IsPrescribedInAnyBranch(directive,
                                                                                     description,
                                                                                     context.SemanticModel,
                                                                                     context.CancellationToken);
            var isFirstRegion = seenDescriptions.Count == 0;
            var isExactRepeat = seenDescriptions.Add(description) == false;

            if (isExactRepeat
                || hasSeenUnprescribedName
                || (isFirstRegion == false && isPrescribed == false))
            {
                context.ReportDiagnostic(CreateDiagnostic(directive.GetLocation(), description));
            }

            hasSeenUnprescribedName |= isPrescribed == false;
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
                                         SyntaxKind.UnionDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
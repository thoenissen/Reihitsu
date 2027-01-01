using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2112: Types with extension blocks should only expose extensions
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2112";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a member of a class with an extension block offers something other than an extension to code
    /// outside the class
    /// </summary>
    /// <param name="member">Member declared directly in the class</param>
    /// <returns><see langword="true"/> if the member is reported</returns>
    private static bool IsExposedNonExtension(ISymbol member)
    {
        // The compiler adds a method of its own to the class for each member of an extension block
        if (member.IsImplicitlyDeclared
            || member.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Internal or Accessibility.ProtectedOrInternal))
        {
            return false;
        }

        return member switch
               {
                   IFieldSymbol or IPropertySymbol or IEventSymbol => true,
                   IMethodSymbol method => method.MethodKind == MethodKind.Ordinary && method.IsExtensionMethod == false,
                   INamedTypeSymbol type => type.TypeKind == TypeKind.Class && type.IsStatic,
                   _ => false
               };
    }

    /// <summary>
    /// Gets the declarations that carry a diagnostic of a member: the part SHARED-DIAG-012 selects of a partial member,
    /// every part of a nested type, and the one declaration of every other member
    /// </summary>
    /// <param name="member">Reported member</param>
    /// <param name="context">Context</param>
    /// <returns>The declarations</returns>
    private static IEnumerable<MemberDeclarationSyntax> GetReportedDeclarations(ISymbol member, SymbolAnalysisContext context)
    {
        if (PartialMemberUtilities.TryGetParts(member, context.CancellationToken, out var definingPart, out var implementingPart))
        {
            // The compiler requires the same accessibility on both parts, so each part qualifies on its own
            var reportedPart = PartialMemberUtilities.SelectReportedPart(definingPart,
                                                                         implementingPart,
                                                                         static _ => true,
                                                                         context.Compilation,
                                                                         context.CancellationToken);

            if (reportedPart != null)
            {
                yield return reportedPart;
            }

            yield break;
        }

        foreach (var reference in member.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax(context.CancellationToken).FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } declaration)
            {
                yield return declaration;
            }
        }
    }

    /// <summary>
    /// Analyzing all <see cref="SymbolKind.NamedType"/> symbols. The symbol holds the members of every part of the class,
    /// so an extension block in any part counts for all of them (SHARED-DIAG-004)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnNamedType(SymbolAnalysisContext context)
    {
        if (context.Symbol is not INamedTypeSymbol { TypeKind: TypeKind.Class } typeSymbol
            || typeSymbol.GetTypeMembers().Any(static type => type.IsExtension) == false)
        {
            return;
        }

        // A declaration with several names declares one symbol per name and is reported once
        var reportedDeclarations = new HashSet<MemberDeclarationSyntax>();

        foreach (var member in typeSymbol.GetMembers().Where(IsExposedNonExtension))
        {
            foreach (var declaration in GetReportedDeclarations(member, context).Where(reportedDeclarations.Add))
            {
                context.ReportDiagnostic(CreateDiagnostic(OrderingDeclarationUtilities.GetDiagnosticLocation(declaration)));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSymbolAction(OnNamedType, SymbolKind.NamedType);
    }

    #endregion // DiagnosticAnalyzer
}
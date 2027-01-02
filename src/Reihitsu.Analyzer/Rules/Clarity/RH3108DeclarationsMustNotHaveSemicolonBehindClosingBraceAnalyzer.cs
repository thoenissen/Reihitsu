using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// RH3108: Declarations must not have a semicolon behind their closing brace
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH3108";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Clarity)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Analyzes a declaration with braces: reports the semicolon behind its closing brace, unless the formatter keeps that
    /// semicolon because another build configuration can read it differently (RH3108-003)
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        var semicolon = context.Node switch
                        {
                            BaseTypeDeclarationSyntax declaration => declaration.SemicolonToken,
                            NamespaceDeclarationSyntax declaration => declaration.SemicolonToken,
                            _ => default
                        };

        if (EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(semicolon)
            && EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace(semicolon) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(semicolon.GetLocation()));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnDeclaration,
                                         SyntaxKind.ClassDeclaration,
                                         SyntaxKind.StructDeclaration,
                                         SyntaxKind.InterfaceDeclaration,
                                         SyntaxKind.RecordDeclaration,
                                         SyntaxKind.RecordStructDeclaration,
                                         SyntaxKind.UnionDeclaration,
                                         SyntaxKind.EnumDeclaration,
                                         SyntaxKind.ExtensionBlockDeclaration,
                                         SyntaxKind.NamespaceDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5050: Extern alias directives should be followed by a blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer : HeaderElementBlankLineAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5050";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer()
        : base(DiagnosticId, SyntaxKind.CompilationUnit, SyntaxKind.NamespaceDeclaration, SyntaxKind.FileScopedNamespaceDeclaration)
    {
    }

    #endregion // Constructor

    #region HeaderElementBlankLineAnalyzerBase

    /// <inheritdoc/>
    private protected sealed override SyntaxToken? GetLastTokenOfElement(SyntaxNode scope)
    {
        return scope switch
               {
                   CompilationUnitSyntax compilationUnit => compilationUnit.Externs.LastOrDefault()?.SemicolonToken,
                   BaseNamespaceDeclarationSyntax namespaceDeclaration => namespaceDeclaration.Externs.LastOrDefault()?.SemicolonToken,
                   _ => null,
               };
    }

    #endregion // HeaderElementBlankLineAnalyzerBase
}
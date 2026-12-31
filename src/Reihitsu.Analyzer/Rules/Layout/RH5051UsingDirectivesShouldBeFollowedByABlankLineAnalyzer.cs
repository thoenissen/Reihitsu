using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5051: Using directives should be followed by a blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer : HeaderElementBlankLineAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5051";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer()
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
                   CompilationUnitSyntax compilationUnit => compilationUnit.Usings.LastOrDefault()?.SemicolonToken,
                   BaseNamespaceDeclarationSyntax namespaceDeclaration => namespaceDeclaration.Usings.LastOrDefault()?.SemicolonToken,
                   _ => null,
               };
    }

    #endregion // HeaderElementBlankLineAnalyzerBase
}
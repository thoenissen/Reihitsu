using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5053: File-scoped namespace declarations should be followed by a blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer : HeaderElementBlankLineAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5053";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer()
        : base(DiagnosticId, SyntaxKind.FileScopedNamespaceDeclaration)
    {
    }

    #endregion // Constructor

    #region HeaderElementBlankLineAnalyzerBase

    /// <inheritdoc/>
    private protected sealed override SyntaxToken? GetLastTokenOfElement(SyntaxNode scope)
    {
        return (scope as FileScopedNamespaceDeclarationSyntax)?.SemicolonToken;
    }

    #endregion // HeaderElementBlankLineAnalyzerBase
}
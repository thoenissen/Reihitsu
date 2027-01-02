using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5052: Assembly and module attributes should be followed by a blank line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer : HeaderElementBlankLineAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5052";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer()
        : base(DiagnosticId, SyntaxKind.CompilationUnit)
    {
    }

    #endregion // Constructor

    #region HeaderElementBlankLineAnalyzerBase

    /// <inheritdoc/>
    private protected sealed override SyntaxToken? GetLastTokenOfElement(SyntaxNode scope)
    {
        return (scope as CompilationUnitSyntax)?.AttributeLists.LastOrDefault()?.CloseBracketToken;
    }

    #endregion // HeaderElementBlankLineAnalyzerBase
}
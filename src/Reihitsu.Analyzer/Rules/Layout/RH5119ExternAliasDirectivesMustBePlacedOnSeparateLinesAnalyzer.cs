using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5119: Extern alias directives must be placed on separate lines
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5119";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a parsed directive holds the <c>alias</c> keyword. Inside a namespace, the parser also makes an
    /// extern alias directive of an <c>extern</c> without that keyword, such as the modifier of a declaration; such an
    /// <c>extern</c> is not an extern alias directive (RH5119-005)
    /// </summary>
    /// <param name="directive">Directive to inspect</param>
    /// <returns><see langword="true"/> if the <c>alias</c> keyword is present; otherwise, <see langword="false"/></returns>
    internal static bool HasAliasKeyword(ExternAliasDirectiveSyntax directive)
    {
        return directive.AliasKeyword.IsMissing == false;
    }

    /// <summary>
    /// Determines whether an extern alias directive starts on the line on which the extern alias directive or the head of the
    /// file-scoped namespace in front of it ends. The line of the token in front of the directive is compared with the line
    /// of the directive's first token, so a line break inside a block comment between the two separates them just like an
    /// ordinary line break. An <c>extern</c> without the <c>alias</c> keyword counts neither as the directive nor as the
    /// element in front of it. The token in front is never the end of a using directive: the parser keeps no extern alias
    /// directive behind one
    /// </summary>
    /// <param name="directive">Extern alias directive to inspect</param>
    /// <param name="previousToken">Token in front of the directive</param>
    /// <returns><see langword="true"/> if the directive shares that line; otherwise, <see langword="false"/></returns>
    internal static bool StartsOnLineOfPreviousElement(ExternAliasDirectiveSyntax directive, out SyntaxToken previousToken)
    {
        previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(directive.ExternKeyword);

        return HasAliasKeyword(directive)
               && SyntaxTokenPositionUtilities.EndsHeaderElement(previousToken)
               && (previousToken.Parent is not ExternAliasDirectiveSyntax previousDirective || HasAliasKeyword(previousDirective))
               && SyntaxTokenPositionUtilities.GetLine(previousToken) == SyntaxTokenPositionUtilities.GetLine(directive.ExternKeyword);
    }

    /// <summary>
    /// Reports every extern alias directive that starts on the line of the header element in front of it
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="externAliasDirectives">Extern alias directives of one scope</param>
    private void AnalyzeExternAliasDirectives(SyntaxNodeAnalysisContext context, SyntaxList<ExternAliasDirectiveSyntax> externAliasDirectives)
    {
        foreach (var externAliasDirective in externAliasDirectives)
        {
            if (StartsOnLineOfPreviousElement(externAliasDirective, out _))
            {
                context.ReportDiagnostic(CreateDiagnostic(externAliasDirective.GetLocation()));
            }
        }
    }

    /// <summary>
    /// Analyzes the extern alias directives of a compilation unit
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationUnit(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is CompilationUnitSyntax compilationUnit)
        {
            AnalyzeExternAliasDirectives(context, compilationUnit.Externs);
        }
    }

    /// <summary>
    /// Analyzes the extern alias directives of a block-scoped or file-scoped namespace
    /// </summary>
    /// <param name="context">Context</param>
    private void OnNamespaceDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is BaseNamespaceDeclarationSyntax namespaceDeclaration)
        {
            AnalyzeExternAliasDirectives(context, namespaceDeclaration.Externs);
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnCompilationUnit, SyntaxKind.CompilationUnit);
        context.RegisterSyntaxNodeAction(OnNamespaceDeclaration, SyntaxKind.NamespaceDeclaration, SyntaxKind.FileScopedNamespaceDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
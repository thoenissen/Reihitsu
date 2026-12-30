using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5114: Using directives must be placed on separate lines
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5114";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a using directive starts on the line on which the using directive, the extern alias directive, or
    /// the head of the file-scoped namespace in front of it ends. The line of the token in front of the directive is
    /// compared with the line of the directive's first token, so a line break inside a comment between the two — a
    /// single-line documentation comment or a block comment that spans lines — separates them just like an ordinary line
    /// break. A using directive in front whose semicolon is missing ends with its last written token
    /// </summary>
    /// <param name="directive">Using directive to inspect</param>
    /// <param name="previousToken">Token in front of the directive</param>
    /// <returns><see langword="true"/> if the directive shares that line; otherwise, <see langword="false"/></returns>
    internal static bool StartsOnLineOfPreviousElement(UsingDirectiveSyntax directive, out SyntaxToken previousToken)
    {
        var firstToken = directive.GetFirstToken();

        previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(firstToken);

        return (SyntaxTokenPositionUtilities.EndsHeaderElement(previousToken)
                || previousToken.Parent?.FirstAncestorOrSelf<UsingDirectiveSyntax>() != null)
               && SyntaxTokenPositionUtilities.GetLine(previousToken) == SyntaxTokenPositionUtilities.GetLine(firstToken);
    }

    /// <summary>
    /// Reports every using directive that starts on the line of the header element in front of it
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="usingDirectives">Using directives of one scope</param>
    private void AnalyzeUsingDirectives(SyntaxNodeAnalysisContext context, SyntaxList<UsingDirectiveSyntax> usingDirectives)
    {
        foreach (var usingDirective in usingDirectives)
        {
            if (StartsOnLineOfPreviousElement(usingDirective, out _))
            {
                context.ReportDiagnostic(CreateDiagnostic(usingDirective.GetLocation()));
            }
        }
    }

    /// <summary>
    /// Analyzes the using directives of a compilation unit
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationUnit(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is CompilationUnitSyntax compilationUnit)
        {
            AnalyzeUsingDirectives(context, compilationUnit.Usings);
        }
    }

    /// <summary>
    /// Analyzes the using directives of a block-scoped or file-scoped namespace
    /// </summary>
    /// <param name="context">Context</param>
    private void OnNamespaceDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is BaseNamespaceDeclarationSyntax namespaceDeclaration)
        {
            AnalyzeUsingDirectives(context, namespaceDeclaration.Usings);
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
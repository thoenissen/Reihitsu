using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5404: Element must not be on a single line
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5404ElementMustNotBeOnSingleLineAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5404";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5404ElementMustNotBeOnSingleLineAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a brace body shares a brace's line with its code: either both braces are on one line, or the
    /// first token behind the opening brace starts on the opening brace's line, or the last token in front of the closing
    /// brace ends on the closing brace's line. Comments and directives are trivia and are not such tokens.
    /// </summary>
    /// <param name="declaration">Declaration with a brace body</param>
    /// <returns><see langword="true"/> if a brace shares its line with the body's code or the other brace; otherwise, <see langword="false"/></returns>
    private static bool IsBraceSharingItsLine(BaseTypeDeclarationSyntax declaration)
    {
        var openBraceLine = declaration.OpenBraceToken.GetLocation().GetLineSpan().StartLinePosition.Line;
        var closeBraceLine = declaration.CloseBraceToken.GetLocation().GetLineSpan().EndLinePosition.Line;

        if (openBraceLine == closeBraceLine)
        {
            return true;
        }

        var firstToken = declaration.OpenBraceToken.GetNextToken();

        // An empty body whose braces are on different lines has no code that could share a brace's line.
        if (firstToken == declaration.CloseBraceToken)
        {
            return false;
        }

        var lastToken = declaration.CloseBraceToken.GetPreviousToken();

        return firstToken.GetLocation().GetLineSpan().StartLinePosition.Line == openBraceLine
               || lastToken.GetLocation().GetLineSpan().EndLinePosition.Line == closeBraceLine;
    }

    /// <summary>
    /// Analyzes a type declaration or an extension block
    /// </summary>
    /// <param name="context">Context</param>
    private void OnDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not BaseTypeDeclarationSyntax declaration)
        {
            return;
        }

        // A declaration without a brace body ('class C;') has no opening brace token. A semicolon behind the closing
        // brace is the declaration's semicolon token too, but it leaves the brace body in place, so it is not checked here.
        if (declaration.OpenBraceToken.IsKind(SyntaxKind.OpenBraceToken) == false
            || declaration.OpenBraceToken.IsMissing
            || declaration.CloseBraceToken.IsMissing)
        {
            return;
        }

        if (IsBraceSharingItsLine(declaration))
        {
            // An extension block has no name, so its diagnostic is located on its 'extension' keyword.
            var location = declaration is ExtensionBlockDeclarationSyntax extensionBlock
                               ? extensionBlock.Keyword.GetLocation()
                               : declaration.Identifier.GetLocation();

            context.ReportDiagnostic(CreateDiagnostic(location));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        // The previous syntax-tree action matched the abstract BaseTypeDeclarationSyntax, so every concrete kind
        // has to be listed here to keep the same coverage. Each registered kind has a test that fails if it is
        // dropped, and RH5404's test class carries a canary over the declaration types themselves.
        context.RegisterSyntaxNodeAction(OnDeclaration,
                                         SyntaxKind.ClassDeclaration,
                                         SyntaxKind.StructDeclaration,
                                         SyntaxKind.InterfaceDeclaration,
                                         SyntaxKind.RecordDeclaration,
                                         SyntaxKind.RecordStructDeclaration,
                                         SyntaxKind.UnionDeclaration,
                                         SyntaxKind.EnumDeclaration,
                                         SyntaxKind.ExtensionBlockDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}
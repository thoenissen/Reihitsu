using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base class for code-fix providers that convert empty type declarations to semicolon declarations
/// </summary>
public abstract class EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Properties

    /// <summary>
    /// Diagnostic ID handled by this provider
    /// </summary>
    protected abstract string DiagnosticId { get; }

    /// <summary>
    /// Analyzer that reports the diagnostics the code fix corrects
    /// </summary>
    protected abstract DiagnosticAnalyzer Analyzer { get; }

    /// <summary>
    /// Title shown for the registered code action
    /// </summary>
    protected abstract string CodeFixTitle { get; }

    /// <summary>
    /// Expected declaration kind
    /// </summary>
    protected abstract SyntaxKind DeclarationKind { get; }

    /// <summary>
    /// Minimum required language version
    /// </summary>
    protected abstract LanguageVersion MinimumLanguageVersion { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Applies the code fix. A type declaration that shares its line with another member is first separated from it, so that
    /// both stand on lines of their own (SHARED-FIX-007); then the declaration is formatted through the formatter
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document, TypeDeclarationSyntax typeDeclaration, CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document, typeDeclaration, cancellationToken);
    }

    /// <summary>
    /// Tries to resolve the diagnostic target type declaration
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="typeDeclaration">Resolved type declaration</param>
    /// <returns><see langword="true"/> if the type declaration was found; otherwise, <see langword="false"/></returns>
    private static bool TryGetTypeDeclaration(SyntaxNode root, Diagnostic diagnostic, SyntaxKind declarationKind, out TypeDeclarationSyntax typeDeclaration)
    {
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;
        typeDeclaration = diagnosticNode?.AncestorsAndSelf()
                                        .OfType<TypeDeclarationSyntax>()
                                        .FirstOrDefault(candidate => candidate.IsKind(declarationKind));

        return typeDeclaration != null;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Two members on one line are separated by the fixes of both, so the fixes run one after another (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(Analyzer);
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            if (TryGetTypeDeclaration(root, diagnostic, DeclarationKind, out var typeDeclaration)
                && EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(typeDeclaration, DeclarationKind, MinimumLanguageVersion)
                && ReihitsuFormatter.FindUnsupportedSyntax(typeDeclaration) == null)
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixTitle,
                                                          token => ApplyCodeFixAsync(context.Document, typeDeclaration, token),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
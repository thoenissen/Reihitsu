using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Organization;

/// <summary>
/// Code fix provider for <see cref="RH7104PartialElementsMustDeclareAccessModifierAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider))]
public class RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the accessibility keywords are inserted in front of the modifiers, and the rest of the type
    /// stays as written (SHARED-FIX-006)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          TypeDeclarationSyntax typeDeclaration,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        if (root == null
            || semanticModel == null)
        {
            return document;
        }

        return document.WithSyntaxRoot(root.ReplaceNode(typeDeclaration,
                                                        CreateUpdatedTypeDeclaration(typeDeclaration, semanticModel, cancellationToken)));
    }

    /// <summary>
    /// Creates the type declaration the fix writes: the type with its accessibility keywords in front of its modifiers, which
    /// take over the leading trivia of the first modifier
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated type declaration</returns>
    private static TypeDeclarationSyntax CreateUpdatedTypeDeclaration(TypeDeclarationSyntax typeDeclaration,
                                                                      SemanticModel semanticModel,
                                                                      CancellationToken cancellationToken)
    {
        var declaredSymbol = semanticModel.GetDeclaredSymbol(typeDeclaration, cancellationToken);
        var accessibilityTokens = GetAccessibilityTokens(typeDeclaration,
                                                         declaredSymbol?.DeclaredAccessibility ?? Accessibility.NotApplicable,
                                                         typeDeclaration.Modifiers[0].LeadingTrivia);
        var updatedModifiers = SyntaxFactory.TokenList(accessibilityTokens.Concat(typeDeclaration.Modifiers.Select((modifier,
                                                                                                                    modifierIndex) => modifierIndex == 0
                                                                                                                                          ? modifier.WithLeadingTrivia()
                                                                                                                                          : modifier)));

        return typeDeclaration.WithModifiers(updatedModifiers);
    }

    /// <summary>
    /// Creates the accessibility tokens of the type's declared accessibility; when the symbol gives none, the language
    /// default of the type's container (<see cref="DeclarationModifierUtilities.GetDefaultAccessibility"/>) is written
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="accessibility">Declared accessibility of the type</param>
    /// <param name="leadingTrivia">Leading trivia for the first token</param>
    /// <returns>The accessibility tokens</returns>
    private static IReadOnlyList<SyntaxToken> GetAccessibilityTokens(TypeDeclarationSyntax typeDeclaration,
                                                                     Accessibility accessibility,
                                                                     SyntaxTriviaList leadingTrivia)
    {
        var accessibilityModifiers = DeclarationModifierUtilities.GetAccessibilityModifierKinds(accessibility);

        if (accessibilityModifiers.Count == 0)
        {
            accessibilityModifiers = DeclarationModifierUtilities.GetAccessibilityModifierKinds(DeclarationModifierUtilities.GetDefaultAccessibility(typeDeclaration));
        }

        return CreateAccessibilityTokens(leadingTrivia, [.. accessibilityModifiers]);
    }

    /// <summary>
    /// Creates accessibility tokens with a trailing space
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia for the first token</param>
    /// <param name="syntaxKinds">Accessibility token kinds</param>
    /// <returns>The created tokens</returns>
    private static IReadOnlyList<SyntaxToken> CreateAccessibilityTokens(SyntaxTriviaList leadingTrivia, params SyntaxKind[] syntaxKinds)
    {
        var tokens = new List<SyntaxToken>(syntaxKinds.Length);

        for (var tokenIndex = 0; tokenIndex < syntaxKinds.Length; tokenIndex++)
        {
            tokens.Add(SyntaxFactory.Token(tokenIndex == 0 ? leadingTrivia : default, syntaxKinds[tokenIndex], [SyntaxFactory.Space]));
        }

        return tokens;
    }

    /// <summary>
    /// Tries to find the type declaration
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if the declaration was found</returns>
    private static bool TryGetTypeDeclaration(SyntaxNode root, Diagnostic diagnostic, out TypeDeclarationSyntax typeDeclaration)
    {
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

        typeDeclaration = diagnosticNode?.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault();

        return typeDeclaration != null;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7104PartialElementsMustDeclareAccessModifierAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                if (TryGetTypeDeclaration(root, diagnostic, out var typeDeclaration))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7104Title,
                                                              token => ApplyCodeFixAsync(context.Document, typeDeclaration, token),
                                                              nameof(RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
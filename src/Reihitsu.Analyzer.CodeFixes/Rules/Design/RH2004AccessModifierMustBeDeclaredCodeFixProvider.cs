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
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Design;

/// <summary>
/// Code fix provider for <see cref="RH2004AccessModifierMustBeDeclaredAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH2004AccessModifierMustBeDeclaredCodeFixProvider))]
public class RH2004AccessModifierMustBeDeclaredCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="memberDeclaration">Declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, MemberDeclarationSyntax memberDeclaration, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var updatedDeclaration = CreateUpdatedDeclaration(memberDeclaration);
        var updatedRoot = root.ReplaceNode(memberDeclaration, updatedDeclaration);

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Creates the declaration with the missing accessibility modifier added: <see langword="public"/> for an operator or
    /// conversion operator, the only accessibility the language allows on one, wherever it is declared; otherwise the
    /// default accessibility of the declaration's container
    /// </summary>
    /// <param name="memberDeclaration">Declaration</param>
    /// <returns>The updated declaration</returns>
    private static MemberDeclarationSyntax CreateUpdatedDeclaration(MemberDeclarationSyntax memberDeclaration)
    {
        var modifier = memberDeclaration is OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax
                           ? SyntaxKind.PublicKeyword
                           : memberDeclaration.Parent switch
                             {
                                 CompilationUnitSyntax or BaseNamespaceDeclarationSyntax => SyntaxKind.InternalKeyword,
                                 InterfaceDeclarationSyntax => SyntaxKind.PublicKeyword,
                                 _ => SyntaxKind.PrivateKeyword
                             };

        return DeclarationModifierUtilities.AddAccessibilityModifier(memberDeclaration, modifier);
    }

    /// <summary>
    /// Try to find the affected declaration
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="memberDeclaration">Declaration</param>
    /// <returns><see langword="true"/> if the declaration was found</returns>
    private static bool TryGetMemberDeclaration(SyntaxNode root, Diagnostic diagnostic, out MemberDeclarationSyntax memberDeclaration)
    {
        memberDeclaration = root.FindToken(diagnostic.Location.SourceSpan.Start)
                                .Parent
                                ?.AncestorsAndSelf()
                                .OfType<MemberDeclarationSyntax>()
                                .FirstOrDefault(obj => obj is BaseTypeDeclarationSyntax
                                                           or DelegateDeclarationSyntax
                                                           or MethodDeclarationSyntax
                                                           or PropertyDeclarationSyntax
                                                           or FieldDeclarationSyntax
                                                           or EventDeclarationSyntax
                                                           or EventFieldDeclarationSyntax
                                                           or ConstructorDeclarationSyntax
                                                           or IndexerDeclarationSyntax
                                                           or OperatorDeclarationSyntax
                                                           or ConversionOperatorDeclarationSyntax);

        return memberDeclaration != null;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH2004AccessModifierMustBeDeclaredAnalyzer.DiagnosticId];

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
                // A partial member is judged as one declaration, and adding the modifier to one part would leave the
                // parts disagreeing, so no fix is offered for it (SHARED-DIAG-004)
                if (TryGetMemberDeclaration(root, diagnostic, out var memberDeclaration)
                    && memberDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword) == false)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH2004Title,
                                                              token => ApplyCodeFixAsync(context.Document, memberDeclaration, token),
                                                              nameof(RH2004AccessModifierMustBeDeclaredCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
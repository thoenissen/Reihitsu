using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5404ElementMustNotBeOnSingleLineCodeFixProvider))]
public class RH5404ElementMustNotBeOnSingleLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. A declaration that shares its line with another member is first separated from it, so that both
    /// stand on lines of their own (SHARED-FIX-007); then the formatter formats the declaration
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="declaration">Reported type declaration, on a single line or spanning several lines</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document, BaseTypeDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document,
                                                                          declaration,
                                                                          static (separatedDocument,
                                                                                  separatedDeclaration,
                                                                                  token) => ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(separatedDocument,
                                                                                                                                                  separatedDeclaration,
                                                                                                                                                  GetParts,
                                                                                                                                                  keepsLinesAboveParts: true,
                                                                                                                                                  token),
                                                                          cancellationToken);
    }

    /// <summary>
    /// Gets the parts of the declaration (RH5404-003, SHARED-FIX-013): the members of its body — of an enum, its enum
    /// members — and its header, the code in front of its opening brace
    /// </summary>
    /// <param name="declaration">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode declaration)
    {
        var typeDeclaration = (BaseTypeDeclarationSyntax)declaration;
        var members = typeDeclaration switch
                      {
                          TypeDeclarationSyntax { Members: var typeMembers } => typeMembers.Select(static member => member.Span),
                          EnumDeclarationSyntax { Members: var enumMembers } => enumMembers.Select(static member => member.Span),
                          _ => []
                      };

        return ConstructPartsCodeFixUtilities.GetTokenRunPart(declaration, default, typeDeclaration.OpenBraceToken)
                                             .Concat(members);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5404ElementMustNotBeOnSingleLineAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                // No fix is offered for a declaration with a comment, a directive, or disabled text between its closing brace
                // and its own semicolon: once formatting removes the semicolon, that trivia lies behind the declaration, outside
                // the code the fix formats (RH5404-004).
                if (root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<BaseTypeDeclarationSyntax>() is { } declaration
                    && EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon(declaration) == false
                    && ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root,
                                                                                    text,
                                                                                    declaration,
                                                                                    GetParts,
                                                                                    keepsLinesAboveParts: true) == false
                    && ReihitsuFormatter.FindUnsupportedSyntax(declaration) == null)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5404Title,
                                                              token => ApplyCodeFixAsync(context.Document, declaration, token),
                                                              nameof(RH5404ElementMustNotBeOnSingleLineCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
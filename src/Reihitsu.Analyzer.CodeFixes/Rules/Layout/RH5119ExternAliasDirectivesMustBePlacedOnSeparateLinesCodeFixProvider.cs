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
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider))]
public class RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. Only the gap between the directive and the extern alias directive or file-scoped namespace head
    /// in front of it is rewritten: it is replaced by a line break and the indentation of the line on which the first extern
    /// alias directive of the scope starts (SHARED-USING-010). No blank line is inserted
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="previousToken">Token that ends the element whose line the moved directive shares</param>
    /// <param name="directive">Extern alias directive to move</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SyntaxToken previousToken,
                                                          ExternAliasDirectiveSyntax directive,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var indentation = UsingDirectiveOrderingUtilities.GetLineIndentation(GetFirstDirective(directive));
        var replacementText = $"{LineEndingUtilities.DetectEndOfLine(root)}{indentation}";
        var replacementSpan = TextSpan.FromBounds(previousToken.Span.End, directive.Span.Start);

        return document.WithText(sourceText.Replace(replacementSpan, replacementText));
    }

    /// <summary>
    /// Gets the first extern alias directive of the scope that holds the given directive. An <c>extern</c> without the
    /// <c>alias</c> keyword is not one (RH5119-005)
    /// </summary>
    /// <param name="directive">Reported extern alias directive</param>
    /// <returns>The first extern alias directive of the scope</returns>
    private static ExternAliasDirectiveSyntax GetFirstDirective(ExternAliasDirectiveSyntax directive)
    {
        var directives = directive.Parent switch
                         {
                             CompilationUnitSyntax compilationUnit => compilationUnit.Externs,
                             BaseNamespaceDeclarationSyntax namespaceDeclaration => namespaceDeclaration.Externs,
                             _ => [directive]
                         };

        return directives.First(RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.HasAliasKeyword);
    }

    /// <summary>
    /// Tries to get the token in front of the given directive when the gap between them can be rewritten. The fix is
    /// withheld when the directive no longer shares the line of the element in front of it or when the gap holds anything
    /// but whitespace, such as text the parser skipped because of a syntax error
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="directive">Reported extern alias directive</param>
    /// <param name="previousToken">Token in front of the directive</param>
    /// <returns><see langword="true"/> if the gap can be rewritten; otherwise, <see langword="false"/></returns>
    private static bool TryGetEditablePreviousToken(SourceText sourceText, ExternAliasDirectiveSyntax directive, out SyntaxToken previousToken)
    {
        return RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.StartsOnLineOfPreviousElement(directive, out previousToken)
               && FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(previousToken.Span.End, directive.Span.Start));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId];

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

        if (root == null)
        {
            return;
        }

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            var directive = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<ExternAliasDirectiveSyntax>();

            if (directive == null
                || TryGetEditablePreviousToken(sourceText, directive, out var previousToken) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5119Title,
                                                      token => ApplyCodeFixAsync(context.Document, previousToken, directive, token),
                                                      nameof(RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
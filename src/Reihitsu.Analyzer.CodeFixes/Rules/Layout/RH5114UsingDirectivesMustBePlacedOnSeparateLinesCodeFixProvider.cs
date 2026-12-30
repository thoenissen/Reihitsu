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
/// Code fix provider for <see cref="RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider))]
public class RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. Only the gap between the directive and the using directive, extern alias directive, or
    /// file-scoped namespace head in front of it is rewritten: it is replaced by a line break and the scope's indentation.
    /// The gap holds nothing but whitespace, because RH5104 reports every comment in it, and such a comment withholds the fix
    /// (SHARED-FIX-017). The directives are neither reordered nor separated by a blank line
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="previousToken">Token that ends the element whose line the moved directive shares</param>
    /// <param name="directive">Using directive to move</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SyntaxToken previousToken,
                                                          UsingDirectiveSyntax directive,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var indentation = UsingDirectiveOrderingUtilities.GetLineIndentation(UsingDirectiveOrderingUtilities.GetUsings(directive.Parent)[0]);
        var replacementText = $"{LineEndingUtilities.DetectEndOfLine(root)}{indentation}";
        var replacementSpan = TextSpan.FromBounds(previousToken.Span.End, directive.Span.Start);

        return document.WithText(sourceText.Replace(replacementSpan, replacementText));
    }

    /// <summary>
    /// Tries to get the token in front of the given directive when the gap between them can be rewritten. The fix is
    /// withheld when the directive no longer shares the line of the element in front of it or when a syntax error touches the
    /// gap
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="directive">Reported using directive</param>
    /// <param name="previousToken">Token in front of the directive</param>
    /// <returns><see langword="true"/> if the gap can be rewritten; otherwise, <see langword="false"/></returns>
    private static bool TryGetEditablePreviousToken(SyntaxNode root, UsingDirectiveSyntax directive, out SyntaxToken previousToken)
    {
        if (RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.StartsOnLineOfPreviousElement(directive, out previousToken) == false)
        {
            return false;
        }

        var gap = TextSpan.FromBounds(previousToken.Span.End, directive.Span.Start);

        return root.SyntaxTree.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error
                                                                  && diagnostic.Location.SourceSpan.IntersectsWith(gap)) == false;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId];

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

        foreach (var diagnostic in context.Diagnostics)
        {
            var directive = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<UsingDirectiveSyntax>();

            if (directive == null
                || TryGetEditablePreviousToken(root, directive, out var previousToken) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5114Title,
                                                      token => ApplyCodeFixAsync(context.Document, previousToken, directive, token),
                                                      nameof(RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
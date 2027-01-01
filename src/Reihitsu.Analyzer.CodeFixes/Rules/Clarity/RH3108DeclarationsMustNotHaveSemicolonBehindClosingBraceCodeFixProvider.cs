using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider))]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Gets the text that goes with the semicolon, which is whitespace and line breaks besides the semicolon itself
    /// (RH3108-005, RH3108-006): a semicolon on the closing brace's line goes with the whitespace in front of it, one alone on
    /// its line goes with everything from the closing brace to the end of its line, and one that starts its line in front of
    /// other text goes with the whitespace behind it
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="closeBraceEnd">End of the closing brace, with nothing but whitespace and line breaks up to the semicolon</param>
    /// <param name="semicolonSpan">Span of the semicolon</param>
    /// <returns>The span to remove</returns>
    private static TextSpan GetRemovalSpan(SourceText sourceText, int closeBraceEnd, TextSpan semicolonSpan)
    {
        var line = sourceText.Lines.GetLineFromPosition(semicolonSpan.Start);

        if (line.Start <= closeBraceEnd)
        {
            return TextSpan.FromBounds(closeBraceEnd, semicolonSpan.End);
        }

        var whitespaceEnd = semicolonSpan.End;

        while (whitespaceEnd < line.End
               && char.IsWhiteSpace(sourceText[whitespaceEnd]))
        {
            whitespaceEnd++;
        }

        return TextSpan.FromBounds(whitespaceEnd == line.End
                                       ? closeBraceEnd
                                       : semicolonSpan.Start,
                                   whitespaceEnd);
    }

    /// <summary>
    /// Applies the code fix by removing the semicolon with the whitespace and line breaks that go with it
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="closeBraceEnd">End of the closing brace in front of the semicolon</param>
    /// <param name="semicolonSpan">Span of the semicolon</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          int closeBraceEnd,
                                                          TextSpan semicolonSpan,
                                                          CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        return document.WithText(sourceText.Replace(GetRemovalSpan(sourceText, closeBraceEnd, semicolonSpan), string.Empty));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId];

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
            var semicolonSpan = diagnostic.Location.SourceSpan;
            var closeBraceEnd = root.FindToken(semicolonSpan.Start).GetPreviousToken().Span.End;

            // A comment or a directive in front of the semicolon would stand behind the declaration without it (RH3108-007)
            if (FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(closeBraceEnd, semicolonSpan.Start)) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3108Title,
                                                      token => ApplyCodeFixAsync(context.Document, closeBraceEnd, semicolonSpan, token),
                                                      nameof(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
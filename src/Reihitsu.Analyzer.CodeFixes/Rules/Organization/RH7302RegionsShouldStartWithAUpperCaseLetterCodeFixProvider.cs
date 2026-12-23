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
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Organization;

/// <summary>
/// Code fix provider for <see cref="RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider))]
public class RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostic">Diagnostic to fix</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var regionDirective = FindRegionDirective(root, diagnostic);

        if (regionDirective == null
            || TryCapitalizeRegionName(regionDirective, out var updatedRegionDirective, out _, out _) == false)
        {
            return document;
        }

        var replacements = new List<(TextSpan Span, string Text)>
                           {
                               (regionDirective.ParentTrivia.FullSpan, updatedRegionDirective.ToFullString())
                           };
        var endRegionDirective = regionDirective.GetRelatedDirectives()
                                                .OfType<EndRegionDirectiveTriviaSyntax>()
                                                .FirstOrDefault();
        var description = RegionDirectiveUtilities.GetRegionDescription(regionDirective);

        if (endRegionDirective != null
            && description.Length > 0
            && string.Equals(RegionDirectiveUtilities.GetEndRegionDescription(endRegionDirective), description, StringComparison.Ordinal))
        {
            // Only the description is renamed: the keyword, the "//", and the whitespace around the description stay
            var textBehindKeyword = sourceText.ToString(TextSpan.FromBounds(endRegionDirective.EndRegionKeyword.Span.End,
                                                                            endRegionDirective.EndOfDirectiveToken.SpanStart))
                                              .TrimEnd();
            var descriptionStart = endRegionDirective.EndRegionKeyword.Span.End + textBehindKeyword.Length - description.Length;

            replacements.Add((new TextSpan(descriptionStart, description.Length), $"{char.ToUpperInvariant(description[0])}{description.Substring(1)}"));
        }

        var updatedText = sourceText;

        foreach (var replacement in replacements.OrderByDescending(static obj => obj.Span.Start))
        {
            updatedText = updatedText.Replace(replacement.Span, replacement.Text);
        }

        return document.WithText(updatedText);
    }

    /// <summary>
    /// Locates the region directive associated with the diagnostic
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnostic">Diagnostic to fix</param>
    /// <returns>The region directive, or <see langword="null"/> when none was found</returns>
    private static RegionDirectiveTriviaSyntax FindRegionDirective(SyntaxNode root, Diagnostic diagnostic)
    {
        var tokenParent = root.FindToken(diagnostic.Location.SourceSpan.Start, findInsideTrivia: true).Parent;

        return root.FindTrivia(diagnostic.Location.SourceSpan.Start, findInsideTrivia: true).GetStructure() as RegionDirectiveTriviaSyntax
                   ?? tokenParent?.AncestorsAndSelf()
                                 .OfType<RegionDirectiveTriviaSyntax>()
                                 .FirstOrDefault();
    }

    /// <summary>
    /// Capitalizes the region name in the directive
    /// </summary>
    /// <param name="regionDirective">Region directive</param>
    /// <param name="updatedRegionDirective">Updated directive</param>
    /// <param name="originalRegionName">Original region name</param>
    /// <param name="updatedRegionName">Updated region name</param>
    /// <returns><see langword="true"/> if the region name changed</returns>
    private static bool TryCapitalizeRegionName(RegionDirectiveTriviaSyntax regionDirective,
                                                out RegionDirectiveTriviaSyntax updatedRegionDirective,
                                                out string originalRegionName,
                                                out string updatedRegionName)
    {
        var leadingTrivia = regionDirective.EndOfDirectiveToken.LeadingTrivia;

        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            if (leadingTrivia[triviaIndex].IsKind(SyntaxKind.PreprocessingMessageTrivia) == false)
            {
                continue;
            }

            var messageText = leadingTrivia[triviaIndex].ToString();

            if (TryCapitalizeFirstNonWhitespaceLetter(messageText,
                                                      out var updatedMessageText,
                                                      out originalRegionName,
                                                      out updatedRegionName) == false)
            {
                break;
            }

            leadingTrivia = leadingTrivia.Replace(leadingTrivia[triviaIndex], SyntaxFactory.PreprocessingMessage(updatedMessageText));
            updatedRegionDirective = regionDirective.WithEndOfDirectiveToken(regionDirective.EndOfDirectiveToken.WithLeadingTrivia(leadingTrivia));

            return true;
        }

        updatedRegionDirective = regionDirective;
        originalRegionName = string.Empty;
        updatedRegionName = string.Empty;

        return false;
    }

    /// <summary>
    /// Capitalizes the first non-whitespace letter in the text
    /// </summary>
    /// <param name="text">Text to update</param>
    /// <param name="updatedText">Updated text</param>
    /// <param name="originalName">Original name without leading whitespace</param>
    /// <param name="updatedName">Updated name without leading whitespace</param>
    /// <returns><see langword="true"/> if the text changed</returns>
    private static bool TryCapitalizeFirstNonWhitespaceLetter(string text, out string updatedText, out string originalName, out string updatedName)
    {
        for (var charIndex = 0; charIndex < text.Length; charIndex++)
        {
            if (char.IsWhiteSpace(text[charIndex]))
            {
                continue;
            }

            originalName = text.Substring(charIndex);

            if (char.ToUpperInvariant(text[charIndex]) == text[charIndex])
            {
                updatedText = text;
                updatedName = originalName;

                return false;
            }

            updatedText = $"{text.Substring(0, charIndex)}{char.ToUpperInvariant(text[charIndex])}{text.Substring(charIndex + 1)}";
            updatedName = updatedText.Substring(charIndex);

            return true;
        }

        updatedText = text;
        originalName = string.Empty;
        updatedName = string.Empty;

        return false;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.DiagnosticId];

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
            var regionDirective = FindRegionDirective(root, diagnostic);

            // Only offer the action when it actually capitalizes the description, so the diagnostic is always resolved
            // in a single application instead of registering a silent no-op
            if (regionDirective == null
                || TryCapitalizeRegionName(regionDirective, out _, out _, out _) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH7302Title,
                                                      token => ApplyCodeFixAsync(context.Document, diagnostic, token),
                                                      nameof(RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
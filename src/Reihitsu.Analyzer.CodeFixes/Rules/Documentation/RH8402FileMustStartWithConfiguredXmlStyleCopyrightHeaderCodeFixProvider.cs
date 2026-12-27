using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Data;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Documentation;

/// <summary>
/// Code fix provider for <see cref="RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider))]
public class RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="expectedHeader">Header filled in for the document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, string expectedHeader, CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        // The header is written in the line ending the formatter detects for the file, as every other fix writes its line
        // breaks (RH8402-005, SHARED-FIX-008)
        var endOfLine = syntaxTree == null
                            ? Environment.NewLine
                            : LineEndingUtilities.DetectEndOfLine(await syntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false));

        expectedHeader = CopyrightHeaderTemplateResolver.NormalizeLineEndings(expectedHeader, endOfLine);

        var syntaxRoot = syntaxTree == null
                             ? null
                             : DocumentationAnalysisUtilities.GetRootWithParsedDocumentation(syntaxTree, cancellationToken);
        var headerStart = CopyrightHeaderTemplateResolver.GetHeaderStart(sourceText);
        var replaceSpan = GetLeadingHeaderSpan(sourceText, syntaxRoot, headerStart, LineEndingUtilities.EndsWithLineTerminator(expectedHeader));
        var replacementText = EnsureHeaderIsSeparated(expectedHeader, endOfLine, sourceText, replaceSpan);

        return document.WithText(sourceText.WithChanges(new TextChange(replaceSpan, replacementText)));
    }

    /// <summary>
    /// Ensures that a line break separates the header from the text behind it: the header's own, the one the text starts with,
    /// or, when there is neither, one this method adds. Every line terminator C# recognizes is such a line break (RH8402-005,
    /// RH8402-006). In a file that ends on its <c>#!</c> line, a line break is added in front of the header as well (RH8402-008)
    /// </summary>
    /// <param name="header">Header</param>
    /// <param name="endOfLine">The line ending the header is written in</param>
    /// <param name="sourceText">Source text</param>
    /// <param name="replaceSpan">Span the header replaces</param>
    /// <returns>Replacement text</returns>
    private static string EnsureHeaderIsSeparated(string header, string endOfLine, SourceText sourceText, TextSpan replaceSpan)
    {
        if (replaceSpan.Start > 0
            && LineEndingUtilities.IsLineTerminator(sourceText[replaceSpan.Start - 1]) == false)
        {
            header = endOfLine + header;
        }

        if (replaceSpan.End >= sourceText.Length
            || LineEndingUtilities.EndsWithLineTerminator(header)
            || LineEndingUtilities.IsLineTerminator(sourceText[replaceSpan.End]))
        {
            return header;
        }

        return header + endOfLine;
    }

    /// <summary>
    /// Gets the span the header replaces: for a leading run of comments with an old copyright header, the run through
    /// its last comment and the white space behind it on its line, together with the line break that ends that line when
    /// the header ends with a line break of its own; for a file without leading comments, the white space and line breaks
    /// in front of the first token; otherwise the empty span at the header's start. Nothing in front of the header's start,
    /// which is a <c>#!</c> line, is looked at or replaced (RH8402-008)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="syntaxRoot">Syntax root with parsed documentation comments, so a documentation comment ends the run of comments in every documentation mode</param>
    /// <param name="headerStart">Position at which the header stands</param>
    /// <param name="headerEndsWithLineBreak">Whether the header ends with a line break</param>
    /// <returns>Leading header span</returns>
    private static TextSpan GetLeadingHeaderSpan(SourceText sourceText, SyntaxNode syntaxRoot, int headerStart, bool headerEndsWithLineBreak)
    {
        if (syntaxRoot == null)
        {
            return new TextSpan(headerStart, 0);
        }

        var firstToken = syntaxRoot.GetFirstToken(includeZeroWidth: true);

        if (firstToken.RawKind == 0)
        {
            return new TextSpan(headerStart, 0);
        }

        var (endPosition, commentRunEnd, commentRunLineEnd, hasComment, hasCopyrightComment) = ScanLeadingTrivia(firstToken.LeadingTrivia,
                                                                                                                 headerStart);

        // Only replace the leading comment block when it is an existing copyright header. A leading
        // comment that is not a copyright header (for example a file note) must be preserved, so the
        // configured header is inserted before it instead of overwriting it.
        if (hasComment
            && hasCopyrightComment == false)
        {
            return new TextSpan(headerStart, 0);
        }

        // An old header is replaced through its last comment only, so the line break that ends that comment's line and
        // the blank lines behind it stay as the author wrote them. A header that ends with a line break takes the place
        // of that line break, so the file keeps exactly one line break there
        if (hasCopyrightComment)
        {
            endPosition = headerEndsWithLineBreak
                              ? commentRunLineEnd
                              : commentRunEnd;
        }

        return TextSpan.FromBounds(headerStart, Math.Min(endPosition, sourceText.Length));
    }

    /// <summary>
    /// Scans the leading run of white space, line breaks, and ordinary comments between the header's start and the first token
    /// </summary>
    /// <param name="leadingTrivia">Leading trivia of the first token</param>
    /// <param name="headerStart">Position at which the header stands; the trivia in front of it is left out</param>
    /// <returns>
    /// The end of the run; the end of its last comment and of the white space behind it on its line; the end of that
    /// line, its line break included; whether the run holds a comment; and whether one of its comments holds the word
    /// copyright
    /// </returns>
    private static (int EndPosition, int CommentRunEnd, int CommentRunLineEnd, bool HasComment, bool HasCopyrightComment) ScanLeadingTrivia(SyntaxTriviaList leadingTrivia,
                                                                                                                                            int headerStart)
    {
        var endPosition = headerStart;
        var commentRunEnd = headerStart;
        var commentRunLineEnd = headerStart;
        var isBehindLastComment = false;
        var hasComment = false;
        var hasCopyrightComment = false;

        foreach (var trivia in leadingTrivia.Where(trivia => trivia.FullSpan.Start >= headerStart))
        {
            if (trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                || trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                endPosition = trivia.FullSpan.End;

                // The white space behind the run's last comment on its line belongs to the replaced header; the line
                // break that ends that line only belongs to it when the header brings a line break of its own
                if (isBehindLastComment)
                {
                    commentRunLineEnd = trivia.FullSpan.End;
                    isBehindLastComment = trivia.IsKind(SyntaxKind.WhitespaceTrivia);

                    if (isBehindLastComment)
                    {
                        commentRunEnd = trivia.FullSpan.End;
                    }
                }

                continue;
            }

            if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
            {
                hasComment = true;
                hasCopyrightComment |= trivia.ToString().IndexOf("copyright", StringComparison.OrdinalIgnoreCase) >= 0;
                endPosition = trivia.FullSpan.End;
                commentRunEnd = trivia.FullSpan.End;
                commentRunLineEnd = trivia.FullSpan.End;
                isBehindLastComment = true;

                continue;
            }

            break;
        }

        return (endPosition, commentRunEnd, commentRunLineEnd, hasComment, hasCopyrightComment);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var document = context.Document;
        var configuration = ConfigurationManager.GetConfiguration(document.Project.AnalyzerOptions.AdditionalFiles).Configuration?.Copyright;
        var expectedHeader = CopyrightHeaderTemplateResolver.ResolveHeader(configuration, document.FilePath);

        // The configuration is checked without a file, so the file's name can still end a comment of the header, and the rest of
        // it would be written as code or a directive (RH8402-005)
        if (CopyrightHeaderTemplateResolver.IsCommentHeader(expectedHeader) == false)
        {
            return Task.CompletedTask;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH8402Title,
                                                      token => ApplyCodeFixAsync(document, expectedHeader, token),
                                                      nameof(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider)),
                                    diagnostic);
        }

        return Task.CompletedTask;
    }

    #endregion // ReihitsuCodeFixProviderBase
}
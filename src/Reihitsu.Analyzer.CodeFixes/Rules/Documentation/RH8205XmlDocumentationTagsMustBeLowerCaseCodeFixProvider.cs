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
using Reihitsu.Analyzer.Rules.Documentation;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Documentation;

/// <summary>
/// Code fix provider for <see cref="RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider))]
public class RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix of the given diagnostics at once. Only the names of the tags are replaced in the text, so everything
    /// around them stays as written
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics of the document, at least one</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          ImmutableArray<Diagnostic> diagnostics,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var reportedNameStarts = new HashSet<int>(diagnostics.Select(static diagnostic => diagnostic.Location.SourceSpan.Start));
        var searchedSpan = TextSpan.FromBounds(reportedNameStarts.Min(), diagnostics.Max(static diagnostic => diagnostic.Location.SourceSpan.End));
        var changes = new List<TextChange>();

        // One walk finds the elements of all diagnostics; looking each one up would descend through the nesting every time
        foreach (var node in root.DescendantNodes(searchedSpan, descendIntoTrivia: true))
        {
            if (node is XmlEmptyElementSyntax emptyElement
                && reportedNameStarts.Contains(emptyElement.Name.SpanStart))
            {
                changes.Add(CreateLowerCaseChange(emptyElement.Name));
            }
            else if (node is XmlElementSyntax element
                     && (reportedNameStarts.Contains(element.StartTag.Name.SpanStart)
                         || reportedNameStarts.Contains(element.EndTag.Name.SpanStart)))
            {
                changes.Add(CreateLowerCaseChange(element.StartTag.Name));
                changes.Add(CreateLowerCaseChange(element.EndTag.Name));
            }
        }

        return document.WithText(text.WithChanges(changes.OrderBy(static change => change.Span.Start)));
    }

    /// <summary>
    /// Creates the change that writes the name of a tag in lower case. The name is a known documentation tag, which holds only
    /// ASCII letters
    /// </summary>
    /// <param name="name">Name of the tag</param>
    /// <returns>The text change</returns>
    private static TextChange CreateLowerCaseChange(XmlNameSyntax name)
    {
        return new TextChange(name.Span, name.LocalName.Text.ToLowerInvariant());
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return CreateFixAllProvider(static (context, document, diagnostics) => ApplyCodeFixAsync(document, diagnostics, context.CancellationToken));
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        foreach (var diagnostic in context.Diagnostics)
        {
            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH8205Title,
                                                      token => ApplyCodeFixAsync(context.Document, [diagnostic], token),
                                                      nameof(RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider)),
                                    diagnostic);
        }

        return Task.CompletedTask;
    }

    #endregion // ReihitsuCodeFixProviderBase
}
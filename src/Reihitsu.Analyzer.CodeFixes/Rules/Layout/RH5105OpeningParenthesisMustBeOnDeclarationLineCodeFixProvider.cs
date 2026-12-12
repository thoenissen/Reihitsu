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

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer"/>. The fix moves
/// the reported opening parenthesis behind the token in front of it and lays out the whole parameter list through the
/// shared formatter (RH5105-003), and is withheld when a comment or a preprocessor directive sits anywhere in that list
/// or in the gap in front of the parenthesis (RH5105-004)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider))]
public class RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: deletes the gap in front of the opening parenthesis, which moves the parenthesis behind the
    /// token in front of it, and then delegates the layout of the parameter list to the shared formatter from the
    /// parenthesis's new column, with its parameters as the parts that keep their own code (RH5105-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parameterList">Parameter list whose opening parenthesis is reported</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, ParameterListSyntax parameterList, CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var gapStart = parameterList.OpenParenToken.GetPreviousToken().Span.End;
        var joinedDocument = document.WithText(text.Replace(TextSpan.FromBounds(gapStart, parameterList.OpenParenToken.SpanStart), string.Empty));
        var joinedRoot = await joinedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (joinedRoot?.FindToken(gapStart).Parent is not ParameterListSyntax joinedParameterList)
        {
            return joinedDocument;
        }

        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(joinedDocument, joinedParameterList, ConstructPartsCodeFixUtilities.GetParameterParts, cancellationToken).ConfigureAwait(false);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer());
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

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            var token = root.FindToken(diagnostic.Location.SourceSpan.Start);
            var parameterList = token.Parent as ParameterListSyntax;

            if (parameterList == null
                || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(parameterList.OpenParenToken.GetPreviousToken(), parameterList.OpenParenToken)
                || ConstructPartsCodeFixUtilities.MayLayOutParameterList(root, text, parameterList) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5105Title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, parameterList, cancellationToken),
                                                      nameof(RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
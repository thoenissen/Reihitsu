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
/// the reported opening parenthesis or bracket behind the token in front of it and lays out the whole parameter list
/// through the shared formatter (RH5105-003). It is withheld when a comment or a preprocessor directive sits anywhere in
/// that list or in the gap in front of the opening token (RH5105-004), and when a parameter that starts on the opening
/// token's line ends on a later line (RH5105-005)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider))]
public class RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: deletes the gap in front of the opening token, which moves that token behind the token in
    /// front of it, and then delegates the layout of the parameter list to the shared formatter from the opening token's new
    /// column, with its parameters as the parts that keep their own code (RH5105-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="parameterList">Parameter list whose opening token is reported</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          BaseParameterListSyntax parameterList,
                                                          CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var openingToken = SyntaxNodeUtilities.GetOpeningToken(parameterList);
        var gapStart = openingToken.GetPreviousToken().Span.End;
        var joinedDocument = document.WithText(text.Replace(TextSpan.FromBounds(gapStart, openingToken.SpanStart), string.Empty));
        var joinedRoot = await joinedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (joinedRoot?.FindToken(gapStart).Parent is not BaseParameterListSyntax joinedParameterList)
        {
            return joinedDocument;
        }

        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(joinedDocument,
                                                                           joinedParameterList,
                                                                           ConstructPartsCodeFixUtilities.GetParameterParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether a parameter whose first token stands on the line of the opening token ends on a later line
    /// (RH5105-005). Deleting the gap in front of that token shifts only the first line of such a parameter, so the
    /// parameter would not move as one piece
    /// </summary>
    /// <param name="text">Text of the document</param>
    /// <param name="parameterList">Parameter list whose opening token is reported</param>
    /// <returns><see langword="true"/> if a parameter that starts on the opening token's line spans lines</returns>
    private static bool HoldsParameterThatSpansLinesFromTheOpeningLine(SourceText text, BaseParameterListSyntax parameterList)
    {
        var openingLineNumber = text.Lines.GetLineFromPosition(SyntaxNodeUtilities.GetOpeningToken(parameterList).SpanStart).LineNumber;

        foreach (var parameter in parameterList.Parameters)
        {
            if (text.Lines.GetLineFromPosition(parameter.SpanStart).LineNumber != openingLineNumber)
            {
                return false;
            }

            if (text.Lines.GetLineFromPosition(parameter.Span.End).LineNumber != openingLineNumber)
            {
                return true;
            }
        }

        return false;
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
            var parameterList = token.Parent as BaseParameterListSyntax;

            if (parameterList == null
                || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(token.GetPreviousToken(), token)
                || HoldsParameterThatSpansLinesFromTheOpeningLine(text, parameterList)
                || ConstructPartsCodeFixUtilities.MayLayOutParameterList(parameterList) == false)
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
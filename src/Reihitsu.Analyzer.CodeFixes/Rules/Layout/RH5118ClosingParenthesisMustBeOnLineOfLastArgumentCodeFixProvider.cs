using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/>. The fix lays out the
/// whole argument list or attribute argument list whose closing parenthesis is reported through the shared formatter
/// (RH5118-003), and is withheld when a comment or a preprocessor directive stands between the arguments (RH5118-004)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider))]
public class RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the list to the shared formatter, with its arguments as the parts
    /// that keep their own code (RH5118-003, SHARED-FIX-013)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="argumentList">Argument list or attribute argument list that holds the reported parenthesis</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, SyntaxNode argumentList, CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           argumentList,
                                                                           ConstructPartsCodeFixUtilities.GetArgumentParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether a comment, a preprocessor directive, or disabled text stands in a gap the fix lays out: between two
    /// of the parentheses, the arguments, and the commas, or in the leading trivia of the opening parenthesis (RH5118-004).
    /// The trivia inside an argument moves with it and is not inspected, and neither is the trailing trivia of the closing
    /// parenthesis, which the formatter restores
    /// </summary>
    /// <param name="argumentList">Argument list or attribute argument list</param>
    /// <param name="closingToken">Closing parenthesis of the list</param>
    /// <returns><see langword="true"/> if a gap holds such trivia; otherwise, <see langword="false"/></returns>
    private static bool GapsContainCommentOrDirective(SyntaxNode argumentList, SyntaxToken closingToken)
    {
        return argumentList.ChildNodesAndTokens()
                           .Any(child => SyntaxTriviaUtilities.ContainsUnjoinableTrivia(child.GetLeadingTrivia())
                                         || (child != closingToken
                                             && SyntaxTriviaUtilities.ContainsUnjoinableTrivia(child.GetTrailingTrivia())));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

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
            var closingToken = root.FindToken(diagnostic.Location.SourceSpan.Start);
            var argumentList = closingToken.Parent;

            if (argumentList is not (ArgumentListSyntax or AttributeArgumentListSyntax)
                || GapsContainCommentOrDirective(argumentList, closingToken)
                || ReihitsuFormatter.FindUnsupportedSyntax(argumentList) != null)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5118Title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, argumentList, cancellationToken),
                                                      nameof(RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
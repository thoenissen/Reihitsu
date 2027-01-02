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
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Formatter;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider))]
public class RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying code fix. A method that shares its line with another member is first separated from it, so that both stand
    /// on lines of their own (SHARED-FIX-007); then its expression body is replaced with the block body the formatter
    /// produces, and the rest of the method stays as written (SHARED-BODY-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="methodDeclaration">Method declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document, MethodDeclarationSyntax methodDeclaration, CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document,
                                                                          methodDeclaration,
                                                                          ExpressionBodyCodeFixUtilities.ConvertBodyAsync,
                                                                          cancellationToken);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Two members on one line are separated by the fixes of both, so the fixes run one after another
        return DocumentOrderFixAllProvider.Create(new RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var methodDeclaration = root.FindNode(diagnostic.Location.SourceSpan)
                                            .FirstAncestorOrSelf<MethodDeclarationSyntax>();

                // The formatter keeps the expression body of an async method whose task type it cannot see, so a fix that
                // delegates to it would change nothing there, the fix could not separate the method from another member
                // across a multi-line comment (SHARED-FIX-020), and the new braces must not split a directive pair
                // (SHARED-BODY-005); the method stays reported without a fix
                if (methodDeclaration != null
                    && ExpressionBodiedTransformUtilities.RequiresAsyncExpressionBodyPreservation(methodDeclaration) == false
                    && ReihitsuFormatter.FindUnsupportedSyntax(methodDeclaration) == null
                    && BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment(methodDeclaration) == false
                    && ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair(root, methodDeclaration) == false)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3202Title,
                                                              cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                                     methodDeclaration,
                                                                                                     cancellationToken),
                                                              nameof(RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
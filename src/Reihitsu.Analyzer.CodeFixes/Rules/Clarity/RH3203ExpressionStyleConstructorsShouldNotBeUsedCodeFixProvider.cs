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

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider))]
public class RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. A constructor that shares its line with another member is first separated from it, so that both
    /// stand on lines of their own (SHARED-FIX-007); then the expression body is replaced with the block body the formatter
    /// produces, and the rest of the constructor, its initializer included, stays as written (SHARED-BODY-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="constructorDeclaration">Constructor declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document,
                                                    ConstructorDeclarationSyntax constructorDeclaration,
                                                    CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document,
                                                                          constructorDeclaration,
                                                                          ExpressionBodyCodeFixUtilities.ConvertBodyAsync,
                                                                          cancellationToken);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Two constructors on one line are separated by the fixes of both, so the fixes run one after another (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer());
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
            var constructorDeclaration = root.FindNode(diagnostic.Location.SourceSpan)
                                             .FirstAncestorOrSelf<ConstructorDeclarationSyntax>();

            // The fix could not separate the constructor from another member across a multi-line comment (SHARED-FIX-020), and
            // the new braces must not split a directive pair (SHARED-BODY-005)
            if (constructorDeclaration != null
                && ReihitsuFormatter.FindUnsupportedSyntax(constructorDeclaration) == null
                && BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment(constructorDeclaration) == false
                && ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair(root, constructorDeclaration) == false)
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3203Title,
                                                          token => ApplyCodeFixAsync(context.Document, constructorDeclaration, token),
                                                          nameof(RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider)),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
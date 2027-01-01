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
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Providing fixes for <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider))]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="formatTarget">Node that should be formatted</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, SyntaxNode formatTarget, CancellationToken cancellationToken)
    {
        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                           formatTarget,
                                                                           GetParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the node the fix formats: the array creation or <c>stackalloc</c> array creation whose initializer holds the
    /// reported brace, directly or through rows, or the <c>=</c> of a declaration with its initializer. Its first token keeps its
    /// line and column, so the code around it stays as written (RH5310-005, SHARED-FIX-006)
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>The construct, or <see langword="null"/> when there is none</returns>
    private static SyntaxNode TryGetFormatTarget(SyntaxNode root, Diagnostic diagnostic)
    {
        return root.FindToken(diagnostic.Location.SourceSpan.Start)
                   .Parent
                   ?.AncestorsAndSelf()
                   .FirstOrDefault(static node => node is InitializerExpressionSyntax
                                                  && ArrayInitializerUtilities.IsRow(node) == false)
                   ?.Parent;
    }

    /// <summary>
    /// Gets the parts of the construct: the head of an array creation, from <c>new</c> or <c>stackalloc</c> through the token in
    /// front of the initializer's opening brace, and the parts of the initializer (RH5310-005, SHARED-FIX-013)
    /// </summary>
    /// <param name="construct">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode construct)
    {
        var initializer = construct.ChildNodes().OfType<InitializerExpressionSyntax>().First();
        var parts = GetInitializerParts(initializer);

        return construct is EqualsValueClauseSyntax
                   ? parts
                   : ConstructPartsCodeFixUtilities.GetTokenRunPart(construct, behind: default, inFrontOf: initializer.OpenBraceToken).Concat(parts);
    }

    /// <summary>
    /// Gets the parts of an array initializer: each element, apart from a row that spans several lines, whose own parts take
    /// its place, because its braces are laid out with the array (RH5310-005)
    /// </summary>
    /// <param name="initializer">The array initializer</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetInitializerParts(InitializerExpressionSyntax initializer)
    {
        return initializer.Expressions.SelectMany(static element => element is InitializerExpressionSyntax row
                                                                    && ArrayInitializerUtilities.SpansSeveralLines(row)
                                                                        ? GetInitializerParts(row)
                                                                        : [element.Span]);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix changes only the reported construct and lays it out from the column its first token has, so two constructs
        // on one line are fixed one after another, each from the column the fix in front of it left (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer());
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
                var formatTarget = TryGetFormatTarget(root, diagnostic);

                if (formatTarget != null
                    && MisplacedCommentUtilities.StandsBehindMisplacedComment(formatTarget.GetFirstToken()) == false
                    && ReihitsuFormatter.FindUnsupportedSyntax(formatTarget) == null)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5310Title,
                                                              cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                                     formatTarget,
                                                                                                     cancellationToken),
                                                              nameof(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
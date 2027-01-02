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
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Providing fixes for <see cref="RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider))]
public class RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="formatTarget">Node that should be formatted</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          SyntaxNode formatTarget,
                                                          CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                  formatTarget,
                                                                  CodeFixLineLength.NoLimit,
                                                                  cancellationToken: cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Gets the node the fix formats: the reported object creation or assignment when a brace of its initializer is
    /// misplaced, and the object creation or the assignment around it when the analyzer reported a misplaced member (RH5301-004)
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>The object creation or the assignment, or <see langword="null"/> when there is none</returns>
    private static SyntaxNode TryGetFormatTarget(SyntaxNode root, Diagnostic diagnostic)
    {
        var reportedNode = root.FindToken(diagnostic.Location.SourceSpan.Start)
                               .Parent
                               ?.AncestorsAndSelf()
                               .FirstOrDefault(node => node.Span == diagnostic.Location.SourceSpan
                                                       && node is BaseObjectCreationExpressionSyntax or AssignmentExpressionSyntax);

        return diagnostic.Properties.ContainsKey(RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.MisplacedMemberPropertyKey)
                   ? reportedNode?.Parent?.Parent
                   : reportedNode;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix of a misplaced member lays out the code around it, which can hold other diagnostics, so the fixes are applied
        // one after another, each on the code the fixes in front of it left (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(new RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer());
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
                    && ReihitsuFormatter.FindUnsupportedSyntax(formatTarget) == null)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5301Title,
                                                              cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                                     formatTarget,
                                                                                                     cancellationToken),
                                                              nameof(RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
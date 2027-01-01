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
/// Providing fixes for <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider))]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. Only the chain is written back, so the code around it stays as written
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="chain">The outermost binary pattern of the chain to lay out</param>
    /// <param name="contextNode">The node the formatter lays the chain out in</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          BinaryPatternSyntax chain,
                                                          SyntaxNode contextNode,
                                                          CancellationToken cancellationToken)
    {
        return (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                             chain,
                                                                             contextNode,
                                                                             CodeFixLineLength.NoLimit,
                                                                             cancellationToken)
                                       .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Gets the outermost binary pattern of the chain a binary pattern belongs to, so a single fix lays out every combinator of
    /// the chain. A parenthesized pattern starts a chain of its own
    /// </summary>
    /// <param name="binaryPattern">A binary pattern of the chain</param>
    /// <returns>The outermost binary pattern of the chain</returns>
    private static BinaryPatternSyntax GetOutermostBinaryPattern(BinaryPatternSyntax binaryPattern)
    {
        while (binaryPattern.Parent is BinaryPatternSyntax parentPattern)
        {
            binaryPattern = parentPattern;
        }

        return binaryPattern;
    }

    /// <summary>
    /// Determines whether the <c>is</c> of an <c>is</c> expression stands on a later line than the expression starts
    /// </summary>
    /// <param name="isPattern">The <c>is</c> expression</param>
    /// <returns><see langword="true"/> if the <c>is</c> stands below the start of the tested expression</returns>
    private static bool StandsBelowTestedExpression(IsPatternExpressionSyntax isPattern)
    {
        return SyntaxTokenPositionUtilities.GetLine(isPattern.IsKeyword) != SyntaxTokenPositionUtilities.GetLine(isPattern.GetFirstToken());
    }

    /// <summary>
    /// Determines whether the <c>is</c> of an <c>is</c> expression keeps its column when the formatter lays the expression out
    /// (RH5309-008): it stands on the line on which the expression starts, as written and in the formatter's output. The
    /// combinators get the column of the <c>is</c> in that output, but the tested expression stays as written. The output
    /// decides, so nothing here states which expressions the formatter writes on several lines
    /// </summary>
    /// <param name="isPattern">The <c>is</c> expression, which the formatter does not refuse as unsupported</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the <c>is</c> keeps its column</returns>
    private static bool KeepsColumnOfIs(IsPatternExpressionSyntax isPattern, CancellationToken cancellationToken)
    {
        return StandsBelowTestedExpression(isPattern) == false
               && ReihitsuFormatter.FormatNode(isPattern,
                                               maximumLineLength: CodeFixLineLength.NoLimit,
                                               cancellationToken: cancellationToken).Output is IsPatternExpressionSyntax formatted
               && StandsBelowTestedExpression(formatted) == false;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The fix of a chain also lays out the chains inside its patterns and moves the code behind it on its last line, so the
        // fixes run one after another
        return DocumentOrderFixAllProvider.Create(new RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer());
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
                var operatorToken = root.FindToken(diagnostic.Location.SourceSpan.Start);

                if (operatorToken.Parent is not BinaryPatternSyntax binaryPattern)
                {
                    continue;
                }

                // The combinators stand in the column of the is, which lies outside the chain, so the formatter gets the is
                // expression as the context
                var chain = GetOutermostBinaryPattern(binaryPattern);
                var isPattern = chain.Parent as IsPatternExpressionSyntax;
                var contextNode = (SyntaxNode)isPattern ?? chain;

                if (ReihitsuFormatter.FindUnsupportedSyntax(chain, contextNode) != null
                    || (isPattern != null && KeepsColumnOfIs(isPattern, context.CancellationToken) == false))
                {
                    continue;
                }

                context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5309Title,
                                                          cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                                 chain,
                                                                                                 contextNode,
                                                                                                 cancellationToken),
                                                          nameof(RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider)),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5111AssignmentsMustHaveProperLineBreaksAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider))]
public class RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix. A property that shares its line with another member is first separated from it, so that both
    /// stand on lines of their own (SHARED-FIX-007); then the property is formatted through the formatter
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TextSpan diagnosticSpan, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var diagnosticNode = root.FindNode(diagnosticSpan, getInnermostNodeForTie: true);
        var formattingNode = GetFormattingNode(diagnosticNode);

        if (formattingNode == null)
        {
            return document;
        }

        if (formattingNode is PropertyDeclarationSyntax property)
        {
            return await BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document, property, cancellationToken).ConfigureAwait(false);
        }

        var contextNode = GetFormattingContextNode(formattingNode);

        return contextNode == formattingNode
                   ? (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, formattingNode, cancellationToken, CodeFixLineLength.NoLimit)
                                             .ConfigureAwait(false)).Output
                   : (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                   formattingNode,
                                                                                   contextNode,
                                                                                   cancellationToken,
                                                                                   CodeFixLineLength.NoLimit)
                                             .ConfigureAwait(false)).Output;
    }

    /// <summary>
    /// Gets the containing node handed to the formatter as the code around the formatting node. An assignment behind a
    /// conditional access's <c>?</c> continues the chain that starts at the root in front of the <c>?</c>, so the
    /// column of its wrapped links and whether its first link joins the root are decided by the whole chain, and the
    /// chain's outermost node is its context (RH5111-006); any other assignment is its own context
    /// </summary>
    /// <param name="formattingNode">The node whose formatted result will be applied</param>
    /// <returns>The node to use as formatting context</returns>
    private static SyntaxNode GetFormattingContextNode(SyntaxNode formattingNode)
    {
        return formattingNode switch
               {
                   AssignmentExpressionSyntax assignment => FluentChain.GetOutermostChainNode(assignment),
                   VariableDeclaratorSyntax variableDeclarator => variableDeclarator.Parent?.Parent ?? formattingNode,
                   ParameterSyntax parameter => parameter.Parent ?? formattingNode,
                   EnumMemberDeclarationSyntax enumMember => enumMember.Parent ?? formattingNode,
                   _ => formattingNode
               };
    }

    /// <summary>
    /// Gets the narrowest formatting node that can still fix the assignment: the innermost assignment, variable declarator,
    /// property, parameter, or enum member around the diagnostic node, so that no construct that contains the reported one,
    /// such as an assignment whose value holds it, is formatted (RH5111-004, SHARED-FIX-006)
    /// </summary>
    /// <param name="diagnosticNode">Diagnostic node</param>
    /// <returns>Formatting node</returns>
    private static SyntaxNode GetFormattingNode(SyntaxNode diagnosticNode)
    {
        return diagnosticNode.AncestorsAndSelf()
                             .FirstOrDefault(static node => node is AssignmentExpressionSyntax
                                                                 or VariableDeclaratorSyntax
                                                                 or PropertyDeclarationSyntax
                                                                 or ParameterSyntax
                                                                 or EnumMemberDeclarationSyntax);
    }

    /// <summary>
    /// Gets the <c>=</c> or the assignment operator of the formatting node, the token the reported gaps surround
    /// </summary>
    /// <param name="node">The formatting node</param>
    /// <returns>The operator token, or <see langword="null"/> when the node has none</returns>
    private static SyntaxToken? GetOperatorToken(SyntaxNode node)
    {
        return node switch
               {
                   AssignmentExpressionSyntax assignment => assignment.OperatorToken,
                   VariableDeclaratorSyntax { Initializer: not null } variableDeclarator => variableDeclarator.Initializer.EqualsToken,
                   PropertyDeclarationSyntax { Initializer: not null } property => property.Initializer.EqualsToken,
                   ParameterSyntax { Default: not null } parameter => parameter.Default.EqualsToken,
                   EnumMemberDeclarationSyntax { EqualsValue: not null } enumMember => enumMember.EqualsValue.EqualsToken,
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether the gap in front of the operator holds trivia that blocks the line join: a comment, a
    /// preprocessor directive, or code a directive excludes in the trailing trivia of the token in front of the
    /// operator or in the leading trivia of the operator (RH5111-005). The formatter carries that gap but does not
    /// join across it, so the fix guards it itself with the formatter's own gap predicate and previous-token
    /// navigation. The gap behind the operator is refused by the formatter (FMT-UNSUP-020), and every other position
    /// is left to the formatter, which lays it out or refuses it (SHARED-FIX-010), so neither is inspected here
    /// </summary>
    /// <param name="node">The formatting node to inspect</param>
    /// <returns><see langword="true"/> if the join is blocked; otherwise, <see langword="false"/></returns>
    private static bool ContainsJoinBlockingTrivia(SyntaxNode node)
    {
        if (GetOperatorToken(node) is not { } operatorToken)
        {
            return false;
        }

        return SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(operatorToken), operatorToken);
    }

    /// <summary>
    /// Determines whether a tab in whitespace inside a line of the chain in front of the assignment withholds the fix: the
    /// assignment is behind a conditional access's <c>?</c>, a link of its left side starts a line, also with only its dot
    /// behind a <c>!</c>, and the tab has a token or a comment on both sides on its line (RH5111-007). The layout of the
    /// chain counts such a tab as four columns, but the fix does not write that code back, so the wrapped link would miss
    /// its anchor. A tab that starts or ends a line moves nothing
    /// </summary>
    /// <param name="sourceText">The text of the document</param>
    /// <param name="node">The formatting node to inspect</param>
    /// <returns><see langword="true"/> if such a tab stands in front of the assignment; otherwise, <see langword="false"/></returns>
    private static bool HasTabInFrontOfWrappedAssignment(SourceText sourceText, SyntaxNode node)
    {
        if (node is not AssignmentExpressionSyntax assignment)
        {
            return false;
        }

        var chainNode = GetFormattingContextNode(assignment);
        var links = FluentChain.Create(chainNode)?.Links;

        if (links?.Any(link => assignment.Left.Span.Contains(link.OperatorToken.Span)
                               && (link.StartsLine || link.HasInnerLineBreak(false))) != true)
        {
            return false;
        }

        var spanInFront = TextSpan.FromBounds(chainNode.SpanStart, assignment.SpanStart);

        return chainNode.DescendantTrivia(spanInFront)
                        .Any(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                                       && spanInFront.Contains(trivia.Span)
                                       && trivia.ToString().IndexOf('\t') >= 0
                                       && IsInsideLine(sourceText, trivia.Span));
    }

    /// <summary>
    /// Determines whether a whitespace span has other text in front of it and behind it on its line
    /// </summary>
    /// <param name="sourceText">The text of the document</param>
    /// <param name="span">The whitespace span to inspect</param>
    /// <returns><see langword="true"/> if the span neither starts nor ends its line; otherwise, <see langword="false"/></returns>
    private static bool IsInsideLine(SourceText sourceText, TextSpan span)
    {
        var line = sourceText.Lines.GetLineFromPosition(span.Start);

        return FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(line.Start, span.Start)) == false
               && FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(span.End, line.End)) == false;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5111AssignmentsMustHaveProperLineBreaksAnalyzer());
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

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            var diagnosticNode = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);
            var assignmentNode = GetFormattingNode(diagnosticNode);

            if (assignmentNode == null
                || ContainsJoinBlockingTrivia(assignmentNode)
                || HasTabInFrontOfWrappedAssignment(sourceText, assignmentNode)
                || ReihitsuFormatter.FindUnsupportedSyntax(GetFormattingContextNode(assignmentNode)) != null)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5111Title,
                                                      token => ApplyCodeFixAsync(context.Document, diagnostic.Location.SourceSpan, token),
                                                      nameof(RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
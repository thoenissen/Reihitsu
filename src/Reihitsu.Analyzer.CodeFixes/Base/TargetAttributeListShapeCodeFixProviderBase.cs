using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;
using Reihitsu.Core.Enumerations;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base code-fix provider for target-based attribute list-shape rules
/// </summary>
public abstract class TargetAttributeListShapeCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Properties

    /// <summary>
    /// Diagnostic ID handled by this provider
    /// </summary>
    protected abstract string DiagnosticId { get; }

    /// <summary>
    /// Analyzer that reports the diagnostics the code fix corrects, and the owner of which lists the rule checks and of the
    /// list shape it requires
    /// </summary>
    protected abstract TargetAttributeListShapeAnalyzerBase Analyzer { get; }

    /// <summary>
    /// Code-fix title
    /// </summary>
    protected abstract string CodeFixTitle { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Splits the reported attribute lists of one owner. Each one is replaced by the lists the shared split construction
    /// creates (<see cref="AttributeTargetUtilities.CreateSplitAttributeLists"/>), one per attribute, and nothing else changes
    /// (SHARED-ATTR-017): the first list stays where the reported list starts, each further list starts a new line, behind a
    /// copy of the whitespace at the start of the line on which the reported list starts, and each list holds nothing between
    /// its brackets but the reported list's specifier and its attribute. The lists are read as the owner's child nodes, because
    /// a list with a specifier is reported on any owner, a statement included
    /// </summary>
    /// <param name="owner">Owner node, its lists as many and in the same order as in the document</param>
    /// <param name="reportedLists">Reported lists of the owner, in the document and in its order</param>
    /// <param name="sourceText">Text of the document</param>
    /// <param name="endOfLine">Line ending of the document (SHARED-FIX-008)</param>
    /// <returns>Updated owner node</returns>
    private static SyntaxNode SplitReportedLists(SyntaxNode owner,
                                                 IReadOnlyList<AttributeListSyntax> reportedLists,
                                                 SourceText sourceText,
                                                 string endOfLine)
    {
        var documentLists = reportedLists[0].Parent.ChildNodes().OfType<AttributeListSyntax>().ToList();

        // From the last list to the first, so that a split does not move the lists still to be split
        foreach (var reportedList in reportedLists.Reverse())
        {
            var list = owner.ChildNodes().OfType<AttributeListSyntax>().ElementAt(documentLists.IndexOf(reportedList));
            var indentation = BlankLineCodeFixUtilities.CopyLineIndentation(sourceText, sourceText.Lines.GetLineFromPosition(reportedList.SpanStart));
            var separator = SyntaxFactory.TriviaList(SyntaxFactory.EndOfLine(endOfLine));

            if (indentation.Length > 0)
            {
                separator = separator.Add(SyntaxFactory.Whitespace(indentation));
            }

            owner = owner.ReplaceNode(list, AttributeTargetUtilities.CreateSplitAttributeLists(list, separator, false));
        }

        return owner;
    }

    /// <summary>
    /// Merges the lists of the target of each reported attribute list of one owner, one target after another in the order of
    /// the reported lists. Each merge starts from the lists the merges in front of it left, and is skipped when its target has
    /// one list left or its lists cannot be merged there
    /// </summary>
    /// <param name="owner">Owner node</param>
    /// <param name="reportedLists">Reported lists of the owner, in document order</param>
    /// <returns>Updated owner node</returns>
    private static SyntaxNode MergeReportedLists(SyntaxNode owner, IReadOnlyList<AttributeListSyntax> reportedLists)
    {
        foreach (var reportedList in reportedLists)
        {
            var mergeGroup = TargetAttributeListShapeAnalyzerBase.GetMergeGroup(owner, reportedList);

            if (AttributeTargetUtilities.CanMergeAttributeListGroup(mergeGroup))
            {
                owner = AttributeTargetUtilities.MergeAttributeListGroup(owner, mergeGroup);
            }
        }

        return owner;
    }

    /// <summary>
    /// Determines whether a <c>{</c> token stands in front of the attribute list on the line on which the list starts and
    /// is still open there, because its <c>}</c> does not stand in front of the list on that line (SHARED-ATTR-022). The
    /// whitespace at the start of such a line is the indentation of the code that owns that <c>{</c> or of code further
    /// out, so a further list started behind it would stand at the wrong column, in front of the rest of that body. The
    /// scan walks the tokens in front of the list on its line backwards and counts the <c>}</c> tokens still waiting for
    /// their <c>{</c>; a <c>{</c> found while none is waiting is open at the list. A brace inside a literal, a comment, or
    /// disabled text is no token, and a missing brace has no width, so <see cref="SyntaxToken.GetPreviousToken"/> skips it;
    /// neither is seen
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the split fix is withheld for the list</returns>
    private static bool StartsBehindAnOpenBraceOnItsLine(AttributeListSyntax attributeList)
    {
        var tree = attributeList.SyntaxTree;
        var listLine = tree.GetLineSpan(attributeList.OpenBracketToken.Span).StartLinePosition.Line;
        var waitingCloseBraces = 0;

        var token = attributeList.OpenBracketToken.GetPreviousToken();

        while (token.IsKind(SyntaxKind.None) == false
               && tree.GetLineSpan(token.Span).StartLinePosition.Line == listLine)
        {
            if (token.IsKind(SyntaxKind.CloseBraceToken))
            {
                waitingCloseBraces++;
            }
            else if (token.IsKind(SyntaxKind.OpenBraceToken))
            {
                if (waitingCloseBraces == 0)
                {
                    return true;
                }

                waitingCloseBraces--;
            }

            token = token.GetPreviousToken();
        }

        return false;
    }

    /// <summary>
    /// Determines whether the split fix would copy or keep a line break it must not (SHARED-ATTR-023): a list with a target
    /// specifier whose first attribute starts on a later line than its <c>[</c>, or a list that holds a line break other
    /// than the document's line ending (SHARED-FIX-008)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="endOfLine">Line ending of the document</param>
    /// <returns><see langword="true"/> when the split fix is withheld for the list</returns>
    private static bool HoldsLineBreakTheSplitCannotWrite(AttributeListSyntax attributeList, string endOfLine)
    {
        var tree = attributeList.SyntaxTree;

        if (attributeList.Target != null
            && tree.GetLineSpan(attributeList.OpenBracketToken.Span).StartLinePosition.Line
               != tree.GetLineSpan(attributeList.Attributes[0].Span).StartLinePosition.Line)
        {
            return true;
        }

        return LineEndingUtilities.HoldsOtherLineBreak(tree.GetText(), attributeList.Span, endOfLine);
    }

    /// <summary>
    /// Determines whether the line on which the attribute list starts begins inside an attribute list with several
    /// attributes, the line break in front of the line standing between the brackets of that list (SHARED-ATTR-030). The
    /// whitespace at the start of such a line stands inside that list, so it is not taken as the indentation of a further
    /// list. The check does not ask whether a split of that list would remove the line
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the split fix is withheld for the list</returns>
    private static bool StartsOnALineBegunInsideAListWithSeveralAttributes(AttributeListSyntax attributeList)
    {
        var tree = attributeList.SyntaxTree;
        var lineStart = tree.GetText().Lines.GetLineFromPosition(attributeList.SpanStart).Start;

        return tree.GetRoot()
                   .FindToken(lineStart)
                   .Parent
                   .AncestorsAndSelf()
                   .OfType<AttributeListSyntax>()
                   .Any(list => list.Attributes.Count > 1 && list.Span.Contains(lineStart - 1));
    }

    /// <summary>
    /// Applies the fixes of reported attribute lists to a document in one pass over their owners. The result is that of the
    /// single fixes applied one after another (SHARED-FIX-002): the fixes of two owners change separate code, a list behind a
    /// split list stands on a line with the same whitespace at its start as before, because its fix is withheld when its line
    /// begins inside a list a split could take apart (SHARED-ATTR-030), and the merges of one owner run one after another
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="attributeLists">Attribute lists whose fix is offered, in document order</param>
    /// <param name="endOfLine">Line ending of the document, read only for a split because finding it reads the whole document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated document</returns>
    private async Task<Document> ApplyCodeFixesAsync(Document document,
                                                     IReadOnlyList<AttributeListSyntax> attributeLists,
                                                     Lazy<string> endOfLine,
                                                     CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var analyzer = Analyzer;
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var listsByOwner = attributeLists.GroupBy(static list => list.Parent)
                                         .ToDictionary(static lists => lists.Key, static lists => lists.ToArray());
        var updatedRoot = root.ReplaceNodes(listsByOwner.Keys,
                                            (original, rewritten) =>
                                            {
                                                var reportedLists = listsByOwner[original];

                                                return analyzer.ResolveListShapeMode(reportedLists[0]) == TargetAttributeListShapeMode.SplitLists
                                                           ? SplitReportedLists(rewritten, reportedLists, sourceText, endOfLine.Value)
                                                           : MergeReportedLists(rewritten, reportedLists);
                                            });

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Applies the fixes of every diagnostic of a document whose fix is offered
    /// </summary>
    /// <param name="context">Fix All context</param>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics of the document</param>
    /// <returns>Updated document</returns>
    private async Task<Document> ApplyFixAllAsync(FixAllContext context, Document document, ImmutableArray<Diagnostic> diagnostics)
    {
        var root = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var endOfLine = new Lazy<string>(() => ReihitsuFormatterHelpers.DetectEndOfLine(root));
        var attributeLists = diagnostics.OrderBy(static diagnostic => diagnostic.Location.SourceSpan.Start)
                                        .Select(diagnostic => TryGetFixableAttributeList(root, endOfLine, diagnostic, out var attributeList)
                                                                  ? attributeList
                                                                  : null)
                                        .Where(static attributeList => attributeList != null)
                                        .ToArray();

        return await ApplyCodeFixesAsync(document, attributeLists, endOfLine, context.CancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Tries to get a fixable attribute list from a diagnostic
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="endOfLine">Line ending of the document, read only for a split because finding it reads the whole document</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="attributeList">Resolved attribute list</param>
    /// <returns><see langword="true"/> when fix can be offered</returns>
    private bool TryGetFixableAttributeList(SyntaxNode root,
                                            Lazy<string> endOfLine,
                                            Diagnostic diagnostic,
                                            out AttributeListSyntax attributeList)
    {
        var analyzer = Analyzer;
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

        attributeList = diagnosticNode?.AncestorsAndSelf()
                                      .OfType<AttributeListSyntax>()
                                      .FirstOrDefault();

        if (attributeList == null
            || analyzer.IsAttributeListInScope(attributeList) == false)
        {
            return false;
        }

        if (analyzer.ResolveListShapeMode(attributeList) == TargetAttributeListShapeMode.SplitLists)
        {
            // A list with a comment or directive inside is withheld (SHARED-ATTR-019), and so are a list behind a brace on
            // its line that is still open there (SHARED-ATTR-022), a list with a line break the split would copy or keep in
            // another line ending (SHARED-ATTR-023), a list that holds a syntax error (SHARED-ATTR-025), and a list on a line
            // that begins inside a list with several attributes (SHARED-ATTR-030)
            return attributeList.Attributes.Count > 1
                   && SyntaxNodeUtilities.InteriorContainsSyntaxError(attributeList) == false
                   && SyntaxNodeUtilities.InteriorContainsCommentOrDirective(attributeList) == false
                   && StartsBehindAnOpenBraceOnItsLine(attributeList) == false
                   && StartsOnALineBegunInsideAListWithSeveralAttributes(attributeList) == false
                   && HoldsLineBreakTheSplitCannotWrite(attributeList, endOfLine.Value) == false;
        }

        return AttributeTargetUtilities.CanMergeAttributeListGroup(TargetAttributeListShapeAnalyzerBase.GetMergeGroup(attributeList.Parent,
                                                                                                                      attributeList));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // The merges of several targets of one declaration change the same stretch, so the batch Fix All, which computes
        // each fix on the starting code, would drop some of them (SHARED-FIX-002)
        return CreateFixAllProvider(ApplyFixAllAsync,
                                    [
                                        FixAllScope.Document,
                                        FixAllScope.Project,
                                        FixAllScope.Solution,
                                        FixAllScope.ContainingMember,
                                        FixAllScope.ContainingType
                                    ]);
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        var endOfLine = new Lazy<string>(() => ReihitsuFormatterHelpers.DetectEndOfLine(root));

        foreach (var diagnostic in context.Diagnostics)
        {
            if (TryGetFixableAttributeList(root, endOfLine, diagnostic, out var attributeList))
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixTitle,
                                                          token => ApplyCodeFixesAsync(context.Document, [attributeList], endOfLine, token),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
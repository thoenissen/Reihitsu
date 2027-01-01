using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;
using Reihitsu.Formatter;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// The base of every code-fix provider and the one owner of whether a document lets a fix be offered at all: it decides it
/// before any fix registers, and a Fix All that does not register its fixes asks it for each document through
/// <c>CreateFixAllProvider</c>, or, for the casing Fix All, which changes several documents per fix, through
/// <c>MayOfferFixesAsync</c> for the document of each diagnostic, <c>ChangesKeptLineAsync</c> for the fix of each diagnostic, and
/// <c>HoldsHidingCarrierAsync</c> for each changed document. No fix is offered in a document that holds code another build configuration hides
/// (SHARED-FIX-012), no fix but the one of RH5601 is offered in a document that holds a tab RH5601 reports (SHARED-FIX-015), and
/// no fix whose result the formatter lays out is offered in a document the formatter declines because of a syntax error
/// (SHARED-FIX-011). The first and the last answer are the formatter's own; the second is
/// <see cref="FormattingTextAnalysisUtilities.GetReportedTabs"/>, which RH5601's analyzer reports from. It also withholds each
/// single fix, but those of five rules, whose result changes a line on which a comment stands that RH5104 reports
/// (SHARED-FIX-017), and each fix of a diagnostic on the line of an inactive directive that the formatter keeps as written,
/// because the fix would change or remove that line (SHARED-FIX-018). A fix that renames can change such a line anywhere in the
/// solution, so its provider asks <c>ChangesKeptDirectiveAsync</c> about its result. No fix is offered for a diagnostic whose
/// position lies in trivia that holds text the parser skips (SHARED-FIX-021). The casing Fix All does not ask about it, because
/// its diagnostics stand on tokens. The fix of RH7303 also removes the partner of a reported region directive, which can stand
/// in the trivia of another token, so it asks <c>StandsNextToSkippedText</c> about both directives
/// </summary>
public abstract class ReihitsuCodeFixProviderBase : CodeFixProvider
{
    #region Fields

    /// <summary>
    /// Whether a syntax tree holds a hiding carrier, computed once per tree: the batch Fix All registers once per diagnostic
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<bool>> _hidingCarrierVerdicts = new();

    /// <summary>
    /// Whether a syntax tree holds a syntax error, computed once per tree
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<bool>> _syntaxErrorVerdicts = new();

    /// <summary>
    /// Whether a syntax tree holds a tab RH5601 reports, computed once per tree
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<bool>> _reportedTabVerdicts = new();

    /// <summary>
    /// Whether a syntax tree keeps the lines of its inactive directives as written, computed once per tree
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<bool>> _keptDirectiveVerdicts = new();

    /// <summary>
    /// The blocks of lines of a syntax tree on which a comment stands that RH5104 reports, computed once per tree
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, StrongBox<ImmutableArray<(int Start, int End)>>> _commentLineBlocks = new();

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Is the fix's result laid out by a formatter entry point that returns its input unchanged for a syntax tree with a syntax
    /// error (FMT-PIPE-005), so that the fix is not offered in such a document (SHARED-FIX-011)?
    /// </summary>
    protected virtual bool FormatsThroughFormatter => false;

    /// <summary>
    /// Is the fix not offered in a document that holds a tab RH5601 reports (SHARED-FIX-015)? Only the fix of RH5601, which
    /// removes these tabs, says no
    /// </summary>
    protected virtual bool IsWithheldForReportedTabs => true;

    /// <summary>
    /// Is the fix not offered when it would change a line on which a comment stands that RH5104 reports (SHARED-FIX-017)? Only
    /// the fixes that correct or move such a comment, and the fix of RH5601, which has to run first, say no
    /// </summary>
    protected virtual bool IsWithheldForCommentsOnChangedLines => true;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Determines whether a document holds a hiding carrier as FMT-PIPE-033 defines it, so that no fix that changes the
    /// document may be offered (SHARED-FIX-012). A fix that changes other documents than its diagnostic's own asks it about
    /// each of them
    /// </summary>
    /// <param name="document">The document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the document holds a hiding carrier; otherwise, <see langword="false"/></returns>
    internal static async Task<bool> HoldsHidingCarrierAsync(Document document, CancellationToken cancellationToken)
    {
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        return syntaxTree != null
               && HoldsHidingCarrier(syntaxTree, cancellationToken);
    }

    /// <summary>
    /// Creates a Fix All provider that applies the provider's fixes to one document at a time without registering them, and
    /// leaves a document in which no fix may be offered unchanged (SHARED-FIX-011, SHARED-FIX-012, SHARED-FIX-015). A
    /// diagnostic on a directive line that no fix may change (SHARED-FIX-018) or next to text the parser skips (SHARED-FIX-021)
    /// is left out. When the result for all diagnostics changes a line of a comment that RH5104 reports, the diagnostics whose
    /// own fix is withheld for it are left out (SHARED-FIX-017)
    /// </summary>
    /// <param name="fixAllAsync">Applies every fix of the given diagnostics to a document in which a fix may be offered</param>
    /// <returns>The Fix All provider, for the scopes document, project, and solution</returns>
    protected FixAllProvider CreateFixAllProvider(Func<FixAllContext, Document, ImmutableArray<Diagnostic>, Task<Document>> fixAllAsync)
    {
        return CreateFixAllProvider(fixAllAsync, [FixAllScope.Document, FixAllScope.Project, FixAllScope.Solution]);
    }

    /// <summary>
    /// Creates a Fix All provider as <see cref="CreateFixAllProvider(Func{FixAllContext, Document, ImmutableArray{Diagnostic}, Task{Document}})"/>
    /// does, for the given scopes
    /// </summary>
    /// <param name="fixAllAsync">Applies every fix of the given diagnostics to a document in which a fix may be offered</param>
    /// <param name="supportedScopes">Scopes the Fix All is offered for</param>
    /// <returns>The Fix All provider</returns>
    protected FixAllProvider CreateFixAllProvider(Func<FixAllContext, Document, ImmutableArray<Diagnostic>, Task<Document>> fixAllAsync,
                                                  ImmutableArray<FixAllScope> supportedScopes)
    {
        return FixAllProvider.Create(async (context, document, diagnostics) =>
                                     {
                                         if (await MayOfferFixesAsync(document, context.CancellationToken).ConfigureAwait(false) == false)
                                         {
                                             return document;
                                         }

                                         diagnostics = await GetDiagnosticsWithFixablePositionAsync(document,
                                                                                                    diagnostics,
                                                                                                    context.CancellationToken).ConfigureAwait(false);

                                         if (diagnostics.IsEmpty)
                                         {
                                             return document;
                                         }

                                         var changedDocument = await fixAllAsync(context, document, diagnostics).ConfigureAwait(false);

                                         // Each diagnostic costs an application of its own fix, so they are told apart only when there is something to leave out
                                         if (IsWithheldForCommentsOnChangedLines == false
                                             || await ChangesCommentLineAsync(document,
                                                                              changedDocument.Project.Solution,
                                                                              context.CancellationToken).ConfigureAwait(false) == false)
                                         {
                                             return changedDocument;
                                         }

                                         var fixableDiagnostics = await GetDiagnosticsWithoutCommentLineChangeAsync(document,
                                                                                                                    diagnostics,
                                                                                                                    context.CancellationToken).ConfigureAwait(false);

                                         return fixableDiagnostics.IsEmpty
                                                    ? document
                                                    : await fixAllAsync(context, document, fixableDiagnostics).ConfigureAwait(false);
                                     },
                                     supportedScopes);
    }

    /// <summary>
    /// Registers the provider's fixes for the context's diagnostics. It is called only for a document in which a fix may be
    /// offered
    /// </summary>
    /// <param name="context">The code-fix context</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected abstract Task RegisterCodeFixesCoreAsync(CodeFixContext context);

    /// <summary>
    /// Determines whether the leading or the trailing trivia of a token that holds a trivia also holds text the parser skips, so
    /// that no fix may be offered for a diagnostic at that trivia (SHARED-FIX-021)
    /// </summary>
    /// <param name="trivia">Trivia, or <see langword="default"/> for a position on a token</param>
    /// <returns><see langword="true"/> if the same trivia list holds text the parser skips; otherwise, <see langword="false"/></returns>
    private protected static bool StandsNextToSkippedText(SyntaxTrivia trivia)
    {
        var triviaList = trivia.SpanStart < trivia.Token.SpanStart
                             ? trivia.Token.LeadingTrivia
                             : trivia.Token.TrailingTrivia;

        return triviaList.Any(SyntaxKind.SkippedTokensTrivia);
    }

    /// <summary>
    /// Determines whether the lines of the inactive directives of a syntax tree stay as written, because they can be text of a
    /// string in another build (FMT-PIPE-044), reusing the verdict for a tree that was asked before
    /// </summary>
    /// <param name="root">Root of the syntax tree</param>
    /// <returns><see langword="true"/> if the lines stay as written; otherwise, <see langword="false"/></returns>
    private protected static bool KeepsInactiveDirectives(SyntaxNode root)
    {
        return _keptDirectiveVerdicts.GetValue(root.SyntaxTree, _ => new StrongBox<bool>(LineEndingUtilities.KeepsDisabledText(root))).Value;
    }

    /// <summary>
    /// Determines whether one of some documents keeps the lines of its inactive directives as written, so that a fix that changes
    /// the document has to be asked whether it changes such a line (<see cref="ChangesKeptDirectiveAsync"/>)
    /// </summary>
    /// <param name="documents">The documents</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if one of the documents keeps these lines; otherwise, <see langword="false"/></returns>
    private protected static async Task<bool> AnyKeepsInactiveDirectivesAsync(IEnumerable<Document> documents, CancellationToken cancellationToken)
    {
        foreach (var document in documents)
        {
            if (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is { } root
                && KeepsInactiveDirectives(root))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a fix changes the line of an inactive directive that stays as written, in any document it changes, so
    /// that the fix may not be offered (SHARED-FIX-018). The changed solution is compared as a code action gives it, because the
    /// renamer leaves the layout of a reference it qualifies, and of the directive lines in front of it, to the action's own
    /// processing of its result
    /// </summary>
    /// <param name="solution">Solution the fix changes</param>
    /// <param name="changedSolution">Solution the fix gives</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if such a line is changed; otherwise, <see langword="false"/></returns>
    private protected static async Task<bool> ChangesKeptDirectiveAsync(Solution solution,
                                                                        Solution changedSolution,
                                                                        CancellationToken cancellationToken)
    {
        var documents = changedSolution.GetChanges(solution)
                                       .GetProjectChanges()
                                       .SelectMany(static projectChanges => projectChanges.GetChangedDocuments())
                                       .Select(solution.GetDocument)
                                       .ToList();

        if (await AnyKeepsInactiveDirectivesAsync(documents, cancellationToken).ConfigureAwait(false) == false)
        {
            return false;
        }

        var resultingSolution = await GetChangedSolutionAsync(CodeAction.Create(nameof(ChangesKeptDirectiveAsync),
                                                                                _ => Task.FromResult(changedSolution),
                                                                                nameof(ChangesKeptDirectiveAsync)),
                                                              cancellationToken).ConfigureAwait(false);

        foreach (var document in documents)
        {
            // No fix adds or reorders inactive directives, so the lines are the same exactly when each is the one in its place
            if (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is { } root
                && KeepsInactiveDirectives(root)
                && await resultingSolution.GetDocument(document.Id).GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is { } changedRoot
                && GetInactiveDirectiveLines(root).SequenceEqual(GetInactiveDirectiveLines(changedRoot), StringComparer.Ordinal) == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a fix that can change every document of the solution can change a line that withholds it
    /// (<see cref="ChangesKeptLineAsync"/>), so that the fix has to be applied to find out: whether the document holds a comment
    /// that RH5104 reports, or a document of the solution keeps the lines of its inactive directives as written
    /// </summary>
    /// <param name="document">Document of the diagnostic</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if there can be such a line; otherwise, <see langword="false"/></returns>
    private protected static async Task<bool> MayChangeKeptLineAsync(Document document, CancellationToken cancellationToken)
    {
        return await HoldsReportedCommentAsync(document, cancellationToken).ConfigureAwait(false)
               || await AnyKeepsInactiveDirectivesAsync(document.Project.Solution.Projects.SelectMany(static project => project.Documents),
                                                        cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether a changed solution changes a line that withholds the fix: a line of the document on which a comment
    /// stands that RH5104 reports (SHARED-FIX-017), or, in any document, the line of an inactive directive that stays as written
    /// (SHARED-FIX-018)
    /// </summary>
    /// <param name="document">Document of the diagnostic</param>
    /// <param name="changedSolution">Solution the fix gives</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if such a line is changed; otherwise, <see langword="false"/></returns>
    private protected static async Task<bool> ChangesKeptLineAsync(Document document, Solution changedSolution, CancellationToken cancellationToken)
    {
        return await ChangesCommentLineAsync(document, changedSolution, cancellationToken).ConfigureAwait(false)
               || await ChangesKeptDirectiveAsync(document.Project.Solution, changedSolution, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the provider's fixes may be offered for the diagnostics of a document: not in a document that holds a
    /// hiding carrier (SHARED-FIX-012), not in one that holds a tab RH5601 reports, except for the fix of RH5601
    /// (SHARED-FIX-015), and, for a fix whose result the formatter lays out, not in a document with a syntax error
    /// (SHARED-FIX-011)
    /// </summary>
    /// <param name="document">The document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if a fix may be offered in the document; otherwise, <see langword="false"/></returns>
    private protected async Task<bool> MayOfferFixesAsync(Document document, CancellationToken cancellationToken)
    {
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        return syntaxTree != null
               && HoldsHidingCarrier(syntaxTree, cancellationToken) == false
               && (IsWithheldForReportedTabs == false || HoldsReportedTab(syntaxTree, cancellationToken) == false)
               && (FormatsThroughFormatter == false || HasSyntaxErrors(syntaxTree) == false);
    }

    /// <summary>
    /// Determines whether a changed solution changes a line of the document on which a comment stands that RH5104 reports, so
    /// that the fix may not be offered (SHARED-FIX-017). A comment in another document does not count, and neither does one in
    /// a document that the fix only renames
    /// </summary>
    /// <param name="document">Document of the diagnostic</param>
    /// <param name="changedSolution">Solution the fix gives</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if such a line is changed; otherwise, <see langword="false"/></returns>
    private static async Task<bool> ChangesCommentLineAsync(Document document, Solution changedSolution, CancellationToken cancellationToken)
    {
        var blocks = await GetCommentLineBlocksAsync(document, cancellationToken).ConfigureAwait(false);

        if (blocks.IsEmpty
            || changedSolution.GetDocument(document.Id) is not { } changedDocument)
        {
            return false;
        }

        // A document that holds such a comment has a syntax tree, and the fix does not change its language
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        var changedSyntaxTree = await changedDocument.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        return ReportedCommentLineUtilities.ChangesBlock(ReportedCommentLineUtilities.GetComparedText(syntaxTree, cancellationToken),
                                                         blocks,
                                                         ReportedCommentLineUtilities.GetComparedText(changedSyntaxTree, cancellationToken));
    }

    /// <summary>
    /// Determines whether a document holds a comment that RH5104 reports, whatever the configuration of the rule
    /// </summary>
    /// <param name="document">The document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the document holds such a comment; otherwise, <see langword="false"/></returns>
    private static async Task<bool> HoldsReportedCommentAsync(Document document, CancellationToken cancellationToken)
    {
        return (await GetCommentLineBlocksAsync(document, cancellationToken).ConfigureAwait(false)).IsEmpty == false;
    }

    /// <summary>
    /// Gets the blocks of lines of a document on which a comment stands that RH5104 reports, reusing them for a tree that was
    /// asked before
    /// </summary>
    /// <param name="document">The document</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The first and the last line of each block</returns>
    private static async Task<ImmutableArray<(int Start, int End)>> GetCommentLineBlocksAsync(Document document, CancellationToken cancellationToken)
    {
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

        return syntaxTree == null
                   ? []
                   : _commentLineBlocks.GetValue(syntaxTree,
                                                 tree => new StrongBox<ImmutableArray<(int Start, int End)>>(ReportedCommentLineUtilities.GetCommentLineBlocks(tree,
                                                                                                                                                               cancellationToken))).Value;
    }

    /// <summary>
    /// Determines whether applying a code action changes a line of the document on which a comment stands that RH5104 reports.
    /// The action is applied and its result compared, so the answer needs no knowledge of the fix
    /// </summary>
    /// <param name="document">Document of the diagnostic</param>
    /// <param name="action">Code action</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if such a line is changed; otherwise, <see langword="false"/></returns>
    private static async Task<bool> ActionChangesCommentLineAsync(Document document, CodeAction action, CancellationToken cancellationToken)
    {
        return await GetChangedSolutionAsync(action, cancellationToken).ConfigureAwait(false) is { } changedSolution
               && await ChangesCommentLineAsync(document, changedSolution, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies a code action and gets the solution it gives, after the action's own processing of its result
    /// </summary>
    /// <param name="action">Code action</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The changed solution, or <see langword="null"/> when the action changes none</returns>
    private static async Task<Solution> GetChangedSolutionAsync(CodeAction action, CancellationToken cancellationToken)
    {
        var operations = await action.GetOperationsAsync(cancellationToken).ConfigureAwait(false);

        return operations.OfType<ApplyChangesOperation>().FirstOrDefault()?.ChangedSolution;
    }

    /// <summary>
    /// Gets the lines of the inactive directives of a syntax tree, each with every character from its start through its line break
    /// </summary>
    /// <param name="root">Root of the syntax tree</param>
    /// <returns>The lines, in the order of the text</returns>
    private static IEnumerable<string> GetInactiveDirectiveLines(SyntaxNode root)
    {
        var text = root.SyntaxTree.GetText();

        return root.DescendantTrivia()
                   .Where(SyntaxTriviaUtilities.IsInactiveDirective)
                   .Select(directive => text.ToString(text.Lines.GetLineFromPosition(directive.SpanStart).SpanIncludingLineBreak));
    }

    /// <summary>
    /// Determines whether a syntax tree holds a hiding carrier, reusing the verdict for a tree that was asked before
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the tree holds a hiding carrier; otherwise, <see langword="false"/></returns>
    private static bool HoldsHidingCarrier(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        return _hidingCarrierVerdicts.GetValue(syntaxTree,
                                               tree => new StrongBox<bool>(ReihitsuFormatter.HoldsHidingCarrier(tree, cancellationToken))).Value;
    }

    /// <summary>
    /// Determines whether a syntax tree holds a syntax error, for which the formatter returns its input unchanged (FMT-PIPE-005),
    /// reusing the verdict for a tree that was asked before
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <returns><see langword="true"/> if the tree holds a syntax error; otherwise, <see langword="false"/></returns>
    private static bool HasSyntaxErrors(SyntaxTree syntaxTree)
    {
        return _syntaxErrorVerdicts.GetValue(syntaxTree, tree => new StrongBox<bool>(ReihitsuFormatterHelpers.HasSyntaxErrors(tree))).Value;
    }

    /// <summary>
    /// Determines whether a syntax tree holds a tab RH5601 reports, whatever the configuration of the rule, reusing the verdict
    /// for a tree that was asked before
    /// </summary>
    /// <param name="syntaxTree">The syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the tree holds such a tab; otherwise, <see langword="false"/></returns>
    private static bool HoldsReportedTab(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        return _reportedTabVerdicts.GetValue(syntaxTree,
                                             tree =>
                                             {
                                                 var root = tree.GetRoot(cancellationToken);

                                                 return new StrongBox<bool>(FormattingTextAnalysisUtilities.GetReportedTabs(root,
                                                                                                                            tree.GetText(cancellationToken),
                                                                                                                            root.FullSpan,
                                                                                                                            new Lazy<bool>(() => KeepsInactiveDirectives(root)))
                                                                                                           .Any());
                                             }).Value;
    }

    /// <summary>
    /// Leaves out the diagnostics that stand on the line of an inactive directive which the formatter keeps as written, because
    /// it can be text of a string in another build (FMT-PIPE-044): their fix corrects them by changing or removing that line,
    /// so it is not offered (SHARED-FIX-018). Leaves out as well the diagnostics whose position lies in trivia that holds text the
    /// parser skips (SHARED-FIX-021)
    /// </summary>
    /// <param name="document">Document of the diagnostics</param>
    /// <param name="diagnostics">Diagnostics</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The remaining diagnostics</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetDiagnosticsWithFixablePositionAsync(Document document,
                                                                                                 ImmutableArray<Diagnostic> diagnostics,
                                                                                                 CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        return diagnostics.RemoveAll(diagnostic =>
                                     {
                                         var trivia = SyntaxTriviaUtilities.FindTrivia(root, diagnostic.Location.SourceSpan.Start);

                                         return StandsNextToSkippedText(trivia)
                                                || (SyntaxTriviaUtilities.IsInactiveDirective(trivia)
                                                    && KeepsInactiveDirectives(root));
                                     });
    }

    /// <summary>
    /// Gets the first fix the provider registers for a diagnostic, before any fix is withheld for a comment
    /// </summary>
    /// <param name="document">Document of the diagnostic</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The first registered action, or <see langword="null"/> when the provider registers none</returns>
    private async Task<CodeAction> GetFirstActionAsync(Document document, Diagnostic diagnostic, CancellationToken cancellationToken)
    {
        var actions = new List<CodeAction>();

        await RegisterCodeFixesCoreAsync(new CodeFixContext(document,
                                                            diagnostic,
                                                            (action, _) => actions.Add(action),
                                                            cancellationToken)).ConfigureAwait(false);

        return actions.FirstOrDefault();
    }

    /// <summary>
    /// Leaves out the diagnostics whose own fix is withheld because it would change a line on which a comment stands that
    /// RH5104 reports (SHARED-FIX-017). A diagnostic for which the provider registers no fix at all stays, because the Fix All
    /// decides about it itself
    /// </summary>
    /// <param name="document">Document of the diagnostics</param>
    /// <param name="diagnostics">Diagnostics</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The remaining diagnostics</returns>
    private async Task<ImmutableArray<Diagnostic>> GetDiagnosticsWithoutCommentLineChangeAsync(Document document,
                                                                                               ImmutableArray<Diagnostic> diagnostics,
                                                                                               CancellationToken cancellationToken)
    {
        var remaining = ImmutableArray.CreateBuilder<Diagnostic>(diagnostics.Length);

        foreach (var diagnostic in diagnostics)
        {
            var action = await GetFirstActionAsync(document, diagnostic, cancellationToken).ConfigureAwait(false);

            if (action == null
                || await ActionChangesCommentLineAsync(document, action, cancellationToken).ConfigureAwait(false) == false)
            {
                remaining.Add(diagnostic);
            }
        }

        return remaining.ToImmutable();
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    /// <remarks>
    /// Registers nothing in a document that holds a hiding carrier (SHARED-FIX-012), or a tab RH5601 reports, except for the
    /// fix of RH5601 (SHARED-FIX-015), or, for a fix whose result the formatter lays out, in a document with a syntax error
    /// (SHARED-FIX-011). In a document that holds a comment RH5104 reports, a fix is registered only when its result leaves the
    /// lines of these comments as they are, except for the five fixes the comments do not withhold (SHARED-FIX-017). For a
    /// diagnostic on a directive line that no fix may change (SHARED-FIX-018), or whose position lies in trivia that holds text
    /// the parser skips (SHARED-FIX-021), nothing is registered. The diagnostics stay reported
    /// </remarks>
    public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (await MayOfferFixesAsync(context.Document, context.CancellationToken).ConfigureAwait(false) == false)
        {
            return;
        }

        // The diagnostics of one context share one span, so they stand at the same position
        if ((await GetDiagnosticsWithFixablePositionAsync(context.Document,
                                                          context.Diagnostics,
                                                          context.CancellationToken).ConfigureAwait(false)).IsEmpty)
        {
            return;
        }

        if (IsWithheldForCommentsOnChangedLines == false
            || await HoldsReportedCommentAsync(context.Document, context.CancellationToken).ConfigureAwait(false) == false)
        {
            await RegisterCodeFixesCoreAsync(context).ConfigureAwait(false);

            return;
        }

        var registrations = new List<(CodeAction Action, ImmutableArray<Diagnostic> Diagnostics)>();

        await RegisterCodeFixesCoreAsync(new CodeFixContext(context.Document,
                                                            context.Span,
                                                            context.Diagnostics,
                                                            (action, diagnostics) => registrations.Add((action, diagnostics)),
                                                            context.CancellationToken)).ConfigureAwait(false);

        foreach (var (action, diagnostics) in registrations)
        {
            if (await ActionChangesCommentLineAsync(context.Document, action, context.CancellationToken).ConfigureAwait(false) == false)
            {
                context.RegisterCodeFix(action, diagnostics);
            }
        }
    }

    #endregion // CodeFixProvider
}
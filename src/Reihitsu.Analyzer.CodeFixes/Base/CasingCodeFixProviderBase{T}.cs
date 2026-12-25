using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Code fix provider for casing rules
/// </summary>
/// <typeparam name="T">Node type</typeparam>
public abstract class CasingCodeFixProviderBase<T> : ReihitsuCodeFixProviderBase
    where T : SyntaxNode
{
    #region Fields

    /// <summary>
    /// Analyzer of the rule whose diagnostics the provider fixes
    /// </summary>
    private readonly CasingAnalyzerBase _analyzer;

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    private readonly string _diagnosticId;

    /// <summary>
    /// Title
    /// </summary>
    private readonly string _title;

    /// <summary>
    /// Casing conversion
    /// </summary>
    private readonly Func<string, string> _casingConversion;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="analyzer">Analyzer of the rule whose diagnostics the provider fixes; it decides whether the rule accepts a derived name</param>
    /// <param name="title">Title</param>
    /// <param name="casingConversion">Casing conversion</param>
    protected CasingCodeFixProviderBase(CasingAnalyzerBase analyzer, string title, Func<string, string> casingConversion)
    {
        _analyzer = analyzer;
        _diagnosticId = analyzer.SupportedDiagnostics[0].Id;
        _title = title;
        _casingConversion = casingConversion;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Get identifier value text
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns>Identifier value text</returns>
    protected abstract string GetIdentifier(T node);

    /// <summary>
    /// Determines whether a code fix can be safely registered for the specified node
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the code fix can be safely registered; otherwise, <see langword="false"/></returns>
    protected virtual bool CanRegisterCodeFix(T node)
    {
        return true;
    }

    /// <summary>
    /// Gets the declared symbol that the rename should target
    /// </summary>
    /// <param name="model">Semantic model</param>
    /// <param name="node">Node</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The declared symbol when a comprehensive rename of the declaration and all references is supported;
    /// otherwise, <see langword="null"/>
    /// </returns>
    private static ISymbol GetDeclaredSymbol(SemanticModel model, T node, CancellationToken cancellationToken)
    {
        // Tuple elements are intentionally excluded because the renamer does not support them, which means only the
        // declaration could be changed. A query clause that declares no range variable, such as a where clause, has no
        // declared symbol
        return node switch
               {
                   VariableDeclaratorSyntax variableDeclarator => model.GetDeclaredSymbol(variableDeclarator, cancellationToken),
                   MemberDeclarationSyntax memberDeclaration => model.GetDeclaredSymbol(memberDeclaration, cancellationToken),
                   ParameterSyntax parameter => model.GetDeclaredSymbol(parameter, cancellationToken),
                   SingleVariableDesignationSyntax singleVariableDesignation => model.GetDeclaredSymbol(singleVariableDesignation, cancellationToken),
                   ForEachStatementSyntax forEachStatement => model.GetDeclaredSymbol(forEachStatement, cancellationToken),
                   CatchDeclarationSyntax catchDeclaration => model.GetDeclaredSymbol(catchDeclaration, cancellationToken),
                   LocalFunctionStatementSyntax localFunctionStatement => model.GetDeclaredSymbol(localFunctionStatement, cancellationToken),
                   TypeParameterSyntax typeParameter => model.GetDeclaredSymbol(typeParameter, cancellationToken),
                   QueryClauseSyntax queryClause => model.GetDeclaredSymbol(queryClause, cancellationToken),
                   JoinIntoClauseSyntax joinIntoClause => model.GetDeclaredSymbol(joinIntoClause, cancellationToken),
                   QueryContinuationSyntax queryContinuation => model.GetDeclaredSymbol(queryContinuation, cancellationToken),
                   _ => null
               };
    }

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="node">Node</param>
    /// <param name="identifier">The replacement identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Solution"/> with the code fix applied</returns>
    /// <remarks>
    /// The fix is only registered when <see cref="RenameDeclarationAsync"/> finds the rename safe, so the same rename is
    /// applied here. Should it no longer be safe, the solution is left unchanged instead of producing an unsafe or
    /// declaration-only rename
    /// </remarks>
    private static async Task<Solution> ApplyCodeFixAsync(Document document, T node, string identifier, CancellationToken cancellationToken)
    {
        return await RenameDeclarationAsync(document, node, identifier, cancellationToken).ConfigureAwait(false)
                   ?? document.Project.Solution;
    }

    /// <summary>
    /// Gets the diagnostics covered by the requested Document, Project, or Solution Fix All scope
    /// </summary>
    /// <param name="context">Fix All context</param>
    /// <returns>Diagnostics in deterministic project and document order</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetFixAllDiagnosticsAsync(FixAllContext context)
    {
        switch (context.Scope)
        {
            case FixAllScope.Document when context.Document != null:
                {
                    return await context.GetDocumentDiagnosticsAsync(context.Document).ConfigureAwait(false);
                }

            case FixAllScope.Project when context.Project != null:
                {
                    return await context.GetAllDiagnosticsAsync(context.Project).ConfigureAwait(false);
                }

            case FixAllScope.Solution:
                {
                    var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();

                    foreach (var project in context.Solution.Projects)
                    {
                        diagnostics.AddRange(await context.GetAllDiagnosticsAsync(project).ConfigureAwait(false));
                    }

                    return diagnostics.ToImmutable();
                }

            default:
                {
                    return [];
                }
        }
    }

    /// <summary>
    /// Gets a stable project, path, and document key for diagnostic ordering
    /// </summary>
    /// <param name="solution">Solution containing the diagnostic</param>
    /// <param name="sourceTree">Diagnostic source tree</param>
    /// <returns>Stable diagnostic document key</returns>
    private static string GetDocumentSortKey(Solution solution, SyntaxTree sourceTree)
    {
        var document = sourceTree == null
                           ? null
                           : solution.GetDocument(sourceTree);

        return document == null
                   ? string.Empty
                   : $"{document.Project.Name}\0{document.FilePath ?? document.Name}\0{document.Name}";
    }

    /// <summary>
    /// Adds tracking annotations so every declaration can be re-resolved after earlier solution-wide renames
    /// </summary>
    /// <param name="solution">Solution containing the candidates</param>
    /// <param name="candidates">Candidates to annotate</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The annotated solution</returns>
    private static async Task<Solution> AnnotateFixAllCandidatesAsync(Solution solution,
                                                                      ImmutableArray<FixAllCandidate> candidates,
                                                                      CancellationToken cancellationToken)
    {
        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var document = solution.GetDocument(candidate.DocumentId);
            var root = document == null
                           ? null
                           : await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

            if (document == null
                || root == null
                || root.FindNode(candidate.OriginalSpan) is not T node)
            {
                continue;
            }

            solution = document.WithSyntaxRoot(root.ReplaceNode(node, node.WithAdditionalAnnotations(candidate.Annotation))).Project.Solution;
        }

        return solution;
    }

    /// <summary>
    /// Finds candidates with one containing symbol and one normalized target whose renames cannot both be applied
    /// </summary>
    /// <param name="solution">Annotated solution</param>
    /// <param name="candidates">Aggregate rename candidates</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Candidates belonging to conflicting duplicate-target groups</returns>
    private static async Task<ImmutableArray<FixAllCandidate>> GetDuplicateTargetCandidatesAsync(Solution solution,
                                                                                                 ImmutableArray<FixAllCandidate> candidates,
                                                                                                 CancellationToken cancellationToken)
    {
        var duplicateTargetCandidates = ImmutableArray.CreateBuilder<FixAllCandidate>();

        for (var firstIndex = 0; firstIndex < candidates.Length; firstIndex++)
        {
            await AddDuplicateTargetsForCandidateAsync(solution,
                                                       candidates,
                                                       firstIndex,
                                                       duplicateTargetCandidates,
                                                       cancellationToken).ConfigureAwait(false);
        }

        return duplicateTargetCandidates.ToImmutable();
    }

    /// <summary>
    /// Adds every later candidate that conflicts with one candidate's normalized target. Two candidates that are both
    /// withheld are not compared, because neither is renamed anyway
    /// </summary>
    /// <param name="solution">Annotated solution</param>
    /// <param name="candidates">Ordered fix-all candidates</param>
    /// <param name="firstIndex">Index of the candidate to compare</param>
    /// <param name="duplicates">Duplicate target accumulator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A task that completes after all later candidates have been compared</returns>
    private static async Task AddDuplicateTargetsForCandidateAsync(Solution solution,
                                                                   ImmutableArray<FixAllCandidate> candidates,
                                                                   int firstIndex,
                                                                   ImmutableArray<FixAllCandidate>.Builder duplicates,
                                                                   CancellationToken cancellationToken)
    {
        var first = candidates[firstIndex];

        for (var secondIndex = firstIndex + 1; secondIndex < candidates.Length; secondIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var second = candidates[secondIndex];

            if ((first.IsWithheld == false || second.IsWithheld == false)
                && string.Equals(first.Identifier, second.Identifier, StringComparison.Ordinal)
                && SymbolEqualityComparer.Default.Equals(first.ContainingSymbol, second.ContainingSymbol)
                && await CandidatesConflictAsync(solution, first, second, cancellationToken).ConfigureAwait(false))
            {
                AddIfMissing(duplicates, first);
                AddIfMissing(duplicates, second);
            }
        }
    }

    /// <summary>
    /// Adds a candidate when its tracking annotation is not already represented
    /// </summary>
    /// <param name="candidates">Candidate accumulator</param>
    /// <param name="candidate">Candidate to add</param>
    private static void AddIfMissing(ImmutableArray<FixAllCandidate>.Builder candidates, FixAllCandidate candidate)
    {
        if (candidates.Any(existing => existing.Annotation == candidate.Annotation) == false)
        {
            candidates.Add(candidate);
        }
    }

    /// <summary>
    /// Determines whether two candidates with one normalized target conflict when composed. Whether the fix of each may be
    /// offered on its own does not matter, so a withheld candidate conflicts like any other (SHARED-CASING-010)
    /// </summary>
    /// <param name="solution">Annotated solution</param>
    /// <param name="first">First candidate</param>
    /// <param name="second">Second candidate</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when applying both candidates would create a rename conflict; otherwise, <see langword="false"/></returns>
    private static async Task<bool> CandidatesConflictAsync(Solution solution,
                                                            FixAllCandidate first,
                                                            FixAllCandidate second,
                                                            CancellationToken cancellationToken)
    {
        var firstRenamedSolution = await RenameWithoutConflictAsync(solution,
                                                                    first.DocumentId,
                                                                    first.Annotation,
                                                                    first.Identifier,
                                                                    cancellationToken).ConfigureAwait(false);

        return firstRenamedSolution != null
               && await RenameWithoutConflictAsync(firstRenamedSolution,
                                                   second.DocumentId,
                                                   second.Annotation,
                                                   second.Identifier,
                                                   cancellationToken).ConfigureAwait(false) == null;
    }

    /// <summary>
    /// Renames a declaration and every reference to it when the rename is safe, as <see cref="RenameWithoutConflictAsync"/> decides it,
    /// and changes no document that holds code another build configuration hides (SHARED-FIX-012)
    /// </summary>
    /// <param name="document">Document containing the declaration</param>
    /// <param name="node">Declaration node to rename</param>
    /// <param name="identifier">Proposed replacement identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The renamed solution when the rename may be offered; otherwise, <see langword="null"/></returns>
    private static async Task<Solution> RenameDeclarationAsync(Document document, T node, string identifier, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return null;
        }

        var annotation = new SyntaxAnnotation(nameof(RenameDeclarationAsync));
        var annotatedSolution = document.WithSyntaxRoot(root.ReplaceNode(node, node.WithAdditionalAnnotations(annotation))).Project.Solution;

        return await RenameOutsideHiddenCodeAsync(annotatedSolution,
                                                  document.Id,
                                                  annotation,
                                                  identifier,
                                                  cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the rename of a declaration alone would change a line of its document on which a comment stands that
    /// RH5104 reports (SHARED-FIX-017). The rename is applied only when the document holds such a comment
    /// </summary>
    /// <param name="document">Document containing the declaration</param>
    /// <param name="node">Declaration node to rename</param>
    /// <param name="identifier">Proposed replacement identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the rename may be offered but for such a comment; otherwise, <see langword="false"/></returns>
    private static async Task<bool> RenameChangesCommentLineAsync(Document document, T node, string identifier, CancellationToken cancellationToken)
    {
        return await HoldsReportedCommentAsync(document, cancellationToken).ConfigureAwait(false)
               && await RenameDeclarationAsync(document, node, identifier, cancellationToken).ConfigureAwait(false) is { } renamedSolution
               && await ChangesCommentLineAsync(document, renamedSolution, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies a rename only when it is safe, as <see cref="RenameWithoutConflictAsync"/> decides it, and changes no document
    /// that holds code another build configuration hides (SHARED-FIX-012)
    /// </summary>
    /// <param name="solution">Solution containing the declaration</param>
    /// <param name="documentId">Declaration document</param>
    /// <param name="annotation">Declaration tracking annotation</param>
    /// <param name="identifier">Proposed replacement identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The renamed solution when the rename may be offered; otherwise, <see langword="null"/></returns>
    private static async Task<Solution> RenameOutsideHiddenCodeAsync(Solution solution,
                                                                     DocumentId documentId,
                                                                     SyntaxAnnotation annotation,
                                                                     string identifier,
                                                                     CancellationToken cancellationToken)
    {
        var renamedSolution = await RenameWithoutConflictAsync(solution,
                                                               documentId,
                                                               annotation,
                                                               identifier,
                                                               cancellationToken).ConfigureAwait(false);

        return renamedSolution == null
               || await CasingRenameSafetyUtilities.ChangesDocumentWithHidingCarrierAsync(solution, renamedSolution, cancellationToken)
                                                   .ConfigureAwait(false)
                   ? null
                   : renamedSolution;
    }

    /// <summary>
    /// Applies a rename, with the name of every anonymous object member that takes its name from a renamed reference
    /// written explicitly (SHARED-CASING-015), only when it is safe: no method name the compiler looks up implicitly, no namespace member
    /// collision, no name in excluded code or in a caller-argument expression attribute, no Roslyn conflict annotation,
    /// no new name written where it is a keyword, no rewritten or rebound reference to a symbol outside the rename
    /// cascade, no reference of the cascade rewritten beyond its name, no new name that a member of an interface in the
    /// type hierarchy of a cascade property, event, or ordinary method has, no changed native entry point, no added
    /// compile error, and no change to the properties the compiler declares for positional record parameters
    /// </summary>
    /// <param name="solution">Solution containing the declaration</param>
    /// <param name="documentId">Declaration document</param>
    /// <param name="annotation">Declaration tracking annotation</param>
    /// <param name="identifier">Proposed replacement identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The renamed solution when it is safe; otherwise, <see langword="null"/></returns>
    /// <remarks>
    /// The checks that depend on what the rename reaches take it from <see cref="CasingRenameSafetyUtilities.GetRenameCascadeAsync"/>: the interface
    /// members in the type hierarchy of every cascade property, event, and ordinary method, the native entry points of every
    /// cascade member, the caller-argument expression attributes of every parameter list that
    /// declares a cascade parameter, the changes the renamer makes, which may lie only on identifiers that carry an
    /// old name, and the excluded code of every document that can refer to one, each searched for the new name and for
    /// the old names that the cascade before and after the rename gives. The compile
    /// error and positional property checks inspect every document of every project the rename changes or that depends
    /// on one of them. Whether a changed document holds code another build configuration hides is not checked here, because
    /// it says nothing about a conflict; <see cref="RenameOutsideHiddenCodeAsync"/> adds that check for a rename that is applied
    /// </remarks>
    private static async Task<Solution> RenameWithoutConflictAsync(Solution solution,
                                                                   DocumentId documentId,
                                                                   SyntaxAnnotation annotation,
                                                                   string identifier,
                                                                   CancellationToken cancellationToken)
    {
        var prepared = await PrepareNamedRenameAsync(solution,
                                                     documentId,
                                                     annotation,
                                                     identifier,
                                                     cancellationToken).ConfigureAwait(false);

        if (prepared == null)
        {
            return null;
        }

        var namedSolution = prepared.Value.Solution;

        // A new name that a member of an interface in the type hierarchy of a cascade property, event, or ordinary method
        // has may change which member implements it, which a rename may not do (SHARED-CASING-009)
        if (await CasingRenameSafetyUtilities.HasInterfaceMemberOfNameInHierarchyAsync(namedSolution,
                                                                                       prepared.Value.Cascade,
                                                                                       identifier,
                                                                                       cancellationToken)
                                             .ConfigureAwait(false))
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        var renamedSolution = await Renamer.RenameSymbolAsync(namedSolution,
                                                              prepared.Value.Symbol,
                                                              default,
                                                              identifier,
                                                              cancellationToken)
                                           .ConfigureAwait(false);

        // A new name that the rename writes where it is a keyword, with the verbatim prefix or without it, only looks
        // corrected or does not compile (SHARED-CASING-013)
        if (await CasingRenamedCodeUtilities.HasConflictAnnotationsAsync(namedSolution, renamedSolution, cancellationToken).ConfigureAwait(false)
            || await CasingRenamedCodeUtilities.WritesNameAsKeywordAsync(namedSolution, renamedSolution, identifier, cancellationToken)
                                               .ConfigureAwait(false))
        {
            return null;
        }

        var renamedDeclaration = await ResolveRenameDeclarationAsync(renamedSolution,
                                                                     documentId,
                                                                     annotation,
                                                                     cancellationToken).ConfigureAwait(false);

        if (renamedDeclaration == null)
        {
            return null;
        }

        return await CasingRenameSafetyUtilities.KeepsOtherCodeAsync(namedSolution,
                                                                     renamedSolution,
                                                                     (prepared.Value.Symbol, prepared.Value.Cascade),
                                                                     renamedDeclaration.Value.Symbol,
                                                                     identifier,
                                                                     cancellationToken).ConfigureAwait(false)
                   ? renamedSolution
                   : null;
    }

    /// <summary>
    /// Writes the name of every anonymous object member that takes its name from a reference of the rename explicitly
    /// (SHARED-CASING-015), then resolves the declaration's symbol and its rename cascade in the solution with the names
    /// written, as <see cref="PrepareRenameAsync"/> does
    /// </summary>
    /// <param name="solution">Annotated solution</param>
    /// <param name="documentId">Document containing the declaration</param>
    /// <param name="annotation">Declaration tracking annotation</param>
    /// <param name="identifier">Proposed identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The solution with the member names written, which every check of the rename compares against, the symbol to
    /// rename, and its rename cascade; or <see langword="null"/> when the rename is unsafe
    /// </returns>
    private static async Task<(Solution Solution, ISymbol Symbol, ImmutableArray<ISymbol> Cascade)?> PrepareNamedRenameAsync(Solution solution,
                                                                                                                             DocumentId documentId,
                                                                                                                             SyntaxAnnotation annotation,
                                                                                                                             string identifier,
                                                                                                                             CancellationToken cancellationToken)
    {
        var prepared = await PrepareRenameAsync(solution, documentId, annotation, identifier, cancellationToken).ConfigureAwait(false);

        if (prepared == null)
        {
            return null;
        }

        var namedSolution = await CasingAnonymousMemberUtilities.NameAnonymousObjectMembersAsync(solution, prepared.Value.Symbol, cancellationToken)
                                                                .ConfigureAwait(false);

        if (namedSolution != solution)
        {
            prepared = await PrepareRenameAsync(namedSolution, documentId, annotation, identifier, cancellationToken).ConfigureAwait(false);
        }

        return prepared == null
                   ? null
                   : (namedSolution, prepared.Value.Symbol, prepared.Value.Cascade);
    }

    /// <summary>
    /// Resolves the declaration's symbol and its rename cascade and rejects the renames that are unsafe before the
    /// renamer runs
    /// </summary>
    /// <param name="solution">Annotated solution</param>
    /// <param name="documentId">Document containing the declaration</param>
    /// <param name="annotation">Declaration tracking annotation</param>
    /// <param name="identifier">Proposed identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The symbol to rename and its rename cascade, or <see langword="null"/> when the rename is unsafe</returns>
    private static async Task<(ISymbol Symbol, ImmutableArray<ISymbol> Cascade)?> PrepareRenameAsync(Solution solution,
                                                                                                     DocumentId documentId,
                                                                                                     SyntaxAnnotation annotation,
                                                                                                     string identifier,
                                                                                                     CancellationToken cancellationToken)
    {
        var resolved = await ResolveRenameDeclarationAsync(solution, documentId, annotation, cancellationToken).ConfigureAwait(false);

        if (resolved == null)
        {
            return null;
        }

        var declaredSymbol = resolved.Value.Symbol;

        if (CasingRenameSafetyUtilities.IsCompilerLookupMethodRename(declaredSymbol, identifier)
            || CasingRenameSafetyUtilities.HasNamespaceCollision(declaredSymbol, identifier, cancellationToken))
        {
            return null;
        }

        var cascade = await CasingRenameSafetyUtilities.GetRenameCascadeAsync(solution, declaredSymbol, cancellationToken).ConfigureAwait(false);

        return (declaredSymbol, cascade);
    }

    /// <summary>
    /// Resolves an annotated declaration and its symbol in a solution
    /// </summary>
    /// <param name="solution">Solution containing the declaration</param>
    /// <param name="documentId">Document containing the declaration</param>
    /// <param name="annotation">Declaration tracking annotation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The declaration and symbol, or <see langword="null"/> when either cannot be resolved</returns>
    private static async Task<(T Node, ISymbol Symbol)?> ResolveRenameDeclarationAsync(Solution solution,
                                                                                       DocumentId documentId,
                                                                                       SyntaxAnnotation annotation,
                                                                                       CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId);
        var root = document == null
                       ? null
                       : await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var model = document == null
                        ? null
                        : await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var node = root?.GetAnnotatedNodes(annotation).OfType<T>().SingleOrDefault();
        var symbol = model == null || node == null
                         ? null
                         : GetDeclaredSymbol(model, node, cancellationToken);

        return node == null || symbol == null
                   ? null
                   : (node, symbol);
    }

    /// <summary>
    /// Tries to compute a valid replacement identifier for the specified node
    /// </summary>
    /// <param name="node">Node</param>
    /// <param name="identifier">The computed replacement identifier when the conversion succeeds</param>
    /// <returns>
    /// <see langword="true"/> if the conversion produced a valid identifier that differs from the original and that the
    /// rule accepts; otherwise, <see langword="false"/>
    /// </returns>
    private bool TryGetFixedIdentifier(T node, out string identifier)
    {
        identifier = null;

        string original;

        try
        {
            original = GetIdentifier(node);
            identifier = _casingConversion(original);
        }
        catch (Exception)
        {
            // A defective conversion must never surface as an unhandled exception inside the code action
            return false;
        }

        // The conversion has to yield a valid, non-empty identifier that actually changes the original name, and the rule
        // must accept it. Otherwise there is nothing to fix (for example letterless names such as "_" or "__"), or the
        // fix would leave a name the same rule still reports (for example "_1st" for "__1st", or "I_" for an interface
        // named "_"), which one application does not correct
        return string.IsNullOrEmpty(identifier) == false
               && string.Equals(identifier, original, StringComparison.Ordinal) == false
               && SyntaxFacts.IsValidIdentifier(identifier)
               && _analyzer.IsValidName(identifier);
    }

    /// <summary>
    /// Applies every safe aggregate rename while refusing withheld candidates and candidates that share a conflicting
    /// normalized target, whether or not another candidate of their group is withheld (SHARED-CASING-010)
    /// </summary>
    /// <param name="context">Fix All context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The solution containing every safe aggregate rename</returns>
    private async Task<Solution> ApplyFixAllAsync(FixAllContext context, CancellationToken cancellationToken)
    {
        var solution = context.Solution;
        var diagnostics = await GetFixAllDiagnosticsAsync(context).ConfigureAwait(false);
        var candidates = await GetFixAllCandidatesAsync(solution, diagnostics, cancellationToken).ConfigureAwait(false);

        if (candidates.All(static candidate => candidate.IsWithheld))
        {
            return solution;
        }

        solution = await AnnotateFixAllCandidatesAsync(solution, candidates, cancellationToken).ConfigureAwait(false);

        var duplicateTargetCandidates = await GetDuplicateTargetCandidatesAsync(solution, candidates, cancellationToken).ConfigureAwait(false);

        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (candidate.IsWithheld
                || duplicateTargetCandidates.Any(duplicate => duplicate.Annotation == candidate.Annotation))
            {
                continue;
            }

            var resolvedCandidate = await ResolveRenameDeclarationAsync(solution,
                                                                        candidate.DocumentId,
                                                                        candidate.Annotation,
                                                                        cancellationToken).ConfigureAwait(false);

            if (resolvedCandidate == null
                || CanRegisterCodeFix(resolvedCandidate.Value.Node) == false
                || TryGetFixedIdentifier(resolvedCandidate.Value.Node, out var identifier) == false
                || string.Equals(identifier, candidate.Identifier, StringComparison.Ordinal) == false)
            {
                continue;
            }

            var renamedSolution = await RenameOutsideHiddenCodeAsync(solution,
                                                                     candidate.DocumentId,
                                                                     candidate.Annotation,
                                                                     identifier,
                                                                     cancellationToken).ConfigureAwait(false);

            if (renamedSolution != null)
            {
                solution = renamedSolution;
            }
        }

        return solution;
    }

    /// <summary>
    /// Resolves aggregate diagnostics to supported declarations and their proposed identifiers. A diagnostic whose document
    /// lets no fix be offered, such as one that holds a tab RH5601 reports (SHARED-FIX-015), or whose own fix would change a
    /// line on which a comment stands that RH5104 reports (SHARED-FIX-017), gives a withheld candidate
    /// </summary>
    /// <param name="solution">Solution containing the diagnostics</param>
    /// <param name="diagnostics">Diagnostics to resolve</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Supported aggregate rename candidates in deterministic order</returns>
    private async Task<ImmutableArray<FixAllCandidate>> GetFixAllCandidatesAsync(Solution solution,
                                                                                 ImmutableArray<Diagnostic> diagnostics,
                                                                                 CancellationToken cancellationToken)
    {
        var candidates = ImmutableArray.CreateBuilder<FixAllCandidate>();
        var orderedLocations = diagnostics.Where(static diagnostic => diagnostic.Location.IsInSource)
                                          .Select(static diagnostic => diagnostic.Location)
                                          .OrderBy(location => GetDocumentSortKey(solution, location.SourceTree), StringComparer.Ordinal)
                                          .ThenBy(static location => location.SourceSpan.Start)
                                          .ThenBy(static location => location.SourceSpan.Length);

        foreach (var location in orderedLocations)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var sourceTree = location.SourceTree;
            var document = sourceTree == null
                               ? null
                               : solution.GetDocument(sourceTree);
            var root = document == null
                           ? null
                           : await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var model = document == null
                            ? null
                            : await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

            if (document == null
                || root == null
                || model == null
                || root.FindNode(location.SourceSpan) is not T node
                || CanRegisterCodeFix(node) == false
                || TryGetFixedIdentifier(node, out var identifier) == false)
            {
                continue;
            }

            var declaredSymbol = GetDeclaredSymbol(model, node, cancellationToken);

            if (declaredSymbol != null)
            {
                var isWithheld = await MayOfferFixesAsync(document, cancellationToken).ConfigureAwait(false) == false
                                 || await RenameChangesCommentLineAsync(document, node, identifier, cancellationToken).ConfigureAwait(false);

                candidates.Add(new FixAllCandidate(document.Id,
                                                   location.SourceSpan,
                                                   new SyntaxAnnotation(nameof(FixAllCandidate),
                                                                        candidates.Count.ToString(CultureInfo.InvariantCulture)),
                                                   identifier,
                                                   declaredSymbol.ContainingSymbol,
                                                   isWithheld));
            }
        }

        return candidates.ToImmutable();
    }

    #endregion // Methods

    #region Types

    /// <summary>
    /// Immutable aggregate rename candidate
    /// </summary>
#pragma warning disable RH2104 // The immutable candidate is private to the shared casing policy owner by design
    private readonly struct FixAllCandidate
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="documentId">Declaration document</param>
        /// <param name="originalSpan">Original diagnostic span</param>
        /// <param name="annotation">Tracking annotation</param>
        /// <param name="identifier">Proposed identifier</param>
        /// <param name="containingSymbol">Symbol containing the declaration</param>
        /// <param name="isWithheld">Whether the text of the declaration document withholds the fix</param>
        public FixAllCandidate(DocumentId documentId,
                               TextSpan originalSpan,
                               SyntaxAnnotation annotation,
                               string identifier,
                               ISymbol containingSymbol,
                               bool isWithheld)
        {
            DocumentId = documentId;
            OriginalSpan = originalSpan;
            Annotation = annotation;
            Identifier = identifier;
            ContainingSymbol = containingSymbol;
            IsWithheld = isWithheld;
        }

        /// <summary>
        /// Declaration document
        /// </summary>
        public DocumentId DocumentId { get; }

        /// <summary>
        /// Original diagnostic span
        /// </summary>
        public TextSpan OriginalSpan { get; }

        /// <summary>
        /// Tracking annotation
        /// </summary>
        public SyntaxAnnotation Annotation { get; }

        /// <summary>
        /// Proposed identifier
        /// </summary>
        public string Identifier { get; }

        /// <summary>
        /// Symbol containing the declaration; candidates with one target are checked against each other only when they
        /// share it
        /// </summary>
        public ISymbol ContainingSymbol { get; }

        /// <summary>
        /// Does the text of the declaration document withhold the fix, so that the candidate is never renamed and only blocks the
        /// candidates it conflicts with?
        /// </summary>
        public bool IsWithheld { get; }
    }
#pragma warning restore RH2104

#pragma warning disable RH2101 // The provider is private to the shared casing policy owner by design

    /// <summary>
    /// Fix All provider that composes casing renames against an evolving solution
    /// </summary>
    private sealed class CasingFixAllProvider : FixAllProvider
    {
        #region FixAllProvider

        /// <inheritdoc/>
        public override IEnumerable<FixAllScope> GetSupportedFixAllScopes()
        {
            return [FixAllScope.Document, FixAllScope.Project, FixAllScope.Solution];
        }

        /// <inheritdoc/>
        public override Task<CodeAction> GetFixAsync(FixAllContext fixAllContext)
        {
            if (fixAllContext.CodeFixProvider is not CasingCodeFixProviderBase<T> provider)
            {
                return Task.FromResult<CodeAction>(null);
            }

            var equivalenceKey = fixAllContext.CodeActionEquivalenceKey ?? provider.GetType().Name;
            var action = CodeAction.Create(provider._title,
                                           cancellationToken => provider.ApplyFixAllAsync(fixAllContext.WithCancellationToken(cancellationToken),
                                                                                          cancellationToken),
                                           equivalenceKey);

            return Task.FromResult(action);
        }

        #endregion // FixAllProvider
    }
#pragma warning restore RH2101

    #endregion // Types

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return new CasingFixAllProvider();
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            var model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

            foreach (var diagnostic in context.Diagnostics)
            {
                var diagnosticSpan = diagnostic.Location.SourceSpan;

                // The fix is only offered when the declared symbol resolves, so the rename covers the declaration and
                // every reference. A declaration-only rename would leave references stale and produce non-compiling code
                if (model == null
                    || root.FindNode(diagnosticSpan) is not T node
                    || CanRegisterCodeFix(node) == false
                    || TryGetFixedIdentifier(node, out var identifier) == false)
                {
                    continue;
                }

                var declaredSymbol = GetDeclaredSymbol(model, node, context.CancellationToken);

                if (declaredSymbol != null
                    && await RenameDeclarationAsync(context.Document, node, identifier, context.CancellationToken).ConfigureAwait(false) != null)
                {
                    context.RegisterCodeFix(CodeAction.Create(_title,
                                                              cancellationToken => ApplyCodeFixAsync(context.Document,
                                                                                                     node,
                                                                                                     identifier,
                                                                                                     cancellationToken),
                                                              GetType().Name),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}
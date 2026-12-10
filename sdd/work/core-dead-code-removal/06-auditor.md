Role: auditor
Commit: 5c84b83617a5bb02b7bb54fe76bd2e93f6fed372
Verdict: #1475: pass; #1740: pass

My prompt named no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## thoenissen/Reihitsu#1475

### Scope
Full audit. Head 5c84b83617a5bb02b7bb54fe76bd2e93f6fed372, base `origin/main` 29cc7289901d2a032ab268ec7ecadc47e109711d (`git ls-remote` matches the prompt; `git merge-base --is-ancestor` confirms it is merged). The diff in `src/` and `tests/` for this issue is the deletion of `DocumentationCommentUtilities.ShiftContinuationExteriorMarkers` (19 lines) and its test `ShiftContinuationExteriorMarkersAppliesColumnOffset` (13 lines), as 02 and 03 describe.

Requirements of the issue (read through `gh api`): the method and its test are gone (diff); no caller remains (`rg -n 'ShiftContinuation' --glob '!sdd/work/**' .` finds nothing, no string, `nameof`, or reflection use; no public-API snapshot file exists); every test project passes (whole-solution Debug and Release builds clean per 03 and 04; the default test set is the validator's). No spec or rule page names the member.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

### Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption; it only deletes an uncalled method._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Rewriting continuation `///` markers | `DocumentationCommentUtilities.RewriteContinuationExteriorMarkers` and `CreateExteriorTrivia` (private), reached only through `AlignContinuationExteriorMarkers`; its one production caller is `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/IndentationRewriter.cs:161`. `rg 'Exterior' src/Reihitsu.Formatter src/Reihitsu.Analyzer.CodeFixes` finds no private copy of a relative shift | One owner; the deletion removes an uncalled entry point and adds none |

### Assertion adequacy
_N/A — no test is added or changed for this issue; the one deleted test had no `[Requirement]` tag. The shared private path stays covered by `AlignContinuationExteriorMarkersUsesRequestedColumn` (`tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.cs:244`), unchanged._

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None_ beyond those in `00-lead.md`.

## thoenissen/Reihitsu#1740

### Scope
Full audit, same head and base as above. The diff for this issue deletes `UsingDirectiveOrderingUtilities.OrderUsings` and the private `OrderSubset` (55 lines), deletes the tests `OrderUsingsOrdersAliasesByTargetRootNamespace` and `OrderUsingsKeepsCommentWithItsDirective` with their fields `_aliasTargetRootOrder` and `_commentDirectiveOrder`, and retargets `UsingHelpersReorderCompilationUnitAndNamespaceUsings` from `OrderUsings` to `ComputeCanonicalOrder`, as 02 and 03 describe.

Requirements of the issue: no caller exists (`rg -n 'OrderUsings\b|OrderSubset' --glob '!sdd/work/**' .` finds nothing across analyzers, code fixes, formatter, CLI, playground, tooling, tests, specs, docs); the method and the tests that exist only for it are gone; the order they asserted stays covered through members production code calls — checked each:
- alias by target root: `ComputeCanonicalOrderOrdersAliasesByTargetRootNamespace` (`UsingDirectiveOrderingUtilitiesTests.cs:341`) asserts the same property (alias-name order inverse to target-root order) on `ComputeCanonicalOrder`; RH7207 `AliasUsingsAreGroupedByRootNamespace` (`tests/Reihitsu.Analyzer.Test/Formatting/RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.cs:686`) on the production path.
- comment travels with its directive: the deleted test asserted `OrderSubset`'s own guard, which goes with it; the production path is pinned by RH7207 `CodeFixPreservesAttachedCommentWhenReordering` (same file, line 558). Its plain alphabetical order is pinned throughout the Core and RH7203/RH7207 tests.
- mixed block order and namespace scope: kept by the retargeted test, plus `ComputeCanonicalOrderPlacesEveryGlobalUsingBeforeEveryLocalUsing` (line 261), RH7207 `GlobalDirectivesComeFirst` (1658), `RegularThenStaticThenAliasDirectives` (1694), `FileScopedNamespaceUsingGroupsAreReportedAndFixed` (828).

The build and Core tests pass per 03 and 04. `IsGlobalUsing`, `GetUsingDirectiveGroup`, `SyntaxTriviaUtilities.IsCommentTrivia`, and every `using` of the file keep callers (RH7201–RH7206 analyzers, line 195); the shared spec (`sdd/specs/shared/using-directive-ordering.md`) states no Core-level positional trivia reassignment, so no requirement lost an implementation.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

### Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption. It deletes `OrderSubset`'s comment guard together with the only code it guarded._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Canonical using order | `UsingDirectiveOrderingUtilities.ComputeCanonicalOrder` (`src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs:230`); `UsingGrouping.ComputeCanonicalOrder` (`src/Reihitsu.Formatter/Pipeline/UsingDirectives/Utilities/UsingGrouping.cs:37`) only delegates to it; consumers RH7207 analyzer and `UsingDirectiveOrderingRewriter.cs:84` | One owner, unchanged |
| Which leading trivia travels with a reordered directive | Formatter `UsingDirectiveOrderingPhase` / `UsingDirectiveOrderingRewriter`; the second, unreached statement in `OrderSubset` is deleted | The diff reduces two owners to one |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UsingDirectiveOrderingUtilitiesTests.UsingHelpersReorderCompilationUnitAndNamespaceUsings` (retargeted) | `GetUsings` reads the directives of a compilation unit and of a file-scoped namespace, `ComputeCanonicalOrder` orders them global, System, other, static, alias, and `WithUsings` writes a list back onto the namespace | A `GetUsings` that returned an empty or wrong list, a wrong canonical order, or a `WithUsings` that ignored its argument (namespace would stay `Zeta, System`) each fails one of the two exact `AreSequenceEqual` assertions | plain MSTest, exact sequence of `ToString()` | Adequate; its summary still describes it. Expected arrays are unchanged from `main`, and the values are Core-internal, not a visible surface |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The deletion removes a second statement of the trivia-travel decision; no shared decision is left with two owners.

### Hints
_None._

### Follow-up candidates
_None_ beyond those in `00-lead.md`.

## Whole run

### State
`git rev-parse HEAD` = 5c84b83617a5bb02b7bb54fe76bd2e93f6fed372, working tree clean; `origin/main` = 29cc7289901d2a032ab268ec7ecadc47e109711d and is an ancestor of HEAD. Non-`sdd/work` paths in `git diff 29cc728...HEAD`: exactly the four files above, 0 insertions in `src/`. Both production files keep their end-of-file state from `main` (no trailing newline, as before).

### Checks
1. Specs: no spec covers the members; every issue requirement is addressed (per issue above).
2. Failure classes: walked; all dismissed below.
3. Classes: no defect confirmed. The class "public Core member with no production caller" is already enumerated by the skeptic as the lead's follow-up candidate.
4. Guard scope: no guard added or changed.
5. Policy ownership: tables above.
6. Assertion adequacy: table above; deleted tests carried no `[Requirement]` tag, so `RequirementCoverageTests` loses no covering test.
7. Code quality: pure deletion; no remaining code is coupled to the deleted members; every remaining `using` and private helper has a caller.
8. Comments: `rg -i 'shift|offset'` in `DocumentationCommentUtilities.cs` and `rg -i 'positional|subset|OrderUsing'` in the using utilities and their tests find nothing stale; no `TODO`, no commented-out code, no tracker number.
9. Scope: only the four files named by the issues plus this run's `sdd/work/`; the spec checker's `scripts/lane-check.sh bug-fix` confirmed the lane.
10. Visible output: no test of a visible surface is added or changed; no rule page changed.
11. Cost of special cases: the diff adds no production code.
12. Structure: none.

### Failure classes dismissed
- FC-001, FC-002, FC-003, FC-016, FC-044 — no predicate or guard is added, narrowed, or moved; the only guard touched (`OrderSubset`'s comment check) is deleted with the code it guarded, which no caller reached.
- FC-015 — checked, not dismissed blindly: see *Policy ownership*; the change removes a second owner and adds none.
- FC-004, FC-005, FC-019, FC-020, FC-021 and the matrices *Trivia in a gap*, *Both sides of a removed token*, *A directive in the span an ordering fix moves*, *Documentation-comment ownership* — no reachable edit moves, joins, or deletes tokens or trivia; the RH72xx fixes and the formatter's using phase do not change and never called `OrderUsings`; the formatter's doc-comment indentation calls `AlignContinuationExteriorMarkers`, not the deleted shift.
- FC-006, FC-022–FC-027, FC-029, FC-036, FC-045 and the matrices *Parents of the handled node*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type and declared type*, *What stands in front of an anchor token* — no rewrite, rename of a reachable symbol, or type-based decision changes. The removed public names have no reflection, `nameof`, or serialization use (`rg` above).
- FC-007, FC-008, FC-009, FC-018, FC-030 — no code fix changes.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028 and *Tab width across formatter phases* — no formatter phase or analyzer changes.
- FC-038–FC-043 — no unsupported-shape precheck, guard, or spec clause is touched.
- FC-046 and *Cost on the analyzer path* — nothing added on the analyzer path.
- FC-017 — see *Assertion adequacy*.
- FC-031 — checked: no stale summary or inline comment remains (check 8).
- FC-032 — no compiled change on a surface whose results feed analyzer tests; the validator runs the default set on this head.
- FC-033, FC-034, FC-035 — no reproduction or new expected value; the retargeted test's expected arrays are unchanged from `main`.
- FC-037 — the change is not claimed text-only.

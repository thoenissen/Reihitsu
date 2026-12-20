Role: auditor
Commit: 5336323a44fe020bd3c39c0e74b9ba0f6ac7f8de
Verdict: pass

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

Repair delta of repair round 1, head `5336323a44fe020bd3c39c0e74b9ba0f6ac7f8de` against the previously audited `0950c33a22a57205184bfb0618e2b187663d70fb`; base `origin/main` `681eb32c2a25c6f0650c016882e94a6d05779b12`.

State check:
- The checkout is the head SHA; the working tree is clean.
- `git ls-remote origin refs/heads/main` gives `681eb32c…`, and `git merge-base --is-ancestor` confirms that it is merged. No merge since the first audit.
- `git diff --stat 0950c33a 5336323a`: two test files (`tests/Reihitsu.ArchitectureTests/Analyzer/CodeFixMaximumLineLengthTests.cs`, `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterMaximumLineLengthTests.cs`) and handovers 00, 11–14. This matches handovers 12–14. No production file, spec, change doc, or rule page changed, so the scope did not grow and the first audit's evidence for everything else stays byte-identical.

Status of the previous audit's items:
- **#1 (medium, FMT-PIPE-040 test coverage of `FormatNodeInDocumentWithContextAsync`): closed.** I traced the three new rows against `ReihitsuFormatter.cs` l. 261–311 and `ReihitsuFormatter.SplitField.cs` l. 150–235:
  - `SplitFieldOnItsOwnLine`: target index 0, so `MayShareLineWithPrecedingMember` is false and only the first `FormatContext` runs (1 run).
  - `SplitFieldBehindAMember`: a preceding member on the line, and the first layout does not start the field's line, so the second `FormatContext` (l. 208) runs too (2 runs).
  - `TargetIsTheContext`: the `targetNode == contextNode` delegation to `FormatNodeInDocumentAsync` (1 run).

  Each row asserts the number of distinct contexts, which proves that every run was observed, and that each context carries 40 (or 150 with no length). It also asserts `SplitsFieldDeclaration`, no `Unsupported`, and the split fields in the output, which proves that the path was taken. Handover 12 records a mutation of the second `FormatContext` and of the delegation to 150 that failed the matching rows. Every member of FMT-PIPE-040's context paths is now observed.
- **Hint 1 (case order of `Error:` lines): closed.** The maintainer decided it in batch 5, answer A (ordinal), which `ProblemsOfSeveralConfigurationFilesAreWrittenInOrdinalPathOrder` asserts.
- **Hint 2 (the code-fix scan could skip an unbound call): closed.** The test now asserts that the scanned compilation has no errors, so every call binds. It also asserts that the checked call count is at least the syntactic count of `ReihitsuFormatter.<entry point>(…)` calls. The `is A or B` pattern in `CountCallsWrittenOnTheFormatter` binds as one pattern, as intended. `IsGreaterThanOrEqualTo(writtenCallCount, callCount)` reads lower bound first, as the neighbouring `IsGreaterThan(0, …)` does. The compilation is named `Reihitsu.Analyzer.CodeFixes`, so `InternalsVisibleTo` applies.
- **Hint 3 (`ObserveContexts` seam): unchanged.** It is recorded only; the repair does not touch it.

I re-ran no test. The repair added no production condition. Handover 12's focused results (formatter class 31/31, architecture 331/331) and the cleaner's build in 13 stand, and no finding depends on a run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding in the repair delta._

## Guard scope
_N/A — the repair adds or changes no production predicate, guard, or exemption. The test-side syntactic counter in `CountCallsWrittenOnTheFormatter` is a lower bound for the semantic `CheckName` scan: the receiver is `ReihitsuFormatter` or `<x>.ReihitsuFormatter`, and the name is one of `_entryPointNames`. Every call it counts also binds to `Reihitsu.Formatter.ReihitsuFormatter`, which the new no-errors assertion makes certain in this project, so the two spans agree. The guards in 11 are unchanged._

## Policy ownership
_N/A — no policy moved. The owners in 11 are unchanged, and the repair adds test code only._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ReihitsuFormatterMaximumLineLengthTests.EveryPathOfTheContextEntryPointPassesTheCallersMaximumLineLength` (3 rows) | On the split-field path (one and two `FormatContext` runs) and the `target == context` delegation, every context carries the caller's 40 | A context with another value; a missing run (distinct count); the path not taken (no split in output, `SplitsFieldDeclaration` false) | `FormattingPipeline.ObserveContexts`, `Assert.HasCount` on reference-distinct contexts, `TrueForAll` | adequate; a mutation to 150 fails it (12) |
| `…EveryPathOfTheContextEntryPointWithoutMaximumLineLengthPassesTheDefault` (3 rows) | The same paths carry 150 when no length is passed | A context with another value; a missing run | same | adequate |
| `CodeFixMaximumLineLengthTests.EveryCodeFixCallOfANodeLevelEntryPointPassesTheLargestMaximumLineLength` (strengthened) | Every call of the three entry points in the code-fix project binds and passes `int.MaxValue` | A compile error (unbound receiver); fewer checked calls than written calls; a violation | Semantic scan, error list, syntactic floor | adequate; an unbound receiver fails it (12) |

## Failure classes dismissed
- FC-016: closed by the new rows. Every context-building path of `FormatNodeInDocumentWithContextAsync` is observed. The other entry points are as in 11.
- FC-017: see *Assertion adequacy*.
- FC-031: the new summaries and the constants' docs describe the code they sit on. The summary of the strengthened test still states its invariant. No `TODO`, no commented-out code, no tracker number.
- FC-032: no compiled production change since the cleaner's build in 13.
- Every other class: the repair is test-only and changes no production behavior. The dismissals of 11 stand unchanged.

Check 9: the repair stays within worklist items 1 and 2. Check 10: the repair adds no visible-output expectation. Check 11: no production code added.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._ The candidates in `00-lead.md` stand.

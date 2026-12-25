Role: auditor
Commit: 23fe80c412cb1093739cf9d16bf17ed6bff86950
Verdict: pass

## Scope

Full audit of thoenissen/Reihitsu#2447. Head `23fe80c412cb1093739cf9d16bf17ed6bff86950`, checked out; `origin/main` is `c0c1e29392e856cfdf1bf42682351c0591f0f386` by `git ls-remote`, and it is the merge base. The diff is what the handovers describe: one code fix provider, one new test class, three specs, and this folder. No role was given an intended fix or a hoped-for verdict in my prompt.

### What was run

- 199 fixtures in a temporary directory: 15 arrangements above the run times 12 kinds of content below it, and 19 positions (enum, namespace, attribute, accessor, parameter, method body, end of file, `#else`, `#elif`, form feed and no-break space on the blank line). All 199 compile.
- `scripts/apply-fix.sh RH8302`, 199 fixtures under LF and CRLF: 238 `fixed`, 114 `no-fix-offered`, 46 `no-diagnostic`, 0 `invalid-result`, 0 `not-converged`, 0 line-ending drift. LF and CRLF agree for every fixture.
- `scripts/format.sh --force` twice over copies: the second pass changes nothing, all results compile, and RH8302 reports nothing on them. One fixture (a comment behind an attribute list) is refused as unsupported and stays unchanged. The kernel killed the first diagnostics sweep of the formatted copies for lack of memory one arm before its end; the numbers here are from a complete later run.
- A harness outside the repository on the existing Release build, comparing Fix All with the previous provider and the new one (FC-046).

Not run: the validator's and CI's test sets. The roles' focused results are taken as reported.

### Checks without a finding

- 1: RH8302-004, SHARED-BLANK-011, and SHARED-FIX-003 hold for every cell of `02-skeptic.md` and for the sweep. The three "Done when" items of the issue are met: not offered for its input under LF and CRLF, a regression test with the exact input, still offered where the declaration follows.
- 7: the provider loses its private copy of the text removal. Title, equivalence key, and batch Fix All are the same. The inherited whitespace-only guard tests `string.IsNullOrWhiteSpace`, as the analyzer's `IsBlankLine` does, so it withholds nothing new.
- 8 and 9: summaries and comments describe the new code; no `TODO`, no tracker number, no edit outside the scope. The sentence corrected in RH5022-004 is decision 3 of `00-lead.md`.
- 10: the withheld fix is demanded by SHARED-FIX-003 above a directive, and is a refusal of a rare class above a comment (`sdd/policy.md`, *Code-fix coverage*). Every other expected output is as before. `documentation/rules/RH8302.md` needs no change (`general-notes.md`, *A diagnostic without a code fix*).
- 11: one call of an existing check; no new type, helper, or special case.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `RH8302...CodeFixProvider.CanOfferFix`: may the run go? | The leading trivia of the token found at the run's start: the trivia directly in front of the run, back over whitespace and documentation comments to the first other trivia, and forward over the run to the first content | `RH5022...CodeFixProvider.CanOfferFix`, the same call | The deleted span is the reported span, which starts at the first line of the run (RH8302-003), so guard and edit start at the same position; RH5022 reports the first line and widens the deletion | holds |
| Same | Same | `RegionDirectiveBlankLineUtilities`, `BlankLineTokenCleanupRewriter`, `KeptDocumentationComments` | Same owner. The formatter reads its output lines, as SHARED-BLANK-011 states | holds |
| Boundary: trailing trivia of the token in front | Not inspected | The compiler's directive state, which starts anew in the leading trivia | `int _a; /* b */ /// c` is offered and compiles; `int _a; /** x */ /* b */ /// c` is withheld | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A blank line a directive needs stays (SHARED-BLANK-011) | `TokenGapAnalysis.IsBlankLineRequiredForDirective`, with the position-based entry `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective`; no private copy in `src/` | one owner |
| Deleting the reported whitespace (SHARED-WS-001) | `WhitespaceSpanRemovalCodeFixProviderBase`, `BlankLineSpanRemovalCodeFixProviderBase`; RH8302's copy is gone | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyBlankLineThatPragmaNeedsIsReportedWithoutFix` | The issue's exact input is reported, no fix | An action is registered, or the marked span is not reported | `VerifyNoCodeFixIsOffered` checks the marked diagnostics and that no action is registered for any of them; LF and CRLF | adequate |
| `VerifySpecificationExampleKeptBlankLinesAreReportedWithoutFix` | First new example of RH8302-004 | Same | Same | adequate |
| `VerifyFixIsWithheldAboveDirectiveOrComment`, `...AboveDirectiveThatEndsBranch`, `...BelowOrdinaryDelimitedComment`, `...AtStartOfFile`, `VerifyRunThatDirectiveNeedsIsReportedOnceWithoutFix` | The class of SHARED-BLANK-011, both sides of the run | An action for any row; a second diagnostic for a run | Same | adequate |
| `VerifySpecificationExampleBlankLinesNoDirectiveNeedsAreRemoved`, `VerifyFixRemovesBlankLineThatDirectiveDoesNotNeed`, `VerifyFixRemovesRunDirectlyInFrontOfDeclaration` | The guard refuses nothing outside the class | No action, or another text | Exact text after each fix, line endings included, and the result compiles | adequate |
| `VerifyFixRemovesSecondRunWhenFirstRunStays`, `VerifyFixAllLeavesKeptRunWithCarriageReturnLineFeed`, `FixAllCorrectsEveryDiagnostic` | A withheld run does not block the others, single and Fix All in one iteration | Other text, or the kept run not reported | `Verify` with markup in the fixed state | adequate |

## Failure classes dismissed

Checked and holding: FC-001 to FC-003 and FC-005 (guard scope above), FC-004, FC-019 and FC-020 (sweep), FC-007 (converges), FC-008 (mixed document and two runs), FC-009 (each offered action deletes a non-empty run), FC-013 (formatted files are clean; the kept line is the exception SHARED-DIAG-010 names), FC-015, FC-016 (positions of the sweep), FC-017, FC-031, FC-033 and FC-034 (exact input, both line endings), FC-035 (the tests were written and failed before the code changed), FC-044 (a cheap check on the cause, no modelled result). Matrix *Trivia in a gap*: every cell run.

- FC-046 — holds. The guard walks one token's leading trivia per diagnostic, so N runs in front of one token cost it quadratic time, but Fix All on that input already grew faster. 4,000 runs, one run each: guard 1.2 s, Fix All 124 s before and 115 s now, with the same text. The larger size and the case of one run per member were not measured: the harness reached its time limit.
- FC-006, FC-018, FC-022 to FC-030, FC-036, FC-045 — only whitespace lines are deleted; no token, name, literal, or type is read or rewritten. Text inside a raw string is not touched (one fixture).
- FC-010 to FC-012, FC-014, FC-028, FC-032 — no formatter code changed.
- FC-021 — no lines are joined.
- FC-037 — no text-only claim.
- FC-038 to FC-043 — no shape is declared unsupported, and this fix formats no node.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

1. **Tooling: `scripts/apply-fix.sh` needs 5 to 6 GB of memory for a sweep.** Measured alone on this machine (16 GB) with `--diagnostics-only RH8302`: a peak of 5.3 GB for 100 fixtures and 6.2 GB for 199. Next to other scripts, the kernel killed one such run for lack of memory; it ended without its summary line. No wrong result was seen from a complete run. The cause was not looked for. It is a tooling candidate, so the follow-up filter does not apply to it.

The candidates of `00-lead.md` stand; I did not run them again.

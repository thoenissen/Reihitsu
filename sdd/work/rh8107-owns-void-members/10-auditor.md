Role: auditor
Commit: 6b25403c1e2b1505abe70554c3a53b1ed5716f81
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit of `6b25403c` against `origin/main` `dedcf313`. The checkout is the head SHA; `git ls-remote` and the merge base both give the base SHA, so `main` is merged. The diff outside `sdd/work/` is what the handovers describe: one analyzer, two test files, the RH8106 spec, the ledger, the change doc, one rule-page sentence. `scripts/lane-check.sh behavior-change`: confirmed.

Method: static tracing. No build or test was run here, because no finding turned on one; the cleaner's build and the focused runs of `05`, `06`, and `09` are taken as reported.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

Checks that found nothing:
- 1, specs: RH8106-001, -002, and -003 hold for each row of the skeptic's table. The guard leaves before the comment is read, so the container, the modifiers, the comment form, the element count, and the tag's casing cannot change the result. `Task`, `T`, `ref`, and `void*` are not a `void` `PredefinedTypeSyntax` and are checked as before. The issue's goals are met: RH8107 alone reports, tests, spec, page (scope wording, answer 2A), and change doc.
- 1, change doc: "every `void` member that loses an RH8106 diagnostic keeps an RH8107 diagnostic" holds. RH8107's search starts from the same `GetDirectTags` list, whose elements are children of the comment and so never inside a sample.
- 7, 8: one condition through the existing owner, ahead of the comment lookup; no new type or cost. The new comment and the unchanged summary ("a declaration with a return value") describe the code. No tracker number, no `TODO`.
- 9: nothing outside the run's scope.
- 10: every changed expected value is decided. RH8106 silent on `void` members: maintainer answer of 2026-10-20. Several elements: answer 1A. Page sentence: answer 2A. The RH8106 markers on `Task` and `void*`: RH8106-001, unchanged for them. The RH8107 markers and fix result: unchanged RH8107-001, -005, -006.
- 11: no special case for a rare input; the code is analysis only.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH8106 skips a `void` member | the return type node of the four kinds in `ReturnValueOwnerKinds` | RH8107: the same `IsVoidReturnType`, negated, on the same kinds | exact complement, so each member is judged by one of the two rules | ok |
| same | same | RH8105: `TryGetNonVoidReturnType` | complement for all four kinds; the two differ only for a kind that neither rule registers (no return type) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Returns `void`" for the documentation rules | `DocumentationAnalysisUtilities.IsVoidReturnType` (RH8106, RH8107) and its complement `TryGetNonVoidReturnType` in the same class (RH8105) | ok; parity proven above, both existed before |
| "Returns `void`" in the formatter | `ExpressionBodiedTransformUtilities`, for expression bodies | another decision, unchanged |
| First documentation comment and top-level elements | `DirectDocumentationSyntaxChecker` (both rules) | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleVoidMembersAreNotReported` | no RH8106 on a `void` delegate, method, or operator, also with several elements; RH8106 stays on `Task` and `void*` | an RH8106 diagnostic on an unmarked element, or a missing one on a marked element; it was red with 4 extra diagnostics before the change | `Verify`, exact diagnostic set and spans; the fixture equals the spec example (compared by script) | adequate |
| `VerifyOnlyTheFirstOfSeveralReturnsElementsIsReported` | one RH8107 per member, on the first element, with or without text; each later element is reported once the earlier ones are gone | a second marker per member, another iteration count (7 single, 3 Fix All), or a leftover element | code-fix verifier, exact diagnostics, exact text, exact iteration counts | adequate |

Both rules on one input are not verified in one run, because the helper runs one analyzer; the shared predicate and one test per rule cover it.

## Failure classes dismissed
Checked against the change and holding: FC-001, FC-002, FC-003, FC-015, FC-016, FC-017, FC-024, FC-031, FC-034, FC-035 (expected values come from the spec and the answers; the RH8106 test was red first), FC-046 (one constant-time check). Matrix *Parents of the handled node*: the container never enters the decision. Matrix *Picking the last element*: RH8107's pick is unchanged; one, two, and three elements are pinned.

Cannot reach the change:
- FC-004, FC-005, FC-019 to FC-021 — no edit, no trivia or directive guard; RH8107's fix is untouched.
- FC-006, FC-022, FC-023, FC-025 to FC-029, FC-036, FC-044, FC-045 — no rewrite, no rename, no modelled compiler result, no expression type.
- FC-007 to FC-009, FC-018, FC-030, FC-043 — no code fix changed; RH8106 has none.
- FC-010 to FC-014 — no formatter phase changed, and none judges the content of documentation comments.
- FC-032 — nothing compiled changed after the recorded runs: the commits after `28fee54` touch only Markdown.
- FC-033 — the change does not depend on line endings or on a code-fix path; the skeptic ran LF and CRLF.
- FC-037 — no text-only claim.
- FC-038 to FC-042 — no declared shape involved.

## Architecture findings
_None._

## Hints
- thoenissen/Reihitsu#1709 (open, 1.11.0) still asks whether RH8107 reports each of several `<returns>` elements and recommends "both". Answer 1A of this run keeps RH8107 at the first element for now. The issue does not know that answer, nor that an empty later element no longer gets an RH8106 diagnostic; the issue manager can add both facts.

## Follow-up candidates
- Cleanup, no defect: `IsVoidReturnType` and `TryGetNonVoidReturnType` in `DocumentationAnalysisUtilities` hold the same return-type `switch` and the same keyword check twice. Structural cause: one decision stated in two places. Pre-existing; both agree for every registered kind. No entry in `squad/deferred/` covers it.

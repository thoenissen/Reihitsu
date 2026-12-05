Role: spec checker
Commit: b87b3ca
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

## Checked
1. Change doc: ok. `sdd/changes/2026-12/join-arrow-alias-equals.md` exists (behavior change), is `Accepted`, has no task list, has `Visible output changes`, and its `Decisions` record maintainer answers 1A 2A 3A, 1A (declaration), RH5205 A, RH5417 A, matching `00-lead.md`.
2. Specs match the diff: ok. Changed or clarified requirements: FMT-BREAK-015, -016, -026, -041, FMT-INDENT-034, FMT-UNSUP-013, -017, -022, FMT-PIPE-014 (pipeline.md), and the precheck row of `sdd/formatter-architecture.md`; they match the changes in `JoinedGapUtilities`, `ContinuationJoinRewriter`, `PropertyLayoutLineBreakRewriter`, `LineBreakAssignmentRewriter`, and `PrecheckPhase`. No requirement was added, so there is no new heading to check.
3. IDs: ok. No new, renumbered, or retired ID; `requirement-ids.txt` is untouched.
4. Code owners: ok. No spec header owner changed; `scripts/test.sh --project architecture` passes (see 7).
5. User documentation: ok. No rule page changed; the withheld fixes fall under `general-notes.md`.
6. Open questions: ok. Every output question has an answer under `Maintainer answers` in `00-lead.md`. The two follow-up candidates are under `Follow-up candidates`; none is written into a spec.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. The diff adds no active requirement, and the changed ones (FMT-BREAK-016, -026, -041, FMT-UNSUP-017) are covered by tests the diff adds.
8. Tags: ok. The new classes `LambdaArrowJoinTests` (FMT-BREAK-041), `AccessorArrowJoinTests` (FMT-BREAK-026), `UsingAliasEqualsJoinTests` (FMT-BREAK-016), `UnsupportedLambdaArrowLeadingCommentTests` (FMT-UNSUP-017, FMT-UNSUP-003, -005), and the RH5205 and RH5417 rows (SHARED-FIX-010, FMT-UNSUP-017) carry `[Requirement]`. The changed `ArrowSpacingTests` and `StrandedDocumentationLineStartTests` tests carry FMT-UNSUP-017, as `07-test-implementer.md` and `05-test-implementer.md` list.
9. Nothing left behind: ok. `sdd/work/` holds only `join-arrow-alias-equals`; the lead deletes it before publishing.

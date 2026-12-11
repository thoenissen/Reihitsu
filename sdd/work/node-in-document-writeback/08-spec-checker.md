Role: spec checker
Commit: 21e0f5c
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/else-if-target-under-else.md` is required (FMT-PIPE-036 added, FMT-PIPE-017/023/024 changed). It is `Accepted`, has no task list, has `Visible output changes` (eight items) and `Decisions`. The maintainer's answers 1A, 2A, 1A and 2B of batch 2, and the batch-3 reply, are recorded there and in `00-lead.md`.
2. ok. The diff changes one behavior: the `if` of an `else if` target of `FormatNodeInDocumentAsync` is laid out from the line-start column when the `else` is on its line. FMT-PIPE-036, FMT-PIPE-017, FMT-PIPE-023, FMT-PIPE-024 and the RH5403-003 prose state it. The implementation (`RootElseIfLine`, `ComputeElseIfLine`, `ShiftToRootFirstTokenColumn`) matches the requirement's two conditions and the other-side cases. FMT-PIPE-036 has the normative sentence, `Why:`, and examples.
3. ok. FMT-PIPE-036 is the next free number and sits in sorted position in `requirement-ids.txt`. No ID is reused or removed.
4. ok. No new type or owner. `sdd/specs/README.md` rows for `formatter/pipeline.md` and `analyzer/RH5403.md` are unchanged and correct.
5. ok. `documentation/rules/RH5403.md` is untouched. It has no `else if` example, and its `### Correction` is not affected (the spec author's decision holds).
6. ok. Output questions of 02 and 04 are all answered (batches 1 to 3). Out-of-run candidates are under `Follow-up candidates` in `00-lead.md`. Nothing is recorded only in the spec or the PR.
7. ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. FMT-PIPE-036 is covered by many `[Requirement("FMT-PIPE-036")]` tests.
8. ok. Every test in `05-test-implementer.md`'s table carries the requirements it lists (spot-checked all 23 RH5403 tests and the 4 detached-root tests). FMT-PIPE-036, FMT-PIPE-023 and RH5403-003, named under `Examples for the tests`, are each tagged on tests the diff adds or newly tags.
9. ok. `git ls-tree` of HEAD shows no `sdd/work/` other than `node-in-document-writeback`, which the lead deletes before publishing.

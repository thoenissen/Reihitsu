Role: spec checker
Commit: 1ad094a
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/unsupported-accessor-list-gap.md` is required (new FMT-UNSUP-025 and a visible output change). It is `Accepted`, has `Visible output changes`, no task list, and its `Decisions` hold the maintainer's answers (declare the shape, answer B, region reason).
2. ok. FMT-UNSUP-025 follows the format; FMT-BREAK-024 and the architecture precheck row are consistent with the change doc and the lead's decisions. FMT-STRUCT-015 and SHARED-GETONLY-003/007 are reverted, so they contradict nothing.
3. ok. FMT-UNSUP-025 is the next free ID, inserted in sorted order (`sort -c` passes); none reused or deleted.
4. ok. The owners in the spec headers are unchanged. The architecture project passes, which includes the SpecConsistency tests.
5. ok. No rule page is affected, and the change doc says why: `general-notes.md` covers withheld fixes.
6. ok. No open output questions remain. Batch 1 is answered (B). The follow-up candidate is registered in `00-lead.md`. Decision 4 (RH5417 not withheld) is recorded, and the change doc names RH5417 as not affected.
7. ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. FMT-UNSUP-025 has many covering `[Requirement]` tests.
8. ok. Every added or rewritten test checked in the diff carries `[Requirement("FMT-UNSUP-025")]`, plus `SHARED-FIX-010` on the withheld-fix tests and `FMT-UNSUP-023` on the region test. This matches the `Tests` table of 04 and 06. The spec's examples are covered by the `SpecExample*` tests and by the CLI tests.
9. ok. `sdd/work/` holds only this run's folder, which the lead deletes before publishing.

Lane note: the diff touches only specs, change docs, production code, and tests, so behavior-change holds (the lead's lane-check is recorded in 00-lead.md).

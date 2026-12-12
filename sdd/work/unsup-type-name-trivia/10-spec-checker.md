Role: spec checker
Commit: 27f8883
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/unsupported-declaration-head-trivia.md`, section 8 (last paragraph before *Special cases*) | It says a fix that formats only a parameter list, such as RH5107's and RH5109's, "loses it for a comment inside a parameter's type". Measured by the test implementer (07, *Not covered*): RH5109 already withholds its fix there on main through its own guard, so the loss is not new for RH5109. The text has to name only the fixes that newly lose the fix, or say RH5109 already withholds it. | spec author |

## Checked
1. ok. The change doc is Accepted, has `Visible output changes` and `Decisions`, and each maintainer answer (1A, 2A, 3B, 4B, batch 2 1A/2B/3B/4B/5A, batch 3 A) has its Decisions entry. Pattern-decided cases are recorded in 00-lead.md.
2. finding 1. Otherwise the FMT-UNSUP-017 rows, FMT-UNSUP-024, and the FMT-BREAK-011/045/056/057/058 text changes match the diff, and the deleted join refusals are listed under *Deleted*.
3. ok. Only FMT-UNSUP-024 was added, at its sorted position after FMT-UNSUP-023. Nothing was reused, renumbered, or removed.
4. ok. The architecture suite includes SpecConsistencyTests and passed.
5. ok. No analyzer rule or rule page changed, and the change doc says so. The RH5110/RH5419 spec edits are consistent with it.
6. ok. Batches 1 to 3 are all answered. The lead's remaining follow-up candidates are under *Follow-up candidates* in 00-lead.md. Nothing is open.
7. ok. `scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 295, Skipped: 0, Total: 295. FMT-UNSUP-024 is covered (38 tags).
8. ok. Each new test method in the three new test files carries a requirement tag. The tagged IDs (FMT-UNSUP-003, 005, 014, 017, 024, SHARED-FIX-010, RH5419-004) all appear in the test implementer's table. The spec author's example requirements (FMT-UNSUP-017 and 024) are tagged.
9. ok. `sdd/work/` holds only `unsup-type-name-trivia`. The lead deletes it before publishing.

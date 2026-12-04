Role: spec checker
Commit: 8df7e26
Verdict: consistent

My prompt carried no intended fix, suspected cause, or verdict; none was used.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | none | – |

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh0001-unpaired-surrogate-escape.md` is Accepted, has no task list, lists its visible output changes, and records maintainer answers 1A, 2A and batch 2 A under Decisions. A change doc is required: RH0001-010 is added and RH0001-003 is changed.
2. ok. RH0001-003 and RH0001-010 match the diff. Format: one heading, the normative sentence first, Why present, examples with escapes written byte-exact. Spec examples match the change doc's columns. Spot check of column 36 in the Copyright example: correct.
3. ok. RH0001-010 is the next free number and sits after RH0001-009 in requirement-ids.txt. No ID was reused or removed.
4. ok. The RH0001 header owners are unchanged. The new internal `JsonSurrogateEscapeScanner` is not a spec owner and needs none. SpecConsistencyTests passed in the architecture run.
5. ok. No rule page changes, and the change doc says why: the corner case is not page material. No ID range or helpLinkUri change.
6. ok. Both output questions (batches 1 and 2) are answered in 00-lead.md. Follow-up candidates: none.
7. ok. `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282. RH0001-010 is covered by 31 tagged tests, including tests that fail on main.
8. ok. All 31 added tests carry [Requirement] tags matching the table in 05 (RH0001-010, with RH0001-003, SHARED-LIMIT-001, RH4009-001 or RH8402-001 where the table lists them). Every requirement named for the tests is tagged.
9. ok. sdd/work holds only this run's directory (the lead deletes it before publishing).

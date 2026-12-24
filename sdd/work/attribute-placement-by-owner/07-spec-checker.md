Role: spec checker
Commit: 11e618c9
Verdict: findings

The diff checked is `origin/main...HEAD` (merge base `62a95635`); `origin/main` has moved two commits past it and is not merged. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/attribute-placement-by-owner.md`, *Visible output changes*, the sentence "No output of the formatter and no other code fix changes." | The diff changes the Fix All result of RH5524 and RH5529: with lists of several targets on one owner, one application now merges every group (`VerifyFixAllMergesTheListsOfSeveralTargetsInOneIteration` and `VerifyFixAllMergesAlternatingGroupsOfThreeOrMoreListsInOneIteration` in both test classes, red before the change). The change brings the code back to SHARED-FIX-002, so no requirement changes; the sentence is what is wrong. | spec author |

## Checked
1. Change doc: ok. Required and present, `Accepted`, no task list; sections 1 to 4 have the maintainer's answers 2A, 3A, and 4A in `Decisions`, and section 5 (the two rule pages) follows from 2A.
2. Specs match the diff: finding 1. The requirements state the resolution, the exemption, and the merge of every target; no spec under `sdd/specs/` still says these lists are unchecked.
3. IDs: ok. No ID added, removed, or retired; `requirement-ids.txt` is unchanged.
4. Code owners: ok. No type added, removed, or renamed; the removed `IsAttributeListOnSingleLinePropertyAccessor` is a method that no spec names.
5. User documentation: ok. RH5530 and RH5531 pages match their specs, carry the footer, and name no formatter; the `RuleDocumentation` tests pass (in one run with the 22 declaration tests of SHARED-ATTR-028: 29 passed, 0 failed).
6. Output questions: ok. None open; the cases the spec author and the skeptic raised are recorded in `00-lead.md` (decisions 2, 3, 6) and in the change doc.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 13 s - Reihitsu.ArchitectureTests.dll (net11.0)`. No requirement added. `scripts/lane-check.sh behavior-change`: confirmed.
8. Tags: ok. Every added test carries the requirements its `Tests` table row names, and every requirement under `Examples for the tests` of both spec author handovers is tagged on an added test.
9. Left behind: ok. Only this run's `sdd/work/`. For the lead: the two deferred entries of decision 13 still describe the old behavior until the note commit.

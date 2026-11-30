Role: spec checker
Commit: 0fac7a5
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-11/rh3106-array-elements.md` line 28 | It says each "after" "is not built yet". The implementation is in the branch, so the sentence is false once merged. A change doc is a record of the decision, so it should say what the output is, not that nothing is built. Minor. | spec author |

## Checked
1. ok. The change doc is required (requirement RH3106-003 changed) and exists. Status is `Accepted`. It has a `Visible output changes` section and no task list. The maintainer's answers 1A, 2A, and 3A are recorded under `Decisions`.
2. Finding 1 only. The spec rewrite matches the diff: the deliberate gap is removed, and the two sides are stated with examples that use `{|RH3106:()|}` markup. Each requirement has a normative sentence and `Why:`. The change doc's entries were not re-run (the spec author's handover records that).
3. ok. No new ID. RH3106-001 to RH3106-003 stay in `sdd/specs/requirement-ids.txt`.
4. ok. The code owners are unchanged, and the architecture run passed (SpecConsistencyTests included). `sdd/specs/README.md` lists RH3106 with the same owners.
5. ok. `documentation/rules/RH3106.md` mentions no arrays, and the spec author left it alone as a corner-case narrowing. The code fix's output is unchanged.
6. ok. No open output questions remain. The pre-test batch was answered (1A, 2A, 3A) and recorded in `00-lead.md`. The spec author and the test implementer list no follow-up candidates.
7. ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 281, Skipped: 0, Total: 281`. RH3106-003 has covering tests in the new class. `scripts/lane-check.sh behavior-change`: confirmed.
8. ok. The new class has 62 `[TestMethod]` methods. Every one carries a `[Requirement]` tag: 62 for RH3106-003, 12 of which also carry RH3106-001. The tags match the test implementer's table. Every example block the spec author named for the tests is covered, including the issue's four examples.
9. ok. `sdd/work/` holds only `rh3106-array-elements`, which the lead deletes before publishing.

Verdict: findings

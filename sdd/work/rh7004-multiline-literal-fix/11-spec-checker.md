Role: spec checker
Commit: 3c7b37e (HEAD at check time; base origin/main)
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 (decision 9, item 1) | `sdd/specs/analyzer/RH7004.md` RH7004-007 (tab paragraph) and RH7004-008 (later-line paragraph); test `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` | The test expects the fix to be offered, with the whitespace-only raw content line holding a tab moved +4. The spec does not state this. RH7004-007 withholds for a tab "in front of its first character" of a raw line that moves, and lists "a blank line, which is written empty" as a tab that does not withhold. A whitespace-only raw line is neither: it is not written empty, it moves. The spec says only that such a line "moves with the literal". The test's expectation is a reasonable reading, but the spec has no sentence behind it, so it is a behavior the diff pins without a requirement stating it. Add one clause to RH7004-007 (or an example), or change the test. | spec author |

Not findings (verified against the spec):
- Decision 9, item 2 (the kept interpolated-verbatim line that holds the block's closing brace: `}` goes on its own line): RH3004-006 and SHARED-FIX-007 state the braces on their own lines and the kept line keeping its column and the code behind it.
- `sdd/specs/shared/code-fixes.md` *Uses* drops RH3004-008. The text no longer references it, and `SpecConsistencyTests` passes.

## Checked
1. Change doc: ok. `sdd/changes/2026-12/moved-strings-and-comments.md` is Accepted, has `Visible output changes` and `Decisions`, and has no task list. Maintainer answers 1B/2A and 1B/2B/3B are recorded. Decision 13 (the brace-line withholding) changes no output, because that class was withheld before. It is recorded in `07-spec-author.md` and the change doc.
2. Specs match the diff: ok apart from finding 1. SHARED-FIX-007, RH7004-007/-008, RH3004-006/-007/-008 were read against the handovers. Format elements are present for the new RH7004-008 (heading, normative sentence, `Why:`, examples with markup).
3. IDs: ok. RH7004-008 is the next free ID, sits at its sorted position in `requirement-ids.txt`, and no line was removed or renumbered.
4. Code owners: ok. No owner was renamed, added, or removed. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. `sdd/specs/README.md` is untouched, and no owner changed.
5. User documentation: ok. `documentation/rules/RH7004.md` and `RH3004.md` are untouched. Neither mentions the withheld class, so nothing is stale. `scripts/lane-check.sh behavior-change`: confirmed.
6. Open questions: ok. Every output question is answered (batches 1 and 2). Decisions 1 to 14 are recorded. Escalation 10 (brace-line raw string) is open for the lead's pre-auditor batch. The follow-up candidates are in `00-lead.md`.
7. Coverage: ok. The architecture test result is quoted under check 4. `EveryRequirementOfAnEnforcedSpecIsCovered` passes, so RH7004-008 is covered.
8. Tags: ok. Every added `[TestMethod]` test in the touched test classes carries a `[Requirement]`, except the two FC-046 cost tests (`RH7004…CodeFixCostTests`, `RH3004…CodeFixCostTests`). The test implementer's table lists those two against FC-046 (a failure class), not a requirement ID, so they carry no tag, which is not a finding. The RH5102 guard carries SHARED-FIX-013. The RH3004-008 brace-line tests added in `08-test-implementer.md` carry RH3004-008. The requirements named under `Examples for the tests` (RH7004-008 two new blocks, RH3004-007 block example, RH3004-008 negative and other-side blocks) are tagged on added tests.
9. Nothing left behind: ok. `sdd/work/` holds only `rh7004-multiline-literal-fix`, which the lead deletes before publishing.

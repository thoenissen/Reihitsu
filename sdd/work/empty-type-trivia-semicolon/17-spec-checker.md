Role: spec checker
Commit: a5ba6ea
Verdict: findings

Repair round 1 re-check. My prompt carried no intended fix, suspected cause, or hoped-for verdict, and I would have ignored one.

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH5412.md`, `RH5413.md`, `RH5414.md`, `RH5415.md`, `RH5416.md`, `RH5418.md`: the `Uses` row and the intro sentence ("... unless SHARED-EMPTY-004, SHARED-EMPTY-007, SHARED-EMPTY-008, or SHARED-EMPTY-009 withholds it") | The round adds SHARED-EMPTY-010 and SHARED-EMPTY-011, which withhold the fix for these rules, and the shared spec's SHARED-EMPTY-005 and -006 now name them. The six rule specs still stop at -009. Their sentence is therefore incomplete: it says the fix is withheld only by -004 and -007 to -009. The `Uses` rows lack -010 and -011. `sdd/specs/analyzer/RH5412.md` is also where the tests that carry -010 and -011 live. | spec author |

## Checked

1. Change doc: ok. It exists, is `Accepted`, has no task list, and lists -010 and -011 in *Affected requirements*, *What*, and *Visible output changes*. Both are withholdings with output equal to `main`, recorded as non-maintainer decisions. The SHARED-EMPTY-009 cells N, O, and P are recorded as an answered pattern (`00-lead.md` rows 15, 16, 17, 18).
2. Specs match the diff: finding 1. Otherwise the shared spec states the -009 mode independence, -010 by directive kind, and -011 through the SHARED-FIX-007 definition. These match the implementer's handover.
3. IDs: ok. SHARED-EMPTY-010 and -011 follow -009 in `requirement-ids.txt` in sorted position, with no reuse or deletion.
4. Code owners: ok. The header names existing types and *Uses* gained FMT-UNSUP-023. The new public helpers sit in already-owning types, and `scripts/test.sh --project architecture` reports `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. Rule pages: ok. The round changes none, and the withholdings are rare classes.
6. Open questions: ok. The spec author and the other handovers list none, and no new output question exists. Decision 18 records the pattern.
7. Coverage: ok. The architecture result is quoted under check 4, and it covers SHARED-EMPTY-010 and -011 (`EveryRequirementOfAnEnforcedSpecIsCovered`).
8. Test tags: ok. In RH5412, SHARED-EMPTY-010 is on 2 tests, SHARED-EMPTY-011 on 4, and SHARED-EMPTY-009 on 8. These match the tables in `14-test-implementer.md` (the retag, the cells N, O, P, and the four -011 tests). The cells N, O, and P also carry SHARED-EMPTY-006.
9. Leftovers: ok. Only this run's `sdd/work/empty-type-trivia-semicolon/` exists, and the lead deletes it before publishing.

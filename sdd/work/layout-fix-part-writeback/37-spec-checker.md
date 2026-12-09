Role: spec checker
Commit: 4f6b413c
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None. This check covers the delta since 31 (4700108a): architecture finding A'' (decision 35), decision 36 (comment only), handovers 32 to 36. FMT-PIPE-035 *Joins inside a part* (move, join, neither, in that order) and *A part that cannot keep its lines* match `KeptParts.MarkJoinedGaps` (`previousDistance == 1 || nextDistance == 1` keeps; both 0 joins; otherwise `MarkFailed`). The new RH5403 example (`s.Length +⏎s.Length +⏎c`, kept, no blank line before `return  r;`) is pinned by the new test of 34.

## Checked
1. Change doc: ok. The Accepted change doc (*What*, changes 4 and 15, the answered-pattern entry) states the same precedence. No visible output entry is added: the kept move was already the stated output. Decisions 35 and 36 are recorded in 00-lead.md.
2. Specs match the diff: ok. No requirement contradicts the code; the *cannot keep* paragraph's cross-reference to case 3 matches the code.
3. IDs: ok. No ID added; `requirement-ids.txt` is unchanged since 31.
4. Code owners: ok (SpecConsistency passes in the architecture run).
5. User documentation: ok (no rule page in the diff).
6. Open questions: ok. 33 has none; 32, 34, 35, 36 name no follow-up candidates and no output questions.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282". `scripts/lane-check.sh behavior-change`: "confirmed — claimed behavior-change, diff needs behavior-change". The new example is covered by a `[Requirement("FMT-PIPE-035")]` test.
8. Tags: ok. The 4 new RH5403 tests and the `!?.` test carry `RH5403-003` and `FMT-PIPE-035`, matching the table in 34. The example 33 named is tagged on a new test.
9. Leftovers: ok. Only `sdd/work/layout-fix-part-writeback/` exists under `sdd/work/`.

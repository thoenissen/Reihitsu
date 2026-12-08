Role: spec checker
Commit: 32fcc670
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/pipeline.md` FMT-PIPE-035, *A part that cannot keep its lines* (and *The later lines of a part*) | The ambiguity `21-test-implementer.md` names is real. *Cannot keep* says "a line that keeps its column and a blank line do not" count. *Later lines* says a raw-string line that "holds only whitespace loses at most the whitespace it has", so it is a line that moves. SHARED-FIX-007 (*Moved code*) defines a blank line as whitespace-only **outside** a string literal, so a whitespace-only content line of a raw string is not a "blank line" under the spec's own classification, and by that reading it moves and counts. The spec never says so, and says nothing of where such a line "starts" (its whitespace is clamped). The code counts it: `RawStringLineUtilities.MovesLine` excludes only a zero-length line, and `KeptPartLayout.RecordRawStringLinesLeftOfTarget` measures a counted line by its leading whitespace length plus the shift. No test pins either reading. Recommended wording, which matches the code and the spec's own classification: an empty line does not count; a whitespace-only line inside a raw string counts, measured at the end of its whitespace after the shift. No new output question: it is the answered pattern 1A (a later line that cannot move far enough left withholds the keep), in a rare class. If the spec author reads the pattern the other way, that is a maintainer question. | spec author (then test implementer: one test for the pinned reading) |

## Checked
1. Change doc: ok. Entries 13 and 14 are in the Accepted change doc, each with a before/after block and its decision recorded (26, 27). The repair adds no new visible output beyond them.
2. Specs match the diff: finding 1 only. Otherwise the amended FMT-PIPE-035 and SHARED-FIX-013 match the repair (moved line break by cause, `KeptPartLayout` as the only column owner inside a part, "a line that moves" wording of the tab withholding).
3. IDs: ok. The only new ledger ID since 16 is FMT-BREAK-062, from the merged `origin/main`; nothing reused or renumbered.
4. Code owners: ok (SpecConsistency tests pass in the architecture run).
5. User documentation: ok (no rule page in the diff).
6. Open questions: ok. 18, 20, 21 and 22 carry none; decisions 26 to 28 follow answered pattern 1A. The whitespace-only line stays inside finding 1 and is not an output question.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282". `scripts/lane-check.sh behavior-change`: confirmed.
8. Tags: ok for the tests 21 lists (RH5102 raw-string tests carry RH5102-003 and FMT-PIPE-035 per its table); the 18 examples were covered by 19 and 23.
9. Leftovers: ok. Only `sdd/work/layout-fix-part-writeback/` exists under `sdd/work/`.

Role: spec checker
Commit: bf729c2d
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | None. Finding 1 of `14-spec-checker.md` is fixed: the last paragraph of FMT-INDENT-034 in `sdd/specs/formatter/indentation.md` now says the RH5308 condition is a part that keeps its code (FMT-PIPE-035), `x + 3) > 0` keeps column 8, `? 1` / `: 2;` go to column 20. It matches the test expectation. | - |

## Checked
1. Change doc: ok (unchanged since 14; the repair touched only `indentation.md` and handovers).
2. Specs match the diff: ok. The repair is a clarification and stays consistent with RH5308-004 and FMT-PIPE-035.
3. IDs: ok (unchanged).
4. Code owners: ok (unchanged; SpecConsistency tests pass in the architecture run).
5. User documentation: ok (no rule page in the diff).
6. Open questions: ok (the repair carries none).
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282". `scripts/lane-check.sh behavior-change`: confirmed.
8. Tags: ok (the repair adds no test; the cited test already exists).
9. Leftovers: ok. Only `sdd/work/layout-fix-part-writeback/` exists under `sdd/work/`.

Role: auditor
Commit: eb75b66a620a1fac045a5a676ec093cdd0e04f6f
Verdict: pass

## Scope
Repair delta of round 1 against `cf1464f94aca85d8b683c17ea5ce016276bc9efc`. Head `eb75b66a620a1fac045a5a676ec093cdd0e04f6f`; base `62a95635dcf1ae81aca8a5450d5dc95b3584db26`, equal to `git ls-remote origin refs/heads/main` and merged into the head.

Outside the handovers, the delta is `4db73db` alone: two tests and one private helper in `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs`. `scripts/` is byte-identical to the first audit, so its evidence on the script, the README, and the real runs is reused. The scope did not grow. `scripts/lane-check.sh tooling`: confirmed.

The prompt carried no intended fix or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | With the `^` removed, exactly the two new tests fail; with the script unchanged, all 37 pass (runs below) |

Runs of the `TimingLog` tests in the detached worktree at the head, with only the summary pattern of `scripts/lib/timing.sh` changed:

| Pattern | Result |
|---|---|
| Unchanged | 37 passed |
| `^` removed | 35 passed, 2 failed: both new tests, expected `-,-,-`, actual `15,2,3` |
| `^` replaced by `^\ *` | 36 passed, 1 failed: `SummaryInCapturedTestOutputIsNotRecordedForAKilledRun`, the same values |

They match the table in `06-test-implementer.md`.

## Findings
_N/A — no finding._

## Guard scope
_N/A — the repair changes no predicate, guard, or exemption._

## Policy ownership
_N/A — the repair changes no policy._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SummaryInADisplayNameIsNotRecordedForAKilledRun` | A summary-shaped text behind other text on its line is not logged when nothing later discards it | 15/2/3, observed without the `^` | `AssertUnknownCountsForAKilledRunAsync`, exact | Adequate; keeps the reported display-name shape |
| `SummaryInCapturedTestOutputIsNotRecordedForAKilledRun` | The same for a summary-shaped line with only one space in front | 15/2/3, observed without the `^` and with `^\ *` | same | Adequate; the nearest shape beyond the boundary |

The helper compares all three counts exactly, which fits a run without counts of its own. Through `RunAndReadCountsAsync` it also asserts the exit code, the output passed through, and exactly one log line. The other side of the boundary, a summary in the first column that is recorded, is pinned by the existing tests.

## Failure classes dismissed
- FC-003, FC-017: were finding 1; both sides of the first-column condition are now pinned.
- FC-016: both shapes that finding 1 names have a test; a summary-shaped line in the first column is the limit that decision 1 accepts.
- FC-031: the new summaries describe what the tests do; no production comment changed.
- FC-033, FC-034: the samples hold neither a summary nor `Total tests:`, so nothing but the `^` decides them, as the runs show; the display name is that of the reported shape.
- FC-035: `-` follows from the issue's "Done when" for a run that printed no counts.
- FC-037: no text-only claim is made.
- Every other class and every class matrix: the repair changes no compiled production code and no script.

Checks 7 to 11: no finding. The repair is in scope, duplicates no helper (the existing one accepts two results, the new one exactly one), has no `TODO` or tracker number, and touches no visible surface.

## Architecture findings
_None._

## Hints
_None._ The hint of the first audit is settled by decision 3.

## Follow-up candidates
_None._

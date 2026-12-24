Role: implementer
Commit: 8f5f0bf
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/lib/timing.sh` | `reihitsu_timing_run_test`: a summary line counts only when it starts in the first column, and a line that starts with `Total tests:` sets all three counts back to `-`; its comment describes both and the remaining limit | issue "Done when" |
| `scripts/README.md` | "The timing log": `-` at `normal` and `detailed` verbosity, and the crash limit | issue "Done when"; decision 1 |

## Policy owners
`rg -n "Failed:.*Passed:|Total tests" scripts`: `reihitsu_timing_run_test` in `scripts/lib/timing.sh` is the only reader of the test summary; `scripts/test.sh` is its only caller.

## Production diff size
No file under `src`; no new type. `scripts/lib/timing.sh`: +18 -7.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~TimingLog"`: 35 passed, 0 failed. The four red tests were not run again before the change; their red state is taken from `01-test-implementer.md`.
- The same command as a real run with further arguments, and the counts it logged:

| Arguments | Logged passed/failed/skipped |
|---|---|
| none, or `--logger "console;verbosity=quiet"` | 35/0/0 |
| `--logger "console;verbosity=normal"` or `detailed` | `-`/`-`/`-` |
| `--verbosity normal` or `detailed` | `-`/`-`/`-` |

- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._ Decision 1: the change does not cover a test host crash at `normal` verbosity after a raw summary-shaped line in the first column, so `scripts/README.md` states it as a limit. No crash was run here.

## Architecture findings
_None._

## Follow-up candidates
_None._

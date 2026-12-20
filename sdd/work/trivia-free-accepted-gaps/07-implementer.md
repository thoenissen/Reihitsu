Role: implementer
Commit: 6281abd
Verdict: tests pass

Repair round 1. My prompt named the worklist only (audit findings #1 as decision 6 settles it, #2 outside the test file, and the corpus re-run); it carried no intended fix or suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/TriviaFreeMeasurement.cs` | A `break-missing` gap whose A side holds two or more line breaks is accepted only when `IsBetweenStatementsArmsOrElements` holds, in addition to the line-length conditions; `GetGapDifferences` summary states both acceptance rules (FC-031) | Audit #1, decision 6 |
| `src/Reihitsu.Tooling/Enumerations/TriviaFreeFileStatus.cs` | `Passed`/`Differs` summaries state the pass condition with line endings, end of file, and accepted gaps | Audit #2 |
| `scripts/trivia-free.sh` | Header states the new pass condition and the quotable line `TRIVIA-FREE: <passed> / <measured> passed (<rate> %), <accepted> accepted gaps` | Audit #2 |
| `scripts/README.md` | `break-missing` item: a blank line in the gap is accepted only where a `blank-missing` gap is; `blank-missing` item: "between two arguments" added to the not-accepted list, and the rule holds whether B keeps or joins the gap | Audit #1/#2 |
| `sdd/policy.md` | *The measurement*: an authored blank line, also one inside an accepted wrap, is accepted only between statements, arms, or elements | Audit #1/#2 |

## Policy owners
`rg -n "IsBetweenStatementsArmsOrElements|LineLimit" src`: only `TriviaFreeMeasurement` (the blank-line position predicate is reused, not copied; `LineLimit` remains its one owner). The rule's text: `scripts/README.md` (full) and `sdd/policy.md` (summary), both updated.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 146 insertions(+), 19 deletions(-). Round delta: 2 files, 10 insertions(+), 4 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the fix (stashed): `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandAcceptedGapTests"` — `Failed: 6, Passed: 23` (the 6 rows of `ExecuteAsyncDoesNotAcceptAJoinedBlankLineOutsideStatementsArmsAndCollectionElements`, as `06-test-implementer.md` says).
- After: `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"` — `Passed! Failed: 0, Passed: 56`.
- `scripts/test.sh --project architecture` — `Passed! Failed: 0, Passed: 311`.
- `scripts/trivia-free.sh` (default corpora, on 6281abd's code):
  - `src/`: `passed: 5 / 983 (0.5 %)`
  - Scruffy (42aefdfcf994): `passed: 5 / 885 (0.6 %)`
  - `TRIVIA-FREE: 10 / 1868 passed (0.5 %), 5553 accepted gaps`

  Compared with `02-implementer.md` (`10 / 1865`, `5523`): the measured and accepted counts rose with the `origin/main` merge (95c34fc added `src/` files), not with this repair, which can only move gaps out of the accepted list. The README's statement of the 2026-12-08 first measurement is a historical number and stays.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those in `00-lead.md`.

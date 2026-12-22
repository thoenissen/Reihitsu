Role: implementer
Commit: af077d2
Verdict: tests pass

Repair round 1: findings 1 and 4 of 05-auditor.md. Findings 2 and 3 belong to the test implementer.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/README.md` | The first limit names both collisions without `flock` (shared compiled files after a source change; the build record of a file-based app with unchanged sources), the remedy (one after the other, or run the failed one again), and that `lane-check.sh` then continues without its proof and does not show the reason | Finding 1; #2421, third "Done when" item |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | One method each, `RunAsync` and `CollectDiagnosticsAsync`, with the `configurationText` parameter; the wrappers and the `…WithConfigurationAsync` names are gone | Finding 4 |
| `src/Reihitsu.Tooling/CodeFixRunCommand.cs` | Calls the two methods by these names | Finding 4 |
| `FixtureRunnerTests`, `FixtureRunnerCompilationTests`, `FixtureRunnerSeveralDiagnosticsTests`, `FixtureRunnerDiagnosticsTests` | 19 call sites pass `null` as `configurationText`; no other line changed | Finding 4 |

## Policy owners
`rg "WithConfigurationAsync" src tests scripts sdd/specs`: no match left. Each entry point has one method in `FixtureRunner`.

## Production diff size
`src` against `origin/main`: 4 files changed, 129 insertions(+), 38 deletions(-). This round: 2 files, 18 insertions(+), 64 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `--project tooling`, Debug, `CodeFixRunCommand` and `FixtureRunner`: 121 passed.
- `--project architecture`, Debug: 331 passed.

The collisions without `flock` were not measured again; the README text rests on the auditor's measurement and on the paragraph on `main` that this run had removed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

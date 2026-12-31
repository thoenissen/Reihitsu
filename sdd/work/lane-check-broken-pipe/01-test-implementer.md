Role: test implementer
Commit: 9f6ba2e686096c8d76f5afeea2b32db2f74c3477
Verdict: reproduced

The lane has no implementer, so this handover also covers the change of the test helper. `scripts/` and `src/` are unchanged.

## Changes

- `tests/Reihitsu.Tooling.Test/Helpers/StandInDotnetFixture.cs`: the stand-in `dotnet` reads its standard input to the end when `dotnet run` starts the app `lane-check.cs`, before it answers the `--wording-paths` query or gives a verdict. No other app, no build, and no test run reads it. The remarks state this.
- `tests/Reihitsu.Tooling.Test/Helpers/ScriptCheckoutFixture.cs`: new `StageFilesAsync`; the summary names the new use.
- `tests/Reihitsu.Tooling.Test/Unit/StandInDotnetFixtureTests.cs`: new.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StandInDotnetFixtureTests.LaneCheckSucceedsWithMoreChangedPathsThanAPipeHolds` | none (tool) | `StandInDotnetFixture`, `ScriptCheckoutFixture` | passes |
| `StandInDotnetFixtureTests.ScriptDoesNotWaitForTheEndOfItsStandardInput` (10 rows, one per script) | FC-003, the other side of the new condition | same, with a script that opens a named pipe as standard input | passes; also passed before the change |

The first test lists 500 changed files with names of 200 characters (about 100 KB). That is more than the 64 KiB a pipe holds, so `printf` blocks until the reader consumes the input or ends, and the outcome no longer depends on timing.

## Scenarios (bug fix)

Line endings do not matter here. Expected in every row: exit code 0 and an empty standard error.

| Scenario | Result | Observed |
|---|---|---|
| Stand-in as on `main`, 3 runs | red 3 of 3 | exit code 2; `lane-check.sh: line 98: printf: write error: Broken pipe`, then `lane-check.sh: could not read the wording paths from the classifier.` |
| Stand-in reads only for `--wording-paths` (temporary) | red, 1 run | exit code 2; `TEXT-ONLY PROOF: stand-in report` twice, then `lane-check.sh: line 125: printf: write error: Broken pipe`, which is the output the issue reports |
| Stand-in reads for both calls (committed) | green | exit code 0 |
| Stand-in reads for every app (temporary) | red, 1 run | 9 of the 10 rows of `ScriptDoesNotWaitForTheEndOfItsStandardInput` time out after 60 seconds; `build.sh` starts no app and passes. The first test times out too |

The issue did not observe the failure at line 98; the first row shows it.

## Not covered, and why

- The original small-input race of `ScriptsStartedAtOnceSucceed` was not measured; its cause is covered by the first test.
- A stand-in build that reads its standard input was not tried as a separate mutation; the `build.sh` row runs a build with an open input.
- The change to `scripts/lane-check.sh` that the issue names as an alternative: excluded by decision 1.
- The other failure classes concern analyzers, code fixes, and the formatter, which this change does not touch.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~StandInDotnetFixtureTests|FullyQualifiedName~ScriptOutputStreamTests|FullyQualifiedName~ScriptConcurrentBuildTests"
scripts/test.sh --project architecture
```

The first command covers every class that uses `StandInDotnetFixture`: 69 of 69 passed in each of 3 runs. Architecture: 375 of 375 passed.

## Follow-up candidates

_None._

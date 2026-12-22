Role: test implementer
Commit: 895bbfd (tests)
Verdict: tests written

Repair round 1, findings 2 and 3 of `05-auditor.md`. Both are test repairs; no script and no production code changed. No test carries a requirement tag: no spec covers the repository tooling.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptConcurrentBuildTests`, every existing test (assertions unchanged) | FC-017, finding 2 | `StandInDotnetFixture` with the new `ScriptCheckoutFixture` | pass, also while the real lock is held |
| `…TestScriptKeepsTheOptionsOfTheTestRunFromTheBuild` (12 rows) | FC-003, FC-017, finding 3 | `StandInDotnetFixture.ReadCalls` | pass |

**Finding 2.** Each test creates a checkout of its own: a temporary directory with a copy of `scripts/*.sh` and `scripts/lib/*.sh`, and a git commit for `lane-check.sh`. All scripts of one test share it, so they still share one lock, but not that of the repository. The 60-second limit stays. `ScriptOutputStreamTests` still runs the scripts of the repository: it has no time limit, so a held lock only makes it wait.

**Finding 3.** The rows pass every option that the split in `test.sh` lists, with a separate value, with `:` or `=`, or as a flag, as well as `--list-tests` with and without its value and the arguments behind `--`. `-p:Sample=1` stands among them. The `build` call must end in exactly `--verbosity minimal -p:Sample=1`, so an option or a value that gets through fails the row; the `test` call must hold all arguments in their order.

## Check that the guards bite

| Condition | Result |
|---|---|
| Lock of the repository held during the whole run of the class | 35 of 35 pass |
| `test.sh` without the `--` branch, `--logger`/`-l` (separate), `--logger`/`-l` (attached), `--blame`, the `text` value of `--list-tests`, or attached `--filter`, one at a time | the rows with that option fail, the others pass |
| Builds without the lock | all 10 rows of `ScriptsStartedAtOnceSucceed` fail |
| `flock` without `-o` | the 3 rows of `ScriptDoesNotWaitForAProcessAFinishedBuildLeft` fail |

The scripts were restored after each trial.

## Not covered, and why

- **Whether the listed options are the ones `dotnet test` has.** The stand-in cannot know it; the auditor compared the list with `dotnet test --help`.
- **Every option deleted one at a time.** Only the six deletions above were tried. The exact end of the `build` call covers the others in the same way.
- **`--blame-*` options with an attached value** match one pattern, so one of them is passed.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptConcurrentBuildTests|FullyQualifiedName~ScriptOutputStreamTests"
scripts/test.sh --project architecture
```

At the test commit: 58 passed and 331 passed.

## Follow-up candidates

_None._

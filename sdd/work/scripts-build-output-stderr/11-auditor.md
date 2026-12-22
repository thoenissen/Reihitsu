Role: auditor
Commit: 9919716ecb6ffc232d691ef0eaefab9e3f16ed50
Verdict: pass

## Scope
Repair round 2, delta against a0c580dbad4d33cd5d1b912dd3de825c249e6902. Head 9919716ecb6ffc232d691ef0eaefab9e3f16ed50, base `origin/main` 1eda53ff624e2587230c6a841feecd1ea9356500 (`git ls-remote`, merged into the head). Outside this run's folder, the delta is the two test files of 3a19945, as handovers 08 and 09 describe. `scripts/lane-check.sh tooling` still confirms the lane. The spec checker's handover 7bbcd48 was committed on top during the audit and changes only that file.

In addition, over the whole change: the test run that did not end, reported in handover 08 (section *Script runs that do not end*).

| Previous finding | Status | Evidence |
|---|---|---|
| 1 | closed | `format.sh . --check` is a row of `BuildErrorIsOnStandardErrorOnly`, which asserts exit code `2`; the weaker test and its summary are gone. Handover 08 shows the row red with `\|\| exit 1` |
| 2 | closed | `isAppCacheEmpty` and `DataDirectoryVariable` are deleted, with no use left in `tests/`; the assertions are unchanged |

## Script runs that do not end
**No test class of the default test run and no caller outside the tests behaves differently in this respect on this branch than on `origin/main`.**

Cause, shown by running:

- `dotnet test` sets `MSBUILDENSURESTDOUTFORTASKPROCESSES=1`, and the test host passes it on (read from the environment of the running test host). With it, MSBuild gives its worker processes the output streams of the build. A reusable worker outlives the build, so whoever reads the script's output through a pipe waits for the worker. From a normal shell the variable is absent, which is why the hint in `07-auditor.md` saw no wait.
- Of the eight scripts, only `format.sh` leaves such workers, because it builds a project. The other seven build a file-based app, and no worker process was left after any of their runs.
- `format.sh` does this on `origin/main` too, through the implicit build of `dotnet run --project`. On both trees, the file descriptors 1 and 2 of its two workers were the pipe the reader waited on.

Each script with its own new worker processes (a unique `MSBUILDNODEHANDSHAKESALT` per run), output read through a pipe, 40 to 60 s limit:

| Script | With the variable, `main` | With the variable, head | Without it, both trees |
|---|---|---|---|
| `format.sh` | script ends after 5 s, pipe stays open until the limit | the same | pipe closes with the script |
| `trace.sh`, `compile-fixture.sh`, `apply-fix.sh`, `trivia-free.sh`, `lane-check.sh`, `benchmark.sh`, `verify-text-only.sh` | pipe closes with the script | the same | pipe closes with the script |

A second run of the column "with the variable", after a source change in `Reihitsu.Core` before each script, gave the same result.

Test classes, in a real test host with its own new worker processes (`-e MSBUILDNODEHANDSHAKESALT=<unique>`):

| Test classes that start a changed script with a real build | Sets `MSBUILDDISABLENODEREUSE` | `main` | Head |
|---|---|---|---|
| `TraceScriptBuildOutputTests`, the deep nesting tests of `trace.sh`, `compile-fixture.sh`, and `apply-fix.sh` (run together with the text-only proof tests) | no; none starts `format.sh` | 23 passed, 216 s | 23 passed, 204 s |
| `CompileFixtureWrapperExitCodeTests`, `ApplyFixWrapperPositionalArgumentTests` (architecture tests) | no; none starts `format.sh` | 5 passed, 25 s | 5 passed, 23 s |
| `ScriptLockedCliPackageTests`; on the head also `ScriptBuildWarningTests` and `ScriptOutputStreamTests` | yes, the first two; the third uses a stand-in `dotnet` | 8 passed, 56 s | 38 passed, 82 s |

Counter-check, with the variable `MSBUILDDISABLENODEREUSE` removed from the tests in the worktrees: the `format.sh` row of `ScriptLockedCliPackageTests` did not end within 70 s on `main` and on the head, nor did the `format.sh` row of `ScriptBuildWarningTests`; the other six rows of `ScriptBuildWarningTests` passed in 25 s. So the ten minutes of handover 08 come from that one row, and the test's variable is necessary and sufficient.

Callers outside the tests: `rg` finds no workflow and no file under `.claude` that starts one of the eight scripts through a pipe or a command substitution. The only such caller is `lane-check.sh`, which reads `verify-text-only.sh`; it ended normally on both trees, with and without the variable.

## Findings
_None._

## Guard scope
_N/A — the repair changes no predicate, guard, or exemption._

## Policy ownership
_N/A — the repair changes no policy; the owners recorded in `07-auditor.md` are byte-identical._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BuildErrorIsOnStandardErrorOnly`, 7 rows | A failed build gives exit code `2`, empty standard output, and the error on standard error | Exit code `1`, or any output | `StandInDotnetFixture` | adequate; `trace.sh` is pinned in `TraceScriptBuildOutputTests` |
| `BuildWarningsAreOnStandardErrorOnly`, 7 rows | The warnings of a real build reach standard error only | The injected code on standard output, no project that reports, or a missing warning | `InjectedBuildDiagnostic` | adequate; the deleted parameter weakens nothing, because a run without a warning still fails on `GetReportingProjects` |

## Failure classes dismissed
- FC-017, FC-031: checked, both closed (*Scope*); the summaries and the comment on `DisableNodeReuseVariable` describe the code.
- FC-003: both sides of the build result are tested for every script.
- FC-001, FC-002, FC-015, FC-016, FC-044: no guard or policy moved.
- FC-004 to FC-014, FC-018 to FC-030, FC-032 to FC-036, FC-038 to FC-043, FC-045, FC-046, and the class matrices: the repair changes two test files and no compiled production code; the reasons in `07-auditor.md` hold.
- FC-037: no text-only claim is made.

## Architecture findings
_None._

## Hints
- A future test that starts `format.sh` with a real build must set `MSBUILDDISABLENODEREUSE=1`, as the two existing ones do. This holds on `main` as well.
- `timing.log`: the auditor's `test.sh` runs include experiments on `main` and in changed worktrees. The two `tooling` runs at 13:29 and 13:33 are a first attempt that did not reach new worker processes; three runs stopped after 70 s are not logged.
- When cleaning up, the auditor's process filter was too wide and also stopped two `VBCSCompiler` processes (5713 and 7576, started 13:02 and 13:03) that it had not started. The next build starts them again, so it can take longer.

## Follow-up candidates
_None._

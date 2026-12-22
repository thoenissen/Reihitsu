Role: test implementer
Commit: bb38942 (scripts the tests ran against; the tests are in the commit that adds this file)
Verdict: tests written

Repair round 2, findings 1 and 2 of `07-auditor.md`. Only the two test files below changed.

## Tests

No test carries a requirement tag: the scripts are tools without a spec. All files are in `tests/Reihitsu.Tooling.Test/Unit`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptOutputStreamTests.BuildErrorIsOnStandardErrorOnly`, new row `format.sh . --check` (finding 1) | none; FC-003, FC-017 | `StandInDotnetFixture` | green; exit code `2`, empty standard output, build error on standard error |
| `ScriptBuildWarningTests.BuildWarningsAreOnStandardErrorOnly` (finding 2) | none; FC-031 | `InjectedBuildDiagnostic` | green, 7 rows |

- Finding 1: `FormatScriptReportsABuildErrorOnStandardErrorOnly` and its outdated summary are deleted; the new row replaces it with the stricter exit code. The helper `RunWithFailingBuildAsync` had one caller left and is now part of that test.
- Finding 2: the parameter `isAppCacheEmpty` and `DataDirectoryVariable` are deleted. The scripts build on every run, so the two rows need no empty app directory. All assertions of the test are unchanged. This replaces the statement in `01-test-implementer.md` about an empty `XDG_DATA_HOME`.

## How the assertions were shown to fail

Each change was made alone to the scripts in a discarded worktree with the repaired tests.

| Change to the scripts | Result |
|---|---|
| `format.sh`: `\|\| exit 1` after `reihitsu_build_app` | 1 of 23 cases of `ScriptOutputStreamTests` red: the new row, expected `2`, actual `1` |
| `reihitsu_build_app` without `>&2` | `ScriptBuildWarningTests` 7 of 7 red: the injected code is on standard output, for `benchmark.sh` and `verify-text-only.sh` too |
| `benchmark.sh` and `verify-text-only.sh` back to the implicit build of `dotnet run`, with cached apps | exactly these two rows red: "The build reported no warning, so the run shows nothing" |

On the unchanged scripts, both classes passed twice in a row (30 cases), so the rows do not depend on whether an app is cached.

## Not covered, and why

- A first build without a cached app has no row of its own any more: it goes through the same `reihitsu_build_app` call as every other build. In the worktree of the second table row, whose apps had not been built before, the rows reported their warnings as well.
- `DisableNodeReuseVariable` stays, and its comment is correct. Without the variable and with new MSBuild worker processes, the test run did not end for about ten minutes, until those processes were stopped. The hint in `07-auditor.md` that worker processes do not hold the streams holds for a script started from a shell, not for one started by a test. With the variable and new worker processes, the 30 cases took 35 s. `TraceScriptBuildOutputTests`, which does not set it, also passed with new worker processes (3 cases, 23 s).

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests|FullyQualifiedName~ScriptBuildWarningTests"
```

`scripts/test.sh --project architecture` passed with these files (331 tests).

For the run's note: `timing.log` holds two runs of this role of about ten minutes each. They are the experiment without `DisableNodeReuseVariable`, not the cost of the tests. Four runs are missing from the log, because the variables were not set for them: the architecture run (its tests took 52 s) and the three failing runs in the worktree.

## Follow-up candidates

_None._

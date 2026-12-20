Role: test implementer
Commit: 19c91cf (HEAD; merge of origin/main 6ad0a9e in progress, not committed)
Verdict: tests written

Merge-conflict pass. The prompt carried no intended fix or verdict to ignore.

## Resolution of `tests/Reihitsu.Tooling.Test/Helpers/TimingLogFixture.cs`

Both sides kept; no test assertion changed.

- `FakeDotnetScript`: this run's line that records every argument into `FAKE_DOTNET_ARGUMENTS` comes first, then main's `.csproj` detection, the `FAKE_DOTNET_CALLS` record, and the `FAKE_DOTNET_FAILING_PROJECTS` early exit. Recording the arguments before the failing-project exit means a failed project's invocation is still recorded.
- The doc comment of `FakeDotnetScript` describes both behaviors; `ArgumentSeparator` kept.
- The environment reset clears `FAKE_DOTNET_ARGUMENTS`, `FAKE_DOTNET_CALLS`, and `FAKE_DOTNET_FAILING_PROJECTS`.
- `ReadDotnetInvocationsAsync` (this run) and `ReadTestProjectRuns` (main) both kept. Main's `RecordTestProjectRuns` and `FailProjects` and this run's `RecordDotnetArguments` merged without conflict.

`scripts/build.sh --no-install` succeeded (0 warnings, 0 errors); it does not use `scripts/test.sh`. `scripts/format.sh` changed nothing. Only the file and this handover are staged; `scripts/test.sh` untouched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| no new or changed tests | — | — | — |

## Not covered, and why

No test was run: the Tooling tests execute `scripts/test.sh`, which still holds conflict markers.

The implementer must, once `scripts/test.sh` is resolved:
- run `scripts/test.sh --project tooling` in full: the `TestScriptCostSelectionTests` and `TestScriptTimingLogTests` of this run, and main's tests that use `RecordTestProjectRuns`/`FailProjects`, must pass against one stand-in;
- check that main's failing-project handling in `scripts/test.sh` and the cost filter both apply: a cost exclusion `--filter` must not change which project name the stand-in records, and a combined run must still log and exit as main's tests expect;
- run `scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests|FullyQualifiedName~TestScriptProjectSelectionTests"`.

## Commands

```shell
scripts/test.sh --project tooling
scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests|FullyQualifiedName~TestScriptProjectSelectionTests"
```

## Follow-up candidates

_None._

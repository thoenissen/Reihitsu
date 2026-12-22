Role: test implementer
Commit: fd26a5aa12c00333f06532c77bc8b77dfa05f123 (production code at this commit; the test change is in this handover's own commit)
Verdict: tests written

Repair round 3, finding 1 of `07-auditor.md`. `scripts/trace.sh` is unchanged. The prompt carried no intended fix beyond pointing at the audit's suggested change.

## Tests

In `tests/Reihitsu.Tooling.Test/Unit/TraceScriptBuildOutputTests.cs`, no requirement tag (a tool).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BuildWarningsDoNotReachTheTraceReport`, both rows | FC-017; `scripts/README.md`: everything the build reports, warnings and errors alike, goes to standard error | `RepositoryScriptRunner.RunAsync` | green |
| `BuildErrorIsReportedOnStandardError` | none; assertions unchanged, only the shared injection helper changed | same | green |

The injected diagnostic now names its project, and each project leaves a marker file of its own instead of all writing one. The warning test asserts, for every marker, that standard error holds that project's warning. This is stricter than the suggested check for the diagnostic code alone, which one surviving warning satisfies although the README says "everything".

## Evidence

Run in a temporary worktree (removed), with only the `dotnet build` line of `trace.sh` changed.

| Script | Result | Observed |
|---|---|---|
| head | 3 passed | |
| `dotnet build "$trace_app" --verbosity quiet -clp:ErrorsOnly >&2` (the audit's case) | both warning rows fail, the error test passes | standard error empty; the first missing warning is that of `trace.cs` |
| `dotnet build "$trace_app" --verbosity quiet \| head -n 1 >&2` | both warning rows fail, the error test passes | standard error holds the warning of `Reihitsu.Core` alone |

In both violating runs the new assertion is the one that fails; the earlier assertions on standard output and the exit code hold.

## Not covered, and why

- Build messages below a warning, and warnings raised while a project is evaluated: the README names warnings and errors; the audit observed evaluation warnings on standard error, and they take the same stream as the asserted ones.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests"
scripts/test.sh --project architecture
```

Now: 3 passed; architecture 331 passed.

## Follow-up candidates

_None._

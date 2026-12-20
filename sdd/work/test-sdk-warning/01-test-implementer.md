Role: test implementer
Commit: 3a734cf (head when the observations were taken; this handover is committed on top)
Verdict: no new test (reproduced by observation)

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| _None._ | | | |

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest"` | n/a | `scripts/test.sh` (with its `--blame-hang-timeout` arguments) | reproduced | The line `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found, falling back to a user-private temporary directory. This is most likely caused by an outdated Microsoft.NET.Test.Sdk package reference in the test project.` is printed after the `Passed!` summary; expected: no such line |
| Plain `dotnet test tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj -c Release --no-build --verbosity minimal --filter ...`, no blame arguments | n/a | `dotnet test` without `scripts/test.sh` | reproduced | Same line printed; the warning does not depend on the options `scripts/test.sh` adds |
| Same plain call with `--blame-hang-timeout 5m` | n/a | `dotnet test` with a blame collector | reproduced | Same line printed |

Observations, not a diagnosis: the message text is a UTF-16 resource string in `$HOME/.dotnet/sdk/11.0.101/Microsoft.TestPlatform.CrossPlatEngine.dll` (the SDK's own vstest.console), next to the `ArtifactProcessingManager.CollectArtifacts` strings; it is not in the `Microsoft.NET.Test.Sdk` 18.12.0 or `Microsoft.TestPlatform.TestHost` 18.12.0 packages in the NuGet cache. The SDK's `dotnet.dll` holds the strings `VSTEST_ARTIFACTS_DIRECTORY`, `VSTEST_ARTIFACTS_BASE_DIRECTORY`, and `Artifacts directory variable set VSTEST_ARTIFACTS_DIRECTORY:`. nuget.org lists `Microsoft.NET.Test.Sdk` 18.12.1 and 18.13.0 as newer than the referenced 18.12.0 (and `Microsoft.TestPlatform.TestHost` 18.13.0).

## Not covered, and why
- **A test that the warning is absent.** The goal is a line in the output of a real `dotnet test` run, printed by the installed SDK's vstest.console depending on the SDK version and the restored test-platform packages. A test would have to run a nested real `dotnet test` (restore, build, test host) from inside a test run: slow, network- and SDK-version-dependent, and it would duplicate what the validator's default `scripts/test.sh` run already shows — the validator and the auditor check the warning's absence in that run's output, with the command in the first scenario row as the reproduction.
- **A test that pins the remedy** (a `Microsoft.NET.Test.Sdk` version in every `tests/*/*.csproj`, or a variable `scripts/test.sh` exports, checked through `TimingLogFixture`'s fake `dotnet`). The remedy is not decided yet (the issue lists three candidates), and such a test would mirror the change instead of its effect: it passes with a version or variable that does not remove the warning, and fails a later correct remedy (FC-017 in the other direction: asserting a means, not the behavior). The second plain `dotnet test` row shows the warning is not caused by the options `scripts/test.sh` passes, so there is no script condition to pin on both sides.
- **Existing coverage of `scripts/test.sh`.** `Reihitsu.Tooling.Test` (`TestScriptTimingLogTests`, `TestScriptFailureReportTests`, `TestScriptCostSelectionTests`) and `Reihitsu.ArchitectureTests` (`TestScriptProjectSelectionTests`) pin the script's project selection, timing log, failure report, and cost selection. If the implementer changes `scripts/test.sh`, those classes must stay green; none asserts anything about this warning, so none needs updating now.
- **Failure-class walk.** The catalog's classes concern analyzers, code fixes, the formatter, and audits of comment-only changes; none reaches a package reference or a script environment variable. No matrix of *Matrices for every change* applies (no declaration, trivia, code-fix, or formatter change).

## Commands
```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-sdk-warning/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest" 2>&1 | grep VSTEST_ARTIFACTS_DIRECTORY
# expected after the change: no output
scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScript"   # when scripts/test.sh changes
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._

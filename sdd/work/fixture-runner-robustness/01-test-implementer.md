Role: test implementer
Commit: 75993d8
Verdict: #2293: reproduced; #2315: reproduced

The prompt carried no intended fix or verdict to ignore. Issue #2315 lists two ways it could be fixed ("parse on a thread with a fixed, larger stack", "map an insufficient-stack failure to `parse-error`"). Those are proposals, so the tests accept either one and do not choose between them.

## thoenissen/Reihitsu#2293

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesTheFixOfTheSecondDiagnosticWhenTheFirstIsWithheld` (LF, CRLF rows) | reproduction; FC-003, line endings | `FixtureRunner.RunAsync` with `MarkerReportingFakeAnalyzer` + `MarkerSelectiveFakeCodeFix` (new) | red (`Iterations` 0, expected 1) |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesTheFixOfTheThirdDiagnosticWhenTheFirstTwoAreWithheld` | position matrix (three elements) | same | red |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesEveryOfferedFixBehindAWithheldFirstDiagnostic` | loop over iterations | same | red |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesTheEarliestOfferedFixFirst` | source order of the offered fixes (cap 1, `NotConverged`) | same | red (`NoFixOffered`) |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncAppliesTheFixOfTheFirstDiagnosticWhenALaterOneIsWithheld` | FC-003 other side (fixable first) | same | green |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncReportsNoFixOfferedWhenEveryDiagnosticIsWithheld` | FC-003 other side (none offered: `NoFixOffered`, 0 iterations, source unchanged) | same | green |
| `FixtureRunnerSeveralDiagnosticsTests.RunAsyncFixesEveryDiagnosticWhenNoneIsWithheld` | stable behavior (`Fixed`, 2 iterations) | same | green |
| `CodeFixRunCommandSeveralDiagnosticsTests.DiagnosticsOnlyListsBothComparisonsOfTheWithheldThenFixableFixture` | pins the fixture: RH3005 reports (5,18) and (10,18) | `CodeFixRunCommand.ExecuteAsync --diagnostics-only` | green |
| `CodeFixRunCommandSeveralDiagnosticsTests.ExecuteAsyncAppliesTheFixOfALaterDiagnosticWhenTheFixOfTheFirstIsWithheld` | reproduction on the reported shape (RH3005, FC-034) | `CodeFixRunCommand.ExecuteAsync` | red (no diff; expected `-        return 5 == value;` / `+        return value == 5;` once per arm, the `/* kept */` line untouched, status `no-fix-offered`, exit 0) |

No requirement tags, because no spec covers `Reihitsu.Tooling`.

These are the expected values I chose (the issue's goals are proposals; the lead can adjust them):
- The runner asks for actions on each diagnostic in source order and applies the first action it is offered.
- An arm whose only diagnostics left are ones with a withheld fix ends as `no-fix-offered`, with its iteration count and the diff of the fixes it applied.
- `Fixed` stays reserved for the diagnostic disappearing entirely.

### Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| fake rule, first withheld, second offered | LF, CRLF | `FixtureRunner.RunAsync` | reproduced | `NoFixOffered`, 0 iterations, source unchanged vs. 1 iteration, second fixed |
| RH3005: `5 == /* kept */ value` then `5 == value` | LF, CRLF | `apply-fix` code-fix mode (`CodeFixRunCommand`) | reproduced | `no-fix-offered`, no diff vs. diff swapping the second comparison |

### Not covered, and why

- **Saying which diagnostic produced the result, or a status per diagnostic.** The issue proposes this, but it gives no output format. No test pins the arm's header or summary format beyond the existing tokens. If the lead wants a per-diagnostic line, its format is a decision for the lead, and it needs a test before the implementer writes it.
- **`RegisteredActions` (the `N action(s)` count) is not asserted when a later diagnostic is fixed.** Its meaning for that case is not decided.
- **Existing tests checked for output the change alters.** `CodeFixRunCommandTests.ExecuteAsyncReportsNoFixOfferedForDirectiveBearingFieldAtSuccessExitCode` and `CodeFixRunCommandLanguageVersionTests.ExecuteAsyncAnalyzerReportsForTheProjectVersion` both assert `no-fix-offered`. Each has a single diagnostic, so neither is affected, and I left both unchanged.
- **Failure classes that do not apply.** The trivia, rewrite, formatter, and unsupported-shape classes (FC-004 to FC-014, FC-019 to FC-030, FC-038 to FC-045) concern analyzer, fix, or formatter output. This change only alters which diagnostic the runner asks for actions on. FC-008 (stale positions) is reached: every iteration re-analyzes, and `RunAsyncAppliesEveryOfferedFixBehindAWithheldFirstDiagnostic` covers a second fix after the first one shifted the text.

### Commands

```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fixture-runner-robustness/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~FixtureRunnerSeveralDiagnosticsTests|FullyQualifiedName~CodeFixRunCommandSeveralDiagnosticsTests"
```

Observed on 75993d8: 6 failed and 4 passed, as in the table.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2315

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ApplyFixScriptDeepNestingTests.DiagnosticsOnlyClassifiesADeeplyNestedFixtureTheSameWayUnderEveryStackSize` (N = 6400, N = 1600) | reproduction; FC-033 (environment normalized the scenario away) | `RepositoryScriptRunner.RunProcessAsync`: `bash -c 'ulimit -s <KB> && shift && exec bash scripts/apply-fix.sh …' --no-install` at 1024, 2048, 8192 KB | red (1024 KB: `Stack overflow.` on stderr, no arm line, no summary) |
| `ApplyFixScriptDeepNestingTests.CodeFixRunClassifiesADeeplyNestedFixtureUnderASmallStack` (N = 6400, 1024 KB) | counterpart entry point (`RunAsync` instead of `CollectDiagnosticsAsync`) | same, code-fix mode | red (`Stack overflow.`) |

What each run asserts:
- no `Stack overflow` on stderr;
- one `== Deep.cs [LF] == <status>` line and one `== Deep.cs [CRLF] == <status>` line, with the same status;
- the mode's summary line;
- an exit code that matches the status (`parse-error`, `analyzer-failure`, `invalid-result`: 2; `not-converged`, `no-progress`: 1; otherwise 0).

The diagnostics-only test also asserts that the listing (from the first arm header through the summary) and the exit code are identical under all three stack sizes. The stack size is the variable that differs between the reported runs, so this is how the test checks "the same result on repeated runs" deterministically. Which classification is right (`no-diagnostic` or `parse-error`) is left open, as the issue leaves it.

The class is `[DoNotParallelize]` because each test starts `dotnet run scripts/apply-fix/apply-fix.cs`, and parallel builds of one file-based app could collide. On Windows, or without bash, `RequireBash` makes the tests inconclusive, as the other script tests do. Cost now: 13 s, because every test fails on its first run. Once the tests pass, expect up to 7 script runs of about 16 s each for N = 6400 at 8 MB.

### Scenarios (bug fix)

Every row ran `scripts/apply-fix.sh` on 75993d8 with the issue's generator, in `/tmp/repro2315`.

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| N = 1600, 6400, 12800, 25600, default `ulimit -s` 8192 | LF, CRLF | `--diagnostics-only RH3002` | not reproduced | `no-diagnostic` for both arms, exit 0 (25600 took 4 min) |
| N = 1600, 6400 with `DOTNET_DefaultStackSize` 0x100000, 0x80000, 0x40000 | LF, CRLF | `--diagnostics-only RH3002` | not reproduced | `no-diagnostic`, exit 0 |
| N = 1600, `ulimit -s 2048` | LF, CRLF | `--diagnostics-only RH3002` | not reproduced | `no-diagnostic`, exit 0 |
| N = 6400, `ulimit -s 2048` | LF / CRLF | `--diagnostics-only RH3002` | reproduced (unstable verdict) | LF `parse-error`, CRLF `no-diagnostic` in the same run, exit 2, vs. one classification for the fixture |
| N = 1600, `ulimit -s 1024` | – | `--diagnostics-only RH3002` | reproduced (crash) | `Stack overflow.` in `SyntaxParser.get_CurrentToken` (repeated 848 times), no arm line, no summary; wrapper exit 2 from the dead process |
| N = 6400, `ulimit -s 1024` | – | `--diagnostics-only RH3002` | reproduced (crash) | `Stack overflow.`, `LanguageParser.ScanType` (repeated 3801 times), no classification |
| N = 6400, `ulimit -s 1024` | – | code-fix mode `RH3002` | reproduced (crash) | `Stack overflow.`, no classification |

The lead's intake check ran at the default 8 MB stack. The crash and the unstable verdict show only under a smaller process stack.

### Not covered, and why

- **The default stack (8 MB) on its own.** Every arm already classifies there, and the 8192 KB run in the diagnostics-only test pins it.
- **Failure classes outside this issue.** Analyzer, fix, and formatter classes do not apply. Running the tool is the surface this issue is about, so FC-033 applies, and the stack-size dimension covers it.

### Commands

```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fixture-runner-robustness/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~ApplyFixScriptDeepNestingTests"
```

Observed on 75993d8: 3 failed.

### Follow-up candidates

- **`scripts/compile-fixture.sh` crashes on the same fixture** (`Reihitsu.Tooling`, `CompileFixtureCommand`). Under `ulimit -s 1024` with N = 6400 it ends with `Stack overflow.` in `LanguageParser.ScanType`, exit 2 and no per-file report. This is a sibling entry point of the same tool (FC-016). It is tooling, so the follow-up filter does not apply. Whether this run covers it is the lead's scope decision. I wrote no test for it.

## Whole run

- `scripts/test.sh --project architecture`: 331 passed.
- New files:
  - `tests/Reihitsu.Tooling.Test/Helpers/MarkerReportingFakeAnalyzer.cs`
  - `tests/Reihitsu.Tooling.Test/Helpers/MarkerSelectiveFakeCodeFix.cs`
  - `tests/Reihitsu.Tooling.Test/Unit/FixtureRunnerSeveralDiagnosticsTests.cs`
  - `tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandSeveralDiagnosticsTests.cs`
  - `tests/Reihitsu.Tooling.Test/Unit/ApplyFixScriptDeepNestingTests.cs`
- All new files are formatted with `scripts/format.sh`.

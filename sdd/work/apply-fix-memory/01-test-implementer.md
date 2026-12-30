Role: test implementer
Commit: 5efe20d7075398873ce1467d121e403ca6d684f8
Verdict: reproduced

No requirement covers this tool, so no test carries a requirement tag.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ApplyFixScriptMemoryTests.DiagnosticsOnlySweepDoesNotAddUpMemoryOverItsFixtures` | none (tool); the reported memory growth | `PeakMemoryScriptRunner` (new) | red: 3198 MB, limit 768 MB |
| `ApplyFixScriptMemoryTests.CodeFixSweepDoesNotAddUpMemoryOverItsFixtures` | none (tool); the same growth in code-fix mode | `PeakMemoryScriptRunner` | red: 3647 MB, limit 768 MB |
| `CodeFixRunCommandSweepTests.DiagnosticsOnlyReportsEveryArmInOrdinalPathOrder` | none; characterization: whole output and exit code of a mixed sweep | `CodeFixRunCommand.ExecuteAsync` | green |
| `CodeFixRunCommandSweepTests.CodeFixRunReportsEveryArmInOrdinalPathOrder` | none; characterization: every arm header, the summary, and the exit code of a mixed sweep | same | green |
| `CodeFixRunCommandSweepTests.CodeFixRunDoesNotShowAFixtureTheOtherFixtures` | none; characterization: `scripts/README.md`, each fixture is the only document of its project | same | green |

## Scenarios (bug fix)

All runs: 4 cores, 16 GB, `RH7101` over fixtures of one class with one combined field declaration, unless stated.

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| 20 fixtures, `--diagnostics-only` (test) | LF and CRLF, both in every sweep | script | reproduced | 3193 MB idle, 3198 MB with 8 busy loops next to it; expected below 768 MB |
| 6 fixtures, code fix (test) | LF and CRLF | script | reproduced | 3644 MB idle, 3647 MB loaded; expected below 768 MB |
| 200 fixtures of the issue's size, `--diagnostics-only RH8302` | LF and CRLF | script | reproduced | 10.7 GB, 18 s |
| 200 fixtures of the issue's size, code fix `RH7101` | LF and CRLF | script | reproduced | 5.8 GB, 59 s |

The code-fix mode therefore has the same problem as the mode the issue names. It needs fewer fixtures to reach 3 GB, because an arm with one fix compiles or analyzes four projects and a diagnostics-only arm one.

## Why the memory tests are reliable

- **What is measured.** `VmHWM` of the app process alone, read from `/proc` every 25 ms; the kernel keeps the peak, so a slow or late read loses only what is added after the last read. Build, shell, test host, and other processes do not count. A run in which the app was never seen fails, so a missed measurement is never green. Without `/proc` (not Linux) the test is inconclusive.
- **Machine dependence.** The runtime sizes its generation 0 budget from the processor cache, and today's peak depends on it: 3197 MB with a budget of 256 MB, 1196 MB with 16 MB (20 fixtures, diagnostics-only); 3645 MB and 1378 MB (6 fixtures, code fix). This sandbox reports a 504 MB cache; a CI machine may have much less. The helper therefore fixes the budget at 256 MB (`DOTNET_GCgen0size`) and workstation collection (`DOTNET_gcServer=0`). It also removes the `GLIBC_TUNABLES` that `test.sh` sets, which a caller of the script does not have (it changed nothing: 3482 MB with, 3488 MB without).
- **Effect of load and memory size.** Eight busy loops on four cores changed the peak by less than 0.2 %. Not measured: a machine short of memory. There the runtime can only collect more often, which lowers the peak, so it can hide a regression but not fail a repaired tool.
- **The threshold, 768 MB for both modes.** Peaks with the fixed budget:

| Mode | Today, 1 fixture | Today, test's sweep | Disposable changed copy, 1 fixture | Disposable changed copy, test's sweep |
|---|---|---|---|---|
| diagnostics-only | 285 MB | 3197 MB (20 fixtures) | 197 MB | 212 MB |
| code fix | 655 MB | 3645 MB (6 fixtures) | 208 MB | 225 MB |

  The limit was derived from the first two columns: above what one fixture costs today even though nothing is released during it, and at about a quarter of today's sweep. The last two columns only check that a tool that does not grow with its fixtures stays clear of it, by a factor of more than three; they come from a throw-away worktree, since deleted, and no expected value was taken from it. Both memory tests and the three sweep tests passed there, idle and under the same load. Even at the 16 MB budget, today's sweeps stay above the limit.
- **Limits of the tests.** They bound the growth over 40 and 12 arms, not a 200-fixture sweep: a rest of about 10 MB per diagnostics-only arm would pass. The issue's sweep of 200 has to be measured by hand after the change. A red run needs up to 3.7 GB; the class is `[DoNotParallelize]`.
- **Cost.** 5 to 6 s each while red, with the app built. The first of them pays for the app's Debug build when no earlier test did (71 s in a fresh worktree).

## Existing tests that pin results, order, and exit codes

- Exit codes and every status in code-fix mode: `CodeFixRunCommandTests` (0 for fixed, no-diagnostic, no-fix-offered; 1 for not-converged; 2 for parse-error and errors to run), `FixtureRunnerTests`, `FixtureRunnerSeveralDiagnosticsTests`, `FixtureRunnerCompilationTests`.
- Listing, source order within a fixture, LF before CRLF, summary, and exit codes in diagnostics-only mode: `CodeFixRunCommandDiagnosticsOnlyTests`, `FixtureRunnerDiagnosticsTests`.
- Language version and `--config` per sweep: `CodeFixRunCommandLanguageVersionTests`, `CodeFixRunCommandConfigurationTests`.
- Stack independence through the script: `ApplyFixScriptDeepNestingTests`.
- `compile-fixture`, which shares `FixtureRunner`: `CompileFixtureCommandTests`, order included.
- Not pinned before, now by `CodeFixRunCommandSweepTests`: the order of the fixtures in the two `apply-fix` modes, results behind an unparseable fixture, and the isolation of fixtures whose names collide.

These classes, 140 tests with the sweep tests, and the architecture tests are green on the unchanged tool.

## Not covered, and why

- Memory of `compile-fixture.sh`: outside the issue, not measured.
- Formatter, code-fix, trivia, and directive classes and matrices: no rewrite, no rule, and no formatter phase is touched.
- FC-046 (cost): run time is not asserted; the issue does not ask for it.

## Commands

```bash
scripts/test.sh --project tooling --filter "FullyQualifiedName~ApplyFixScriptMemoryTests|FullyQualifiedName~CodeFixRunCommandSweepTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommand|FullyQualifiedName~FixtureRunner|FullyQualifiedName~ApplyFixScriptDeepNesting|FullyQualifiedName~CompileFixtureCommandTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

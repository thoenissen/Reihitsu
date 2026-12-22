Role: auditor
Commit: 41053aff70523b9d676d264853202ebb981aa990
Verdict: findings

## Scope
Full audit of thoenissen/Reihitsu#2410. Head `41053aff70523b9d676d264853202ebb981aa990`, base `c4d9a26be7aaf1a0b9da3724a698d506207a207a` (`git ls-remote` repeated: unchanged, and merged into the head). The diff is what the handovers describe. `scripts/lane-check.sh tooling`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

How the script was checked: it ran from a `git archive` copy of the head outside the repository, with diagnostics injected through `CustomBeforeMicrosoftCommonTargets`.

| Run (`A.cs --passes 1 --no-install`) | Exit | Standard output | Standard error |
|---|---|---|---|
| No build output, `ulimit -s 1024` | 1 | the trace | empty |
| Warm | 1 | same bytes | empty |
| Every project's build warns, and prints a high-importance message | 1 | same bytes | the 5 warnings |
| Every project warns while it is evaluated (MSB4011) | 1 | same bytes | the warnings |
| Every project's build errors | 2 | empty | the error |
| Plain run after the failed build | 1 | same bytes | empty |
| `Configuration=Release` in the environment | 1 | same bytes | empty |
| Missing file, `--passes 0`, no argument | 2 | not separated in this run | the trace's own message |

The two sentences of 72e28ce hold. `scripts/README.md`: `format.sh` and all script apps build without a configuration option, so in Debug. `.github/dotnet-coverage.settings.xml`: `TextOnlyProofFixture` starts an app directly with `dotnet run`, the deep-nesting tests start theirs through a wrapper, and the conclusion about Debug copies is unchanged.

The issue's failure on the base: the `sonarcloud` job of c4d9a26 (run 50989909920) fails only in the two `TraceScriptDeepNestingTests` rows, 2 of 508, with Sonar warnings in a different order. No other test of the job fails. The job has not run on this head.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Tooling.Test/Unit/TraceScriptBuildOutputTests.cs`, `BuildWarningsDoNotReachTheTraceReport` | FC-017 | – | PR-introduced | The diff documents in `scripts/README.md` that "everything that build reports, warnings and errors alike, goes to standard error". Only the error half is asserted. With `dotnet build "$trace_app" --verbosity quiet -clp:ErrorsOnly >&2`, the warning run gives the same standard output, the same exit code, and an empty standard error, and the error run still names the error and exits 2: every assertion of the class holds on those observations while warnings are lost. The members of the class: standard output without warnings, standard output without errors, exit codes 0, 1, and 2, and the error on standard error hold; the warning on standard error is the one that is not asserted. The code itself behaves as documented. | Assert in that test that `error` contains `DiagnosticCode` |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Stop with exit 2 before tracing (`dotnet build ... \|\| exit 2`) | the exit code of the build alone | the `case` on the exit code of `dotnet run`, which maps `11` to 1 and everything but 0 to 2 | A build failure gave 2 before through the `case` and gives 2 now; launch and trace failures still pass through the `case` | ok |
| Which build output is redirected | the whole standard output of `dotnet build`, evaluation and restore included | `dotnet run --no-build`, which still evaluates the project and runs its run-arguments target | agree for every build diagnostic; see the hint for the target | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which stream a wrapper's build output goes to | `scripts/trace.sh`; still on standard output in `apply-fix.sh`, `compile-fixture.sh`, `trivia-free.sh`, `lane-check.sh`, `format.sh`, `benchmark.sh`, `verify-text-only.sh`; no shared helper in `scripts/lib/` | not a finding: the difference is recorded (`00-lead.md`, decision 1) and goes to a tooling follow-up. No other test of the job depends on it: the deep-nesting tests of `compile-fixture.sh` and `apply-fix.sh` compare reports from their first header on (`CapturedOutput.FromFirstHeader`) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BuildWarningsDoNotReachTheTraceReport`, both rows | the warning run has the standard output and exit code of a run without warnings | any build line on standard output, or another exit code | `RepositoryScriptRunner.RunAsync`, streams captured apart; the marker file proves that the injected target ran | strong for standard output and the exit code; finding 1 for standard error |
| `BuildErrorIsReportedOnStandardError` | a failed build exits 2, names its error on standard error, and prints nothing on standard output | the error on the other stream, a trace, another exit code | same | adequate |
| `TraceScriptDeepNestingTests`, unchanged | the same report under every stack size | raw standard output differs | `StackLimitedScriptRunner` | adequate; it now compares the trace alone |

`TraceScriptBuildOutputTests` was run on the head: 3 passed.

## Failure classes dismissed
- FC-001, FC-002, FC-003: the only new condition is an exit code; see *Guard scope*.
- FC-015, FC-016: the other wrappers; see *Policy ownership*.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045, and the class matrices: the diff touches no analyzer, code fix, formatter phase, or precheck.
- FC-046: no code on the analyzer path.
- FC-031: the comments in `trace.sh`, the test's documentation comments, and the README describe the new code; the comment at the end of `scripts/trace/trace.cs` is still true of `dotnet run`.
- FC-032: no compiled production change.
- FC-033, FC-034: the test implementer ran the issue's own tests red under injected compiler warnings, and the implementer ran them green under the same injection.
- FC-035: the expected output is a plain run of the same script, and the exit codes are the documented ones.
- FC-037: no text-only claim is made.

Checks 9, 10, and 11: no edit outside the run's scope; no visible surface changes; no code within the scope of the special-case rule.

## Architecture findings
_None._ That each wrapper owns its own build and run command is pre-existing and belongs to the follow-up below.

## Hints
- `dotnet run --no-build` still runs the project's `ComputeRunArguments` target. A warning injected in front of that target does reach standard output. No target of this repository warns there, and whether the Sonar scanner's targets hook in there was not checked; the job's log on main shows only compiler warnings.
- The issue's "Done when" (the `sonarcloud` job passes and uploads) is shown only by that job on the run's final commit. The new tests add a deliberately failing build of the `src` projects inside the scanner's begin/end window; that this leaves `Sonarscanner end` working is not established here.

## Follow-up candidates
- Tooling, already listed in `00-lead.md`: the seven other wrappers and the installer output. Structural cause: every wrapper owns its own `dotnet run` call and no shared helper decides the stream.
- Tooling, new: two wrappers that build `src/Reihitsu.Cli` at the same time can fail with "The process cannot access the file '.../src/Reihitsu.Cli/bin/Debug/Reihitsu.Cli.1.8.0.nupkg' because it is being used by another process", because the project sets `GeneratePackageOnBuild`. Pre-existing: with the package deleted before each round of three parallel traces, 34 of 60 runs failed with the script of `main` and 36 of 60 with this one; with the package up to date, 0 of 60 with either.

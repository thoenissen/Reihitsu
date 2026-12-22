Role: test implementer
Commit: 55a8a1d2 (production code at this commit; the tests are in this handover's own commit)
Verdict: reproduced

## Tests

All in `tests/Reihitsu.Tooling.Test/Unit/TraceScriptBuildOutputTests.cs`, `[DoNotParallelize]`, no requirement tag (a tool).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BuildWarningsDoNotReachTheTraceReport("class C{int a;}", 1)` | none; the issue's difference, one-pass trace that ends not stable | `RepositoryScriptRunner.RunAsync` | red: standard output starts with the build warnings |
| `BuildWarningsDoNotReachTheTraceReport("internal class C;", 0)` | none; the same for a trace that ends stable (other side of the exit code) | same | red: same |
| `BuildErrorIsReportedOnStandardError` | none; a failed build exits 2, names the build error on standard error, leaves standard output empty | same | red: the error text is on standard output; the exit code is already 2 |
| `TraceScriptDeepNestingTests...UnderEveryStackSize` (6400), (1600), unchanged | the issue's own tests | `StackLimitedScriptRunner` | green in a plain build, red with compiler warnings (below) |

How the diagnostic gets into the build: the test writes a targets file into its temporary directory and sets the environment variable `CustomBeforeMicrosoftCommonTargets`, which MSBuild reads as a property and imports into every project. Nothing in the repository tree is changed. The target also writes a marker file; the tests assert that it exists, so a build that did not run or did not import the file cannot make them pass.

`BuildErrorIsReportedOnStandardError` asserts a stream that `scripts/README.md` does not state. It follows from two premises: standard output holds only the report, and a failed build must still say why. No test asserts whether *warnings* appear on standard error.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `trace.sh A.cs --passes 1`, plain build, twice | LF | script | same output | 32 lines both times, only the report |
| Same, every project's build reports one warning | LF | script | red | the 5 warning lines (`Reihitsu.Core`, `.Analyzer`, `.Formatter`, `.Cli`, `trace.cs`) stand on standard output in front of `Tracing ...`; none on standard error |
| Same, compiler warnings and a compile in every build, three runs | LF | script | red | 507 warning lines on standard output each time; three different checksums, one checksum once the lines are sorted: the same lines in a different order. From `Tracing` on, the first run's output equals the plain run |
| `TraceScriptDeepNestingTests`, same injection | LF | script | red, both rows | `Strings have same length (297177) and differ at 1 location(s)`, `Stack 2048 KB against 1024 KB: reports differ.`, a `FluentChainBoundary.cs` warning against a `TokenGapAnalysis.cs` one; (1600): same length (253977), same message |
| Every project's build reports an error | LF | script | red | exit 2; error on standard output, only `The build failed. Fix the build errors and run again.` on standard error |

Line endings of the traced file do not reach the build output, so there is no CRLF row.

Commands of the third and fourth row, with `/tmp/inj/real.targets`:

```xml
<Project>
  <PropertyGroup><AnalysisMode>All</AnalysisMode></PropertyGroup>
  <Target Name="ForceCompile" BeforeTargets="CoreCompile">
    <ItemGroup><CustomAdditionalCompileInputs Include="/tmp/inj/never"/></ItemGroup>
  </Target>
</Project>
```

```shell
CustomBeforeMicrosoftCommonTargets=/tmp/inj/real.targets scripts/trace.sh A.cs --passes 1
CustomBeforeMicrosoftCommonTargets=/tmp/inj/real.targets scripts/test.sh --no-build --project tooling --filter "FullyQualifiedName~TraceScriptDeepNestingTests"
```

Established: build diagnostics reach the standard output of `trace.sh`, and compiler warnings change order between runs. Not established: that the Sonar scanner is what adds them in the CI job. No scanner was run; the injection stands in for it.

Afterwards a plain `trace.sh` run gave the original output again, and `git status` listed only the new test file.

## Other wrappers

Each script ran with the one-warning injection: first with no cached build of its app, then again, then without the injection. Counts are injected warning lines; standard error held none in any run, and exit codes were the same with and without the injection.

| Script | Command | On standard output, first / second run | Same observation |
|---|---|---|---|
| `trace.sh` | `A.cs --passes 1` | 5 / 5 | yes |
| `apply-fix.sh` | `--diagnostics-only RH8011 fx` | 7 / 7 | yes |
| `compile-fixture.sh` | `fx` | 7 / 7 | yes |
| `trivia-free.sh` | `fx` | 7 / 7 | yes |
| `lane-check.sh` | `tooling --base HEAD~1 --head HEAD` | 7 / 7 | yes; between the proof line and the classification |
| `format.sh` | `F.cs --check` | 4 / 4 | yes |
| `benchmark.sh` | `--bogus` | 1 / 0 | yes, only when the app is actually built |
| `verify-text-only.sh` | `--base HEAD~1 --head HEAD` | 1 / 0 | yes, only when the app is actually built |

- The `trace.sh` app was already built before its first counted run.
- `verify-text-only.sh` was measured with an empty `XDG_DATA_HOME`, because `lane-check.sh` had already built its app.
- `lane-check.sh` also reads the standard output of its first `dotnet run` (`--wording-paths`) line by line into `--exclude` arguments. That the warning lines arrive there follows from reading the script; the verdict did not change in the run above.
- `build.sh`, `test.sh`, and `prepare.sh` start no app with `dotnet run`; `usage.sh` starts no `dotnet`.

## Not covered, and why

- The other wrappers: the lead decides the scope first.
- The order of compiler warnings as a test of its own: the equality with a run without warnings fails on any build line, in any order.
- Invalid arguments and missing files (exit 2): not run and not pinned by a test of `trace.sh` here.
- The failure-class catalog: its classes concern analyzers, code fixes, and the formatter, which this change does not touch. FC-016 (sibling copies) is the table above; FC-033 is met by running the issue's own tests under the injection.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests|FullyQualifiedName~TraceScriptDeepNestingTests"
scripts/test.sh --project architecture
```

Now: 3 failed, 2 passed; architecture 331 passed.

## Follow-up candidates

- The seven other wrappers above, if the lead leaves them out of this run (tooling, so not filtered).

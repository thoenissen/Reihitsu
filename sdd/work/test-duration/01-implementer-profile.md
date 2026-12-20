Role: implementer (measurement pass)
Commit: 94789eb (tree measured; this handover is the only file changed)
Verdict: measured

Machine: 4 cores (`nproc`), 15 GiB RAM, .NET SDK 11.0.101, Release build. Every figure is one run unless it says otherwise; the issue's own analyzer figures (697–820 s) show how much one run varies on this sandbox. Scratch files are outside the repository: scripts `/tmp/td-scripts/`, TRX `/tmp/td-results/`, traces `/tmp/td-trace/`, tools `/tmp/td-tools/`, benchmark and trace reader `/tmp/td-scratch/`, prototype copy `/tmp/td-wt/` (made with `git archive HEAD`).

## Baseline

| Run | Command | Wall clock | Tests | CPU (user + sys) |
|---|---|---|---|---|
| Build | `scripts/build.sh` | 122 s | – | – |
| Analyzer | `scripts/test.sh --project analyzer --no-build --logger "trx;LogFileName=analyzer.trx" --results-directory /tmp/td-results` | 739 s (dotnet: 12 m 13 s) | 16,920 | 24 m 16 s + 6 m 23 s |
| Formatter | the same with `--project formatter` | 118 s; repeated 121 s and 129 s | 10,434 | 4 m 12 s + 6 s |

Each run was prefixed with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log`. The log has 15 lines. Lines at 09:28:56, 09:33:43, and 09:39:14 are the focused profiling runs. Lines at 09:46:08 (a failed build: my prototype broke the repository's own analyzers), 09:55:15, 09:55:58, and 10:09:14 ran in the scratch copy `/tmp/td-wt`. The rest ran in this tree.

## Profile

Method: TRX per-test `duration`, `startTime`, and `endTime`, read by `/tmp/td-scripts/trx.py`, `phase.py`, `ns.py`, and `tail.py` (`python3 -I <script> <trx> ...`).

**Parallelization settings.** Every test assembly has `[assembly: Parallelize(Workers = 0, Scope = ExecutionScope.MethodLevel)]`, so it runs one worker per core, method by method. No `.runsettings` file exists. `[DoNotParallelize]` sits on 10 analyzer cost classes, on `LongExpressionCostTests` (Formatter), and on 9 CLI end-to-end files. MSTest runs every `[DoNotParallelize]` test after all the parallel ones, one at a time. The runs show this directly: the serial tests start at the second the last parallel test ends.

**Analyzer** (span from the first test start to the last test end: 733 s; summed test duration 1,915 s; 622 classes):

| Phase | Tests | Summed time | Wall clock | Mean concurrent tests |
|---|---|---|---|---|
| Parallel | 16,887 | 2,122 s (start to end) | 0–539 s | 3.93 of 4 |
| Serial (`[DoNotParallelize]` cost classes) | 33 | 194 s | 539–733 s | 1.0 |

- Per-minute concurrency: 4.0 4.0 4.0 3.9 3.9 3.9 3.9 3.9 3.9 1.0 1.0 1.0 0.2. While the parallel tests run, all cores are busy. The serial tail is 26 % of the wall clock and uses one core.
- Whole run: 30.6 CPU-minutes in 12.3 minutes, an average of 2.5 cores. 21 % of the CPU time is kernel time (6 m 23 s); see *Setup versus analysis* for its cause.
- Per test: median 0.059 s, p90 0.265 s, p99 0.572 s. There are 5,847 tests of at least 0.1 s, and they hold 80 % of the summed time. Only 10 tests take 5 s or more; together they take 185 s (9.7 %), and all 10 are cost tests.
- By namespace: Formatting 1,187 s for 9,227 tests (62 %), Clarity 238 s / 1,752, Ordering 167 s / 1,163, Naming 136 s / 1,041, Design 98 s / 1,494, everything else under 35 s each.
- Top classes by summed time (tests): ParameterListLayoutCodeFixCostTests 78.5 s (3); RH5107…CodeFixCostTests 39.8 s (2); RH5412…AnalyzerTests 37.9 s (242); RH5404…AnalyzerTests 35.4 s (188); RH2001…TriviaTests 33.4 s (213); RH7203…AnalyzerTests 30.7 s (159); RH5101…AnalyzerTests 26.6 s (90); RH3202…AnalyzerTests 26.6 s (173); RH5109…CodeFixCostTests 26.2 s (1); RH5514…AnalyzerTests 26.0 s (155). The top 30 classes hold 39 %. Apart from the cost classes, time is spread thin over large classes at about 0.13–0.3 s per test.

**Formatter** (span 114 s; summed 267 s; 453 classes):

| Phase | Tests | Summed time | Wall clock | Mean concurrent tests |
|---|---|---|---|---|
| Parallel | 10,408 | 216 s | 0–62 s | 3.5 |
| Serial (`LongExpressionCostTests`) | 26 | 52 s | 62–114 s | 1.0 |

- Per test: median 0.008 s, p99 0.22 s. Regression: 194 s for 5,302 tests. Unit: 73 s for 5,064 tests.
- Top classes: LongExpressionCostTests 51.9 s (26), UnsupportedAttachedPartCommentTests 11.5 s (160), MemberAccessInsideListElementTests 5.7 s (53), LayoutContributorOwnershipTests 5.7 s (13), and every other class under 4.2 s.
- The Formatter tests compile nothing and build no verifier. Setup there is negligible, so I did not profile this project further.

## Setup versus analysis

Three methods.

**1. Micro-benchmark** (`/tmp/td-scratch/bench`, run as `dotnet out/bench.dll 40`). It references a copy of `tests/Reihitsu.Analyzer.Test/bin/Release/net11.0`. Each case runs single-threaded on the RH5412 analyzer and fix with the trivial input `internal class Example { }`: 5 warm-up runs, then the median of 40.

| Case | Median |
|---|---|
| A1 analyzer verifier (`CSharpAnalyzerVerifierTest`), no diagnostic | 9.9 ms |
| A3 analyzer verifier, one diagnostic | 22.5 ms |
| B1 code-fix verifier (`CSharpCodeFixVerifierTest`, the repository's verifier) | 61.1 ms |
| B2 plain `CSharpCodeFixTest`, without the repository's warning-wave check | 33.8 ms (the check costs +27 ms, 44 % of B1) |
| B3 B1 with `SkipFixAllCheck` | 42.0 ms (the Fix All scopes cost 19 ms) |
| B4 B1 with `SkipGeneratedCodeCheck \| SkipSuppressionCheck` | 36.6 ms (those checks cost 24.5 ms) |
| C2 fresh workspace project, compile, compiler diagnostics | 1.9 ms |
| C5 the analysis alone, on an already-bound compilation | 0.9 ms |
| C6 register and apply the fix on a fresh project, compilation included | 6.3 ms |
| D1 `HostMetadataReferences.Create()` alone (247 trusted-platform assemblies, read anew every call) | 74 ms |
| D2 compile with a fresh `HostMetadataReferences.Create()`, as `CreateTestDocument` does | 116 ms |
| D3 the same compile with one shared reference array | 1.2 ms |

For a typical small input, the analysis and the fix take about 1–6 ms of a 61 ms code-fix verification. The rest is verifier machinery: projects and compilations rebuilt for every state and check. The reference pack resolves to 176 references and is cached across tests by the testing library. `HostMetadataReferences` is not cached: every call costs about 115 ms of setup.

**2. Sampled profile.** I attached `dotnet-trace collect -p <testhost> --profile dotnet-sampled-thread-time --duration 00:00:01:30` to a subset run: `--filter "(FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering|FullyQualifiedName~Reihitsu.Analyzer.Test.Naming|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH54)&FullyQualifiedName!~CostTests"`, 4,005 tests, `DOTNET_ReadyToRun=0` given as a run setting so every method resolves. The script is `/tmp/td-scripts/profile.sh`. The reader `/tmp/td-scratch/traceanalyze` (TraceEvent) keeps only the 203,176 samples taken in running managed code.

Shares by stack, checked in priority order:

| Category | Share |
|---|---|
| Workspaces (rename conflict resolution and find-references from the Naming fixes, solution compilation tracking) | 28.8 % |
| Roslyn analyzer driver | 21.5 % |
| `Reihitsu.Analyzer.CodeFixes` outside the formatter (mostly `CasingRenameSafetyUtilities`, 6 %) | 13.0 % |
| Reference and metadata loading | 10.8 % |
| Compiler diagnostics | 10.4 % |
| `Reihitsu.Formatter` (the formatter run inside code fixes) | 1.5 % |
| Reihitsu rule code itself | 0.5 % |

Inclusive figures:

| Frame | Share |
|---|---|
| `CSharpCompilation.GetDiagnostics` | 24 % |
| `ReferenceManager.CreateSourceAssemblyForCompilation` | 8.3 % |
| `HostMetadataReferences.Create` | 2.5 %, plus the reference binding it causes later |

Limits of this profile: the subset includes Naming, which is heavy on renames. Async callers are cut off at await boundaries, so the inclusive share of a verifier phase is understated. The innermost-frame (exclusive) attribution is unreliable: `Buffer.BulkMoveWithWriteBarrier` shows as 39 %. I use the profile only for categories decided over whole stacks.

**3. Prototype in the scratch copy.** In `/tmp/td-wt`, `HostMetadataReferences.Create()` returned one array created lazily on first use (a field `_shared` of type `Lazy<MetadataReference[]>`). I then ran `scripts/build.sh` and the full analyzer run with TRX (`p1-analyzer.trx`):

- 16,920 tests, all passed, the cost tests included.
- Wall clock 601 s (dotnet: 9 m 54 s), against 739 s.
- Parallel phase 539 s → 395 s (−145 s, −27 %). Summed duration of the parallel tests 2,122 s → 1,537 s (−28 %).
- Kernel CPU 6 m 23 s → 20 s. The kernel time came from these per-call file reads.
- Serial tail unchanged: 200 s.

`dotnet-counters` attached to that run for 60 s showed about 3.2 cores of user CPU, GC pause about 0.5 s per 5 s, allocation about 180 MB/s, and still about 0.7 s of JIT time per 5 s, because each rule's generic verifier instantiations are compiled as they first appear.

## Cost and scaling tests

Classes that assert a ratio of cost or an absolute time budget, not a requirement's output. They come from `rg -l "CostTests|Stopwatch"` and `rg -l DoNotParallelize`.

| Class | Project | Tests | Summed time | Parallel | What it asserts |
|---|---|---|---|---|---|
| ParameterListLayoutCodeFixCostTests | Analyzer | 3 | 78.5 s | no | fixed output of the base and the 8× input (`AreEqual`); min(cpu, wall) time ratio ≤ 20 |
| RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests | Analyzer | 2 | 39.8 s | no | same; fix and Fix All |
| RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests | Analyzer | 1 | 26.2 s | no | same |
| RH5404ElementMustNotBeOnSingleLineCodeFixCostTests | Analyzer | 1 | 16.1 s | no | same |
| RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests | Analyzer | 1 | 11.4 s | no | same |
| RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests | Analyzer | 21 | 9.8 s | no | diagnostics of both sizes; analysis time ratio below the bound |
| RH3004UseLambdaSyntaxCodeFixCostTests | Analyzer | 1 | 8.0 s | no | output plus ratio ≤ 20 |
| ChainedMemberFixCostTests | Analyzer | 1 | 1.9 s | no | fix offered; ratio ≤ 16 |
| RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests | Analyzer | 1 | 1.4 s | no | output plus ratio ≤ 20 |
| TargetAttributePlacementCodeFixProviderBaseCostTests | Analyzer | 1 | 0.8 s | no | fix registered; ratio ≤ 16 |
| LongExpressionCostTests | Formatter | 26 | 51.9 s | no | allocation ratio ≤ 16, time ratio ≤ 32, and self-tests of both assertions (`ThrowsExactly`) |
| DeclarationTypePrecheckCostTests | Formatter | 4 | 2.2 s | yes | precheck answer plus an absolute 3 s budget; carries `[Requirement("FMT-UNSUP-024")]` |
| LongListPrecheckCostTests | Formatter | 5 | 1.9 s | yes | precheck answer plus an absolute budget |

- The serial classes are the first 11 rows. Analyzer: 33 tests, 194 s of the 733 s wall clock (26 %). Formatter: 26 tests, 52 s of the 114 s span (46 %).
- The issue counts three cost classes. There are ten serial ones in the Analyzer, plus one in the Formatter. Because they run one at a time, their share of the wall clock is larger than their share of the summed time.
- Of the cost classes, only `DeclarationTypePrecheckCostTests` carries `[Requirement]`, and no spec under `sdd/specs` names a `*CostTests` class.
- `RH3002…DeepStatementTests` (50 tests, 21.7 s, parallel) asserts diagnostics at depth 100000. That is requirement output, so it is not a cost test.

## CI today

| Workflow | What it runs | Duration |
|---|---|---|
| `build.yml` | `scripts/build.sh --no-install`, then only `scripts/test.sh --project architecture` | about 4 min per job; run 50533918926: build 2 m 51 s, 302 tests in 1 m 1 s |
| `SonarCloud.yml` | `dotnet build --no-incremental -c Release`, then a loop over Analyzer, Formatter, Core, Cli, Tooling, Playground, each under `dotnet-coverage collect "dotnet test … --no-build -m --blame-hang-timeout 10min …"`. It runs no `GLIBC_TUNABLES`. Fork PRs instead run `scripts/test.sh --no-install --no-build`. | Test step on 2026-12-19: 14.3, 15.5, 14.3, 15.7, 19.4 min (runs 50533918970, 50532531804, 50530531721, 50521502007, 50535933651) |
| `SelfHosting.yml` | build, then `scripts/test.sh --project selfhosting` | 6,797 tests in 4 m 49 s; job about 8 min |

- Per-project figures for SonarCloud run 50533918970, from its log:

  | Project | Tests | Duration |
  |---|---|---|
  | Analyzer | 16,920 | 10 m 40 s |
  | Formatter | 10,434 | 1 m 41 s |
  | Core | – | 4 s |
  | Cli | – | 1 m 8 s |
  | Tooling | – | 16 s |
  | Playground | – | 4 s |

  The six sum to 13.9 min; the step took 14.3 min. The runner has 4 processors (the Sonar log prints "Available processors: 4").
- A pull request's CI wall clock is bounded by the SonarCloud job.
- How SelfHosting was separated:
  - `scripts/test.sh` lists 7 projects in its `all)` branch and has a separate `selfhosting)` value.
  - `scripts/README.md`, *The default test run*, is the one statement of what the default run covers.
  - `TestScriptProjectSelectionTests` pins two sets: `all` equals the solution's test projects minus SelfHosting (`ShellAllIncludesEverySolutionTestProjectExceptSelfHosting`, `ShellAllLeavesOutTheSelfHostingProject`), and the SonarCloud loop equals them minus Architecture and SelfHosting (`SonarCloudTestLoopRunsEverySolutionTestProjectExceptArchitecture`, `SonarCloudTestLoopLeavesOutTheSelfHostingProject`).
  - The workflow file dates from fe69e03 (2026-12-11).

## Options

| # | Option | Measured or expected saving | Risk | Files |
|---|---|---|---|---|
| B | Share the host references: `HostMetadataReferences.Create()` returns one lazily created set instead of reading 247 files on every call | Analyzer, measured once: parallel phase −145 s, wall clock 739 → 601 s, kernel CPU −6 min. CI, estimated: about −20 % of the analyzer step, about −2 min. It also speeds up SelfHosting, which uses the helper. | Low. `MetadataReference` is immutable and meant to be shared across compilations; all 22 call sites pass it to APIs that copy it. All 16,920 tests passed in the prototype, the cost tests included: the shared set removes a constant from both sizes they compare, so their ratios move toward the true value. A shared mutable array can be written by a caller; returning an immutable type rules that out. | `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs` only |
| A | Move the 11 serial cost classes into their own test project, left out of the default run, with its own CI workflow (or a job in `SelfHosting.yml`), as SelfHosting was | Measured with B: analyzer with `--filter "FullyQualifiedName!~CostTests"` takes 414 s wall clock (dotnet 6 m 48 s, 16,887 tests), against 601 s. Formatter with `--filter "FullyQualifiedName!~LongExpressionCostTests"` takes 75 s and 77 s, against 121 s and 129 s, run back to back. A third, noisier pair gave 99 s against 118 s. CI, estimated: about −3 min (analyzer tail) and −45 s (formatter). The new workflow takes about 3 min of build plus about 4 min of tests, in parallel with SonarCloud. | A failure in a moved test is seen only in CI, after publishing. The cost tests stop adding to SonarCloud coverage (unmeasured). I have not checked whether the moved classes use internals of `Reihitsu.Analyzer` or `Reihitsu.Analyzer.CodeFixes`. `InternalsVisibleTo` names only `Reihitsu.Analyzer.Test`, so a new project might need a line in `src/*/Properties/AssemblyInfo.cs`, which is production. `LongExpressionCostTests` derives from `FormatterTestsBase` and the analyzer cost classes use `HostMetadataReferences`, so the new project references `Reihitsu.Formatter.Test`. | new `tests/<project>/` (csproj, `Properties/AssemblyInfo.cs`), 11 moved files, `Reihitsu.sln`, `scripts/test.sh` (new value, kept out of `all`), `scripts/README.md` *The default test run*, `TestScriptProjectSelectionTests` (both `all` and Sonar-loop pins), `.github/workflows/` (new workflow or job), possibly `src/*/Properties/AssemblyInfo.cs` |
| A′ | Same set, kept in place but tagged `[TestCategory("Cost")]`. The default run and the SonarCloud loop add `TestCategory!=Cost` (combined with a caller's `--filter`); a new workflow runs `TestCategory=Cost` | Same as A | Same CI-only risk. The default run is then defined as projects plus a filter, and `TestScriptProjectSelectionTests` must pin the filter. `--project analyzer` must be defined as running or skipping them. No file moves and no `InternalsVisibleTo` question. | 11 test files (attribute only), `scripts/test.sh`, `scripts/README.md`, `TestScriptProjectSelectionTests`, `SonarCloud.yml`, new workflow |
| C | More parallelism | None available. The parallel phase already runs 3.9 tests on 4 cores (`Workers = 0`); the only idle capacity is the serial tail. Running the cost tests in parallel, or their assembly next to others, puts load on their ratios, which their own documentation says can double them. | Flaky cost tests | – |
| D | Drop default verifier checks (warning-wave +27 ms, Fix All scopes +19 ms, generated-code and suppression +24.5 ms of 61 ms per trivial code-fix verification) | Up to about 60 % of a code-fix verification | Removes checks that guard behavior. Not recommended. | `tests/Reihitsu.Analyzer.Test/Verifiers/*`, `Base/*` |
| E | Split SonarCloud into parallel jobs with merged coverage | About the time of the non-analyzer projects (about 3 min) minus a second build (about 2 min). Estimate only. | Workflow complexity, artifact handling | `SonarCloud.yml`, the Sonar-loop pin |

## Recommendation

Do B first. It changes one file, saves about a quarter of the analyzer's parallel phase, and removes 6 CPU-minutes of kernel time, with no change to what any test checks.

Then do A: the 11 `[DoNotParallelize]` cost classes. Leave out the two precheck cost classes, which run in parallel, take 4 s together, and one of which carries a requirement. A follows the SelfHosting precedent the maintainer named, and keeps "the default run is a set of projects" with its existing pins. Its first step is to confirm the moved classes compile against public API plus `Reihitsu.Formatter.Test`. If they need `InternalsVisibleTo`, A′ avoids touching production files.

Together, on this machine:

| Project | Before | After (measured) |
|---|---|---|
| Analyzer | 739 s | 414 s (6 m 48 s; the issue's ≤ 8 min target) |
| Formatter | 118–129 s | 75–77 s |

CI test step, estimated by scaling the CI per-project times by these local ratios (not measured): about 9 min plus about 0.4 min overhead, against 14.3–15.7 min. The issue targets ≤ 11 min.

The issue's goal 3 lists only "the cost tests". These measurements widen it: 11 serial classes, not 3. They also add B, which the issue does not name and which saves about as much as moving the tests.

## Follow-up candidates

- Tooling (not filtered): the repository's warning-wave check (`CSharpCodeFixVerifierTest.VerifyNoWarningWaveDiagnosticIsIntroducedAsync`) rebuilds source and fixed compilations at warning level 9999. That is +27 ms of 61 ms (44 %) per trivial code-fix verification (micro-benchmark B1 against B2). Its source-state result could be computed once per test, or reused. The saving across the run is unmeasured.
- Tooling (not filtered): every `dotnet test` run prints "VSTEST_ARTIFACTS_DIRECTORY environment variable was not found … outdated Microsoft.NET.Test.Sdk package reference". This is noise in every log and has no effect on duration.
- Out of the issue's scope: `Reihitsu.Cli.Test` takes 1 m 8 s in CI (run 50533918970). I did not profile it.

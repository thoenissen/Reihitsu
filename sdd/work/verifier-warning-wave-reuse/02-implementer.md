Role: implementer
Commit: f1505d5
Verdict: tests pass

Tooling lane; no spec diff. The test implementer's three new tests were green before the change (they guard against a wrong reuse; they do not fail on the base), as `01-test-implementer.md` says. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Analysis

The premise holds in a narrower form than the issue states. Within a single verification, the check compiled the source state at warning level 9999 every time. When both the fixed state and the Fix All fixed state were checked, it computed the source diagnostics twice (`GetIntroducedAsync` called `GetAsync(sourceSolution)` once per fixed state). The "reuse across verifications of the same test" that the issue proposes has nothing to reuse: each test method runs its own verifier instance. A cache across verifications would have to be keyed by every compilation input, including texts, file names, parse options, preprocessor symbols, and references. That is the reuse the test implementer's `...UnderAnotherPreprocessorSymbol` and `...OfAnotherSource` tests catch. So I did not build one.

What I did instead does not weaken the check. `introduced` contains the fixed-state diagnostics of every ID the fixed state holds more often than the source state. When the fixed state holds no warning-wave diagnostic, `introduced` is empty whatever the source holds. The fixed states are therefore compiled first. The source state is compiled only when one of them holds a warning-wave diagnostic, and then once for both. This makes the source-state compilation no longer happen for each verification (the issue's "Done when" item). The same lazy order applies to the ad-hoc path of `AnalyzerTestsBase` through `WarningWaveDiagnostics.GetIntroducedAsync(Solution, Solution, …)`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.Analyzer.Test/Verifiers/WarningWaveDiagnostics.cs` | `GetIntroducedAsync` compiles the fixed solution first and returns empty without compiling the source when it holds none. The count comparison moved into a new `internal GetIntroduced(sourceDiagnostics, fixedDiagnostics)`. `GetAsync` is now `internal` | none (harness); issue #2355 "Done when" |
| `tests/Reihitsu.Analyzer.Test/Verifiers/CSharpCodeFixVerifierTest{TAnalyzer,TCodeFix}.cs` | `VerifyNoWarningWaveDiagnosticIsIntroducedAsync` compiles the checked fixed states first, returns when none holds a warning-wave diagnostic, and otherwise compiles the source state once and compares it with both through the new static `VerifyNoWarningWaveDiagnosticIsIntroduced`. A new `GetStateDiagnosticsAsync` replaces the per-state `Solution` overload. Summaries updated (FC-031) | none (harness) |

## Policy owners
`rg -n "GetIntroducedAsync|WarningWaveDiagnostics\." tests src`: the only owner of the comparison is `WarningWaveDiagnostics`, and its callers are `CSharpCodeFixVerifierTest` and `AnalyzerTestsBase{TAnalyzer,TCodeFix}.AssertNoWarningWaveDiagnosticIsIntroducedAsync`. Both still go through it, and there is no private copy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no production code). Harness: `git diff --shortstat 0c0aaaf HEAD`: 2 files changed, 60 insertions(+), 21 deletions(-). No new type. New members: `WarningWaveDiagnostics.GetIntroduced`; `CSharpCodeFixVerifierTest.VerifyNoWarningWaveDiagnosticIsIntroduced` and `GetStateDiagnosticsAsync` (private). `WarningWaveDiagnostics.GetAsync` changed from private to internal.

## Deleted special cases
_N/A._

## Analyzer test run duration (issue "Done when")
Same machine (4 cores), Release, built beforehand with `scripts/build.sh`, so the build is not included. Each run was wall-clock timed with `date +%s.%N` around `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --no-build --project analyzer`. The runs were interleaved: base, change, base (after `git checkout 0c0aaaf` and a rebuild), change (after the rebuild). All 16947 tests passed in every run.

| Commit | Run 1 | Run 2 | Mean |
|---|---|---|---|
| base `0c0aaaf` | 396.1 s (vstest 6 m 32 s) | 382.3 s (6 m 19 s) | 389.2 s |
| change `f1505d5` | 369.1 s (6 m 6 s) | 360.4 s (5 m 58 s) | 364.7 s |

The saving is about 24 s (about 6 %) of the analyzer test project run, and the two ranges do not overlap. The rest of the check's cost is the fixed-state compilation at level 9999, which the check needs.

## Tests run
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Verifiers.CodeFixWarningWaveCheck"` (Debug and Release): `Passed! - Failed: 0, Passed: 18, Skipped: 0, Total: 18`
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 331, Skipped: 0, Total: 331`
- The full analyzer project runs listed above (the lead asked for them, for the measurement): `Passed: 16947` each.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
- Formatter and editorconfig disagree on local functions. My first attempt used an expression-bodied local function. `scripts/format.sh` rewrote it into a block body, and the build then failed with `IDE0061`: `.editorconfig` sets `csharp_style_expression_bodied_local_functions = when_on_single_line:warning`, and the build makes that an error. I observed this. I avoided the construct and did not investigate further. Filter facts: it does not damage user code (no code is lost, and the result compiles apart from the style error). I found no local function in `src/` written this way: no corpus hit by a `grep` for expression-bodied local functions. It is also a build/tooling interaction (the repository's own editorconfig against its formatter), which the filter does not filter, so the lead decides.

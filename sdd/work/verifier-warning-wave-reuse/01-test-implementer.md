Role: test implementer
Commit: 363eed7
Verdict: tests written

Tooling lane, no spec diff: the matrix derives from the "Done when" of thoenissen/Reihitsu#2355 (the check still fails for a fix that introduces a warning-wave diagnostic, also once the source-state result is reused) and from `squad/failure-classes.md`. No requirement covers the harness, so no test carries a `[Requirement]` tag. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Existing tests that pin values (coverage first)

All in `tests/Reihitsu.Analyzer.Test/Verifiers/`; all green on 363eed7. They pin the check's verdict within one verification; none runs two verifications in sequence, so none can catch a reused source-state result that belongs to another verification.

| Value | Pinned by |
|---|---|
| One-step fixed state introduces CS8848 -> fails | `CodeFixWarningWaveCheckTests.FixedStateThatIntroducesAWarningWaveDiagnosticFailsVerification` |
| Count per ID: source holds CS8848 once, fix adds a second -> fails | `CodeFixWarningWaveCheckTests.FixedStateThatHoldsAWarningWaveDiagnosticMoreOftenThanTheSourceStateFailsVerification` |
| Only the Fix All fixed state introduces -> fails, message names "Fix All" | `CodeFixWarningWaveCheckTests.FixAllFixedStateThatIntroducesAWarningWaveDiagnosticFailsVerification` |
| One-step state of that source passes alone | `CodeFixWarningWaveCheckTests.OneStepFixedStateThatHoldsNoNewWarningWaveDiagnosticPassesVerification` |
| Source already holds CS8848 / CS8981, fix keeps it -> passes | `CodeFixWarningWaveCheckTests.WarningWaveDiagnosticTheSourceStateAlreadyHoldsPassesVerification`, `LowerCaseTypeNameTheFixLeavesInPlacePassesVerification` |
| Ordinary level 1-4 warning added -> passes | `CodeFixWarningWaveCheckTests.OrdinaryWarningTheFixIntroducesPassesVerification`, `CodeFixWarningWaveCheckBaseTests.ApplyCodeFixPassesWhenTheFixWritesAnOrdinaryWarning` |
| Base-class paths (`Verify`, `ApplyCodeFixAsync`, `TryApplyCodeFixAtAsync`, `VerifyCodeFixIsWithheldOrProducesOneOf`) fail on CS8848 | `CodeFixWarningWaveCheckBaseTests.*FailsWhenTheFixWritesAWarningWaveDiagnostic` (4 tests) |
| `ApplyCodeFixAsync` passes when the source already holds CS8848 | `CodeFixWarningWaveCheckBaseTests.ApplyCodeFixPassesWhenTheSourceAlreadyHoldsTheWarningWaveDiagnostic` |

## Tests

All three are in `tests/Reihitsu.Analyzer.Test/Verifiers/CodeFixWarningWaveCheckTests.cs`. Each one runs two verifications in sequence inside one test method, so the order is fixed even though the assembly parallelizes at method level. In each test the first verification passes, and the second has to fail with CS8848. The counts are chosen so that if the second verification reused the first one's source-state result, it would pass when it should fail.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixThatIntroducesAWarningWaveDiagnosticFailsAfterAPassingVerificationOfAnotherSource` (run 1: another source in the same file name that holds CS8848 once passes; run 2: fix writes CS8848 -> fails) | FC-032 by analogy (a result gathered for another input taken as still valid); a reuse miss must not hit | `CSharpCodeFixVerifierTest` constructed directly (`CreateTest`, `VerifyAsync`) | pass |
| `FixAllThatIntroducesAWarningWaveDiagnosticFailsAfterAPassingOneStepVerificationOfTheSameSource` (same source text: run 1 one-step only with `SkipFixAllCheck` passes; run 2 with Fix All fails naming "Fix All") | Done-when: the check still fails when the source-state result is reused for the same source; FC-017 (the reuse must not cut the check of the fixed states) | same | pass |
| `FixThatIntroducesAWarningWaveDiagnosticFailsAfterAPassingVerificationOfTheSameTextUnderAnotherPreprocessorSymbol` (same plain source text; run 1 with `PROBE` defined through a solution transform holds CS8848 once in the active `#if` branch and passes; run 2 without the symbol: the `#else` branch is active and the fix writes CS8848 -> fails) | FC-032 by analogy; the reuse must cover the compilation configuration as well as the text. Reachable: code-fix tests compile under preprocessor symbols (e.g. `Ordering/RH7102ConstantsMustAppearBeforeFieldsAnalyzerTests.cs`, `VerifyWithPreprocessorSymbols`) | same | pass |

Evidence that each test can tell a reuse apart: I made a temporary edit to `WarningWaveDiagnostics.GetIntroducedAsync`, which cached the source diagnostics in a static dictionary, and then reverted it with nothing committed. Results:
- With the cache keyed by the first document's name, `...OfAnotherSource` and `...UnderAnotherPreprocessorSymbol` fail, both on `Assert.ThrowsAsync` (no exception thrown). `...OfTheSameSource` passes, which is correct because a cache of source diagnostics is valid there.
- With the cache keyed by the concatenated document text, only `...UnderAnotherPreprocessorSymbol` fails.
- `...OfTheSameSource` guards a different kind of reuse: one that keys a verdict or a fixed-state result by the source. I did not mutate the code for that case.

## Scenarios (bug fix)

Not a bug fix; no reproduction.

## Not covered, and why

- I did not mutate the code to show that `...OfTheSameSource` catches a reuse. Its fail-side is the existing behavior: run 2 is the same configuration as `FixAllFixedStateThatIntroducesAWarningWaveDiagnosticFailsVerification`, which fails on 363eed7.
- Reuse across the two harness paths (the verifier and the ad-hoc `AdhocWorkspace` paths of `AnalyzerTestsBase`) with the same text. I could not name a warning-wave diagnostic whose presence differs between the two project setups, so there is no test that would fail under such a reuse. The existing base-class tests pin each path on its own.
- Line endings: the check compares diagnostic counts per ID, not layout, and a CRLF source is a different text, so a text-keyed reuse cannot confuse the two. No test.
- The issue's runtime goal (no rebuild per verification, durations stated) is not a test value; the implementer and the validator measure it.
- Catalog: the class matrices (removed token, trivia in a gap, parents, documentation ownership, and so on) apply to code fixes and formatter phases. This change touches only test harness code, so none applies. FC-001 to FC-031 and FC-033 to FC-046 cover rule, fix, and formatter behavior and do not reach this harness. FC-035 does not apply: every expected value is CS8848 present or absent, read from the compiler, not from patched code.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/verifier-warning-wave-reuse/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Verifiers.CodeFixWarningWaveCheck"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/verifier-warning-wave-reuse/timing.log scripts/test.sh --project architecture
```

Results on the committed tree: 18/18 passed (both warning-wave test classes); architecture 331/331 passed.

## Follow-up candidates

_None._

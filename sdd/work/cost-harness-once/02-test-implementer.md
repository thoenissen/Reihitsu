Role: test implementer
Commit: 7633199
Verdict: tests written

My prompt had no intended fix, suspected cause, or hoped-for verdict in it. The design below follows the *Decisions taken* in `00-lead.md` (1 to 5).

## Tests

No test was added, removed, or renamed. The run's change is the shared harness, and the existing 33 analyzer cost tests now run on it. No test has a `[Requirement]` tag; no spec covers these classes (01-skeptic).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| All 33 tests of the ten `*CostTests` classes in `tests/Reihitsu.Analyzer.Test` (names unchanged) | FC-046, FC-033, FC-017, FC-031 (below) | `Base/LinearCostVerifier.AssertGrowsLinearlyAsync` (new) | pass; they do (3 m 20 s) |
| `CostTestCategoryTests` (architecture) | — | — | pass, unchanged; they do |

### The harness

New file `tests/Reihitsu.Analyzer.Test/Base/LinearCostVerifier.cs`: an `internal static class`, not a test class (decision 3). It holds the shared parts once:
- `GrowthFactor = 8`, `MinimumRounds = 3`, `LineEndings = ["\n", "\r\n"]`, `GetLineEndingName` (LF/CRLF);
- the sample (CPU time from `Environment.CpuUsage` plus a `Stopwatch` over N runs) and `Min`;
- the round loop (base sample `largeRepetitions * GrowthFactor`, alternating with the large sample of `largeRepetitions`, keeping the cheapest of each), both ratios `large.Ticks * GrowthFactor / Math.Max(1, base.Ticks)`, the early stop `round >= MinimumRounds && Math.Min(...) <= bound`, the `TestContext.WriteLine` of the times line, and `Assert.IsLessThanOrEqualTo(bound, Math.Min(processor, wall-clock), ...)`.

Each caller passes in: the label of the times line, the failure description, the name of one run ("application", "registration", "analysis"), its own `MaximumCostRatio` and `MaximumRounds`, its repetitions, a `warmUp` switch, and one `Func<Task>` per input.

Each class keeps its `[TestClass] [DoNotParallelize] [TestCategory("Cost")]`, its `TestContext`, its input building, its output checks before measuring, and its per-class constants. It loses its `GrowthFactor`, `MinimumRounds`, `_lineEndings` (and the then-empty `Fields` region), `MeasureAsync`, `Min`, and the inline loop.

### What stays unchanged, by diff review (decisions 2 and 4)

`git diff HEAD~1 HEAD -- tests` changes no line declaring `MaximumCostRatio`, `MaximumRounds`, a base size, or repetitions.

| Class | Bound / rounds | Large repetitions | Warm-up | Timed operation per run |
|---|---|---|---|---|
| `ChainedMemberFixCostTests` | 16 / 9 | `LongRepetitions` (4) | yes | `ApplyAsync(input)` |
| `TargetAttributePlacementCodeFixProviderBaseCostTests` | 16 / 9 | `DeepRepetitions` (50) | yes | `Assert.HasCount(1, await RegisterAsync(input))`, so the `HasCount` stays inside the timed loop |
| `RH3002…AnalysisCostTests` | 20 / 7 | 1 (base 8) | **no** | `AnalyzeAsync(input, cancellationToken)`, which keeps `TestContext.CancellationToken` |
| `RH3004…`, `RH5101…`, `RH5109…`, `RH5404…`, `RH7004…` | 20 / 7 | `LongRepetitions` (1) | yes | `ApplyAsync(input)` |
| `ParameterListLayoutCodeFixCostTests` | 20 / 7 | 1 | yes | `ApplyAsync(codeFixProvider, input)` |
| `RH5107…CodeFixCostTests` | 20 / 7 | 1 | yes | `apply(input)` (fix or Fix All) |

The labels and failure messages are the same as before, character for character: `{endingName}`, `{diagnosticId} {endingName}` for ParameterListLayout, `{applicationName}, {endingName}` for RH5107, and each class's old message without the `: {times}.` tail, which the helper appends. One thing is new in what gets timed: one delegate call per run.

### Evidence the shared assertion still fails

I set RH5101's `MaximumCostRatio` to 1 on a scratch tree (not committed, then reverted with `git checkout`). Its test failed in `LinearCostVerifier.AssertGrowsLinearlyAsync` with the class's own message and the times line (LF ratio 12.9 / 11.9). It ran all 7 rounds before failing, so the early stop did not hide the result. At bound 20 it passes.

## Not covered, and why

- **A test of the harness itself, using a quadratic operation:** not written. It would be timing-dependent and would add a serial `Cost` class that `CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` would have to list (01-skeptic). The probe above shows by hand that the shared assertion fails.
- **Failure classes:**
  - FC-046: parsing and compiling still run before the helper is called, so only the operation is timed.
  - FC-033: every caller still loops over both line endings and keeps its output checks before measuring.
  - FC-017: the per-class bound is passed in; there is no shared default, so 16 is not loosened.
  - FC-031: the class summaries still describe the policy truthfully, and the constant docs now point to `LinearCostVerifier.GrowthFactor` / `.MinimumRounds`.
  - No other class applies: no code fix, formatter phase, rule, or production code changes, so the *Matrices for every change* do not apply (01-skeptic).
- **`LongExpressionCostTests` (Formatter.Test):** not touched. It is out of scope, and already a follow-up candidate in `00-lead.md`.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/cost-harness-once/timing.log scripts/build.sh
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/cost-harness-once/timing.log scripts/test.sh --project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/cost-harness-once/timing.log scripts/test.sh --project architecture
```

Results:
- Release build: 0 warnings, 0 errors.
- Cost tests: 33 passed, 0 failed.
- Architecture tests: 331 passed, 0 failed.
- `scripts/format.sh` was run over the eleven files.

## Follow-up candidates

_None._ The candidate already in `00-lead.md` covers the only one.

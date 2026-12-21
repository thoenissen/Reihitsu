Role: skeptic
Commit: c069fb5
Verdict: proceed narrower

The verdict is narrower only because of the class count and the goals: the harness is copied in ten classes, not six, and some of the issue's goal text is stale (*Issue goals*). The goal itself, one measuring harness for the analyzer cost tests, holds. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

## Premise

Real. The change is test-only, so no caller of the repository is involved (`sdd/policy.md`, *Supported inputs*, does not apply to test structure).

What I checked: `rg -l "class \w+CostTests" tests/Reihitsu.Analyzer.Test`, then I read the measuring part of every hit. On c069fb5, which is `main` 9d2887a plus two `[skip ci]` commits, **ten** classes each carry their own copy of the measuring harness:

| Class (under `tests/Reihitsu.Analyzer.Test/`) | Lines | Ratio bound | Max rounds | Measured operation | Repetitions long : base | Base size |
|---|---|---|---|---|---|---|
| `Base/ChainedMemberFixCostTests.cs` | 322 | **16** | **9** | apply the RH3202 fix | 4 : 32 | 250 |
| `Base/TargetAttributePlacementCodeFixProviderBaseCostTests.cs` | 338 | **16** | **9** | register the RH5513 fix (no apply) | 50 : 400 | depth 200 |
| `Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs` (21 tests) | 738 | 20 | 7 | analyzer run (`CompilationWithAnalyzers`) | 1 : 8 | per test |
| `Clarity/RH3004UseLambdaSyntaxCodeFixCostTests.cs` | 344 | 20 | 7 | apply fix | 1 : 8 | 150 |
| `Formatting/ParameterListLayoutCodeFixCostTests.cs` (3 tests: RH5105, RH5106, RH5108) | 400 | 20 | 7 | apply fix, provider passed in | 1 : 8 | 400 |
| `Formatting/RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests.cs` | 316 | 20 | 7 | apply fix | 1 : 8 | 400 |
| `Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.cs` (2 tests: fix, Fix All) | 458 | 20 | 7 | apply fix / apply Fix All, delegate passed in | 1 : 8 | 400 / 200 |
| `Formatting/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests.cs` | 308 | 20 | 7 | apply fix | 1 : 8 | 400 |
| `Formatting/RH5404ElementMustNotBeOnSingleLineCodeFixCostTests.cs` | 313 | 20 | 7 | apply fix | 1 : 8 | 400 |
| `Formatting/RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests.cs` | 344 | 20 | 7 | apply fix | 1 : 8 | 150 |

The issue gets the drift wrong. It says the bound is 16 and the rounds are 9 in `TargetAttributePlacementCodeFixProviderBaseCostTests` alone. In fact **two** classes use 16/9: that one and `ChainedMemberFixCostTests`. The other eight use 20/7. Both 16/9 classes come from b2309f6, an import of the whole repository, and no commit message, change doc, or comment gives a reason for 16/9. The issue calls it drift; nothing on record says whether 16/9 was a deliberate choice or not.

**What all ten copies share.** I read each copy; the lines below are verbatim the same in all of them, only the variable names differ (`long`/`deep`/`large`):
- `GrowthFactor = 8`, `MinimumRounds = 3`, and `_lineEndings = ["\n", "\r\n"]` with the `"LF"`/`"CRLF"` name, in all ten.
- The sample: `Environment.CpuUsage.TotalTime` before and after, a `Stopwatch`, and N repetitions of the operation. It returns `(ProcessorTime, Elapsed)`.
- A private `Min(TimeSpan, TimeSpan)`.
- The round loop: the base sample at `repetitions * GrowthFactor` alternates with the large sample at `repetitions`. Each loop keeps the cheapest of each of the four times. Both ratios are computed as `large.Ticks * GrowthFactor / Math.Max(1, base.Ticks)`. The loop stops early once `round >= MinimumRounds && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumCostRatio`. It then writes the `times` line to `TestContext.WriteLine` and runs `Assert.IsLessThanOrEqualTo(MaximumCostRatio, Math.Min(...), message)`.
- The class attributes `[TestClass] [DoNotParallelize] [TestCategory("Cost")]`, plus a `TestContext` property.

**What differs, so it belongs to each class's scenario:**
- Building the input. Nine classes use an `AdhocWorkspace` and a document with a hand-made `Diagnostic`, and parse and compile it before measuring. RH3002 parses a `CSharpCompilation` on a thread with a 64 MiB stack (`ParserStackSize`). RH5107 builds a `FixedDiagnosticProvider` for Fix All.
- The output check before measuring. Most classes assert the fixed text. `TargetAttributePlacementCodeFixProviderBaseCostTests` asserts the indentation of the fixed text. `ChainedMemberFixCostTests` asserts the chain is left in place. RH3002 asserts the exact diagnostic list (`RH3002` × count, so no `AD0001`) for both sizes.
- **Warm-up.** Nine classes run one untimed base sample (`await MeasureAsync(baseInput, … * GrowthFactor)`) before the rounds. RH3002 has none; only its two `AnalyzeAsync` assertions run before the rounds.
- **What the timed loop contains.** `TargetAttributePlacementCodeFixProviderBaseCostTests` runs `Assert.HasCount(1, actions)` inside the timed loop. The others only call the operation.
- **Cancellation.** RH3002 passes `TestContext.CancellationToken` into the measured analysis. The others use `CancellationToken.None`.
- The per-class values in the table above: repetitions, base size, bound, and max rounds.
- The label in the times line: "ratio per application", "per registration", or "per analysis". The assertion message also names the scenario. Both are test output only, not a visible surface.

Three of the copies already use a parameterized form inside their own class: `AssertAnalysisGrowsLinearlyAsync` in RH3002, and `VerifyLinearCostAsync` in ParameterListLayout and in RH5107. The other seven inline the loop in their one test method.

**Baseline.** All 33 analyzer cost tests pass on c069fb5. Command:
`SQUAD_ROLE=skeptic REIHITSU_TIMING_LOG=… scripts/test.sh --project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test"`.
Output: `Passed!  - Failed: 0, Passed: 33, Skipped: 0, Total: 33, Duration: 3 m 11 s - Reihitsu.Analyzer.Test.dll`. The formatter half matched no test, which is expected. The 33 tests break down as 1 + 1 + 21 + 1 + 3 + 1 + 2 + 1 + 1 + 1. The ratios go only to `TestContext` and the normal console output does not show them, so I have no per-class ratios to compare against.

**Tests that constrain the structure.** `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`:
- `CostCategoryHoldsExactlyTheSerialCostClasses` lists the ten class full names, plus `Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests`, and requires that the `Cost` category holds exactly those classes and that each of their test methods is in it. Renaming or moving a class, or putting a `[TestMethod]` on a new non-abstract `[TestClass]`, breaks it.
- `TestMethods` reflects non-abstract classes that carry `[TestClass]` (inherit: true) and their public instance methods, inherited ones included. `ReflectedType` is the derived class. `IsCostTest` reads `TestCategory` with inherit: true. `RunsSerially` reads `DoNotParallelize` with inherit: true.
- So a helper that is not a test class does not affect this guard. If attributes moved onto a base class, it would depend on those attributes' inheritance, which I did not verify. `EveryCostTestRunsSerially` and `EverySerialTestIsInTheCostCategory` also apply to any test the change adds.

No spec, change doc, or rule page refers to these classes. `rg "CostTests" sdd/specs sdd/changes documentation` returns nothing, and no cost test carries a `[Requirement]`. `scripts/README.md`, *The cost tests*, describes the category, not the harness.

## Mechanism and candidates

_N/A._ This is not a bug. The structural cause is under *Architecture findings*.

## Breaking inputs

- **Matrices.** None of the *Matrices for every change* in `squad/failure-classes.md` applies. Each one requires a code fix, a formatter phase, a rule, or an analyzer-path walk to change, and this change touches only test code.
- **Failure classes that reach the change:**
  - FC-046, second half: a time-bounded test passes because parsing dominates the measured time, or because its input is too small. Today every copy parses (and nine also compile) before the timed sample, and asserts the output before measuring. A shared harness must still measure only the operation.
  - FC-033: the harness normalizes the scenario away. Both line endings must stay measured in every test, and each pre-measurement output or diagnostic assertion must stay in place.
  - FC-017: the assertion gets weaker than the guarantee. The assertion must stay `Math.Min(processor, wall-clock) <= bound`, reached only after at least `MinimumRounds`. A shared default must not loosen the 16 bound of the two stricter classes.
  - FC-031: summaries go stale. Each class's `<summary>` describes the harness ("cheapest of several alternating samples, measured both as processor time and as wall-clock time … the bound lies between them"). The XML docs of the constants also describe it. After the move, both must still be true or must point to the shared code.
- **What must hold after the change, each with the existing test that pins it (`coverage-first.md`):** the same 33 tests, and nothing is new to test.
  - All ten classes keep their names and their `Cost` category, serial run, and exactly their current test methods. Pinned by `CostCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses`, `EveryCostTestRunsSerially`, and `EverySerialTestIsInTheCostCategory`.
  - Each test still asserts its scenario's output, or its diagnostics for RH3002, at both sizes and under LF and CRLF. Pinned by the 33 tests themselves, through their existing pre-measurement assertions.
  - Bound and max rounds per class as in the table (16/9 for two classes, 20/7 for eight). Repetitions, base sizes, and RH5107's two base lengths stay unchanged. Pinned by none: no test reads these values. The test implementer can only show them by diff review, so the handover should list them per class.
  - The warm-up sample in nine classes and its absence in RH3002, the `HasCount` inside TargetAttribute's timed loop, and RH3002's cancellation token. Pinned by none. Whether to keep each of them is an internal choice (below).
- **Does a test of the shared harness itself make sense?** One that feeds it a quadratic operation and expects a failure would be timing-dependent and would add a serial `Cost` test to the class list. I would not write one. The existing quadratic-detection evidence is how these tests were written: each failed on the code before its fix (the RH5107 Fix All ratio of 47 to 75 recorded in `squad/deferred/fix-all-uncached-construct-guard-cost.md`). Moving the shared loop does not change that.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | not involved |
| Formatter phase | not involved |
| Code fix / Fix All | not involved (the providers stay exactly what the tests call) |
| `Reihitsu.Core` | not involved |
| Rule docs, specs, change docs | not involved |
| Tests: the ten `*CostTests` classes in `tests/Reihitsu.Analyzer.Test` | must change (lose their copy of the harness), must stay (names, scenarios, assertions, per-class values) |
| Tests: `Reihitsu.ArchitectureTests` `CostTestCategoryTests` | must stay; changes only if a class is renamed, which nothing requires |
| Tests: `Reihitsu.Formatter.Test` `LongExpressionCostTests` | not involved (different policy: allocation ratio 16, time ratio 32, 9 rounds, spin control; out of the issue's scope) |
| `scripts/test.sh`, `.github/workflows/CostTests.yml` | not involved |

## Refuse option

There is no input class to refuse, because nothing is visible. The alternative to the change is **no change**. That costs nothing now, but a re-tuning (bound, rounds, warm-up) has to be repeated in ten places. Open issue thoenissen/Reihitsu#2209 already asks for new RH3002 cost cells "with the ratio helper", so an eleventh-or-later copy, or another cell on RH3002's private copy, is the near-term cost of declining.

A narrower option is to share only the measuring primitives: one sample (CPU plus wall clock over N repetitions) and `Min`, leaving the round loop in each class. That removes about 25 lines per class and none of the policy. The round loop with its early stop and the assertion holds the policy the issue is about, so this option does not meet the issue's purpose. I do not recommend it.

## Output questions

_None._ No visible surface is involved (`maintainer.md`, *What reaches the maintainer*). The times line and the assertion message are test output.

## Internal choices

1. **Per-class limits: keep them or unify them.** Keeping 16/9 for `ChainedMemberFixCostTests` and `TargetAttributePlacementCodeFixProviderBaseCostTests` and 20/7 for the other eight matches the issue's "keeping each class's own … limits" and its "unchanged in behavior".
   - Unifying at 20/7 loosens two classes. FC-017 is the risk if 16 was deliberate.
   - Unifying at 16/9 tightens eight classes and may make CI flaky on a loaded runner. No ratios were collected to tell.
   - **Recommendation:** keep them per class and pass bound and max rounds per call. Shared defaults are fine as long as the two stricter classes state 16/9 explicitly. The values identical in all ten (`GrowthFactor` 8, `MinimumRounds` 3, LF and CRLF) can live once.
   - Unifying is a separate decision with its own evidence. I would leave it out of this run.
2. **Base class or helper.** The issue says "test base (or helper)", which is a proposed solution.
   - A base class means the three attributes and `TestContext` might move. `CostTestCategoryTests` reads the attributes with `inherit: true`, but I did not verify whether `TestCategoryAttribute` and `DoNotParallelizeAttribute` are inherited for MSTest's own runtime and for that reflection.
   - A helper that takes the measured operation, the repetitions, the limits, and the `TestContext` leaves each class's attributes and type hierarchy as they are. It also matches the parameterized form three classes already have.
   - **Recommendation:** a helper, with the attributes staying on each class. If a base class is chosen, it should be abstract with no `[TestMethod]`, and the architecture tests must pass.
3. **Where it lives.** `tests/Reihitsu.Analyzer.Test` already references `tests/Reihitsu.Formatter.Test`, and uses `Reihitsu.Formatter.Test.Helpers.HostMetadataReferences` from it. Formatter.Test does not reference Analyzer.Test.
   - A helper in Analyzer.Test, as the issue scopes it, can never serve `LongExpressionCostTests`.
   - A helper in `Formatter.Test/Helpers` could serve it later, but its policy differs (allocation ratio, bound 32, control comparison), so that alone is no reason to put it there.
   - **Recommendation:** Analyzer.Test, as the issue scopes it.
4. **The small differences between copies.**
   - (a) Warm-up sample: nine have one, RH3002 has none.
   - (b) `Assert.HasCount(1, actions)` inside TargetAttribute's timed loop.
   - (c) RH3002 passes `TestContext.CancellationToken` while the others pass `None`.
   - (d) The label in the times line.

   Harmonizing any of them changes what is timed or reported, not what passes, in any way I can show from the code. "Unchanged in behavior" is most simply met by keeping (a), (b), and (c) as they are. One option is a warm-up switch, or letting the caller run its warm-up before the helper. The other is to keep the `HasCount` in TargetAttribute's operation delegate.
   - **Recommendation:** preserve them all.
   - If the lead harmonizes (a) to "always warm up", the RH3002 tests only get slower, and their 21 tests are most of the run's 3 m 11 s.

## Issue goals

The issue is `agent-filed`, so its goals are proposals:
- **"Six classes"** is stale. On today's tree there are ten, as listed in the table. I would change it to "every `*CostTests` class in `tests/Reihitsu.Analyzer.Test` that carries a copy", which is all ten. This changes no visible output.
- **"The ratio bound is 20 in five of them and 16 in `TargetAttributePlacementCodeFixProviderBaseCostTests`, and the round count is 7 in five and 9 in that one"** is wrong as a statement of today's tree: `ChainedMemberFixCostTests` is also 16/9, and eight classes are 20/7. The goal "keeping each class's own scenario and limits" still holds, with the correct values. This changes no visible output.
- **"Stated in three places" / "that the three classes use"** contradicts the issue's own six. I would drop the count. This changes no visible output.
- **"One test base (or helper)"** is a prescribed solution. Either form is acceptable; see *Internal choices* 2.
- **"The measuring code exists once"** is fine as the purpose. It should be read as "the sampling, the round loop, and the bound assertion exist once". Input building and output checks stay per class.
- **"Their cost tests still pass unchanged in behavior"** is fine. The evidence is the 33 tests passing under `--project cost`, plus a diff review that every per-class value in the table above is unchanged, since no test pins those values.
- **"The same decision is also copied twice inside … `LongExpressionCostTests`"** is out of scope by the issue's own text; see *Follow-up candidates*.

## Architecture findings

One rule is stated in more than one place (`findings.md`, *Architecture findings*, third bullet):
- **The rule:** the cost-ratio measurement policy of the analyzer cost tests (growth factor, cheapest of alternating samples, the min of the processor and wall-clock ratios, round limits with early stop, the bound assertion).
- **Where it is stated:** ten copies, at the files and values listed under *Premise*. It has already drifted in the bound and the max rounds (16/9 against 20/7), and in the warm-up (RH3002).
- **Scope:** this is the run's own issue, so it is the work itself, not an escalation. It is test code, so neither `sdd/policy.md`, *Special cases do not grow the source*, nor escalation 9 applies.

## Follow-up candidates

- **`tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs` holds two round loops of the same shape.** They are `AssertGrowthWithinBounds` (round loop at line 798) and `AssertCostWithinControlBounds` (line 870). Each has its own min-of-samples and early stop over allocation and time. This is a cleanup inside one class, outside this run's issue, and the issue itself names it as separate.
  - Structural cause: one sampling and round policy stated twice in one class.
  - Damages user code: no; it is test code.
  - Corpus: not applicable, since it concerns test code and not code behavior. *Follow-up filter*: a cleanup is decided under *Architecture findings*, so the lead decides whether to file it.
  - It is low value: the two loops compare different things (growth against a control), and the class is the only formatter cost class with a ratio loop.

None otherwise.

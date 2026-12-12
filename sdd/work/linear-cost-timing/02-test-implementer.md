Role: test implementer
Commit: 0964e59
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. In the tests lane no implementer runs, so this pass carries the whole change, which is test code only: `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`. No production file is touched.

## Change

- **Separate bounds for memory and time, in both helpers (decision 2).** `MaximumCostRatio = 16` is split into `MaximumAllocationRatio = 16` (unchanged) and `MaximumTimeRatio = 32`. `MaximumControlCostRatio = 4` is split into `MaximumControlAllocationRatio = 4` (unchanged) and `MaximumControlTimeRatio = 8`. The allocation ratio is exact and the same in every run (01-skeptic.md), so its bound stays where it was. Only the time bound moves, to twice the allocation bound.
  - Margin against load: the largest recorded loaded min(processor, wall) ratio is 18.1 (32 / 18.1 = 1.77x); the closest control case is 3.1-3.4 quiet (8 / 3.4 = 2.4x).
  - Margin against the cost the guard targets: a quadratic cost gives about 64, twice the time bound (decision 3, FC-046 sizing sentence). Measured on the known-cost work below: 64.0 quiet, 64.1 with 6 busy loops on 4 cores.
  - The time assertion stays in place (decision 3, FC-017). What the change gives up: a time-only super-linear cost whose time ratio lies between 16 and 32 (for example n^1.5, about 22.6) is no longer caught by the time assertion; it is still caught when it also allocates super-linearly.
- **One measurement path, two entry points.** Each helper is split into a formatter-facing outer method (unchanged signature, loops LF and CRLF) and an inner assertion that takes the work to measure: `AssertGrowthWithinBounds(subject, prepareBase, prepareLarge)` and `AssertCostWithinControlBounds(subject, prepare, prepareControl)`. `Measure` now takes a `Func<Action>` preparation; `PrepareFormatting` parses outside the measurement on every call, as `Measure` did before, so the formatter samples are taken exactly as before. Failure messages for the formatter cases read as before ("Formatting <description> of lengths ... under <ending> line endings must ...").
- **Doc comments (FC-031).** The class summary's claim that "a loaded machine slows both sizes alike and does not move the ratio far" is replaced by what the evidence shows (load raises a time ratio by up to about twice) and why the two bounds differ. The constant summaries and both helper summaries are rewritten to match.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `GrowthAssertionRejectsTimeGrowingWithTheSquareOfTheLength` | FC-017, FC-046 (skeptic candidates 2 and 3) | `AssertGrowthWithinBounds` with `Spin`, quadratic in the length, no allocation | pass: throws `AssertFailedException` with the time message |
| `GrowthAssertionRejectsAllocationGrowingFasterThanItsBound` | FC-017, FC-003 (skeptic candidate 4; the allocation bound did not move with the time bound) | `AssertGrowthWithinBounds` with `Allocate`, length^1.5, ratio 21.9 (between 16 and 32) | pass: throws with the allocation message |
| `ControlAssertionRejectsTimeManyTimesTheControls` | FC-017, FC-016 (second helper) | `AssertCostWithinControlBounds` with `Spin`, ratio 16 | pass: throws with the time message |
| `ControlAssertionRejectsAllocationAboveItsBound` | FC-017, FC-003, FC-016 | `AssertCostWithinControlBounds` with `Allocate`, ratio 6.0 (between 4 and 8) | pass: throws with the allocation message |
| the 17 existing cases of `LongExpressionCostTests`, LF and CRLF | FC-016 (skeptic candidate 1, every member of both tables) | unchanged outer helpers | pass |

No test carries a `[Requirement]` tag: no spec states a cost requirement (01-skeptic.md, *Surfaces*).

Watched failing for the right reason: with the bounds temporarily set to 32 / 100 / 8 / 20 (allocation, time, control allocation, control time), all four new tests failed on `Assert.ThrowsExactly<AssertFailedException>` (no assertion fired); restored afterwards, the diff holds only the bounds above.

Runs on this tree (4 cores):

- Quiet: 21/21 pass. Largest formatter min(processor, wall) ratio 13.0 (growth, bound 32), 3.3 (control, bound 8); allocation ratios unchanged (9.3-9.4 conditional chains, 7.8-8.0 lists, 1.1-3.3 control).
- Under 6 busy shell loops, `--no-build`: 21/21 pass. Largest formatter min ratio 16.8 (growth; would have failed the old bound of 16), 3.4 (control). Known-cost quadratic work 64.1 / 63.8, control time work 16.3 / 16.5: both still rejected.

## Scenarios (bug fix)
Not a bug-fix reproduction: the flake is load-dependent and the skeptic showed busy loops do not trip it on demand (01-skeptic.md). The loaded run above did push one formatter case (`ConditionalChainInFalseBranchOnOneLineGrowsLinearly`, CRLF: processor ratio 16.8, wall-clock ratio 19.2) over the old bound, which the new bound absorbs.

## Not covered, and why
- A test that a linear cost passes the helpers: pinned by the 17 existing formatter cases, which are linear by construction (allocation ratios 7.8-9.4).
- A time-only cost between 16 and 32 being rejected: deliberately no longer rejected by the growth helper (see *Change*); a test asserting it passes would be load-sensitive, which is the defect being removed.
- LF/CRLF for the known-cost tests: the work has no text and no line endings; the line-ending loop lives only in the formatter-facing outer methods, which every existing case exercises under both.
- Matrices of *Matrices for every change*: none applies; no rule, code fix, analyzer-path helper, or formatter phase changes (01-skeptic.md).
- FC-033, FC-034, FC-035: no reproduction and no expected output derived from code; the expected outcomes of the new tests follow from the chosen work's known ratios (64, 21.9, 16, 6.0), not from a patched copy of the code.
- Analyzer cost-test classes and `LongListPrecheckCostTests`: out of the run (decision 2; 01-skeptic.md *Surfaces*).

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests" --logger "console;verbosity=detailed"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests&Name~Rejects"
```

## Follow-up candidates
_None_ beyond those already in 00-lead.md (the six analyzer cost-test copies could adopt the same split of memory and time bounds if that follow-up is filed).

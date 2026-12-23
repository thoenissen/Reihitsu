Role: test implementer
Commit: 6f98f40
Verdict: tests written

Repair round 3: finding 1 of handover 16. That handover carries a suggested change to the analyzer; it was ignored and is not judged here. The acceptance rule comes from the matrix *Cost on the analyzer path* and the bound from the repository's analysis cost tests (20).

## Tests

Class `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalysisCostTests` (new, `tests/Reihitsu.Analyzer.Test/Formatting/`, category `Cost`). Each test compares nesting depth 100 with 800, under LF and then CRLF, and asserts first that nothing is reported and that the rule is called once per conditional.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ConditionalsNestedInTheFalseBranchAreCheckedInLinearTime` | FC-046 | `LinearCostVerifier.AssertGrowsLinearlyAsync` | fail |
| `ConditionalsNestedInTheTrueBranchAreCheckedInLinearTime` | FC-046 | same | pass |
| `ConditionalsNestedInParenthesesAreCheckedInLinearTime` | FC-046 | same | pass |

No requirement tag: no requirement states a cost.

Also changed:

- `CostTestCategoryTests` (architecture): the new class is in its list of cost classes, which the guard requires.
- New helpers in `tests/Reihitsu.Analyzer.Test/Base/`: `SyntaxNodeActionRecorder<TAnalyzer>` and `SyntaxNodeActionRecordingContext`. They run the rule once through the analyzer driver, record the calls the driver makes, and repeat them for the measurement.

How the input and the measurement were chosen:

- `AnalysisCostVerifier` cannot measure this rule: it asks for syntax diagnostics, and those do not run syntax node actions.
- Measuring the whole driver does not separate the two states: at depth 3,200 it took 17.7 ms with the analyzer of the merge base and 28.6 ms with the current one.
- The false-branch input ends its innermost branch with a `??` chain on one line, 40 operands per level. Looking for the end of a branch goes through that chain on every level, so the growth shows at a depth of 800 instead of several thousand. The plain stair needs 10 MB of source for a ratio of 25 to 28.
- The method is `extern`. The driver compiles method bodies first, and the binder exhausted the stack on the deep input; an `extern` body is not bound.

## Measurements

4 cores. Ratio of the time of one check at depth 800 to one at depth 100; the bound is 20. The verifier accepts the smaller of the processor-time and the wall-clock ratio, and that smaller ratio is given here. "Merge base" is the same test assembly with the analyzer built from `dedcf31`, whose check has no quadratic walk. "Loaded" is 12 busy loops beside the test; the third loaded run on the current code outlasted them in part.

| Test | Current code, idle (6 runs) | Current code, loaded (3 runs) | Merge base, idle (6 runs) | Merge base, loaded (5 runs) |
|---|---|---|---|---|
| False branch | 59.1 to 97.6, every run fails | 59.4 to 69.5, every run fails | 2.1 to 9.7 | 4.4 to 11.1 |
| True branch | 8.7 to 9.0 (5 runs) | 6.8 to 10.8 | 8.1 to 8.6 | 6.4 to 10.5 |
| Parentheses | 7.9 to 8.5 (5 runs) | 8.2 to 10.7 | 6.4 to 8.4 | 5.5 to 12.8 |

- The failing ratio is at least 2.9 times the bound; the largest ratio of a passing test is 12.8.
- Times of one sample of the failing test, idle: about 128 to 147 ms for 160 checks at depth 100, and 950 to 1,110 ms for 20 checks at depth 800, with one run at 1,732 ms.
- The first run of the current code went through `scripts/test.sh`; only its false-branch ratio was recorded, and its other two tests passed.
- On the current code the false-branch test stops at its LF part, so its CRLF part was seen only with the merge base's analyzer. Both line endings run the same code.
- The failing test takes about 8 seconds, because it uses all seven rounds.

An earlier version used the execution time the driver records per analyzer. It was dropped: it passed on the current code in 2 of 6 idle runs, and failed with the merge base's analyzer under load.

## Not covered, and why

- A lambda whose body is a conditional, nested: no member of the matrix's axes. The finding states that its cost already grows on `main` through `IsSingleLine`, so a linear bound would test behavior the change does not touch.
- A long chain in one branch (list length): the false-branch input holds one of 4,000 and 32,000 operands. A chain that nests to the left was not tested: a branch is looked at once per conditional, so its length alone cannot make the cost quadratic.
- Recursion per nesting level: depth 800 finishes on a thread pool thread. With a stack limited to 1 MB for the main thread and 256 KB for pool threads, both analyzers finished at depth 800 and overflowed at 1,600, after 1,095 levels with the merge base's and 1,135 with the current one, so the change adds no recursion.
- RH5302: handover 16 finds no new walk.
- Existing tests of these inputs: none. No RH5308 cost test existed before.

## Commands

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5308"
scripts/test.sh --project architecture
```

Observed: cost 2 passed, 1 failed (the false branch); architecture 367 passed, 0 failed. The Release build has no warnings.

The repeated runs called `dotnet vstest` on the built assembly, so that the analyzer could be exchanged; they are not in the timing log.

## Follow-up candidates

_None._

## Architecture findings

_None._

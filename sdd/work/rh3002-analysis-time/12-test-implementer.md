Role: test implementer
Commit: f89a78bc (repair round 1, worklist row 17; the test change is in the commit that adds this handover)
Verdict: #2092: tests written (flake removed; the nested-`if` cell passes on head 14 of 14 runs and fails on `origin/main` on its ratio); #2077: tests written (same helper change, no assertion changed); #2093: unchanged

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's worklist wording ("likely parser stack"), which I did not take as given; the cause below is measured.

## thoenissen/Reihitsu#2092

### Cause of the flake
`Parse` in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs` ran `CSharpSyntaxTree.ParseText` on whatever thread ran the test. Roslyn's parser recurses once per nesting level and, when `RuntimeHelpers.EnsureSufficientExecutionStack` fails, reports CS8078 (expression too long or complex) instead of a tree, so the parse succeeds or fails with the stack left on that thread. Measured with a stand-alone program on Roslyn 5.12.0, one parse per new thread of a given stack size:
- 2000 nested `if`s (this cell's large input) need about 1.35-1.4 MB: CS8078 at 1300 KB and below, parsed at 1400 KB and above on a cold JIT. Repeating the parse at 1300 KB parsed three times and then failed five times. The stack a level takes changes with the JIT tier of the parser's code, so the same input on the same stack size parses or not from one run to the next.
- 1600 nested argument lists need more than 2 MB: CS8078 at 2000 KB, parsed at 3000 KB.
- A .NET thread-pool thread on Linux has 1.5 MB; the process main thread has `ulimit -s` (8 MB here). The analyzer test assembly runs `[Parallelize(Workers = 0, Scope = MethodLevel)]`, so which thread runs the test, and how much stack it has left, depends on the run. The nested-`if` input sits right at the 1.5 MB edge, which explains why it alone failed intermittently (3 of 9 runs, per the lead and 11-implementer).

Reproduced deterministically on f89a78bc (worktree, unchanged test) with the main-thread stack limited (`ulimit -s 1400`): 7 and 6 of the 17 cost tests failed in `Parse` with "The input must parse without a syntax error" — every deep-nesting cell (nested `if`s, argument lists, lambda block bodies, bracketed argument lists, initializers, tuples, argument lists with joining operators), the nested-`if` cell in one of the two runs. So the other deep-nesting cost tests share the cause.

### Fix (test only)
`Parse` now runs `ParseText` on a dedicated thread with a 64 MB stack (`ParserStackSize`, about 20 times what the deepest input needs), rethrows any parse exception on the test thread through `ExceptionDispatchInfo`, and names the first three syntax errors in the assertion message. Every cost test parses through this one helper, so one change covers all deep-nesting cells. No input size, expected count, bound, or measurement changed; parsing stays outside the measurement. Analysis still runs where Roslyn schedules it, as before.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` (unchanged input, 250 -> 2000) | FC-046 | ratio cost helper, `Parse` on a 64 MB thread | pass on head; fail on `origin/main` on the ratio (LF 42.9 / 42.6 and 31.5 / 35.0 processor / wall clock in two runs; 38.9 / 41.5 with `ulimit -s 1400`) |
| The six other deep-nesting cells of #2092 and the #2077 cells | as in 03- and 10- | same helper | unchanged expectations; now independent of the test thread's stack |

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Cost class on f89a78bc, `ulimit -s 1400` | LF | analyzer test | parse fails in 7 / 6 of 17 tests | CS8078 instead of a tree; expected a tree |
| Cost class with the fix, `ulimit -s 1400` and `DOTNET_DefaultStackSize=150000`, 3 runs | LF, CRLF | analyzer test | 17 / 17 pass each run | as expected |
| Cost class with the fix, default environment, 11 runs | LF, CRLF | analyzer test | 17 / 17 pass each run | as expected |
| Whole analyzer project with the fix, 3 runs | LF, CRLF | analyzer test | 14600 / 14600 pass each run | as expected |
| Nested-`if` cell on `origin/main` with the fixed test file (worktree), 3 runs | LF | analyzer test | fails on the ratio each run, past the parse | ratio 31.5-42.9; expected <= 20 |

### Not covered, and why
- Running the analysis itself on a large stack: not done. The analyzer's own re-parse check catches `InsufficientExecutionStackException` and keeps the pair, the expected count of every deep cell is 0 either way, and `CompilationWithAnalyzers` decides its own threads, so the test cannot pin them. With the 1.4 MB main-thread stack, all 17 cells still passed on head.
- Smaller nesting depths: rejected, because they reduce the cell's margin on `origin/main` and leave the parse dependent on the thread.

## thoenissen/Reihitsu#2077

### Tests
No assertion changed. Its cost cells (`…NestedInEachOther…`, `KeptOperandPairsAlongOneAdditionChain…`) parse through the same helper and gain the same independence from the thread's stack (the `[0]` cell parses 1600 nested pairs).

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 10-.

## thoenissen/Reihitsu#2093

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnalysisCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~KeptPairsInNestedIfStatements"
```

`scripts/format.sh` changed nothing; the build has 0 warnings and 0 errors. No production code touched. The worktrees used for f89a78bc and `origin/main` are removed.

## Follow-up candidates

_None._

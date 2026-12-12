Role: test implementer
Commit: 4b61c77
Verdict: tests written

Repair round 1, decision 16: the tests in `RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` must reach the stack-depth refusal in a focused run and in a full run alike, also with `DOTNET_TieredCompilation=0`, and no asserted output may change. My prompt carried no intended fix or hoped-for verdict beyond that. The implementer's handover 13 proposed 100 000 operands. I measured the depth again instead of taking that number over.

## Tests

One change, in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests.cs`: `ChainLength` goes from 20 000 to 100 000, and its summary states why. No input other than the depth changes. No expected pair, test name, or `[Requirement]` tag changes.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| all nine tests of the class, unchanged except the chain depth | unchanged: RH3002-013, RH3002-014, RH3002-001, RH3002-002 as in handover 12 | `AssertReportedPairsAsync` | passes in a focused and a full run, under tiered and fully optimized JIT |

How I chose the depth: I ran the class with `DOTNET_TieredCompilation=0`, the configuration that reproduces the full-run failure every time.

| Operands | Result, TieredCompilation=0 (Debug) |
|---|---|
| 20 000 | 3 failed: the refusal is not reached (reproduces handover 13) |
| 30 000 | 3 failed |
| 45 000 | 9 passed |
| 60 000 | 9 passed |
| 100 000 | 9 passed, about 3 s for the class |
| 200 000 | 9 passed, about 5 s for the class |

With optimized frames, the refusal starts somewhere between 30 000 and 45 000 operands. 100 000 leaves more than twice that margin. It is the same depth that `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` and its siblings in `…AmbiguousShapeTests` already use, and it keeps the class at about 3 s. 200 000 would give more margin at about twice the time. I did not take it, because the class already sits well past the measured threshold.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **Pinning the stack size instead of the depth:** I tried to check whether a larger thread stack moves the threshold. `DOTNET_DefaultStackSize` set to 512 KB or to 32 MB left the 30 000 result unchanged, so in this setup the variable did not reach the threads the analysis runs on. Pinning the stack would mean running the analysis on our own thread with a fixed `maxStackSize`. The analyzer driver moves work to thread-pool threads, so that would depend on driver internals. I left it out.
- **A precondition probe that the refusal fired:** it would have to copy the analyzer's internal re-parse. The shallow-statement test already pins the other side of the condition.
- Everything else is as in handover 12.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
DOTNET_TieredCompilation=0 scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project analyzer
DOTNET_TieredCompilation=0 scripts/test.sh --project analyzer
```

Results on this commit:
- Focused `…Clarity.RH3002`, Release: 528 passed, under both TieredCompilation=1 and TieredCompilation=0.
- Full `scripts/test.sh --project analyzer`: 15 380 passed, 0 failed.
- Full run with `DOTNET_TieredCompilation=0`: 15 380 passed, 0 failed.

## Follow-up candidates

_None._

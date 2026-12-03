Role: test implementer
Commit: 9cdcfbea9e5a2bef06b3d3c88fbb550014eb0c13
Verdict: tests written

Repair round 3, worklist from `00-lead.md` decisions 2 and 3 (auditor findings #4 and #5). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the worklist. Both tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`, behind `ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported`, and use the existing `AssertAnalyzedWithinBoundAsync` (30 s bound, exact list of diagnostic IDs). Release configuration throughout.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` (`var s = (a) + a + …;`, 100000 operands) | RH3002-002; FC-017 | `AssertAnalyzedWithinBoundAsync`, one RH3002 | Passes at the head (about 1 s). Fails the bound when `StartsWithToken` is reverted to `node.GetFirstToken() == token` (probe in a throwaway worktree, since removed), while the 20000-operand test still passes against that revert — so this twin catches the regression the existing test misses |
| `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported` (`var s = (a) < a < …;`, 20000 operands, `Item` declares user-defined `<` and `>`) | RH3002-002; FC-016 | `AssertAnalyzedWithinBoundAsync`, one RH3002 | **Fails at the head**: "The analysis did not finish within the bound." (30 s). Expected to pass once the per-level `HasJoiningOperator` scan is linear |

Sizing of the `<` test, measured at the head by temporarily changing the operand count: 500 operands pass in 1 s, 5000 operands pass in 11 s, both with exactly one RH3002 — so the asserted diagnostic list is the current one, and only the time fails. Quadratic growth puts 20000 operands near 175 s, about six times the bound. A linear version should be in the range of the 20000-operand `+` chain (130 to 820 ms per `01-implementer.md`), far below 30 s.

## Scenarios (bug fix)
_N/A (repair round)._

## Not covered, and why
- `(a) > a > …`: the auditor traced that `IsFollowedByJoiningToken` is false behind each `>`, so `HasJoiningOperator` is never reached; not part of the worklist.
- A `<` chain that holds a joining `>`: the outcome for such shapes is pinned by the type-argument-list tests (`…TypeArgumentListJoinTests`, `…TypeArgumentListSpanTests`); the worklist asks only for the time bound with the current diagnostics.
- RH2111 (3000 lines of code per test type): the class has about 2460 lines of code after this change (blank and comment lines are not counted), so it stays under the limit.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeepEndOfALongerBinaryChain|FullyQualifiedName~DeepEndOfALessThanChain|FullyQualifiedName~DeepEndOfABinaryChain"`

## Follow-up candidates
_None._

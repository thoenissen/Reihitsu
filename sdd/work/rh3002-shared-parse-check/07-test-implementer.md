Role: test implementer
Commit: ea14f2643921dc06aaf815d482b1f273b3890702
Verdict: tests written (repair round 1: auditor 06 findings 1 and 2)

My prompt carried no intended fix or suspected cause. The worklist comes from decisions 13 and 14 in `00-lead.md`. Finding 3 belongs to the implementer, and I did not touch it.

The only file changed is `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` (`AS`).

## thoenissen/Reihitsu#1603

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AS.AssertAnalyzedWithinBoundAsync` (finding 2) | none (test tooling); FC-017 | — | changed. The helper now returns the ID of every diagnostic and asserts the sequence equals `expectedCount` times `RH3002`. An `AD0001` fails it, with the IDs shown. The four earlier users still pass |
| `AS.ParenthesesAtDeepEndOfBinaryChainAreReported` (`var s = F((a)) + a + …`, 20000 terms) | RH3002-001; FC-016, FC-003 (deep side) | `AssertAnalyzedWithinBoundAsync(…, 1)` | fail: `["AD0001"]`, expected `["RH3002"]` |
| `AS.ParenthesesAtDeepEndOfLongerBinaryChainAreReported` (same shape, 100000 terms) | RH3002-001; FC-016 | same | fail: `["AD0001"]`, expected `["RH3002"]` |
| `AS.ParenthesesInLastBranchOfDeepElseIfChainAreReported` (20000 `if … else` branches, then `{ return (a); }`) | RH3002-001; FC-016 | same | fail: `["AD0001"]`, expected `["RH3002"]` |
| `AS.ParenthesesInMemberWithDeepBinaryChainAreReported` (existing: the pair after the chain) | none (unchanged) | same | pass, and now checked by ID |

Expected value: one RH3002 diagnostic on the pair. That is `main`'s output for these members (auditor probe: base `RH3002=1` at 20000 terms and 20000 branches), and it is what decision 13 keeps: the guards' decision stands when the veto trips the stack guard. Each source holds exactly one parenthesized expression. The `if` conditions are statement parentheses, not `ParenthesizedExpressionSyntax`. So an ID-only assertion pins the location too.

I tagged the three new tests RH3002-001 because they assert the report. The pre-existing sibling `ParenthesesInMemberWithDeepBinaryChainAreReported` is untagged from round 0, and I left it as it is.

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| pair at the deep end of a binary chain, 20000 / 100000 terms | LF | analyzer | reproduced | AD0001, no RH3002 vs one RH3002 |
| `return (a);` in the last branch of a 20000-branch `else if` chain | LF | analyzer | reproduced | same |

### Not covered, and why
- CRLF: the failure is stack depth along the tree. Line endings only change trivia, so they do not change the depth or the veto's path. Layout is not involved.
- Code-fix path on these members: the fix's `ReplaceNode` throws on a node this deep. That is pre-existing, and decision 15 drops it, so I wrote no fix test.
- The 2000 to 12000 term side, which holds: covered by the existing pair-after-chain test and by the depth-40 tests. No extra test.
- Withholding the diagnostic: decision 13 chose to keep the report. The tests assert that choice.

### Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests"
```

Results: 3 failed (the new tests, each with `AD0001`), 75 passed. `scripts/test.sh --project architecture`: 281 passed. I ran `scripts/format.sh` on the file, and it changed nothing.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#877

The changed helper is item 3's bound helper, and finding 2 is under #1603 above. I wrote no other tests.

### Follow-up candidates
_None._

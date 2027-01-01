Role: test implementer
Commit: 16c4c0ea
Verdict: tests written

Repair round 2, the example of RH5120-009 that `19-spec-author.md` lists without a covering test. Only one test file changed. The prompt carried no intended fix or suspected cause; it said that the code already gives the output, which the run confirms.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLineColumnTests.AlignedLineThatAlsoStandsTwoLevelsRightOfTheDoIsLaidOut` (LF, CRLF) | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |

Input and output were copied by a script from `19-spec-author.md`, all three statements in one document.

**The test can fail.** With the expected `Push(c + 1,` of the `do` changed for one run to `Push(c+1,` (option B of batch 6), LF and CRLF both failed, and the only difference was that line; the other 22 cases passed. The expected text was then restored. Production code was not mutated, so this shows that the test tells the two outputs apart, not which code change would break it.

## Scenarios (bug fix)
_None._

## Not covered, and why
Other columns and owners: the remaining tests of the class and of `RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLinesTests` (`14-test-implementer.md`) pin them. The normative sentences and the code are unchanged, so no further condition is in reach.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLineColumnTests"   # 24 passed
scripts/test.sh --project architecture   # 375 passed
```

## Follow-up candidates
_None._

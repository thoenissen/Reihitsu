Role: test implementer
Commit: 20a23f5
Verdict: tests written

Repair round 2, test gap from `13-implementer.md` (*Disputed tests or scope*): in Parse mode, a `///` comment behind `A();` with a blank line before `break;` puts the comment on a line that stays in the block. RH7501-004 says the fix is withheld for that comment, because it stands behind the token in front of the `break` on that token's line. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected value comes from RH7501-004's fourth condition.

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests.cs`, existing class, existing helper `VerifyNoCodeFixIsOffered(…, mode)`.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixWhenADocumentationCommentStandsBehindTheStatementInFrontOfABlankLineAndTheBreak` (`case 1`: `A(); /// about A`, blank, `break;`; `case 2`: the same with `// leave the section` moving with the `break`), LF/CRLF × Parse/None | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | pass |

Fail check: in a separate worktree, with the provider from `00ed10b~1` (before the round 2 implementation) and this test file, all four rows fail with "No code fix may be offered for the diagnostic at …". So the test fails for the right reason, and the implementation in 00ed10b makes it pass. The worktree was removed afterwards. The working tree's production code was not touched.

On 20a23f5, `FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks`: 118 passed, 0 failed (114 + 4 new rows).

## Scenarios (bug fix)

_N/A_: behavior change.

## Not covered, and why

- The same shape behind `{` with a blank line (`{ /// note`, blank, `break;`): `NoCodeFixWhenADocumentationCommentStandsBehindTheOpeningBraceOfABlockThatHoldsOnlyTheBreak` reaches the same check, the trivia behind the token in front of the `break`. The blank line changes only which lines move. `case 2` here covers the split with a moving comment.
- Other failure classes: as listed in `12-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"
```

## Follow-up candidates

_None._

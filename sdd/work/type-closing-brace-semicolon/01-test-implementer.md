Role: test implementer
Commit: 53d29fd70234803174d068d0fc9535d235a0fba0
Verdict: tests written

Repair round 3, thoenissen/Reihitsu#2064. `Commit` is the head the repair was made on. Only the two test classes changed; the repair splits the two methods over RH2010's limit.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Clarity/`, files `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBrace<class>.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnotherBuildTests.ConditionalDirectiveInsideTheDeclarationKeepsTheSemicolonFromBeingReported` (6 rows) | RH3108-003 | `Verify` | pass |
| `AnotherBuildTests.ConditionalDirectiveInFrontOfTheSemicolonKeepsItFromBeingReported` (5 rows) | RH3108-003 | `Verify` | pass |
| `AnotherBuildTests.ConditionalDirectiveInFrontOfAnExtensionBlockKeepsTheSemicolonFromBeingReported` (2 rows) | RH3108-003 | `Verify` | pass |
| `CommentTests.CommentInFrontOfTheSemicolonOffersNoFix` (7 rows) | RH3108-007 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | pass |
| `CommentTests.DirectiveInFrontOfTheSemicolonOffersNoFix` (4 rows) | RH3108-007 | same | pass |
| `CommentTests.DocumentationCommentInFrontOfTheSemicolonOffersNoFix` (5 rows) | RH3108-007 | same | pass |

## Cases before and after

| Replaced method | Rows before | Rows after | `[DataRow]` count of the file, before and after |
|---|---|---|---|
| `AnotherBuildTests.ConditionThatKeepsTheSemicolonKeepsItFromBeingReported` | 13 | 6 + 5 + 2 = 13 | 35, 35 |
| `CommentTests.TextInFrontOfTheSemicolonOffersNoFix` | 16 | 7 + 4 + 5 = 16 | 38, 38 |

- A sorted comparison of the rows with `HEAD` shows the same inputs and display names. The only difference: the 12 comment rows lost their empty second argument, which the methods now pass as `string.Empty`.
- The expected values are unchanged: the `AnotherBuildTests` body is the same in all three methods; the `CommentTests` body, with its three declarations, moved unchanged to the private helper `VerifyTextInFrontOfTheSemicolonOffersNoFix`.
- No suppression, `[Ignore]`, or configuration change.

## Results

| Run | Before | After |
|---|---|---|
| Self-hosting, `Name~RH2010` | failed: 1 of 11, `AnalyzerReportsNoViolationsOnOwnSourceCode` for RH2010, with the 13-row and the 16-row finding | see next row |
| Self-hosting, all `AnalyzerReportsNoViolationsOnOwnSourceCode` rows and the rows of the RH3108 and RH2010 files | not run | 407 of 407 passed, the RH2010 row included |
| The two test classes | not run | 76 of 76 passed |
| Architecture tests | not run | 375 of 375 passed |

## Not covered, and why

No new case: the finding concerns the row limit, not coverage. The whole self-hosting project was not run; decision 15 gives it to the validator.

## Commands

```shell
scripts/test.sh --project selfhosting --filter "Name~RH2010"
scripts/test.sh --project selfhosting --filter "Name~AnalyzerReportsNoViolationsOnOwnSourceCode|Name~RH3108|Name~RH2010"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnotherBuildTests|FullyQualifiedName~RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCommentTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

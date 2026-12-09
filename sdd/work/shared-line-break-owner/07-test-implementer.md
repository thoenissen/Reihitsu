Role: test implementer
Commit: <see git log: "Correct disputed RH5417 and RH5412/RH5413 tests">
Verdict: tests written

The prompt carried no intended fix, cause, or hoped-for verdict beyond decisions 14 and 15 of `00-lead.md`. Expected values come from the change doc's RH5417 *After* (RH5417-003, SHARED-FIX-007, answer 2A) and from the unchanged FMT-PIPE-007/SHARED-FIX-008 for the line ending; none from the code. Production code is untouched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5417 `FixSeparatesTheMemberBehindTheFixedMemberAcrossACommentAndKeepsTheCommentBehindTheBrace` (was `FixKeepsACommentBetweenTheFixedMemberAndTheMemberBehindItAndDoesNotSeparateThem`): now expects `} /* c */` / `    int _x;` | RH5417-003, SHARED-FIX-007 | `VerifyUnderBothLineEndings` | passes |
| RH5417 `FixSeparatesTheFixedMemberFromTheMemberInFrontAcrossACommentAndKeepsTheCommentBehindIt` (was `FixKeepsACommentBetweenTheMemberInFrontAndTheFixedMemberAndDoesNotSeparateThem`): now expects `int _y; /* c */` / `    void P()` / `    {` / `    }` | RH5417-003, SHARED-FIX-007 | `VerifyUnderBothLineEndings` | passes |
| RH5412 `VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment`: input and expected end with a line break, so each arm carries its line ending | SHARED-FIX-007 (tags unchanged) | `VerifyCodeFixWithEndOfLine` | passes, LF and CRLF |
| RH5412 `FixAllOfTwoTopLevelClassesOnOneLineEqualsTheSingleFixesInOneIteration`: same change | SHARED-FIX-002, SHARED-FIX-007 (unchanged) | `VerifyFixAllInOneIterationWithEndOfLine` | passes, LF and CRLF |
| RH5412 `FixAllOfTwoTopLevelClassesWithSemicolonsOnOneLineEqualsTheSingleFixesInOneIteration`: same change | SHARED-FIX-002, SHARED-FIX-007 (unchanged) | `VerifyFixAllInOneIterationWithEndOfLine` | passes, LF and CRLF |
| RH5413 `FixAllOfTwoTopLevelStructsOnOneLineEqualsTheSingleFixesInOneIteration`: same change | SHARED-FIX-002, SHARED-FIX-007 (unchanged) | `VerifyFixAllInOneIterationWithEndOfLine` | passes, LF and CRLF |

The two RH5417 tests now each pin one side of the change doc's RH5417 example; `FixSeparatesTheFixedMemberFromTheMemberOnItsLineAcrossAComment` (05) pins both together through every single fix and Fix All. The four RH5412/RH5413 inputs gained a final line break (and the expected texts keep it), with a comment in each test saying the final line break gives the document its line ending. The layout asserted is otherwise unchanged; the CRLF arm now decides `\r\n` from the input under FMT-PIPE-007 on every platform, and the LF arm `\n`, instead of the `Environment.NewLine` fallback.

## Scenarios (bug fix)
_N/A — correction round._

## Not covered, and why
- A test of the fallback itself (a document with no line break gets `Environment.NewLine`) is not added: FMT-PIPE-007 is unchanged by the run and the decision asked only to make the arms carry their ending.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment|FullyQualifiedName~FixAllOfTwoTopLevelClassesOnOneLineEqualsTheSingleFixesInOneIteration|FullyQualifiedName~FixAllOfTwoTopLevelClassesWithSemicolonsOnOneLineEqualsTheSingleFixesInOneIteration|FullyQualifiedName~FixAllOfTwoTopLevelStructsOnOneLineEqualsTheSingleFixesInOneIteration|FullyQualifiedName~FixSeparatesTheMemberBehindTheFixedMemberAcrossACommentAndKeepsTheCommentBehindTheBrace|FullyQualifiedName~FixSeparatesTheFixedMemberFromTheMemberInFrontAcrossACommentAndKeepsTheCommentBehindIt"
scripts/test.sh --project analyzer
```
Focused: 10 passed. Whole analyzer project: 14499 passed, 0 failed.

## Follow-up candidates
_None._

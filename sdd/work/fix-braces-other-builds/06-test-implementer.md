Role: test implementer
Commit: db85b67cceccc724437b74002b2b0a3a8583d1db
Verdict: tests written

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfTheElifAndTheEndIfDirectiveOfTheOwnGroup` (changed) | SHARED-BRACE-004 | `VerifyEachCodeFixWithEndOfLine` | green |
| `SyntaxTriviaUtilitiesTests.StartsConditionalGroupReturnsTrueForAnIfDirectiveInFrontOfTheToken` | FMT-STRUCT-003, SHARED-BRACE-004 | direct call | green |
| `SyntaxTriviaUtilitiesTests.StartsConditionalGroupReturnsFalseWithoutAnIfDirectiveInFrontOfTheToken` | FMT-STRUCT-003, SHARED-BRACE-004 | direct call | green |
| `SyntaxTriviaUtilitiesTests.CouldBracesChangeAnotherBuildReturnsTrueNextToAConditionalDirective` | FMT-STRUCT-003, SHARED-BRACE-004 | direct call | green |
| `SyntaxTriviaUtilitiesTests.CouldBracesChangeAnotherBuildReturnsFalseWhereNoConditionalDirectiveReachesTheBody` | FMT-STRUCT-003, SHARED-BRACE-004 | direct call | green |
| `SyntaxTriviaUtilitiesTests.CouldBracesChangeAnotherBuildReadsNoDirectiveInTheConditionForTheBodyOfTheElse` | FMT-STRUCT-003, SHARED-BRACE-004 | direct call | green |
| `SyntaxTriviaUtilitiesTests.CouldBracesChangeAnotherBuildReadsTheDirectiveBehindTheRootForABodyThatEndsTheRoot` | FMT-STRUCT-003 | direct call | green |
| `SyntaxTriviaUtilitiesTests.CouldBracesChangeAnotherBuildIgnoresTheDirectiveBehindTheRootWhereATokenFollowsTheBody` | FMT-STRUCT-003 | direct call | green |

- Corrected test (decision 7): `M(a, b);` stands between the two groups, in the source and in the expected text; nothing else changed. The first body stands in front of the `#elif` of its own group, the second in front of its `#endif`.
- The last two tests cover `isRootFollowedByIfDirective`, which only the formatter sets to `true`: it decides where the body ends its tree, and is ignored where a token follows, the end-of-file token included.

Results, Debug, all on the committed test files:

- Core, `SyntaxTriviaUtilities`: 122 passed, 0 failed.
- Analyzer, RH5405, RH5406, and RH5407: 335 passed, 0 failed.
- Architecture: 368 passed, 0 failed.

The Core tests cover existing code, so they pass from the start. To see them fail, 11 single edits of the two members and of `EndsInContinuableStatement` were made one at a time in a temporary worktree, now removed: each edit made at least one new test fail, and each of the seven new tests failed under at least one edit except `StartsConditionalGroupReturnsTrueForAnIfDirectiveInFrontOfTheToken`, which none of the edits targeted.

## Not covered, and why

- No existing Core test calls either member. The fix tests of RH5405 to RH5407 and `EmbeddedStatementConditionalDirectiveTests` pin the visible outputs, so the Core tests hold one short input per condition and side, not every shape again.
- CRLF: not repeated in Core; the members read tokens, node kinds, and directive trivia, never a line break. The fix tests run under both line endings.
- The `while (…) ;` condition of FMT-STRUCT-003: stays in the formatter and is pinned by its tests.

## Commands

- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~SyntaxTriviaUtilities"`
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5405|FullyQualifiedName~RH5406|FullyQualifiedName~RH5407"`
- `scripts/test.sh --configuration Debug --project architecture`

## Follow-up candidates

_None._

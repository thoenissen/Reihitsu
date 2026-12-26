Role: test implementer
Commit: b5205b3
Verdict: reproduced; tests written

New classes: `RH5104CommentsMustBeOnTheirOwnLineTouchingTokensTests` (below: T) and `RH5104CommentsMustBeOnTheirOwnLineCodeFixCostTests` (below: C), both in `tests/Reihitsu.Analyzer.Test/Formatting/`. C is added to the list in `CostTestCategoryTests` of the architecture tests.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| T `NoFixIsOfferedForACommentThatAloneSeparatesReturnFromAName` (the reproduction) | RH5104-012, SHARED-FIX-003 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (LF, CRLF) | fails |
| T `SpecExampleNoFixIsOfferedWhereTheTokensWouldReadDifferently` | RH5104-012, SHARED-FIX-003 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` (LF, CRLF) | fails |
| T `NoFixIsOfferedWhereTheTokensOfAStatementWouldReadDifferently`, 12 rows | RH5104-012, SHARED-FIX-003; FC-006, FC-022, FC-023 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | all 12 rows fail |
| T `NoFixIsOfferedForTwoCommentsOnOneLineThatEachSeparateOperators` | RH5104-012, SHARED-FIX-003 | the same | fails |
| T `SpecExampleTheLastCommentBetweenTheTokensStays` | RH5104-007, RH5104-012; FC-008 | `VerifyEachFixAllApplicationWithEndOfLine`, then no fix on the result | fails (LF, CRLF), on the result |
| T `WhitespaceBetweenTwoCommentsDoesNotKeepTheTokensApart` | RH5104-007, RH5104-012 | the same | fails (LF, CRLF), on the result |
| T `OnlyTheLastOfThreeCommentsBetweenTheTokensStays` | RH5104-007, RH5104-012 | the same | fails (LF, CRLF), on the result |
| T `OnlyTheCommentBetweenTokensThatReadTheSameLeavesASharedLine` | RH5104-007, RH5104-012 | the same | fails (LF, CRLF), on the result |
| T `FixAllLeavesACommentWhoseFixIsWithheldBetweenTheOthers` | RH5104-012, SHARED-FIX-002; FC-008 | `Verify` with one Fix All and two single fixes, then no fix on the result | fails (LF, CRLF) |
| T `SpecExampleCommentsBetweenTokensThatStillReadTheSameAreMoved` | RH5104-004, RH5104-012 | `VerifyFixAllInOneIterationWithEndOfLine` | passes (LF, CRLF) |
| T `ACommentBetweenTokensThatReadTheSameSideBySideIsMoved`, 11 rows | RH5104-004, RH5104-012; FC-003, FC-022, FC-023 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | passes |
| T `WhitespaceInFrontOfTwoCommentsKeepsTheTokensApart`, `TwoCommentsBetweenTokensThatReadTheSameAreMoved`, `ACommentThatSpansLinesBehindAnotherCommentIsMoved`, `ACommentBehindOneThatSpansLinesIsMoved` | RH5104-004, RH5104-012 | `VerifyEachCodeFixWithEndOfLine` | passes (LF, CRLF) |
| T `ACommentWithTheNextTokenOnALaterLineIsMoved`, `ACommentWithADirectiveInFrontOfTheNextTokenIsMoved`, `ACommentWithThePreviousTokenOnAnEarlierLineIsMoved`, `AFormFeedBehindTheCommentKeepsTheTokensApart` | RH5104-004, RH5104-012; FC-003, FC-019 | `VerifyCodeFixWithEndOfLine` | passes (LF, CRLF) |
| T `FixAllCorrectsEveryDiagnostic` (inherited) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | passes |
| C `DecidingTheFixForCommentsThatTouchTheArgumentsOfManyListsTakesLinearTime`, `DecidingTheFixForACommentInADeepChainTakesLinearTime` | no requirement; FC-046 | `LinearCostVerifier` | passes (LF, CRLF) |

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `return/* c */ a;` | LF | code fix, parsed documentation | reproduced | one action offered; none expected |

The tests above that expect a withheld fix all fail on the same difference, an offered action, except `FixAllLeavesACommentWhoseFixIsWithheldBetweenTheOthers`, which fails on the text the extra fix produces. A withheld-fix helper stops at its first failure, which is LF, so CRLF is observed separately only for the tests with an LF and a CRLF row.

The tests can all pass together: in a throwaway worktree, since deleted, a scratch guard made all 410 tests matching `RH5104` and both cost tests pass. No expected value comes from it; they come from the spec and the skeptic's candidates. With a scratch guard that parses the whole document per diagnostic, the first cost test failed (ratio 61, bound 20).

## Not covered, and why

- Existing tests whose output the change alters: none. No existing RH5104 test holds a comment that touches the token in front of it with code behind it on the line, except `{x/* c */}` in `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` (offered, stays) and the directive cases of RH5104-011 (withheld, stay). All other `RH5104` tests pass on this head.
- Keyword and name, `+ ++`, `- --`, `! ==`, binary `- -`, `a /b`, and `return (`: pinned by the spec-example tests, no row of their own.
- `a/* c */}` in a hole: pinned by the existing test named above.
- Further members and parents of the skeptic's table (such as `public int`, `class D`, top-level statements): the removal has one call site, `GetCommentRemoval` in the provider (`rg GetCommentRemoval src`), which works on text and not on the node kind.
- `$$"""{{...}}"""`: the test markup reads `$$` as a cursor position. A `$"""` hole takes its place.
- A tab behind the comment: SHARED-FIX-015 withholds that fix.
- A long single list for the cost: see *Follow-up candidates*. The cost test uses many lists of fixed length instead.
- Formatter, idempotency, and naming classes: the change reaches no formatter phase and renames nothing. RH6025 and RH3201 stay unchanged and have their own tests.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5104"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5104CommentsMustBeOnTheirOwnLineCodeFixCost"
scripts/test.sh --project architecture
```

Results on this head: 410 tests matching `RH5104`, 25 failed (all in T, listed above); cost tests 2 passed; architecture tests 368 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

- On unchanged code, asking the RH5104 fix for every comment of one long argument list (`1/* c */,` per line) grows faster than linearly: about 0.47 s for 2000 comments against 0.01 s for 250 per run (ratio 48.6 for eight times the size). Reached by Fix All. Damages no user code; no corpus hit.

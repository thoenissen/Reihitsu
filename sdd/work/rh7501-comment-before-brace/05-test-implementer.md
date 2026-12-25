Role: test implementer
Commit: 06578c5
Verdict: tests written

A background note of unknown author that came with my prompt named an outcome for the fix. I did not use it; the expected values come from RH7501-004 and the change doc.

All tests are in one new class, `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksClosingBraceTests.cs` (`BatchCodeFixTestsBase`). No existing test was changed. Production code is untouched.

## Tests

"Fails" means: today the fix is offered, or applied, where the requirement withholds it. Unless the row says otherwise, a test runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixWhenACommentFromAnEarlierLineEndsInFrontOfTheClosingBrace` (issue input 1, exact shape) | RH7501-004; FC-034 | `VerifyNoCodeFixIsOffered` | fails |
| `NoCodeFixWhenACommentStandsInFrontOfTheClosingBraceOnItsLine` (issue input 2, exact shape) | RH7501-004; FC-034 | `VerifyNoCodeFixIsOffered` | fails |
| `NoCodeFixForTheSpecificationExampleOfCommentsInFrontOfTheClosingBrace` (six sections) | RH7501-004; FC-021 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | fails |
| `NoCodeFixWhateverCommentStandsInFrontOfTheClosingBrace` (10 rows: skeptic inputs 3, 4, 5, 12, 10, 11, 13, 14, 19, 20) | RH7501-004; FC-003, FC-019, FC-021 | `VerifyNoCodeFixIsOffered`, modes Parse, Diagnose, None | all rows fail |
| `NoCodeFixWhenACommentStandsInFrontOfTheClosingBraceOfABlockThatHoldsOnlyTheBreak` (9) | RH7501-004; FC-003 | `VerifyNoCodeFixIsOffered` | fails |
| `NoCodeFixWhenTheBreakStatementOrACommentBehindItReachesTheLineOfTheClosingBrace` (3 rows: 6, 7, 8) | RH7501-004; FC-003 | as above, modes Parse, Diagnose, None | passes; already withheld, must stay so |
| `VerifySpecificationExampleOfCommentsThatEndAboveTheLineOfTheClosingBrace` (spec example; 16, 17) | RH7501-004; FC-003 | `VerifyCodeFixInEveryDocumentationMode` | passes; must stay offered |
| `VerifyCodeFixIsOfferedWhenTheClosingBraceStartsItsLine` (3 rows: 15, 18, 22) | RH7501-004; FC-003 | `VerifyCodeFixInEveryDocumentationMode` | passes; must stay offered |
| `VerifyFixAllLeavesSectionsWithACommentInFrontOfTheClosingBraceUnchanged` (21) | RH7501-004; FC-008 | `Verify`, one Fix All iteration | fails; both comments are copied in front of the moved `break` |
| `VerifyCodeFixMovesOnlyTheNestedBreakWhenACommentStandsInFrontOfTheOuterClosingBrace` (23) | RH7501-004; FC-008 | `VerifyEachFixAllApplicationWithEndOfLine`, raw text | fails; the outer comment is written twice |
| `GetFixAllScenario` of the class (comments above both braces) | base-class duty | `BatchCodeFixTestsBase` | passes |

Run of all RH7501 tests: 214 run, 193 passed, 21 failed. The 21 are the rows and tests marked "fails". Architecture tests: 368 passed, 0 failed.

The three spec example fixtures and the two issue inputs were compared by script with the text of the spec and the change doc: identical.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue input 1 | LF, CRLF | code fix | reproduced | an action is offered; expected none. In the Fix All test, the result holds a second ` */` in front of the `break` |
| Issue input 2 | LF, CRLF | code fix | reproduced | an action is offered; expected none. In the Fix All test, the result holds `/* a */` twice |

## Not covered, and why

- `//` on its own line above the brace: pinned by `VerifyCodeFixKeepsCommentBetweenBreakAndClosingBraceInsideBlock`.
- `// a` behind the brace: pinned by `VerifyCodeFixKeepsCommentBehindClosingBrace`.
- A directive in the gap: pinned by `NoCodeFixWhenAPragmaPairEnclosesTheBreak`, `NoCodeFixWhenARegionEnclosesTheBreak`, and `NoCodeFixWhenCodeOfAnotherBuildConfigurationFollowsTheBreak`.
- `break; }` on one line: pinned by `NoCodeFixWhenTheBreakSharesItsLineWithTheClosingBrace`.
- Skipped tokens in front of the brace: they need a syntax error; not tested.
- Formatter tests: the change reaches no formatter phase, and the fix does not call the formatter.
- FC-002, FC-015, FC-016, FC-031: about the shape and documentation of the production code; no test can show them beyond the boundary tests above.
- Other matrices of the catalog: the change removes no token, picks no element, reads no type, adds no walk that grows with its input, and orders nothing.
- Existing tests that assert a changed output: none. A search of the three existing test files that name RH7501 or its types found no `*/ }`, and every existing RH7501 test passes.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._

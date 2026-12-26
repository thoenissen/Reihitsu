Role: test implementer
Commit: 1bd7d9c2ddc7192fd834fa198689fe53b45b438c
Verdict: reproduced

## Tests

All in `tests/Reihitsu.Analyzer.Test/Formatting/RH5104CommentsMustBeOnTheirOwnLineDirectiveTests.cs`, a new class on `BatchCodeFixTestsBase`. "No offer" is `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`: LF and CRLF, documentation modes `Parse` and `Diagnose`; it also checks that the diagnostic is still reported.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForACommentInFrontOfAPragmaOnItsLine` (reproduction) | RH5104-011, SHARED-FIX-003 | No offer | fails |
| `SpecExampleNoFixIsOfferedInFrontOfADirectiveOnTheLineOfTheComment` | RH5104-011 | No offer | fails |
| `NoFixIsOfferedWhateverTheCommentAndItsSpacesAre` (4 rows) | RH5104-011; FC-003 | No offer | fails |
| `NoFixIsOfferedInFrontOfAnyDirectiveOnTheLineOfTheComment` (13 rows, disabled text included) | RH5104-011; FC-005, FC-019, FC-020 | No offer | fails |
| `NoFixIsOfferedBehindAnyCodeInFrontOfADirective` (7 rows) | RH5104-011; FC-016 | No offer | fails |
| `NoFixIsOfferedBehindARawStringThatEndsOnTheLineOfTheComment` | RH5104-011; FC-022 | No offer | fails |
| `NoFixIsOfferedBehindATypeOrAUsingDirectiveInFrontOfADirective` (4 rows, two at the end of the file) | RH5104-011; FC-016 | No offer | fails |
| `NoFixIsOfferedBehindATopLevelStatementInFrontOfADirective` (LF, CRLF) | RH5104-011; FC-016 | `VerifyNoCodeFixIsOffered` (mode `Parse`) | fails |
| `OnlyTheLastOfThreeCommentsInFrontOfADirectiveStays` (LF, CRLF) | RH5104-007, RH5104-011; FC-008 | `VerifyEachFixAllApplicationWithEndOfLine`, then no offer | fails |
| `AnOrdinaryCommentInFrontOfTheLastCommentBeforeADirectiveIsMoved` (LF, CRLF) | RH5104-007, RH5104-011 | same | fails |
| `ACommentInFrontOfTheCodeIsMovedAndTheOneInFrontOfTheDirectiveStays` (LF, CRLF) | RH5104-007, RH5104-011 | same | fails |
| `ACommentThatEndsInFrontOfTheCodeIsMovedAndTheOneInFrontOfTheDirectiveStays` (LF, CRLF) | RH5104-007, RH5104-011 | same | fails |
| `SpecExampleCommentsThatLeaveTheDirectiveBehindNoCodeAreMoved` (LF, CRLF) | RH5104-004, RH5104-011; FC-008 | `Verify` with 3 single fixes and 1 Fix All iteration, then no offer | fails |
| `ACommentThatSpansLinesInFrontOfADirectiveIsMoved` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `ACommentWithTheDirectiveOnTheNextLineIsMoved` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `ACommentInFrontOfOneThatSpansLinesAndADirectiveIsMovedToo` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| `ADocumentationCommentThatSpansLinesIsMovedFromTheCommentOnTheLineOfTheDirective` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `AnOrdinaryCommentThatSpansLinesIsMovedFromTheCommentOnTheLineOfTheDirective` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `CommentsWithTheDirectiveBehindABlankLineAreMoved` (LF, CRLF) | RH5104-004, RH5104-011; FC-003 | `VerifyEachCodeFixWithEndOfLine` | passes |

The class's inherited Fix All scenario (two comments, each with a directive on the next line) and the provider check pass.

43 results fail today. 41 fail because a fix is offered where none may be. The 2 of `SpecExampleCommentsThatLeaveTheDirectiveBehindNoCodeAreMoved` fail because `/** five */` is moved and `#region R` ends up behind `a++;`. The other 311 tests of the `RH5104` filter pass. The architecture project passes completely (368): `EveryRequirementOfAnEnforcedSpecIsCovered` is green again.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `a++; /** x */ #pragma warning disable CS0618` | LF (the test stops at the first failing arm; intake and skeptic ran LF and CRLF with `scripts/apply-fix.sh`) | RH5104 code fix | reproduced | one action offered; expected none |
| Second example of RH5104-011 | LF, CRLF | RH5104 code fix, single fixes one after another | reproduced | `a++; #region R`; expected `a++; /** five */ #region R` |

## Not covered, and why

- `/// x` with the directive on the next line: pinned by `ACommentBehindAUsingDirectiveInFrontOfADirectiveIsMoved` (`RH5104CommentsMustBeOnTheirOwnLineCommentKindTests`). `CommentsWithTheDirectiveBehindABlankLineAreMoved` ends in a `///` comment with a blank line behind it.
- `#line hidden`: written, run, and removed. The test harness gets no RH5104 diagnostic for that file.
- `#error`: the input is a compile error. `#define` and `#undef`: not allowed behind code. `#r`, `#load`, `#!`, `#:`: not allowed behind code in an ordinary source file. Not run.
- `/* */` or `/***` directly in front of the directive, and documentation mode `None`: the input does not compile (02-skeptic.md).
- Positions silent or withheld for another reason (RH5104-008, SHARED-FIX-015): 02-skeptic.md, *Not reached*; the change does not touch them.
- Existing tests with a changed output: none. `rg '\*/(\|\})?\s*#' tests` finds no RH5104 test with a directive behind a comment on its line.
- Formatter tests, idempotency, and combined pipeline: the formatter is not changed and the fix does not call it.
- FC-046: no cost test. Decision 3 is a check on the trivia of the comment's line; nothing new grows with the input. The auditor should reopen this if the guard parses or walks the document.
- Token joining around a comment that touches the token in front of it: out of this run (decision 6). Rows with no whitespace in front of the comment only assert that no fix is offered.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5104CommentsMustBeOnTheirOwnLineDirectiveTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5104"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

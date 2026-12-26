Role: test implementer
Commit: this commit (tests and handover)
Verdict: tests written

Repair round 3: finding 3 of `26-auditor.md`, row 19 of `Decisions taken`, on the specs of `f56554c`. 20 new test methods. 46 of their rows fail on the unchanged production code, each because a code fix is offered that must be withheld; the reported diagnostics are the marked ones. No existing test was changed.

`¶` marks the other line break in the fixtures. Every test with a line ending runs as LF with one or more CRLF and as CRLF with LF.

## Tests

`UsingDirectiveBlockLineEndingTestsBase<TAnalyzer, TCodeFix>` (new, `Ordering`), run by `RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceLineEndingTests` (new, `Ordering`) and `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsLineEndingTests` (new, `Formatting`). There are two fix providers to cover: RH7201 to RH7206 share the registration in `UsingDirectiveOrderingCodeFixProviderBase`, and RH7207 has its own.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixWhenACommentBehindTheBlockDecidesForTheOtherLineEnding` | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `NoCodeFixWhenDisabledTextBehindTheBlockDecidesForTheOtherLineEnding` | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `NoCodeFixWhereTheFixWouldCreateALineBreakOfTheOtherLineEnding` (blank line between groups; line break of FMT-USING-013) | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `NoCodeFixWhenTheBlockHoldsOneOtherLineBreak` (6 places in the span) | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `NoCodeFixWhenADocumentationCommentOnTheLineOfTheLastDirectiveEndsInAnotherLineBreak` | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `NoCodeFixForABlockWithALineBreakInADocumentOfLoneCarriageReturns` (2 places) | SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |
| `AnotherLineBreakWithholdsTheFixForItsOwnBlockOnly` | SHARED-USING-012 | `ApplyCodeFixAsync`, `TryApplyCodeFixAsync` | fail, on the second block |
| `CodeFixIsOfferedWhenACommentBehindTheBlockHoldsOneOtherLineBreak` | SHARED-USING-012 | `VerifyExactCodeFix` | pass |
| `CodeFixIsOfferedWhenTheHeaderHoldsTheLineEndingOfTheDocument` | SHARED-USING-012 | `VerifyCodeFixWithEndOfLine` | pass |
| `CodeFixIsOfferedWhenADocumentationCommentBelowTheBlockEndsInAnotherLineBreak` | SHARED-USING-012 | `VerifyExactCodeFix` | pass |
| `CodeFixIsOfferedWhenTheLineInFrontOfTheBlockEndsInAnotherLineBreak` | SHARED-USING-012 | `VerifyExactCodeFix` | pass |
| `CodeFixIsOfferedWhenCodeOnTheLineOfTheLastDirectiveEndsInAnotherLineBreak` | SHARED-USING-012 | `VerifyExactCodeFix` | pass |
| `CodeFixIsOfferedForABlockAtTheEndOfTheFile` | SHARED-USING-012 | `VerifyCodeFixWithEndOfLine` | pass |
| `CodeFixIsOfferedForABlockWithoutALineBreakInADocumentOfLoneCarriageReturns` | SHARED-USING-012, FMT-PIPE-030 | `VerifyExactCodeFix` | pass |

`GetFixAllScenario` of the base class holds two blocks and one other line break behind the first block; the inherited `FixAllCorrectsEveryDiagnostic` passes.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7203 line-ending class: `FormatterReordersABlockWithAnotherLineEnding` | SHARED-USING-012 | `Format` | pass |
| RH7201, RH7202, RH7204, RH7205, RH7206 analyzer test classes: `BlockWithAnotherLineEndingIsReportedWithoutCodeFix` (one method each) | RH7201-004, RH7202-004, RH7204-004, RH7205-004, or RH7206-004, with SHARED-USING-012 and SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | fail |

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- Existing tests whose expectation changes: none found. The using-directive fix tests write every source with one line ending (checked by searching the RH7201 to RH7207 test classes for `\r` and for how `endOfLine` is used; the files themselves are LF).
- The offered side for RH7201, RH7202, RH7204, RH7205, and RH7206: `HashLineInCommentDoesNotPreventReportAndFix` in each class pins it under LF and CRLF, with a header that spans lines.
- The detection itself (FMT-PIPE-007), ties included: unchanged; `LineEndingUtilitiesTests` pins it.
- `U+0085`, `U+2028`, and `U+2029` in the block: the lone `\r` rows stand for a line break that is neither `\n` nor `\r\n`.
- A `/** */` comment that spans lines behind the last directive: it is leading trivia of the next token, like the `///` comment tested.
- FMT-PIPE-030 changed only in the input its callers pass, which the withheld tests cover.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720|FullyQualifiedName~UsingDirectiveCodeFixUtilitiesTests"`: 46 of 624 fail, all in the tests above.
- `scripts/test.sh --project architecture`: 368 of 368 pass.

The maintainer's messages copied into the prompt as background were not used.

## Follow-up candidates
_None._

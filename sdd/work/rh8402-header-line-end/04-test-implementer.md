Role: test implementer
Commit: e499b68
Verdict: tests written

## Tests

All in `tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs`. 46 new cases: 27 fail, 19 pass; the 80 existing cases pass. Every failure is the missing RH8402 diagnostic (expected 1, actual 0; in the withheld-fix tests expected 2, actual 1). "Both" means LF and CRLF in one case.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TextBehindTheHeaderOnItsLastLineIsReportedAndReplaced` (7) | RH8402-003, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `CommentOnTheLineBehindTheHeaderIsNotReported` (both, header with and without a final line break) | RH8402-003 | `VerifySpecificationFileIsNotReported` | pass |
| `LineTerminatorBehindTheHeaderIsNotReported` (6 terminators) | RH8402-003 | `VerifySpecificationFileIsNotReported` | pass |
| `InvisibleCharacterBehindTheHeaderOnItsLastLineIsReported` (2) | RH8402-003 | `VerifySpecificationFile` | fail |
| `FixWithHeaderEndingInLineBreakReplacesAHeaderWithoutALineBreakDirectlyBehindIt` (3) | RH8402-003, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | pass |
| `HeaderEndingInLineBreakIsNotReported` (3) | RH8402-003 | `VerifySpecificationFileIsNotReported` | pass |
| `HeaderEndingInTwoLineBreaksNeedsTheBlankLine` | RH8402-003 | `VerifySpecificationFile` | pass |
| `CodeBehindADelimitedHeaderOnItsLineIsReportedWithoutAFix` (6, both) | RH8402-003, SHARED-FIX-017 | `VerifyFixIsWithheld` | fail |
| `CodeBehindADelimitedHeaderThatSpansLinesIsReportedWithoutAFix` | RH8402-003, SHARED-FIX-017 | `VerifyFixIsWithheld` | fail |
| `CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced` (5) | RH8402-003, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `DelimitedHeaderAtTheEndOfItsLineIsNotReported` (3) | RH8402-003 | `VerifySpecificationFileIsNotReported` | pass |
| `FixKeepsAHeaderLineWithoutTheWordCopyrightBelowTheHeader` (4) | RH8402-003, RH8402-005 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `FixReplacesAHeaderLineWithoutTheWordCopyrightTogetherWithAnOldHeader` | RH8402-003, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `FixReplacesANoteTogetherWithTheOldHeader` (2) | RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | pass |
| `TextBehindTheHeaderOnItsLastLineIsReportedWhenDocumentationModeIsNone` | RH8402-003, RH8402-007 | `VerifySpecificationFileFixWhenDocumentationModeIsNone` | fail |

- Changed existing test: `FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine` now calls the extracted helper `VerifyFixIsWithheld`; input and assertions are the same.
- No existing test asserts an output this change alters: `rg -i "8402|copyright" tests` finds only the RH8402 tests, the Tooling tests (files without a header, and correct headers in the output), RH0001's configuration tests, and formatter tests without RH8402.
- The passing cases hold the boundary against an implementation that is too strict: the six line terminators, and a configured header that ends with a line break.
- Expected values come from the specs. Afterwards, all 126 cases passed against a throwaway comparison in a separate worktree, since deleted, so the tests can be met without a change to the code fix.

## Not covered, and why

- Correct header with code on the next line, a file that ends directly behind the header, spaces at the end of the last line: pinned by `SpecificationHeaderWithPlaceholders`, `SpecificationHeaderWithCarriageReturnLineFeed`, and `WhitespaceAtTheEndOfAHeaderLineIsNotReported`.
- `// Licensed under Apache.` with the header `// Licensed under MIT.`: same path as `FixKeepsLeadingCommentBelowHeader`; not newly reported.
- Fix All: the provider does not change and there is one diagnostic per file; `GetFixAllScenario` pins two documents, and `VerifyFixIsWithheld` runs Fix All over two.
- `#pragma` or `#if` on the header's last line behind `*/`: not an input (CS1040). A `#pragma` on the next line is covered; an `#if` there reaches the same end of the comment run in `ScanLeadingTrivia`.
- The other shapes behind `/* Licensed under MIT. */`: the fix inserts at position 0 for every run without the word, so code and a comment stand for all.
- Fix output for a configured header that ends with two line breaks: the diagnostic is tested; no spec example gives the fix.
- Idempotency and combined-pipeline tests: no formatter phase changes.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402"
scripts/test.sh --project architecture
```

The architecture tests passed (368) on the test file before its last small edit (one data row added, one local extracted).

## Follow-up candidates

_None._

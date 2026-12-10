Role: test implementer
Commit: 6910d58
Verdict: tests written

Repair round 2: lead decisions 11 and 14 of `00-lead.md` (auditor findings #1 and #3 with members a–d), RH7501-004 as changed in e017af0. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH7501-004 and its examples, never from patched code.

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests.cs`. Every test runs under LF and CRLF; every `///` test also under `DocumentationMode.Parse` and `DocumentationMode.None` (four data rows). New private helper `VerifyCodeFixWithDocumentationMode` (markup `Verify` with Fix All and re-analysis, parse options set to the mode), the same transform the removed None-mode test used.

## Changed and removed tests

- `VerifyCodeFixLinesUpBreakBehindDocumentationCommentAndKeepsMultiLineCommentThatStays` → replaced by `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock`, the new positive spec example (`/// about A` and the two-line `/* */` stay above a blank line). Its old `case 1`/`case 2` (a single `///` moving) are now the no-fix cases of `NoCodeFixWhenADocumentationCommentBelowABlankLineWouldMoveWithTheBreak` and `case 1` of `NoCodeFixWhenADocumentationCommentStandsAtTheBreak`.
- `NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak`: two-`///` case removed, as in the spec example.
- `VerifyCodeFixMovesADocumentationCommentLineWithoutDocumentationParsing`: removed; its input (blank, `/// leave the section`, `break;`) is `NoCodeFixWhenADocumentationCommentBelowABlankLineWouldMoveWithTheBreak` under `None`.
- `NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreakWithoutDocumentationParsing` → `NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreak`, both modes.
- `VerifyCodeFixKeepsDocumentationCommentAboveABlankLineInTheBlock`: now both modes (the staying side of the new condition).

`rg` for `///` lines inside test sources over every RH7501 test: only this class holds any; the main `…AnalyzerTests` class has none. The rule page holds no `///`.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock` | RH7501-004 (spec positive example) | `VerifyEachCodeFixWithEndOfLine` | pass |
| `NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak` | RH7501-004 (spec multi-line example) | `VerifyNoCodeFixIsOffered` | pass |
| `NoCodeFixWhenADocumentationCommentStandsAtTheBreak` | RH7501-004 (spec `///` example, four cases); FC-040; auditor #1 (c) | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all four rows: fix offered |
| `NoCodeFixWhenADocumentationCommentBelowABlankLineWouldMoveWithTheBreak` | RH7501-004; FC-040; decision 11 (former single-`///` fix) | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all rows: fix offered |
| `NoCodeFixWhenADocumentationCommentStandsBehindTheOpeningBraceOfABlockThatHoldsOnlyTheBreak` | RH7501-004 (token in front is `{`); decision 14; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all rows: fix offered |
| `NoCodeFixWhenDocumentationCommentLinesStandInsideTheBreakStatement` | RH7501-004; auditor #1 (a); FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail under `None` (fix offered); passes under `Parse` |
| `NoCodeFixWhenDocumentationCommentLinesFollowTheBreakStatement` | RH7501-004; auditor #1 (b), (d); FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all rows: fix offered |
| `NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreak` | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | pass (already withheld) |
| `VerifyCodeFixKeepsDocumentationCommentAboveABlankLineInTheBlock` | RH7501-004 (a `///` on a staying line does not withhold); FC-003 | `VerifyCodeFixWithDocumentationMode` | pass |
| `VerifyCodeFixMovesACommentOfFourSlashesWithTheBreak` | RH7501-004 ("exactly three slashes"); FC-003 | `VerifyCodeFixWithDocumentationMode` | pass |

Observed on 6910d58 plus these tests, `FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks`: 18 failed, 96 passed (114). Every failure is "No code fix may be offered for the diagnostic at …"; no compile or harness failure. Architecture tests: 282 passed.

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

- A `///` on the `break`'s own line in front of the keyword: impossible, a `///` comment runs to the line end.
- `/** */` one-line and multi-line comments at the `break`: not `///` comments; pinned by `VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem` and `NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesWouldMoveWithTheBreak`.
- Decision 12 (Core helper for multi-line `/* */`) changes no output; the existing multi-line tests pin the outputs it must keep.
- Other failure classes: as in `04-test-implementer.md`; this round changes only the withholding condition.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"
```

## Follow-up candidates

_None._

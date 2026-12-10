Role: test implementer
Commit: ed0fdfd
Verdict: tests written

This is the architecture refusal pass. It covers lead decisions 15 and 16 of `00-lead.md`, auditor finding #4 (members a–e of `17-auditor.md`), and RH7501-004 as changed in 7b7f498. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value comes from RH7501-004, its examples, and `18-spec-author.md`. None comes from patched code.

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests.cs`. Every test changed or added here runs under LF and CRLF, and under `DocumentationMode.Parse` and `DocumentationMode.None`, so each has four data rows.

## Changed tests

- `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock` gains the spec's `case 3` (`/** about A */` above a blank line stays in the block, and the fix is offered). It now runs in both documentation modes through `VerifyCodeFixWithDocumentationMode`. Before, it used the default mode only.
- `VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem`, `case 1`: the moving comment `/** leave the section */` is now `/* leave the section */`. RH7501-004 now withholds the fix for a `/** */` comment that moves with the `break`; the spec's `/** */` negative example `case 1` states that, and the new test below pins it. The test's subject is a one-line delimited comment moving, so an ordinary `/* */` keeps that subject. I updated the summary to match.
- `NoCodeFixWhenADocumentationCommentStandsBehindTheStatementInFrontOfABlankLineAndTheBreak` gains `case 3` and `case 4`. They are its `///` cases 1–2 written with `A(); /** about A */`. RH7501-004 says a documentation comment behind the token in front of the `break` on that token's line withholds the fix, also when a blank line follows. The auditor listed this shape under *Holds* for the old rule, and it is withheld now.

I checked every other RH7501 test for a changed output. `rg '/\*\*'` over `RH7501…AnalyzerTests.cs`, `Formatter.Test/Regression/BlankLines/BracedSwitchSectionBlankLineTests.cs`, and `documentation/rules/RH7501.md` finds nothing. In this class, the only other `/**` is `NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesWouldMoveWithTheBreak`, which already expects no fix. I left it unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock` (spec staying example, cases 1–3) | RH7501-004; FC-040; FC-003 (staying side) | `VerifyCodeFixWithDocumentationMode` | pass |
| `VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem` (`/* */` in case 1) | RH7501-004 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `NoCodeFixWhenADocumentationCommentStandsBehindTheStatementInFrontOfABlankLineAndTheBreak` (+ `/** */` cases 3–4) | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows: "No code fix may be offered for the diagnostic at …" |
| `VerifyCodeFixMovesBreakAtAnEmptyDelimitedComment` (spec `/**/` boundary example: `break; /**/` moves with the `break`, `A(); /**/` stays) | RH7501-004; FC-003 (`/**/` is not a documentation comment) | `VerifyCodeFixWithDocumentationMode` | pass |
| `NoCodeFixWhenADelimitedDocumentationCommentStandsAtTheBreak` (spec `/** */` negative example, cases 1–8; members a–e of #4 are cases 6, 2, 3, 8, 7) | RH7501-004; FC-040; FC-044 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows: fix offered |
| `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` (`/*** leave the section */` above the `break`; `break; /*** done */`) | RH7501-004 (documentation comment by its text, every mode, SHARED-COMMENT-001; spec author's *Internal choices*); FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows: fix offered |

Run on ed0fdfd, filter `FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks`: 12 failed and 120 passed, 132 in total (118 before this pass plus 14 rows). Every failure is the no-fix assertion `Assert.IsEmpty(actions, "No code fix may be offered for the diagnostic at …")` in `AnalyzerTestsBase.VerifyNoCodeFixIsOffered`. None is a compile or harness failure. Each failing test stops at the first offered diagnostic, so its run does not show which further cases also get a fix. After the implementation, every case must be withheld. Architecture tests: 282 passed.

## Scenarios (bug fix)

_N/A_: behavior change.

## Not covered, and why

- A multi-line `/** */` that stays in the block (above a blank line). The fix is offered here, and two existing pins cover the two parts. Case 2 of the staying example has a multi-line `/* */` that stays. Case 3 has a one-line `/** */` that stays. The condition the change adds is the comment's kind, not its line count.
- The block-only-`break` shape with a blank line (`{ /** note */`, blank, `break;`). It reaches the same place of the fourth condition as negative `case 3` (behind the token in front of the `break`). The blank line changes only which lines move. Cases 3 and 4 above cover the split with a moving comment, behind a statement.
- Other places the change does not reach: Fix All and the second pass are unchanged; the `GetFixAllScenario` and the existing positive tests pin them. The withholding changes only whether a fix is offered.
- Other failure classes: as in `12-test-implementer.md` and `04-test-implementer.md`. This pass changes only the withholding condition.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

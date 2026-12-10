Role: test implementer
Commit: 81ddb5c
Verdict: tests written

This pass is the second architecture refusal. It covers lead decisions 17 and 19 of `00-lead.md`, auditor finding #5 (members a-e of `23-auditor.md`), and RH7501-004 as changed in f47a610 (`24-spec-author.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value comes from RH7501-004 and its two new examples. None comes from patched code.

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests.cs`. Every new test has four data rows: LF and CRLF, each under `DocumentationMode.Parse` and `DocumentationMode.None`.

## Changed tests

None. I checked whether the spec diff changes any existing output. `rg '^\s*\} *(//|/\*|case|\})'` over both RH7501 analyzer test files finds one hit: `VerifyCodeFixKeepsCommentBehindClosingBrace` in `RH7501…AnalyzerTests.cs` (`} // end of default`, fixed, Parse mode, LF). It is on the fixable side of the new condition, so I left it as it is. `Formatter.Test/Regression/BlankLines/BracedSwitchSectionBlankLineTests.cs` tests the formatter, which RH7501-004 does not cover. The `GetFixAllScenario` and every other positive test end each block's `}` with a line end, so their outputs stay as they are.

## Tests

I split the spec's negative example into one test per case. `VerifyNoCodeFixIsOffered` stops at the first diagnostic that gets a fix, so with one test per case a red run shows each case separately.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixKeepsANonDocumentationCommentBehindTheClosingBraceOfTheBlock` (spec positive example, cases 1-4: `//`, `/* */`, `/**/`, multi-line `/* */` followed by a line end) | RH7501-004; FC-003 (fixable side of the brace condition and of the documentation-comment place); FC-021 | `VerifyCodeFixWithDocumentationMode` | pass, all 4 rows |
| `VerifyCodeFixKeepsACommentOfFourSlashesBehindTheClosingBraceOfTheBlock` (`} //// after the block`) | RH7501-004; FC-003 (`////` is not a documentation comment, new fifth place) | `VerifyCodeFixWithDocumentationMode` | pass, all 4 rows |
| `NoCodeFixWhenADelimitedDocumentationCommentStandsBehindTheClosingBraceOfTheBlock` (negative case 1, member a) | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows: "No code fix may be offered for the diagnostic at …" |
| `NoCodeFixWhenASingleLineDocumentationCommentStandsBehindTheClosingBraceOfTheBlock` (negative case 2, member b) | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows, same message |
| `NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesStandsBehindTheClosingBraceOfTheBlock` (negative case 3, member c) | RH7501-004; FC-040 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows, same message |
| `NoCodeFixWhenTheNextCaseLabelStandsBehindTheClosingBraceOfTheBlock` (negative case 4, member d) | RH7501-004; FC-021 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows, same message |
| `NoCodeFixWhenATokenFollowsAMultiLineCommentBehindTheClosingBraceOfTheBlock` (negative case 5; boundary against positive case 4) | RH7501-004; FC-003 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows, same message |
| `NoCodeFixWhenTheClosingBraceOfTheSwitchStandsBehindTheClosingBraceOfTheBlock` (negative case 6, member e) | RH7501-004; FC-021 | `VerifyNoCodeFixIsOffered(…, mode)` | fail, all 4 rows, same message |

Run on 81ddb5c with the filter `FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks`: 24 failed and 140 passed, 164 in total (132 before this pass plus 32 new rows). Every failure is the no-fix assertion in `AnalyzerTestsBase.VerifyNoCodeFixIsOffered`, at the marked `break`. None is a compile error or a harness failure. All 8 positive rows pass, as `24-spec-author.md` states (today's output). Architecture tests: 282 passed.

For each negative case except case 6, I gave the next section as `case 2: break;` without a block. That keeps the input to one diagnostic. Case 6 is the switch's last section by construction.

## Scenarios (bug fix)

_N/A_: behavior change.

## Not covered, and why

- Fix All and the second pass: unchanged. The new condition only decides whether a fix is offered. `GetFixAllScenario` and the existing positive tests pin both.
- Trailing whitespace only behind `}` (`}   ⏎`): a line end follows the brace with no comment, which is the same shape as every existing positive test apart from the whitespace trivia. The condition the change adds is about tokens and comments behind the brace, not about whitespace.
- A directive behind `}`: a directive must start its line, so a line end always lies between `}` and the directive. That is the fixable shape the existing tests already cover. The directive condition between the `break` and the brace is unchanged.
- Other failure classes: as in `19-test-implementer.md`, `12-test-implementer.md`, and `04-test-implementer.md`. This pass changes only the withholding condition at the closing brace.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

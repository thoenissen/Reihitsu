Role: test implementer
Commit: f7347f8
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH7501-004 as changed (8e0099b, e3948fd), the maintainer answers and decisions 2, 4, and 7 in `00-lead.md`, never from patched code.

Files:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests.cs` (new class, `BatchCodeFixTestsBase`, its own `GetFixAllScenario` with blank lines)
- `tests/Reihitsu.Analyzer.Test/Formatting/RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzerTests.cs`: removed the characterization test `VerifyCodeFixMovesBlankLineInFrontOfBreakWithIt`, which pinned the replaced output (`}`, blank, `break;`). Its input is `case 1` of the new spec-example test, which asserts the new output. No other existing test asserts a changed output: `rg -U` over `tests/` for a blank line (and comments) between `}` and `break` finds no other RH7501 test; `BracedSwitchSectionBlankLineTests` is formatter-only and the formatter is not involved.

Every fix-result test runs under LF and CRLF (`[DataRow("\n")]`, `[DataRow("\r\n")]`) through `VerifyCodeFixWithEndOfLine` (one diagnostic) or `VerifyEachCodeFixWithEndOfLine` (several): markup verification with Fix All and re-analysis (one-pass convergence, no RH7501 left), plus the single fix applied to the raw text and compared exactly, line endings included. Every no-fix test runs `VerifyNoCodeFixIsOffered` under both line endings.

## Tests

All in `RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksBlankLineTests`, each under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyCodeFixRemovesOneOrSeveralBlankLinesInFrontOfTheBreak` | RH7501-004 (spec example, one and two blanks); skeptic cells 1, 2 | `VerifyEachCodeFixWithEndOfLine` | fail: blank line between `}` and `break` |
| `VerifyCodeFixRemovesBlankLineBehindOpeningBraceWhenTheBreakIsTheOnlyStatement` | RH7501-004 (spec example); cell 3; *Picking the last element*, one element | `VerifyCodeFixWithEndOfLine` | fail: blank line kept |
| `VerifyCodeFixSplitsCommentsInFrontOfTheBreakAtTheLastBlankLine` | RH7501-004 (spec comments example, `case 1`–`3`); cell 4; FC-002, FC-003 | `VerifyEachCodeFixWithEndOfLine` | fail: blank kept, `// about A` and `// first` moved |
| `VerifyCodeFixLinesUpBreakBehindDocumentationCommentAndKeepsMultiLineCommentThatStays` | RH7501-004 (spec `///` example, `case 1`–`3`); cell 9; FC-040 (Parse/Diagnose) | `VerifyEachCodeFixWithEndOfLine` | fail: `break` in column 20 behind `///`, staying `/* */` moved |
| `NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak` | RH7501-004 (spec negative example, three cases) | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `VerifyCodeFixRemovesBlankLineThatHoldsSpacesAndATab` | RH7501-004; cell 5 | `VerifyCodeFixWithEndOfLine` | fail: whitespace line moved and re-indented |
| `VerifyCodeFixKeepsTheWhitespaceOfABlankLineThatStaysInTheBlock` | RH7501-004 ("as written"); cell 6 | `VerifyCodeFixWithEndOfLine` | fail: staying lines moved |
| `VerifyCodeFixRemovesBlankLineInFrontOfACommentOnTheBreaksLine` | RH7501-004; cell 7; FC-021 (comment on the line) | `VerifyCodeFixWithEndOfLine` | fail: blank kept |
| `NoCodeFixWhenACommentWithAnEmptyLineInsideItWouldMoveWithTheBreak` | RH7501-004 (blank-line definition, multi-line condition); cell 8; FC-001 | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `VerifyCodeFixKeepsDocumentationCommentAboveABlankLineInTheBlock` | RH7501-004; cell 9 second shape | `VerifyCodeFixWithEndOfLine` | fail: `/// note` and blank moved |
| `VerifyCodeFixSplitsCommentsInFrontOfABreakThatIsTheOnlyStatement` | RH7501-004; cell 10 | `VerifyEachCodeFixWithEndOfLine` | fail: blank kept, staying comment moved |
| `VerifyCodeFixKeepsTheOrderOfAStayingCommentAndACommentBehindTheBreak` | RH7501-004; cell 11; FC-004 | `VerifyCodeFixWithEndOfLine` | fail: `// about A` moved |
| `VerifyCodeFixKeepsBlankLineBetweenTheBreakAndTheClosingBrace` | RH7501-004; cell 12; *Both sides of a removed token* (leading trivia of the token behind) | `VerifyCodeFixWithEndOfLine` | fail: blank in front of `break` kept |
| `VerifyCodeFixKeepsBlankLinesBetweenEarlierStatements` | RH7501-004; cell 13; *Picking the last element*, three elements | `VerifyCodeFixWithEndOfLine` | fail: blank in front of `break` kept |
| `VerifyCodeFixKeepsTheEndOfLineCommentOfTheTokenInFrontOfTheBreak` | RH7501-004; cell 14; FC-021 (trailing trivia of the token in front, `}` and `{` cases) | `VerifyEachCodeFixWithEndOfLine` | fail: blank kept |
| `VerifyCodeFixKeepsAMultiLineCommentBehindTheTokenInFrontOfTheBreak` | RH7501-004 (decision 7, third point); both sides: no blank / blank | `VerifyEachCodeFixWithEndOfLine` | fail on `case 2` only (blank kept); `case 1` already holds |
| `NoCodeFixWhenACommentInsideTheBreakStatementSpansSeveralLines` | RH7501-004 (decision 7, second point) | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem` | RH7501-004; `/** */` of one line (trivia matrix); a one-line comment moving below a staying multi-line comment (other side of the multi-line condition) | `VerifyEachCodeFixWithEndOfLine` | fail: blank kept, `/* about A */` moved |
| `NoCodeFixWhenADelimitedDocumentationCommentThatSpansSeveralLinesWouldMoveWithTheBreak` | RH7501-004; `/** */` member of the trivia matrix | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `NoCodeFixWhenAPragmaPairFollowsABlankLineInFrontOfTheBreak` | RH7501-004 (directive condition); FC-019, FC-020 | `VerifyNoCodeFixIsOffered` | pass (guard unchanged) |
| `NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreakWithoutDocumentationParsing` | RH7501-004; FC-040 (`DocumentationMode.None`) | `VerifyNoCodeFixIsOffered(…, DocumentationMode.None)` | fail: fix offered |
| `VerifyCodeFixMovesADocumentationCommentLineWithoutDocumentationParsing` | RH7501-004; FC-040 (`DocumentationMode.None`) | `Verify` with a parse-options transform, both line endings | fail: blank kept |
| `VerifyCodeFixRemovesBlankLinesInFrontOfBreaksOfNestedSwitchSections` | RH7501-004; cell 16 nested shape; FC-008 | `VerifyEachCodeFixWithEndOfLine` | fail: blanks kept |
| `VerifyCodeFixRemovesBlankLineInFrontOfALabeledBreak` | RH7501-004; cell 17 | `VerifyCodeFixWithEndOfLine` | fail: blank kept |
| `FixAllCorrectsEveryDiagnostic` (inherited; `GetFixAllScenario` with a blank line in front of both breaks) | cell 16 Fix All shape; FC-008 | `BatchCodeFixTestsBase` | fail: blanks kept |

Observed on f7347f8 plus these tests: 47 failed, 41 passed in `FullyQualifiedName~RH7501` (88 total). Every failure is the expected-versus-actual difference named above (diff output or "No code fix may be offered … actual count: 1"); no compile or harness failure. `RuleDocumentationExampleTests.EveryNonOptedOutDocumentPassesVerification` still fails for RH7501 with `CodeFixOutputDiffers`, as the spec author reported; it turns green with the fix. Architecture tests: 282 passed.

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

- **Directive members of the trivia matrices** (`#if`/`#endif` with disabled text, `#region`, `#nullable`): the guard `CanMoveBreak` is unchanged, and existing tests pin them: `NoCodeFixWhenExcludedCodeLiesInFrontOfTheBreak`, `NoCodeFixWhenConditionalCodeLiesInFrontOfTheBreakWithTheSymbolDefined`, `NoCodeFixWhenARegionEnclosesTheBreak`, `NoCodeFixWhenAPragmaPairEnclosesTheBreak`, `NoCodeFixWhenANullableDirectiveStandsInFrontOfTheBreak`, `NoCodeFixWhenCodeOfAnotherBuildConfigurationFollowsTheBreak`. One new cell adds a blank line next to a `#pragma` pair.
- **Existing no-blank outputs** (comment moves, `/* exit */ break;`, comment behind `}`, comment between `break` and `}`, `case 1: {` layout, CRLF without blank, empty block, labeled break, nested Fix All without blanks): pinned by the existing tests in the main class, which still pass.
- **Picking the last element, "picked element written twice"** (`break; break;`): the selection (`TryGetFixableNodes`, analyzer) is unchanged; `VerifyNoDiagnosticWhenBreakStatementIsNotLastStatementInExplicitSwitchCaseBlock` and `VerifyNoCodeFixWhenBreakStatementIsNotLastStatementInExplicitSwitchCaseBlock` pin it.
- **FC-007 (RH5020 on the result):** decided by the lead (decisions 1 and 5): no test asserts RH5020's absence.
- **Formatter parity, idempotency of a formatter phase, FMT-UNSUP cells (FC-010–FC-014, FC-028, FC-038–FC-043):** the RH7501 fix does not call the formatter and no formatter output changes (change doc).
- **FC-006, FC-022–FC-026, FC-029, FC-036, FC-045:** the change only splits trivia; no token is built or renamed, no type is read.
- **FC-009:** the no-fix tests check that no action is registered; every fix test checks the document changes.
- **FC-018:** not a naming fix.
- **FC-046:** the split is a walk over one trivia list; no new per-node recursion.
- **FC-030:** covered by the exact-text comparisons of the whole document.
- **Skeptic cell 8 as written** (comment moves whole, as today): superseded by decision 4; the test asserts the withheld fix.

Assumption the lead may check: for `DocumentationMode.None`, I read RH7501-004's sentence "two or more `///` lines in a row are one documentation comment that spans several lines" as textual, independent of the parse mode, so two `///` lines withhold the fix also when they are lexed as `//` comments (FC-040: the IDE and other callers answer alike). No visible output beyond the withheld fix is in question.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocks"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"
```

## Follow-up candidates

_None._

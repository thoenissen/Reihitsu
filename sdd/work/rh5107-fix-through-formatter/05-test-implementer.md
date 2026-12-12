Role: test implementer
Commit: f82c82b
Verdict: tests written

My prompt named the issue, slug, lane, branch, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict. The coordinator corrected the starting head from 581ec65 to f82c82b, which matches `git log`. Expected values come from the examples and requirements of RH5107-003 and RH5107-004, from SHARED-FIX-002/007/010/011/013, and from the change doc. I did not read them off any code.

As a sanity check only, I formatted every expected output with `scripts/format.sh` (copies in `/tmp/ti5107/fx`). The parameter-list layout matched in every file. Each other difference is one the spec names:
- code inside a parameter (`int  a`, `1 +⏎2`);
- code outside the list (bodies, `: base`, `=> a`, the anonymous-method block);
- an opening parenthesis that starts a line;
- `K` (FMT-PIPE-035);
- the tab the formatter replaces.

## Tests

Files:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests.cs` (changed and new tests)
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.cs` (new)

"Fails now" means it fails on f82c82b for the reason given. "Passes now" means the output is one the change leaves unchanged.

### Existing tests changed (their asserted output is one the change doc changes)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFirstParameterBelowTheOpeningParenthesisJoinsIt` (was `VerifyContinuationStaysAlignedWhenFirstParameterIsOnItsOwnLine`) | RH5107-003 | `Verify` | Fails: first parameter stays below `(` |
| `VerifyFirstParameterBelowTheOpeningParenthesisJoinsItWhenTheCommaStartsColumnZero` (was `VerifyHangingContinuationAlignsWithFirstParameterNotOpeningParenthesis`) | RH5107-003 | `Verify` | Fails: same |
| `VerifyParameterBehindACommaAloneOnItsLineIsAligned` (was `VerifyEmptyLineIsRemovedWhenCommaIsAloneOnItsLine`) | RH5107-003 | `Verify` | Fails: `int second` stays in column 4 |
| `VerifyCommentOnTheLineBehindTheCommaWithholdsTheFix` (×3 documentation modes; replaces `VerifyCommentOnTheLineBehindTheCommaKeepsTheFix` and `VerifyDocumentationCommentOnTheLineBehindTheCommaKeepsTheFix`, spec `T`/`V`) | RH5107-004 | `VerifyNoCodeFixIsOffered` | Fails: fix offered |
| `VerifySingleLineDocumentationCommentOnTheLineBehindTheCommaWithholdsTheFix` (×3 modes; was `…KeepsTheFix`) | RH5107-004 | `VerifyNoCodeFixIsOffered` | Fails: fix offered |
| `VerifyCommentOnTheLineBehindTheCommaWithholdsTheFixWithCarriageReturnLineFeeds` (new CRLF companion) | RH5107-004 | `VerifyNoCodeFixIsOffered` | Fails: fix offered |
| `VerifyDirectiveOnTheLineBehindTheCommaWithholdsTheFix` (was `…KeepsTheFix`) | RH5107-004 | `VerifyNoCodeFixIsOffered` | Fails: fix offered |
| `VerifyFixAllLaysOutOnlyTheParameterListWithoutAComment` (was `VerifyFixAllMovesOnlyTheCommaWithoutACommentBehindIt`): both commas of the commented list stay reported and as written; a second list is fully laid out | RH5107-004 | `Verify` + `MarkupMode.Allow` | Fails: first comma of the commented list moved |

### New tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixLaysOutTheParameterListOfTheFirstSpecificationExample` (LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Passes (output unchanged) |
| `FixLaysOutTheWholeParameterList` (A, B, D, E, F; LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Fails: old layout of A, B, D, E, F |
| `OneApplicationOfTheFixToEitherCommaCorrectsBothCommas` (LF, CRLF) | RH5107-003 | `VerifyCodeFixWithEndOfLine`, `TryApplyCodeFixAtAsync` on comma 0 and 1 | Fails: one application moves one comma |
| `OneApplicationOfTheFixToTheFirstMiddleOrLastCommaCorrectsEveryComma` (4 parameters, 3 reported commas; LF, CRLF) | RH5107-003; *Picking the last element*, FC-026 | `TryApplyCodeFixAtAsync` per comma | Fails: same |
| `FixKeepsTheCodeOfEachParameterAndMovesAParameterThatSpansLinesAsOnePiece` (M, N, O; LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Fails: `N` not joined; `2` of `O` stays |
| `FixJoinsAnAttributeListADefaultValueAndAMemberAccessInsideAParameter` (LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Fails: nothing joined |
| `FixJoinsALineBreakBehindAModifierInsideAParameter` (`ref⏎int a`; LF, CRLF) | RH5107-003; *Tokens that touch* (word–word) | `VerifyCodeFixWithEndOfLine` | Fails: not joined |
| `FixKeepsTheCodeOfAParameterWhoseLaterLineLandsInTheColumnOfTheListsLine` (K; LF, CRLF) | RH5107-003; FC-003 | `VerifyCodeFixWithEndOfLine` | Fails: `2` stays in column 10 |
| `FixLaysOutAParameterWhoseLaterLineWouldStartLeftOfTheListsLine` (L; LF, CRLF) | RH5107-003; FC-003 | `VerifyCodeFixWithEndOfLine` | Fails: `2` stays in column 9 |
| `FixMovesAParameterThatSpansLinesToTheRightAsOnePiece` (+4 columns; LF, CRLF) | RH5107-003 | `VerifyCodeFixWithEndOfLine` | Fails: `2` stays |
| `FixRemovesABlankLineInFrontOfTheCommaAndKeepsOneBehindIt` (LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Fails: blank line in front stays |
| `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` (method and lambda; LF, CRLF) | RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Passes |
| `FixLaysOutTheParameterListOfEveryKindOfDeclaration` (record, delegate, primary constructor, constructor with `: base`, operator; LF, CRLF) | RH5107-003; *Parents*, FC-027, FC-030 | `VerifyEachCodeFixWithEndOfLine` | Passes |
| `FixLaysOutTheParameterListOfALocalFunctionAndAnAnonymousMethod` (block stays on its line; LF, CRLF) | RH5107-003; FC-030 | `VerifyEachCodeFixWithEndOfLine` | Passes |
| `FixLaysOutTheCaseTypeListOfAUnion` (LF, CRLF) | RH5107-003 | `VerifyCodeFixWithEndOfLine` | Passes |
| `FixLeavesTheMemberBodyAsWritten` (`{ return  a+b; }`; LF, CRLF) | RH5107-003; FC-030 | `VerifyCodeFixWithEndOfLine` | Passes |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` (LF, CRLF) | SHARED-FIX-010; FC-043 | `VerifyCodeFixWithEndOfLine` | Passes |
| `VerifyCommentOrDirectiveElsewhereInTheListWithholdsTheFix` (W, X, Y, Z, O; LF, CRLF) | RH5107-004 | `VerifyNoCodeFixIsOffered` | Fails: offered |
| `VerifyCommentOrDirectiveInEachGapOfTheListWithholdsTheFix` (7 rows: `//` and `/* */` behind `(`, `//` and `#pragma` in front of `)` on their own line, `/* */` inside a parameter, `#if false` disabled text between parameters, `#pragma` in front of a `(` that starts a line) | RH5107-004; *Trivia in a gap*, FC-005, FC-019/020/021 | `VerifyNoCodeFixIsOffered` | Fails: offered (each row) |
| `VerifyDocumentationCommentBehindAnotherCommaWithholdsTheFix` (×3 modes) | RH5107-004; FC-040 | `VerifyNoCodeFixIsOffered` | Fails: offered |
| `FixIsOfferedForACommentBehindTheClosingParenthesisOrInFrontOfTheOpeningParenthesis` (spec M, N; LF, CRLF) | RH5107-004, RH5107-003 | `VerifyEachCodeFixWithEndOfLine` | Passes |
| `FixIsOfferedForACommentBehindAClosingParenthesisOnItsOwnLine` (LF, CRLF) | RH5107-004, RH5107-003 | `VerifyCodeFixWithEndOfLine` | Fails: `)` stays on its own line |
| `FixIsOfferedForACommentOnTheLineInFrontOfAnOpeningParenthesisThatStartsALine` (`void O // note⏎(…`, the FC-003 partner of withheld `O`; LF, CRLF) | RH5107-004, RH5107-003 | `VerifyCodeFixWithEndOfLine` | Passes |
| `FixIsWithheldForATabInFrontOfAMovingLineOfAParameterThatSpansLines` (later line; first line where the part starts it; LF, CRLF) | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | Fails: offered |
| `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` (the parameter starts the line; the comma starts it; LF, CRLF) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | "Parameter starts the line" rows fail (tab kept); "Comma starts the line" rows pass |
| `FixCountsATabInFrontOfTheLineOfTheOpeningParenthesisAsOneColumn` (LF, CRLF) | SHARED-FIX-007; *Tab width* | `VerifyCodeFixWithEndOfLine` | Fails: `int x, int a` not split |
| `NoFixIsOfferedInAFileWithASyntaxError` | SHARED-FIX-011 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | Fails: offered |
| `FixAllCorrectsAListWithThreeReportedCommasInOneIteration` (decision 11; LF, CRLF) | SHARED-FIX-002, RH5107-003; FC-008 | `Verify` with `NumberOfFixAllIterations = 1`, then `ApplyCodeFixAsync` once | Fails: Fix All passes, but one single fix moves only one comma |
| `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` (LF, CRLF) | SHARED-FIX-002, RH5107-003; FC-008 | `Verify` with `NumberOfFixAllIterations = 1`, then two single fixes | Fails: Fix All leaves `int y` four columns too far right |
| `RH5107…CodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters` (400 and 3200 parameters, every comma reported, one fix; LF, CRLF) | *Cost on the analyzer path*, FC-046 | own harness, modelled on `RH5109…CodeFixCostTests` | Fails: output (one fix moves one comma) |
| `RH5107…CodeFixCostTests.ApplyingFixAllGrowsLinearlyWithTheNumberOfParameters` (200 and 1600 parameters, every comma reported, Fix All in document scope; LF, CRLF) | *Cost on the analyzer path*, FC-046 | own harness, `FixAllContext` with a fixed diagnostic provider | Fails: the result is right, but the cost ratio per application is 75.1 (bound 20): processor time 1192 ms against 11188 ms, wall-clock 410 ms against 3927 ms |

The two cost tests use a fixed diagnostic provider, so the analyzer's own cost is not measured. The Fix All test takes the equivalence key from the action the provider registers.

Unchanged existing tests whose outputs the change keeps, re-checked on this head (all pass):
- `VerifyIssueIsDetectedAndFixed`, `VerifyOneColumnOffsetIsFixedCorrectly`, `VerifyBaseIndentationOffsetIsFixedCorrectly`, `VerifyCommaRightOfAlignedColumnIsPulledLeft`, `VerifyMultipleSpacesAfterCommaAreCollapsed`, `VerifyTabAfterCommaIsCollapsedWithCarriageReturnLineFeedPreserved`;
- `VerifyFixAllAlignsEveryContinuationInOneDocument`, the constructor, local function, and lambda tests, and `GetFixAllScenario`;
- every `VerifyNoCodeFixFor*` and `VerifySpecificationExample*` test of a comment behind the comma (P, Q, R, S, U);
- the SHARED-JOIN-001 tests;
- `RH5107…FormatterTests`, `RuleDocumentation*`, and `AnalyzerPackageMetadata*`.

`rg RH5107 tests/` finds no other test project that asserts an RH5107 fix output. `Reihitsu.Core.Test` mentions RH5107 only in a comment.

## Scenarios (bug fix)

_N/A_: this is the behavior-change lane.

## Not covered, and why

- **Pinned already (coverage-first):**
  - basic `M` with LF: `VerifyIssueIsDetectedAndFixed`;
  - two lists in one Fix All: `VerifyFixAllAlignsEveryContinuationInOneDocument`;
  - a comment behind the comma in every documentation mode and parent: the existing `VerifyNoCodeFixFor*` tests;
  - no diagnostic when trivia stands in front of the comma: the SHARED-JOIN-001 tests;
  - formatter output is RH5107-clean (FC-013): `RH5107CommaMustBeOnSameLineAsPreviousParameterFormatterTests`.
- **Nested parameter list in a default value** (skeptic candidate 12, SHARED-FIX-013 *Nested constructs*): the code does not compile (CS1736), and the verifier rejects compiler errors. It is a rare class.
- **Extension block with two parameters** (CS9285): does not compile.
- **FC-022, string literals in a default value:** no RH5107 requirement names raw, verbatim, or interpolated default values. Their lines follow FMT-PIPE-035, which the RH5109 tests pin for the same target and parts. The formatter is not changed by this run. I can give no call-site proof that the new RH5107 fix shares the path, because it does not exist yet. The auditor can check it.
- **FC-028:** the fix formats in the document. No `FormatNode` path is involved.
- **FC-009:** a reported comma always changes the list (RH5107-003, last paragraph). Every offered-fix test asserts a changed result.
- **FC-010/011/012, formatter stability:** the formatter is not changed. A second fix iteration has nothing to fix, because every `Verify` re-analyzes the fixed source and finds no diagnostic.
- **FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045:** no rename, identifier, member-kind, key/value, or type decision is involved.
- **FC-038 to FC-043, FC-040 aside:** no shape is declared unsupported (escalation 10 answered A). FC-040 is covered by the documentation-mode rows. FC-043 is covered by the SHARED-FIX-010 test.
- **Matrices that do not apply:** *Documentation-comment ownership*, *Converted type*, *Anchor token*, and *Ordering directive*. No declaration, first token, or attribute list moves (skeptic, *Breaking inputs*).
- **SHARED-FIX-013, a tab in front of a line that keeps its column** (a comment line in column 0, a directive line): every comment or directive in the list already withholds the fix (RH5107-004), so the input is withheld either way.
- **One-element boundary of *Picking the last element*:** a list of one parameter has no comma, so nothing is reported.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5107|FullyQualifiedName~RuleDocumentation|FullyQualifiedName~AnalyzerPackageMetadata"
scripts/test.sh --project architecture
```

Results on f82c82b:
- the third command: 142 run, 61 failed (the 59 analyzer-test failures above plus the 2 cost tests), 81 passed;
- architecture: 282 passed.

Each failure's message was read and matches the "Expected now" column. I saw no compile error, missing helper, or failure from unrelated layout.

## Follow-up candidates

_None._

One note for the lead, not a follow-up: the Fix All cost cell is quadratic in the code being replaced (ratio 75 at 200/1600 parameters, and 46 at 400/3200 in a first run that took 3.5 minutes). The new test still holds the matrix's "never quadratically" bound: matching the replaced code's growth would satisfy only the other half of the cell. While it fails, the test runs for about a minute; once it passes, it is quick.

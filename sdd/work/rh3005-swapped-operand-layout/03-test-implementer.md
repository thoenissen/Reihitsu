Role: test implementer
Commit: d49a652
Verdict: reproduced

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md` (answers OQ1 and OQ2 = A), `01-skeptic.md`, `02-spec-author.md`, and `sdd/specs/analyzer/RH3005.md` (RH3005-009), with SHARED-FIX-006/007/011/013 and FMT-PIPE-035.

All tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests.cs`, appended at the end of the `Tests` region. One private helper was added in the `Methods` region: `VerifyCodeFixLaysOutAsFormatter(source, fixedSource, endOfLine)`. It first asserts that `Format` (whole-document formatter) changes nothing in the expected fixed source under that line ending, then runs `VerifyCodeFixWithEndOfLine`. So every expected value marked "fmt" below is checked against the formatter independently of the code fix (FC-035), and the check passes on every such test today: each test fails only in the code-fix comparison.

Every test with an `endOfLine` parameter runs under LF and CRLF (`DataRow`). `VerifyCodeFixWithEndOfLine` also re-analyzes the result (one-pass convergence, FC-007) and compares the raw fix result byte for byte, line endings included.

## Tests

Helper key: fmt = `VerifyCodeFixLaysOutAsFormatter`; plain = `VerifyCodeFixWithEndOfLine`; tab = `VerifyCodeFixWithEndOfLine` over `ExpandWhitespaceMarkers` (`→` is a tab); fixall = `VerifyFixAllInOneIterationWithEndOfLine` (each single fix in document order plus one Fix All iteration), with `AssertFormattingChangesNothing` first where marked fmt; nofix = `VerifyNoCodeFixIsOffered`; syntax = `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded`. Cell names are the skeptic's.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixOfARightOperandWithAlignedArgumentsMovesItsLaterLineWithIt (A01, the reproduction) | RH3005-009, SHARED-FIX-007 | fmt | fails: `_a) > 1;` in column 25, expected 21 |
| FixAllOfTheOperandLayoutExampleKeepsEachOperandsCodeAndMovesItsLaterLines (spec example b1-b4) | RH3005-009 | fixall | fails: b3 `_a` 25 vs 21, b4 `+ Two` 18 vs 22 |
| FixKeepsTheSpacingInsideARightOperandOnOneLine (F01) | RH3005-009 | plain | passes (today's output pinned) |
| FixKeepsALambdaBlockBodyOnOneLineInsideARightOperand (F02) | RH3005-009 | plain | passes (today's output pinned) |
| FixJoinsTheLineBreakBehindTheOpeningParenthesisInsideARightOperand (F03, OQ2) | RH3005-009 | fmt | fails: today keeps `Get(` / `x,` / `_a)` at old columns |
| FixMovesALeftOperandThatSpansLinesToTheRightWithItsLaterLine (B01) | RH3005-009 | fmt | fails: `+ Two` 18 vs 22 |
| FixMovesTheLaterLinesOfBothOperandsThatSpanLines (D01) | RH3005-009 | fmt | fails: `_a` 30 vs 20, `+ Two` 17 vs 27 |
| FixMovesTheLaterLineOfAMethodChainInTheRightOperand (A03) | RH3005-009 | fmt | fails: `.Count()` 25 vs 21 |
| FixMovesTheBlockBodyOfALambdaInTheRightOperand (A04) | RH3005-009 | fmt | fails: block 24 vs 20 |
| FixMovesTheInitializerOfAnArrayCreationInTheRightOperand (A05) | RH3005-009 | fmt | fails: braces 20 vs 16 |
| FixMovesTheContinuationOfABinaryRightOperand (A06) | RH3005-009 | fmt | fails: `+ y` 20 vs 16 |
| FixMovesTheBranchesOfAParenthesizedConditionalInTheRightOperand (A07) | RH3005-009 | fmt | fails: `?`/`:` 25 vs 21 |
| FixMovesTheArmsOfASwitchExpressionInTheRightOperand (A08) | RH3005-009 | fmt | fails: braces 20 vs 16 |
| FixKeepsTheColumnOfAVerbatimStringLineAndMovesTheNextArgumentInTheRightOperand (A09) | RH3005-009 / FC-022 | fmt | fails: `_a` 25 vs 21; the verbatim text line `  second",` is expected unchanged |
| FixMovesEveryLineOfARawStringInTheRightOperandWithItsOpeningQuotes (A10) | RH3005-009 / FC-022 | fmt | fails: content and closing quotes 24 vs 20 |
| FixKeepsTheColumnOfAVerbatimInterpolatedStringLineAndMovesTheNextArgumentInTheRightOperand (A11) | RH3005-009 / FC-022 | fmt | fails: `_a` 25 vs 21; text line `b",` expected unchanged |
| FixMovesEveryLineOfAnInterpolatedRawStringWithAHoleThatSpansLinesInTheRightOperand (J01) | RH3005-009 / FC-022 | fmt | fails: content, hole, closing lines 4 columns right |
| FixMovesTheElementsOfACollectionExpressionInTheRightOperand (A12) | RH3005-009 | fmt | fails: elements and `]` 4 columns right |
| FixMovesTheInitializerOfAnObjectCreationInTheRightOperand (A13) | RH3005-009 | fmt | fails: initializer 4 columns right |
| FixMovesEveryLineOfARawStringLeftOperandWithItsOpeningQuotes (B02) | RH3005-009 / FC-022 | fmt | fails: content and closing quotes 16 vs 21 |
| FixKeepsTheColumnOfAVerbatimStringLineOfTheLeftOperand (B03) | RH3005-009 / FC-022 | fmt | passes (text line keeps its column) |
| FixRemovesALineBreakBehindTheOperatorAndMovesTheRightOperandsLaterLine (C01) | RH3005-009 | fmt | passes (operand's first token lands in its old column, shift 0; pins the join) |
| FixRemovesALineBreakInFrontOfTheOperatorAndMovesTheRightOperandsLaterLine (C02) | RH3005-009 | fmt | fails: `_a` 23 vs 21 |
| FixWritesOperandsOnOneLineSeparatedByALineBreakInFrontOfTheOperatorOnOneLine (C03) | RH3005-009 | fmt | passes (pins the join) |
| FixOfAComparisonBehindALogicalOperatorOnALaterLineMovesTheRightOperandsLaterLine (C04) | RH3005-009 | fmt | fails: `_a` 23 vs 19 |
| FixOfAComparisonInAReturnStatementMovesTheRightOperandsLaterLine (E01) | RH3005-009 | fmt | fails: `_a` 25 vs 19 |
| FixMovesTheLaterLineOfARightOperandWrittenLeftOfTheComparisonToTheRight (G01, shift right) | RH3005-009 | fmt | fails: `_a` 16 vs 21 |
| FixAllMovesTheLaterLinesOfRightOperandsBehindOperatorsOfDifferentLengths (I01, `<` and `==`) | RH3005-009, SHARED-FIX-002 | fixall + fmt | fails: `_a` 25/26 vs 21/21 |
| FixAllSwapsAComparisonThatSpansLinesNestedInTheRightOperandOfAnother (D02) | RH3005-009, SHARED-FIX-002, SHARED-FIX-013 | fixall + fmt | fails: both `_a` lines at old columns |
| FixLaysOutTheRightOperandFromItsFirstTokenBehindATabInFrontOfTheStatement (H01) | SHARED-FIX-007 | tab | fails: `_a` 22 vs 18 (tab counted as one column) |
| FixIsWithheldForATabInFrontOfALaterLineOfAnOperand (H02) | SHARED-FIX-013 | nofix | fails: a fix is offered |
| FixKeepsATabBetweenTwoTokensOfAnOperandThatSpansLines (other side of H02) | SHARED-FIX-013 | tab | fails: `_a` 25 vs 21; the tab between `x,` and `_a` is expected kept |
| CommentInsideAnOperandThatSpansLinesWithholdsTheCodeFix | RH3005-006 / FC-019, FC-021 | nofix | passes |
| DirectiveInsideAnOperandThatSpansLinesWithholdsTheCodeFix | RH3005-006 / FC-005, FC-020 | nofix | passes |
| FixOfAComparisonOnOneLineIsNotOfferedInAFileWithASyntaxError | SHARED-FIX-011 | syntax | fails: fix offered in a file with a syntax error (lead decision 3) |
| FixOfAComparisonWhoseOperandSpansLinesIsNotOfferedInAFileWithASyntaxError | SHARED-FIX-011 | syntax | fails: as above |
| FixKeepsTheSpacingOfTheCodeInFrontOfAComparisonWhoseOperandSpansLines (`var  b7`) | RH3005-009, SHARED-FIX-006 / FC-030 | plain | fails: `_a` 26 vs 22; `var  b7` expected unchanged |
| FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartLeftOfTheStatement | RH3005-009 (FMT-PIPE-035, *A part that cannot keep its lines*) | fmt | fails: block at 16, expected formatter's 20 |
| FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheStatement (boundary of the row above) | RH3005-009 | plain | fails: block at 18, expected 8 (shift −10, lands exactly on the statement's indentation, code kept) |

Run on d49a652: `Failed: 61, Passed: 66, Total: 127` for the RH3005 filter. The 54 pre-existing rows pass; the 12 new passing rows are F01, F02, B03, C01, C03 (each LF and CRLF) and the two withholding tests. Every failing row was read: each fails on the column difference stated above (or on "Expected collection to be empty" for H02 and the two syntax-error tests), never on a compile error or an unexpected diagnostic. `scripts/test.sh --project architecture`: 295 passed; the RH3005-009 coverage failure the spec author reported is gone.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| A01 `var b7 = 1 < Get(x,⏎_a);`, `_a` under `x` | LF | single code fix | reproduced | `_a) > 1;` in column 25 vs 21 |
| A01 | CRLF | single code fix | reproduced | same |
| I01, two such comparisons (`<`, `==`) | LF, CRLF | each single fix in order, and Fix All | reproduced | `_a` 25 and 26 vs 21 and 21 |
| B01 left operand that spans lines (sibling shape) | LF, CRLF | single code fix | reproduced | `+ Two` 18 vs 22 |
| D02 nested comparison (one level deeper) | LF, CRLF | each single fix in order, and Fix All | reproduced | both later lines at old columns |
| Counterpart surface: formatter | LF, CRLF | `Format` on the expected output | holds | the formatter changes nothing in every "fmt" expected output, so the expected values are the formatter's layout; the formatter has no RH3005 rewrite of its own |

## Not covered, and why

- **A02** (arguments not aligned, then the shift): the operand keeping non-canonical multi-line code while moving is pinned by the boundary test `FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheStatement`, and the join of non-canonical arguments by F03. No separate test.
- **Comment or directive in the operator gap, and trivia in front of or behind the comparison** (*Both sides of a removed token*, *Trivia in a gap*): pinned by `VerifyCommentInsideTheComparisonWithholdsTheCodeFix`, `CommentBeforeTheOperatorIsReportedWithoutACodeFix`, `CommentInFrontOfTheComparisonStaysInFront`, and the four `FixOf…KeepsTheLineBreak…` SHARED-FIX-006 tests (LF and CRLF). The new tests add a comment and a directive inside a multi-line operand.
- **Parents of the handled node**: the comparison's first token keeps its column, so the parent is no axis of the layout. Covered: equals-value clause (A01), `return` (E01), `&&` continuation in an `if` (C04), argument (D02). Not added: lambda body, interpolation, attribute argument.
- **Tokens that touch once elastic trivia is removed**: pinned by the existing swap tests (`return count > 0` and the others). The skeptic records that thoenissen/Reihitsu#2254 owns the elastic marker on the operator token.
- **Tab width matrix**: H01 (tab in front of the target), H02 (withheld), and the tab between tokens are covered. The cells with a tab inside a moving line are withheld by SHARED-FIX-013, so no column is computed for them.
- **FC-006** user-defined operators, `dynamic`, grouping, and generic-name readings: pinned by the RH3005-005/007/008 tests. The change does not touch these guards.
- **FC-046** cost: no new walk exists yet. The implementer's change is one formatter call per fix, so a cost test would have no input that shows growth. The auditor should check the final code.
- **Not reachable here**: FC-018 and FC-036 (no rename); FC-023 to FC-025 and FC-045 (no declaration or type reading); FC-038 to FC-043 (no shape declared unsupported); *Picking the last element*, *Documentation-comment ownership*, and the *ordering* matrices (none apply).
- **FC-009** (a fix that changes nothing): every offered swap changes the operator and the order of the operands.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsAnalyzerTests.FixOfARightOperandWithAlignedArgumentsMovesItsLaterLineWithIt"
scripts/test.sh --project architecture
```

## Follow-up candidates

- For the spec checker, not a code finding: the `Uses` header of `sdd/specs/analyzer/RH3005.md` does not list SHARED-FIX-011 or SHARED-FIX-006, although tests of this run tag them. Whether `Uses` must name them is for the spec author or checker to decide.
- The SHARED-FIX-007 class in RH3105, RH3001, and RH3002 is already recorded in `00-lead.md`.

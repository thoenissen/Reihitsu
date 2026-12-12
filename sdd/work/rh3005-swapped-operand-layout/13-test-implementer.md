Role: test implementer
Commit: de02b8f
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md` (decision 14), `07-test-implementer.md`, `11-auditor.md` (finding #1, fixtures under `/tmp/aud3005/`), `12-spec-author.md` (*Examples for the tests*), and `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-010, RH3005-011).

## Files

| File | Change | Lines |
|---|---|---|
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsMultiLineOperandsTests.cs` | New class for RH3005-011 (`BatchCodeFixTestsBase`, same `GetFixAllScenario` as its siblings) | 656 |
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsOperandLayoutTests.cs` | One test removed (now RH3005-011), four RH3005-009 tests added | 2086 |
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsUnkeptOperandTests.cs` | Four left-operand tests removed or moved, two re-seeded left-operand boundary tests added | 815 |

Every type stays under the RH2111 limit; `scripts/build.sh` reports no warning. `scripts/format.sh` changed nothing.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| MultiLineOperands.`SpecExampleTwoOperandsThatSpanLinesAreReportedWithoutACodeFix` (spec b1, b2) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails (fix offered) |
| MultiLineOperands.`SpecExampleALineBreakBetweenTheLeftOperandAndTheOperatorKeepsTheFixOffered` (spec b3) | RH3005-011 | `AssertFormattingChangesNothing` + `VerifyCodeFixWithEndOfLine` | passes |
| MultiLineOperands.`FixIsWithheldWhenTheRightOperandEndsOnALineAJoinInsideItMoves` (auditor g1) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandWithACastJoinStandsInFrontOfARightOperandThatSpansLines` (auditor f4) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandWithAPrefixOperatorJoinStandsInFrontOfARightOperandThatSpansLines` (auditor f6) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandWithALineBreakBehindItsOpeningParenthesisStandsInFrontOfARightOperandThatSpansLines` (auditor f2) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandThatSpansLinesStandsInFrontOfAChainWithALineBreakBehindItsConditionalAccess` (auditor f3) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenTheRightOperandSpansLinesOnlyInsideAVerbatimString` (line break inside the right operand's token) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenTheRightOperandSpansLinesAsWrittenThoughAJoinWouldPutItOnOneLine` (`Get(⏎x, _a)`; decided on the code as written) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandThatSpansLinesStandsInFrontOfALambdaBlockBodyThatSpansLines` (converted from Unkept `FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindTheKeptRightOperandToTheColumnOfTheStatement`, input unchanged) | RH3005-011 | `VerifyNoCodeFixIsOffered` | fails |
| MultiLineOperands.`FixIsWithheldWhenALeftOperandWhoseLaterLineWouldStartLeftOfColumnZeroStandsInFrontOfALambdaBlockBodyThatSpansLines` (moved from Unkept `…WouldStartLeftOfColumnZero`, input unchanged) | RH3005-011 | `VerifyNoCodeFixIsOffered` | passes (RH3005-010 already withholds it) |
| MultiLineOperands.`FixIsOfferedWhenALineBreakStandsBetweenTheOperatorAndARightOperandOnOneLine` (line break in front of the right operand's first token) | RH3005-011 | `AssertFormattingChangesNothing` + `VerifyCodeFixWithEndOfLine` | passes |
| MultiLineOperands.`FixIsOfferedWhenALineBreakStandsBehindTheLastTokenOfARightOperandOnOneLine` (`… < Get(x, _a)⏎&& x > 0`) | RH3005-011 | `VerifyCodeFixWithEndOfLine` | passes |
| MultiLineOperands.`FixAllLeavesAComparisonWithTwoOperandsThatSpanLinesAndFixesTheOther` (spec b1 next to b3; withheld diagnostic kept in the fixed state with `MarkupMode.Allow`, one Fix All iteration) | RH3005-011 | `Verify` with `FixedState`/`BatchFixedState` markup | fails (Fix All also swaps b1) |
| Layout.`SpecExampleAnOperandTheFormatterDoesNotLetKeepItsCodeIsLaidOutAsFormattingLaysItOut` (new RH3005-009 example) | RH3005-009 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| Layout.`FixLaysOutARightOperandAsFormattingWhereAJoinMovesALaterLineLeftOfTheStatement` (example b1 alone; auditor f1) | RH3005-009 | `VerifyCodeFixLaysOutAsFormatter` | passes |
| Layout.`FixLaysOutARightOperandAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved` (example b2 alone; case 3) | RH3005-009 | `VerifyCodeFixLaysOutAsFormatter` | passes |
| Layout.`FixLaysOutALeftOperandAsFormattingWhereACastJoinMovesItsLaterLineAndKeepsTheRightOperand` (example b3 alone; auditor f8) | RH3005-009 | `VerifyCodeFixWithEndOfLine` (exact; the right operand keeps `Get(x,  _a)`, so the result is not formatter-clean) | passes |
| Unkept.`FixIsWithheldWhenALaterLineOfTheLeftOperandBehindARightOperandOnOneLineWouldStartOneColumnLeftOfTheStatement` (re-seed: `+ Two` in column 3 → 7) | RH3005-010 | `VerifyNoCodeFixIsOffered` | passes |
| Unkept.`FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindARightOperandOnOneLineToTheColumnOfTheStatement` (re-seed: `+ Two` in column 4 → 8) | RH3005-009, RH3005-010 | `VerifyCodeFixWithEndOfLine` | passes |

Every test runs under LF and CRLF.

**Failing on the current head (de02b8f):** 20 runs, 10 tests × 2 line endings, all in `RH3005UseReadableConditionsMultiLineOperandsTests`. The reason is the same for all of them: RH3005-011 is not built yet, so a fix is offered where both operands span lines. Nine `VerifyNoCodeFixIsOffered` tests fail with `No code fix may be offered for the diagnostic at [..]`. The Fix All test fails because Fix All also swaps `b1`; the diff shows only that statement. Every other RH3005 test passes (179 runs). `scripts/test.sh --project architecture` passes (295), so RH3005-011 now has a tagged test.

## Changed existing tests

- Layout `FixMovesTheLaterLinesOfBothOperandsThatSpanLines` was **removed**. Under RH3005-011 its input is withheld, and with the operator marked it is the same input as `b1` of the RH3005-011 spec example (same declarations and columns). A converted copy would assert the same thing again, so `SpecExampleTwoOperandsThatSpanLinesAreReportedWithoutACodeFix` now covers it (coverage-first).
- Unkept `FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindTheKeptRightOperandToTheColumnOfTheStatement` was **converted** to a no-fix test, moved to the new class, and tagged RH3005-011.
- Unkept `…WouldStartLeftOfColumnZero` was **moved** and retagged RH3005-011. It is the one cell where RH3005-010 and RH3005-011 both withhold, and its later line could not be written at all.
- Unkept `…WouldStartInColumnZero` and `…WouldStartOneColumnLeftOfTheStatement` were **removed**. RH3005-011 withholds them whatever the column, so they no longer isolate RH3005-010. Their role passes to the two re-seeded tests, which use a right operand on one line, as 12 prescribes.
- Sweep for other existing tests with both operands spanning lines. I ran `rg` for RH3005 markup whose left operand is not a single token, across all three RH3005 test classes; these are the only RH3005 test files (`rg -l RH3005 tests`). It found only the five tests above. The other multi-line left operands (`FixMovesALeftOperandThatSpansLinesToTheRightWithItsLaterLine`, the raw and verbatim left operands, the spec example's `b4`) all have a right operand on one line. `FixAllSwapsAComparisonThatSpansLinesNestedInTheRightOperandOfAnother` has `true` as its left operand.

## Scenarios (bug fix)

Not applicable in this round: the reproduction stands from 03.

## Not covered, and why

- Auditor's f7 (both operands canonical, with a cast join on the left): the same over-refusal that spec example `b1` pins (both written as formatting lays them out). It reaches the same node check, which compares the first token's line with the last token's line, so it adds no condition.
- A left operand that spans lines only inside a token, next to a multi-line right operand: covered by spec example `b2` (verbatim). A right operand that spans lines only inside a token: covered by `…OnlyInsideAVerbatimString`. Raw strings take the same token-span check, so I wrote no separate raw cell.
- RH3005-010's left side at column 0 and left of column 0, with a right operand on one line: these cannot occur. The left operand behind a right operand on one line always moves right, so a later line moves right too (12). The boundary is tested at the indentation, on both sides.
- FC-008 (Fix All): covered by the mixed Fix All test and the spec example Fix All test. FC-003: every condition of RH3005-011 has both sides covered. The two sides of "spans lines" are a line break between tokens (withheld) against one in front of the first token or behind the last token (offered); the other is one operand against both. FC-004/FC-005: comments and directives inside the comparison are withheld by RH3005-006, already tested. The other failure classes are as dismissed in 07 and 11; this round changes only a node-level withholding condition.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsMultiLineOperandsTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

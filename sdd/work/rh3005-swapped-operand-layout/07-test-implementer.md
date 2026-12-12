Role: test implementer
Commit: 22748a2
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md` (decisions 9 to 12), `03-` and `05-test-implementer.md`, `06-spec-author.md` with its addendum, and `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-010), with FMT-PIPE-035.

## Ask 1: the RH2111 split

`RH3005UseReadableConditionsAnalyzerTests` is split into three classes, each a `BatchCodeFixTestsBase` with the same `GetFixAllScenario`:

| File | Holds | Lines |
|---|---|---|
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests.cs` | the tests from before this run (unchanged) | 1681 |
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsOperandLayoutTests.cs` | the RH3005-009 layout tests of 03 and 05 that keep their assertions, with the helper `VerifyCodeFixLaysOutAsFormatter` | 1892 |
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsUnkeptOperandTests.cs` | RH3005-010: the converted tests and the new ones | 921 |

The moved layout tests are byte-identical to the old text (`diff` of the old line ranges against the new file: identical). The main file only lost lines (`git diff`: 2283 deletions, no insertions). The build no longer reports RH2111.

## Ask 2: RH3005-010

**Sweep.** I checked every RH3005 test with an operand that spans lines for a moving later line left of the indentation of the line its comparison starts on. I computed the operand's first-token shift and the landing column of each moving later line. Only the eight tests that 06's addendum lists reach it. None of the other tests does:
- G01 shifts right.
- D02, E01, C01, C02, and I01 land at 16 or further right.
- C04 lands at 19, against an indentation of 12.
- The verbatim lines of A09, A11, and B03 keep their column.
- H02 is already withheld.

`FixMovesALineInANonRawInterpolationHoleNestedInARawStringOfTheRightOperandWithTheRawString` stays offered and unchanged, in the layout class.

**Converted.** The old `FixLaysOut…AsFormattingDoes…` tests were renamed to `FixIsWithheldWhen…`. Their input is unchanged, and they now assert no fix with `VerifyNoCodeFixIsOffered(ConvertEndOfLine(…))` under LF and CRLF. Their tag changed from RH3005-009 to RH3005-010.

`FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheStatement` is unchanged except that it gains the RH3005-010 tag. It is the boundary on the offered side (spec `b4` shape).

## Tests
Helper key:
- nofix = `VerifyNoCodeFixIsOffered` over the source converted to the line ending.
- plain = `VerifyCodeFixWithEndOfLine`.
- fixall = `VerifyFixAllInOneIterationWithEndOfLine`.

Every test runs under LF and CRLF. "Fails" means the fix is offered: `Expected collection to be empty`, actual count 1. All tests below are in `RH3005UseReadableConditionsUnkeptOperandTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleOperandsThatCannotKeepTheirLinesAreReportedWithoutACodeFix (b1, b2, b3) | RH3005-010 | nofix | fails |
| SpecExampleOperandsThatKeepTheirLinesAtOrRightOfTheIndentationAreFixed (b4, b5) | RH3005-010 | fixall | passes |
| FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfColumnZero (converted, lands at −1) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartInColumnZero (converted, 0) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfTheStatement (converted, 6) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartOneColumnLeftOfTheStatement (new, 7: boundary, withheld side) | RH3005-010 | nofix | fails |
| FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheStatement (existing, 8: boundary, offered side) | RH3005-009, RH3005-010 | plain | passes |
| FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartLeftOfColumnZero (converted) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartInColumnZero (converted) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperandWouldStartOneColumnLeftOfTheStatement (new, `+ Two` lands at 7) | RH3005-010 | nofix | fails |
| FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindTheKeptRightOperandToTheColumnOfTheStatement (new, kept left operand: `+ Two` lands at 8) | RH3005-009, RH3005-010 | plain | passes |
| FixIsWithheldWhenAWhitespaceOnlyRawStringLineOfTheRightOperandWouldStartLeftOfColumnZero (converted, −2) | RH3005-010 | nofix | fails |
| FixIsWithheldWhenAWhitespaceOnlyRawStringLineOfTheRightOperandWouldStartLeftOfTheStatement (converted, 6) | RH3005-010 | nofix | fails |
| FixKeepsTheCodeOfARightOperandWhoseWhitespaceOnlyRawStringLineMovesToTheColumnOfTheStatement (new, 12 spaces become 8) | RH3005-009, RH3005-010 | plain | passes |
| FixKeepsTheCodeOfARightOperandWithAnEmptyRawStringLine (new: an empty content line does not count) | RH3005-010 | plain | passes |
| FixKeepsTheCodeOfARightOperandWithABlankLine (new: a blank line does not count) | RH3005-010 | plain | passes |
| FixKeepsTheCodeOfARightOperandWithAWhitespaceOnlyLineAndWritesTheLineEmpty (new: a 2-space trivia line is a blank line, written empty per FMT-PIPE-035) | RH3005-010 | plain | passes |
| FixIsWithheldWhenALaterLineOfTheRightOperandWouldStartLeftOfTheContinuationLineTheComparisonStartsOn (new: `&&` line indented 12, block lands at 11) | RH3005-010 | nofix | fails |
| FixKeepsTheCodeOfARightOperandWhoseLaterLineMovesToTheColumnOfTheContinuationLineTheComparisonStartsOn (new: lands at 12) | RH3005-009, RH3005-010 | plain | passes |

Run on this head, with the filter `RH3005` over all three classes: `Failed: 22, Passed: 145, Total: 167`. The 22 failures are the 11 nofix tests above, each under LF and CRLF. Each one fails only because the fix is offered. None fails on a compile error or a diagnostic mismatch.

The old failures of 05 are gone because those tests are now no-fix tests: the left operand placed in column 26, and the emptied whitespace line. The other-mode expected outputs of 05 are deleted with them. Architecture tests: 295 passed, so the coverage test now finds RH3005-010.

## Scenarios (bug fix)
_N/A — follow-up coverage pass. There is no new reproduction._

## Not covered, and why
- **Kept lines left of the indentation:** the verbatim text line of spec `b5` is covered by the Fix All spec test. A09, A11, and B03 pin the same class in the layout class. A comment line in column 0, disabled text, and a directive line inside a multi-line operand are already withheld by RH3005-006 (`CommentInsideAnOperandThatSpansLinesWithholdsTheCodeFix`, `DirectiveInsideAnOperandThatSpansLinesWithholdsTheCodeFix`), so no offered cell of them exists.
- **A comment as the first thing on the comparison's line** ("the column of the first token or comment on that line"): this has no test. It needs a block comment that starts the comparison's line, left of its first token, such as `/* c */ var b = …`. That is a rare shape, and I did not check it against the code. The lead decides whether to add a test for it.
- **A later line that hangs from a joined token:** RH3005-010 measures it by the first-token shift. F03 (layout class) covers the join, and its later line lands far right of the indentation. No fixture puts such a line at the boundary, because the join moves the anchor right of the first token's column.
- **Fix All with one withheld and one offered diagnostic:** both spec tests hold several diagnostics of one kind. Withholding is decided for each diagnostic in `RegisterCodeFixesAsync`, and Fix All only applies the registered single fixes in document order (`DocumentOrderFixAllProvider`, pinned by I01 and D02).
- **A tab in front of a moving line:** withheld by SHARED-FIX-013 before any column is compared (H02).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsUnkeptOperandTests"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._

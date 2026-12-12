Role: test implementer
Commit: 1542846
Verdict: tests written

Repair round 2, on both findings of `11-auditor.md`. The prompt carried no intended fix, no suspected cause, and no hoped-for verdict. It named the auditor's suggested changes as suggestions. I re-derived each one against RH5011-005, SHARED-STMT-007, and SHARED-FIX-002. Production code is unchanged.

## Tests

### Finding 1: new test

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5011 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` (LF, CRLF) | RH5011-005, SHARED-FIX-002, SHARED-STMT-007; FC-008, FC-033 | `VerifyFixAllInOneIterationWithEndOfLine` | pass |

The expected value comes from the spec. The input `while (true) { break; while (true) { break; a++; } }` is in a method body, with the outer `while` in column 8:

- **First fix.** The inner `while` is a statement of the outer block. That block opens on the line of the outer `{`, in column 8, so the inner `while` moves to column 12, behind a blank line.
- **Second fix.** `a++;` belongs to the inner block. That block now opens on the line the first fix created, in column 12, so `a++;` moves to column 16.

The helper also applies the single fixes one after another to the raw text and compares the result. That pins SHARED-FIX-002 in document order.

I watched it fail for the right reason in a scratch worktree (since removed). There, the provider was reverted to `WellKnownFixAllProviders.BatchFixer`. Both DataRows failed only on `a++;`, at 12 instead of 16, in the "Fix all in document" context. The other 75 RH5011 tests passed. With HEAD's `DocumentOrderFixAllProvider`, the test passes.

### Finding 2: reworded summaries, renames, and tags

Each summary now states the invariant the test pins: one level below the line on which the list opens (SHARED-STMT-007), and for Fix All, the result of the single fixes in document order. I recounted every value from the fixture, and none of the asserted outputs changed. The method names that described the deleted mechanism ("Anchors", "Compensates", "TakesColumnOf…") are renamed. Every test now also carries `[Requirement("SHARED-STMT-007")]`. Round 1 tagged the tests it rewrote the same way.

| Test (old name → new name) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5103 `SwitchSectionChainInsideObjectInitializerFixAllKeepsLabelRelativeIndentation` (name kept) | RH5103-003, SHARED-STMT-007 | `Verify` | pass |
| RH5103 `VerifySplitStatementKeepsSiblingColumnWhenPrecedingLineStartsWithComment` (name kept) | RH5103-003, SHARED-STMT-007 | `Verify` | pass |
| RH5103 `FixAllKeepsSiblingColumnWhenPrecedingLineStartsWithComment` (name kept) | RH5103-003, SHARED-STMT-007 | `Verify` | pass |
| RH5103 `VerifySplitStatementCompensatesWhenLineStartsWithAnotherSectionsLabel` → `VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAnotherSectionsLabel` | RH5103-003, SHARED-STMT-007 | `Verify` | pass |
| RH5103 `VerifySplitStatementCompensatesWhenCommentPrecedesTheLabelOnItsLine` → `VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAComment` | RH5103-003, SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenPrecedingStatementSharesSwitchLabelLine` → `VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementSharesIt` | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithEarlierSibling` (name kept) | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithComment` (name kept) | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenLineStartsWithAnotherSectionsLabel` → `VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAnotherSectionsLabel` | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenCommentPrecedesTheLabelOnItsLine` → `VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAComment` | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyDiagnosticCompensatesTabIndentedLabelLineByAppendingFourSpaces` → `VerifyMovedStatementKeepsTabsOfLabelLineAndAddsFourSpaces` | SHARED-STMT-007 | `Verify` | pass |
| RH5029 `VerifyFixAllCompensatesBothDiagnosticsOnSharedLabelLineWithoutDoubleCompensation` → `VerifyFixAllMovesBothStatementsOnSharedLabelLineOneLevelBelowThatLine` | SHARED-STMT-007 | `Verify` | pass |
| RH5008 `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenPrecedingStatementSharesSwitchLabelLine` → `VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementSharesIt` | SHARED-STMT-007 | `Verify` | pass |
| RH3208 `VerifyStatementBehindCommentOnLabelContinuationLineTakesColumnOfLineStartingStatement` → `…TakesColumnBelowLabelLine` | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | pass |
| RH3208 `VerifyStatementBehindCommentTakesColumnOfLocalFunctionStartingItsLineInsideObjectInitializer` → `VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionStartsItsLineInsideObjectInitializer` | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | pass |
| RH3208 `VerifyStatementBehindCommentTakesColumnOfEarlierStatementStartingItsLineInsideObjectInitializer` → `VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionSharesEarlierStatementsLineInsideObjectInitializer` | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | pass |

The tests and summaries in this table are in these files:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests.cs`
- `…/RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzerTests.cs`
- `…/RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzerTests.cs`
- `…/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests.cs`

The new test is in `…/RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzerTests.cs`.

After these edits, `rg -i "anchor|compensat|unmodified document"` over the RH5008, RH5029, RH5103, and RH3208 test files finds nothing. The only other hits are in unrelated rules (RH5105, RH5110, RH5111, RH5112, RH5201), which describe their own anchors. The renamed identifiers have no reference outside these files, apart from build output and `sdd/work`.

The Fix All tests among the reworded ones do not carry SHARED-FIX-002. They touch it only incidentally. Each provider's dedicated `FixAllFollowsOpeningLine…` test carries it.

## Scenarios (bug fix)

_Not applicable: this is a behavior-change repair round._

## Not covered, and why

- **The fallback side of RH5011's predicate** (a `case`/`default` label behind `break`): no spec states that output. It is decision 11 and the follow-up candidate in `00-lead.md`, so this round adds no test for it.
- **A second RH5011 Fix All shape inside a switch section**: no new test. It goes through the same `GetMovedStatementIndentation` call and the same provider as the block shape. The new test already fails under a batch fixer, so it guards the provider switch.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH5011|FullyQualifiedName~Formatting.RH5103|FullyQualifiedName~Formatting.RH5029|FullyQualifiedName~Formatting.RH5008|FullyQualifiedName~Formatting.RH3208"
scripts/test.sh --project architecture
```

Results:
- The first command passed 305 of 305.
- The architecture run passed 295 of 295.
- `scripts/format.sh` changed none of the five files.

## Follow-up candidates

_None._

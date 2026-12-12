Role: test implementer
Commit: ed191f1
Verdict: tests written

The prompt carried no intended fix or hoped-for verdict. Expected values come from the SHARED-STMT-007, RH5103-003, RH5011-005 and SHARED-AFTERBRACE-002 examples, the change doc items, and SHARED-FIX-002, and were counted by hand from the fixtures.

To find the existing tests whose output the change alters, I used a throwaway worktree off ed191f1 (since deleted). It held a naive SHARED-STMT-007 patch of the three fixes, used only to list affected tests: 36 analyzer tests failed there, across the whole analyzer project (15,750 tests), and no other. No value was taken from that patch.

After writing the tests, the same patch was run against them once as a cross-check. One hand count was wrong and I recounted it from the fixture: `VerifyMovedStatementFollowsMisindentedLabelLineOutsideObjectInitializer`, label at column 26, so the moved statement goes to 30. The two Fix All tests are the only other disagreements. They are deliberate (see *Finding for the lead*).

## Finding for the lead — Fix All when an earlier fix moves the opening line

The skeptic said Fix All "reads the original line (column 6) and gives 10" (`03-skeptic.md`, *Derived, not run (FC-008)*). SHARED-FIX-002 says otherwise: the Fix All result MUST equal the single fixes applied one after another in document order.

In the case below, that order gives the inner statement column 12. The first fix moves the outer `if` (and its `{`) to column 8, and the second fix reads that line. The two `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` tests (RH5002, RH5103) assert 12 through `VerifyFixAllInOneIterationWithEndOfLine`.

The statement fixes and RH5103 use `WellKnownFixAllProviders.BatchFixer`, which computes every fix against the starting document. That gives 10: a fix that reads the opening line has to make Fix All match document order.

Input (RH5103; RH5002 is the same shape with blank lines):
```csharp
    void M(int a)
    {
      a++; if (a > 0) {
            a--; a -= 2;
        }
    }
```
Expected (Fix All and single fixes alike):
```csharp
    {
      a++;
        if (a > 0) {
            a--;
            a -= 2;
        }
    }
```
- The RH5002 test passes on today's code, because the depth gives 8 and 12. Under the patch reading the original line, it fails with 10.
- The RH5103 test fails today, because the preceding line is copied (`if` at 6).

## Tests

All are in `tests/Reihitsu.Analyzer.Test/Formatting/`. Helper `Verify` = `AnalyzerTestsBase<TAnalyzer, TCodeFix>.Verify`.

### New tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5002 `SpecExampleMovedStatementsInsideObjectInitializerTakeColumnBelowOpeningBraceLine` (LF, CRLF; replaces `VerifyNoCodeFixForSpecExampleStatementStartingOnLastLineOfBlockCommentInsideObjectInitializer`) | SHARED-STMT-004, SHARED-STMT-007; FC-033 | `VerifyEachCodeFixWithEndOfLine` | fail (no fix offered today) |
| RH5002 `SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens` | SHARED-STMT-007 | `VerifyEachCodeFixWithEndOfLine` | fail (12 vs 28, 16 vs 12) |
| RH5002 `SpecExampleMovedStatementsFollowTheOpeningLineWhateverStartsIt` (LF, CRLF) | SHARED-STMT-007; FC-022 | `VerifyEachCodeFixWithEndOfLine` | fail (20/12/12 vs 16/6/6) |
| RH5002 `SpecExampleMovedStatementKeepsTabOfOpeningLineAndAddsFourSpaces` (LF, CRLF) | SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | fail (8 spaces vs `\t` + 4) |
| RH5002 `MovedStatementKeepsTabAndSpacesOfOpeningLineAndAddsFourSpaces` | SHARED-STMT-007; FC-003 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5002 `MovedStatementFollowsOpeningLineThatStartsWithTheRestOfARawString` | SHARED-STMT-007; FC-022 | `VerifyCodeFixWithEndOfLine` | fail (12 vs 6) |
| RH5002 `MovedStatementFollowsOpeningBraceThatStandsOffTheDepth` (change doc 4) | SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | fail (8 vs 10) |
| RH5002 `MovedStatementFollowsSwitchLabelThatStandsOffTheDepth` (change doc 9) | SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | fail (16 vs 18) |
| RH5002 `MovedStatementsTakeColumnBelowTheLineOfTheSectionsFirstLabel` (several labels with the later one off the depth, pattern label with `when`, `default`) | SHARED-STMT-007; FC-003, FC-027 | `VerifyEachCodeFixWithEndOfLine` | pass (boundary) |
| RH5002 `MovedStatementTakesColumnBelowElseLineThatStartsWithClosingBrace` | SHARED-STMT-007; FC-027 | `VerifyCodeFixWithEndOfLine` | pass (boundary) |
| RH5002 `MovedStatementBehindTheRestOfABlockCommentTakesColumnBelowOpeningBraceOutsideObjectInitializer` | SHARED-STMT-007; FC-003 (the initializer condition, the other side) | `VerifyCodeFixWithEndOfLine` | pass (boundary) |
| RH5002 `MovedStatementsInsideAnonymousObjectCollectionInitializerAndWithInitializerTakeColumnBelowOpeningBraceLine` | SHARED-STMT-007; FC-016, FC-027 | `VerifyEachCodeFixWithEndOfLine` | fail (no fix offered) |
| RH5002 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` | SHARED-FIX-002, SHARED-STMT-007; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | pass (depth); guards the implementation |
| RH5103 `SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens` (RH5103-003 example, change doc 5–7) | RH5103-003, SHARED-STMT-007 | `Verify` | fail (12/16/10 vs 8/20/8) |
| RH5103 `MovedStatementTakesColumnBelowTheLineOfASwitchWrittenOnOneLine` (LF, CRLF; change doc 8) | RH5103-003, SHARED-STMT-007; FC-033 | `VerifyCodeFixWithEndOfLine` | fail (16 vs 12) |
| RH5103 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` | SHARED-FIX-002, SHARED-STMT-007; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail (`if` at 6 vs 8) |
| RH5011 `SpecExampleStatementMovedOffBreakBehindCaseLabelTakesColumnBelowLabelLine` (LF, CRLF) | RH5011-005, SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | fail (12 vs 16) |
| RH5011 `StatementMovedOffBreakOnTheLineOfTheBlocksOpeningBraceTakesColumnBelowThatLine` (change doc 13) | RH5011-005, SHARED-STMT-007 | `VerifyCodeFixWithEndOfLine` | fail (8 vs 12) |
| RH5029 `SpecExampleMovedStatementsBehindLabelContinuationsTakeColumnBelowTheLineOnWhichEachLabelStarts` | SHARED-STMT-007 | `VerifyEachCodeFixWithEndOfLine` | fail (no fix offered) |
| `RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests.VerifyStatementBehindCommentTakesColumnBelowLabelLineWhenLocalFunctionStandsOnThatLine` (skeptic row 12) | SHARED-AFTERBRACE-002, SHARED-STMT-007 | `Verify` | pass (boundary) |
| `RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests.FixAllCorrectsEveryDiagnostic` (new class's `GetFixAllScenario`, two local functions each followed by a statement behind a comment) | — (base-class Fix All) | `BatchCodeFixTestsBase` | pass |

### Existing tests changed

Their expected output now follows SHARED-STMT-007. Each is renamed where its old name stated the old rule, and tagged SHARED-STMT-007.

**RH5029.** Each moved declaration goes to the column one level below the opening line, as given.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyDiagnosticWhenLocalDeclarationInsideObjectInitializerIsNotPrecededByBlankLine` (12) | SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementSpansMultipleLines` (was `VerifyDiagnosticAnchorsOnPrecedingStatementsOwnLineWhenItSpansMultipleLines`) (12) | SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementTakesColumnBelowOpeningBraceBehindUnbracedEmbeddedStatement` (was `…AnchorsOnPrecedingSiblingRatherThanItsUnbracedEmbeddedStatement`) (12) | SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementFollowsMisindentedLabelLineOutsideObjectInitializer` (was `…UsesCanonicalIndentationWhenLabelSharesLineWithoutAnchorScope`) (30) | SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementTakesColumnBelowSwitchLineWhenWholeSwitchStatementStandsOnOneLineInsideInitializer` (was a no-fix test) (16) | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAnEarlierSiblingSectionsStatement` (was `…DoesNotCompensateWhenLineStartsWithAnEarlierSiblingSectionsStatement`) (24) | SHARED-STMT-007 | `Verify` | fail |
| `VerifyMovedStatementTakesColumnBelowLabelLineRatherThanColumnOfSectionStatementWhenLabelSpansMultipleLines` (was `…TakesColumnOfSectionStatementAsWritten…`) (20) | SHARED-STMT-004, SHARED-STMT-007 | `Verify` | fail |

Ten former `VerifyNoCodeFixWhen…` tests became `VerifyMovedStatement(s)TakeColumnBelow…` tests that pass `Verify(testCode, fixedCode)` and are tagged SHARED-STMT-004 and SHARED-STMT-007. All are expected to fail today. Their columns:
- `…LabelContinuationLineDeeperThanLabel`: 20
- `…LabelContinuationLineAtLabelColumn`: 20
- `…LastLineOfMultiLineCommentInsideObjectInitializer`: 12
- `…WrappedArgumentLine…`: 12
- `…NestedUnbracedStatement…`: 12
- `…MultiLineCommentInSwitchSection…`: 20
- `…ClosingBraceOfEarlierBlock…`: 12
- `…OnlyAnotherSectionsStatementStartsItsOwnLine`: 20 and 20
- `…LastLineOfMultiLineCommentStartingItsOwnLine…`: 12
- `…BehindTailOfMultiLineComment`: 20
- `…BehindTailOfMultiLineCommentStartingItsOwnLine`: 20

**RH3208.** These were `VerifyNoCodeFix…` tests. They now pass `Verify`, which asserts that the converted block's layout keeps `{` in the column of `int` (FMT-PIPE-017). They were moved to the new class `RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests` because the old class would exceed RH2111's 3000 lines. All are tagged SHARED-AFTERBRACE-002 and SHARED-STMT-007, and all are expected to fail today. The moved statement's column:
- `…LabelContinuationLineAtLabelColumn…`: 20
- `…DeeperThanLabel…`: 20
- `…LastLineOfMultiLineComment…`: 12
- `…WrappedArgumentLine…`: 12
- `…NestedUnbracedStatement…`: 12
- `…MultiLineCommentInSwitchSection…`: 20
- `…ClosingBraceOfEarlierBlock…`: 12
- `VerifySpecExampleStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLine`: 16 (the SHARED-AFTERBRACE-002 example)
- `VerifyStatementsBehindCommentsOnLabelContinuationLinesTakeColumnBelowTheirLabelLines`: 24 and 24

**RH5010, RH5011, RH5103.**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5010 `VerifySameLineFixTakesColumnBelowOpeningBraceLineInsideSwitchSection` (was `…UsesNestedBlockIndentationInsideSwitchSection`) (16) | SHARED-STMT-007 | `Verify` | fail |
| RH5011 `SameLineFixKeepsTabsOfOpeningBraceLineAndAddsFourSpacesAndConverges` (was `SameLineFixPreservesExactTabIndentationAndConverges`) (`\t\t` + 4 spaces) | RH5011-005, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `TabIndentedBlockChainFixAllKeepsTabOfOpeningBraceLineAndAddsFourSpaces` (change doc 12) | RH5103-003, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `SwitchSectionChainFollowsMisindentedLabelLineOutsideObjectInitializer` (24) | RH5103-003, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `VerifySplitStatementTakesColumnBelowSwitchLineWhenSwitchLabelIsNotFirstOnItsLine` (16) | RH5103-003, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAnEarlierSiblingSectionsStatement` (24) | RH5103-003, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `VerifySplitStatementOnLabelContinuationLineTakesColumnBelowLabelLine` (was `…OverIndentsWhenLabelSpansMultipleLines…`) (20) | RH5103-003, SHARED-STMT-007 | `Verify` | fail |
| RH5103 `VerifyStatementsInSwitchSectionsAreFixedOneLevelBelowTheLineOnWhichTheirLabelStarts` (`case 7` → 20) | RH5103-001, RH5103-003, SHARED-STMT-007 | `Verify` | fail |

Every test marked "fail" was watched failing on ed191f1 on its column or on the missing fix: 55 failures in the focused run, none of them a compile or markup error. Every "pass" was watched passing.

### Existing tests left unchanged

These keep their expected output under SHARED-STMT-007, so they stay green. Their summaries or names still describe the old reasoning (preceding line, label compensation):
- RH5029: `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenPrecedingStatementSharesSwitchLabelLine`, `VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithEarlierSibling`, `VerifyDiagnosticAnchorsOnLabelColumnPlusIndentSizeWhenLineStartsWithAnotherSectionsLabel`, `…WhenCommentPrecedesTheLabelOnItsLine`, `VerifyDiagnosticCompensatesTabIndentedLabelLineByAppendingFourSpaces`, `VerifyMovedStatementTakesColumnOfSectionStatementLineStartingWithCommentWhenLabelSpansMultipleLines`.
- RH5103: `SwitchSectionChainInsideObjectInitializerFixAllKeepsLabelRelativeIndentation`, `VerifySplitStatementCompensatesWhenLineStartsWithAnotherSectionsLabel`.
- RH3208: `VerifyStatementBehindCommentOnLabelContinuationLineTakesColumnOfLineStartingStatement`, `VerifyStatementBehindCommentTakesColumnOfLocalFunctionStartingItsLineInsideObjectInitializer`, `VerifyStatementBehindCommentTakesColumnOfEarlierStatementStartingItsLineInsideObjectInitializer`.

The RH5030 tests are unaffected: no test failed under the patch.

## Not covered, and why

- **RH5103-005 boundary** (`{` on the preceding statement's line → withheld; one line above → offered): pinned by the existing RH5103-005 tests (`RH5103…Tests.cs`, the two `[Requirement("RH5103-005")]` tests) and the many offered RH5103-003 tests. Unchanged by the run.
- **Change doc items 1–3**: covered by the spec-example tests above (items 1 and 2 by the initializer example, the RH5029 example, and the RH3208 wrapped-argument test; item 3 by the method-body example).
- **Change doc 6** is in the RH5103-003 example (`O`). **Item 9 for RH5103** (label off the depth) is pinned by `SwitchSectionChainFollowsMisindentedLabelLineOutsideObjectInitializer`.
- **Change doc 10 and 11**: in `SpecExampleMovedStatementsFollowTheOpeningLineWhateverStartsIt`.
- **RH5029 tab in an initializer** (`→→→→····var y`): pinned by the existing `VerifyDiagnosticCompensatesTabIndentedLabelLineByAppendingFourSpaces`, which stays green.
- **Trivia in the gap, FC-004/FC-019/FC-020/FC-021**: the gap the fixes rebuild is unchanged by the run. It is pinned by the existing SHARED-STMT-004, SHARED-STMT-006, RH5103-004, RH5011-006 and SHARED-AFTERBRACE-002 tests. A directive cannot share the opening line with code in front of the `{` or label, and a comment-led opening line is covered (`/* three */ case 3`, `end */`).
- **An opening line that starts with a sibling of the owner** (`a++; if (b) {`): covered by the two Fix All tests, whose outer `if` starts that way.
- **RH5204 on the moved line (FC-007, other rule)**: not asserted, per `03-skeptic.md`. `Verify` checks only the rule under test. One-pass convergence of the rule's own diagnostic is checked by every `Verify` and `VerifyCodeFixWithEndOfLine` call.
- **Formatter idempotency, CRLF of a formatter phase, FC-010–FC-014**: no formatter phase or entry point changes. CRLF of the fixes is covered by five DataRow tests (initializer cell, label/comment/string cell, tab cell, RH5103 one-line switch, RH5011 example).
- **FC-018/FC-036** (naming), **FC-024/FC-025** (expression-bodied kinds, partial), **FC-045** (types), and **FC-038–FC-043** (no unsupported shape declared) do not reach the change.
- **FC-046** does not reach it either: the change reads one line per fix and adds no walk.
- **Core tests** of `ComputeAnchorDerivedIndentation`/`IsWithinSwitchSectionLabelRegion` (`SyntaxIndentationUtilitiesTests.cs`): they test helpers the skeptic expects the implementer to delete with their callers. I left them; deleting them goes with that production change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Formatting.RH5002I|FullyQualifiedName~Formatting.RH5010|FullyQualifiedName~Formatting.RH5011|FullyQualifiedName~Formatting.RH5029|FullyQualifiedName~Formatting.RH5103|FullyQualifiedName~Formatting.RH3208"
scripts/test.sh --project architecture
```

The architecture run passed 295 of 295, so SHARED-STMT-007 is now covered.

## Follow-up candidates

_None._ The stale summaries listed under *Existing tests left unchanged* are in the run's own test files. The cleaner or a repair round can reword them if the auditor asks.

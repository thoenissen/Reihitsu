Role: test implementer
Commit: 52741c5f
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict; the expected values below come from the change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, FMT-PIPE-035, SHARED-FIX-013, the rule specs' examples and the recorded answers in `00-lead.md`.

## Tests

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/`. Every `[DataRow]` test runs under LF and CRLF. "Outer" tests apply the fix once at the outer construct (`TryApplyCodeFixAtAsync`), check that the nested construct is still reported (`Verify` with markup), then check that fixing every diagnostic converges (`VerifyCodeFixWithEndOfLine`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5101…Tests.VerifyFixKeepsAnAnonymousMethodArgumentWrittenOnOneLine` | RH5101-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixKeepsTheSpacingInsideAnArgument` | SHARED-FIX-013, RH5101-003 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixMovesAnArgumentThatSpansLinesAsOnePiece` | SHARED-FIX-013, FMT-PIPE-035, RH5101-003 | VerifyEachCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixKeepsTheColumnOfALineInsideAVerbatimStringArgument` | SHARED-FIX-013, FMT-PIPE-035, RH5101-003 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5101…Tests.FixJoinsALineBreakInsideAnArgumentAndKeepsTheRestOfItsCode` | RH5101-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixKeepsTheListOnOneLineWhenEveryArgumentIsWrittenOnOneLine` | RH5101-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixOfTheOuterListJoinsANestedReportedListInsideItsArgument` | RH5101-003, SHARED-FIX-013, FMT-PIPE-035 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5101…Tests.FixKeepsTheCodeOfEveryArgumentAndJoinsOnlyTheLineBreakFormattingWouldJoin` | FMT-PIPE-035, RH5101-003 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixMovesTheLinesOfARawStringArgumentToTheRightWithItsFirstLine` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5101…Tests.FixMovesTheLinesOfARawStringArgumentToTheLeftAndShortensAWhitespaceOnlyLine` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5101…Tests.FixWritesAWhitespaceLineInsideAMovedArgumentEmpty` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixIsWithheldForATabInFrontOfTheFirstLineOfAnArgumentThatSpansLines` | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails on main (pins the new output) |
| `RH5101…Tests.FixKeepsATabBetweenTwoTokensOfAnArgumentThatSpansLines` | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixKeepsTheCodeOfArgumentsWithTheSameTokensButDifferentSpacing` | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5101…Tests.FixCompletesForALongListAndADeeplyNestedArgument` | none (FC-046 cost) | VerifyEachCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5102…Tests.VerifyFixKeepsAnAnonymousMethodArgumentWrittenOnOneLine` | RH5102-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5102…Tests.FixKeepsTheCodeOfEachArgument` | RH5102-003, SHARED-FIX-013, FMT-PIPE-035 | VerifyEachCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5102…Tests.FixJoinsALineBreakInsideAnArgumentAndPutsTheListOnOneLine` | RH5102-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5102…Tests.FixLaysOutAnArgumentWhoseLaterLinesWouldStartLeftOfTheListsLine` | RH5102-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5102…Tests.FixKeepsAnArgumentWhoseLaterLineLandsInTheColumnOfTheListsLine` | RH5102-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5102…Tests.FixLaysOutAnArgumentWhoseLaterLineLandsOneColumnLeftOfTheListsLine` | RH5102-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5102…Tests.FixLaysOutAnArgumentWhoseLaterLineWouldLandLeftOfColumnZero` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5102…Tests.FixIsWithheldForATabInFrontOfALaterLineOfAnArgument` | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails on main (pins the new output) |
| `RH5102…Tests.FixKeepsATabBetweenTwoTokensOfAnArgumentOnOneLine` | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5303…Tests.VerifyFixLeavesTheCodeInFrontOfTheObjectCreationAsWritten` | RH5303-005, SHARED-FIX-006, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5303…Tests.VerifyFixKeepsAnElementWithAMemberSettingInitializerWrittenOnOneLine` | RH5303-005, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5303…Tests.FixKeepsTheHeadOfTheObjectCreationAndJoinsALineBreakInsideAnElement` | RH5303-005, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5303…Tests.FixLaysOutAnElementWhoseLaterLinesWouldStartLeftOfTheObjectCreationsLine` | RH5303-005, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5303…Tests.FixMovesAnElementThatSpansLinesAsOnePiece` | RH5303-005, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5303…Tests.FixOfTheOuterObjectCreationKeepsANestedReportedObjectCreationInAnElement` | SHARED-FIX-013, RH5303-005 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5304…Tests.VerifyFixKeepsAnElementWithAMemberSettingInitializerWrittenOnOneLine` | RH5304-004, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5304…Tests.FixKeepsTheCodeOfAnElement` | RH5304-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5304…Tests.FixLaysOutTheBraceAndTheElementsBehindATargetThatKeepsItsCode` | RH5304-004, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5304…Tests.FixJoinsALineBreakInsideAnElementAndKeepsTheRestOfItsCode` | RH5304-004, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5305…Tests.VerifyFixKeepsTheCodeOfAWithElement` | RH5305-004, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5305…Tests.FixKeepsTheCodeOfAnElement` | RH5305-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5305…Tests.FixJoinsALineBreakInsideAnElementAndKeepsTheRestOfItsCode` | RH5305-004, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5306…Tests.FixKeepsTheCodeOfAnInnerPattern` | RH5306-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5307…Tests.VerifyDiagnosticAndCodeFixForIndexerArgumentCallWithAttributedLambda` | RH5307-001, RH5307-003, RH5307-004, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5307…Tests.FixKeepsTheCodeOfAnArgument` | RH5307-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.VerifyFixLeavesTheCodeInFrontOfTheConditionalAsWritten` | RH5308-004, SHARED-FIX-006, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.VerifyFixKeepsTheContinuationLineOfAConditionThatSpansLines` | RH5308-004, FMT-PIPE-035 | ApplyCodeFixAsync | fails on main (pins the new output) |
| `RH5308…Tests.VerifyFixKeepsAParenthesizedConditionalInTheBranchOfAReportedConditional` | RH5308-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.FixKeepsAConditionalInParenthesesAndTheCodeOfABranch` | RH5308-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.FixKeepsTheConditionOfANestedConditional` | RH5308-004, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.FixLaysOutTheConditionalOnOneLineWhenAJoinRemovesItsOnlyLineBreak` | RH5308-004, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5308…Tests.FixRemovesABlankLineBetweenAnOperatorAndItsBranch` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5403…Tests.VerifyFixOfABodyHoldingASwitchKeepsTheSwitchStatementAsWritten` | RH5403-003, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5403…Tests.VerifyFixKeepsASelectWrittenDirectlyInFrontOfPunctuation` | RH5403-003, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5403…Tests.VerifyFixKeepsAQueryClauseWrittenDirectlyBehindPunctuation` | RH5403-003, SHARED-FIX-013 | Verify | fails on main (pins the new output) |
| `RH5403…Tests.FixKeepsTheCodeOfTheStatementsOfTheBlock` | SHARED-FIX-013, RH5403-003 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixOfTheOuterBlockKeepsANestedReportedBlock` | SHARED-FIX-013, RH5403-003 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixMovesAStatementThatSpansLinesInTheBlockOfTheElseAsOnePiece` | RH5403-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixJoinsALineBreakInsideAStatementAndKeepsTheRestOfItsCode` | RH5403-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixKeepsTheBlankLinesBetweenTwoStatements` | RH5403-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixKeepsTheColumnOfALineInsideACommentThatSpansLinesInAMovedStatement` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5403…Tests.FixInsertsNoBlankLineAboveACommentBetweenTwoStatements` | FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5403…Tests.FixKeepsTheCodeOfAStatementBetweenTwoPragmaDirectives` | SHARED-FIX-013, RH5403-003 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration` | RH5404-003, RH5404-006, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyFixOfATypeKeepsTheExtensionBlockInsideIt` | RH5404-003, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify | fails on main (pins the new output) |
| `RH5404…Tests.VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` | RH5404-003, RH5404-006, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` | RH5404-003, RH5404-004, SHARED-FIX-013 | Verify + TryApplyCodeFixAtAsync + GetCodeFixActionsAsync | fails on main (pins the new output) |
| `RH5404…Tests.VerifySpecificationExampleOfAMultiLineTypeKeepsTheCodeOfItsMembers` | RH5404-003, RH5404-005, SHARED-FIX-013, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed` | RH5404-003, RH5404-005, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyAttributeListOnTheOpeningBraceLineIsReportedAndFixed` | RH5404-003, RH5404-005, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyNestedTypeClosingOnTheClosingBraceLineOfItsContainerIsReportedAndFixed` | RH5404-003, RH5404-005, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed` | RH5404-003, RH5404-005, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixKeepsTheCodeOfMembersOnTheLineOfTheBraces` | RH5404-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixMovesAMemberThatSpansLinesAsOnePiece` | RH5404-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixOfTheOuterTypeKeepsANestedReportedType` | RH5404-003, SHARED-FIX-013 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixKeepsAFieldWithSeveralDeclaratorsAsOneDeclaration` | RH5404-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixLaysOutAMemberWhoseLaterLinesWouldStartLeftOfTheDeclarationsLine` | RH5404-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | passes on main (output unchanged) |
| `RH5404…Tests.FixJoinsALineBreakInsideAMemberAndKeepsTheRestOfItsCode` | RH5404-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixKeepsTheCodeOfEnumMembers` | RH5404-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5404…Tests.FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers` | FMT-PIPE-035, RH5404-003 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5417…Tests.VerifyFixOfABodyHoldingASwitchKeepsTheSwitchStatementAsWritten` | RH5417-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5417…Tests.FixKeepsTheCodeOfTheStatementsOfTheBody` | RH5417-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5417…Tests.FixMovesAStatementThatSpansLinesInTheBodyOfTheOtherAccessorAsOnePiece` | RH5417-003, SHARED-FIX-013, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5417…Tests.FixJoinsALineBreakInsideAStatementOfTheOtherAccessorAndKeepsTheRestOfItsCode` | RH5417-003, FMT-PIPE-035 | VerifyCodeFixWithEndOfLine | fails on main (pins the new output) |
| `RH5305…Tests.GetFixAllScenario` (via `FixAllCorrectsEveryDiagnostic`) | none (the base test) | `BatchCodeFixTestsBase` | fails on main (pins the new output) |

### Existing tests changed, and why

- RH5101/RH5102 `VerifyFixAlignsTheBlockOfAnAnonymousMethodArgumentUnderDelegate` → `VerifyFixKeepsAnAnonymousMethodArgumentWrittenOnOneLine`: the argument is a part and keeps its one-line code.
- RH5303/RH5304 `VerifyFixKeepsTheBraceOfAMemberSettingInitializerInsideAnElementOnItsEqualsLine` → `VerifyFixKeepsAnElementWithAMemberSettingInitializerWrittenOnOneLine`: the element keeps its code; FMT-BREAK-016 is replaced by SHARED-FIX-013.
- RH5303 `VerifyFixLeavesTheCodeInFrontOfTheObjectCreationAsWritten`, RH5308 `VerifyFixLeavesTheCodeInFrontOfTheConditionalAsWritten`: the code inside a part (`1+2`, `b+1`) is now kept too.
- RH5305 `VerifyFixRemovesTheSpaceInFrontOfTheArgumentListOfAWithElement` → `VerifyFixKeepsTheCodeOfAWithElement`: `with (4)` is kept.
- RH5305 `GetFixAllScenario`: the unreported first inner collection expression is a part, so it moves as one piece and its misindented `2` keeps its offset (column 37). The comment is rewritten.
- RH5307 `VerifyDiagnosticAndCodeFixForIndexerArgumentCallWithAttributedLambda`: the argument with the attributed lambda keeps its code.
- RH5308 `VerifyFixIndentsAContinuationOnTheRootsFirstLineFromTheDocumentsLineStart` → `VerifyFixKeepsTheContinuationLineOfAConditionThatSpansLines`: `x + 3) > 0` keeps column 8 (it moves with its part). FMT-INDENT-034 and FMT-PIPE-024 are replaced by RH5308-004 and FMT-PIPE-035.
- RH5308 `VerifyFixSpreadsAParenthesizedConditional…` → `VerifyFixKeepsAParenthesizedConditionalInTheBranchOfAReportedConditional`: FMT-BREAK-018 is replaced by SHARED-FIX-013.
- RH5403 switch, `select(` and `)select` tests renamed and re-expected: statements keep their code. FMT-SPACE-030 is replaced by SHARED-FIX-013.
- RH5417 `VerifyFixOfABodyHoldingASwitchPutsEverySectionOnItsOwnLine` → `VerifyFixOfABodyHoldingASwitchKeepsTheSwitchStatementAsWritten`: the switch stays on one line, and no blank line is inserted in front of `return 0;`. FMT-BREAK-033 and FMT-BREAK-035 are replaced by RH5417-003 and SHARED-FIX-013.
- RH5404, per decision 4 and the nested-type pattern (decision 1):
  - `VerifyNestedEmptyType…`, `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers` (now `…KeepsTheSemicolon…`), `VerifyClassWhoseOpeningBrace…`, and `VerifyNestedTypeAndItsContainer…` became outer tests.
  - `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` → `…KeepsTheExtensionBlockInsideIt`.
  - `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`: the nested class is kept with `/* c */;` and stays reported without a fix (`MarkupMode.Allow`).
  - `VerifyAttributeListOnTheOpeningBraceLine…`: `[System.Obsolete] int _a;` stays on one line.
  - `VerifyNestedTypeClosingOnTheClosingBraceLine…`: `class I { }` with its braces on two lines is kept.
  - `VerifySpecificationExampleOfAMultiLineTypeIsFormattedAsAWhole` → `…KeepsTheCodeOfItsMembers`, the spec example K.
  - The now unused helper `VerifyCodeFixOfTypeWithEndOfLine` is removed.
- Fix All comments of RH5101, RH5102, RH5403, and RH5404 are rewritten (decision 3). Their expected values are unchanged.
- Tests the scan flagged that I left unchanged, because their final output is the same after the fix is iterated or they hit the Q1 M fallback:
  - RH5102 at line 1623 and line 2181.
  - RH5303 at line 2688.
  - RH5305 at line 463.
  - RH5308 at lines 875 and 1161.
  - RH5304 at lines 1199, 1334, and 1899.
  - RH5403 at line 988 (a header, decision 8).
  - RH5404 own-semicolon, enum, and kind tests.

### Open output question for the lead

The expected value of RH5101 `GetFixAllScenario` is left as it was on main: `"b"),` in column 27, under `"a"`. Under SHARED-FIX-013 the outer fix joins `Inner(⏎"a"` (Q2 B), and the line `"b"),` keeps the part's shift. Whether that leaves `"b"` at column 25 (moved by the part's shift) or at column 27 (re-aligned under `"a"` by the phases) is not decided by the spec.

The class is a join inside a part, where a later line of the part was aligned to a token behind the joined break. FMT-PIPE-035 says columns behind a kept part follow the kept code, but it does not say whether a join re-anchors a later line inside the same part. The test still expects 27. Please decide, or have the spec author settle it, before the implementer treats this test as binding.

### Spec findings for the spec checker

- `sdd/specs/formatter/indentation.md` line 3551, under FMT-INDENT-034: the sentence about the RH5308 fix of `var s = ( // c⏎x + 3) > 0 ? 1 :⏎2;` giving `x + 3) > 0` column 12 is stale. Under FMT-PIPE-035 and RH5308-004 the part keeps its code, and the line moves with it; the updated test expects column 8.
- The skeptic's 03 (item 3) found no nested-construct case for RH5305. The existing RH5305 `GetFixAllScenario` is one, and its expected value changes (see above).

## Not covered, and why

- FMT-PIPE-035 is tested only through the fixes. The layout-only mode has no defined public API, so no formatter unit test can be written before the implementer defines it.
- RH5404: a `/** */` or `///` comment between a member's attribute and its type is withheld on main ("no fix offered"). It is not added, because SHARED-FIX-010 keeps it withheld (follow-up candidate in 00-lead).
- The trivia matrix (skeptic item 7) is covered only in part:
  - pragma: RH5403
  - comment between statements: RH5403
  - multi-line comment inside a moved statement: RH5403
  - documentation comment between members: RH5404
  - verbatim string: RH5101
  - raw strings: RH5101, right and left

  The remaining cells are disabled text and `/* */` per rule × position. They reach the same write-back owner (`FMT-PIPE-035` part write-back, one call site per rule through the shared formatter entry). I did not prove this with `rg`, because the call site does not exist yet. The implementer's handover should name the call site, so the spec checker can confirm a test per arm is not needed.
- Tab cases are covered only for RH5101 and RH5102: withheld for a tab in front of a line of a multi-line part, kept for a tab between tokens. Per decision 9, the per-line shift has one owner (`SyntaxIndentationUtilities.TryShiftMovedLines`) for every rule.
- The Q1 M fallback is covered for RH5102, RH5303, and RH5404, including the exact-column and one-column-left boundaries for RH5102. It is the same shift owner for the other rules.
- Fix All over nested constructs: covered by the existing `GetFixAllScenario` overrides (decision 3).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101|FullyQualifiedName~RH5102|FullyQualifiedName~RH530|FullyQualifiedName~RH5403|FullyQualifiedName~RH5404|FullyQualifiedName~RH5417"
scripts/test.sh --project architecture
```

On main (52741c5f with no production change), the first command reports 131 failures. Every new or changed test fails except the 11 marked "passes on main" above. All of those were chosen to equal main's output: fallback, joins, raw string, verbatim, comment column, and the blank line behind an operator. The architecture tests pass.

## Follow-up candidates

_None._ The open output question and the two spec findings above are for this run.

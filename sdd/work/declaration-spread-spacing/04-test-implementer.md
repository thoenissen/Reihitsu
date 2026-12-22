Role: test implementer
Commit: f4bf5972
Verdict: tests written

The prompt carried no intended fix, cause, or hoped-for verdict.

Expected values come from the examples and conditions of FMT-SPACE-043, FMT-SPACE-044, and the change docs. The one cell no example shows, the documentation comment, is FMT-SPACE-001's (the gap holds a line break).

`AssertRuleResult` compares under LF and CRLF, on a second pass, and with every phase run alone, so each formatter row below covers those cells.

File short names: OB = `Formatter.Test/Regression/Spacing/OpeningBracketSpacingTests.cs` (new), SS = `Formatter.Test/Regression/Spacing/SpreadAndSliceSpacingTests.cs` (new), RH3202 = `Analyzer.Test/Formatting/RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs`.

## thoenissen/Reihitsu#2357

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| OB `SpecExampleTypesMembersAndAttributesAreTight`, `SpecExampleTypeDeclarationsAreTight` (the main example in two parts, because RH2008 limits a member's length) | FMT-SPACE-043 | `AssertRuleResult` | fail |
| OB `SpecExampleFixedSizeBufferAndCallingConventionAreTight` | FMT-SPACE-043 | same | fail |
| OB `SpecExampleGapsOfOtherRulesKeepTheirSpace` | FMT-SPACE-012, FMT-SPACE-024, FMT-SPACE-026, FMT-SPACE-043; FC-003 | same | pass |
| OB `SpecExampleCommentInFrontOfAnAttributesArgumentListKeepsItsPlace` | FMT-SPACE-013, FMT-SPACE-043; FC-019 | same | fail |
| OB `GapInFrontOfTheBracketInsideAStatementIsRemoved` (31 rows) | FMT-SPACE-043; FC-016, FC-022, FC-023 | same | fail |
| OB `GapInFrontOfTheBracketOfAMemberIsRemoved` (42 rows) | FMT-SPACE-043; FC-016, FC-023 | same | fail |
| OB `GapInFrontOfTheBracketOfATopLevelDeclarationIsRemoved` (12 rows, the interface of decision 3 included) | FMT-SPACE-043; FC-016 | same, C# 15 | fail |
| OB `EveryDeclaratorOfAFixedSizeBufferFieldIsTight` | FMT-SPACE-043 | same | fail |
| OB `LaterLinesOfAWrappedListFollowTheMovedBracket` | FMT-SPACE-043; FC-010, FC-027 | same | fail |
| OB `JoinedGapAndGapWrittenOnOneLineGiveTheSameOutput` | FMT-SPACE-002, FMT-SPACE-043 | same | fail |
| OB `SpaceBehindTheLastCommentOfTheGapIsRemoved` (5 rows) | FMT-SPACE-013, FMT-SPACE-043; FC-004, FC-021 | same | fail |
| OB `GapThatKeepsALineBreakIsLeftAsWritten` (7 rows) | FMT-SPACE-001, FMT-SPACE-043; FC-005, FC-020 | same | pass |
| RH3202 `VerifyFixTightensArrayRanksInTheBodyAndKeepsTheSignature` | SHARED-FIX-007, SHARED-BODY-003, FMT-SPACE-043; FC-032 | `VerifyCodeFixWithEndOfLine` | fail |

### Existing tests changed

| Test | Change | Expected now |
|---|---|---|
| `ArgumentListSpacingTests.ParenthesesAndBracketsOfOtherConstructsKeepTheirGap` | renamed `ParenthesesOfDesignationsAndPositionalPatternsKeepTheirGap`; only the constructs no rule decides remain, the others are in OB | pass |
| `PrefixKeywordSpacingTests.ConstructorInitializersAreTightAndIndexerDeclarationsKeepTheirGap` | renamed `ConstructorInitializersAndIndexerDeclarationsAreTight`, tagged FMT-SPACE-043 too | fail |
| `AnonymousMethodAlignmentTests`: `SpecExampleArgumentModifiersParameterListAndValuesAlignUnderTheAnchor`, `SpecExampleFieldInitializerBranchArmElementCompoundAssignmentChainAndNestedAlignUnderDelegate`, `AnonymousMethodWithWrappedParameterListAlignsUnderDelegate` | output `delegate(int a)`; input still spaced | fail |
| `AnonymousMethodAlignmentTests.AnonymousMethodAlreadyAlignedUnderItsAnchorIsLeftUnchanged`, `IndexerParameterListJoinTests.OtherParameterListsKeepOneParameterPerLineNextToAJoinedIndexer` | unchanged code written tight | pass |
| Analyzer: `VerifyAnonymousMethodArgumentsAlignedUnderDelegateAreNotReportedAndStayAsWritten` (RH5203), `VerifyAnonymousMethodBlocksAlignedUnderTheirAnchorAreNotReportedAndStayAsWritten` (RH5204) | code that stays as written is tight | pass |

### Not covered, and why

- Comment in a parameter list's, rank specifier's, or indexer's gap: refused. `UnsupportedDeclarationHeadCommentTests`, `UnsupportedJoinedGapCommentTests`, and `UnsupportedDeclarationTypeCommentTests` pin it.
- Pairs another rule decides in front of this one: `new ()` in a constraint is pinned in `HorizontalSpacingRewriterTests`, `: this (1)` in `PrefixKeywordSpacingTests`. `new [] { 1 }` has no test of its own; the implicitly typed side of the rank-specifier boundary is `stackalloc [] { 1, 2 }` in the specification example.
- FC-013: no rule reports the gap; RH5203 and RH5204 run over the tight anonymous methods above.
- Naming, ordering, Fix All, type-conversion, unsupported-shape, and cost classes: no code fix, ordering, declared shape, or loop changes. FC-015 and FC-031 are for the auditor.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~OpeningBracketSpacingTests|FullyQualifiedName~ArgumentListSpacingTests|FullyQualifiedName~PrefixKeywordSpacingTests|FullyQualifiedName~AnonymousMethodAlignmentTests|FullyQualifiedName~IndexerParameterListJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202Express|FullyQualifiedName~RH5204Ind|FullyQualifiedName~RH5203Multi"
```

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SS `SpecExampleSpreadAndSliceHaveOneSpace` | FMT-SPACE-044 | `AssertRuleResult` | fail |
| SS `SpecExampleSpreadOfARangeHasOneSpace` | FMT-SPACE-040, FMT-SPACE-044 | same | fail |
| SS `SpreadElementHasOneSpaceWhateverFollows` (23 rows) | FMT-SPACE-044; FC-016, FC-022, FC-023 | same | fail; the rows for a leading dot and a range without a left operand pass |
| SS `SlicePatternHasOneSpaceWhateverFollows` (15 rows) | FMT-SPACE-044; FC-016 | same | fail; the rows for a property pattern (FMT-SPACE-009) and a run of spaces pass |
| SS `SliceWithoutAPatternStaysTight` | FMT-SPACE-004, FMT-SPACE-044; FC-003 | same | pass |
| SS `LaterLinesOfAWrappedElementFollowTheirFirstToken` | FMT-SPACE-044; FC-010, FC-027 | same | fail |
| RH3202 `VerifyFixWritesOneSpaceBehindASpreadInTheBody` | SHARED-FIX-007, FMT-SPACE-044; FC-032 | `VerifyCodeFixWithEndOfLine` | fail |

### Existing tests changed

| Test | Change | Expected now |
|---|---|---|
| `RangeOperatorSpacingTests.SpreadAndSlicePatternKeepTheirGap` | renamed `SpreadAndSlicePatternHaveOneSpace`, tagged FMT-SPACE-044 too | fail |
| `RangeOperatorSpacingTests.SpreadInFrontOfARangeKeepsItsGap` | renamed `SpreadInFrontOfARangeHasOneSpace`, tagged FMT-SPACE-044 too; one row's output | that row fails |
| `RangeOperatorSpacingTests.SpecExampleSpreadOfARangeKeepsItsGap` | renamed `SpecExampleSpreadOfARangeHasOneSpace`, tagged FMT-SPACE-044 too; values unchanged | pass |
| `RangeOperatorSpacingTests.RangeOperatorLosesTheWhitespaceOnBothSides`, row "Collection element next to spreads" | output | that row fails |
| `SpreadAndSliceJoinTests`: `SpecExampleSpreadAndSliceJoinWhatFollows`, `SpecExampleSlicesWrappedPropertyAndParenthesizedPatternJoinTheRangeOperator`, `SpreadAndSliceJoinWhateverFollows`, `ParenthesisOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator`, `BraceInsideASlicesParenthesizedPatternStartsItsOwnLine` | outputs `.. x`, content one column right; tagged FMT-SPACE-044 too | fail |
| `SpreadAndSliceJoinTests.SpreadAndSliceOnOneLineAreKept` | renamed `SpreadAndSliceOnOneLineKeepTheListOnOneLine`; tight spread written with the space | pass |
| `UnsupportedTokenAloneGapCommentTests.SpecExampleCommentsOutsideTheDotDotAndGotoGapsAreSupported` | output | fail |
| `RH5305…VerifyFixJoinsTheOperatorOfASpreadElementAndItsExpression` | output, tagged FMT-SPACE-044 too | fail (LF and CRLF) |

### Not covered, and why

- Comment or directive behind the `..`: refused. `UnsupportedTokenAloneGapCommentTests` and `RangeOperatorSpacingTests` pin it.
- RH3002's spread results: the fix does not lay out its result, and `RH3002…SpreadOfRangeTests` pins what it writes; unchanged.
- A slice outside a list pattern (CS8980): same node and same gap as the slice rows; it never compiles.
- FC-013: no rule reports the gap; RH5305's fix test re-analyzes the `.. xs` output.
- The remaining classes: as for the other issue.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SpreadAndSlice|FullyQualifiedName~RangeOperatorSpacingTests|FullyQualifiedName~UnsupportedTokenAloneGapCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202Express|FullyQualifiedName~RH5305Coll"
```

### Follow-up candidates

_None._

## Whole run

- Formatter classes above: 147 failed, 1153 passed of 1300. Analyzer classes above: 6 failed, 440 passed of 446. Every failure is a row or test marked `fail`.
- Failure reason: each formatter failure differs from its expected text in whitespace only; the six analyzer failures differ in the one gap.
- Expected texts checked against the unchanged code: a temporary, uncommitted edit of the test base formatted each `expected` instead of its `input`. Every one was stable, except that the row "Anonymous method behind static" had a wrong column of mine, corrected from FMT-INDENT-031. So no expected text conflicts with another phase.
- `scripts/test.sh --project architecture`: 331 passed; the requirement-coverage failure of FMT-SPACE-043 and FMT-SPACE-044 is gone.
- `scripts/build.sh`: 0 warnings, 0 errors. `scripts/format.sh` over the changed files: nothing to format.
- Existing tests that pin changed outputs: the list in `01-spec-author.md`, plus an `rg` of all test projects for a tight spread or slice and for a spaced declaration, type, or attribute bracket. It found no further expected value.

Role: test implementer
Commit: 9cab0ba
Verdict: tests written

177 new tests (data rows counted) fail on the unchanged code and 37 pass; 3 changed existing tests fail as well. Every failure is a missing, extra, or wrong diagnostic, an offered fix that has to be withheld, or a fix result that differs; no input has a compiler error of its own (the only one, CS0430 on `extern alias`, is marked). The architecture tests pass (367), requirement coverage included. Expected values come from the specs; none was checked against a patched copy.

## Tests

Classes are in `tests/Reihitsu.Analyzer.Test/Formatting/` unless stated. "fails" means every row fails now, unless rows are named.

### `RH7303DoNotPlaceRegionsWithinElementsPlacementTests` (new)

`VerifyRegionIsReportedAndRemoved` = `Verify(source, fixed)` plus the exact text of `ApplyCodeFixAsync`, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RegionDirectivesInEveryPlaceInsideAnElementOfTheExampleAreReported` | SHARED-TYPEREGION-005, RH7303-001, RH7303-003 | `Verify` | fails |
| `RegionDirectivesInEveryPlaceBetweenDeclarationsOfTheExampleAreNotReported` | SHARED-TYPEREGION-005, RH7303-002 | `Verify` | passes |
| `RegionInsideAnElementIsReportedAndRemoved` (40 rows: every element kind and every header) | SHARED-TYPEREGION-005, RH7303-001, RH7303-004; FC-016, FC-027 | `VerifyRegionIsReportedAndRemoved` | fails |
| `RegionsThatEndDirectlyBehindTheirElementOfTheExampleAreReported` | SHARED-TYPEREGION-007, RH7303-001 | `Verify` | fails |
| `ExcludedMemberDoesNotStandBetweenAnElementAndTheEndRegion` | SHARED-TYPEREGION-007; FC-020 | `Verify` | fails |
| `CompiledMemberStandsBetweenAnElementAndTheEndRegion` | SHARED-TYPEREGION-007; FC-003 | `VerifyWithPreprocessorSymbols` | passes |
| `RegionsThatReachFurtherThanTheirElementOfTheExampleAreReportedAtOneDirective` | SHARED-TYPEREGION-007, RH7303-005 | `VerifyNoCodeFixIsOffered` | fails |
| `RegionThatEndsDirectlyBehindItsElementIsReportedAndRemoved` (17 rows) | SHARED-TYPEREGION-007, RH7303-001, RH7303-004 | `VerifyRegionIsReportedAndRemoved` | fails |
| `RegionWithItsDirectivesInTwoElementsIsReportedAndRemoved` (5 rows) | SHARED-TYPEREGION-005, RH7303-001, RH7303-004 | `VerifyRegionIsReportedAndRemoved` | fails |
| `RegionWithOneDirectiveBetweenDeclarationsIsReportedAtTheOtherOnlyWithoutAFix` (9 rows) | SHARED-TYPEREGION-005, SHARED-TYPEREGION-007, RH7303-002, RH7303-005; FC-003 | `VerifyNoCodeFixIsOffered` LF, CRLF | fails |
| `DirectiveInExcludedCodeIsJudgedByTheNextCompiledToken` | SHARED-TYPEREGION-005, RH7303-001, RH7303-002; FC-020 | `Verify` | fails |
| `RegionWithoutAnEndRegionInAnExpressionBodyIsReportedWithoutAFix` | SHARED-TYPEREGION-005, RH7303-001 | `VerifyNoCodeFixIsOffered` | fails |
| `CodeFixRemovesTheRegionsInAnExpressionBodyAndAParameterList` LF, CRLF | RH7303-004, SHARED-TYPEREGION-007 | `Verify` | fails |
| `NoCodeFixWhereACommentOfTheRegionWouldStandAboveTheCodeBehindIt` LF, CRLF | RH7303-006, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | fails |
| `CodeFixIsOfferedWhereNoCommentWouldStandAboveTheCodeBehindTheRegion` LF, CRLF | RH7303-006 | `Verify` | fails |
| `NoCodeFixForACommentDirectlyAboveTheEndRegionInFrontOfALineThatIsNoClosingBrace` (7 rows) | RH7303-006; FC-004, FC-021 | `VerifyNoCodeFixIsOffered` LF, CRLF | fails |
| `CodeFixIsOfferedForACommentThatWouldNotStandDirectlyAboveCode` (5 rows) | RH7303-006, RH7303-004; FC-003 | `VerifyCodeFixWithEndOfLine` LF, CRLF | passes |
| `CodeFixIsOfferedForACommentAboveAnEmptyRegionThatNoCodeFollowsDirectly` LF, CRLF | RH7303-006; FC-003 | `Verify` | fails |
| `NoCodeFixForACommentAboveAClosingParenthesisOrInARegionThatHoldsNothingElse` | RH7303-006 | `VerifyNoCodeFixIsOffered` | fails |
| `FixAllRemovesTheRegionBesideOneWhoseCommentWithholdsTheFix` | RH7303-006; FC-008 | `Verify`, markup in the fixed state | fails |
| `FixAllCorrectsEveryDiagnostic` (header, parameter list, expression body, two nested regions; 10 diagnostics) | SHARED-FIX-001, SHARED-FIX-002 | Fix All scenario | fails |

### `RH7303DoNotPlaceRegionsWithinElementsTopLevelStatementsTests` (new)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RegionsAroundAndBetweenTopLevelStatementsAreReported` | SHARED-TYPEREGION-008, RH7303-001, RH7303-002 | `Verify` | fails |
| `RegionsThatHoldAStatementAndUsingsOrATypeAreReported` | SHARED-TYPEREGION-008, RH7303-001 | `Verify` | fails |
| `RegionsAroundUsingsAndTypesOfAFileWithTopLevelStatementsAreNotReported` | RH7303-002, SHARED-TYPEREGION-008 | `Verify` | fails |
| `RegionThatHoldsOrSplitsATopLevelStatementIsReportedAndRemoved` (23 rows: one, two, three statements; every row of the second question of batch 2) | SHARED-TYPEREGION-008, RH7303-001, RH7303-004; FC-003 | exact fix, LF, CRLF | 15 fail; 8 rows with today's result pass |
| `RegionInFrontOfOrBehindTheTopLevelStatementsIsNotReported` (4 rows) | SHARED-TYPEREGION-008, RH7303-002; FC-003 | `Verify` LF, CRLF | 2 fail (in front of the first statement), 2 pass |
| `RegionThatHoldsNoStatementIsJudgedAsInAnyOtherFile` (3 rows) | SHARED-TYPEREGION-008, SHARED-TYPEREGION-005, RH7303-005 | `VerifyNoCodeFixIsOffered` | fails |
| `DirectiveWithoutAPartnerInFrontOfATokenOfAStatementIsReportedWithoutAFix` (3 rows) | SHARED-TYPEREGION-008, RH7303-001 | `VerifyNoCodeFixIsOffered` | 1 fails (`#endregion` inside a statement), 2 pass |
| `DirectiveWithoutAPartnerInFrontOfAnotherTokenIsNotReported` (3 rows) | SHARED-TYPEREGION-008, RH7303-002 | `Verify` | passes |
| `CodeFixRemovesTheRegionAroundALastStatementInFrontOfAType` LF, CRLF | RH7303-004, SHARED-TYPEREGION-008 | exact fix | fails |
| `CodeFixLeavesNoLineBreakAtTheEndOfTheFile` LF, CRLF; with and without a last line break | RH7303-004, SHARED-FIX-007 | exact fix | fails |
| `CodeFixLeavesNoBlankLineAtTheStartOfTheFile` LF, CRLF | RH7303-004, SHARED-FIX-007 | exact fix | fails |
| `CodeFixIsOfferedForACommentAboveAnEndRegionOnTheLastLineOfTheFile` LF, CRLF | RH7303-006, SHARED-FIX-007 | exact fix | fails |
| `CodeFixKeepsTheLineBreaksAtTheEdgesOfTheFileThatTheRemovalDoesNotLeave` LF, CRLF | RH7303-004, SHARED-FIX-007; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `FixAllCorrectsEveryDiagnostic` (6 diagnostics) | SHARED-FIX-001, SHARED-FIX-002 | Fix All scenario | fails |

### `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests` (new)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoCodeFixWhenTheBlocksWouldMoveAcrossARegionDirectiveWhosePartnerStandsElsewhere` (10 rows: every row of the skeptic's F1, and a lone `#region` inside a member between the blocks) | RH7309-005, SHARED-FIX-003, SHARED-TYPEREGION-006; FC-004, FC-020 | `VerifyNoCodeFixIsOffered` LF, CRLF | fails |
| `CodeFixReordersTheRegionsAroundAMemberThatHoldsAWholeRegion` LF, CRLF | RH7309-005, RH7309-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `CodeFixReordersTheRegionsAroundARegionThatEndsDirectlyBehindItsMember` LF, CRLF | RH7309-005, RH7309-004, SHARED-TYPEREGION-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `CodeFixReordersTheRegionsInsideARegionThatEnclosesThemAll` LF, CRLF | RH7309-005, RH7309-004; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `NoCodeFixForALoneRegionDirectiveBetweenTwoRegionsThatNoRegionIsMovedAcross` (three regions; decision 12) | RH7309-005 | `VerifyNoCodeFixIsOffered` | fails |
| `RegionsInsideInitializersAreNoRegionsOfTheType` | SHARED-TYPEREGION-006, RH7309-002 | `Verify` | fails |
| `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` | SHARED-TYPEREGION-006, RH7309-001, RH7309-005 | `VerifyNoCodeFixIsOffered` | fails |
| `FixAllCorrectsEveryDiagnostic` (change 14) | SHARED-FIX-001, SHARED-FIX-002 | Fix All scenario | fails |

### Tests added to existing classes

| Class: test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7304: `MisalignedRegionAroundTheUsingsOfAFileWithTopLevelStatementsIsReportedAndFixed` LF, CRLF | RH7304-001, RH7304-004, SHARED-TYPEREGION-008 | `Verify` | fails |
| RH7304: `RegionsWithADirectiveInAnExpressionBodyOrAParameterListAreNotReported` | RH7304-005, SHARED-TYPEREGION-005, SHARED-TYPEREGION-007 | `Verify` | fails |
| RH7304: `RegionAroundATopLevelStatementIsNotReported` | RH7304-005, SHARED-TYPEREGION-008 | `Verify` | passes |
| RH7305: `RegionThatCrossesAMemberDoesNotCloseTheRegionAroundIt`, `RegionThatStartsAmongTheMembersOfANestedTypeDoesNotCloseTheRegionAroundIt`, `RegionThatStartsInTheHeaderOfTheTypeIsNoRegionOfTheType`, `RegionsOfATypeInsideARegionThatStartsInItsHeaderAreTopLevelRegions` | SHARED-TYPEREGION-006 | `Verify` | fails |
| RH7305: `RegionWithADirectiveInsideAMemberIsLeftOutAsAPair` (6 rows) | SHARED-TYPEREGION-006; FC-003 | `Verify` | 2 fail (one directive in a block body), 4 pass |
| RH7305: `RegionBehindAnUnclosedRegionIsNoTopLevelRegion` | SHARED-TYPEREGION-006 | `Verify` | passes |
| RH7305A: `RegionsOfATypeInsideARegionThatStartsInItsHeaderAreTopLevelRegions`, `RegionThatStartsInTheHeaderOfTheTypeIsNoRegionOfTheType` | SHARED-TYPEREGION-006 | `Verify` | fails |
| RH7308: `MemberBehindAMemberThatStartsARegionIsNotInThatRegion` | SHARED-TYPEREGION-006 | `Verify` | fails |
| RH7308: `MemberInARegionInsideARegionThatStartsInTheHeaderIsJudged` | SHARED-TYPEREGION-006, RH7308-001 | `Verify` | fails |
| RH7310: `EmptyRegionInFrontOfTheFirstTopLevelStatementIsReportedAndRemoved` LF, CRLF | RH7310-001, RH7310-004, SHARED-TYPEREGION-008 | `Verify` | fails |
| RH7310: `EmptyRegionBetweenTopLevelStatementsIsNotReported` | RH7310-002, SHARED-TYPEREGION-008 | `Verify` | passes |
| RH7310: `CodeFixLeavesNoLineBreakAtTheEndOfTheFile`, `CodeFixLeavesNoBlankLineAtTheStartOfTheFile` LF, CRLF | SHARED-FIX-007, RH7310-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH7310: `CodeFixKeepsTheLineBreakOfADirectiveThatEndsTheFile` (2 rows) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` LF, CRLF | fails |
| RH7311: `RegionsInsideTheInitializersOfTwoFieldsAreNotCompared`, `RegionsInsideARegionThatStartsInTheHeaderAreCompared`, `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` | SHARED-TYPEREGION-006 | `Verify` | fails |
| RH7401: `OverrideBehindAMemberThatStartsARegionIsNotInThatRegion` | SHARED-TYPEREGION-006, RH7401-001 | `Verify` | fails |
| RH7401: `OverrideInARegionInsideARegionThatStartsInTheHeaderIsNotReported` | SHARED-TYPEREGION-006 | `Verify` | fails |
| RH7110 (`Ordering/`): `MembersThatARegionStartingInAMemberCrossesAreCompared` | SHARED-TYPEREGION-006, RH7110-001 | `Verify` | fails |
| RH7110: `RegionThatEndsDirectlyBehindItsMemberDoesNotCloseTheRegionAroundIt` | SHARED-TYPEREGION-006, SHARED-TYPEREGION-007, RH7110-001 | `Verify` | fails |
| RH7110: `MembersOfTwoRegionsInsideARegionThatStartsInTheHeaderAreNotCompared` | SHARED-TYPEREGION-006 | `Verify` | fails |

`RegionDirectivePlacementCostTests` (new, `Cost` category, untagged; FC-046): RH7303 on many members, on many top-level statements, and on deeply nested regions (3 fail now on the number of diagnostics, before anything is measured), and RH7304 on many skipped regions (passes). The class is added to the list in `CostTestCategoryTests`.

### Existing tests changed

| Test | Change | Now |
|---|---|---|
| RH7303 `NoCodeFixForRegionsThatReachBetweenDeclarations` | `int _a;` behind `N`, as RH7303-005's example has it | passes |
| RH7303 `NoCodeFixForARegionInABodyWhoseEndRegionLiesBetweenDeclarations` | Its output changes by answer 2A of batch 1. Now `CodeFixRemovesARegionInABodyThatEndsDirectlyBehindItsMember`, tagged RH7303-004, SHARED-TYPEREGION-007 | fails |
| RH7303 `RegionDirectivesInsideExecutableCodeAreReported` | The parameter list of RH7303-001's example added | fails |
| RH7310 `RegionsWithContentOrInsideExecutableCodeAreNotReported` | `Parameters` and `Header` of RH7310-002's example added | fails |
| Core `GetTopLevelRegionsDoesNotPromoteInnerPairWithinUnmatchedOuterRegion` | Tagged SHARED-TYPEREGION-006; assertion unchanged | passes |

Searched for further changed outputs: every test of RH7301 to RH7311, RH7401, and RH7110 was run on the unchanged code; region directives on the first or last line in the `RH73*` and `RH50*` tests (no RH7303 or RH7310 fix result there pins the old edge); region directives between blocks in the RH7309 tests by test name. The skeptic's run of the draft names no other changed test.

## Not covered, and why

- **RH7102, RH7103, RH7109, RH7402 to RH7412**: `rg "GetTopLevelRegions|GetTypeRegions" src` shows that all of them read a type's regions only through these two methods, and `GetTopLevelRegions` calls `GetTypeRegions`. RH7110, RH7305, RH7305A, RH7308, RH7309, RH7311, and RH7401 pin both.
- **Formatter output**: unchanged; `UnsupportedRegionInsideMemberTests` pins FMT-UNSUP-023, members, headers, enum members, and top-level statements among them.
- **FC-040, FC-045, FC-018, FC-036, documentation-comment ownership, elastic trivia, anchor columns**: the change renames nothing, builds no node, and reads no type or column.
- **FC-046 for RH7310**: it pairs the whole file once per `#region` on `main` already (`OnRegion` calls `TryFindMatchingDirective`). `AnalysisCostVerifier` measures syntax-tree actions only, so no test measures it. The implementer changes this code.
- **A `/* */` comment that spans lines and ends directly above the `#endregion`**: RH7303-006 speaks of a comment that *starts* the line directly above, so its text does not decide it; the RH7310 provider's check, which is to be shared, treats it as a comment. Not pinned.

## Findings

- **RH7303-006, two empty regions directly inside each other below a comment**: `// c`, `#region A`, `#region B`, `#endregion`, `#endregion`, `F();`. By the wording both fixes are offered: the line above `#region B` is `#region A`, and the line above the `#endregion` of `A` is the one of `B`. Applied one after the other, the second is then withheld; Fix All removes both, and `// c` stands directly above `F();` (SHARED-FIX-002, SHARED-FIX-003). Derived from the text, not run; not pinned.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH730|FullyQualifiedName~RH731|FullyQualifiedName~RH7401|FullyQualifiedName~RH7110"
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionDirectivePlacementCost"
scripts/test.sh --project core --filter "FullyQualifiedName~RegionDirectiveUtilities"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.

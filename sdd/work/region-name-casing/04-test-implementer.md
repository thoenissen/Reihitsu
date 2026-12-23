Role: test implementer
Commit: f08c5ab
Verdict: tests written

No intended fix, cause, or hoped-for verdict was in my prompt. Expected values come from the specs and the recorded answers; no patched code was run.

## Tests

"Red" fails now with the difference to build (every analyzer failure is an unexpected extra diagnostic of the rule under test, no compile error and no `AD0001`; every formatter failure differs from the expected text in letter casing only). "Green" pins the side of a boundary that must stay.

New class `RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests`, helper `AnalyzerTestsBase<TAnalyzer>.Verify`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RegionsNamedAfterTheBaseTypeAndTheInterfaceOfTheirMembersAreNotReported` | RH7302-006 | Verify | red |
| `RegionNamedAfterAnInterfaceNoMemberComesFromIsReported` | RH7302-006, SHARED-REGGROUP-007 | Verify | green |
| `NameDecidesWhateverTheRegionHoldsAndWhereverItLies` | SHARED-REGGROUP-007 | Verify | red |
| `OverrideInAGeneratedPartOfTheTypePrescribesTheName`, `OverrideInAHandwrittenPartOfTheTypePrescribesTheName` | SHARED-REGGROUP-007 | Verify, two files | red |
| `MembersNoGroupingRuleChecksDoNotPrescribeTheName` | SHARED-REGGROUP-007 | Verify | green |
| `PositionalRecordPropertyThatOverridesDoesNotPrescribeTheName` | SHARED-REGGROUP-007 | Verify | red |
| `EveryKindOfOverridePrescribesTheNameOfTheBaseType` (5 rows) | SHARED-REGGROUP-007 | Verify | red |
| `EveryKindOfImplementationPrescribesTheNameOfTheInterface` (10 rows) | SHARED-REGGROUP-007 | Verify | red |
| `ImplementationInEveryKindOfTypePrescribesTheName` (7 rows) | SHARED-REGGROUP-007 | Verify | red |
| `InterfaceDoesNotPrescribeANameWithItsOwnMembers` | SHARED-REGGROUP-007 | Verify | green |
| `OnlyTheTypeThatIntroducedTheMemberIsPrescribed` | SHARED-REGGROUP-007 | Verify | red |
| `EveryInterfaceAMemberImplementsIsPrescribed` | SHARED-REGGROUP-007 | Verify | red |
| `NameIsPrescribedAsTheSimpleNameInItsExactCasing` | SHARED-REGGROUP-007 | Verify | red |
| `OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode` | SHARED-REGGROUP-007, SHARED-REGGROUP-008 | Verify | green |
| `RegionsBetweenMembersBelongToTheTypeAroundThem`, `RegionsInsideElementBodiesBelongToTheTypeAroundThem`, `NestedTypeIsJudgedByItsOwnMembers`, `PrescribedNameBehindWhitespaceIsNotReported` | SHARED-REGGROUP-007 | Verify | red |
| `RegionsOutsideTheBracesOfTheTypeAreReported` | SHARED-REGGROUP-007 | Verify | green |
| `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt` | SHARED-REGGROUP-007, SHARED-REGGROUP-008 | Verify | red |
| `ExcludedRegionNamedAfterAnyBaseTypeOrInterfaceIsNotReported` | SHARED-REGGROUP-008, RH7302-006 | Verify | red |
| `SameRegionsAreJudgedByTheMembersWhenTheBranchIsCompiled` | SHARED-REGGROUP-007, SHARED-REGGROUP-008 | VerifyWithPreprocessorSymbols | red |
| `CompiledRegionNamedAfterAnInterfaceNoMemberComesFromIsReported` | SHARED-REGGROUP-008 | Verify | green |
| `ExcludedRegionWithAnotherNameOrInAnotherTypeIsReported` | SHARED-REGGROUP-008 | Verify | red |

Added to existing analyzer test classes:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7302 `CodeFixAndFixAllLeaveAPrescribedNameUnchanged` | RH7302-006, RH7302-004 | Verify with fix, Fix All | red |
| RH7306, RH7307 `RegionNamedAfterTheBaseTypeOfAnOverrideIsNotReported` | RH7306-005; RH7307-003 | Verify | red |
| RH7306, RH7307 `RegionNamedAfterABaseTypeNoMemberComesFromIsReported` | RH7306-005; RH7307-003 | Verify | green |
| RH7306, RH7307 `PrescribedNameIsMatchedInItsExactCasing`, `RegionNamedAfterALowerCaseInterfaceIsNotReported`, `PrescribedNameInAMethodBodyAndInAnotherPartIsNotReported` | RH7306-005; RH7307-003; both SHARED-REGGROUP-007 | Verify | red |
| RH7306, RH7307 `ExcludedRegionNamedAfterABaseTypeIsNotReported` | RH7306-005; RH7307-003; both SHARED-REGGROUP-008 | Verify | red |
| RH7306 `NoCodeFixWhenThePartnerDescriptionIsAPrescribedName` | RH7306-005, RH7306-004 | VerifyNoCodeFixIsOffered | red |
| RH7307 `RegionNamedAfterABaseTypeMembersIsNotReported` | RH7307-003 | Verify | red |
| RH7308 `MembersInARegionWithAPrescribedNameAreNotReported`, `InnermostRegionDecidesWhetherTheNameIsPrescribed` | RH7308-004 | Verify | red |
| RH7308 `RegionNamedAfterAnImplementedInterfaceIsNotChecked` | RH7308-004, SHARED-REGGROUP-007 | Verify | red |
| RH7308 `LabelThatDiffersFromThePrescribedNameIsChecked` | RH7308-004 | Verify | green |
| RH7308 `RegionNamedAfterTheBaseRecordOfAPositionalPropertyIsChecked` | RH7308-004, SHARED-REGGROUP-007 | Verify | green |
| RH7311 `PrescribedNamesThatDifferInCasingAreNotCompared` | RH7311-004 | Verify | red |
| RH7311 `ThreeRegionsAreComparedPairByPair` (6 rows) | RH7311-004, RH7311-001 | Verify | 4 rows red, 2 green (the rows with `MYBASE` first or second) |
| RH7405 `PositionalRecordPropertyMakesOverrideRegion` | none; decision 10 (FC-015) | Verify | green, must stay |
| RH7405 `RegionNamedAfterAnImplementedInterfaceIsNoOverrideRegion` | SHARED-REGGROUP-006 (FC-015: the shared set must not leak interface names) | Verify | green, must stay |
| `RegionNameAnalysisCostTests.ManyRegionsWithAPrescribedNameInATypeWithManyMembersAreAnalyzedInLinearTime` | FC-046 | AnalysisCostVerifier | red, on the diagnostic count; its time ratio is not measured until the rule changes |
| `RegionNameAnalysisCostTests.ManyRegionsWithDifferentNamesAreComparedInLinearTime` | FC-046, for RH7311's pairs | AnalysisCostVerifier | green |

New in `RegionFormattingRequirementTests`, both through `AssertRuleResult` (LF, CRLF, second pass), red:
`RegionNamedAfterLowerCaseBaseTypeKeepsItsName` (FMT-REGION-008) and `LowerCaseRegionWithoutBlankLinesKeepsItsName` (FMT-REGION-008; the input of the removed RH7302 formatter test).

## Existing tests changed

- **Expected casing changed, red now (28, one of them in the analyzer project):** in `RegionFormattingTests`, `RegionFormattingRequirementTests`, `RegionLineFormTests`, `StraddlingRegionPairTests`, `DisabledRegionLayoutTests`, `RegionFormattingFullPipelineTests`, `TabReplacementTests`, `RegionFormattingPhaseTests`, `RegionNamingRewriterTests`, `ReihitsuFormatterNodeRegionTests` (the two `FormatDocumentAsync` tests), and three classes the handovers did not all name: `InactiveDirectiveColumnTests`, `PhaseLineEndingOwnershipTests`, and, in the analyzer project, `RH7301RegionsShouldMatchFormatterTests`.
- **Renamed:** `CapitalizesRegionDescription` (two classes) to `KeepsLowerCaseRegionDescription`; `LowercaseRegionNameCapitalizesFirstLetter` to `LowercaseRegionNameIsKept`, whose input now closes with a differently cased comment; `NonAsciiLowerCaseFirstLetterIsUpperCased` to `...IsKept`; `RegionInsideDisabledCodeIsRenamedWithoutBlankLinePadding` to `...IsNamed...`.
- **Tags:** all nine FMT-REGION-001 tags are now FMT-REGION-008; FMT-REGION-008 is added to the tab example and the excluded-branch example, FMT-REGION-002 to `LowercaseRegionNameIsKept`.
- **Decision 6:** `RH7302RegionsShouldStartWithAUpperCaseLetterFormatterTests` is removed; the README column test passes again.
- `VerifyRegionNamedAfterLowerCaseTypeMatchesOnlyTheExactName` (RH7401) is tagged SHARED-REGGROUP-002, with a summary that states the rule; no new test for that example.
- `AnalysisCostVerifier` takes an optional `readsSymbols`, because RH7302 and RH7311 register syntax-node actions, which its syntax-only analysis does not run. Its present callers keep their behavior. `CostTestCategoryTests` lists the new class.
- **Left as they are:** `IdempotencyTests` (compares two passes, no expected name), `ReihitsuFormatterTests` and the node-level tests (FMT-PIPE-028, already lower-case), `NoElasticPhaseOutputTests` (the region phase still changes its input, through the spaces), RH7104, RH7105, RH7304, RH3005 (their fixes do not run the region phase), and the refusal tests with lower-case regions.

## Not covered, and why

- FMT-REGION-008, upper-case and digit-led names: pinned by `AlreadyUppercaseNoChange` and `DescriptionStartingWithDigitIsKept`.
- A region in an extension block: C# allows the block only in a static class, which has no base type or interface that could prescribe a name.
- Severity of the grouping rules: every test runs the rule alone, without them.
- CRLF for the analyzer tests: no layout is involved, and the description is read by the code the existing LF and CRLF tests cover. All formatter tests run under both.
- RH7406, RH7407, RH7408 for decision 10: the set is collected in `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase.OnTypeDeclaration`, through the one call of the private `GetOverrideRegionNames`; the subclasses only supply `IsRelevantNonOverrideMember`. If the implementer gives a subclass its own set, this proof ends.
- Cost with many `partial` parts of one type: not covered. RH7405-RH7408 already walk all members once per part today.
- FC-004 to FC-006, FC-010 to FC-012, FC-019 to FC-022, FC-038 to FC-043: no token or trivia is moved or joined, and no shape is declared unsupported.
- Comments of `RegionNamingRewriter` that name the capitalization (FC-031) are production code, for the implementer.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Region|FullyQualifiedName~TabReplacement|FullyQualifiedName~InactiveDirectiveColumn|FullyQualifiedName~PhaseLineEndingOwnership|FullyQualifiedName~IdempotencyTests|FullyQualifiedName~NoElasticPhaseOutput"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7302|FullyQualifiedName~RH7306|FullyQualifiedName~RH7307|FullyQualifiedName~RH7308|FullyQualifiedName~RH7311|FullyQualifiedName~RH7401|FullyQualifiedName~RH7405|FullyQualifiedName~RH7301|FullyQualifiedName~AnalyzerPackageMetadataTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionNameAnalysisCostTests"
scripts/test.sh --project architecture
```

Results now: formatter 29 of 440 fail, analyzer 60 of 272 fail (rows counted one by one; `AnalyzerPackageMetadataTests` run separately, 8 of 8 pass), cost 1 of 2 fails, architecture 367 of 367 pass.

## Follow-up candidates

_None._

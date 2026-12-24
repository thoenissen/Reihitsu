Role: test implementer
Commit: 1aa6647
Verdict: tests written

## Tests

The run of the 11 changed classes: 477 tests, 460 green, 17 red (the three known tests and 14 results below). Every red one fails on the number or the place of the diagnostics, none on a compile error. Architecture: 367 passed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7308 `RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType` (unchanged) | RH7308-004, SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | `Verify` | red |
| RH7402 `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` (unchanged) | SHARED-TYPEREGION-006 | `Verify` | red |
| RH7405 `OverrideRegionInTheHeaderIsARegionOfTheType` (unchanged) | SHARED-TYPEREGION-006 | `Verify` | red |
| RH7311 `RegionNestedInARegionThatStartsInTheHeaderIsNotComparedWithTheRegionBehind` — flipped; was `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` | SHARED-TYPEREGION-006, example `D` | `Verify` | red |
| RH7311 `RegionThatStartsInTheHeaderIsComparedWithTheRegionBehind` | SHARED-TYPEREGION-006, example `C` | `Verify` | red |
| RH7311 `UnclosedRegionInTheHeaderDoesNotEncloseTheRegionsOfTheType` | SHARED-TYPEREGION-006 | `Verify`, compiler diagnostics off | green |
| RH7308 `MemberInARegionThatStartsInTheHeaderIsJudgedOnlyWhenTheRegionEndsInTheBody` | SHARED-TYPEREGION-006, example | `Verify` | red |
| RH7308 `RegionThatStartsAnywhereInTheHeaderJudgesTheMembersInFrontOfItsEnd` (6 places in the header; a member behind the end is not judged) | SHARED-TYPEREGION-006 | `Verify` | red (6) |
| RH7308 `InnermostRegionJudgesAMemberInsideARegionThatStartsInTheHeader` | SHARED-TYPEREGION-006 | `Verify` | red |
| RH7308 `RegionWithADirectiveInAHeaderAndOneInAnotherDeclarationJudgesNoMember` | SHARED-TYPEREGION-006 | `Verify` | green |
| RH7402 `OverrideInARegionThatStartsInTheHeaderIsReportedOnlyWhenTheRegionEndsBehindTheType` | SHARED-TYPEREGION-006, example | `Verify` | red |
| RH7406 `NonOverrideInARegionThatStartsInTheHeaderIsReportedOnlyWhenTheRegionEndsInTheBody` | SHARED-TYPEREGION-006, example | `Verify` | red |
| RH7401 `PartOfAPartialOverrideInARegionThatStartsInTheHeaderLiesInThatRegion` | SHARED-TYPEREGION-006, SHARED-DIAG-012 | `Verify` | red |
| RH7405 `PartOfAPartialMethodInAnOverrideRegionThatStartsInTheHeaderIsReported` | SHARED-TYPEREGION-006, SHARED-DIAG-012 | `Verify` | red |
| RH7309 `RegionBehindAnInterfaceRegionThatStartsInTheHeaderIsNotReported` | SHARED-TYPEREGION-006, example | `Verify` | green |
| RH7102, RH7103, RH7109 `MembersOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` | SHARED-TYPEREGION-006, SHARED-ORDER-004 | `VerifyNoCodeFixIsOffered` | green |
| RH7110 `MembersOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` | SHARED-TYPEREGION-006, example | `Verify` | green |

The green tests hold the side the repair must not move: they go red if the region counts for every caller of `GetTopLevelRegions`, if an unclosed `#region` in the header counts, or if one directive in another declaration does. That is read from the code, not run with a changed one.

Both `MembersShouldBeGroupedByRegionsAnalyzerBase` and `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` read the regions of a partial member's other part in a second call; the two tests with a `partial` member cover it.

## Scenarios (bug fix)

_None: the three red tests on the merged tree are the reproduction._

## Not covered, and why

- **Already pinned.** RH7305 and RH7305A do not count the region: `RegionThatStartsInTheHeaderOfTheTypeIsNoRegionOfTheType` in both classes. A region the pair encloses is judged as if the pair were not there: RH7309 `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared`. A region that ends behind the type does not enclose the regions of the type: one test each for RH7305, RH7308, RH7309, RH7311, RH7401, and RH7110. RH7302's reading of the header: `RegionsInTheHeaderOfTheTypeBelongToTheType`. These rules' outputs do not change.
- **RH7403, RH7404, RH7409–RH7412, RH7407, RH7408.** `rg "GetTypeRegions" src/Reihitsu.Analyzer` finds the calls only in `MembersShouldBeGroupedByRegionsAnalyzerBase` (RH7401–RH7404, RH7409–RH7412), `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` (RH7405–RH7408), and RH7308, in private methods no rule overrides. If the repair moves the choice into the single rules, each of them needs its own test.
- **Type kinds.** `GetTypeRegions` takes every `TypeDeclarationSyntax` on one path.
- **The four shapes of decision 32.** No test, as decided.
- **Line endings, comments in gaps, formatter.** The repair writes no text and reads no line; the fixes of RH7102, RH7103, RH7109, and RH7309 keep their input.

The unclosed `#region` in the header has no sentence of its own: SHARED-TYPEREGION-006 lets one enclose what is behind it only between declarations inside the braces, and the exception for the header names a pair. The spec author reads it the same way.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzerTests.|FullyQualifiedName~RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests.|FullyQualifiedName~RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzerTests.|FullyQualifiedName~RH7401OverrideMethodsShouldBeGroupedByBaseTypeRegionsAnalyzerTests.|FullyQualifiedName~RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzerTests.|FullyQualifiedName~RH7405NonOverrideMethodsShouldNotBePlacedInOverrideRegionsAnalyzerTests.|FullyQualifiedName~RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzerTests.|FullyQualifiedName~RH7102ConstantsMustAppearBeforeFieldsAnalyzerTests.|FullyQualifiedName~RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzerTests.|FullyQualifiedName~RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests.|FullyQualifiedName~RH7110MembersMustBeOrderedByAccessibilityAnalyzerTests."
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

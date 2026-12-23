Role: test implementer
Commit: 0cb4f2a
Verdict: tests written

Repair round 1. No intended fix or hoped-for verdict was in my prompt; the short maintainer replies in the launch context were not used. Expected values come from the specs, answers 7 and 8, and decisions 14 to 16; no patched code was run.

## Tests

"Red" fails now because of the difference to build: extra diagnostics of the rule under test, one missing diagnostic for `RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType`, and both kinds for the three `RegionInAHeaderIsJudgedByTheTypeOfThatHeader` tests and `ExcludedRegionInTheHeaderOfATypeBelongsToThatType`. No red test shows a compile error or `AD0001`. "Green" pins a side that must stay.

`RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RegionsInTheHeaderOfTheTypeBelongToTheType` (seven places, attribute list to `{`) | SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | Verify | red |
| `RegionInAHeaderIsJudgedByTheTypeOfThatHeader` (spec example, plus a nested enum) | SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | Verify | red |
| `RegionInFrontOfTheTrailingSemicolonBelongsToTheType` (decision 15) | SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | Verify | red |
| `CompiledRegionAroundAnExcludedBranchNamedAfterABaseTypeOrInterfaceIsNotReported` (spec example) | RH7302-006, SHARED-REGGROUP-008 | Verify | red |
| `CompiledRegionAroundACompiledBranchIsJudgedByTheMembers` (same source, `FEATURE` defined) | SHARED-REGGROUP-007, SHARED-REGGROUP-008 | VerifyWithPreprocessorSymbols | green |
| `KindContentAndPlaceOfTheEnclosedExcludedBranchDoNotMatter` (12 rows; decision 16) | SHARED-REGGROUP-008 | Verify | red |
| `CompiledRegionWithoutAnExcludedBranchInsideIsReported` (4 rows) | SHARED-REGGROUP-008 | Verify | green |
| `ExcludedBranchNextToOrAroundTheRegionDoesNotCount` | SHARED-REGGROUP-008 | Verify | green |
| `InheritedTypesCountForARegionAroundAnExcludedBranchWhereverItLies` (class, interface, member body, header) | SHARED-REGGROUP-008, SHARED-TYPEREGION-006 | Verify | red |
| `RegionAroundAnExcludedBranchWithAnotherNameOrInAnotherTypeIsReported` | SHARED-REGGROUP-008 | Verify | green |
| `ExcludedRegionInTheHeaderOfATypeBelongsToThatType` | SHARED-REGGROUP-008, SHARED-TYPEREGION-006 | Verify | red |

Other classes:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7306, RH7307 `CompiledRegionAroundAnExcludedBranchNamedAfterABaseTypeIsNotReported` (both directives) | RH7306-005; RH7307-003; both SHARED-REGGROUP-008 | Verify | red |
| RH7306 `DirectivesAroundAnExcludedBranchAreJudgedByTheirOwnDescription` | RH7306-005, SHARED-REGGROUP-008 | Verify | red |
| RH7306, RH7307 `RegionInAHeaderIsJudgedByTheTypeOfThatHeader` | RH7306-005; RH7307-003; both SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | Verify | red |
| RH7308 `RegionWithAPrescribedNameInTheHeaderIsNotChecked` (spec example) | RH7308-004, SHARED-TYPEREGION-006 | Verify | red |
| RH7308 `RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType` | RH7308-004, SHARED-REGGROUP-007, SHARED-TYPEREGION-006 | Verify | red |
| RH7308 `RegionAroundAnExcludedOverrideIsChecked` (spec example) | RH7308-004, SHARED-REGGROUP-008 | Verify | green |
| RH7311 `NameOfARegionAroundAnExcludedBranchCountsAsPrescribed` (spec example) | RH7311-004, SHARED-REGGROUP-008 | Verify | red |
| RH7311 `ExactRepeatAndOtherNamesAroundAnExcludedBranchAreReported` | RH7311-004, SHARED-REGGROUP-008 | Verify | red |
| RH7311 `ExcludedBranchInOneRegionDoesNotCountForAnotherRegionWithTheSameName` | RH7311-004, SHARED-REGGROUP-008 | Verify | green |
| RH7311 `PrescribedNameInTheHeaderIsNotCompared` (spec example) | RH7311-004, SHARED-TYPEREGION-006 | Verify | red |
| `RegionNameAnalysisCostTests.ManyRegionsAroundAnExcludedBranchAreAnalyzedInLinearTime`, `.ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime`, `.ManyRegionsAroundAnExcludedBranchAreComparedInLinearTime` | FC-046 | AnalysisCostVerifier | red, on the diagnostic count; the time ratio is not measured until the rules change |

One input whose output changes and that the change doc does not show: for a region `Event` in the header of a nested type that overrides nothing, inside a type that overrides a member of `Event`, RH7308 reports nothing today and reports the member after the change. It follows from answer 8 (the region belongs to the nested type).

## Header regions of the rules that keep their diagnostics

No test had a region in a type's header. These are new and all green on the head:

| Rules | Test | Tag | Reach |
|---|---|---|---|
| RH7401-RH7404, RH7409-RH7412 | RH7402 `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` (spec example) | SHARED-TYPEREGION-006 | all eight derive from `MembersShouldBeGroupedByRegionsAnalyzerBase`, which finds the regions with `RegionDirectiveUtilities.GetTypeRegions` |
| RH7405-RH7408 | RH7405 `OverrideRegionInTheHeaderIsARegionOfTheType` | SHARED-TYPEREGION-006 | all four derive from `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase`, same call |
| RH7305 | `RegionThatOpensInTheHeaderOrganizesTheType` | none | characterizes today's output |
| RH7309 | `RegionThatOpensInTheHeaderIsComparedWithTheRegionsOfTheType` (analyzer only) | none | characterizes today's output |

The last two carry no tag because SHARED-TYPEREGION-006 says "braces" for these rules (follow-up candidate in `00-lead.md`). They pin decision 14, that the span of the shared helper stays.

## Existing tests changed

- `RegionsOutsideTheBracesOfTheTypeAreReported` (RH7302) is replaced by `RegionsInFrontOfAndBehindTheTypeAreReported` (SHARED-REGGROUP-007, SHARED-TYPEREGION-006; green): in front of an attribute list, behind `}`, and behind a trailing `;`. Its two header regions moved to `RegionsInTheHeaderOfTheTypeBelongToTheType`, with the expected value of answer 8.
- No other expected value changes: apart from that test, every existing test of the classes run below passes and agrees with the spec.

## Not covered, and why

- Change doc 5 (nested type excluded as a whole) and the region `D` of SHARED-REGGROUP-008: pinned by `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt` and `OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode`.
- RH7305A: it finds its regions through the same helper as RH7305; the helper's span is what the tests pin. RH7110 and the other ordering rules: outside the run, no test added.
- RH7309's code fix on a region in a header: a follow-up candidate, not tested.
- A pair that crosses a branch boundary: does not compile (12-spec-author.md).
- CRLF: no layout is involved in the analyzer tests; the cost tests count the diagnostics under LF and CRLF.
- FC-004 to FC-012, FC-019, FC-021, FC-022, FC-038 to FC-043: nothing is moved or rewritten, and no shape is declared unsupported.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7302|FullyQualifiedName~RH7306|FullyQualifiedName~RH7307|FullyQualifiedName~RH7308|FullyQualifiedName~RH7311|FullyQualifiedName~RH7402|FullyQualifiedName~RH7405|FullyQualifiedName~RH7305|FullyQualifiedName~RH7309"
scripts/test.sh --project cost --filter "FullyQualifiedName~RegionNameAnalysisCostTests"
scripts/test.sh --project architecture
```

Results now: analyzer 28 of 465 fail, cost 3 of 5 fail, architecture 367 of 367 pass.

## Follow-up candidates

_None._

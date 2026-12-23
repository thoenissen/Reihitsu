Role: test implementer
Commit: 512417a
Verdict: tests written

The disputed tests are corrected, 11 data rows and tests are new, and every focused test passes: 328 analyzer, 4 cost, 367 architecture, 0 failed.

Classes are in `tests/Reihitsu.Analyzer.Test/Formatting/`: *Placement* and *TopLevel* are the two `RH7303…` classes of `05-test-implementer.md`, *RH7310* is `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Placement `RegionThatEndsDirectlyBehindItsElementIsReportedAndRemoved`, the 4 disputed rows (corrected) | SHARED-TYPEREGION-007, RH7303-001, RH7303-004 | `Verify`, `ApplyCodeFixAsync`, LF, CRLF | passes |
| `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests.GetFixAllScenario` (corrected) | – | `BatchCodeFixTestsBase` | passes |
| `RegionDirectivePlacementCostTests.RegionsInManyMembersAreJudgedInLinearTime` (corrected) | FC-046 | `AnalysisCostVerifier` | passes |
| RH7310 `FixAllRemovesTwoEmptyRegionsAtTheEndOfTheFileInOneApplication` (4 rows: with and without a blank line between the regions and a line break at the end) | RH7310-004, SHARED-FIX-002, SHARED-FIX-007 | `Verify` with one Fix All iteration, LF, CRLF | passes |
| Placement `EndRegionThatNoRegionOpensInsideAnElementIsReportedWithoutAFix` (4 rows: block body, expression body, parameter list, header) | RH7303-001, RH7303-005, SHARED-TYPEREGION-005 | `VerifyNoCodeFixIsOffered`, LF, CRLF | passes |
| Placement `EndRegionThatNoRegionOpensBetweenTwoMembersIsNotReported` | RH7303-002, SHARED-TYPEREGION-005; FC-003 | `Verify` | passes |
| Placement `EndRegionInABranchWhoseRegionStandsOutsideTheBranchIsReportedWithoutAFix` (2 rows: compiled and excluded branch) | RH7303-001, RH7303-005 | `VerifyNoCodeFixIsOffered`, LF, CRLF | passes |

RH7303-005 is also tagged now on Placement `RegionWithoutAnEndRegionInAnExpressionBodyIsReportedWithoutAFix` and TopLevel `DirectiveWithoutAPartnerInFrontOfATokenOfAStatementIsReportedWithoutAFix`, since its amended text states the directive without a partner.

### How the disputed values were derived again

- **The four rows**: the input now has no blank line in front of the closing brace, so RH7303-004 leaves every line but the two directives as written, which is what the test proves. The blank line at the end of a body stays pinned by `CodeFixRemovesTheBlankLinesTheRemovalLeavesDoubledOrAtTheEdgesOfABody`.
- **RH7309**: the message text names the region, and both regions are called `Methods`. The places and the fixed source are unchanged.
- **Cost**: each member has its own name; sizes, the number of diagnostics, and the bound are unchanged.

### The new tests can fail

They were written after the implementation, so they were run once against changed production code in a throwaway worktree (removed again). All 11 failures had the expected reason:

- RH7310 with the batch fixer: the 4 Fix All rows fail, a line break stays at the end of the file.
- RH7303 without the report of an `#endregion` that no `#region` opens: the 4 rows, the 2 `#if` rows, and the existing TopLevel row "#endregion inside a statement" fail with the missing diagnostic.

`EndRegionThatNoRegionOpensBetweenTwoMembersIsNotReported` guards the other side of the condition and was not seen failing.

## Not covered, and why

- **Whether the corrected cost test catches a quadratic analyzer**: not shown. The run with the pairing repeated per diagnostic was stopped by a limit of 400 seconds before it gave a result.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7303|FullyQualifiedName~RH7309RegionsShouldFollowCategoryOrderRegionDirective|FullyQualifiedName~RH7310"
scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RegionDirectivePlacementCost"
scripts/test.sh --configuration Debug --project architecture
```

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.

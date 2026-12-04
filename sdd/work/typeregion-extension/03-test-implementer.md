Role: test implementer
Commit: 0ef32f0
Verdict: tests written

Lane tests, spec for existing behavior (thoenissen/Reihitsu#2073). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Every test below passes on the unchanged production code (`git diff 0ef32f0 -- src/` is empty). Expected values come from the SHARED-TYPEREGION-005/006 examples at 57e542c and the rule specs RH7303/RH7304/RH7305A/RH7308/RH7310, not from the code. To check that the tests can fail, I added a `{|RH7311:…|}` marker to the block's `#region Extensions` in `RegionAroundAnExtensionBlockIsNotComparedWithTheRegionOfTheBlock`. The test failed with `expected "1" actual "0"`, and I reverted the change.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzerTests.RegionOfAnExtensionBlockIsNotATopLevelRegionOfTheContainingType` (P1, the issue's covering test, spec example) | SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7311…Tests.RegionAroundAnExtensionBlockIsNotComparedWithTheRegionOfTheBlock` (P2, nesting axis: a type region around the block) | SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7311…Tests.RegionsOfTwoExtensionBlocksAreNotCompared` (P3) | SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7305TypesShouldBeOrganizedWithRegionsAnalyzerTests.TypeWhoseOnlyRegionLiesInsideAnExtensionBlockIsReported` (P4, spec example) | SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7305…Tests.TypeWithARegionAroundItsExtensionBlockIsNotReported` (P5, spec example) | SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7305ATypesShouldBeOrganizedWithRegionsForMultipleKindsAnalyzerTests.ExtensionBlockWithOnlyItsOwnRegionIsOutsideTheRegionsOfTheType` (P7) | RH7305A-001, SHARED-TYPEREGION-006 | `Verify(source)` | pass |
| `RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzerTests.MethodInARegionOfAnExtensionBlockIsNotJudged` (P8) | RH7308-001 | `Verify(source)` | pass |
| `RH7308…Tests.MethodOfAnExtensionBlockIsNotJudgedByTheRegionOfTheContainingType` (P9) | RH7308-001, SHARED-TYPEREGION-002 | `Verify(source)` | pass |
| `RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests.RegionDirectivesBetweenDeclarationsAreNotReported` (P10). This existing test is the spec's negative example. I extended it with the spec's new `static class X` and its regioned extension block, and widened its summary. Tags unchanged | RH7303-002, SHARED-TYPEREGION-005 | `Verify(source)` | pass |
| `RH7303…Tests.RegionDirectivesInAMethodBodyOfAnExtensionBlockAreReported` (P11, the other side of the 005 condition, with the code fix) | RH7303-001, SHARED-TYPEREGION-005 | `Verify(source, fixedSource)` | pass |
| `RH7304RegionDirectivesMustUseConsistentIndentationAnalyzerTests.MisindentedRegionDirectiveInAnExtensionBlockIsReportedAndFixed` (P12; DataRow LF and CRLF) | RH7304-001, SHARED-TYPEREGION-005 | `VerifyCodeFixWithEndOfLine` | pass (2 rows) |
| `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.EmptyRegionInAnExtensionBlockIsReportedAndRemoved` (P13; DataRow LF and CRLF) | RH7310-001, SHARED-TYPEREGION-005 | `VerifyCodeFixWithEndOfLine` | pass (2 rows) |
| `Formatter.Formatting.RH7304RegionDirectivesMustUseConsistentIndentationFormatterTests.VerifyFormatterAlignsRegionDirectivesInAnExtensionBlock` (formatter counterpart of P12, FC-013; second pass; LF and CRLF) | RH7304-001, SHARED-TYPEREGION-005 | `FormatterTestsBase.VerifyFormatter(source, fixedSource)` | pass |
| `Formatter.Formatting.RH7304…FormatterTests.VerifyFormatterKeepsAlignedRegionDirectivesInAnExtensionBlock` (valid code stays untouched) | RH7304-001, SHARED-TYPEREGION-005 | `FormatterTestsBase.VerifyFormatter(source)` | pass |
| `Reihitsu.Core.Test.RegionDirectiveUtilitiesTests.GetTopLevelRegionsExcludesTheRegionsOfANestedExtensionBlock`. Sibling of the nested-enum test. The type has a region around the block and a same-named region inside it. Asserts the source parses without diagnostics | SHARED-TYPEREGION-006 | direct call | pass |
| `Reihitsu.Core.Test.RegionDirectiveUtilitiesTests.GetOwningTypeDeclarationReturnsTheExtensionBlockForARegionAmongItsMembers`. A directive in the leading trivia of `extension` belongs to the class, and a directive among the block's members belongs to the block | SHARED-TYPEREGION-006 | direct call | pass |

## Scenarios (bug fix)
_N/A._ This lane is a spec for existing behavior, with no reproduction.

## Not covered, and why
- **P6** (RH7305: a block without a region, nothing around it). I left it out. P4 already shows that the block is a counted member outside every top-level region, and P6 differs only in having no region inside the block. That changes nothing the containing type's top-level regions depend on.
- **P14** (an ordering rule: a block region does not split the containing type). It is already pinned by `RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests.RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType`. The SHARED-ORDER-004 rewording changes no value.
- **P15/P16** (pairs that cross the block's boundary). These are outside every requirement, because SHARED-TYPEREGION-006's precondition excludes them. The skeptic advised against pinning them.
- **RH7309 and RH74xx**. No caller can reach these cells: an extension block compiles only in a top-level, non-generic, static class with no base list. The skeptic confirmed this with CS9283 and CS0714.
- **Existing tests whose asserted output changes**. None. The spec diff changes no output. I searched the test projects (`rg "extension\("` together with each region rule ID, and `rg "SHARED-TYPEREGION-00[256]|SHARED-ORDER-004"`). The only existing test that holds a changed spec example is `RegionDirectivesBetweenDeclarationsAreNotReported`, and I extended it as listed above.
- **Failure classes**:
  - Applied: FC-003 (P10/P11 cover both sides of the 005 condition; P2/P5 put the type's region around the block, P4/P1 put the regions inside it), FC-016/FC-027 (the extension block as a sibling owner next to nested types and enums, at both nesting positions), FC-013 (the RH7304 formatter parity tests), and FC-017/FC-010 (the code-fix and formatter tests compare exact output under LF and CRLF, and the formatter runs a second pass).
  - FC-007/FC-008: the RH7303, RH7304, and RH7310 fixes are verified through `Verify`/`VerifyCodeFixWithEndOfLine`, which re-analyze the fixed state. Fix All gets no new test, because the fixes are unchanged and no instance shape is new to them.
  - The rest cannot reach this run: no production code, rewrite, gap, rename, literal, or unsupported shape changes (FC-001/002/004–006/009/011/012/014/015/018–026/028–044).
- **Matrices**: *Parents of the handled node* is covered as listed under FC-016/FC-027. The single-line form is not a real axis, because a region directive always occupies its own line. The other matrices (removed token, trivia in a gap, documentation-comment ownership, elastic trivia, picking the last element) do not apply, because the change rewrites nothing.

## Commands
```shell
scripts/test.sh --project analyzer --filter "Name=RegionOfAnExtensionBlockIsNotATopLevelRegionOfTheContainingType|Name=RegionAroundAnExtensionBlockIsNotComparedWithTheRegionOfTheBlock|Name=RegionsOfTwoExtensionBlocksAreNotCompared|Name=TypeWhoseOnlyRegionLiesInsideAnExtensionBlockIsReported|Name=TypeWithARegionAroundItsExtensionBlockIsNotReported|Name=ExtensionBlockWithOnlyItsOwnRegionIsOutsideTheRegionsOfTheType|Name=MethodInARegionOfAnExtensionBlockIsNotJudged|Name=MethodOfAnExtensionBlockIsNotJudgedByTheRegionOfTheContainingType|Name=RegionDirectivesInAMethodBodyOfAnExtensionBlockAreReported|Name=RegionDirectivesBetweenDeclarationsAreNotReported|Name~MisindentedRegionDirectiveInAnExtensionBlockIsReportedAndFixed|Name~EmptyRegionInAnExtensionBlockIsReportedAndRemoved|Name=VerifyFormatterAlignsRegionDirectivesInAnExtensionBlock|Name=VerifyFormatterKeepsAlignedRegionDirectivesInAnExtensionBlock"
scripts/test.sh --project core --filter "Name~ExtensionBlock"
```
Results: analyzer 16 passed (12 plus the 2 DataRow tests with 2 rows each), core 2 passed, and `scripts/test.sh --project architecture` 282 passed. `scripts/format.sh` over the changed files reported `Formatted 0 of 9 file(s)`.

## Follow-up candidates
_None._ P3 and P8 pin reading B of the spec author's dropped candidate: a block's own outline is not checked. This matches *Decisions taken* #1.

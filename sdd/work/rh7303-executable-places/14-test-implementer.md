Role: test implementer
Commit: 862605e
Verdict: tests written

Repair round 1, decision 24 of `00-lead.md`: change 23 is pinned inside a type and inside a method body. 15 new data rows in 3 methods, each under LF and CRLF, all pass. No production code changed.

Classes are in `tests/Reihitsu.Analyzer.Test/Formatting/`: *Placement* is `RH7303DoNotPlaceRegionsWithinElementsPlacementTests`, *RH7310* is `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7310 `FixAllRemovesTwoEmptyRegionsInsideATypeInOneApplication` (8 rows: end of the body ×3, start ×2, between two members ×3) | RH7310-004, SHARED-FIX-002, SHARED-FIX-007 | `Verify` with one Fix All iteration, LF, CRLF | passes |
| Placement `FixAllRemovesTwoRegionsInAMethodBodyInOneApplication` (5 rows: nested around the body ×2, nested between statements, the second directly below the first, two empty ones at the end) | RH7303-004, SHARED-FIX-002, SHARED-FIX-007 | same | passes |
| Placement `FixAllRemovesTwoRegionsInsideAMemberOfATypeInOneApplication` (2 rows: nested in an accessor list; nested in an expression body and ending behind it, at the end of the type) | RH7303-004, SHARED-FIX-002, SHARED-FIX-007 | same | passes |

`Verify` also applies the single fixes one after another and compares them with the same expected text, so each row checks the equality SHARED-FIX-002 demands.

### The new tests can fail

They were written after the implementation, so they ran once in a throwaway worktree (removed) with `WellKnownFixAllProviders.BatchFixer`, the provider of `main`, in both code fixes. 12 of the 15 rows failed, all in the Fix All step: 11 on a differing text, and the two empty regions in a method body on a second iteration needed. All 7 RH7303 rows are among them. Three RH7310 rows passed there too and guard the stable side: start of the body with a blank line between the regions, and between two members with a blank line between the regions, with and without blank lines around them.

### One expected value was corrected before the commit

Row "Between two members, blank line only between the regions" (`_a`, region, blank line, region, `_b`): the first draft expected no blank line and failed in the single-fix step. The draft misread RH7310-004: the line below the first `#endregion` is a `#region`, not a member, so SHARED-FIX-007 applies and its single blank line stays. In document order, which SHARED-FIX-002 names, one blank line remains, and Fix All gives the same.

## Not covered, and why

- **RH7310 inside a method body**: the rule does not report there (RH7310-002); `RegionsWithContentOrInsideExecutableCodeAreNotReported` pins it.
- **RH7310 with nested regions**: the outer region is reported only once the inner one is gone, so it is outside one application; `VerifyNestedEmptyRegionsAreRemoved` pins it.
- **RH7303 between the members of a type**: not reported (RH7303-002). Inside a type it reports only within a member or a header.
- **The end of the file**: pinned by `FixAllRemovesTwoEmptyRegionsAtTheEndOfTheFileInOneApplication`.
- **Comments next to the regions**: change 23 does not reach them; the RH7303-006 and RH7310-005 tests pin them.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303|FullyQualifiedName~RH7310"
scripts/test.sh --project architecture
```

Results: 322 passed, 0 failed; 367 passed, 0 failed. The architecture run preceded the correction of one expected value and one summary line. Both test files are formatted with `scripts/format.sh`; the Release build has 0 warnings.

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.

Role: test implementer
Commit: 08c8d50
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the change asked (decision 5 of `00-lead.md`), and I re-derived the test from SHARED-ORDER-003/004, not from the implementer's suggestions or the code.

Correction round for decision 5. The disputed test `StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed` was my defect. Its `#region Members` was leading trivia of `Twice`, the target. SHARED-ORDER-003 says the crossed span starts at the target's first trivia, so the directive lay in the crossed span and its `#endregion` lay outside it. SHARED-ORDER-004, last sentence, then forbids the fix. I split the case into the two sides of that condition (FC-003):

- **Same region, fix offered:** I kept the test's name and purpose ("same region → reported and fixed"). A leading `public static int One() => 1;` now opens the region, so `#region` is in `One`'s leading trivia and outside the crossed span (`Twice` … `Zero`). The fix moves `Zero` behind `One` and in front of `Twice`, inside the region.
- **Same region, no fix (new test):** the original shape, now asserted through `VerifyNoCodeFixIsOffered`: the diagnostic is reported (RH7103-004, the members share the top-level region) and no fix is offered (SHARED-ORDER-004).

No other test has the same defect. Every other RH7103 fix test with a region (`RegionOfTheContainingTypeAroundTheExtensionBlockDoesNotSplitItsMembers`) has the `#region` in the leading trivia of the extension block, not in any member's trivia, so it lies in neither span. RH7110 offers no fix.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7103…ExtensionBlockTests.StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed` (changed) | SHARED-ORDER-004, RH7103-004, RH7103-010; FC-003 | `Verify(source, fixed)` | passes |
| `RH7103…ExtensionBlockTests.StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedWithoutFixWhenTheRegionOpensInFrontOfTheTarget` (new) | SHARED-ORDER-004, RH7103-004, RH7103-010; FC-003, FC-020 | `VerifyNoCodeFixIsOffered` | passes |

## Scenarios (bug fix)
_N/A — behavior change._

## Not covered, and why
- **CRLF for the two region tests:** LF only, as in 05. The move and its region guard are shared with classes (`MoveRangeContainsDirectives`), and the class CRLF tests pin the line-ending cell.
- Everything else stands as in `05-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~ExtensionBlockTests"
# Passed!  - Failed: 0, Passed: 38, Total: 38
```

## Follow-up candidates
_None new._ The two in `00-lead.md` stand.

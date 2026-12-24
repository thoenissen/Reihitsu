Role: test implementer
Commit: 788e0f5
Verdict: tests written

Both tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests.cs`. No production code, spec, or existing test changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixReordersTheRegionsBehindTheEndOfARegionThatStartsInTheHeader` (LF, CRLF): the issue's own input, FC-034 | RH7309-004, RH7309-005, SHARED-TYPEREGION-006 | `VerifyCodeFixWithEndOfLine` | pass |
| `CodeFixReordersTheRegionsInsideARegionThatStartsInTheHeaderAndEndsBehindThemAll` (LF, CRLF): the same types, the header region's `#endregion` behind the last block | RH7309-004, RH7309-005, SHARED-TYPEREGION-006 | `VerifyCodeFixWithEndOfLine` | pass |

The expected texts follow from RH7309-004: `Fields` (custom) comes before `B` (base type), and the code in front of the first and behind the last block stays in place. RH7309-005 does not withhold the fix, because neither directive of the header region stands between the two blocks. The markup expects one diagnostic, on `#region Fields`, so the tests also fail when the header region is counted.

**Can they fail?** In an extracted copy, the fix was withheld when a region starts in the header and ends in the body (option A of the issue). Exactly the four new rows failed, because no fix was offered; the 22 existing tests stayed green, as the skeptic observed.

## Scenarios (bug fix)
_N/A._ (tests lane)

## Not covered, and why
- `#endregion` between two blocks: pinned by `NoCodeFixWhenTheBlocksWouldMoveAcrossARegionDirectiveWhosePartnerStandsElsewhere` (header row) and `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared`.
- `#endregion` behind the type, and Fix All over several diagnostics in one document: pinned by `GetFixAllScenario`.
- The header region itself is not counted, and valid code is not reported: pinned by `RegionBehindAnInterfaceRegionThatStartsInTheHeaderIsNotReported`.
- `#endregion` inside a member or in the header, the other type kinds, and the other header positions: the skeptic ran them and found no code branch that depends on them. Not run again.
- *Matrices for every change*: none applies, because no fix, rule, or phase changes. The remaining failure classes need a production change to reach.
- Formatter tests: the fix does not call the formatter, and the formatter refuses a region in a type's header (FMT-UNSUP-023).

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests"   # 26 passed
scripts/test.sh --project architecture                                                                                       # 367 passed
```

## Follow-up candidates
_None._

Role: skeptic
Commit: 44a6314
Verdict: proceed

The tests lane is right: the behavior holds, the spec demands it, and no test pins the fix's result for the issue's shape. The scope is one or two test methods in one existing test class.

## Premise

**The defect was real and is gone.** `dotnet format`, the IDE, and Fix All reach the shape through `RH7309RegionsShouldFollowCategoryOrderCodeFixProvider`; the input compiles (`scripts/compile-fixture.sh`: `compiles`).

| Revision | Diagnostics on the issue's input | `scripts/apply-fix.sh RH7309`, LF and CRLF |
|---|---|---|
| 51ea99d, before 31e55b9 (extracted copy) | `#region B` and `#region Fields` | `invalid-result (1 iteration(s))` |
| this branch (production code of 9d4b0ff) | `#region Fields` only, (30,5)-(30,19) | `fixed (1 action(s), 1 iteration(s))` |

After 51ea99d, 31e55b9 (`RH7303: report every region inside an element`) and 9d4b0ff changed `RegionDirectiveUtilities` or the RH7309 fix; the change doc of 31e55b9 describes this change. The issue was filed before both.

**What decides it.** Analyzer and fix both call `RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration)` with `includeHeaderRegions` left at `false`, so `ReadTypeRegions` drops a pair whose `#region` stands in front of the `{`. The remaining blocks are `B` and `Fields`, both behind the `{`, so the fix cannot move the brace.

**The spec demands the output, not only allows it.** SHARED-TYPEREGION-006 names RH7309 among the rules that MUST NOT count the pair. RH7309-004 then demands the reorder of the remaining blocks with the code before the first block kept in place. RH7309-005 withholds only for a lone region directive *between* two consecutive blocks, and here the `#endregion` stands in front of the first one. No spec change is needed.

**The lead's intake claims:**

- The change doc is `Accepted` and records under `Decisions` that the maintainer decided RH7309 does not count such a region. That this is option B of the issue holds, and today's fix is the one option B describes ("reorder only the blocks `B` and `Fields`, leaving `#region IFoo` in place"). The offered fix itself is not named in the decision; it follows from it through RH7309-004.
- 22 tests pass in the class: confirmed (22 of 22; 175 of 175 for all RH7309 classes).
- The descriptions of the named tests are right. The list leaves out `NoCodeFixForALoneRegionDirectiveBetweenTwoRegionsThatNoRegionIsMovedAcross`, which also starts a region in the header; it ends between two blocks, so no fix is offered, and the conclusion stands.
- "No test pins the fix's result for this shape": confirmed by mutation, see *Breaking inputs*.

## Mechanism and candidates

_N/A._ (no bug on this branch)

## Breaking inputs

None fails. Whether the behavior is pinned was checked by changing the production code in an extracted copy and running all RH7309 tests (175):

| Mutation | Result of the existing tests |
|---|---|
| Analyzer and fix pass `includeHeaderRegions: true`, so both count the pair as before | 4 fail, among them `RegionBehindAnInterfaceRegionThatStartsInTheHeaderIsNotReported` |
| Only the fix passes `includeHeaderRegions: true` | 3 fail |
| The issue's option A: the fix is withheld when a region starts in the header and ends in the body | **0 fail** |

So the existing tests already stop the pair from being counted again, but nothing pins that the fix is offered for this shape or what it writes. That is the gap the new test closes; it must assert the fixed text.

Class: where the `#endregion` of a pair that starts in the header stands. Each possible cell was run with the issue's types, with LF and CRLF.

| `#endregion` stands | Result | Existing test |
|---|---|---|
| in the body, in front of the first block (**the issue's input**) | `Fields` reported; `B` and `Fields` swapped | none found — **cover** |
| in the body, behind the last block | the same | none found — **cover**; `CodeFixReordersTheRegionsInsideARegionThatEnclosesThemAll` starts its region in a member, not in the header |
| between two blocks | reported, no fix | `NoCodeFixWhenTheBlocksWouldMoveAcrossARegionDirectiveWhosePartnerStandsElsewhere` (header row), `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` |
| behind the type | reported, swapped | `GetFixAllScenario` |
| inside a block | not possible: directives pair by nesting, so the block's own `#region` is closed first | – |
| inside a member in front of or behind the blocks | reported, swapped | none found; no test needed: both directives lie inside an element, which the common rule of SHARED-TYPEREGION-006 drops without the header case |
| in the header as well | reported, swapped | none found; no test needed, for the same reason |

Further inputs that hold and need no test, because no branch of the code depends on them: the `#region` between `:` and the base list, or between an attribute list and `class`; two regions in the header; the `#endregion` directly behind the `{`; a comment behind the `{`; a header region with a custom name; `struct`, `record`, `record struct`, `union`, `partial class`, and a nested type whose outer type has such a region too. Also run: the `#region` above the type. Totals: 21 fixtures with two line endings each, 40 `fixed`, 2 `no-fix-offered` (the *between two blocks* row), 0 `invalid-result`, 0 `not-converged`.

**Input for the test**, the issue's code unchanged (FC-034), with LF and CRLF (FC-017, FC-033), in `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests`. Requirements: SHARED-TYPEREGION-006, RH7309-004, RH7309-005.

```csharp
interface IFoo
{
    void N();
}

class B
{
    public virtual void M()
    {
    }
}

class C : B, IFoo
#region IFoo
{
    public void N()
    {
    }

    #endregion

    #region B

    public override void M()
    {
    }

    #endregion

    {|RH7309:#region Fields|}

    int _a;

    #endregion
}
```

The expected body of `C`, which follows from RH7309-004 and equals the observed output:

```csharp
class C : B, IFoo
#region IFoo
{
    public void N()
    {
    }

    #endregion

    #region Fields

    int _a;

    #endregion

    #region B

    public override void M()
    {
    }

    #endregion
}
```

For the second cell, the header region's `#endregion` stands behind the last block, with one blank line in front of it, in the input and in the result.

Failure classes that reach the change: FC-004 and FC-020 (hold, as above), and for the test itself FC-017, FC-033, FC-034, and FC-035. No matrix of *Matrices for every change* applies, because no fix or phase changes.

## Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Tests, `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests` | must change: the test above |
| Analyzer RH7309 | must stay |
| Code fix and Fix All of RH7309 | must stay |
| `Reihitsu.Core`, `RegionDirectiveUtilities` | must stay |
| Specs SHARED-TYPEREGION-006, RH7309-004, RH7309-005 | must stay |
| Formatter, CLI | not involved: the formatter refuses a file with a region in a type's header (FMT-UNSUP-023), and this fix does not call the formatter |
| Rule page RH7309 | not involved |

## Refuse option

Withhold the fix for a region that starts in the header and ends in the body (option A of the issue). The class is rare: RH7303 reports its `#region`, and a text search of `src/` found no file that holds it (`thoenissen/Scruffy` was not searched). It would cost a new guard and an exception in RH7309-004, and it would refuse a rewrite that is correct today, so I recommend against it. The chosen change costs no production line.

Another simpler option is no change at all: ask the maintainer to close the issue, because the existing tests already fail when the pair is counted again. I recommend the test instead, because the fix's result is unpinned and the test is small.

## Output questions

_None._ The maintainer's recorded decision and RH7309-004 decide the one output that differs from the issue's *Required output*.

## Internal choices

- One test method with rows, or one method for each of the two uncovered cells: no difference in coverage. I recommend two small methods, and no test beyond the two cells.
- Whether escalation 4 ("its goal contradicts an accepted change doc") applies: the issue's *Required output* contradicts the change doc, but it is the recommended answer to a question the issue itself leaves open, and the "Done when" sentence can be met under the other answer. I recommend going on with `Closes`, and stating the difference in the pull request.

## Issue goals

- *Required output* (no fix for this type, `B` and `Fields` both reported): drop. It contradicts the accepted decision. Carrying it out would change visible output against `main`; dropping it changes none.
- "Offers no fix that moves the `{` of a type for this input, with a regression test": keep. The first part holds, and the test is this run's work.
- "The specification states which regions of such a type RH7309 reads": holds already in SHARED-TYPEREGION-006, whose text and examples name RH7309.

The issue left the ordering rules unrun. With a member behind such a region, RH7102, RH7103, and RH7109 report it and offer no fix, and RH7110 reports it and has no fix. This agrees with SHARED-TYPEREGION-006.

## Architecture findings

_None._ Analyzer and fix read the regions from the same helper with the same argument.

## Follow-up candidates

_None._

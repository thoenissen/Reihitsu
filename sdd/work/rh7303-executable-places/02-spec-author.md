Role: spec author
Commit: 0ef77da
Verdict: change doc written

The change doc (`sdd/changes/2026-12/rh7303-regions-inside-elements.md`, `Draft`) and the full spec diff are written on the answers 1A, 2A, and 3A. Four visible cases are decided by neither an answer nor an unchanged requirement; they are under *Output questions*, and the specs state the recommended option of each. No question blocks the skeptic.

## Changed requirements

- SHARED-TYPEREGION-005 — Inside an element and between declarations — changed (was: inside executable code)
- SHARED-TYPEREGION-006 — The top-level regions of a type declaration — changed; its two preconditions are gone, a pair is left out as a whole
- SHARED-TYPEREGION-007 — A region that ends directly behind the element it starts in — added
- SHARED-TYPEREGION-008 — Regions in a file with top-level statements — added
- RH7303-001, RH7303-002, RH7303-004, RH7303-005 — changed (reach and examples)
- RH7304-001 — clarified by an example; RH7304-005 — changed
- RH7310-001 — clarified by an example; RH7310-002 — changed; RH7310-004 — clarified: a top-level statement is a neighbour like a declaration, as the fix treats it on `main`
- FMT-UNSUP-023 — wording of one sentence of its *Why* only; the formatter does not change
- Non-goals and introductions reworded in RH7303, RH7304, RH7310, RH7311. The rule page RH7303 is updated; no resource text changes.

## What decides each visible change

Numbers are those of the change doc.

| # | Change | Decided by |
|---|---|---|
| 1 | RH7303 inside a member or a header | 1A |
| 2 | RH7303, region ends directly behind its member, the enum comma included | 2A ("no other member in between") |
| 3 | RH7303, only one directive inside a member | 1A, 2A; no fix by RH7303-005 |
| 4 | RH7303, file with top-level statements | 3A |
| 5 | RH7303, region around a type's or namespace's body | **open, question 1**; a region that ends between the type's members: 1A and RH7303-005 |
| 6 | RH7303, region that holds a part of a top-level statement | **open, question 2** |
| 7 | RH7303, inside a using or extern alias directive | **open, question 3** |
| 8 | RH7304 silent for the new places | RH7304-005, whose statement keeps its form, on the places 1A and 2A settle |
| 9 | RH7304 reports a misaligned region in front of the first statement | RH7304-001, on 3A |
| 10 | RH7310 silent for the new places | RH7310-002, on 1A (its table says "reported by RH7303 only") |
| 11 | RH7310 reports an empty region in front of the first statement | RH7310-001, on 3A |
| 12 | RH7311, RH7309 no longer read regions inside initializers | SHARED-TYPEREGION-006, on 1A |
| 13 | RH7305, RH7305A, region starts in the header | SHARED-TYPEREGION-006, on 1A |
| 14 | RH7308, RH74xx, region starts in an expression body and ends behind a later member | SHARED-TYPEREGION-006, on 1A; both readings of question 4 give the same output |
| 15 | RH7305 and the ordering rules, inner region ends directly behind its member | SHARED-TYPEREGION-003 and SHARED-ORDER-004, on 2A |
| 16 | The rules that read a type's regions, inner region crosses a member | **open, question 4** |

## Examples for the tests

SHARED-TYPEREGION-005, -006 (the last four examples), -007, -008; RH7303-001, -002, -004, -005; RH7304-001 and -005 (the last example of each); RH7310-001 (the last example) and -002; and the inputs of the change doc's changes 1 to 16.

Two existing tests assert outputs that 2A changes (block-body row of its table), both in `RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests`:

- `NoCodeFixForRegionsThatReachBetweenDeclarations`: `Work` ends directly behind `N`, so its `#endregion` is reported and the fix is offered. RH7303-005's example now has a field behind `N`.
- `NoCodeFixForARegionInABodyWhoseEndRegionLiesBetweenDeclarations`: the `#endregion` stands directly behind `M`, so both are reported and the fix is offered.

Other test classes were searched for tagged requirements only, not run against the new behavior.

## Examples checked

All `csharp` blocks of the requirements listed above and of the change doc were extracted to a folder outside the repository, with the diagnostic marks removed.

- `scripts/compile-fixture.sh`: 66 files without top-level statements compile. The 14 files with top-level statements — change doc 4, 6, 9, 11; SHARED-TYPEREGION-008; RH7303-002 (second), RH7303-004 (last pair); RH7304-001 (last); RH7310-001 (last) — give only CS8805, because the fixture project builds a library. They are otherwise free of errors.
- `scripts/apply-fix.sh --diagnostics-only` for RH7303, RH7304, RH7305, RH7309, RH7310, RH7311, RH7401, and RH7110 on `main`: the "Before" statements of changes 1 to 16 match. The RH7308 half of change 14 was run on a one-class variant, with `#region Fields` and `N` not an override: `N` is reported.
- `scripts/apply-fix.sh RH7309` on two regions in a field's initializer: the fix swaps the elements on `main`.
- "After" is not built. A throwaway program outside the repository classified the directives by SHARED-TYPEREGION-005, -007, and -008 as written: its lines equal every `{|RH7303:…|}` mark in the specs. Removing the marked lines with the helper the RH7303 fix uses today, `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines`, gives the shown result of changes 1, 2, 5, 6, 7 and of the two new pairs of RH7303-004. The "After" of RH7304, RH7305, RH7308 to RH7311, RH7401, and RH7110 is derived from the requirements, not run.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-TYPEREGION-007 and -008, which have no test yet.

## Output questions

**1 · RH7303 · Do not place regions within elements — a region around the body of a type**

Input:
```csharp
class C
#region Body
{
    int _a;
}
#endregion
```

Before (`main`): not reported.

After, A (recommended): both directives are reported, and the fix gives
```csharp
class C
{
    int _a;
}
```

After, B: only `#region Body` is reported, and no fix is offered.

| Region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| starts in the header of a type, an enum, an extension block, or a namespace, ends directly behind its `}` | not reported | both reported, fix offered | only `#region` reported, no fix |
| starts in the header, ends between the members or in front of the `}` | not reported | only `#region` reported, no fix | only `#region` reported, no fix |
| starts above a type, ends in its header | not reported | only `#endregion` reported, no fix | only `#endregion` reported, no fix |

The rows are complete for a region with exactly one directive in a header.

Why A: the region encloses nothing but the rest of the type it starts in, like a region around a method's body, which is reported with both directives.

(Why it is open: 2A speaks of a region that starts inside a member "with no other member in between"; here the type's own members are in between.)

**2 · RH7303 · Do not place regions within elements — a region that holds only a part of a top-level statement**

Input:
```csharp
using System;

Func<int> f = () =>
    #region Value
    1;
    #endregion

class D
{
}
```

Before (`main`): only `#region Value` is reported, and no fix is offered.

After, A (recommended): both directives are reported, and the fix gives
```csharp
using System;

Func<int> f = () =>
    1;

class D
{
}
```

After, B: only the directive inside the statement is reported, as today, and no fix is offered.

| Region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| starts inside the last statement, ends directly behind it | only `#region` reported | both reported, fix offered | as today |
| starts inside the last statement, ends behind a type | only `#region` reported | both reported, fix offered | as today |
| starts above the usings, ends inside the first statement | only `#endregion` reported | both reported, fix offered | as today |
| both directives inside one statement | both reported, fix offered | both reported, fix offered | both reported, fix offered |

The rows are complete for a region that holds a part of a statement and no whole one.

Why A: a region that holds a whole statement is reported with both directives whatever else it holds, and a part of one is no better a place to start or end a region.

**3 · RH7303 · Do not place regions within elements — a region inside a using directive**

Input:
```csharp
using
    #region Name
    System
    #endregion
    ;
```

Before (`main`): not reported.

After, A (recommended): both directives are reported, and the fix gives
```csharp
using
    System
    ;
```

After, B: not reported, as today.

The same choice holds for `extern alias`. The two are the complete list. A region around whole using directives is not reported under either option, and one inside `[assembly: …]` is reported under both.

Why A: the region groups no directive, and `reihitsu-format` refuses the file, so the user gets a diagnostic at the region to remove.

**4 · RH7305 · Types should be organized with regions — a region around one that crosses a member**

Input:
```csharp
class C
{
    #region Methods

    void M()
    {
        #region Work
    }

    void N()
    {
    }

    #endregion

    void O()
    {
    }

    #endregion
}
```

The compiler pairs the first `#endregion` with `Work` and the last one with `Methods`.

Before (`main`): `C` is reported, because the rule closes `Methods` at the first `#endregion`.

After, A (recommended): `C` is not reported; `Methods` ends at the last `#endregion` and holds all three methods.

After, B: `C` is reported, as today.

| Region inside `Methods` | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| starts in a block body, ends behind the next member | `C` reported | not reported | `C` reported |
| starts in an expression body, ends behind the next member | not reported | not reported | `C` reported |
| starts above a member, ends in its block body | `C` reported | not reported | `C` reported |
| starts between the members of a nested type, ends behind that type | `C` reported | not reported | `C` reported |
| starts in a body, ends directly behind that member | `C` reported | not reported | not reported |

The rows are examples. The other rules that read a type's regions (RH7102, RH7103, RH7109, RH7110, RH7305A, RH7308, RH7309, RH7311, RH7401 to RH7412) take the bounds of `Methods` from the same choice.

Why A: every method lies in `Methods` as the compiler and the editor's outline see it, and B adds a report in the second row where there is none today.

## Internal choices

- **The type rules leave out a pair, not a directive** (from the first handover) is now output question 4, because it changes RH7305's output on existing code. Alternative: keep it as a lead decision; the visible change speaks against it.
- **Two new shared requirements** (-007 for 2A, -008 for 3A) instead of one long SHARED-TYPEREGION-005, since each has its own reason. Alternative: state them in RH7303 only; rejected, because RH7304, RH7310, and the type rules need the same line.
- **The place between a member of an enum and its comma stays between declarations**, as on `main` (`A`, `#endregion`, `,`). The region groups the member, and 1A speaks of the member's own tokens. Alternative: report it, as the formatter refuses it.
- **The rule page RH7303 changes**, because what is reported changes in the normal case; the pages of RH7304, RH7305, RH7308 to RH7311, and RH74xx stay.
- **SHARED-TYPEREGION-006 is not widened to extension blocks**; SHARED-ORDER-004 already applies it to them.

## Follow-up candidates

_None._

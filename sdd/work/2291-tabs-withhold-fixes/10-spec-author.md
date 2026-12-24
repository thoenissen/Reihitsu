Role: spec author
Commit: c28040f; "before" was run on e810b12, the parent of #2462 (31e55b9)
Verdict: spec written (SHARED-TYPEREGION-006 and the change doc of #2462 follow the answer "A as in 2464"; one output question is open and blocks no test)

## Changed requirements

- SHARED-TYPEREGION-006 — The top-level regions of a type declaration — changed. A new paragraph names the one pair the rules treat differently: `#region` in the type's header, `#endregion` between its members. RH7308, RH7311, and RH7401–RH7412 count it; RH7305, RH7305A, RH7309, RH7102, RH7103, RH7109, and RH7110 do not. A region that ends directly behind the type counts for no rule. The contradicting sentence is gone.
- RH7309-005 — clarified: only the sentence that introduces the `Body` example.
- `sdd/changes/2026-12/rh7303-regions-inside-elements.md` — *What*, changes 13 and 14, *Decisions*, and *Alternatives considered* corrected.

`region-name-casing.md`, RH7303-005, SHARED-TYPEREGION-005 and -007, RH7308-004, RH7311-004, SHARED-REGGROUP-007, and the rule pages already agree with the answer and are unchanged.

## What the code does

Run with `scripts/apply-fix.sh --diagnostics-only` on both trees, for each listed rule. "Counts" is a region that starts in the header and ends between the members:

| Rule | e810b12 | this tree | Answer | Code change needed |
|---|---|---|---|---|
| RH7308 | counts | does not | counts | yes |
| RH7311 | counts | does not | counts | yes |
| RH7401–RH7404 | counts | does not | counts | yes |
| RH7405–RH7408 | counts | does not | counts | yes |
| RH7409–RH7412 | counts | does not | counts | yes |
| RH7305, RH7305A | counts | does not | does not | no |
| RH7309 | counts | does not | does not | no |
| RH7102, RH7103, RH7109, RH7110 | counts | does not | does not | no |
| RH7302, RH7306, RH7307 | check the name, prescribed names excepted | the same | the same | no |
| RH7303 | not reported | `#region` reported, no fix | the same | no |

A region that ends directly behind the type counts for no rule on this tree, and RH7303 reports both directives with a fix, as the answer says.

## Examples for the tests

SHARED-TYPEREGION-006: the new examples for RH7402/RH7406/RH7303, RH7308, RH7309, RH7110, and RH7311, and the existing ones for RH7402 and RH7305.

A fourth test asserts the old statement and is green today: `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared` in `RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzerTests`. It expects the second `Methods` region to be reported. With the answer, `Body` counts for RH7311 and encloses the first `Methods`, so nothing is reported, as on e810b12. Its expected value, name, and summary change; `class D` of the new RH7311 example is this input. The RH7309 test of the same name stays as it is.

## Examples checked

Every new block compiles (`scripts/compile-fixture.sh`) and was run on both trees:

- SHARED-TYPEREGION-006, RH7402/RH7406/RH7303 — RH7402 and RH7406 match on e810b12. On this tree RH7402 also reports `Name` of `A`, and RH7406 does not report `Path`: the defect. RH7303 matches on this tree, with a fix for `B` only.
- SHARED-TYPEREGION-006, RH7308 — matches on e810b12; not reported on this tree: the defect.
- SHARED-TYPEREGION-006, RH7309 and RH7110 — match on this tree, the RH7110 sentence about a `#region` behind the `{` included.
- SHARED-TYPEREGION-006, RH7311 — `C` and `D` match on e810b12; this tree reports the region of `D` and not the one of `C`: the defect.
- Change 13 of the change doc — "before" matches e810b12. "After" matches this tree for RH7303, RH7309, and RH7110; for RH7402 and RH7406 it needs the code change.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

**1 · RH7311, RH7401–RH7412 · Regions with one directive in the header that end elsewhere, or that end between `}` and `;`**

The answer names a region that starts in the header and ends in the body, or behind the type. It does not name these four. The decision of #2464 ("a region that opens between the first token of a type declaration and its `{`", and one between the `}` and a `;`, belongs to the type) can be read to count them. The sentence of SHARED-TYPEREGION-006 that this change leaves as it was ("A pair of which one directive or both lie anywhere else — inside an element — MUST NOT count") does not count them, and `main` does not either.

Input:

```csharp
interface IA
{
}

abstract class Event
{
    public abstract string Name { get; }
}

class W
#region Methods
    : IA
#endregion
{
    #region Methods

    void M()
    {
    }

    #endregion
}

class X : Event
#region Event
{
    public override string Name => "";

    string F() =>
        #endregion
        "";
}

class Y : Event
{
    #region Event

    public override string Name => "";

    public string Path => "";
}
#endregion
;

class Z : Event
#region Event
{
    public override string Name => "";

    public string Path => "";
}
#endregion
;
```

| Type | Region | Before (`main`) and after, A (recommended): does not count | After, B: counts, as before #2462 |
|---|---|---|---|
| `W` | wholly in the header | RH7311 reports nothing | RH7311 reports the second `Methods` |
| `X` | starts in the header, ends inside a member | RH7402 reports `Name` | RH7402 does not report `Name` |
| `Y` | starts in the body, ends between `}` and `;` | RH7402 reports `Name`; RH7406 reports nothing | RH7402 reports nothing; RH7406 reports `Path` |
| `Z` | starts in the header, ends between `}` and `;` | as `Y` | as `Y` |

RH7303 reports both directives of `W`, `X`, and `Z` and only the `#endregion` of `Y`, under A and B. The table was run on both trees.

Why A: RH7303 asks to remove or move the `#endregion` of each of them, and only the shape the maintainer named keeps counting.

The spec states A, because the unchanged sentence gives it. No new example shows one of the four, so nothing locks A in before the answer.

## Internal choices

- The merged change doc of #2462 is edited, as the task says, although `sdd/README.md` (*Change docs*) says a merged doc is not edited to track a later change. It is not a later change: the answer belongs to that run, and the doc was merged before it was carried out. Alternative: a change doc of its own that corrects it.
- RH7309 and the ordering rules on a region that starts in the header and ends in the body changed with #2462, but the change doc did not list it. The answer decides it, so change 13 now does.
- A `#region` in the header that nothing closes encloses nothing, as on this tree: the sentence on unclosed regions covers only one inside the braces and is unchanged. Read in the code, not run, because `apply-fix.sh` refuses such a file.

## Follow-up candidates

_None._

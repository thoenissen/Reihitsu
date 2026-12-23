Role: spec author
Commit: 45b9bab
Verdict: change doc written

Decisions 4 to 9 of `00-lead.md` are carried out in the change doc (`sdd/changes/2026-12/rh7303-regions-inside-elements.md`, still `Draft`) and the specs. Questions 1 to 5 are written into both in the recommended reading. No amendment opened a further output question; the maintainer answers these five before the tests.

## Changed requirements

Against `02-spec-author.md`; what it lists and this table does not is unchanged.

- SHARED-TYPEREGION-005 — Inside an element and between declarations — clarified: the cause (an entry of a declaration list) and the places that follow from it (decision 8)
- SHARED-TYPEREGION-006 — The top-level regions of a type declaration — changed: a `#region` nothing closes encloses everything behind it (decision 7); one example for it, one for a region that starts in the header and ends behind the type
- SHARED-TYPEREGION-007 — A region that ends directly behind the element it starts in — changed: both places at the enum comma; the compiled tokens decide (decision 6)
- SHARED-TYPEREGION-008 — Regions in a file with top-level statements — changed: a directive without a partner (decision 7)
- RH7303-004 — changed: the first and the last lines of a file (question 5)
- RH7303-006 — No fix where a comment of the region would stand with the code behind it — added (decision 5)
- RH7309-005 — changed: a region directive between two blocks whose partner stands elsewhere (decision 4)
- RH7310-004 — clarified: SHARED-FIX-007 decides the blank lines of a region at a file's edge
- SHARED-FIX-007 — changed: *Removed directive line* covers the start and the end of the file (question 5)
- FMT-UNSUP-023 — wording: reads the places from SHARED-TYPEREGION-005 and adds the enum comma and top-level statements as its two differences (decision 8); no formatter output changes

The change doc has new entries 14 (header region that ends behind the type), 18 (RH7309 fix), 19 (comment next to the RH7303 fix), and 20 (file edges); the former 14 to 16 are now 15 to 17. Its entries 2, 5, 6, 7, and 15 gained rows.

## Examples for the tests

Those `02-spec-author.md` names, and the new examples of SHARED-TYPEREGION-006, SHARED-TYPEREGION-007, RH7303-004, RH7303-006, RH7309-005 (the last two), SHARED-FIX-007 (the two about a file's edges), and changes 14 and 18 to 20.

- The unclosed `#region` of SHARED-TYPEREGION-006 does not compile (CS1038), and `apply-fix.sh` answers `parse-error`; `GetTopLevelRegionsDoesNotPromoteInnerPairWithinUnmatchedOuterRegion` in the Core tests pins it already.
- The two RH7303 tests that `02-spec-author.md` names still change. No RH7303 test holds a comment on a line of its own directly above a region directive, so RH7303-006 changes none.

## Examples checked

All `csharp` blocks of SHARED-TYPEREGION-005 to -008, RH7303, RH7309-005, and the change doc were extracted to a folder outside the repository, marks removed. Diagnostics and fixes on `main` were read from the LF arms; `apply-fix.sh` ran both.

- `scripts/compile-fixture.sh`: 88 files, 69 compile. 18 files with top-level statements give only CS8805, because the fixture project builds a library; one gives CS1038, the unclosed `#region`.
- The two SHARED-FIX-007 inputs: `scripts/apply-fix.sh RH7310` on `main` offers the fix and leaves the line breaks at the end and the blank line at the start; the inputs compile.
- RH7303-006: on `main`, the fix is offered for the regions in `M` of both examples. The shown result agrees for the three offered pairs in block bodies; the pair in `F` is not reported on `main`, so its result is derived.
- RH7309-005: the header example gives `no-diagnostic` on `main`. The balanced example gives `invalid-result` on `main`; the same shape with a block body gives a swap around the untouched member, as shown.
- Change 18: every partner position it names was run on `main`: damaged with the partner in an earlier block body, in an earlier nested type, or above the type; `invalid-result` with a lone `#region` in an expression body between the blocks, or a lone `#endregion` in a later expression body; no diagnostic for the others.
- Changes 14 and 15: "Before" run on `main`. "After" was read by running `main` on the same file without the pair that is left out, which is what SHARED-TYPEREGION-006 demands.
- Every "Before" cell of the tables below was run on `main`, except `extern alias`, which follows from the same code path as a using directive. "After" cells are derived from the requirements, not run.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed; `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-TYPEREGION-007, SHARED-TYPEREGION-008, and RH7303-006, which have no test yet.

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
| starts in the header of a type, an enum, an extension block, or a namespace, ends directly behind that declaration | not reported | both reported, fix offered | only `#region` reported, no fix |
| starts in the header, ends between the type's members, in front of its `}`, or behind the next type | not reported | only `#region` reported, no fix | only `#region` reported, no fix |
| starts above a type, ends in its header | not reported | only `#endregion` reported, no fix | only `#endregion` reported, no fix |
| one directive in the header, the other in the block body of a member | only the directive in the body reported, no fix | both reported, fix offered | both reported, fix offered |
| one directive in the header, the other in an expression body, an initializer, or a parameter list of a member | not reported | both reported, fix offered | both reported, fix offered |

The rows are complete for a region with exactly one directive in a header, in a file without top-level statements. Only the first row is open; the others follow from your earlier answers.

Why A: the region encloses nothing but the rest of the type it starts in, like a region around a method's body, which is reported with both directives.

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
| starts inside the last statement, ends directly behind it, with a type or the end of the file next | only `#region` reported, no fix | both reported, fix offered | as today |
| starts inside the last statement, ends behind a type or between the members of a type | only `#region` reported, no fix | both reported, fix offered | as today |
| starts above the usings, ends inside the first statement | only `#endregion` reported, no fix | both reported, fix offered | as today |
| starts inside a using directive, ends inside the first statement | only `#endregion` reported, no fix | both reported, fix offered | as today; both with 3A |
| one directive inside a statement, the other in a type's header, in an expression body of a member, or inside `[assembly: …]` | only the directive inside the statement reported, no fix | both reported, fix offered | both reported, fix offered |
| one directive inside a statement, the other in the block body of a member | both reported, fix offered | as today | as today |
| both directives inside one statement | both reported, fix offered | as today | as today |
| starts inside a statement, ends directly behind it or inside the next one, with another statement next | both reported, fix offered | as today | as today |
| starts directly in front of a statement, ends inside it | both reported, fix offered | as today | as today |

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

| Region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| both directives inside one using directive, or in two of them | not reported | both reported, fix offered | not reported |
| starts inside a using directive, ends directly behind it | not reported | both reported, fix offered | not reported |
| starts inside a using directive, ends behind the next one | not reported | only `#region` reported, no fix | not reported |
| starts above a using directive, ends inside it | not reported | only `#endregion` reported, no fix | not reported |
| starts inside a using directive, ends in the block body of a member | only `#endregion` reported, no fix | both reported, fix offered | as today |
| around whole using directives | not reported | not reported | not reported |

The rows are examples. The same choice holds for `extern alias`; `using` and `extern alias` are the complete list of directives it covers. A region inside `[assembly: …]` is reported under both options.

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

A region that starts in the type's header, in front of `{`, gives the same output under A and B. It follows from your answer that such a region is misplaced, and is shown because the output changes:

| Type whose header starts a region | Before (`main`) | After, A and B |
|---|---|---|
| the region ends behind the type; every member of the type lies in an inner region | RH7305 and, with several kinds of member, RH7305A report the type | neither reports it |
| the same; the inner regions are `IDisposable`, then `Methods` | RH7309 reports nothing | RH7309 reports `Methods` |
| the same; two inner regions have the same description | RH7311 reports nothing | RH7311 reports the second one |
| the region ends between two inner regions, which are out of order or have the same description | RH7309 and RH7311 report nothing | RH7309 or RH7311 reports the later one |
| the region ends in front of `}`, and the members lie in no other region | RH7305 reports nothing | RH7305 and, with several kinds of member, RH7305A report the type |

These rows are examples too: RH7110 no longer compares members of two inner regions, RH7401 no longer reports an override of a member of `B` in an inner region `B`, and RH7308 reports a method in an inner region `Fields`.

Why A: every method lies in `Methods` as the compiler and the editor's outline see it, and B adds a report in the second row where there is none today.

**5 · RH7303 · Do not place regions within elements — the fix removes a region on the last or the first line of the file**

Input:
```csharp
using System;

Console.WriteLine(1);

#region Setup

Console.WriteLine(2);

#endregion
```

Before (`main`): only `#region Setup` is reported, and no fix is offered.

After, A (recommended): both directives are reported, and the fix gives this file, which ends directly behind the last `;`, without a line break:
```csharp
using System;

Console.WriteLine(1);

Console.WriteLine(2);
```

After, B: the same code, but the line breaks behind the last `;` stay, and RH5603 (File must not end with a newline) reports them.

| Removed region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH7303, `#endregion` on the last line | no fix offered | no line break left at the end | line breaks left; RH5603 reports them |
| RH7303, `#region` on the first line, a blank line below it | fix offered; the file then starts with a blank line, which RH5028 (Code must not contain blank lines at the start of the file) reports | no blank line left at the start | as today |
| RH7310 (Empty regions should be removed), region on the last lines | fix offered; line breaks left at the end | no line break left at the end | as today |
| RH7310, region on the first lines, a blank line below it | fix offered; the file then starts with a blank line | no blank line left at the start | as today |

The rows are complete for the two edges of a file and the two rules that remove region lines. When a directive such as `#endif` ends the file after the removal, its own line break stays under both options.

Why A: `reihitsu-format` removes both the blank line at the start and the line breaks at the end, so B leaves a second correction behind.

## Internal choices

- **A comment above a region that holds nothing also withholds the RH7303 fix.** Decision 5 reads the condition at the `#endregion` only and needs no refusal for a comment above the `#region`. That holds for a region with content. For `// The setup follows`, `#region Setup`, `#endregion`, `F();`, the comment ends up directly above `F();` (run on `main`), the case RH7310-005 refuses. RH7303-006 therefore reads the line above the `#region` when the two directives stand on consecutive lines. Alternative: leave it to the fix, which moves a comment onto other code.
- **RH7303-006 is a requirement of its own**, not a shared one: RH7310-005 reads its condition at the `#region`, this one at the `#endregion`. The comment check is still one shared helper (decision 5).
- **SHARED-TYPEREGION-005 owns the places, FMT-UNSUP-023 refers to it.** The alternative direction would make an analyzer policy depend on a formatter spec.
- **A directive without a partner in front of a top-level statement is treated as inside**, also in front of the first one, because `main` reports it there. Alternative: only inside a statement, which would drop a report while a user types.
- **RH7309-005 refuses a lone region directive between any two consecutive blocks**, also where no block is moved across it, as it does for a lone `#if`. Alternative: read which blocks move; more code for a rare shape.
- **The rule pages stay as they are**: a withheld fix and the file's edges are corner cases.

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.

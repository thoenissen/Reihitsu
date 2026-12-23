Role: spec author
Commit: 8a8bda25fb61d8b6bf81c12331053c04dd0c02c3
Verdict: shape question

The full draft waits for five questions about which declarations "every documentable declaration" covers and what counts as documenting something that does not exist (`squad/roles/spec-author.md`, *Before the full draft*). No spec, change doc, rule page, or resource text is changed yet.

## Changed requirements

_None yet._ The draft will change RH8102-001, RH8103-001, RH8109-001, RH8110-001, RH8202-001, and SHARED-DOC-015 (its coverage excludes a declaration without parameters), and the rule page of RH8202, which says "properties and indexers". Whether the other four pages name the scope is decided with the draft.

## Examples for the tests

_None yet._

## Examples checked

The inputs of the questions below, one file per question:

- `scripts/compile-fixture.sh`: all five compile.
- `scripts/apply-fix.sh --diagnostics-only` for RH8102, RH8103, RH8109, RH8110, and RH8202, LF and CRLF: one diagnostic in total, RH8102 on `<param name="value">` of the indexer in question 4. Every `Before` below states this output.
- `dotnet build` of a project outside the repository with `GenerateDocumentationFile` (SDK 11): the compiler warnings quoted below. The warnings for a class, constructor, destructor, field, property, event, interface, enum, enum member, and extension declaration with a surplus `<param>` (CS1572), and with a surplus `<typeparam>` (CS1711; not run on a destructor, event, or interface), were confirmed in the same way.

## Output questions

Already decided, so not asked — the change doc will list these with their outputs. A surplus `<param>` or `<typeparam>`, an unnamed one, and a `<value>` are reported on every class, struct, interface, record, record struct, enum, delegate, constructor, destructor, method, property, indexer, field, event, operator, and conversion operator, and `<typeparam>` and `<value>` also on a union (thoenissen/Reihitsu#1195 Q2, thoenissen/Reihitsu#1199 Q3). RH8202 also reports explicit interface implementations (thoenissen/Reihitsu#1199 Q1). A comment with several `<value>` elements keeps its one RH8202 diagnostic (thoenissen/Reihitsu#1709 is open).

The five questions belong in one message; their neighbours are complete.

**1 · RH8102, RH8103, RH8109, RH8110, RH8202 · Documentation elements on an enum member**

Input:
```csharp
public enum Color
{
    /// <summary>
    /// Red
    /// </summary>
    /// <param name="shade">Shade</param>
    /// <param>Unnamed</param>
    /// <typeparam name="T">Type</typeparam>
    /// <typeparam>Unnamed</typeparam>
    /// <value>Red</value>
    Red
}
```

Before (`main`): not reported.

After, A (recommended):
```csharp
public enum Color
{
    /// <summary>
    /// Red
    /// </summary>
    /// {|RH8102:<param name="shade">Shade</param>|}
    /// {|RH8103:<param>Unnamed</param>|}
    /// {|RH8109:<typeparam name="T">Type</typeparam>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    /// {|RH8202:<value>Red</value>|}
    Red
}
```

After, B: not reported; the enum itself is reported for the same elements.

Why A: an enum member has its own documentation entry, and none of these elements describes anything it has.

**2 · RH8102, RH8103, RH8109, RH8110, RH8202 · Documentation elements on an extension block**

Input:
```csharp
using System.Collections.Generic;

public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="TItem">Element</typeparam>
    /// <typeparam>Unnamed</typeparam>
    /// <param name="list">List</param>
    /// <param>Unnamed</param>
    /// <value>Lists</value>
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// Sets
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(HashSet<T> values)
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended):
```csharp
using System.Collections.Generic;

public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// {|RH8109:<typeparam name="TItem">Element</typeparam>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    /// {|RH8102:<param name="list">List</param>|}
    /// {|RH8103:<param>Unnamed</param>|}
    /// {|RH8202:<value>Lists</value>|}
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// Sets
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(HashSet<T> values)
    {
    }
}
```

After, B: not reported; extension blocks are left to rules of their own, as RH8031, RH8032, and RH8033 are for missing documentation.

Why A: an extension block has a parameter and type parameters that its documentation can misname like any method's, and the compiler warns about the same two wrong names.

**3 · RH8102 and RH8103 · `<param>` on a union**

An earlier answer (thoenissen/Reihitsu#1766, output question 2, A) left RH8101 to RH8104 silent on a union, because its case types have no names. "Every documentable declaration" says the opposite for RH8102 and RH8103. RH8101 and RH8104 stay silent under both options.

Input:
```csharp
/// <summary>
/// Shape
/// </summary>
/// <param name="circle">Circle</param>
/// <param>Unnamed</param>
public union Shape(int, string);
```

Before (`main`): not reported.

After, A (recommended):
```csharp
/// <summary>
/// Shape
/// </summary>
/// {|RH8102:<param name="circle">Circle</param>|}
/// {|RH8103:<param>Unnamed</param>|}
public union Shape(int, string);
```

After, B: not reported, as the earlier answer says.

Why A: no `<param>` on a union can describe anything, and a named one breaks the documentation build with an internal compiler error (CS1569) that does not name the element.

**4 · RH8102 · `<param name="value">` on a property that can be set**

Input:
```csharp
using System;

public class C
{
    /// <summary>
    /// Size
    /// </summary>
    /// <param name="value">New size</param>
    public int Size { get; set; }

    /// <summary>
    /// Width
    /// </summary>
    /// <param name="value">Initial width</param>
    public int Width { get; init; }

    /// <summary>
    /// Count
    /// </summary>
    /// <param name="value">Count</param>
    public int Count { get; }

    /// <summary>
    /// Weight
    /// </summary>
    /// <param name="other">Weight</param>
    public int Weight { get; set; }

    /// <summary>
    /// Changed
    /// </summary>
    /// <param name="value">Handler</param>
    public event EventHandler Changed
    {
        add
        {
        }
        remove
        {
        }
    }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="value">New item</param>
    public int this[int index]
    {
        get => index;
        set
        {
        }
    }
}
```

| Declaration and element | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `Size { get; set; }`, `value` | not reported | not reported | RH8102 on the element |
| `Width { get; init; }`, `value` | not reported | not reported | RH8102 on the element |
| `Count { get; }`, `value` | not reported | RH8102 on the element | RH8102 on the element |
| `Weight { get; set; }`, `other` | not reported | RH8102 on the element | RH8102 on the element |
| event `Changed`, `value` | not reported | RH8102 on the element | RH8102 on the element |
| indexer with `set`, `value` after `index` | RH8102 on the element | not reported (already decided, tracked in thoenissen/Reihitsu#1449) | not reported (the same) |

The rows are complete for the name `value`. RH8202, which reports a `<value>` element, is not affected.

Why A: the setter's `value` exists, and the compiler accepts the element on exactly the first two properties and the indexer.

**5 · RH8102 · A part of a partial type that does not carry the parameter list**

Input:
```csharp
/// <summary>
/// Point
/// </summary>
/// <param name="x">X</param>
public partial class Point(int x)
{
    public int X { get; } = x;
}

/// <remarks>
/// Second part
/// </remarks>
/// <param name="x">X</param>
public partial class Point
{
}
```

Before (`main`): not reported.

After, A (recommended):
```csharp
/// <summary>
/// Point
/// </summary>
/// <param name="x">X</param>
public partial class Point(int x)
{
    public int X { get; } = x;
}

/// <remarks>
/// Second part
/// </remarks>
/// {|RH8102:<param name="x">X</param>|}
public partial class Point
{
}
```

After, B: not reported, because another part declares `x`.

Why A: the part the comment stands on has no such parameter, and the compiler warns about the element there and only there.

For the lead, not part of the message — the requirement IDs each question touches: 1 — RH8102-001, RH8103-001, RH8109-001, RH8110-001, RH8202-001; 2 — the same, and SHARED-DOC-015; 3 — RH8102-001, RH8103-001, and the union non-goals of both specs; 4 — RH8102-001, SHARED-DOC-015; 5 — RH8102-001, SHARED-DOC-015, SHARED-DIAG-004.

## Internal choices

1. `<param name="value">` on an indexer with a `set` or `init` accessor: recommended to bring in here instead of leaving it to thoenissen/Reihitsu#1449. The output is decided there (not surplus), it is the same decision as question 4, and leaving it would make RH8102 treat the same element differently on a property and an indexer. Alternative: keep it out of the coverage of SHARED-DOC-015, as today. It follows question 4: under 4B, the alternative is recommended.
2. RH8202 on explicit interface implementations is written with this change for every kind, properties and indexers included, although thoenissen/Reihitsu#1449 also lists it; otherwise a new report on an explicit method would stand next to silence on an explicit property. Alternative: leave explicit properties and indexers uncovered.
3. RH8104 and RH8111 (an element without text) keep the declarations they check today, because the issue does not name them. RH8102, RH8103, RH8109, and RH8110 report most elements concerned anyway. Alternative: widen them as well, which is a visible output nobody has decided.

## Follow-up candidates

_None._

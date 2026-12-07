# A member access joined inside a list element leaves its list on one line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-061 (new), FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-020, RH5102-003 (wording), RH5109-003 (wording) |

## What

The line-break phase joins a member access that is split inside an element of an argument list, a parameter list, or an attribute argument list. FMT-BREAK-012 now judges such a list on the lines its elements have once that join is made (FMT-BREAK-061). The join covers three line breaks:

- the line break behind the `.` of a member access or a member binding (FMT-BREAK-020);
- the line break in front of the operator of a chain's first link (SHARED-CHAIN-003);
- a line break inside that operator (SHARED-CHAIN-006, then SHARED-CHAIN-003).

When no line break is left between two elements and no element spans several lines, the list stays on one line. A line break the chain layout writes inside the element (SHARED-CHAIN-005) still counts. Before this change, a list whose only wrap was such a member access got one element per line, although the joins of FMT-BREAK-015, FMT-BREAK-039, FMT-BREAK-047, and FMT-BREAK-059 inside a list element already left their list on one line.

FMT-BREAK-014 judges the elements of a bracketed argument list that holds an index once the same joins are made, for each of its parents (`e[…]`, `e?[…]`, and `[…] = 1` in an initializer) and each of the three line breaks. FMT-BREAK-020 points at FMT-BREAK-061.

Unchanged:

- A collection expression inside an element is judged on the lines it is written on (FMT-BREAK-022, as the maintainer answered on thoenissen/Reihitsu#2061), so it still splits its list.
- A chain that stays wrapped at a later link still splits its list, whether the author put that link on its own line (`M(e.F⏎.B, y)`) or the chain layout does (`M(e⏎.G().H(), y)` becomes `M(e.G()⏎.H(),⏎y)`).
- The join behind a parameter's attribute list (FMT-BREAK-027) is not a member access, and this change does not decide it: `void P([A]⏎int a, int b)` stays as it is on `main`, one parameter per line. Whether it follows is a separate question outside this change.
- A comment in front of a chain's first link still splits its list.

## Why

thoenissen/Reihitsu#2060 found that `M(e.⏎B, y)` and `M(e⏎.B, y)` became `M(e.B,⏎y)`. In contrast, `M(e.G⏎(), y)`, `M(x⏎+= 1, y)`, `M(out⏎var z, y)`, and the joins behind a cast, `new`, `is`, `await`, a lambda's `=>`, and a prefix operator all return the list to one line. A member access split inside a conditional expression or inside an element access's index list written on one line (`e[e.⏎B, y]`) is judged after the join too. Among the joins of FMT-BREAK-015, FMT-BREAK-020, FMT-BREAK-039, FMT-BREAK-047, and FMT-BREAK-059, the member access was the one that still counted for a list FMT-BREAK-012 lays out.

## Visible output changes

Every *before* is the output of `main` at 1bdd5c1 (unchanged on the run branch at 3c3e95f), produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* is derived from the requirement; it is not built yet. Each formatter *after* was checked to compile and to be left unchanged by today's formatter.

### Formatter — argument lists

Input:

```csharp
class E
{
    public int B;
}

class C
{
    int x;

    void M(int a, int b)
    {
    }

    void N(E e, int y)
    {
        M(e.
            B, y);
        M(e
            .B, y);
        M(e
            ?.B ?? 0, y);
        M(x = e.
            B, y);
        M(x =
            e
            .B, y);
    }
}
```

Before:

```csharp
        M(e.B,
          y);
        M(e.B,
          y);
        M(e?.B ?? 0,
          y);
        M(x = e.B,
          y);
        M(x = e.B,
          y);
```

After:

```csharp
        M(e.B, y);
        M(e.B, y);
        M(e?.B ?? 0, y);
        M(x = e.B, y);
        M(x = e.B, y);
```

### Formatter — parameter lists and attribute argument lists

Input:

```csharp
using System;

class A : Attribute
{
    public A(int a, int b)
    {
    }
}

class K
{
    public const int V = 1;
}

class C
{
    [A(K.
        V, 1)]
    void P(int a = K
        .V, int b = 0)
    {
    }
}
```

Before:

```csharp
    [A(K.V,
       1)]
    void P(int a = K.V,
           int b = 0)
    {
    }
```

After:

```csharp
    [A(K.V, 1)]
    void P(int a = K.V, int b = 0)
    {
    }
```

### Formatter — an indexer's parameter list that FMT-BREAK-058 does not join

A comment inside an indexer's bracketed parameter list keeps FMT-BREAK-058 from joining it, and FMT-BREAK-012 lays the list out as every other parameter list, so the member-access join applies to it as well. The input is rare: RH5035 reports a comment inside a parameter list.

Input:

```csharp
class K
{
    public const int V = 1;
}

class C
{
    int this[int a = K
        .V, /* c */ int b = 0] => a;
}
```

Before:

```csharp
    int this[int a = K.V, /* c */
             int b = 0] => a;
```

After:

```csharp
    int this[int a = K.V, /* c */ int b = 0] => a;
```

### Formatter — the index lists of FMT-BREAK-014

These lines are not idempotent today. The first pass joins the member access but keeps the line break between the elements, and the second pass joins the list onto one line, as FMT-BREAK-014 asks for a list whose elements do not span lines. This holds for each parent of a bracketed argument list that holds an index — an element access, the element binding of a conditional element access, and an implicit element access in an object initializer — and for each of the three line breaks of the join, under LF and CRLF. The one-pass output below is the one FMT-BREAK-014 and FMT-PIPE-004 already demand (decided by unchanged requirements, not by the maintainer's answers).

Input:

```csharp
class E
{
    public int B;

    public int this[int a, int b]
    {
        get
        {
            return a;
        }

        set
        {
        }
    }
}

class C
{
    void N(E e, int y)
    {
        var j = e[e.
            B,
            y];
        var k = e?[e.
            B,
            y];
        var l = e[e
            .B,
            y];
        var m = e?[e?
            .B ?? 0,
            y];
        var n = new E { [e.
            B,
            y] = 1 };
    }
}
```

Before (first pass; a second pass gives the *after*):

```csharp
        var j = e[e.B,
                  y];
        var k = e?[e.B,
                   y];
        var l = e[e.B,
                  y];
        var m = e?[e?.B ?? 0,
                   y];
        var n = new E
                {
                    [e.B,
                        y] = 1
                };
```

After:

```csharp
        var j = e[e.B, y];
        var k = e?[e.B, y];
        var l = e[e.B, y];
        var m = e?[e?.B ?? 0, y];
        var n = new E
                {
                    [e.B, y] = 1
                };
```

### Code fixes that format a node holding such a list

Each code fix that formats a node containing such a list gives the formatter's layout for that list. These six results were checked with `scripts/apply-fix.sh`, under LF and CRLF. The input declares `class E { public int B; }`, a field `int x`, and `int M(int a, int b)`; the RH5102 row uses a method with three parameters. A `⏎` in a cell stands for a line break, and the cells leave out indentation; the full RH5101 result below shows it. RH5102-003's sentence now states that its fix puts such a list on one line, which was already so on `main` for `M(x⏎+= 1, y, y)` (FMT-BREAK-047).

| Rule | Input | Before | After |
|---|---|---|---|
| RH5101 | `M(⏎e.⏎B, y);` | `M(e.B,⏎y);` | `M(e.B, y);` |
| RH5111 | `x =⏎M(e.⏎B, y);` | `x = M(e.B,⏎y);` | `x = M(e.B, y);` |
| RH5308 | `return c ? M(e.⏎B, y)⏎: 0;` | `return c⏎? M(e.B,⏎y)⏎: 0;` | `return c⏎? M(e.B, y)⏎: 0;` |
| RH5305 | `int[] a = [M(e.⏎B, y),⏎1];` | `[⏎M(e.B,⏎y),⏎1⏎]` | `[⏎M(e.B, y),⏎1⏎]` |
| RH3202 | `int N(E e, int y) => M(e.⏎B, y);` | `{ return M(e.B,⏎y); }` over lines | `{ return M(e.B, y); }` over lines |
| RH5102 | `M(e⏎.B, y, y);` | `M(e.B,⏎y,⏎y);` | `M(e.B, y, y);` |

The full RH5101 result, before and after:

```csharp
        M(e.B,
          y);
```

```csharp
        M(e.B, y);
```

The RH5112 fix formats only the chain (SHARED-CHAIN-009), and its result for `M(e⏎.B, y)` is already `M(e.B, y)`. It does not change. That result now also matches the formatter's output.

The RH5109 fix lays out the parameter list itself and keeps the text of each parameter as written (RH5109-003), so its result does not change: `void P(int a = K⏎.V, int b = 0, int c = 0)` still becomes `void P(int a = K⏎.V,⏎int b = 0,⏎int c = 0)`, one parameter per line with the wrap inside the default value kept. The formatter now gives `void P(int a = K.V, int b = 0, int c = 0)` for the same input, where on `main` it gave one parameter per line. RH5109-003 records that its result differs from the formatter's after a join inside a parameter, as it already did on `main` for `void P(int a⏎= 1, int b = 0, int c = 0)` (FMT-BREAK-015).

No analyzer diagnostic and no rule page changes. RH5101, RH5102, and RH5109 report neither layout.

## Decisions

### The list returns to one line (maintainer, 1A)

An argument list whose only wrap is a member access split inside one argument returns to one line once the member access is joined.

### Parameter lists and attribute argument lists follow (maintainer, 2A)

FMT-BREAK-012 lays out all three lists by one rule, so the same wrap gets the same layout in each.

### One requirement of its own

The rule is FMT-BREAK-061, modelled on FMT-BREAK-047. The "judged once … joined" sentences of FMT-BREAK-012 and FMT-BREAK-014 name it, and FMT-BREAK-020 points at it. This keeps how a list is judged after a join stated alike for every join, and it gives the tests a tag of their own.

### Line breaks the chain layout writes count

A line break the chain layout writes in front of a later link (SHARED-CHAIN-005) makes the element span lines, as a line break this phase writes does for FMT-BREAK-022. Counting only the line breaks the join removes would give `M(e.G()⏎.H(), y)`, which FMT-BREAK-013 forbids, so this is the only reading consistent with unchanged requirements.

### RH5109's fix result stays as on `main`

RH5109's fix builds the one-parameter-per-line layout itself instead of formatting the list through the formatter, as RH5102's fix does. Making it follow FMT-BREAK-061 would change its result, and it differs from the formatter already for the joins around a parameter's default `=` (FMT-BREAK-015, FMT-BREAK-016). Its result stays as it is; RH5109-003 records the difference, and whether the fix should lay out the list through the formatter is a separate question outside this change.

### The index lists follow unchanged requirements

The one-pass output for every FMT-BREAK-014 holder and every join gap is demanded by FMT-BREAK-014 and FMT-PIPE-004; it is a fix toward unchanged requirements, made in the same component as the change.

## Alternatives considered

- **Keep today's output** (maintainer option 1B) — rejected by the maintainer's answer.
- **Argument lists only** (maintainer option 2B) — rejected by the maintainer's answer. Option 2B would lay out the same wrap two ways, depending on the kind of list.
- **Extend only FMT-BREAK-012's sentence** — rejected. It would leave the boundary (a chain that stays wrapped, a comment in front of the first link, a collection expression) without examples on both sides.

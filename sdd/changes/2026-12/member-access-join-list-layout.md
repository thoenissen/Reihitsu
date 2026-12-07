# A member access joined inside a list element leaves its list on one line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-061 (new), FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-020 |

## What

The line-break phase joins a member access that is split inside an element of an argument list, a parameter list, or an attribute argument list. FMT-BREAK-012 now judges such a list on the lines its elements have once that join is made (FMT-BREAK-061). The join covers three line breaks:

- the line break behind the `.` of a member access or a member binding (FMT-BREAK-020);
- the line break in front of the operator of a chain's first link (SHARED-CHAIN-003);
- a line break inside that operator (SHARED-CHAIN-006, then SHARED-CHAIN-003).

When no line break is left between two elements and no element spans several lines, the list stays on one line. Before this change, a list whose only wrap was such a member access got one element per line, although every other join this phase makes inside a list element already left its list on one line.

FMT-BREAK-014 judges the elements of an element access's bracketed argument list once the same joins are made. FMT-BREAK-020 points at FMT-BREAK-061.

Unchanged:

- A collection expression inside an element is judged on the lines it is written on (FMT-BREAK-022, as the maintainer answered on thoenissen/Reihitsu#2061), so it still splits its list.
- A chain that stays wrapped at a later link still splits its list.
- A comment in front of a chain's first link still splits its list.

## Why

thoenissen/Reihitsu#2060 found that `M(e.⏎B, y)` and `M(e⏎.B, y)` became `M(e.B,⏎y)`. In contrast, `M(e.G⏎(), y)`, `M(x⏎+= 1, y)`, `M(out⏎var z, y)`, and the joins behind a cast, `new`, `is`, `await`, a lambda's `=>`, and a prefix operator all return the list to one line. A member access split inside a conditional expression or inside an element access's index list (`e[e.⏎B, y]`) is judged after the join too. The member access was the one join that still counted for a list FMT-BREAK-012 lays out.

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

### Formatter — the index list of an element access

This line is not idempotent today. The first pass writes `e[e.B,⏎y]`, and the second pass joins that onto one line, as FMT-BREAK-014 asks for a list whose elements do not span lines. The one-pass output below is the one FMT-BREAK-014 and FMT-PIPE-004 already demand.

Input:

```csharp
class E
{
    public int B;

    public int this[int a, int b] => a;
}

class C
{
    void N(E e, int y)
    {
        var j = e[e.
            B,
            y];
    }
}
```

Before (first pass; a second pass gives the *after*):

```csharp
        var j = e[e.B,
                  y];
```

After:

```csharp
        var j = e[e.B, y];
```

### Code fixes that format a node holding such a list

Each code fix that formats a node containing such a list gives the formatter's layout for that list. These five results were checked with `scripts/apply-fix.sh`, under LF and CRLF. The input declares `class E { public int B; }`, a field `int x`, and `int M(int a, int b)`.

| Rule | Input | Before | After |
|---|---|---|---|
| RH5101 | `M(⏎e.⏎B, y);` | `M(e.B,⏎  y);` | `M(e.B, y);` |
| RH5111 | `x =⏎M(e.⏎B, y);` | `x = M(e.B,⏎      y);` | `x = M(e.B, y);` |
| RH5308 | `return c ? M(e.⏎B, y)⏎: 0;` | `return c⏎? M(e.B,⏎y)⏎: 0;` | `return c⏎? M(e.B, y)⏎: 0;` |
| RH5305 | `int[] a = [M(e.⏎B, y),⏎1];` | `[⏎M(e.B,⏎y),⏎1⏎]` | `[⏎M(e.B, y),⏎1⏎]` |
| RH3202 | `int N(E e, int y) => M(e.⏎B, y);` | `{ return M(e.B,⏎y); }` over lines | `{ return M(e.B, y); }` over lines |

The full RH5101 result, before and after:

```csharp
        M(e.B,
          y);
```

```csharp
        M(e.B, y);
```

The RH5112 fix formats only the chain (SHARED-CHAIN-009), and its result for `M(e⏎.B, y)` is already `M(e.B, y)`. It does not change. That result now also matches the formatter's output.

No analyzer diagnostic and no rule page changes. RH5101, RH5102, and RH5109 report neither layout.

## Decisions

### The list returns to one line (maintainer, 1A)

An argument list whose only wrap is a member access split inside one argument returns to one line once the member access is joined.

### Parameter lists and attribute argument lists follow (maintainer, 2A)

FMT-BREAK-012 lays out all three lists by one rule, so the same wrap gets the same layout in each.

### One requirement of its own

The rule is FMT-BREAK-061, modelled on FMT-BREAK-047. The "judged once … joined" sentences of FMT-BREAK-012 and FMT-BREAK-014 name it, and FMT-BREAK-020 points at it. This keeps how a list is judged after a join stated alike for every join, and it gives the tests a tag of their own.

## Alternatives considered

- **Keep today's output** (maintainer option 1B) — rejected by the maintainer's answer.
- **Argument lists only** (maintainer option 2B) — rejected by the maintainer's answer. Option 2B would lay out the same wrap two ways, depending on the kind of list.
- **Extend only FMT-BREAK-012's sentence** — rejected. It would leave the boundary (a chain that stays wrapped, a comment in front of the first link, a collection expression) without examples on both sides.

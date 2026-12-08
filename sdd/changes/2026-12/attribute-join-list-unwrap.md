# A parameter's attribute lists joined onto its line leave its list on one line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-062 (new), FMT-BREAK-012, FMT-BREAK-027, FMT-BREAK-061 (pointer only), FMT-STRUCT-029 |

## What

The line-break phase keeps a parameter's attribute lists on the parameter's line (FMT-BREAK-027): a line break between the `]` of one of a parameter's attribute lists and the token behind it — the parameter's next attribute list, or its first token behind the lists — is removed. FMT-BREAK-012 now judges a parameter list on the lines its parameters have once that line break is removed (FMT-BREAK-062). When no line break is left between two parameters and no parameter spans several lines, the list stays on one line. Before this change, such a list got one parameter per line, although every other join inside a list element (FMT-BREAK-015, FMT-BREAK-047, FMT-BREAK-059, FMT-BREAK-061) already left its list on one line.

This holds for every parameter list FMT-BREAK-012 lays out — of a method, a constructor, an operator, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record — for the attribute lists of any parameter, and for a line break between two attribute lists of one parameter, whether the merge of FMT-STRUCT-029 joins them into one list or they name different targets. A parenthesized lambda whose parameter list is then on one line is an element on one line of every list around it, at every depth.

FMT-STRUCT-029 keeps its merge, and the line break it keeps in the stretch it rewrites; its statement of what the line-break phase does with that line break, its `Why:`, and its example change, since the line-break phase now joins that line break without wrapping the list. FMT-BREAK-012 names the new join among those that do not count, FMT-BREAK-027 points at FMT-BREAK-062, and FMT-BREAK-061 names it among the other joins.

Unchanged:

- A line break inside an attribute list, from its `[` through its `]` — in its attribute argument list or between two of its attributes — still makes the parameter span several lines, and the list gets one parameter per line. Where lists of one target are merged, the merge already drops such a line break (FMT-STRUCT-029).
- A comment, a directive, or disabled text in the gap keeps the line break (FMT-BREAK-001), which still counts.
- A line break between two parameters still makes the list one parameter per line.
- An indexer's parameter list (FMT-BREAK-058) and a type parameter list (FMT-BREAK-014) are joined onto one line already, and the line break behind a parameter's attribute list already did not count for them.
- The attribute list of a lambda itself, in front of its parameter list, belongs to no parameter, and this change does not decide the line break behind it.
- A construct that lays out its own lines between the list and the lambda, such as a collection expression (FMT-BREAK-022), still decides them.

## Why

thoenissen/Reihitsu#2148 found that `void P([A]⏎int a, int b)` became `void P([A] int a,⏎int b)`, and `M(([A]⏎int a) => a, y)` became `M(([A] int a) => a,⏎y)`, while `void P(int⏎a, int b)`, `void Q(ref⏎int a, int b)`, and a member access split inside an element return their list to one line. Among the joins inside a parameter, the one behind an attribute list was the only one that still counted for a list FMT-BREAK-012 lays out. The code fixes and whole-document formatting also disagreed: the fixes of RH5523 and RH5524 already give the one-line list for these inputs.

## Visible output changes

Every *before* is the output of `main` at f487f27 (unchanged on the run branch at 83f27b7), produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* is derived from the requirement; it is not built yet. Each formatter *after* was checked to compile and to be left unchanged by today's formatter.

### Formatter — the line break behind a parameter's attribute list

Input:

```csharp
using System;

class A : Attribute;

delegate void Del([A]
    int a, int b);

record R([property: A]
    int Id, int Other);

class C
{
    public C([A]
        int a, int b)
    {
    }

    void P([A]
        ref int a, int b)
    {
    }

    void Q(int a, [A]
        int b)
    {
    }

    void S(
        [A]
        int a, int b)
    {
    }

    void M()
    {
        void L([A]
            int a, int b)
        {
        }
    }
}
```

Before:

```csharp
delegate void Del([A] int a,
                  int b);

record R([property: A] int Id,
         int Other);

class C
{
    public C([A] int a,
             int b)
    {
    }

    void P([A] ref int a,
           int b)
    {
    }

    void Q(int a,
           [A] int b)
    {
    }

    void S([A] int a,
           int b)
    {
    }

    void M()
    {
        void L([A] int a,
               int b)
        {
        }
    }
}
```

After:

```csharp
delegate void Del([A] int a, int b);

record R([property: A] int Id, int Other);

class C
{
    public C([A] int a, int b)
    {
    }

    void P([A] ref int a, int b)
    {
    }

    void Q(int a, [A] int b)
    {
    }

    void S([A] int a, int b)
    {
    }

    void M()
    {
        void L([A] int a, int b)
        {
        }
    }
}
```

### Formatter — a lambda's parameter list and the lists around it

Input:

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    int N(Func<int, int> f, int b)
    {
        return b;
    }

    void O(int y)
    {
        M(([A]
            int a) => a, y);
        M(z => N(([A]
            int a) => a, 1), y);
        Func<int, int, int> g = ([A]
            int a, int b) => a;
    }
}
```

Before:

```csharp
        M(([A] int a) => a,
          y);
        M(z => N(([A] int a) => a,
                 1),
          y);

        Func<int, int, int> g = ([A] int a,
                                 int b) => a;
```

After:

```csharp
        M(([A] int a) => a, y);
        M(z => N(([A] int a) => a, 1), y);

        Func<int, int, int> g = ([A] int a, int b) => a;
```

### Formatter — a line break between two attribute lists of one parameter

Input:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class D : Attribute;

record R([property: A]
    [B] int Id, int Other);

class C
{
    void P([A]
        [B] int x, int y)
    {
    }

    void Q([A] [B]
        int x, int y)
    {
    }

    void S([A,
        D] [B] int x, int y)
    {
    }

    void M(Func<int, int, int> f, int b)
    {
    }

    void N(int y)
    {
        M(([A]
            [B] int x, int z) => x, y);
    }
}
```

Before:

```csharp
record R([property: A] [B] int Id,
         int Other);

class C
{
    void P([A, B] int x,
           int y)
    {
    }

    void Q([A, B] int x,
           int y)
    {
    }

    void S([A, D, B] int x,
           int y)
    {
    }

    void M(Func<int, int, int> f, int b)
    {
    }

    void N(int y)
    {
        M(([A, B] int x,
           int z) => x,
          y);
    }
}
```

After:

```csharp
record R([property: A] [B] int Id, int Other);

class C
{
    void P([A, B] int x, int y)
    {
    }

    void Q([A, B] int x, int y)
    {
    }

    void S([A, D, B] int x, int y)
    {
    }

    void M(Func<int, int, int> f, int b)
    {
    }

    void N(int y)
    {
        M(([A, B] int x, int z) => x, y);
    }
}
```

The test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` asserts the *before* of `N` and changes its expected value.

### Code fixes that format a node holding such a list

A code fix that formats a node through the formatter gives the formatter's layout for the parameter list inside it. Checked with `scripts/apply-fix.sh`:

RH5101, input:

```csharp
        M(
            ([A]
            int a) => a, y);
```

Before:

```csharp
        M(([A] int a) => a,
          y);
```

After:

```csharp
        M(([A] int a) => a, y);
```

RH5111, input:

```csharp
        Func<int, int, int> g =
            ([A]
            int a, int b) => a;
```

Before:

```csharp
        Func<int, int, int> g = ([A] int a,
                                 int b) => a;
```

After:

```csharp
        Func<int, int, int> g = ([A] int a, int b) => a;
```

RH5110, input:

```csharp
    void P<T>([A]
        int a, T b) where T : class
    {
    }
```

Before:

```csharp
    void P<T>([A] int a,
              T b)
        where T : class
    {
    }
```

After:

```csharp
    void P<T>([A] int a, T b)
        where T : class
    {
    }
```

The fixes of RH5523 and RH5524 already give the one-line list and do not change. No diagnostic and no rule page changes: RH5102 and RH5109 report neither layout.

## Decisions

### The join behind a parameter's attribute list does not wrap its list

The maintainer answered 1A: a parameter list whose only line break stands behind a parameter's attribute list returns to one line, for every parameter-list kind named above and every argument list around such a lambda at any depth; a line break inside the attribute arguments, inside one attribute list, between parameters, or kept by a comment behind the list still gives one parameter per line.

### The same holds between two attribute lists of one parameter

The maintainer answered 2A: a line break between two attribute lists of one parameter, merged or of different targets, does not wrap the list either, and the pinned test of the merged lambda case changes its expected value.

### FMT-STRUCT-029 keeps the line break it keeps

The merge still keeps one line break where the author wrote one in the stretch it rewrites. That line break is the line-break phase's to place, which joins it under FMT-BREAK-027 and FMT-BREAK-062; the merge decides no line layout. No output changes through this choice.

### The boundary is the gap FMT-BREAK-027 joins

FMT-BREAK-062 is stated by the gap the join removes — between the `]` of a parameter's attribute list and the token behind it — rather than by a list of shapes: a line break inside an attribute list is not in that gap, and a comment, a directive, or disabled text in it keeps the line break (FMT-BREAK-001).

## Alternatives considered

- **Keep today's output (1B)** — rejected by the maintainer's answer: the same list would get two layouts depending on which join removed its only line break.
- **Only the line break behind the last attribute list, not between two lists (2B)** — rejected by the maintainer's answer: every attribute list of the parameter ends up on its line in both cases.
- **Only extend FMT-BREAK-012's list of joins that do not count** — rejected: the reach over the parameter-list kinds, the lambda in a list around it, and the boundary cases need their own examples.
- **Relax FMT-STRUCT-029 so the merge may drop every line break in the stretch** — rejected for this change: it changes no output, and the merge's contract is not what thoenissen/Reihitsu#2148 asks about.

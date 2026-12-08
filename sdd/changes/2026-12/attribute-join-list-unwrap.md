# A parameter's attribute lists joined onto its line leave its list on one line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-062 (new), FMT-BREAK-012, FMT-BREAK-027, FMT-BREAK-061 (pointer only), FMT-STRUCT-029 |

## What

The line-break phase keeps a parameter's attribute lists on the parameter's line (FMT-BREAK-027): a line break between the `]` of one of a parameter's attribute lists and the token behind it — the parameter's next attribute list, or its first token behind the lists — is removed. FMT-BREAK-012 now judges a parameter list on the lines its parameters have once that line break is removed (FMT-BREAK-062). When no line break is left between two parameters and no parameter spans several lines, the list stays on one line. Before this change, such a list got one parameter per line, although every other join inside a list element (FMT-BREAK-015, FMT-BREAK-047, FMT-BREAK-059, FMT-BREAK-061) already left its list on one line.

This holds for every parameter list FMT-BREAK-012 lays out — of a method, a constructor, an operator, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record — for the attribute lists of any parameter, for a blank line the join removes with the line break, and for a line break between two attribute lists of one parameter, whether the merge of FMT-STRUCT-029 joins them into one list or they name different targets. A parenthesized lambda whose parameter list is then on one line is an element on one line of every list around it, at every depth — of every list FMT-BREAK-012 lays out, and of an index list FMT-BREAK-014 joins, which judges its elements as the phase leaves them.

The same holds for the attribute list of a parenthesized lambda itself, in front of its parameter list or its return type, when its target is `param:` or `typevar:`: FMT-BREAK-027 keeps it on the lambda's line, as it keeps a parameter's list, and FMT-BREAK-027 now states that placement; the line break that join removes does not make the lambda span lines, so the list around it stays on one line. Stated by its cause, FMT-BREAK-012 and FMT-BREAK-062 do not count a line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line.

FMT-STRUCT-029 keeps its merge, and the line break it keeps in the stretch it rewrites; its statement of what the line-break phase does with that line break, its `Why:`, and its example change, since the line-break phase now joins that line break without wrapping the list. FMT-STRUCT-029 also gains one sentence: the merged list's `]` directly follows its last attribute, so whitespace, a line break, or a blank line written in front of the first list's `]` does not stay in front of it, on every owner, and the merge's output reads `[A, B]` in one pass (FMT-PIPE-004). FMT-BREAK-012 names the new join among those that do not count, FMT-BREAK-027 points at FMT-BREAK-062 and states the placement of a lambda's own `param:` or `typevar:` list, and FMT-BREAK-061 names it among the other joins.

Unchanged:

- A line break the phase keeps inside an attribute list, from its `[` through its `]` — between two of its attributes, in an attribute argument list that stays multi-line, or behind the `[` or in front of the `]` — still makes the parameter span several lines, and the list gets one parameter per line. A line break the phase removes there, such as the one in front of the `)` of `[A(1⏎)]` that FMT-BREAK-059 joins, is decided by the requirement that removes it, and its list stays on one line as before. Where lists of one target are merged, the merge already drops a line break inside them (FMT-STRUCT-029).
- A comment, a directive, or disabled text in the gap keeps the line break (FMT-BREAK-001), which still counts.
- A line break between two parameters still makes the list one parameter per line.
- An indexer's parameter list (FMT-BREAK-058) and a type parameter list (FMT-BREAK-014) are joined onto one line already, and the line break behind a parameter's attribute list already did not count for them.
- An attribute list of a lambda itself whose target is not `param:` or `typevar:` — no target, `return:`, `method:`, or a specifier the compiler does not know — is not kept on the lambda's line, and its line break still makes the lambda span lines, so the list around it gets one element per line.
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

    void U([A]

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

    void U([A] int a,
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

    void U([A] int a, int b)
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

### Formatter — a lambda's parameter list and the lists around it, an index list included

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

    int this[Func<int, int, int> f, int b] => b;

    void O(int y)
    {
        M(([A]
            int a) => a, y);
        M(z => N(([A]
            int a) => a, 1), y);
        Func<int, int, int> g = ([A]
            int a, int b) => a;
        var v = this[([A]
            int x, int z) => x, y];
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
        var v = this[([A] int x,
                      int z) => x, y];
```

After:

```csharp
        M(([A] int a) => a, y);
        M(z => N(([A] int a) => a, 1), y);

        Func<int, int, int> g = ([A] int a, int b) => a;
        var v = this[([A] int x, int z) => x, y];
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

### Formatter — a lambda's own `param:` or `typevar:` list

Input (compiles with warning CS0657):

```csharp
using System;

class A : Attribute;

class C
{
    void M(Func<int, int> f, int b)
    {
    }

    void N(int b, Func<int, int> f)
    {
    }

    void O(int y)
    {
        M([param: A]
            (int a) => a, y);
        M([typevar: A]
            (int a) => a, y);
        M([param: A]
            int (int a) => a, y);
        N(y, [param: A]
            (int a) => a);
    }
}
```

Before (`main` at f487f27; the first three were run on `main` during the audit, the fourth, a later argument, is derived from FMT-BREAK-012 and was not run on `main` in this round):

```csharp
        M([param: A] (int a) => a,
          y);
        M([typevar: A] (int a) => a,
          y);
        M([param: A] int (int a) => a,
          y);
        N(y,
          [param: A] (int a) => a);
```

After:

```csharp
        M([param: A] (int a) => a, y);
        M([typevar: A] (int a) => a, y);
        M([param: A] int (int a) => a, y);
        N(y, [param: A] (int a) => a);
```

An own list without a target or with `return:` or `method:` keeps the output of `main`: `M([A]⏎(int a) => a, y)` keeps the line break behind `[A]` and gets one argument per line. An index list around such a lambda, `this[[param: A]⏎(int a) => a, y]`, was already on one line on `main` (FMT-BREAK-014). A code fix that formats a node holding such a lambda gives the same layout through the same formatting path as the RH5101 result below.

### Existing tests whose expected value changes

Seven existing tests assert a *before* of this change and change their expected value; their names state the old outcome:

- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsStillWrapsTheParameterList` — FMT-STRUCT-029's former second example: `P`, `Q`, and `S` become one line each.
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsARecordParameterList` — `record R2([A]⏎[property: B] [C] int X, int Y)`, lists of different targets and a merge.
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALocalFunctionParameterList` — the local-function form of the merged case.
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` — the *before* of `N` above.
- `ListElementAttributeLayoutSinglePassTests.ParameterListSplitBySplitAttributeListsStaysSplit` — `void M([A]⏎[B] int x, int y)`.
- `AttributeListStructuralFinalOutputTests.LineBreakInsideTheFirstMergedListStillWrapsTheParameterList`, renamed in this run — `record R([A,⏎C] [B] int X, int Y)`, `void T([A⏎, C] [B] int x, int y)`, and the local function `L([A,⏎C] [B] int x, int y)`: the merge leaves one line break behind the merged list (FMT-STRUCT-029), which the line-break phase joins, so each list becomes one line, such as `void T([A, C, B] int x, int y)`, as `S` above.
- `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListStillWrapsTheParameterList`, renamed in this run — `void U([A⏎       ] [B] int x, int y)`: the line break in front of the first list's `]` is likewise moved behind the merged list and joined, so the list becomes `void U([A, B] int x, int y)`.

### Formatter — whitespace and line breaks in front of the first merged list's `]`

The merge used to keep the indentation in front of the first list's `]` as spaces inside the merged list, which only a second pass removed, and a blank line there kept the `]` on a line of its own. Now the merge's own output reads `[A, B]`. On a type parameter the final layout does not change, only the pass that reaches it; on an indexer parameter, and with a blank line in front of the `]`, the final layout changes too.

Input:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C<[A
         ] [B] T, U>
{
    int this[[A
              ] [B] int i, int j] => 0;

    void U([A
           ] [B] int x, int y) { }

    void V([A

           ] [B] int x, int y) { }
}
```

Before, first pass:

```csharp
class C<[A, B         ] T, U>
{
    int this[[A, B              ] int i,
             int j] => 0;

    void U([A, B           ] int x,
           int y)
    {
    }

    void V([A, B
            ] int x,
           int y)
    {
    }
}
```

Before, second pass and later (`V` is unchanged by the second pass):

```csharp
class C<[A, B] T, U>
{
    int this[[A, B] int i,
             int j] => 0;

    void U([A, B] int x,
           int y)
    {
    }

    void V([A, B
            ] int x,
           int y)
    {
    }
}
```

After, in one pass:

```csharp
class C<[A, B] T, U>
{
    int this[[A, B] int i, int j] => 0;

    void U([A, B] int x, int y)
    {
    }

    void V([A, B] int x, int y)
    {
    }
}
```

The *before* of `U` is the renamed test's former value above. The *before* of the indexer and of `V` contradicts FMT-BREAK-058 and FMT-STRUCT-029 as they stood on `main`: the line break the merge moves behind the merged list is in the gap FMT-BREAK-027 joins, which FMT-BREAK-058 does not count, and the merge must hold that line break behind the merged list, not in front of its `]`.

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

### A blank line behind the list and an index list around the lambda follow the same answer

A blank line between a parameter's attribute list and the token behind it is removed by the same join, so the list returns to one line, as for a single line break. An index list holding such a lambda is joined by FMT-BREAK-014 on the elements as the phase leaves them, so once the lambda's parameter list is on one line, the index list is on one line too. Both follow answer 1A's reason, that nothing is left to wrap the list once the join is made, and each gives exactly one output.

### A line break the phase removes inside an attribute list is not this change's

FMT-BREAK-062 counts only the line breaks the phase keeps inside an attribute list. A line break the phase removes there, such as the one in front of the `)` of `[A(1⏎)]`, is decided by the requirement that removes it; today the list stays on one line, and this change keeps that output.

### FMT-STRUCT-029 keeps the line break it keeps

The merge still keeps one line break where the author wrote one in the stretch it rewrites. That line break is the line-break phase's to place, which joins it under FMT-BREAK-027 and FMT-BREAK-062; the merge decides no line layout. No output changes through this choice.

### The boundary is the gap FMT-BREAK-027 joins

FMT-BREAK-062 is stated by the gap the join removes — between the `]` of a parameter's attribute list and the token behind it — rather than by a list of shapes: a line break inside an attribute list is not in that gap, and a comment, a directive, or disabled text in it keeps the line break (FMT-BREAK-001).

### The merge writes the merged list's `]` behind its last attribute

The merge removes the trivia behind every merged attribute, so the first list's `]` no longer starts a line; the whitespace and line breaks in front of it separated it from an attribute that now stands elsewhere. The merge drops them, and the line break among them is the one it keeps behind the merged list. A comment, a directive, or disabled text there already keeps the lists from being merged, so no other trivia can stand in front of that `]`. This gives the final layout in one pass, which FMT-PIPE-004 requires, on every owner the merge serves, an indexer parameter and a type parameter included. A blank line there is one of the line breaks the merge may drop, so `void V([A⏎⏎    ] [B] int x, int y)` follows answer 2A, as `void U` does.

### A lambda's own `param:` or `typevar:` list follows the same join

The maintainer answered 3A: a lambda whose own attribute list has a `param:` or `typevar:` target, followed by a line break, gets that list joined onto its line, and the list around the lambda returns to one line, as for a parameter's list; an own list without a target, or with `return:` or `method:`, keeps the output of `main`. The join was already made on `main` (these targets get the parameter layout on every owner); FMT-BREAK-027 now states it for the lambda, and FMT-BREAK-012 and FMT-BREAK-062 state the line break that does not count by its cause — a line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line — instead of by the parameter alone.

## Alternatives considered

- **Keep today's output (1B)** — rejected by the maintainer's answer: the same list would get two layouts depending on which join removed its only line break.
- **Only the line break behind the last attribute list, not between two lists (2B)** — rejected by the maintainer's answer: every attribute list of the parameter ends up on its line in both cases.
- **Only extend FMT-BREAK-012's list of joins that do not count** — rejected: the reach over the parameter-list kinds, the lambda in a list around it, and the boundary cases need their own examples.
- **Relax FMT-STRUCT-029 so the merge may drop every line break in the stretch** — rejected for this change: it changes no output, and the merge's contract is not what thoenissen/Reihitsu#2148 asks about.

# Tuple types stand on one line, and a wrapped head of a property or an indexer is reported

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-JOIN-003 (new), FMT-BREAK-097, FMT-BREAK-100, RH5401-001, RH5401-003, RH5401-004, RH5408-001, RH5408-002, RH5408-003, RH5408-005, RH5419-001, RH5419-003, RH5419-004, FMT-BREAK-037 (example only), FMT-BREAK-058 (reach and examples only), FMT-BLANK-019 (names the tuple type), FMT-BREAK-011, FMT-BREAK-024, FMT-BREAK-026 (rationale only) |
| Depends on | [The formatter wraps lines over the maximum line length at operators, conditional expressions, patterns, collections, and base lists, and lays out `for` headers and tuples whoever wrote their line breaks](wrap-remaining-constructs.md), [A declaration's head joins its type and its name, and the keywords of a delegate, an event, and an operator head](declaration-head-joins.md), [A comment or directive in a declaration's head is unsupported](unsupported-declaration-head-trivia.md), [RH5419's fix joins an indexer's parameter list only where the formatter does](rh5419-fix-follows-formatter.md) |

## What

**The formatter puts every tuple type on one line** (FMT-BREAK-100), wherever it stands and however long the line becomes, as it already does with a tuple expression. A line break behind a comment, a directive, or disabled text stays where the formatter does not refuse the input.

**RH5408, RH5401, and RH5419 report a line break in the head** — from the declaration's first modifier, or its type when it has none, through the name, or through the `[` of an indexer — when the formatter joins the gap it stands in. SHARED-JOIN-003 states this once for the three rules. A comment or a directive in such a gap does not silence the rule; the formatter refuses the declaration, so no code fix is offered.

**RH5408 no longer lets one line break hide another.** A line break the formatter keeps in the head, or one inside the initializer's value, is not reported by itself, but it no longer keeps the rule from reporting the line breaks next to it.

## Why

RH5408 stayed silent for every property with a wrapped signature because such a signature could not be put on one line, and RH5401 and RH5419 looked only at the lines from the name on. The formatter has since learned to join the line breaks of a declaration's head, so the reason no longer holds: `reihitsu-format` rewrote a declaration that no rule reported (thoenissen/Reihitsu#2120, thoenissen/Reihitsu#2124). This is a gap of the rules' own construct, not a new construct ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

A tuple type was the one tuple the formatter left wrapped. Asked about a property whose tuple type is wrapped, the maintainer stated that tuples are not wrapped in general.

The literal input of thoenissen/Reihitsu#2124, a comment between the type and the name, is refused by the formatter today (FMT-UNSUP-017), so the formatter output the issue quotes no longer occurs. What remains of it is the report without a fix (section 3) and the accessors behind a line break that stays (section 4).

## Visible output changes

Every *before* is the output of the code at 948447e, whose production code is `main`'s at dedcf31, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. The diagnostics and fixes of *after* are not built yet; each *after* that shows code compiles and is left unchanged by today's formatter, apart from members that whole-document formatting gives a block body and members for which no fix is offered.

### 1. Formatter — tuple types are joined

Input:

```csharp
using System;
using System.Collections.Generic;

using Pair = (int First,
              int Second);

class Base<T>
{
    protected T Value;
}

class C : Base<(int A,
                int B)>
{
    private (int X,

             int Y) _first;
    private (
        int X, int Y
        )[] _second;

    public (int X,
            int Y) A
    {
        get;
        set;
    }

    (int X,
     int Y) M((int A,
               int B) p, int q)
    {
        (int L,
         (int M,
          int N) K) t = default;
        var list = new List<(int A,
                             int B)>();
        var type = typeof((int,
                           int));

        foreach ((int A,
                  int B) item in list)
        {
        }

        return ((int A,
                 int B))p;
    }
}

delegate (int A,
          int B) Handler<T>()
    where T : Base<(int,
                    int)>;
```

Before:

```csharp
using System;
using System.Collections.Generic;

using Pair = (int First,
              int Second);

class Base<T>
{
    protected T Value;
}

class C : Base<(int A,
                int B)>
{
    private (int X,

             int Y) _first;
    private (
             int X, int Y
             )[] _second;

    public (int X,
            int Y) A { get; set; }

    (int X,
     int Y) M((int A,
               int B) p,
              int q)
    {
        (int L,
         (int M,
          int N) K) t = default;
        var list = new List<(int A,
                             int B)>();
        var type = typeof((int,
                           int));

        foreach ((int A,
                  int B) item in list)
        {
        }

        return ((int A,
                 int B))p;
    }
}

delegate (int A,
          int B) Handler<T>()
    where T : Base<(int,
                    int)>;
```

After:

```csharp
using System;
using System.Collections.Generic;

using Pair = (int First, int Second);

class Base<T>
{
    protected T Value;
}

class C : Base<(int A, int B)>
{
    private (int X, int Y) _first;
    private (int X, int Y)[] _second;

    public (int X, int Y) A { get; set; }

    (int X, int Y) M((int A, int B) p, int q)
    {
        (int L, (int M, int N) K) t = default;
        var list = new List<(int A, int B)>();
        var type = typeof((int, int));

        foreach ((int A, int B) item in list)
        {
        }

        return ((int A, int B))p;
    }
}

delegate (int A, int B) Handler<T>()
    where T : Base<(int, int)>;
```

The parameter list of `M` follows from the join: its first parameter no longer spans lines, so the list stays on one line (FMT-BREAK-063). A collection expression with a wrapped tuple type in an element still gets one element per line, as it does for every line break the formatter joins inside it.

A comment needs its line break, so this is unchanged:

```csharp
using System.Collections.Generic;

class C
{
    object M()
    {
        return new List<(int A, // c
                         int B)>();
    }
}
```

A comment inside the tuple type of a declaration, such as `(int X, // c⏎int Y) A { get; set; }`, stays refused as unsupported syntax.

No file under this repository's `src/` holds a wrapped tuple type.

### 2. RH5408, RH5401, RH5419 — a line break in front of the name, and between `this` and the `[`

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int
        A
    {
        get;
        set;
    }

    public
        int B { get; set; }

    (int X,
     int Y) D { get; set; }

    int
        E => 1;

    List<int
        > F => null;

    (int X,
     int Y) G => (1, 2);

    int
        H => 1
             + 2;

    int
        this[int i] => i;

    int this
        [long i] => 1;
}
```

Before: none of the members is reported.

After: `A`, `B`, and `D` are reported by RH5408, from the first modifier or the type to the closing `}`; `E`, `F`, `G`, and `H` by RH5401 and both indexers by RH5419, each as a whole member. The fixes give:

```csharp
using System.Collections.Generic;

class C
{
    public int A { get; set; }

    public int B { get; set; }

    (int X, int Y) D { get; set; }

    int E => 1;

    List<int> F => null;

    (int X, int Y) G => (1, 2);

    int
        H => 1
             + 2;

    int this[int i] => i;

    int this[long i] => 1;
}
```

`H` is offered no fix, as every property whose expression stays wrapped (RH5401-004).

A line break the formatter keeps is still not reported by itself:

```csharp
unsafe class C
{
    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> A { get; set; }
}
```

### 3. RH5408, RH5401, RH5419 — a comment or a directive at that line break

Input:

```csharp
using System.Collections.Generic;

class C
{
    public int // c
        A
    {
        get;
        set;
    }

    (int X, // c
     int Y) B { get; set; }

    public
#if DEBUG
#endif
        int D { get; set; }

    int // c
        E => 1;

    List<int // c
        > F => null;

    int // c
        this[int i] => i;
}
```

Before: none of the members is reported.

After: every member is reported, by RH5408, RH5401, and RH5419 in this order, and no code fix is offered. The formatter still refuses the file.

### 4. RH5408 — accessors on several lines behind a line break that stays

Input:

```csharp
unsafe class C
{
    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> A
    {
        get;
        set;
    }
}
```

Before: not reported.

After: reported from `delegate` to the closing `}`; the fix gives:

```csharp
unsafe class C
{
    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> A { get; set; }
}
```

### 5. RH5408 — an initializer's value on several lines

Input:

```csharp
class C
{
    int A
    {
        get;
        set;
    } = N(1,
          2);

    int B { get; set; } = N(1,
                            2);

    int
        D { get; set; } = N(1,
                            2);

    static int N(int a, int b) => a;
}
```

Before: not reported.

After: `A` and `D` are reported, from the type to the `;`; `B` is not. The fix gives:

```csharp
class C
{
    int A { get; set; } = N(1,
                            2);

    int B { get; set; } = N(1,
                            2);

    int D { get; set; } = N(1,
                            2);

    static int N(int a, int b) => a;
}
```

A line break directly in front of the value (`=⏎N(1,⏎2)`) or in front of the `;` behind it is not inside the value, so it is reported as well.

### 6. Code fixes that format a wrapped tuple type

Every code fix whose formatted code holds a wrapped tuple type now writes it on one line, as the formatter does. A fix that keeps the code around its change as written, such as the RH3202 fix with a method's return type, still keeps it.

- RH5401 and RH5419 offered no fix for a wrapped arrow behind a tuple type that stayed wrapped, and RH5419 none for a parameter with one. They now offer it: `(int X,⏎int Y) F⏎=> (1, 2);` becomes `(int X, int Y) F => (1, 2);`, and `int this[long a, (int X,⏎int Y) b] => 1;` becomes `int this[long a, (int X, int Y) b] => 1;`.
- The other fixes were measured on one file with wrapped tuple types in every kind of member and in several statements; the result changed for RH3004, RH5107, RH5108, RH5109, RH5303, RH5308, and RH5417. As an example, RH5108 and RH5109 on this input:

```csharp
class C
{
    void M(
        int a, (int A,
                int B) p)
    {
    }
}
```

Before:

```csharp
class C
{
    void M(int a,
           (int A,
            int B) p)
    {
    }
}
```

After:

```csharp
class C
{
    void M(int a, (int A, int B) p)
    {
    }
}
```

### 7. Rule pages

The pages of RH5401 and RH5419 ask for the whole signature on one line instead of only the arrow and the parameter list. The page of RH5408 names the modifiers, the type, and the name as parts of that line, and its sentence "A property whose initializer spans several lines by itself is not reported" becomes "Line breaks inside the initializer's value do not count: the value may span several lines."

## Decisions

### A line break in the head counts where the formatter joins it (maintainer)

The maintainer chose to report it in all three rules (question 1, option A), the gap between `this` and the `[` included (question 2, option A), although RH5419 left that gap out before: it was the one joined line break of an indexer no rule reported. A line break the formatter keeps does not count on its own.

### A comment or a directive in the head (maintainer)

The maintainer chose to report the member without a fix (question 3, option A), as RH5408 and RH5401 already do for a comment on one line in the same place. A comment between the name and the accessor list stays silent.

### Accessors behind a line break that stays, and in front of a wrapped value (maintainer)

The maintainer chose to report the whole declaration in both cases (question 4 and question 5, option A). The question showed a wrapped tuple type as the line break that stays; since tuple types are joined now, the function-pointer type of section 4 shows the case instead.

### Tuple types are not wrapped (maintainer)

The maintainer added that tuples are not wrapped in general, and confirmed the rule on inputs in every position, with the line breaks a comment needs as the exception. It supersedes the earlier decision that an authored line break in a tuple type stays ([wrap-remaining-constructs.md](wrap-remaining-constructs.md), section 14); that a tuple type is not broken because of its length stays (FMT-BREAK-097).

### Extend FMT-BREAK-100 instead of a new requirement

A tuple expression and a tuple type are joined for the same reason and in the same way, so one requirement holds both.

### One shared requirement for the head

The three rules draw the same boundary, so SHARED-JOIN-003 states it, by its cause: the formatter joins the gap. A gap the formatter learns to join later is covered without a change of the rules' specs.

## Alternatives considered

- **Keep the rules silent about the head** — rejected by the maintainer: the formatter puts the signature on one line, so the reason for the silence is gone.
- **Report only the accessor list when the head stays wrapped** — rejected by the maintainer: one location for the whole rule is easier to follow than two.
- **List the gaps that count** — rejected: a list misses members, and every join the formatter gains would make it stale.
- **Join a tuple type only in the head of a property or an indexer** — rejected by the maintainer, who asked for the rule in general.

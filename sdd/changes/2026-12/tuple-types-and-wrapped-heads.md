# Tuple types, function-pointer types, and array brackets stand on one line, and a wrapped head of a property or an indexer is reported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-102 (new), SHARED-JOIN-003 (new), FMT-BREAK-076, FMT-BREAK-097, FMT-BREAK-100, RH5401-001, RH5401-003, RH5401-004, RH5408-001, RH5408-002, RH5408-003, RH5408-005, RH5419-001, RH5419-003, RH5419-004, FMT-BREAK-014, FMT-BREAK-015, FMT-BREAK-031, FMT-BREAK-037, FMT-BREAK-054, FMT-BREAK-056, FMT-BREAK-058, FMT-BREAK-059, FMT-BREAK-063, FMT-BREAK-083, FMT-BLANK-019, FMT-INDENT-034, FMT-SPACE-043 (reach, examples, or the owner they name), FMT-BREAK-011, FMT-BREAK-024, FMT-BREAK-026, FMT-UNSUP-017 (rationale only) |
| Depends on | [The formatter wraps lines over the maximum line length at operators, conditional expressions, patterns, collections, and base lists, and lays out `for` headers and tuples whoever wrote their line breaks](wrap-remaining-constructs.md), [A declaration's head joins its type and its name, and the keywords of a delegate, an event, and an operator head](declaration-head-joins.md), [A comment or directive in a declaration's head is unsupported](unsupported-declaration-head-trivia.md), [RH5419's fix joins an indexer's parameter list only where the formatter does](rh5419-fix-follows-formatter.md) |

## What

**The formatter puts every tuple type on one line** (FMT-BREAK-100), wherever it stands and however long the line becomes, as it already does with a tuple expression. A line break behind a comment, a directive, or disabled text stays where the formatter does not refuse the input, and the tuple type then gets one element per line.

**The formatter joins the line breaks inside a function-pointer type and between the brackets of an array type** (FMT-BREAK-102), wherever the type stands. Brackets that hold a size (`new int[⏎3]`) stay as written.

**RH5408, RH5401, and RH5419 report a line break in the head** — from the declaration's first modifier, or its type when it has none, through the name, or through the `[` of an indexer. With the two joins above, no line break of a head is one the formatter keeps, so SHARED-JOIN-003 states the head once for the three rules as a check of its lines. A comment or a directive in the head does not silence the rule; the formatter refuses the declaration, so no code fix is offered.

**RH5408 looks past the initializer's value.** A line break, a comment, or a directive inside the value is not reported by itself, but it no longer keeps the rule from reporting the line breaks around it, and the fix leaves the value's comments and directives where they are.

## Why

RH5408 stayed silent for every property with a wrapped signature because such a signature could not be put on one line, and RH5401 and RH5419 looked only at the lines from the name on. The formatter has since learned to join the line breaks of a declaration's head, so the reason no longer holds: `reihitsu-format` rewrote a declaration that no rule reported (thoenissen/Reihitsu#2120, thoenissen/Reihitsu#2124). This is a gap of the rules' own construct, not a new construct ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

A tuple type was the one tuple the formatter left wrapped. Asked about a property whose tuple type is wrapped, the maintainer stated that tuples are not wrapped in general. A function-pointer type and the brackets of an array type were the last places in which the formatter kept a line break in a head: every other part of a type was joined already, so a rule that reports what the formatter joins would have had to know which line breaks it keeps.

The literal input of thoenissen/Reihitsu#2124, a comment between the type and the name, is refused by the formatter today (FMT-UNSUP-017), so the formatter output the issue quotes no longer occurs. What remains of it is the report without a fix (section 4) and the accessors in front of a value on several lines (section 5).

## Visible output changes

Every *before* is the output of the code at 948447e, whose production code is `main`'s at dedcf31, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. The *after* is not built yet; each *after* that shows code compiles and is left unchanged by today's formatter, apart from members that whole-document formatting gives a block body and members for which no fix is offered.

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

Two more layouts follow from the join by unchanged requirements: the base list behind a primary constructor's parameter list that no longer spans lines stays on its line (FMT-BREAK-087), and an accessor list with an attribute stays on the line of a declaration that no longer spans lines (FMT-BREAK-024), as it does behind `int⏎D` today.

Input:

```csharp
using System;

class B(object o)
{
    protected object O { get; } = o;
}

class C((int A,
         int B) p) : B(p)
{
    (int X,
     int Y) D { [Obsolete] get; set; }
}
```

Before:

```csharp
using System;

class B(object o)
{
    protected object O { get; } = o;
}

class C((int A,
         int B) p)
    : B(p)
{
    (int X,
     int Y) D
    {
        [Obsolete]
        get;
        set;
    }
}
```

After:

```csharp
using System;

class B(object o)
{
    protected object O { get; } = o;
}

class C((int A, int B) p) : B(p)
{
    (int X, int Y) D { [Obsolete] get; set; }
}
```

A comment needs its line break. The tuple type then gets one element per line, and so does a tuple type around it.

Input, unchanged before:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B)>();
        var b = new List<(int A, // c
                          int B, int D)>();
        var d = new List<(int A,
                          int B, // c
                          int D)>();
        var e = new List<((int A, // c
                           int B) X, int Y)>();
        var f = new List<(int A, /* c */ int B,
                          int D)>();
    }
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B)>();
        var b = new List<(int A, // c
                          int B,
                          int D)>();
        var d = new List<(int A,
                          int B, // c
                          int D)>();
        var e = new List<((int A, // c
                           int B) X,
                          int Y)>();
        var f = new List<(int A, /* c */ int B, int D)>();
    }
}
```

A comment inside the tuple type of a declaration, such as `(int X, // c⏎int Y) A { get; set; }`, stays refused as unsupported syntax.

No file under this repository's `src/` holds a wrapped tuple type.

### 2. Formatter — function-pointer types and the brackets of an array type are joined

Input:

```csharp
using System;

unsafe class C
{
    public int[
        ] A { get; set; }

    delegate*
        <int, void> B { get; set; }

    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> D { get; set; }

    Func<int[
         ],
         string> E { get; set; }

    void M(void* p)
    {
        int[
            ] a = null;
        int[,
            ] b = null;
        var c = new int[
            3];
        var d = new int[3][
            ];
        var e = (delegate
            * unmanaged
            [Cdecl]
            <int, void>)p;

        N(new int[
          ] { 1 }, 2);

        var g = typeof(int[ // c
            ]);
        var h = (delegate* // c
            unmanaged
            [Cdecl]<int, void>)p;
    }

    void N(int[] a, int b)
    {
    }
}
```

Before:

```csharp
using System;

unsafe class C
{
    public int[
        ] A { get; set; }

    delegate*
        <int, void> B { get; set; }

    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> D { get; set; }

    Func<int[
         ],
         string> E { get; set; }

    void M(void* p)
    {
        int[
            ] a = null;
        int[,
            ] b = null;
        var c = new int[
            3];
        var d = new int[3][
            ];
        var e = (delegate
            * unmanaged
                [Cdecl]
            <int, void>)p;

        N(new int[
          ] { 1 },
          2);

        var g = typeof(int[ // c
            ]);
        var h = (delegate* // c
            unmanaged
                [Cdecl]<int, void>)p;
    }

    void N(int[] a, int b)
    {
    }
}
```

After:

```csharp
using System;

unsafe class C
{
    public int[] A { get; set; }

    delegate*<int, void> B { get; set; }

    delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> D { get; set; }

    Func<int[], string> E { get; set; }

    void M(void* p)
    {
        int[] a = null;
        int[,] b = null;
        var c = new int[
            3];
        var d = new int[3][];
        var e = (delegate* unmanaged[Cdecl]<int, void>)p;

        N(new int[] { 1 }, 2);

        var g = typeof(int[ // c
            ]);
        var h = (delegate* // c
            unmanaged[Cdecl]<int, void>)p;
    }

    void N(int[] a, int b)
    {
    }
}
```

The brackets of `c` hold a size and stay as written, and the line breaks behind a comment stay in `g` and `h`. The argument list of `N` follows from the join: its first argument no longer spans lines (FMT-BREAK-063). A comment inside the type of a declaration, such as `int[ // c⏎] H { get; set; }`, stays refused as unsupported syntax.

A comment in the calling conventions or in the parameter list of a function-pointer type inside an expression leaves that list as written; the line breaks outside the list are joined. Input:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate*
            unmanaged[Cdecl, // c
                      SuppressGCTransition,
                      MemberFunction]
            <int, void>)p;
        var b = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition, MemberFunction]<int, void>)p;
        var d = (delegate*
            <int, // c
             int,
             void>)p;
        var e = (delegate*<int, // c
                           int, void>)p;
        var f = (delegate*<int, // c
                           void>)p;
    }
}
```

Before: unchanged.

After:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition,
                                     MemberFunction]<int, void>)p;
        var b = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition, MemberFunction]<int, void>)p;
        var d = (delegate*<int, // c
                           int,
                           void>)p;
        var e = (delegate*<int, // c
                           int, void>)p;
        var f = (delegate*<int, // c
                           void>)p;
    }
}
```

No file under this repository's `src/` holds such a line break.

### 3. RH5408, RH5401, RH5419 — a line break in front of the name, and between `this` and the `[`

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

The line breaks of section 2 are reported in a head as well. Input:

```csharp
using System;

unsafe class C
{
    public int[
        ] A { get; set; }

    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> B
    {
        get;
        set;
    }

    delegate*
        <int, void> D => null;

    Func<int[
         ],
         string> this[int i] => null;
}
```

Before: none of the members is reported.

After: `A` and `B` are reported by RH5408, `D` by RH5401, and the indexer by RH5419. The fixes give:

```csharp
using System;

unsafe class C
{
    public int[] A { get; set; }

    delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> B { get; set; }

    delegate*<int, void> D => null;

    Func<int[], string> this[int i] => null;
}
```

### 4. RH5408, RH5401, RH5419 — a comment or a directive at that line break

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

    int[ // c
        ] H { get; set; }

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

### 5. RH5408 — line breaks, comments, and directives inside an initializer's value

Input:

```csharp
using System.Collections.Generic;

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

    public Dictionary<int, string> E
    {
        get;
        set;
    } = new Dictionary<int, string>
        {
            // The default name
            [0] = "none"
        };

    int F
    {
        get;
        set;
    } = N(/* first */ 1, 2);

    int G { get; set; } = N(/* first */ 1,
                            2);

    static int N(int a, int b) => a;
}
```

Before: none of the members is reported.

After: `A`, `D`, `E`, and `F` are reported, from the first modifier or the type to the `;`; `B` and `G` are not, because their only line break is inside the value. The fix gives:

```csharp
using System.Collections.Generic;

class C
{
    int A { get; set; } = N(1,
                            2);

    int B { get; set; } = N(1,
                            2);

    int D { get; set; } = N(1,
                            2);

    public Dictionary<int, string> E { get; set; } = new Dictionary<int, string>
                                                     {
                                                         // The default name
                                                         [0] = "none"
                                                     };

    int F { get; set; } = N(/* first */ 1, 2);

    int G { get; set; } = N(/* first */ 1,
                            2);

    static int N(int a, int b) => a;
}
```

A directive inside the value is treated like the comment. The neighbours:

| Input (`⏎` is a line break) | Before | After |
|---|---|---|
| `int H { get; set; } =⏎N(1,⏎2);` or a line break in front of the `;` behind the value | not reported | reported, joined by the fix |
| `int I⏎{⏎get;⏎set;⏎} = 1⏎+ 2 /* c */;` | not reported | reported, no code fix offered, as for a value on one line |
| `int J⏎{⏎get;⏎set;⏎} = true ? // c⏎1 : 2;`, a comment in a place inside the value where the formatter refuses it | not reported | reported, no code fix offered |
| `int K⏎{⏎get; // c⏎set;⏎} = 1;` | not reported | not reported |
| `int L⏎{⏎get;⏎set;⏎} = // c⏎1;` | not reported | not reported |

### 6. Code fixes that format one of these types

Every code fix whose formatted code holds a wrapped tuple type, function-pointer type, or array bracket pair now writes it on one line, as the formatter does. A fix that keeps the code around its change as written, such as the RH3202 fix with a method's return type, still keeps it.

- RH5401 and RH5419 offered no fix for a wrapped arrow behind a tuple type that stayed wrapped, and RH5419 none for a parameter with one; the same held for a function-pointer type and an array type. They now offer it: `(int X,⏎int Y) F⏎=> (1, 2);` becomes `(int X, int Y) F => (1, 2);`, and `int this[long a, (int X,⏎int Y) b] => 1;` becomes `int this[long a, (int X, int Y) b] => 1;`, and `int[⏎] F⏎=> null;` becomes `int[] F => null;`.
- The other fixes were measured on one file with wrapped tuple types in every kind of member and in several statements; the result changed for RH3004, RH5107, RH5108, RH5109, RH5303, RH5308, and RH5417. The same measurement on a file with line breaks in function-pointer types and array brackets changed the result for RH3004, RH5101, RH5102, RH5107, RH5108, RH5109, RH5111, RH5301, RH5305, and RH5308. Both lists name what the two files showed and are not complete. As an example, RH5108 and RH5109 on this input:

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

### 7. Rule pages and the CLI README

The pages of RH5401 and RH5419 ask for the whole signature on one line instead of only the arrow and the parameter list. The page of RH5408 names the modifiers, the type, and the name as parts of that line, and its sentence "A property whose initializer spans several lines by itself is not reported" becomes "Line breaks inside the initializer's value do not count: the value may span several lines."

The CLI README names the tuple type next to the tuple that stands on one line.

## Decisions

### A line break in the head is reported (maintainer)

The maintainer chose to report it in all three rules, the gap between `this` and the `[` included, although RH5419 left that gap out before: it was the one joined line break of an indexer no rule reported.

### Function-pointer types and array brackets are joined (maintainer)

The maintainer chose to join the line breaks inside a function-pointer type and between an array type's brackets, wherever the type stands, instead of leaving them and keeping the rules silent about them: every line break in front of the name is then treated alike. Brackets that hold a size stay as written.

### A comment or a directive in the head (maintainer)

The maintainer chose to report the member without a fix, as RH5408 and RH5401 already do for a comment on one line in the same place. A comment between the name and the accessor list stays silent.

### Accessors in front of a wrapped value (maintainer)

The maintainer chose to report the whole declaration when its accessors stand on several lines next to a line break that stays. For a line break that stays in the head, the question showed a wrapped tuple type; since every line break of a head is joined now, only the one inside the initializer's value is left.

### A comment or a directive inside the initializer's value (maintainer)

The maintainer chose to report the property and to leave the comment inside the value: what the value looks like says nothing about the accessors, as decided for its line breaks. A comment between the accessors or in front of the value keeps the rule silent.

### The rule pages say what counts (maintainer)

The new texts of the rule pages follow the answers that change the reports, and the maintainer chose those answers with their effect on the pages stated:

- The pages of RH5401 and RH5419 say that the line breaks in front of the name count, as *A line break in the head is reported* decides. On the page of RH5419 this includes the line break between `this` and the `[`.
- The page of RH5408 says that line breaks inside the initializer's value do not count, as *Accessors in front of a wrapped value* decides.

The page of RH5408 also names the modifiers, the type, and the name as parts of the line. The question named only the other two pages for this; the text follows the same answer, which holds for all three rules.

### Tuple types are not wrapped (maintainer)

The maintainer added that tuples are not wrapped in general, and confirmed the rule on inputs in every position, with the line breaks a comment needs as the exception. It supersedes the earlier decision that an authored line break in a tuple type stays ([wrap-remaining-constructs.md](wrap-remaining-constructs.md), section 14); that a tuple type is not broken because of its length stays (FMT-BREAK-097).

### A tuple type that a comment keeps on several lines (maintainer)

The maintainer chose one element per line, as for a tuple value, over keeping only the comment's line break. With a comment in a nested tuple type, the outer elements get lines of their own too.

### Extend FMT-BREAK-100 instead of a new requirement

A tuple expression and a tuple type are joined for the same reason and in the same way, so one requirement holds both.

### One requirement for function-pointer types and array brackets

Both joins have one reason and one answer, so FMT-BREAK-102 holds both. FMT-BREAK-054 keeps the gap in front of an array's `[`, in which a comment is refused wherever the type stands.

### A comment in a list of a function-pointer type leaves the list as written

A comment in the calling conventions or the parameter list of a function-pointer type is a rare input, so the list keeps its line breaks after a cheap check, as a type argument list with a comment does. It gets no layout of its own, unlike a tuple type, for which the maintainer chose one element per line.

### One shared requirement for the head

The three rules draw the same boundary, so SHARED-JOIN-003 states it. It asks only whether the head spans several lines, not which line breaks the formatter joins: an analyzer cannot decide the latter, and with every gap of a head joined it does not have to.

## Alternatives considered

- **Keep the rules silent about the head** — rejected by the maintainer: the formatter puts the signature on one line, so the reason for the silence is gone.
- **Report only the accessor list when the head stays wrapped** — rejected by the maintainer: one location for the whole rule is easier to follow than two.
- **Report only the line breaks the formatter joins, and keep it from joining a function-pointer type and array brackets** — rejected by the maintainer: two places in front of the name would be treated unlike all others, and the rules would have to model which line breaks the formatter keeps.
- **List the gaps that count** — rejected: a list misses members.
- **Keep RH5408 silent for a comment inside the initializer's value** — rejected by the maintainer: the comment stays inside the value, so it is no reason against joining the accessors.
- **Keep only the comment's line break in a tuple type** — rejected by the maintainer: a tuple value gets one element per line there.
- **Join a tuple type only in the head of a property or an indexer** — rejected by the maintainer, who asked for the rule in general.

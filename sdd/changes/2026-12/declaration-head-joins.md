# A declaration's head joins its type and its name, and the keywords of a delegate, an event, and an operator head

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-056, FMT-BREAK-057, FMT-SPACE-021, RH5419-004, FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-BREAK-041 (clarified), FMT-BREAK-048 (clarified), FMT-STRUCT-021 (examples only) |
| Depends on | [unowned-gap-joins.md](unowned-gap-joins.md) |

## What

The line-break phase joins a line break between a declaration's type and the name it declares (FMT-BREAK-056). This covers a variable declaration's type and its first declarator, which includes fields, event fields, locals, `using` declarations and statements, `for` initializers, and `fixed` statements. It also covers:

- a property's, an indexer's, and an event's type and its name or `this`;
- a method's, a local function's, a delegate's, and an operator's return type and its name or `operator` keyword;
- a `foreach` loop variable, a `catch` declaration, a declaration expression, a declaration pattern, a `var` pattern, and a typed range variable of a `from` or `join` clause.

Before this change, the line behind such a break stayed a continuation line (FMT-INDENT-034). Only parameters and tuple elements were already joined (FMT-BREAK-015), and they stay FMT-BREAK-015's.

The phase also joins the line break behind the keyword of a delegate, an event, or an operator head (FMT-BREAK-057): behind `delegate`, `event`, `implicit`/`explicit`, `operator`, and `checked`.

A comment, a directive, or disabled text in one of these gaps keeps the line break (FMT-BREAK-001). Nothing new is refused. Inside a variable declaration, a comment was already refused (FMT-UNSUP-004), and it still is.

The horizontal-spacing phase writes one space between a member's type and what the member declares, as it already did for a variable's type and name (FMT-SPACE-021). This applies to the return type of a method, a local function, a delegate, and an operator, and to the type of a property, an indexer, and an event with an accessor list. It applies to the space a join leaves and to a declaration the author wrote on one line without the space.

Every code fix that lays out its result through the formatter now produces the joined head wherever its result holds a declaration's head, because each such fix formats as the formatter does. This needs no change to any fix's requirement. The results shown under *Code-fix results* (RH3202, RH7101, RH3205, RH2001, RH5419, and RH5401) are examples, and the fixes named here are the ones measured, not a complete list. Besides the examples, RH3206, RH3208, RH3209, RH3210, RH5110, RH5113, and RH5417 were measured to keep the line break behind the type, or behind `implicit`, in their results before this change. RH5111's result does not change, because its target starts behind the gap. The RH5419 fix is now offered for an indexer whose only line break outside the parameter list stands between the type and `this` (RH5419-004).

## Why

thoenissen/Reihitsu#1829 and thoenissen/Reihitsu#2102 asked whether the gap between a declaration's type and its name should be joined. The two issues recommended opposite options. The formatter already joined the gaps around this one: every modifier gap in front of the type (FMT-BREAK-041), and the type and name of a parameter and of a tuple element (FMT-BREAK-015). So the line behind the type was the one place where a declaration's head stayed split, and that line read as a statement of its own. The maintainer chose to join it on every declaration kind, together with the keyword gaps of a delegate, event, or operator head. The maintainer also chose to keep a comment in these gaps rather than refuse the input. The shared join guard (FMT-BREAK-001) already keeps such a line, and refusing the shape would let no special case go (`sdd/policy.md`, *Special cases do not grow the source*).

Once the type and the name are joined, a type that ends in `?`, `]`, `>`, `*`, or `)` stands directly against the name under the minimal join separator (FMT-BREAK-031): `int?⏎Get()` would become `int?Get()`. FMT-SPACE-021 already spaced a variable's type from its name for this reason. It now does the same for a member's type.

## Visible output changes

Every *before* below is the output of `main` at 5662d19, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* is derived from the requirements, because the change is not built yet.

### The type and the name are joined

```csharp
using System;

class C
{
    private int
        _f;

    public event Action
        E;

    public int
        Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        int
            x = 1;
        var
            y = 2;
        foreach (var
            z in xs)
        {
        }
        try
        {
        }
        catch (Exception
            e)
        {
        }
    }
}
```

Before:

```csharp
using System;

class C
{
    private int
        _f;

    public event Action
        E;

    public int
        Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        int
            x = 1;
        var
            y = 2;

        foreach (var
            z in xs)
        {
        }

        try
        {
        }
        catch (Exception
            e)
        {
        }
    }
}
```

After:

```csharp
using System;

class C
{
    private int _f;

    public event Action E;

    public int Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        int x = 1;
        var y = 2;

        foreach (var z in xs)
        {
        }

        try
        {
        }
        catch (Exception e)
        {
        }
    }
}
```

The same holds for:

- an indexer (`int⏎this[int i]`) and an operator's return type (`C⏎operator +`);
- a local function, a declaration pattern (`o is int⏎i`), a `var` pattern (`o is var⏎v`), a deconstruction (`var⏎(a, b) = t`), and a typed range variable (`from int⏎w in xs`).

FMT-BREAK-056 shows them, and each was kept as written before.

### Only the first declarator joins, and a designation behind a pattern is not joined

```csharp
class C
{
    void M(object o)
    {
        int
            x1 = 1,
            x2 = 2;
        if (o is { }
            r)
        {
        }
    }
}
```

Before: unchanged, apart from the blank line in front of `if`.

After:

```csharp
class C
{
    void M(object o)
    {
        int x1 = 1,
            x2 = 2;

        if (o is { }
            r)
        {
        }
    }
}
```

### The keyword of a delegate, an event, or an operator head joins the token behind it

```csharp
using System;

delegate
    int D();

class C
{
    public event
        Action E;

    public static C operator
        -(C a, C b)
    {
        return a;
    }

    public static implicit
        operator
        int(C c)
    {
        return 0;
    }
}
```

Before: unchanged.

After:

```csharp
using System;

delegate int D();

class C
{
    public event Action E;

    public static C operator -(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }
}
```

### A comment in the gap keeps the line break

```csharp
class C
{
    public int // c
        Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        foreach (var /* c */
            z in xs)
        {
        }
    }
}
```

Before and after: unchanged. Nothing visible changes here; the maintainer's decision is recorded under *Decisions*.

### A property's accessor list and a split field follow the joined head

```csharp
using System.Collections.Generic;

class C
{
    public int
        P { get; set; }

    private Dictionary<string, List<int>>
        _map1, _map2 = new();
}
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    public int
        P
    {
        get;
        set;
    }

    private Dictionary<string, List<int>>
        _map1;
    private Dictionary<string, List<int>>
        _map2 = new();
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }

    private Dictionary<string, List<int>> _map1;
    private Dictionary<string, List<int>> _map2 = new();
}
```

### A member's type is spaced from its name

```csharp
class C
{
    public int?Get()
    {
        return 1;
    }

    public int[]P { get; set; }

    public static C?operator +(C a, C b)
    {
        return a;
    }
}
```

Before: unchanged.

After:

```csharp
class C
{
    public int? Get()
    {
        return 1;
    }

    public int[] P { get; set; }

    public static C? operator +(C a, C b)
    {
        return a;
    }
}
```

### Code-fix results

Every fix that formats a declaration through the formatter joins its head, as the formatter does. The results below are examples of that principle. *What* names the other fixes measured; any further fix whose formatted result holds a declaration's head changes in the same way.

RH3202 · Expression-style methods should not be used:

```csharp
class C
{
    public int
        Get() => 1;

    public int?Find() => 1;
}
```

Before:

```csharp
class C
{
    public int
        Get()
    {
        return 1;
    }

    public int?Find()
    {
        return 1;
    }
}
```

After:

```csharp
class C
{
    public int Get()
    {
        return 1;
    }

    public int? Find()
    {
        return 1;
    }
}
```

RH7101 · the field split:

```csharp
class C
{
    private int
        _a, _b;
}
```

Before:

```csharp
class C
{
    private int
        _a;
    private int
        _b;
}
```

After:

```csharp
class C
{
    private int _a;
    private int _b;
}
```

RH3205 · Expression style operators should not be used:

```csharp
class C
{
    public static C
        operator +(C a, C b) => a;
}
```

Before:

```csharp
class C
{
    public static C
        operator +(C a, C b)
    {
        return a;
    }
}
```

After:

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }
}
```

RH2001 · Private auto-implemented properties should not be used:

```csharp
class C
{
    private int
        Value { get; set; }
}
```

Before:

```csharp
class C
{
    private int
        _value;
}
```

After:

```csharp
class C
{
    private int _value;
}
```

RH5419 · Expression style get-only indexers should be single lined:

```csharp
class C
{
    int
        this[double a,
             double b] => 1;
}
```

Before: reported, and no code fix is offered.

After:

```csharp
class C
{
    int this[double a, double b] => 1;
}
```

RH5401 · Expression style get-only properties should be single lined. RH5401-004 withholds the fix only where the expression stays wrapped, so its text is unchanged:

```csharp
class C
{
    int
        P
        => 1;
}
```

Before: reported, and no code fix is offered.

After:

```csharp
class C
{
    int P => 1;
}
```

## Decisions

### The type and the name are joined on every declaration kind

The maintainer answered the shape question of this run with option A: join the gap between a declaration's type and its name on every declaration kind, keeping later declarators on their lines. The lead then decided two more kinds under the maintainer's standing instruction to take the recommended option, because they follow the same principle: a typed range variable of a `from` or `join` clause, and the `var` of a `var` pattern. Both write a type, or `var`, directly in front of the name they declare. A designation behind a recursive or list pattern stands behind a pattern, not a type, and is not joined.

### The keywords of a delegate, an event, and an operator head are joined

The maintainer answered with option A: join the gaps behind `delegate`, `event`, `implicit`/`explicit`, `operator`, and `checked`, together with the gap behind the type.

### A comment in these gaps keeps the line break

The maintainer answered with option A: a comment, a directive, or disabled text in the gap keeps its line break, and nothing new is declared unsupported. Option B, refusing the input, would have let no special case go.

### A member's type is spaced from its name

The lead decided this under the maintainer's standing instruction to take the recommended option. Without it, a joined `int?⏎Get()` would read `int?Get()`, which differs from the same method written with a space. FMT-SPACE-021 now spaces every declared name behind a type alike (FMT-PIPE-014), also where the author wrote no space.

## Alternatives considered

- **Keep the line break, as thoenissen/Reihitsu#1829 recommended** — rejected by the maintainer. The head stayed split at the one gap the formatter did not join, and the argument for keeping a long type's line applied equally to parameters, which are joined.
- **Join only the type and the name, not the head keywords** — rejected by the maintainer. A head would still split at a keyword while the gaps on both sides of it join.
- **Refuse a comment, a directive, or disabled text in these gaps, as for the gaps of FMT-BREAK-041** — rejected by the maintainer. The shared join guard already keeps the line, so refusing would add a refusal without deleting a special case.
- **Write the space in the join itself** — rejected. FMT-BREAK-031 leaves every space to FMT-SPACE, and the same declaration written on one line would then be spaced differently from a joined one.
- **Extend FMT-BREAK-041's list with these gaps** — rejected. Every gap of FMT-BREAK-041 refuses a comment (FMT-UNSUP-017), while these keep it, so they are separate requirements.

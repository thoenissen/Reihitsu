# One space behind a comment that follows an opening bracket or a `->`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-013, FMT-SPACE-045 |

## What

The formatter puts exactly one space between a comment that follows an opening bracket and the token behind the comment, also where the author wrote none (FMT-SPACE-045). It does so behind every `(` and `[`, behind the `<` of a type argument list, a type parameter list, and a function pointer's parameter list, and behind the `->` of a pointer member access. Until now, the bracket's own rule, which allows no space behind it, was applied behind the comment as well, so `M(/* c */ a)` became `M(/* c */a)`.

The gap stays without a space when the token behind the comment itself takes no space in front of it: `M(/* c */ )` still becomes `M(/* c */)`. FMT-SPACE-013 names the new requirement as an exception, and its example changes with it.

## Why

A bracket is tight because it belongs to the code it encloses. A comment behind it separates the two already, and removing the space behind the comment only glued the comment to the code. The first argument or parameter was the one place in a list where that happened: behind a comma, `M(a, /* c */ b)` always had its space.

## Visible output changes

### Formatter — a comment behind an opening bracket (FMT-SPACE-045)

```csharp
using System;

class A : Attribute;

class C
{
    [/* c */ Obsolete]
    void M(/* c */ [A] int a, int[] b, Func<int, int> f)
    {
        M(/*name:*/a, b, f);
        M(1, [/* c */ 1, 2], /* c */ static (int x) => x);
        N(/* lead */ static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
        N(/* open
             close */ f);

        var t = (/* c */ a, 2);
        var u = b[/* c */ a];
        var v = b[/* c */ ..2];

        if (/* c */ a > 1)
        {
            O</* c */ int>();
        }
    }

    void N(Func<int, int> f)
    {
    }

    void O</* c */ T>()
    {
    }
}
```

Before:

```csharp
using System;

class A : Attribute;

class C
{
    [/* c */Obsolete]
    void M(/* c */[A] int a, int[] b, Func<int, int> f)
    {
        M(/*name:*/a, b, f);
        M(1, [/* c */1, 2], /* c */ static (int x) => x);
        N(/* lead */static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
        N(/* open
             close */f);

        var t = (/* c */a, 2);
        var u = b[/* c */a];
        var v = b[/* c */..2];

        if (/* c */a > 1)
        {
            O</* c */int>();
        }
    }

    void N(Func<int, int> f)
    {
    }

    void O</* c */T>()
    {
    }
}
```

After:

```csharp
using System;

class A : Attribute;

class C
{
    [/* c */ Obsolete]
    void M(/* c */ [A] int a, int[] b, Func<int, int> f)
    {
        M(/*name:*/ a, b, f);
        M(1, [/* c */ 1, 2], /* c */ static (int x) => x);
        N(/* lead */ static (int x) => x + 1);
        N(/* lead */ static (int x) => x + 1);
        N(/* open
             close */ f);

        var t = (/* c */ a, 2);
        var u = b[/* c */ a];
        var v = b[/* c */ ..2];

        if (/* c */ a > 1)
        {
            O</* c */ int>();
        }
    }

    void N(Func<int, int> f)
    {
    }

    void O</* c */ T>()
    {
    }
}
```

A comment behind the `<` of a function pointer and behind the `->` of a pointer member access changes alike:

```csharp
unsafe struct S
{
    public int V;

    static int M(S* p, void* o)
    {
        var f = (delegate*</* c */ int, void>)o;

        return p->/* c */ V;
    }
}
```

Before: `(delegate*</* c */int, void>)o` and `p->/* c */V`.

After: unchanged.

The code behind the comment moves one column to the right, and lines aligned to that code move with it. A line that becomes longer than the maximum line length by this space is wrapped as any other such line (FMT-BREAK-077).

### Code fixes

A code fix writes the space in the code it lays out as the formatter does (SHARED-FIX-007); code it keeps as written keeps its gaps. The RH2001, RH3202, RH5111, and RH7101 fixes are examples; every other fix that formats code with such a comment changes the same way. RH7101 splits a combined field:

```csharp
class C
{
    private int _x = Offset(/* horizontal */ 1), _y;

    private static int Offset(int value)
    {
        return value;
    }
}
```

Before, the declaration becomes:

```csharp
    private int _x = Offset(/* horizontal */1);
    private int _y;
```

After, it becomes:

```csharp
    private int _x = Offset(/* horizontal */ 1);
    private int _y;
```

RH3202 keeps the signature as written and lays out the body, so `int N(/* c */int a) => Get(/* c */ a);` keeps its `(/* c */int a)`, and its body changes from `return Get(/* c */a);` to `return Get(/* c */ a);`. The RH5111 fix writes `A[/* i */ 0] = 1;` instead of `A[/* i */0] = 1;`, and the RH2001 fix writes `Offset(/* three */ 3)` instead of `Offset(/* three */3)`.

### Analyzer diagnostics

No rule and no rule page changes. Of the spacing rules (RH6001 to RH6024), only RH6009 reports the form without a space: it reports a `{` directly behind a comment (RH6009-001), and behind an opening bracket such a `{` starts a property pattern. There the formatter removed the space that the RH6009 fix inserts, so the two undid each other. No spacing rule reports the form with the space.

```csharp
class C
{
    bool M(object o)
    {
        return o is (/* c */ { });
    }
}
```

Before, the formatter writes this, and RH6009 reports the `{`:

```csharp
class C
{
    bool M(object o)
    {
        return o is (/* c */{ });
    }
}
```

After: unchanged, and RH6009 reports nothing. The same holds behind the `[` of a list pattern, `[/* c */ { }, ..]`.

## Decisions

### Always one space

The maintainer chose exactly one space behind the comment, also where the author wrote none (question 1, answer A): `M(/*name:*/a)` becomes `M(/*name:*/ a)`. The gaps shown next to the question keep their output: `F(/* c */)`, `F(a /* c */)`, `typeof /* c */(int)`, and `F(a, /* c */ b)`.

### Every opening bracket and the `->`

The maintainer chose every place in the list, not only parameter and argument lists (question 2, answer A): every `(`, every `[`, the `<` of type arguments, type parameters, and function pointers, and the `->` of a pointer member access. This covers a property pattern behind the comment: `o is (/* c */ { })` keeps its space.

### Decided by the token that asks for no space

The exception for a closing bracket, a comma, or a semicolon is stated by its cause: the token behind the comment itself takes no space in front of it. The `..` of a range without a left operand starts its expression and is no such token, so `b[/* c */ ..2]` gets the space, as `F(a, /* c */ ..2)` does. FMT-SPACE-002 places FMT-SPACE-045 with the no-space rules, so it decides that gap before the range rule (FMT-SPACE-040).

### The alignment comma of an interpolation stays tight

`{a,/* d */ 3}` still becomes `{a,/* d */3}`. FMT-SPACE-008 allows no space behind that comma, and RH6002-003 with RH6002-004 reports one behind the comment.

## Alternatives considered

- **Keep the author's space and write none where there was none** — rejected by the maintainer: the output would depend on how the author typed the comment.
- **Keep the output without a space** — rejected by the maintainer.
- **Only parameter and argument lists** — rejected by the maintainer: the same comment would be spaced in `b[/* c */ a]` and glued in `(/* c */a, 2)`.
- **Declare a comment behind an opening bracket unsupported** — rejected: it makes no special case unnecessary, and such a shape is not declared.

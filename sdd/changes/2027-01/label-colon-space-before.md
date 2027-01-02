# No space in front of a label's colon

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-042, FMT-SPACE-047, SHARED-TOUCH-002, SHARED-TOUCH-003 |
| Depends on | [One space behind a label's colon in front of the statement on its line](../2026-12/label-colon-spacing.md) |

## What

The formatter removes the space in front of the colon that ends a label: a `case` label, a pattern `case` label, a `default` label, and the label of a labeled statement (FMT-SPACE-047). Until now, no rule decided that gap, so it kept a space the author wrote.

- A comment in the gap keeps its place. The space between the comment and the colon is removed, and the one in front of the comment stays (FMT-SPACE-013, FMT-SPACE-014).
- A line break between the label and its colon is kept, with the rest of that gap (FMT-SPACE-001).

FMT-SPACE-002's order of rules names the new requirement next to FMT-SPACE-042, which decides the gap behind the colon and now points to it.

A comment may still touch a label's colon. SHARED-TOUCH-002 now allows it instead of SHARED-TOUCH-003, because a spacing requirement decides the gap now. RH6025 reports the same comments as before.

## Why

FMT-SPACE-042 decides the gap behind a label's colon, but the gap in front of it was left to the author, so `case 3:` and `case 4 :` could stand side by side in formatted code. A label reads like a name with its colon, and the formatter already keeps a named argument's colon tight against its name (FMT-SPACE-019).

## Visible output changes

### Formatter — the space in front of a label's colon (FMT-SPACE-047)

```csharp
class C
{
    const int Z = 1;

    void M(object o, int x)
    {
        switch (o)
        {
            case 3 :
                M(o, x);
                break;

            case string s :
                break;

            case > 5 when x < 9 :
            case Z > 0 ? 2 : 7  :
                break;

            case 4 : ;
                break;

            default :
                break;
        }

        goto K;
        K :M(o, x);
        J : I :;
        H :
        M(o, x);
    }
}
```

Before:

```csharp
class C
{
    const int Z = 1;

    void M(object o, int x)
    {
        switch (o)
        {
            case 3 :
                M(o, x);
                break;

            case string s :
                break;

            case > 5 when x < 9 :
            case Z > 0 ? 2 : 7 :
                break;

            case 4 : ;
                break;

            default :
                break;
        }

        goto K;
        K : M(o, x);
        J : I : ;
        H :
        M(o, x);
    }
}
```

After:

```csharp
class C
{
    const int Z = 1;

    void M(object o, int x)
    {
        switch (o)
        {
            case 3:
                M(o, x);
                break;

            case string s:
                break;

            case > 5 when x < 9:
            case Z > 0 ? 2 : 7:
                break;

            case 4: ;
                break;

            default:
                break;
        }

        goto K;
        K: M(o, x);
        J: I: ;
        H:
        M(o, x);
    }
}
```

### Formatter — a comment in front of a label's colon

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 7 /* c */ :
                break;

            case 8/* c */:
                break;

            case 9  /* c */  /* d */  :
                break;

            case 10 /** e */ :
                break;
        }

        goto G;
        G /* c */ : M(x);
        F/* c */: M(x);
        E /* c *//* d */ : M(x);
        D /* c */ :/* d */M(x);
        B :/* c */M(x);
    }
}
```

Before:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 7 /* c */ :
                break;

            case 8 /* c */:
                break;

            case 9 /* c */ /* d */ :
                break;

            case 10 /** e */ :
                break;
        }

        goto G;
        G /* c */ : M(x);
        F /* c */: M(x);
        E /* c *//* d */ : M(x);
        D /* c */ : /* d */ M(x);
        B : /* c */ M(x);
    }
}
```

After:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 7 /* c */:
                break;

            case 8 /* c */:
                break;

            case 9 /* c */ /* d */:
                break;

            case 10 /** e */:
                break;
        }

        goto G;
        G /* c */: M(x);
        F /* c */: M(x);
        E /* c *//* d */: M(x);
        D /* c */: /* d */ M(x);
        B: /* c */ M(x);
    }
}
```

### Formatter — code that moves with the colon

The code behind the colon moves one column to the left, and lines aligned to it move with it:

```csharp
class C
{
    void M(int a, int b)
    {
        goto L;
        L : M(a,
              b);
    }
}
```

Before: unchanged.

After:

```csharp
class C
{
    void M(int a, int b)
    {
        goto L;
        L: M(a,
             b);
    }
}
```

A comment at the end of the line behind the colon moves one column to the left too, also when its author aligned it by hand with the comments of other lines, because the whitespace in front of it is kept (FMT-SPACE-001): `case 3 :    // c` becomes `case 3:    // c`.

A line that was longer than the maximum line length only because of this space is no longer wrapped (FMT-BREAK-077).

### Formatter — what stays

A colon on a line of its own, and a colon that ends no label:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1
                :
                break;

            case 2 // c
                :
                break;
        }

        goto L;
        L
            : M(x);
        K
            /* c */ : M(x);

        var y = x > 0 ? 1 : 2;
        var s = $"{x :N2}";
    }
}
```

Before and after: unchanged.

A file in which a comment spans several lines and a label's colon stands behind it on its closing line is still refused as unsupported syntax (FMT-UNSUP-026).

### Code fixes

A code fix writes the gap as the formatter does in the code it lays out (SHARED-FIX-007). Code it keeps as written keeps the space. The two fixes below are examples of the two kinds, not a complete list.

RH3202 lays out the block body it writes, including a lambda's block inside it:

```csharp
using System;

class C
{
    void M() => Run(() => { goto L; L :M(); });

    void Run(Action a)
    {
    }
}
```

Before, the fix writes `L : M();`:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                goto L;
                L : M();
            });
    }

    void Run(Action a)
    {
    }
}
```

After, it writes `L: M();`:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                goto L;
                L: M();
            });
    }

    void Run(Action a)
    {
    }
}
```

RH5417 keeps each statement of the body as written (SHARED-FIX-013):

```csharp
class C
{
    void M(int x) { goto L; L :M(x); }
}
```

Before and after:

```csharp
class C
{
    void M(int x)
    {
        goto L;
        L :M(x);
    }
}
```

### Analyzer diagnostics

No rule and no rule page changes. RH6025 does not report the comments in `case 1 /* c */:` and `L /* c */: M(x);`, as before. It still reports them in `case 1/* c */:` and `L/* c */: M(x);`, where its fix writes the space in front of the comment. No rule reports the space in front of a label's colon.

## Decisions

### No space in front of every label's colon

The maintainer chose no space in front of the colon of every label, a `case` label with a pattern or `when`, a `default` label, and the label of a `goto` included.

### A comment is treated as in front of a named argument's colon

The maintainer chose no space between a comment and the label's colon and one space in front of the comment, as in `M(a /* c */: a)`: `G /* c */ : M(x);` becomes `G /* c */: M(x);`. With a comment on each side of the colon, the gap behind it keeps its own rule: `D /* c */: /* d */ M(x);`.

### A colon on a line of its own stays there

The question showed this row as unchanged, and the maintainer's answer covers it. The change decides a space, not a line break.

### Two requirements for the two gaps

The gap in front of the colon gets a requirement of its own instead of a clause in FMT-SPACE-042. The two gaps have different reasons and treat a comment differently: behind the colon, a comment gets a space on each side.

### No analyzer rule for the space

The formatter may do more than the analyzers. No rule names a label's colon, so this change widens none.

## Alternatives considered

- **Keep the space the author wrote** — rejected by the maintainer.
- **One space on each side of a comment in front of the colon (`G /* c */ : M(x);`)** — rejected by the maintainer. It would also make RH6025 report `case 1 /* c */:`, which it accepts today.

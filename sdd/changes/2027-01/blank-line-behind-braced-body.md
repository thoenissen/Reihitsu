# A blank line behind a body that gets braces stays behind the closing brace

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | FMT-STRUCT-033 (new), FMT-STRUCT-026 |
| Depends on | [The formatter braces the bodies of loops, `using`, `lock`, and `fixed`](../2026-12/brace-embedded-statements.md) |

## What

When the formatter puts braces around the body of an `if`, `else`, `while`, `do`, `for`, `foreach`, `using`, `lock`, or `fixed` statement, a blank line behind that body now ends up where it would if the author had already written the braces. Until now, the inserted closing brace took one blank line directly behind the body away:

- between two statements of a block with a directive in the gap, the blank line above the directive was lost, and one was written below it where none stood there;
- in front of `else`, the `while` of a `do`, a closing brace, a switch section, a type, or the end of the file, the blank line above a directive was lost;
- in front of the last `break` of a switch section that stays without braces, and between two top-level statements, the blank line was lost with and without a directive.

FMT-STRUCT-033 states the new behavior. FMT-STRUCT-026 names the line break that the closing brace needs for it, and states by its cause when a line break follows an inserted closing brace instead of listing the tokens behind it.

This replaces one output of the change this one depends on. Item 4 of its *Visible output changes* shows a blank line between the body of a loop and the directive behind it moving behind the directive, "as for the body of an `if` today".

Not changed: which bodies get braces, the output for code whose braces are already written, the code fixes of RH5405 to RH5407, what any rule reports, and the rule pages.

## Why

The blank line above a directive is the author's separator in front of the code the directive is about. It was not moved by a decision but lost by counting line breaks: with two blank lines above the directive, one of them stayed there. The same code got two layouts, depending on who wrote the braces: applying the RH5405 fix and then formatting kept the blank line, formatting alone did not. In front of `else`, `while`, a closing brace, a switch section, a type, and the end of the file, the output also violated FMT-BLANK-009, FMT-BLANK-026, and FMT-CLEAN-007.

## Visible output changes

The formatter's output changes, and with it that of the CLI and the Playground page; their options, controls, messages, and exit codes do not change. A `#nullable`, `#line`, `#warning`, or any other directive that is not a conditional or a region directive reads as the `#pragma` in the examples, as far as the blank line above it is concerned. The body of every statement named above reads as that of the `if`.

### Between two statements of a block

Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

#pragma warning disable CS0168
        F();
        while (a) F();

#if X
        F();
#endif
        F();
        lock (this) F();

#pragma warning restore CS0168

        F();
    }
}
```

Before:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }
#pragma warning disable CS0168

        F();

        while (a)
        {
            F();
        }
#if X
        F();
#endif

        F();

        lock (this)
        {
            F();
        }
#pragma warning restore CS0168

        F();
    }
}
```

After:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }

#pragma warning disable CS0168
        F();

        while (a)
        {
            F();
        }

#if X
        F();
#endif
        F();

        lock (this)
        {
            F();
        }

#pragma warning restore CS0168

        F();
    }
}
```

### In front of the end of a conditional group around the body

Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
#if !X
        if (a) F();

#endif
        F();
    }

    void N(bool a)
    {
#if !X
        if (a) F();

#else
        F();
#endif
        F();
    }
}
```

Before:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
#if !X
        if (a)
        {
            F();
        }
#endif

        F();
    }

    void N(bool a)
    {
#if !X
        if (a)
        {
            F();
        }
#else
        F();
#endif

        F();
    }
}
```

After:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
#if !X
        if (a)
        {
            F();
        }

#endif
        F();
    }

    void N(bool a)
    {
#if !X
        if (a)
        {
            F();
        }

#else
        F();
#endif
        F();
    }
}
```

### In front of `else`, the `while` of a `do`, and a closing brace

Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

#pragma warning disable CS0168
        else F();

        do F();

#pragma warning restore CS0168
        while (a);

        if (a) F();

#pragma warning disable CS0168
    }
}
```

Before:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }
#pragma warning disable CS0168
        else
        {
            F();
        }

        do
        {
            F();
        }
#pragma warning restore CS0168
        while (a);

        if (a)
        {
            F();
        }
#pragma warning disable CS0168
    }
}
```

After:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }

#pragma warning disable CS0168
        else
        {
            F();
        }

        do
        {
            F();
        }

#pragma warning restore CS0168
        while (a);

        if (a)
        {
            F();
        }

#pragma warning disable CS0168
    }
}
```

### In a switch

The last `break` of a section that stays without braces, with and without a directive in front of it, and the next section:

Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int b)
    {
        switch (b)
        {
            case 1:
#pragma warning disable CS0168
                F();
                if (a) F();

#pragma warning restore CS0168
                break;

            case 2:
#pragma warning disable CS0168
                F();
                if (a) F();

                break;

            case 3:
                for (;;) F();

#pragma warning restore CS0168
            case 4:
                break;
        }
    }
}
```

Before:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int b)
    {
        switch (b)
        {
            case 1:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }
#pragma warning restore CS0168
                break;

            case 2:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }
                break;

            case 3:
                {
                    for (;;)
                    {
                        F();
                    }
                }
#pragma warning restore CS0168

            case 4:
                break;
        }
    }
}
```

After:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int b)
    {
        switch (b)
        {
            case 1:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }

#pragma warning restore CS0168
                break;

            case 2:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }

                break;

            case 3:
                {
                    for (;;)
                    {
                        F();
                    }
                }

#pragma warning restore CS0168

            case 4:
                break;
        }
    }
}
```

### Between top-level statements

With and without a directive, and with a comment in front of the next statement on its line:

Input:

```csharp
if (args.Length == 0) return;

Run();
if (args.Length == 1) Run();

/* c */ Run();
if (args.Length == 2) Run();

#pragma warning disable CS0168
Run();
if (args.Length == 3) Run();

#pragma warning restore CS0168
static void Run()
{
}
```

Before:

```csharp
if (args.Length == 0)
{
    return;
}
Run();
if (args.Length == 1)
{
    Run();
}
/* c */ Run();
if (args.Length == 2)
{
    Run();
}
#pragma warning disable CS0168
Run();
if (args.Length == 3)
{
    Run();
}
#pragma warning restore CS0168
static void Run()
{
}
```

After:

```csharp
if (args.Length == 0)
{
    return;
}

Run();
if (args.Length == 1)
{
    Run();
}

/* c */ Run();
if (args.Length == 2)
{
    Run();
}

#pragma warning disable CS0168
Run();
if (args.Length == 3)
{
    Run();
}

#pragma warning restore CS0168
static void Run()
{
}
```

### In front of a type behind the top-level statements

Input:

```csharp
if (args.Length == 0) return;

#pragma warning restore CS0168
class T
{
    int _x;
}
```

Before:

```csharp
if (args.Length == 0)
{
    return;
}
#pragma warning restore CS0168

class T
{
    int _x;
}
```

After:

```csharp
if (args.Length == 0)
{
    return;
}

#pragma warning restore CS0168

class T
{
    int _x;
}
```

### At the end of the file

Input:

```csharp
if (args.Length == 0) return;

#pragma warning restore CS0168
```

Before:

```csharp
if (args.Length == 0)
{
    return;
}
#pragma warning restore CS0168
```

After:

```csharp
if (args.Length == 0)
{
    return;
}

#pragma warning restore CS0168
```

### Nested bodies and an `else if`

Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, bool b)
    {
        while (a) if (b) F();

#pragma warning disable CS0168
        F();

        if (a) F();
        else if (b) F();

#pragma warning restore CS0168
        F();
    }
}
```

Before:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, bool b)
    {
        while (a)
        {
            if (b)
            {
                F();
            }
        }
#pragma warning disable CS0168

        F();

        if (a)
        {
            F();
        }
        else if (b)
        {
            F();
        }
#pragma warning restore CS0168

        F();
    }
}
```

After:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, bool b)
    {
        while (a)
        {
            if (b)
            {
                F();
            }
        }

#pragma warning disable CS0168
        F();

        if (a)
        {
            F();
        }
        else if (b)
        {
            F();
        }

#pragma warning restore CS0168
        F();
    }
}
```

### Code fixes

The result of a code fix changes in the same way when the fix has the formatter lay out code that holds such a body, such as the body of a lambda: the fixes of RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5201, RH5205, RH5206, RH5207, RH5301, and RH5302. Each loses the blank line today for a lambda with a loop, a blank line, and a `#pragma` in the code it formats. A fix that keeps the parts of a construct as written, such as that of RH5305, adds no braces to them and changes only where it has to lay out such a part instead (FMT-PIPE-035). Whether a fix is offered does not change. For example, RH5205:

Input:

```csharp
using System;

class C
{
    void M(bool a)
    {
        Action x = () =>
            {
                while (a) a = false;

#pragma warning disable CS0168
                a = true;
            };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M(bool a)
    {
        Action x = () =>
                   {
                       while (a)
                       {
                           a = false;
                       }
#pragma warning disable CS0168

                       a = true;
                   };
    }
}
```

After:

```csharp
using System;

class C
{
    void M(bool a)
    {
        Action x = () =>
                   {
                       while (a)
                       {
                           a = false;
                       }

#pragma warning disable CS0168
                       a = true;
                   };
    }
}
```

### Not changed

A directive directly behind the body still gets the blank line below it, two blank lines still become one above the directive, a blank line still stays above a comment, and a blank line in front of a statement without a directive still stays. Input:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();
#pragma warning disable CS0168
        F();

        if (a) F();


#pragma warning restore CS0168
        F();

        if (a) F();

        // c
#pragma warning disable CS0168
        F();

        if (a) F();

        F();
    }
}
```

Before and after:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }
#pragma warning disable CS0168

        F();

        if (a)
        {
            F();
        }

#pragma warning restore CS0168
        F();

        if (a)
        {
            F();
        }

        // c
#pragma warning disable CS0168
        F();

        if (a)
        {
            F();
        }

        F();
    }
}
```

## Decisions

### The blank line stays where it would behind written braces, in every gap

One principle decides every output above: a blank line behind the body ends up where it would if the author had already written the braces. The question was put to the maintainer as this principle with a table of every gap. The maintainer did not name an option for it and accepted the recommendations for the questions left open (`squad/maintainer.md`, *The standing offer*), so the recommended option applies, to every row of that table. The reason for it: the same code gets the same blank lines whoever writes the braces, and no blank line the author wrote is lost.

This includes the gaps without a directive, in front of the last `break` of a switch section and between two top-level statements, which share the cause.

### The separator is stated by its cause

FMT-STRUCT-026 listed the tokens behind which an inserted closing brace gets no line break, and that list left this case out. It now states the cause: the closing brace never takes the line break that ends a blank line behind the body. Both wordings give the same formatted output.

## Alternatives considered

- **Keep the blank line only above a directive** — rejected: a blank line in front of the last `break` of a section and between two top-level statements would still be lost, by the same cause, and the code is no simpler.
- **Keep today's output between two statements and correct only the other gaps** — rejected: the author's blank line would still change sides, depending on who wrote the braces.
- **Leave today's output** — rejected: it violates FMT-BLANK-009, FMT-BLANK-026, and FMT-CLEAN-007.
- **Leave a body without braces when a blank line and a directive stand behind it** — rejected: it takes braces away, adds a case to the complete list of bodies that stay unbraced (FMT-STRUCT-003), and does not help the gaps without a directive.
- **Restore the blank line in the blank-line phase** — rejected: that phase's input no longer holds the blank line.

# One space behind the `case` keyword

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-033 |

## What

The horizontal-spacing phase gains a requirement:

- **FMT-SPACE-033** puts exactly one space behind the `case` keyword of a `case` label and of a `goto case` statement, whatever token follows. That covers a string or character literal of any form (`case"x":`, `case@"y":`, `case'c':`, `case$"z":`, `case"""r""":`), a parenthesis (`case(1):`), a prefix operator (`case-2:`, `case~7:`), a relational pattern's operator (`case>9:`), the `[` of a list pattern (`case[1]:`), and the same tokens behind `goto case` (`goto case"x";`, `goto case-2;`).

FMT-SPACE-002's rule order states that FMT-SPACE-033 may decide at any place in it. The other rules that decide a pair behind `case` already put one space there: in front of a brace (`case { }`, FMT-SPACE-009) and in front of an identifier written with `@` (`case @N.K.V`, FMT-SPACE-031). Those pairs do not change.

The token behind `case` moves one column to the right when the space is written, and so does every line the indentation phase aligns to it: the wrapped combinators of a pattern (FMT-INDENT-019), the content of a multi-line parenthesized pattern, and the content and closing quotes of a multi-line raw string (FMT-RAW).

This reverses a statement of [`continuation-join.md`](../2026-11/continuation-join.md), whose *Visible output changes* said that the gap behind `case` "keeps what it has, as on `main`" (`case(1)or(2):` gave `case(1) or (2):`). After this change, that input gives `case (1) or (2):`.

## Why

No spacing rule decided the gap behind `case`, so the phase only collapsed it (FMT-SPACE-002). A word behind `case` needs whitespace to stay a separate token. A literal, a parenthesis, or an operator does not, so the gap kept what the author wrote:

- `case"x":` and `case'c':` glue the keyword to the literal.
- `case(1):` reads like a call of a method named `case`.
- `case>9:` became `case> 9:`, a relational pattern spaced on one side only, because FMT-SPACE-023 decides only the gap behind the operator.

`is` already gets one space in front of any operand (`o is"z"` becomes `o is "z"`, `i is(1)` becomes `i is (1)`), and so does `not` (`not"x"` becomes `not "x"`).

thoenissen/Reihitsu#2134 asked only about a string or character literal behind `case`. The issue's reason, that "the `case` keyword is spaced in front of every other operand", did not hold: with `scripts/format.sh` on `main`, `case(1):`, `case-2:`, `case~7:`, `case[1]:`, `case$"z":`, `case"""r""":`, and `goto case"x";` stayed tight as well.

No line-break join produces the gap. `case⏎"x":`, `case⏎(1):`, `case⏎-2:`, and `goto case⏎(1);` keep their line break, so the rule decides only gaps that are written on one line.

## Visible output changes

### Formatter — the gap behind `case` (FMT-SPACE-033)

```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case"x":
                return 1;
            case@"y":
                return 2;
            case$"z":
                return 3;
            case"""r""":
                goto case"x";
        }

        switch (c)
        {
            case'c':
                return 4;
        }

        switch (i)
        {
            case(1):
                return 5;
            case-2:
                return 6;
            case>9:
                return 7;
            case~7:
                goto case-2;
        }

        switch (a)
        {
            case[1]:
                return 8;
        }

        return 0;
    }
}
```

Before: unchanged, except `case>9:`, which becomes `case> 9:`.

After:

```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case "x":
                return 1;
            case @"y":
                return 2;
            case $"z":
                return 3;
            case """r""":
                goto case "x";
        }

        switch (c)
        {
            case 'c':
                return 4;
        }

        switch (i)
        {
            case (1):
                return 5;
            case -2:
                return 6;
            case > 9:
                return 7;
            case ~7:
                goto case -2;
        }

        switch (a)
        {
            case [1]:
                return 8;
        }

        return 0;
    }
}
```

### Formatter — a comment in the gap behind `case` (FMT-SPACE-033 with FMT-SPACE-013)

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case/*a*/"x":
                return 1;
            case /*b*/"y":
                return 2;
            case
                "z":
                goto case/*d*/"x";
        }

        return 0;
    }
}
```

Before: unchanged.

After: the comment keeps its place, the space is written between the comment and the literal, and the gap with a line break is kept:

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case/*a*/ "x":
                return 1;
            case /*b*/ "y":
                return 2;
            case
                "z":
                goto case/*d*/ "x";
        }

        return 0;
    }
}
```

### Code fixes

A code fix that formats a node through the formatter writes the space inside the part of the node it formats, as formatting the document does. A fix that keeps a part as written keeps the gap there as written. For example, RH5205 formats the statement lambda whose opening brace it anchors:

```csharp
using System;

class C
{
    void M()
    {
        Action<string> a = s =>
            {
                switch (s)
                {
                    case"x":
                        break;
                }
            };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Action<string> a = s =>
                           {
                               switch (s)
                               {
                                   case"x":
                                       break;
                               }
                           };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Action<string> a = s =>
                           {
                               switch (s)
                               {
                                   case "x":
                                       break;
                               }
                           };
    }
}
```

These fixes do not change, because the node they format holds no `case` keyword or they keep the switch section as written: RH5014 (blank line in front of a `switch` statement), RH7501 (a `break` moved out of a section's block), and RH5110 (the constraint clause of a method whose body holds the `switch`).

### Formatter — lines aligned to the token behind `case` (FMT-SPACE-033 with FMT-INDENT-019 and FMT-RAW)

```csharp
class R
{
    int M(string s, int i)
    {
        switch (s)
        {
            case"""
                r
                """:
                return 1;
            case$"""
                t
                """:
                goto case"""
                    r
                    """;
        }

        switch (i)
        {
            case>9 and
                 <20:
                return 2;
            case(1 or
                 2):
                return 3;
        }

        return 0;
    }
}
```

Before:

```csharp
class R
{
    int M(string s, int i)
    {
        switch (s)
        {
            case"""
                r
                """:
                {
                    return 1;
                }
            case$"""
                 t
                 """:
                {
                    goto case"""
                             r
                             """;
                }
        }

        switch (i)
        {
            case> 9
                and < 20:
                {
                    return 2;
                }
            case(
                    1
                    or 2
                ):
                {
                    return 3;
                }
        }

        return 0;
    }
}
```

After: each line aligned to the token behind `case` moves one column to the right with it. The value of each raw string is unchanged, because its content and its closing quotes move together. The braces come from the switch-case brace phase, before and after, because each section is multi-line:

```csharp
class R
{
    int M(string s, int i)
    {
        switch (s)
        {
            case """
                 r
                 """:
                {
                    return 1;
                }
            case $"""
                  t
                  """:
                {
                    goto case """
                              r
                              """;
                }
        }

        switch (i)
        {
            case > 9
                 and < 20:
                {
                    return 2;
                }
            case (
                     1
                     or 2
                 ):
                {
                    return 3;
                }
        }

        return 0;
    }
}
```

No rule page changes. The formatter is not described on rule pages, and no analyzer reports the gap.

## Decisions

### Every `case` keyword, whatever follows

The maintainer chose option A of the run's first question ("as recommended"). One space goes behind every `case` keyword, in a `case` label and in `goto case`, whatever token follows. The space is not limited to the string and character literals the issue named, or to the literal forms alone.

### Aligned lines follow the token behind `case`

The column shift of lines aligned to the token behind `case` is no decision of its own: the indentation phase already aligns those lines to that token's column (FMT-INDENT-019, FMT-RAW), and those requirements do not change. The lead recorded it as following from the maintainer's answer, not as a question of its own.

### Rule scope stated by the keyword token

FMT-SPACE-033 is stated by the left token, the `case` keyword of a `case` label or a `goto case` statement, and not by a list of the tokens that can follow it, so no following token can be missed. The `default` of a `default` label or `goto default` is a different keyword and is not covered. FMT-SPACE-033 may decide at any place in FMT-SPACE-002's order. The other rules that decide a pair behind `case` (FMT-SPACE-009 for a brace, FMT-SPACE-031 for an identifier written with `@`) also put one space there, so the place changes no output. Which code carries the requirement is left to its implementation, as long as the output is the one stated here. In the spec, FMT-SPACE-033 is its own requirement, and `case` was not added to FMT-SPACE-012's list of statement keywords: FMT-SPACE-012's exceptions (`return;`, `new()`) do not apply to `case`, and `case` starts no statement. This concerns the requirement text only; the code that carries FMT-SPACE-012 may carry FMT-SPACE-033 as well.

## Alternatives considered

- **Only a string or character literal of any form, in labels and `goto case`** — rejected by the maintainer: `case(1):`, `case-2:`, `case~7:`, and `case[1]:` would keep their empty gaps beside a spaced `case "x":`, and `case> 9:` would stay one-sided.
- **Only the three forms the issue names (`"x"`, `@"y"`, `'c'`), in labels only** — rejected by the maintainer.
- **Leave the gap as written** — rejected by the maintainer.
- **Have a line-break join write the space** — not applicable: no join reaches the gap behind `case`, and the spaces of a gap on one line are FMT-SPACE's alone.

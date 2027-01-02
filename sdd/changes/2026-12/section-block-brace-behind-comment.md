# The opening brace of a switch section's block behind a comment

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-103 (added), FMT-BREAK-002, FMT-BREAK-008, FMT-BREAK-035, SHARED-COMMENT-012 (all changed) |
| Depends on | [Every switch section, label, and first statement starts its own line](../2026-11/switch-section-line-start.md), [Line breaks are decided before switch braces and blank lines](../2026-11/phase-order-line-breaks.md) |

## What

FMT-BREAK-103 states where the opening brace of a block goes when the block is the first statement of a switch section and comments stand between the section's last label and the brace. The line breaks between the label's colon and the brace decide, and a line break inside a comment's text does not count:

- **No line break.** Every comment belongs to the label's line and stays there, and the brace starts the line below the last of them. This is new for a comment that starts behind the label and ends on a later line: until now the brace stayed behind its `*/`.
- **A line break.** The brace stays where it stands, behind the comments on its line or on a line of its own. This writes down what the formatter already does.

FMT-BREAK-002, FMT-BREAK-008, and FMT-BREAK-035 point to the new requirement, and SHARED-COMMENT-012 names the brace among the tokens whose place behind a closing `*/` another requirement states.

## Why

FMT-BREAK-008 asks for the braces of a section's block on their own lines and did not say what happens when a comment stands in front of the opening brace. The formatter broke the line in front of the brace only when the gap held no line break at all, and it counted one inside a comment's text. So `case 1: /* a */ {` gave the brace a line of its own, while the same comment written over two lines kept the brace behind its `*/`. Any other first statement of the section already starts the line below such a comment (FMT-BREAK-006).

## Visible output changes

Every *before* is the output without this change, and every *after* the output with it. Formatting an *after* again leaves it unchanged.

### 1. The formatter: a comment that starts behind the label and ends on the brace's line

This holds for `/* */` and `/** */`, and also where a further comment stands behind the closing `*/` (`case 3`).

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* a
                b */ { A(); break; }
            case 2: /** c
                d */ { A(); break; }
            case 3: /* e
                f */ /* g */ { A(); break; }
        }
    }

    void A()
    {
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
            case 1: /* a
                b */ {
                    A();

                    break;
                }

            case 2: /** c
                d */ {
                    A();

                    break;
                }

            case 3: /* e
                f */ /* g */ {
                    A();

                    break;
                }
        }
    }

    void A()
    {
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
            case 1: /* a
                b */
                {
                    A();

                    break;
                }

            case 2: /** c
                d */
                {
                    A();

                    break;
                }

            case 3: /* e
                f */ /* g */
                {
                    A();

                    break;
                }
        }
    }

    void A()
    {
    }
}
```

In the same gap, the whitespace in front of a comment and between two comments now stays as written, where it was one space before. The gap holds a line break once the brace starts its own line, and the formatter leaves the spaces of such a gap alone (FMT-SPACE-001, FMT-SPACE-046). A statement such as `A();` in the brace's place already gives the same spacing.

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:    /* a
                b */ { A(); break; }
            case 2: /* c
                d */    /* e */ { A(); break; }
            case 3: /* f
                g *//* h */ { A(); break; }
        }
    }

    void A()
    {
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
            case 1: /* a
                b */ {
                    A();

                    break;
                }

            case 2: /* c
                d */ /* e */ {
                    A();

                    break;
                }

            case 3: /* f
                g */ /* h */ {
                    A();

                    break;
                }
        }
    }

    void A()
    {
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
            case 1:    /* a
                b */
                {
                    A();

                    break;
                }

            case 2: /* c
                d */    /* e */
                {
                    A();

                    break;
                }

            case 3: /* f
                g *//* h */
                {
                    A();

                    break;
                }
        }
    }

    void A()
    {
    }
}
```

A tab there becomes four spaces (FMT-TAB-001), which now stay as well. With `→` for the tab, the lines

```text
            case 1:→/* a
                b */ { A(); break; }
```

began with `case 1: /* a` after formatting before the change, and begin with `case 1:    /* a` after it.

### 2. Code fixes that lay out such a block

A code fix gives the brace the same place when it hands the formatter a node that holds such a block and does not name the code around the block as a part that keeps its own layout (SHARED-FIX-013). RH3202, RH5111, and RH7101 are examples. A fix that keeps the code around the block as such a part, such as RH5403 or RH5417, keeps the block as written, as before.

RH3202:

```csharp
using System;

class C
{
    Action<int> M() => x =>
    {
        switch (x)
        {
            case 1: /* a
                b */ { A(); break; }
        }
    };

    static void A()
    {
    }
}
```

Before:

```csharp
using System;

class C
{
    Action<int> M()
    {
        return x =>
               {
                   switch (x)
                   {
                       case 1: /* a
                b */ {
                               A();

                               break;
                           }
                   }
               };
    }

    static void A()
    {
    }
}
```

After:

```csharp
using System;

class C
{
    Action<int> M()
    {
        return x =>
               {
                   switch (x)
                   {
                       case 1: /* a
                b */
                           {
                               A();

                               break;
                           }
                   }
               };
    }

    static void A()
    {
    }
}
```

No rule, message, or rule page changes. RH5104 can report fewer comments after formatting, because its unchanged requirements judge a different text: a comment that shared its line only with the brace shares it with no code once the brace starts its own line, so RH5104-002 exempts it. In the first example of entry 1, `/* g */` of `case 3` is reported in the output before the change and not in the output after it, while `/* e⏎f */` is reported in both, because it starts on the label's line. A statement in place of the block already gives the same result.

## Decisions

### Maintainer answers

The maintainer answered three output questions and chose the recommended option of each:

1. **A comment on a line of its own in front of the brace:** the brace stays behind the comment, as on `main`, for all three comment forms (`/* */`, `/** */`, and one that spans several lines) and for several comments on that line.
2. **A comment that starts on the label's line and ends on the line of the brace:** the brace starts the line below the comment, for `/* */` and `/** */` (entry 1).
3. **Comments that stand on the label's line:** they stay there, and the brace starts its own line, as on `main`.

### One condition for all three answers

The requirement asks one question instead of listing comment shapes: does a line break outside a comment's text stand between the label's colon and the brace? It gives exactly the three answers. It also decides the mixed cases by their reasons: in `case 1: /* a⏎b */ /* c */ {` no such line break exists, so `/* c */` still continues the label's line and the brace moves, as the statement `A();` in the brace's place does on `main`; in `case 1: /* a⏎b */⏎/* c */ {` one exists, so the brace stays behind `/* c */`.

### The spacing in front of the comment follows from unchanged requirements

The spacing that entry 1 shows needs no rule of its own: FMT-SPACE-001 leaves the spaces of a gap that holds a line break as written, FMT-SPACE-046 does not change the gap between two comments, and FMT-TAB-001 turns a tab into four spaces wherever it stands. Keeping one space here would make a section's block differ from every other first statement.

### The rule covers a section's block only

A block that forms a section's body is the construct FMT-BREAK-008 left open. Every other brace behind a comment keeps its output.

### A requirement of its own

FMT-BREAK-008 puts braces on their own lines for the Allman reason and covers switch statements and switch expressions. Where a comment leaves the brace has a different reason and covers one of these braces, so it is a separate requirement that FMT-BREAK-008 points to.

## Alternatives considered

- **The brace behind a comment on a line of its own starts the line below it** — rejected by answer 1: every statement, section, and label stays behind such a comment.
- **The brace stays behind the `*/` of a comment that starts on the label's line** — rejected by answer 2: any other first statement moves below such a comment, and the brace would not line up with its closing brace.
- **A comment on the label's line moves with the brace** — rejected by answer 3: a comment behind a label belongs to the label's line (FMT-BREAK-035).
- **One rule for every opening brace** — rejected: it would change the output of constructs this change is not about.

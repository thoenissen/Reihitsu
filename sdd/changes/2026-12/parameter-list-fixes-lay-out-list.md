# The RH5105, RH5106, and RH5108 fixes lay out the whole parameter list

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5105-003 (changed), RH5105-004 (added), RH5106-003 (changed), RH5106-004 (added), RH5108-003 (changed), RH5108-004 (added), RH5108-005 (added); rule pages `documentation/rules/RH5105.md`, `RH5106.md`, `RH5108.md` (*How to fix it*) |
| Depends on | [The RH5107 fix lays out the parameter list through the formatter](rh5107-fix-through-formatter.md), [The RH5109 fix lays out the parameter list the way the formatter does](rh5109-fix-follows-formatter.md) |

## What

- **The three fixes lay out the whole list.** The RH5108 fix (first parameter below the opening parenthesis), the RH5105 fix (opening parenthesis below the declaration), and the RH5106 fix (closing parenthesis below the last parameter) no longer delete only the one gap in front of the reported token. Each lays out the parameter list as the formatter lays it out in place. The list is the construct and its parameters are the parts (SHARED-FIX-013, FMT-PIPE-035), as for the RH5107 and RH5109 fixes. The first parameter stands behind the opening parenthesis. The further parameters stand on its line, or each starts its own line aligned one column right of the parenthesis. The closing parenthesis stands behind the last parameter. The RH5105 fix first moves the parenthesis behind the token in front of it and lays out the list from its new column.
- **Each parameter keeps its own code**, apart from the joins formatting makes inside it, such as the join of a parameter's type and its name. A parameter that spans lines moves as one piece, and a blank line behind a comma stays (FMT-PIPE-035), as for the RH5109 fix.
- **A comment that ends its line in a gap of the list does not change this.** A `//` comment, or a `/* */` comment on one line, at the end of a line, behind the opening parenthesis, a comma, or a parameter's last token, stays at the end of its line. The list is laid out around it, and no join crosses it (FMT-BREAK-001).
- **Any other comment, a directive, or disabled text in the list keeps today's result.** This covers a comment on a line of its own, one with code behind it on its line, a documentation comment in front of a parameter, a comment spanning lines, and a comment inside a parameter. The fix then moves only the reported token, as before (RH5105-004, RH5106-004, RH5108-004).
- **New withholdings for rare classes**, which come with the formatter:
  - The fix is not offered where the formatter refuses the list as unsupported (SHARED-FIX-010), such as for a comment between a parameter and a comma on a later line.
  - It is not offered where a parameter that spans lines has a tab in front of a line that moves (SHARED-FIX-013).
  - The RH5108 fix is not offered in a document with a syntax error (SHARED-FIX-011, RH5108-005). RH5105 and RH5106 report nothing in such a document (SHARED-JOIN-002).
  - The diagnostics stay.
- **The rule pages** of the three rules say in *How to fix it* that the code fix lays out the parameter list.

What stays:

- What the three rules report and where (RH5105-001, RH5105-002, RH5106-001, RH5106-002, RH5108-001, RH5108-002).
- The result for a list that has only one parameter, or whose other parameters already stand where the formatter puts them, such as every rule page's example.

The code fixes are the only callers that reach the change; they are applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*).

## Why

The three fixes deleted one gap with a text edit and left the rest of the list where it was. Formatting the result then moved the other parameters under the first one. The RH5107 and RH5109 fixes lay out the same list as the formatter does, so the fixes of sibling rules disagreed on one list. The user had to apply a second fix or format the document to reach a stable layout. The three fixes shared one implementation, and on `main` (851157a) each left `int b` in another column than the formatter's, for the lists in 1 and 2. The maintainer chose to lay out the whole list for all three fixes (Decisions).

## Visible output changes

Every change is a code-fix result of RH5105, RH5106, or RH5108, or a rule page. The "before" outputs were measured with `scripts/apply-fix.sh` (LF and CRLF alike) on 34c07ff, which equals `main` for the code. The change is not built yet, so the "after" outputs are derived from the requirements. Each compiles. Each equals the output of `scripts/format.sh` on the input, apart from the code inside a parameter in 3, which the fix keeps.

### 1. RH5108 — the rest of the list

```csharp
// input
class C
{
    void N(
        int a,
        int b)
    {
    }

    void P(
        int a, int b,
        int c)
    {
    }
}
```

```csharp
// before
class C
{
    void N(int a,
        int b)
    {
    }

    void P(int a, int b,
        int c)
    {
    }
}
```

```csharp
// after
class C
{
    void N(int a,
           int b)
    {
    }

    void P(int a,
           int b,
           int c)
    {
    }
}
```

A list whose parameters all share one line gives the same result before and after: `void O(⏎int a, int b)` becomes `void O(int a, int b)`.

### 2. RH5105 and RH5106 — the rest of the list

```csharp
// input
using System;

class C
{
    void M
        (int a,
               int b)
    {
    }

    void O(int a,
        int b
        )
    {
        Func<int, int, int> f = (int x,
            int y
            ) => x;
    }
}

delegate void D
    (int a,
    int b);
```

```csharp
// before
using System;

class C
{
    void M(int a,
               int b)
    {
    }

    void O(int a,
        int b)
    {
        Func<int, int, int> f = (int x,
            int y) => x;
    }
}

delegate void D(int a,
    int b);
```

```csharp
// after
using System;

class C
{
    void M(int a,
           int b)
    {
    }

    void O(int a,
           int b)
    {
        Func<int, int, int> f = (int x,
                                 int y) => x;
    }
}

delegate void D(int a,
                int b);
```

`M` and `D` are RH5105, `O` and `f` are RH5106.

### 3. RH5108 — a parameter keeps its code, joins inside it are made

```csharp
// input
class C
{
    void M(
        int
            a,

        int  b,
        int c = 1 +
                2)
    {
    }
}
```

```csharp
// before
class C
{
    void M(int
            a,

        int  b,
        int c = 1 +
                2)
    {
    }
}
```

```csharp
// after
class C
{
    void M(int a,

           int  b,
           int c = 1 +
                   2)
    {
    }
}
```

Formatting the document would also write `int b` and move `+` in front of `2`. These are the joins and the one-piece move of the RH5109 fix (FMT-PIPE-035).

### 4. A comment that ends its line

```csharp
// input
class C
{
    void M(
        int a, // first
        int b)
    {
    }

    void N(
        int a, /* first */
        int b) // after
    {
    }

    void O(
        int a,
        int b // last
        )
    {
    }

    void P
        (int a, // first
        int b)
    {
    }

    void Q( // all
        int a,
        int b
        )
    {
    }
}
```

```csharp
// before
class C
{
    void M(int a, // first
        int b)
    {
    }

    void N(int a, /* first */
        int b) // after
    {
    }

    void O(int a,
        int b // last
        )
    {
    }

    void P(int a, // first
        int b)
    {
    }

    void Q( // all
        int a,
        int b)
    {
    }
}
```

```csharp
// after
class C
{
    void M(int a, // first
           int b)
    {
    }

    void N(int a, /* first */
           int b) // after
    {
    }

    void O(int a,
           int b // last
           )
    {
    }

    void P(int a, // first
           int b)
    {
    }

    void Q( // all
           int a,
           int b)
    {
    }
}
```

`M`, `N`, and `O` are RH5108, `P` is RH5105, and `Q` is RH5106. In `O`, RH5106 is not reported, because the comment sits in front of the closing parenthesis (SHARED-JOIN-001), and the parenthesis stays on its line, aligned with the parameters.

### 5. Unchanged — a comment that does not end its line, or a directive

The result stays as on `main`: only the reported token moves. In this input, RH5108 reports every method:

```csharp
// input and result of the fix, before and after: only `int a` moves behind `(`
class C
{
    void M(
        int a,
        // second
        int b)
    {
    }

    void N(
        int a, /* second */ int b,
        int c)
    {
    }

    void P(
        int a,
#if DEBUG
        int b,
#endif
        int c)
    {
    }

    void Q(
        int a, /** second */
        int b)
    {
    }

    void R(
        int // type
            a,
        int b)
    {
    }
}
```

The same holds for RH5105 and RH5106, where only the parenthesis moves.

Two of these shapes are not settled by the maintainer's answer, and this doc lists them here on the author's recommendation until the maintainer answers. One is a comment inside a parameter at the end of a line (`R`), which the confirmed rule's wording, "at the end of a parameter's line", would also reach. The other is a `/* */` comment that spans lines and ends a line.

### 6. Withheld for rare classes

Before, each of these got the fix. After, the diagnostic stays and no fix is offered:

- a list the formatter refuses as unsupported (SHARED-FIX-010), such as `void M(⏎int a // first⏎, int b)`, where a comma starts a line behind a comment (FMT-UNSUP-009) and RH5107 reports the comma;
- a list with a parameter that spans lines and has a tab in front of a line that moves (SHARED-FIX-013), which RH5601 reports;
- for RH5108, a document with a syntax error anywhere (SHARED-FIX-011, RH5108-005).

### 7. The rule pages, *How to fix it*

`documentation/rules/RH5108.md`:

> Before: Move the first parameter to the same line as the opening parenthesis. The code fix applies this change automatically.
>
> After: Move the first parameter to the same line as the opening parenthesis. The code fix lays out the parameter list: the first parameter moves onto the line of the opening parenthesis, and the following parameters are aligned under it.

`documentation/rules/RH5105.md`:

> Before: Move the opening parenthesis immediately after the preceding declaration token on the same line. The code fix applies this change automatically.
>
> After: Move the opening parenthesis immediately after the preceding declaration token on the same line. The code fix lays out the parameter list: the opening parenthesis moves behind the declaration token, and parameters on later lines are aligned under the first parameter.

`documentation/rules/RH5106.md`:

> Before: Move the closing parenthesis to the end of the line that contains the last parameter. The code fix applies this change automatically.
>
> After: Move the closing parenthesis to the end of the line that contains the last parameter. The code fix lays out the parameter list: the closing parenthesis moves behind the last parameter, and parameters on later lines are aligned under the first parameter.

The examples of the three pages do not change.

## Decisions

### The RH5108 fix lays out the whole list (maintainer, A)

The maintainer chose to lay out the whole list, as the RH5107 and RH5109 fixes and the formatter do (1, 3). The alternative was to keep moving only the first parameter. A list that has parameters sharing a line among wrapped ones is split, one parameter per line (`P` in 1).

### RH5105 and RH5106 follow (maintainer, A)

Both fixes lay out the whole list too (2), on every list they report, a parenthesized lambda's and an anonymous method's included. The alternative was to change only RH5108.

### A comment that ends its line gets the layout (maintainer, C)

The maintainer asked why a list with a trailing comment should be fixed differently from one without, since the comment only trails. The rule the maintainer confirmed is this:

- A `//` or `/* */` comment at the end of a parameter's line gets the whole-list layout, and the comment stays in place (4).
- A comment on its own line, a comment between two parameters on one line, and a directive keep today's output: only the reported token moves (5).

The alternatives were to withhold the fix for every comment in the list, as RH5107-004 and RH5109-004 do (A), and to keep today's output for every comment (B).

The requirements state the rule by its cause in the syntax tree. A comment gets the layout when it trails a token of the list's gaps — the opening parenthesis, a comma, or a parameter's last token — and only whitespace follows it up to the line break that ends that trailing trivia (RH5108-004). A documentation comment in front of a parameter is leading trivia of the parameter, so it keeps today's output (`Q` in 5). A `/* */` comment followed by a comma on its line does not end its line, so it keeps today's output, as a comment between two parameters does.

### A comment that ends the opening parenthesis's line follows the answered pattern

`Q` in 4, `( // all`, is a comment at the end of a line that holds no parameter. The answer's reason is that a comment which only trails the token in front of it does not change the layout. That reason gives one output, the whole-list layout with the comment in place, which is the formatter's. RH5108 does not report this list (SHARED-JOIN-001); RH5105 and RH5106 lay it out (RH5105-003, RH5106-003).

### The withholdings of the formatter path

SHARED-FIX-010 and SHARED-FIX-013 decide the first two cases of 6. They are unchanged requirements that hold for every fix that lays out through the formatter, and they withhold the fix for rare input classes. RH5108-005 withholds the RH5108 fix in a document with a syntax error. It does so also where the fix would move only the first parameter. A syntax error next to such a list is rare, and one condition for the whole fix keeps whether a fix is offered independent of the list's trivia.

### RH5105 and RH5106 refer to RH5108

RH5108-003 and RH5108-004 state the layout and the comment boundary once. RH5105-003, RH5105-004, RH5106-003, and RH5106-004 refer to them and state only what is their own: which token moves, and the list without parameters.

### The rule pages say that the fix lays out the list

The normal-case fix result changes for a list with more than one line, so each page's *How to fix it* says what the fix does, modelled on the RH5101 page. The withheld cases and the comment boundary are not on the pages (`documentation/rules/general-notes.md` covers comments and directives).

## Alternatives considered

- **Keep the single-gap fixes** (maintainer option B to the first question) — rejected by the maintainer's answer.
- **Change only RH5108** (maintainer option B to the second question) — rejected by the maintainer's answer. RH5105 and RH5106 would still disagree with the RH5107, RH5108, and RH5109 fixes on the same list.
- **Withhold the fix for every comment in the list, as RH5107 and RH5109 do** (option A to the third question) — rejected by the maintainer's answer. It would take away a fix that works today for common code.
- **A shared requirement for the five parameter-list fixes** — rejected for this change. The layout is stated once in RH5108-003 and referenced from RH5105 and RH5106. Moving it, with RH5107-003 and RH5109-003, into a shared spec would rewrite two accepted requirements that this change does not touch.

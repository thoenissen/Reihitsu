# The RH5105, RH5106, and RH5108 fixes lay out the whole parameter list

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5105-003 (changed), RH5105-004 (added), RH5105-005 (added), RH5106-003 (changed), RH5106-004 (added), RH5108-003 (changed), RH5108-004 (added), RH5108-005 (added); SHARED-WS-003 (clarified: *Why* and example), RH5115-004 and RH5116-004 (clarified: *Why*); rule pages `documentation/rules/RH5105.md`, `RH5106.md`, `RH5108.md` (*How to fix it*) |
| Depends on | [The RH5107 fix lays out the parameter list through the formatter](rh5107-fix-through-formatter.md), [The RH5109 fix lays out the parameter list the way the formatter does](rh5109-fix-follows-formatter.md) |

## What

- **The three fixes lay out the whole list.** The RH5108 fix (first parameter below the opening parenthesis), the RH5105 fix (opening parenthesis below the declaration), and the RH5106 fix (closing parenthesis below the last parameter) no longer delete only the one gap in front of the reported token. Each lays out the parameter list as the formatter lays it out in place. The list is the construct and its parameters are the parts (SHARED-FIX-013, FMT-PIPE-035), as for the RH5107 and RH5109 fixes. The first parameter stands behind the opening parenthesis. The further parameters stand on its line, or each starts its own line aligned one column right of the parenthesis. The closing parenthesis stands behind the last parameter. The RH5105 fix first moves the parenthesis behind the token in front of it and lays out the list from its new column.
- **Each parameter keeps its own code**, apart from the joins formatting makes inside it, such as the join of a parameter's type and its name. A parameter that spans lines moves as one piece, and a blank line behind a comma stays (FMT-PIPE-035), as for the RH5109 fix.
- **A comment, a directive, or disabled text in the list withholds the fix.** This holds wherever it stands in the list, from the opening through the closing parenthesis: at the end of a line, on a line of its own, between two tokens of a line, or inside a parameter, a documentation comment included. The diagnostic stays. This is what the RH5107 and RH5109 fixes do for the same list (RH5105-004, RH5106-004, RH5108-004). A comment behind the closing parenthesis, or on the line of the token in front of the opening parenthesis, lies outside the list and keeps the fix.
- **New withholdings for rare classes**, which come with the formatter:
  - The fix is not offered where the formatter refuses the list as unsupported (SHARED-FIX-010).
  - It is not offered where a parameter that spans lines has a tab in front of a line that moves (SHARED-FIX-013).
  - The RH5108 fix is not offered in a document with a syntax error (SHARED-FIX-011, RH5108-005). RH5105 and RH5106 report nothing in such a document (SHARED-JOIN-002).
  - The RH5105 fix is not offered where a parameter that starts on the line of the opening parenthesis spans lines (RH5105-005).
  - The diagnostics stay.
- **The rule pages** of the three rules say in *How to fix it* that the code fix lays out the parameter list.

What stays:

- What the three rules report and where (RH5105-001, RH5105-002, RH5106-001, RH5106-002, RH5108-001, RH5108-002).
- The result for a list that has only one parameter, or whose other parameters already stand where the formatter puts them, such as every rule page's example.

The code fixes are the only callers that reach the change; they are applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*).

## Why

The three fixes deleted one gap with a text edit and left the rest of the list where it was. Formatting the result then moved the other parameters under the first one. The RH5107 and RH5109 fixes lay out the same list as the formatter does, so the fixes of sibling rules disagreed on one list. Only formatting the document moved the other parameters: apart from parameters that share a line, which RH5109 reports, no rule reports them, so a second fix had nothing to correct. The three fixes shared one implementation, and on `main` (851157a) each left `int b` in another column than the formatter's, for the lists in 1 and 2. The maintainer chose to lay out the whole list for all three fixes (Decisions).

## Visible output changes

Every change is a code-fix result of RH5105, RH5106, or RH5108, or a rule page. The "before" outputs were measured with `scripts/apply-fix.sh` (LF and CRLF alike) on 34c07ff, which equals `main` for the code. The change is not built yet, so the "after" outputs are derived from the requirements. Each compiles. Each laid-out list equals the output of `scripts/format.sh` on the input, apart from the code inside a parameter in 3, which the fix keeps.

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

### 4. Withheld — a comment, a directive, or disabled text in the list

Before, the fix moved only the reported token. After, the diagnostic stays and no fix is offered. In this input, RH5108 reports every method:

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
        int a,
        // second
        int b)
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

    void N(int a,
        // second
        int b)
    {
    }

    void P(int a,
#if DEBUG
        int b,
#endif
        int c)
    {
    }
}
```

After: the input is unchanged; no code fix is offered for any of the three lists.

The same holds for RH5105 and RH5106, where before only the parenthesis moved, and for a comment between two parameters on one line, a documentation comment, a comment inside a parameter, a `/* */` comment that spans lines, and a comment behind the opening parenthesis (`void Q( // all`). RH5035 reports each of these comments. Once the comment or the directive leaves the list, the fix lays the list out as in 1 to 3.

A comment behind the closing parenthesis, or behind the token in front of the opening parenthesis on its line, lies outside the list and keeps the fix:

```csharp
// input
class C
{
    void M(
        int a,
        int b) // after
    {
    }

    void N /* note */ (
        int a,
        int b)
    {
    }
}
```

```csharp
// after (RH5108)
class C
{
    void M(int a,
           int b) // after
    {
    }

    void N /* note */ (int a,
                       int b)
    {
    }
}
```

### 5. Withheld for other rare classes

Before, each of these got the fix. After, the diagnostic stays and no fix is offered:

- a list the formatter refuses as unsupported (SHARED-FIX-010);
- a list with a parameter that spans lines and has a tab in front of a line that moves (SHARED-FIX-013), which RH5601 reports;
- for RH5108, a document with a syntax error anywhere (SHARED-FIX-011, RH5108-005);
- for RH5105, a list in which a parameter that starts on the line of the opening parenthesis spans lines (RH5105-005):

```csharp
// input
class C
{
    void N
        (int a = 1 +
                 2,
        int b = 0)
    {
    }
}
```

```csharp
// before
class C
{
    void N(int a = 1 +
                 2,
        int b = 0)
    {
    }
}
```

After: the input is unchanged; no code fix is offered. A parameter that spans lines and starts a later line keeps the fix, and moves as one piece as in 3.

### 6. The rule pages, *How to fix it*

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

### A comment, a directive, or disabled text in the list withholds the fix (maintainer, A, re-asked)

The fix is not offered when the list holds a comment, a preprocessor directive, or disabled text anywhere from the opening parenthesis's leading trivia through the closing parenthesis's leading trivia, in every documentation mode (4). The trivia is counted as RH5107-004 counts it, so all five fixes for a parameter list are withheld on the same lists.

This answer replaces an earlier one. In the first batch, the question said a comment at the end of a parameter's line was common code. The maintainer then confirmed option C: such a comment would get the whole-list layout with the comment in place, and a comment on its own line, a comment between two parameters on one line, or a directive would keep today's result, with only the reported token moving. The review before the tests found the premise wrong. RH5035 (*Comments must not be placed inside a parameter list*, enabled by default) reports every one of these comments, and RH5104 also reports each one that ends a line. So the class is rare, the case `sdd/policy.md` (*Code-fix coverage*) answers by withholding a fix. The question was asked again with that fact in the second batch, and the maintainer chose A: no fix for any comment, directive, or disabled text in the list. Once it leaves the list, the fix lays the list out as in the first decision.

With A, every fix for a parameter list gives one of two results: the formatter's layout or no fix. The single-gap fallback, the trivia-position condition that told the two comment kinds apart, and the questions it raised are gone: a comment inside a parameter, a `/* */` comment that spans lines, and a comment behind the opening parenthesis.

### The withholdings of the formatter path

SHARED-FIX-010 and SHARED-FIX-013 decide the first two cases of 5. They are unchanged requirements that hold for every fix that lays out through the formatter, and they withhold the fix for rare input classes. RH5108-005 withholds the RH5108 fix in a document with a syntax error, as SHARED-FIX-011 requires of a fix that formats through the formatter; RH5105 and RH5106 do not report in such a document (SHARED-JOIN-002).

### The RH5105 fix is withheld for a parameter that spans lines from the parenthesis's line

The RH5105 fix moves the parenthesis with a text edit before it lays out the list, so the first line of every parameter on the parenthesis's line has already moved when the layout measures how far each parameter moves. The later lines of such a parameter would then not move with its first line, and the parameter would be torn apart, against RH5108-003 and SHARED-FIX-013. The class is rare: a parameter that spans lines behind an opening parenthesis that starts a line. It is refused by its cause with a cheap syntactic check (RH5105-005, `sdd/policy.md`, *Code-fix coverage*); the alternative, a fix in which one step decides how far each parameter moves, would rebuild the fix for this one rare class. Nothing is declared unsupported: the formatter lays out such a list, and only this fix is withheld.

### RH5105 and RH5106 refer to RH5108

RH5108-003 and RH5108-004 state the layout and the withheld lists once. RH5105-003, RH5105-004, RH5106-003, and RH5106-004 refer to them and state only what is their own: which token moves, and the list without parameters.

### SHARED-WS-003 takes its example from RH5115

The RH5105, RH5106, and RH5108 fixes no longer delete only the gap in front of the reported token, so none of them uses SHARED-WS-003 any more. Its *Why* and its example named RH5105. They now name RH5115, which still joins an index access to its expression that way (RH5115-004). The requirement itself does not change. The *Why* of RH5115-004 and RH5116-004 no longer compares them with the RH5105 fix leaving the later parameters of a list where they were.

### The rule pages say that the fix lays out the list (maintainer, A)

The normal-case fix result changes for a list with more than one line, so each page's *How to fix it* says what the fix does, with the sentences in 6, modelled on the RH5101 page. The maintainer chose these sentences over leaving the pages as they were. The withheld cases are not on the pages (`documentation/rules/general-notes.md` covers comments and directives).

## Alternatives considered

- **Keep the single-gap fixes** (maintainer option B to the first question) — rejected by the maintainer's answer.
- **Change only RH5108** (maintainer option B to the second question) — rejected by the maintainer's answer. RH5105 and RH5106 would still disagree with the RH5107, RH5108, and RH5109 fixes on the same list.
- **Lay out the list around a comment that ends its line, and keep today's single-gap result for every other comment and for a directive** (option C, the first answer to the comment question) — replaced when the question was asked again. Its premise, that such a comment is common code, does not hold: RH5035 reports it. It would have kept a second, single-gap path in each of the three fixes, and the RH5107 and RH5109 fixes would have refused a list that these three lay out.
- **Keep today's single-gap result for every comment and directive in the list** (option B to the comment question) — rejected by the maintainer's answer. The fix would still disagree with the formatter on such a list.
- **Declare a comment or a directive inside a parameter list unsupported** (maintainer option A to the second batch's second question) — rejected by the maintainer, who chose B: nothing is declared unsupported. The formatter would refuse every file with a commented parameter or an `#if` around a parameter, which is much heavier than withholding one fix; the formatter keeps formatting such files.
- **A shared requirement for the five parameter-list fixes** — rejected for this change. The layout is stated once in RH5108-003 and referenced from RH5105 and RH5106. Moving it, with RH5107-003 and RH5109-003, into a shared spec would rewrite two accepted requirements that this change does not touch.

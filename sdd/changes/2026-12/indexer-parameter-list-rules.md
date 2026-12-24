# The parameter-list layout rules check indexers with accessors

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-JOIN-004 (added), SHARED-JOIN-005 (added); RH5105-001, RH5105-003, RH5106-001, RH5106-003, RH5107-001, RH5107-003, RH5108-001, RH5108-003, RH5109-001, RH5109-003 (changed: they include an indexer's list); FMT-BREAK-011 (clarified: *Why*) |
| Depends on | [An indexer's wrapped parameter list is joined onto one line](indexer-parameter-list-join.md) |

## What

RH5105, RH5106, RH5107, RH5108, and RH5109 now check the bracketed parameter list of an indexer without an expression body as they check a method's parameter list (SHARED-JOIN-004). Their fixes give the formatter's layout: one line, or one parameter per line where a parameter spans several lines (SHARED-JOIN-005). An indexer with an expression body stays with RH5419 alone. The titles, messages, and code-fix titles of RH5105 and RH5106 name the bracket.

What stays: no other parameter list is reported or fixed differently, RH5419 does not change, and the formatter does not change.

## Why

The formatter lays out the brackets, commas, and parameters of every indexer (FMT-BREAK-011, FMT-BREAK-058). The five rules named an indexer's list as a non-goal, and RH5419 covers indexers with an expression body only, so nothing reported a misplaced comma or bracket of an indexer with accessors, although the same list of a method is reported. Under [P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11), a gap inside a rule's own construct is the rule's gap.

## Visible output changes

The outputs were measured with `scripts/apply-fix.sh`: the "before" outputs without the change, the "after" outputs with it.

### 1. Diagnostics and fixes on the list of an indexer with accessors

```csharp
// input
interface I
{
    int this[int a
             , int b] { get; set; }

    int this[long a, long b
        ] { get; set; }

    int this
        [short a, short b] { get; set; }

    int this[
        byte a, byte b] { get; set; }

    int this[uint a, uint b,
             uint c] { get; set; }
}
```

Before: none of the five indexers is reported.

```csharp
// after: the diagnostics
interface I
{
    int this[int a
             {|RH5107:,|} int b] { get; set; }

    int this[long a, long b
        {|RH5106:]|} { get; set; }

    int this
        {|RH5105:[|}short a, short b] { get; set; }

    int this[
        {|RH5108:byte|} a, byte b] { get; set; }

    int this{|RH5109:[|}uint a, uint b,
             uint c] { get; set; }
}
```

```csharp
// after: the result of the fixes
interface I
{
    int this[int a, int b] { get; set; }

    int this[long a, long b] { get; set; }

    int this[short a, short b] { get; set; }

    int this[byte a, byte b] { get; set; }

    int this[uint a, uint b, uint c] { get; set; }
}
```

Not reported, before and after: a list with one parameter per line and its commas last, and every indexer with an expression body, which RH5419 reports.

```csharp
interface I
{
    int this[int a,
             int b] { get; set; }
}

class C
{
    int this[int a
             , int b] => a;
}
```

### 2. A list the formatter keeps on several lines

```csharp
// input
interface I
{
    int this[int a
             , int b = 1 +
                       2] { get; set; }

    int this[long a
             , long b, // second
             long c] { get; set; }

    int this[short a, // first
             short b
        ] { get; set; }
}
```

Before: none of the five rules reports it; RH5035 reports the comments.

```csharp
// after: the diagnostics besides those of RH5035
interface I
{
    int this[int a
             {|RH5107:,|} int b = 1 +
                       2] { get; set; }

    int this[long a
             {|RH5107:,|} long b, // second
             long c] { get; set; }

    int this[short a, // first
             short b
        {|RH5106:]|} { get; set; }
}
```

The fix for the first list gives the code below. No fix is offered for the two lists that hold a comment, as for a method.

```csharp
interface I
{
    int this[int a,
             int b = 1 +
                     2] { get; set; }
}
```

### 3. Texts of RH5105 and RH5106

They change wherever the rules report, for every kind of parameter list.

| Text | Before | After |
|---|---|---|
| RH5105 title and message | Opening parenthesis must be on declaration line | Opening parenthesis or bracket must be on declaration line |
| RH5105 code-fix title | Move opening parenthesis | Move opening parenthesis or bracket |
| RH5106 title and message | Closing parenthesis must be on line of last argument | Closing parenthesis or bracket must be on line of last argument |
| RH5106 code-fix title | Move closing parenthesis | Move closing parenthesis or bracket |

### 4. Rule pages

The pages of the five rules say that an indexer with accessors is checked and that the code fix puts its list on one line, or each parameter on its own line when a parameter still spans several lines. The titles of the pages of RH5105 and RH5106 follow the texts in 3.

### 5. A parameter that spans lines from the line of the opening bracket

```csharp
// input
interface I
{
    int this
        [int a = 1 +
                 2] { get; set; }

    int this
        [byte a, byte b = byte
             .MaxValue] { get; set; }
}
```

Before: none of the five rules reports it.

```csharp
// after: the diagnostics
interface I
{
    int this
        {|RH5105:[|}int a = 1 +
                 2] { get; set; }

    int this
        {|RH5105:{|RH5109:[|}|}byte a, byte b = byte
             .MaxValue] { get; set; }
}
```

RH5105 offers no fix for either list, as for a method (RH5105-005), also for the second one, whose line break inside the parameter the formatter joins. The RH5109 fix for the second list makes that join and gives the code below, on which RH5105 then offers its fix.

```csharp
interface I
{
    int this
        [byte a, byte b = byte.MaxValue] { get; set; }
}
```

## Decisions

### All five rules check the list

The maintainer chose option A of the run's first question: RH5105 to RH5109 all check the parameter list of an indexer with accessors, as they do a method's. The issue proposed RH5106 and RH5107 only, which would have reported the closing bracket of a list but not the opening one. A list with one parameter per line and its commas last is not reported, although the formatter joins it.

The same answer decides what the fixes write: the formatter's layout, which is one line for an indexer's list, also where a method's list gets one parameter per line. SHARED-JOIN-005 states it, with the case in which a parameter still spans several lines.

### An indexer with an expression body stays with RH5419

The maintainer chose option A of the second question: one mistake gets one diagnostic, and RH5419 already reports the whole indexer. A project that turns RH5419 off gets no diagnostic for these lists.

### A list the formatter keeps on several lines is reported as for a method

The maintainer chose option A of the third question. The formatter lays out such a list exactly like a method's, so the same report and the same limits of the fix apply: no fix is offered where the list holds a comment, a directive, or disabled text.

### The texts name the bracket

The maintainer chose option A of the fourth question. The texts of RH5107, RH5108, and RH5109 name no parenthesis and stay.

### One statement for the five rules

Which indexers are checked, and how the fix's layout differs from that of a list in parentheses, is the same decision for all five rules. It is stated once, in SHARED-JOIN-004 and SHARED-JOIN-005, and the rules' specs refer to it.

## Alternatives considered

- **Only RH5106 and RH5107 check the list** (the issue's proposal) — rejected by the maintainer.
- **No rule checks the list** — rejected by the maintainer: the same list of a method is reported.
- **A new rule, the counterpart of RH5419 for indexers with accessors, that reports every list over several lines** — rejected by the maintainer in favour of the existing rules.
- **Report indexers with an expression body as well** — rejected by the maintainer: RH5419 already reports them.
- **Report only a list the formatter puts on one line** — rejected by the maintainer: the formatter moves the commas and brackets of the other lists too.
- **Keep the texts** — rejected by the maintainer: they would name a parenthesis where a bracket is reported.

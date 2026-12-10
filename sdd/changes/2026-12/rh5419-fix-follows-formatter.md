# RH5419's fix joins an indexer's parameter list only where the formatter does

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5419-003, RH5419-004, SHARED-DIAG-010, FMT-BREAK-058 |
| Depends on | [An indexer's wrapped parameter list is joined onto one line](indexer-parameter-list-join.md) |

## What

The RH5419 code fix stops joining an indexer's parameter list by itself. It formats the indexer through the formatter alone (RH5419-003), and the formatter joins the list where FMT-BREAK-058 joins it. The fix stays offered only where that layout puts the indexer on one line (RH5419-004, unchanged in its measure).

The fix is now withheld for a wrapped list that the formatter keeps on several lines because one of its parameters spans lines through a line break the formatter keeps inside it — a binary operator wrap, a conditional wrap, a tuple type over several lines, an attribute list over several lines, and every other such line break. Today the fix joins such a list together with the parameter. The diagnostic is still reported (RH5419-001, SHARED-DIAG-010).

The fix is now offered for a wrapped list that holds a block comment inside it where the formatter still puts the list on one line: FMT-BREAK-058 does not join such a list, but every line break it holds is one the formatter removes by another requirement — behind the `[`, in front of the `]`, or inside a parameter — so the formatted indexer stands on one line with the comment between the same two tokens. Today the fix's own guard withholds it for any comment, directive, or disabled text inside a wrapped list. The fix gives the formatter's output.

Nothing else changes. The fix stays withheld where a comment, a directive, or disabled text inside the list leaves a line break the formatter keeps, and where a literal inside a parameter spans lines. A line break inside a parameter that the formatter joins, such as one inside a member access or between a parameter's type and its name, still leaves the fix offered with the same result. SHARED-DIAG-010 and the reasoning of FMT-BREAK-058 no longer describe a disagreement between the fix and the formatter.

## Why

thoenissen/Reihitsu#2141: since FMT-BREAK-058, two owners join the same brackets with different boundaries. The formatter keeps a list with a parameter that spans lines one parameter per line — the maintainer decided that boundary in [the indexer-parameter-list change](indexer-parameter-list-join.md) — while RH5419's fix, where the parameter spans lines only through line breaks in trivia, joins the list and the parameter onto one line. That change doc left the alignment to a follow-up that lets the fix delegate the join to the formatter, and the maintainer's triage of thoenissen/Reihitsu#2141 set the direction: the code fix's layout follows the formatter.

One boundary means one owner: the fix produces what the formatter produces for the indexer, and never a layout the formatter would not give the same brackets.

## Visible output changes

Every *before* is the output of `scripts/apply-fix.sh RH5419` at 6a9f63c. The *after* is derived from RH5419-004; it is not built yet. The diagnostic is the same before and after.

### RH5419 — a parameter that spans lines keeps the fix from being offered

Input:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[int a,
             int b = 1 +
                     2] => a;

    int this[long a, (int X,
                      int Y) b] => 1;

    int this[uint a, [A,
                      B] uint b] => 1;

    int this[short a,
             short b = true ?
                 1 : 2] => a;
}
```

Before — each indexer is reported, and the fix joins it onto one line:

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    int this[int a, int b = 1 + 2] => a;

    int this[long a, (int X, int Y) b] => 1;

    int this[uint a, [A, B] uint b] => 1;

    int this[short a, short b = true ? 1 : 2] => a;
}
```

After — each indexer is still reported, and no code fix is offered; the input stays as written.

The four indexers are examples of the class, not a complete list: the fix is withheld for every list the formatter keeps on several lines.

### RH5419 — unchanged: a line break inside a parameter that the formatter joins

Input:

```csharp
class C
{
    int this[byte a, byte b = byte
                 .MaxValue] => 1;

    int this[uint
                 a,
             uint b = 1] => 1;
}
```

Before and after — each indexer is reported, and the fix gives:

```csharp
class C
{
    int this[byte a, byte b = byte.MaxValue] => 1;

    int this[uint a, uint b = 1] => 1;
}
```

### RH5419 — a block comment inside a wrapped list that the formatter puts on one line no longer keeps the fix from being offered

Input:

```csharp
class C
{
    int this[
        int a, /* c */ int b] => a;

    int this[long a /* c */, long b
        ] => 1;

    int this[short /* c */ a, uint
                 b] => a;
}
```

Before — each indexer is reported, and no code fix is offered.

After — each indexer is still reported, and the fix gives the formatter's output:

```csharp
class C
{
    int this[int a, /* c */ int b] => a;

    int this[long a /* c */, long b] => 1;

    int this[short /* c */ a, uint b] => a;
}
```

### RH5419 — unchanged: a block comment next to a line break the formatter keeps

Input:

```csharp
class C
{
    int this[int a /* c */,
             int b] => a;

    int this[long a, long b /* c */
        ] => 1;

    int this[ /* c */
        short a, short b] => a;
}
```

Before and after — each indexer is reported, and no code fix is offered.

### Formatter, other code fixes, and rule pages

None. The formatter's output does not change, so no other code fix that formats an indexer changes its result. The RH5419 rule page does not change: a fix withheld for a rare class is what `documentation/rules/general-notes.md` already describes.

## Decisions

### The fix formats through the formatter alone

The maintainer chose option A for a parameter that spans lines: the formatter stays unchanged, and the fix is withheld for a list with a parameter the formatter keeps spanning lines, such as a binary operator wrap, a tuple type, an attribute list over several lines, or a conditional wrap. Asked whether the formatter should instead join such a list onto one line, inner wraps of the parameter included — which would reverse the decision on a parameter that spans lines in [the indexer-parameter-list change](indexer-parameter-list-join.md) — the maintainer kept the formatter as it is.

The fix keeps no join of its own. A second join with its own boundary is what produced the disagreement, and narrowing it to the formatter's boundary would mean predicting which parameters the formatter keeps spanning lines — the decision FMT-BREAK-058 already makes in one pass. Formatting through the formatter gives the fix that decision directly.

### A block comment inside the list withholds the fix only where the formatter keeps a line break

The maintainer chose option A for a block comment inside a wrapped list that the formatter puts on one line: the fix is offered and gives the formatter's output. With the fix's own join gone, its separate guard for a comment, a directive, or disabled text inside the list protects nothing: the fix removes no line break of its own, so a comment stays between the same two tokens (SHARED-FIX-003), and where a comment, a directive, or disabled text keeps a line break, the formatted indexer still spans lines and RH5419-004 withholds the fix. One boundary, the formatter's, decides both classes.

### The diagnostic stays

RH5419 keeps reporting a list the formatter keeps on several lines, as SHARED-DIAG-010 already records by the maintainer's earlier decision; only the fix changes.

## Alternatives considered

- **Keep the fix withheld for any comment, directive, or disabled text inside a wrapped list** (option B of the comment-class question) — rejected by the maintainer: the guard would refuse lists the formatter already puts on one line safely, and it would state the trivia boundary a second time beside the formatter's.
- **Unchanged: the fix keeps joining more than the formatter** (option B of thoenissen/Reihitsu#2141) — the fix and the formatter keep two boundaries for the same brackets, and the fix writes a layout the formatter would never give.
- **The formatter joins a list with a parameter that spans lines too** — rejected by the maintainer in [the indexer-parameter-list change](indexer-parameter-list-join.md): it continues the list on a line the multi-line parameter has already broken (FMT-BREAK-013).
- **RH5419 stops reporting a list the formatter keeps** — not asked by thoenissen/Reihitsu#2141, and the maintainer decided earlier that RH5419 reports such a list (SHARED-DIAG-010).

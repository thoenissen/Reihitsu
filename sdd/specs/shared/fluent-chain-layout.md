# Shared — Fluent chain layout

| | |
|---|---|
| ID prefix | SHARED-CHAIN |
| Status | Active |
| Code owners | `FluentChain`, `FluentChainLink`, `FluentChainUtilities`, `FluentChainAnalyzerBase`, `FluentChainCodeFixHelper` |
| Uses | FMT-BREAK-077, FMT-BREAK-099, FMT-PIPE-002, FMT-PIPE-017, SHARED-BLANK-008, SHARED-COMMENT-012, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-014, SHARED-LIMIT-003 |

This spec covers the layout of member-access chains (`items.Where(…).Select(…)`) that the analyzer and the formatter must agree on: what a chain is, when it counts as wrapped, which links must start a line, and the column wrapped links align to. The analyzer rules RH5112, RH5201, and RH5048 report against this policy, and the code fixes of RH5112, RH5201, RH5115, and RH5116 lay a chain out by it; the formatter's line-break phase (FMT-BREAK) and indentation phase (FMT-INDENT) produce it.

## Non-goals

- Reporting a chain because its line is long. No analyzer rule does.
- Which chains the formatter wraps because their line is long, and in which order with other constructs — FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-082.
- Comments between later links of a wrapped chain — only a comment in front of the first link has a rule.
- How the formatter rejoins a member name split from its dot or an attached part split from its element — specified in FMT-BREAK; RH5115 reports an element access or a conditional element access split from its element, and RH5116 a null-forgiving operator.

## Requirements

### SHARED-CHAIN-001 — A chain is a root, links, and attached parts

Analyzer and formatter MUST model a chain as one root followed by links and attached parts. A link is a member access or member binding together with its operator `.`, `?.`, `!.`, or `!?.`. An attached part — an argument list, an element access, a conditional element access, or a null-forgiving operator not followed by `.` or `?.` — belongs to the element in front of it and is never a link. The links in front of the first invoked link form the prefix; every link from the first invoked link on forms the chain part. A chain without an invoked link consists of its prefix only. Only the outermost node of a chain is analyzed or laid out as a chain.

Why: Every layout rule below counts links. Treating an argument list or an index as a link would force `[0]` or `(x)` onto a line of its own, and treating a property prefix (`settings.Items`) like a call would force every property read of a long expression onto its own line. One model in one place keeps both surfaces counting the same links.

Example — the element access `[0]` is an attached part, so it belongs to the `.Select(…)` element and does not start a line:

```csharp
class C
{
    void M()
    {
        var d = items.Where(x => x.A)
                     .Select(x => x.B)
                     [0];
    }
}
```

```csharp
class C
{
    void M()
    {
        var d = items.Where(x => x.A)
                     .Select(x => x.B)[0];
    }
}
```

### SHARED-CHAIN-002 — A chain is wrapped by its author, or by the formatter when its line is too long

A chain MUST count as wrapped only when one of its link operators starts a line (SHARED-BLANK-008) or holds a line break. An analyzer MUST NOT report a chain the author wrote on one line for not being wrapped, however long the line is. The formatter MUST NOT introduce a wrap in such a chain unless one of its lines is longer than the maximum line length (SHARED-LIMIT-003) and FMT-BREAK-077 wraps it, or the chain stands in the header of a `for` statement and FMT-BREAK-099 wraps it because it cannot stand on one line; the chain then counts as wrapped, like one its author wrapped.

Why: Within the limit a project sets, whether a chain is worth wrapping depends on the reader and the surrounding code, so it is the author's decision, and the policy only governs how a wrapped chain is laid out. A chain with a line over the limit is wrapped by the formatter, as the maintainer decided; no rule reports it, because the author has nothing to decide there.

Example:

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A).Select(x => x.B).OrderBy(x => x).ThenBy(x => x).ToList().AsReadOnly();
    }
}
```

is left unchanged by the formatter with the default maximum line length of 150 and is not reported. With the maximum line length 80, the formatter wraps it:

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
                     .Select(x => x.B)
                     .OrderBy(x => x)
                     .ThenBy(x => x)
                     .ToList()
                     .AsReadOnly();
    }
}
```

### SHARED-CHAIN-003 — The first link stays on the root's line

The chain's first link MUST stay on the line the root ends on, whether it is a call or a property read. RH5112 reports a first link that starts a line; the formatter joins it to the root's line.

Why: The root says what the chain operates on. Starting the first link on a new line separates the receiver from the first thing done to it and leaves the root dangling on a line of its own.

Example:

```csharp
class C
{
    void M()
    {
        var c = items
                .Where(x => x.A)
                .Select(x => x.B);
        var a = order
                .Customer
                .Address;
    }
}
```

```csharp
class C
{
    void M()
    {
        var c = items.Where(x => x.A)
                     .Select(x => x.B);
        var a = order.Customer
                     .Address;
    }
}
```

### SHARED-CHAIN-004 — A comment or directive before the first link keeps it in place

When a comment, a preprocessor directive, or disabled text sits between the root and the chain's first link, SHARED-CHAIN-003 MUST NOT apply to that chain: RH5112 does not report it and the formatter does not join the link. RH5048 reports such a comment instead, so the author can move it.

Why: Joining the link would either move the comment behind code or swallow a directive into a line, both of which change user-authored content (FMT-PIPE-002). Reporting the comment rather than the link points the author at the actual obstacle.

Example:

```csharp
class C
{
    void M()
    {
        var a = items // c
                .Where(x => x.A)
                .Select(x => x.B);
        var b = items
#if X
                .Where(x => x.A)
#endif
                .Select(x => x.B);
    }
}
```

is left unchanged.

### SHARED-CHAIN-005 — In a wrapped chain, each later call starts its own line

In a wrapped chain, every link of the chain part after the first invoked link MUST start its own line. The prefix links and the links of a chain without an invoked link MUST keep the line the author put them on. RH5201 reports a later link that does not start a line; the formatter breaks the line in front of its operator.

The first invoked link MUST start its own line when the line the root ends on does not reach it. That is the case when:

- a line break, counted as SHARED-CHAIN-007 counts one, stands in front of the operator of a link between the chain's first link and the first invoked link, or, when no comment, preprocessor directive, or disabled text keeps it there, between that operator's own tokens; or
- a comment, a preprocessor directive, or disabled text keeps the chain's first link on its own line (SHARED-CHAIN-004).

A line break in front of the chain's first link that SHARED-CHAIN-003 removes does not count, nor does a line break between the first link's own operator tokens, which SHARED-CHAIN-006 removes, nor a line break that a comment, a directive, or disabled text keeps between a prefix link's operator tokens, which RH5201 does not count as splitting the operator; the formatter refuses every input that holds one as unsupported. Otherwise the first invoked link keeps the line the author put it on. RH5201 reports a first invoked link that must start its own line and does not; the formatter breaks the line in front of its operator.

The one exception is a link whose operator stands on the last line of a delimited comment that spans several lines and stands below the token in front of the link — a line break stands between that token and the comment — behind the comment's closing `*/`, also when other comments stand between the `*/` and the operator; such a link does not start its line (SHARED-COMMENT-012). In a wrapped chain such a link MUST start its own line, also when it is a prefix link, a link of a chain without an invoked link, or the first invoked link: the formatter breaks the line in front of its operator, and RH5201 reports the link as SHARED-COMMENT-012 specifies for a rule that checks in which column a line starts, also when a second comment stands between the `*/` and the operator. A comment that starts on the line of the token in front of the link is not covered: the link behind its `*/` is judged as a link behind code on its line (SHARED-CHAIN-007). This exception does not decide the chain's first link, which SHARED-CHAIN-003 and SHARED-CHAIN-004 govern, nor whether a chain whose only line breaks lie inside such a comment counts as wrapped.

Why: Once a chain is wrapped, one step per line is what makes it scannable; a wrapped chain that still carries several calls on one line hides steps at the end of a line. A property prefix (`settings.Items`) is not a step of the pipeline, so it may stay together on one line, and a chain of property reads has no steps at all. The first call stays on the root's line while that line holds the receiver and the first step together; once the prefix is wrapped, or the first link is held below the root, that line no longer reaches the first call, and the first call behind a wrapped property read would be a step hidden at the end of a line like any later one. A link behind the tail of a comment that spans several lines has no line of its own to keep: the author wrote it on the line the comment started on, so it gets a line of its own like every other step of a wrapped chain.

Example:

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
                     .Select(x => x.B).ToList();
        var b = order.Customer
                     .Address.Street;
        var c = settings.Items
                        .Where(x => x.A).Select(x => x.B);
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
                     .Select(x => x.B)
                     .ToList();
        var b = order.Customer
                     .Address.Street;
        var c = settings.Items
                        .Where(x => x.A)
                        .Select(x => x.B);
    }
}
```

Example — the wrapped prefix link `.Values` in `a`, and the comment that holds the first link `.Values` below the root in `b`, leave the root's line short of the first call `.Where(…)`, so it starts its own line; in `c`, the line break in front of the first link is removed (SHARED-CHAIN-003), the root's line reaches the first call, and the chain is no longer wrapped:

```csharp
class C
{
    void M()
    {
        var a = settings.Items
                        .Values.Where(x => x.A);
        var b = items // c
                .Values.Where(x => x.A);
        var c = settings
            .Items.Where(x => x.A);
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = settings.Items
                        .Values
                        .Where(x => x.A);
        var b = items // c
                .Values
                .Where(x => x.A);
        var c = settings.Items.Where(x => x.A);
    }
}
```

Example — the prefix link `.B` and the first invoked link `.C()` stand behind the comment's last line, so each starts its own line and aligns with the anchor:

```csharp
class C
{
    void M(dynamic a)
    {
        var r = a.B

                 /* x
        */ .B
                 .C()
                 .D();
        var s = a.B

                 /* x
        */ .C()
                 .D();
    }
}
```

```csharp
class C
{
    void M(dynamic a)
    {
        var r = a.B

                 /* x
        */
                 .B
                 .C()
                 .D();
        var s = a.B

                 /* x
        */
                 .C()
                 .D();
    }
}
```

### SHARED-CHAIN-006 — A link operator is never split

A line break MUST NOT sit inside a link operator (between the `?` and the `.` of `?.`, or between the `!` and the `.` of `!.`). RH5201 reports such a link; the formatter moves the line break in front of the operator's first token.

Why: `?.` and `!.` read as one operator. Splitting them leaves a `?` or `!` dangling at the end of a line, where it reads as a conditional or a negation rather than as part of the next link.

Example:

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)?
                     .Select(x => x.B);
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
                     ?.Select(x => x.B);
    }
}
```

### SHARED-CHAIN-007 — Wrapped links align to the anchor link

Every link that starts a line MUST start in the column of the chain's anchor. A link starts a line here when a line break stands in the trivia between the first token of its operator and the token in front of it, counted as SHARED-BLANK-008 counts one: an end-of-line trivia, or the line break that ends a `///` comment, a directive, or disabled text. A line break inside the text of a delimited comment (`/* … */`, `/** … */`) does not count. A link whose operator stands behind the closing `*/` of a delimited comment that spans lines therefore starts a line here only when such a line break stands in front of the comment, as when the comment starts its own line (SHARED-CHAIN-005, example `r`); behind a comment that starts on the line of the token in front of it, the link does not start a line here, so it can be the anchor: in `x.Next /* c` ⏎ `*/ .Next` ⏎ `.Self()`, the first link that starts a line is `.Self()`, and the anchor is the `.Next` behind `*/`, not the first `.Next`. A line break between the operator's own tokens does not make the link start a line (SHARED-CHAIN-006). The anchor is the operator of:

- the first invoked link in front of the first link that starts a line, when an invoked link comes before it;
- otherwise, the last link in front of the first link that starts a line — the last link of the prefix on the line the first wrapped link continues, such as `.Count` in `x.Items.Count` ⏎ `.ToString()`, and the last link of a chain without an invoked link, such as `.Address` in `order.Customer.Address` ⏎ `.City`;
- otherwise — when the first link itself starts a line — the chain's first link.

When SHARED-CHAIN-004 keeps the first link on its own line, the anchor is the start of the root. RH5201 reports a misaligned link; the formatter's indentation phase aligns it.

Only the links in front of the first link that starts a line decide the anchor: a link behind it never becomes the anchor, also when it shares a line with it (`x.Items` ⏎ `.Count.Length` ⏎ `.ToString()` aligns to `.Items`, not to `.Count`). An invoked link in front of the first link that starts a line takes precedence over the links behind it on its line, so a chain whose later calls still share the root's line aligns to its first call, where formatting the chain leaves it as the last link on that line (SHARED-CHAIN-005).

Why: Aligning the dots makes the chain read as a column of steps under the one they continue. When the first wrapped link continues a run of property reads (`x.Items.Count`), it continues the last of them, so it aligns under that one, as it aligns under the first call when the run ends with a call. The fallback to the root keeps the chain aligned when a comment prevents the first link from joining the root's line. The line breaks that decide the anchor are the ones SHARED-BLANK-008 counts, and a delimited comment belongs to the line it starts on (SHARED-COMMENT-012), so a link behind its `*/` continues the line the comment starts on and starts a line here only when that line is a new one.

Example:

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
            .Select(x => x.B);
        var b = this.Settings.Items
            .Where(x => x.A);
        var c = items // c
            .Where(x => x.A);
        var d = x.Items.Count
            .ToString();
        var e = order.Customer.Address
            .City;
        var f = x.Items
            .Count.Length
            .ToString();
        var g = items.Where(x => x.A).Select(x => x.B)
            .ToList();
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = items.Where(x => x.A)
                     .Select(x => x.B);
        var b = this.Settings.Items
                             .Where(x => x.A);
        var c = items // c
                .Where(x => x.A);
        var d = x.Items.Count
                       .ToString();
        var e = order.Customer.Address
                              .City;
        var f = x.Items
                 .Count.Length
                 .ToString();
        var g = items.Where(x => x.A)
                     .Select(x => x.B)
                     .ToList();
    }
}
```

### SHARED-CHAIN-008 — A chain fix gives the chain its formatted layout

A code fix that lays out a chain MUST give the whole chain — every link, not only the reported one — the line breaks that formatting the document without a maximum line length gives it (SHARED-FIX-014), and the columns the formatter gives it from the column its first token keeps (SHARED-CHAIN-009), and MUST NOT split a link operator.

Why: One diagnostic of a chain is usually one of several, and fixing one link at a time could leave the chain in a layout the formatter would change again. Taking the layout the formatter gives the whole chain, instead of a layout of its own, clears every diagnostic the chain had in one application.

Example — the RH5201 fix, applied to the first of two misplaced links:

```csharp
using System.Linq;

class C
{
    void M(int[] items)
    {
        var a = items.Where(x => x > 0)
            {|RH5201:.|}Select(x => x){|RH5201:.|}ToList();
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] items)
    {
        var a = items.Where(x => x > 0)
                     .Select(x => x)
                     .ToList();
    }
}
```

### SHARED-CHAIN-009 — A chain fix changes only the chain

A code fix that lays out a chain MUST change only the chain. The chain's first token MUST keep its line and its column in the document, and the chain's other lines MUST be laid out as the formatter lays them out from that column (FMT-PIPE-017). The code in front of the chain on its line, the rest of the statement or member declaration that contains the chain, and the code behind the chain MUST stay as written (SHARED-FIX-006), also where formatting the document would change them — such as the spacing of a declaration in front of the chain, which would move the chain's first token, or the body of an `if` statement whose condition holds the chain. When formatting the result later moves the chain's first token and the lines aligned to it, that move is not a difference SHARED-FIX-007 counts.

Why: The diagnostic is about the chain, so the code around it is the author's layout, which the formatter and the layout rules correct on their own. The columns of a wrapped chain depend on where the chain starts; laying the chain out from the column its first token has in the document keeps its links aligned to that token wherever the code in front of it stands, so the chain alone is laid out as the formatter lays it out there, with no second layout of the code around it.

Example — the RH5201 fix leaves the code behind the chain as written:

```csharp
class C
{
    int M(dynamic a, int d)
    {
        var r = a.B()
            {|RH5201:.|}C() + d+1;

        return r;
    }
}
```

```csharp
class C
{
    int M(dynamic a, int d)
    {
        var r = a.B()
                 .C() + d+1;

        return r;
    }
}
```

Example — the RH5112 fix leaves the declaration in front of the chain as written, and aligns the later link under the first one from the column the chain's first token keeps:

```csharp
class C
{
    object M(dynamic a)
    {
        var r=a
            {|RH5112:.|}B()
            .C();

        return r;
    }
}
```

```csharp
class C
{
    object M(dynamic a)
    {
        var r=a.B()
               .C();

        return r;
    }
}
```

Formatting the document would also write `var r = a`, and the chain with it two columns further right.

Example — the RH5112 fix of a chain in the condition of an `if` statement leaves the rest of the condition and the body as written:

```csharp
class C
{
    void M(int x, dynamic a)
    {
        if (x==1 && a
            {|RH5112:.|}B())
        {
            int  y = 1;
        }
    }
}
```

```csharp
class C
{
    void M(int x, dynamic a)
    {
        if (x==1 && a.B())
        {
            int  y = 1;
        }
    }
}
```

Formatting the document would also write `x == 1` and `int y = 1;`.

# An auto-accessor list joins the line a wrapped declaration ends on

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-024 |
| Depends on | [declaration-head-joins.md](declaration-head-joins.md) |

## What

A property or an indexer can have an accessor list whose accessors are all auto accessors with no attributes, comments, or directives. The line-break phase now puts such a list on one line, on the line the declaration ends on, also when the declaration stays over several lines (FMT-BREAK-024). A declaration can stay over several lines for any reason; examples are a line break that a comment or a directive keeps inside it (FMT-BREAK-001), a wrap another requirement keeps inside it, such as an indexer's parameter list with one parameter per line (FMT-BREAK-012), and a literal or a comment that itself spans several lines. The list joins that line whether the author wrote it there or over several lines below it.

Before this change, the list stayed on one line only behind a declaration that is on one line after the phase's joins. Behind any other declaration, the phase laid the list out over several lines, with its braces and each accessor on their own lines.

Nothing changes for these lists:

- a list with an attribute on an accessor, which still depends on whether the declaration is on one line;
- a list with a comment or a directive inside it, which is still laid out over several lines (FMT-BREAK-025);
- a list with a comment, a directive, or disabled text in the gap between the token in front of its opening brace and the brace, whether or not that trivia keeps the brace off the token's line (`int R // r⏎{ get; set; }`, `int Q /* q */ { get; set; }`), which this change does not decide.

A code fix that lays out such a property or indexer through the formatter now produces the one-line list, because the fix formats that code as the formatter does. No fix's requirement changes. Every code fix was run with `scripts/apply-fix.sh` on fixtures that hold the affected shapes, and the fixes whose providers name a property or an indexer were also run on fixtures that make them report there. Among the fixes measured, only the RH5111 fix formats such a property, and its result changes (below). The measured fixes are examples, not a complete list for every input. RH7107 reorders the accessors and keeps the layout as written. RH7103 moves the property and keeps its layout as written. RH5113 joins only the semicolon. RH2001 offers no fix behind the comment. RH5408 does not report a wrapped signature (RH5408-002).

## Why

thoenissen/Reihitsu#1830 asked about an auto-accessor list behind a declaration that stays over several lines. One case was a property whose type and name are separated by a comment (`public int // c⏎P { get; set; }`), and others were indexers and properties whose declarations keep a wrap. The author's one-line list was spread over four or more lines, a shape that only these declarations produced. A declaration that the phase joins onto one line already kept the list on that line. The list belongs to the end of the declaration: a wrap in front of it says nothing about the accessors.

## Visible output changes

Every *before* below is the output of `main` at a13a845, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* is derived from the requirement; it is not built yet.

### Formatter

Input:

```csharp
class C
{
    public int // c
        P { get; set; }
}

interface I
{
    int this[int a,
             int b] { get; }

    int this[long a,
             long b]
    {
        get;
        set;
    }
}
```

Before:

```csharp
class C
{
    public int // c
        P
    {
        get;
        set;
    }
}

interface I
{
    int this[int a,
             int b]
    {
        get;
    }

    int this[long a,
             long b]
    {
        get;
        set;
    }
}
```

After:

```csharp
class C
{
    public int // c
        P { get; set; }
}

interface I
{
    int this[int a,
             int b] { get; }

    int this[long a,
             long b] { get; set; }
}
```

### Code-fix results

RH5111 · Assignments must have proper line breaks, on a property initializer whose value starts below the `=`:

```csharp
internal class C
{
    public int // c
        Q { get; set; } =
            5;
}
```

Before:

```csharp
internal class C
{
    public int // c
        Q
    {
        get;
        set;
    } = 5;
}
```

After:

```csharp
internal class C
{
    public int // c
        Q { get; set; } = 5;
}
```

## Decisions

### The list joins the line a wrapped declaration ends on, however it was written

The maintainer chose option B for the run's shape question. Behind a declaration that stays over several lines, the list goes on the line the declaration ends on, also when the author wrote it over several lines. The maintainer added that the wrapped indexer signature itself (`int this[int a,⏎int b]`) should also become single-line, and that this can be a follow-up. The lead made it a follow-up, so this change keeps the declaration's own wraps as they are.

### The RH5111 fix result keeps the one-line list; the comment's position is declared unsupported separately

The maintainer was shown the RH5111 result above and answered that a comment between a declaration's type and its name, as in `public int // c⏎Q`, is not supported at that position. Asked whether to declare that shape unsupported in this run or in a separate change, the maintainer chose a separate change. This change therefore keeps the RH5111 result as shown, with the one-line list (`Q { get; set; } = 5;`), and declares nothing unsupported. A follow-up issue records the answer and declares the shape later; until then, FMT-BREAK-024 applies to it as to every declaration that stays over several lines.

## Alternatives considered

- **Keep today's layout and only clarify FMT-BREAK-024 (option A)** — rejected by the maintainer. The author's one-line list would grow to four lines for a reason that has nothing to do with the accessors.
- **Keep the list on the declaration's last line only when the author wrote it there (option C)** — rejected by the maintainer. The output would depend on how the list was written. A declaration on one line already gets its list joined however it was written.
- **Join the wrapped indexer parameter list in this change** — rejected by the lead and left for a follow-up, as the maintainer allowed. Joining a declaration's parameter list is a different decision of FMT-BREAK-011 and FMT-BREAK-012 and needs output questions of its own.
- **A requirement of its own for a declaration that stays over several lines** — rejected. Where the list goes is one decision of FMT-BREAK-024, and the case is a qualifier of that requirement with the same reason, so it stays in it.

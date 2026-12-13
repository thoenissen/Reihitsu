# Every enum member starts its own line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-065 (added), FMT-BREAK-038 (extended to the commas of an enum), RH5404-003 (enum members laid out), FMT-PIPE-017 (wording: an enum member behind another one) |

## What

The formatter puts every enum member on a line of its own, however short the members are (FMT-BREAK-065). Until now the line breaks of an enum member list were a non-goal of the line-break phase, and the formatter kept the members on the lines the author wrote them on, so a trivia-free `enum E{A,B,C}` became `A, B, C` on one line between the braces.

- The comma behind a member stays at the end of that member's line, and a comment behind the comma stays behind it; the line break comes after them.
- A comma that starts a line between two members (comma-first style) moves behind the member in front of it, as it already does in initializers, collection expressions, patterns, switch expressions, and base lists (FMT-BREAK-038).
- A line break inside the text of a multi-line comment does not count as the line break in front of a member, as for the arms of a switch expression (FMT-BREAK-060): a member behind the `*/` of a multi-line comment that starts on the line of the comma in front of the member gets a line break behind that comment. A member behind the `*/` of a multi-line comment that starts its own line already starts behind the line break in front of the comment and keeps its line, as it does today.
- Putting a member on its own line inserts no blank line, and the blank lines the author wrote stay. A blank line another phase writes is unchanged: a documentation comment written behind the comma in front of a member, which the documentation-comment phase already moves onto a line of its own in front of that member (FMT-DOC-001), keeps the blank line above it (FMT-BLANK-012).
- Members inside an inactive `#if` branch are disabled text and stay as written.

An attribute list in front of a member that is not the first one no longer stays behind the comma of the member in front of it: it starts its own line, as FMT-BREAK-027 already demands for every member's attribute lists.

The RH5404 code fix formats the enum it reports through the formatter, so its result now puts each enum member on a line of its own as well; RH5404-003 and the rule page say so. The fix keeps an attribute list on its member's line (RH5404-003), so a member with an attribute list behind a comma starts its line with that list, where whole-document formatting puts the list on a line of its own. The rule itself reports what it reported before: enum members that share a line between braces on lines of their own stay unreported. The RH5110 fix formats the whole generic type it reports, so an enum nested in that type gets one member per line too. The RH5111 fix of an enum member does not change: it writes back only the member, which keeps its line and column in the document (FMT-PIPE-017), and FMT-PIPE-017 now names an enum member behind another one among the targets in front of which the context's layout breaks the line.

## Why

The formatter's goal is to format code written without trivia completely (`sdd/policy.md`, *Formatter completeness*). The trivia-free measurement of 2026-12-08 found the gaps between enum members left to the author: 377 occurrences in 59 files, one of them a line of 726 characters in `thoenissen/Scruffy`. The braces of an enum already start their own lines, and the other lists laid out between braces on lines of their own — the members of a type and the arms of a switch expression — already get one element per line. A member behind another one is hidden at the end of a line, and adding, removing, or documenting a member rewrites a line that holds others.

## Visible output changes

The formatter's output, in whole-document formatting and the CLI. The members of an enum written on one line:

```csharp
enum E{A,B,C}
```

Before:

```csharp
enum E
{
    A, B, C
}
```

After:

```csharp
enum E
{
    A,
    B,
    C
}
```

Values, attribute lists, comments behind and in front of a comma, and a member behind a wrapped value:

```csharp
using System;

enum E
{
    A = 1, [Obsolete] B = 2, /* c */ C = 4, // d
    D = A
        | B, F /* e */, G
}
```

Before:

```csharp
using System;

enum E
{
    A = 1, [Obsolete]
    B = 2, /* c */ C = 4, // d
    D = A
        | B, F /* e */, G
}
```

After:

```csharp
using System;

enum E
{
    A = 1,
    [Obsolete]
    B = 2, /* c */
    C = 4, // d
    D = A
        | B,
    F /* e */,
    G
}
```

Commas written at the start of a line:

```csharp
enum E
{
    A
    , B
    , // c
    C
}
```

Before: unchanged.

After:

```csharp
enum E
{
    A,
    B, // c
    C
}
```

A member behind a multi-line comment, and a member behind a comment that starts its line:

```csharp
enum E
{
    A, /* x
    y */ B,
    /* c */ C
}
```

Before: unchanged.

After:

```csharp
enum E
{
    A, /* x
    y */
    B,
    /* c */ C
}
```

Members in an inactive branch, shown as parsed in a build that does not define `X`:

```csharp
enum E
{
    A, B,
#if X
    C, D,
#endif
    F
}
```

Before:

```csharp
enum E
{
    A, B,
#if X
    C, D,
#endif
    F
}
```

After:

```csharp
enum E
{
    A,
    B,
#if X
    C, D,
#endif
    F
}
```

The RH5404 code fix (*Element must not be on a single line*):

```csharp
enum E { One, Two }
```

Before:

```csharp
enum E
{
    One, Two
}
```

After:

```csharp
enum E
{
    One,
    Two
}
```

The RH5404 code fix on an attribute list behind a comma; the list stays on its member's line (RH5404-003), unlike whole-document formatting, which gives `[Obsolete]` and `B` a line each (the second example above):

```csharp
using System;

enum E { A, [Obsolete] B }
```

Before:

```csharp
using System;

enum E
{
    A, [Obsolete] B
}
```

After:

```csharp
using System;

enum E
{
    A,
    [Obsolete] B
}
```

A documented member written behind a comma, in whole-document formatting and the CLI, where documentation comments are parsed. The documentation-comment phase already moves the comment onto a line of its own, with a blank line above it (FMT-DOC-001, FMT-BLANK-012), and the member behind it on its line then already starts behind a line break, so nothing changes:

```csharp
enum E
{
    A, /** d */ B
}
```

Before and after:

```csharp
enum E
{
    A,

    /** d */ B
}
```

The RH5110 code fix (*Generic type constraints should be on their own line*) on a type that holds an enum:

```csharp
class C<T> where T : class
{
    enum E { A, B }
}
```

Before:

```csharp
class C<T>
    where T : class
{
    enum E
    {
        A, B
    }
}
```

After:

```csharp
class C<T>
    where T : class
{
    enum E
    {
        A,
        B
    }
}
```

The rule page of RH5404, *How to fix it*: the sentence "The members of an enum may stay together on one line between the braces." is replaced by "The code fix applies this change automatically, and it also puts each member of an enum on a line of its own. Enum members that share a line between braces on lines of their own are not reported by this rule."

## Decisions

### One member per line, always

Every enum member starts its own line, whatever the line length. This is option A of thoenissen/Reihitsu#2178, which the maintainer confirmed (2026-12, answer 1A). Putting a member on its own line adds no blank line.

### The comma stays behind its member

The line break goes behind the comma and behind a comment that trails it, as it does between the arms of a switch expression and between the elements of every other list: a comma ends its element's line. A comma that starts a line moves behind the member in front of it (FMT-BREAK-038), because otherwise the member behind it could only start its line by leaving the comma alone on a line of its own.

### The maintainer's answers

The maintainer confirmed every entry under *Visible output changes* as this document proposes it (2026-12, answers 1A to 6A):

1. Every enum member stands on its own line, always, and no blank line is added.
2. The comma, and a comment that trails it, stay at the end of the member's line. An attribute list of a member behind a comma starts its own line in whole-document formatting.
3. A comma that starts a line between two members moves behind the member in front of it.
4. A member behind a multi-line comment gets its own line. A member behind a comment that starts its line keeps that line.
5. The RH5404 and RH5110 fixes put each enum member on its own line. The RH5404 fix keeps an attribute list on its member's line.
6. The RH5404 rule page sentence is replaced as proposed.

A case that one of these answers' reasons covers is decided the same way and is not asked again. One such case is decided by answer 4 (2026-12, repair round 1 of the run): a member behind a multi-line comment that starts its own line keeps that line, because the comment starts its line, as `/* c */ C` does. The output equals today's:

```csharp
enum E
{
    A,
    /* x
    y */ B
}
```

Before and after: unchanged.

### Line breaks counted as SHARED-BLANK-008 counts them

A line break inside the text of a multi-line comment does not count, as for the arms of a switch expression (FMT-BREAK-060), so a member behind the `*/` of a multi-line comment that starts on the comma's line gets a line break of its own. A multi-line comment that starts its own line stands behind a line break that does count, so the member behind its `*/` keeps its line.

### No analyzer rule changes

RH5404 keeps not reporting enum members that share a line between braces on lines of their own, which its spec decides as a non-goal. The formatter may do more than the analyzers (`sdd/README.md`, P11).

## Alternatives considered

- **One member per line only past a line-length limit (option B)** — rejected: the formatter has no line-length limit; the line-break phase only normalizes wraps the author made, apart from the shapes it always lays out over several lines, and an enum would join those shapes.
- **Keep the author's line breaks (option C)** — rejected: it leaves trivia-free code unformatted, which the measurement counts as a gap of ordinary syntax.
- **Keep a comma-first layout as written** — rejected: the member behind such a comma does not start its line, so the requirement could only hold by leaving the comma alone on a line.
- **Count a line break inside a multi-line comment, as the one-member-per-line rule of a type's members does in the code today** — rejected: a member behind the `*/` of a multi-line comment that starts on the comma's line does not start its line by SHARED-BLANK-008, which every phase and analyzer shares, and the arms of a switch expression already follow it.

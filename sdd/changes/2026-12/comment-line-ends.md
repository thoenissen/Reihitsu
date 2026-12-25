# The end of a line in a comment and in disabled text is not content

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, FMT-EOL-006, FMT-PIPE-043 (added), FMT-CLEAN-001 (reference added), FMT-CLEAN-004, FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-010 (reference added), FMT-CLEAN-011, FMT-DOC-003, FMT-DOC-005, FMT-DOC-006, FMT-DOC-008, FMT-DOC-011, FMT-DOC-012, FMT-DOC-013, FMT-INDENT-007, FMT-INDENT-011, FMT-BREAK-026 (wording), FMT-TAB-003, FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-010, FMT-PIPE-015, FMT-PIPE-019, FMT-PIPE-020, FMT-PIPE-030, FMT-PIPE-032, FMT-PIPE-035, FMT-PIPE-037, SHARED-FIX-003, SHARED-FIX-008, SHARED-FIX-013, SHARED-FIX-017, RH8301-001 (wording), RH8305-004 |
| Depends on | [Directive lines end without whitespace](directive-line-end-whitespace.md) |

## What

The whitespace at the end of a line, and the characters that break the line, are no longer part of what the formatter keeps in a comment or in disabled text:

- Every line of every comment — `//`, `/* */`, `///`, and `/** */`, wherever it stands, the lines of a `<code>` sample included — loses the whitespace at its end (FMT-CLEAN-012).
- A documentation line with nothing but whitespace behind `///` becomes a bare `///`, a single space included, and an empty `<summary>` gets a bare `///` line between its tags (FMT-DOC-006, FMT-DOC-008).
- A line break inside a `/* */` comment becomes the file's line ending (FMT-EOL-005), as one inside a documentation comment already does.
- When a whole document is formatted, disabled text loses the whitespace at the end of its lines and gets the file's line ending (FMT-CLEAN-013, FMT-EOL-006), unless disabled text anywhere in the file holds `@"`, `@$"`, or `"""`: then all disabled text of the file stays as written (FMT-PIPE-043).
- A code fix removes the whitespace from the comments inside the construct it formats and is still offered; it leaves disabled text, and the comments above the construct, as written.

String literals do not change, and neither does anything else inside a comment or disabled text. How the file's line ending is detected does not change: the line breaks inside `/* */` comments and disabled text still do not count.

RH5602, RH5604, and RH8301 do not change: they go on not reporting these line ends, and the formatter does more than they do.

## Why

The formatter removes whitespace at the end of code lines and directive lines and gives a file one line ending, but it kept both inside comments and disabled text, because the compiler reads them as part of the text. So a formatted file still held whitespace at its line ends and could hold mixed line endings. At the end of a line, neither says anything to a reader.

A string literal is the exception: there, the end of a line is part of the value. Disabled text can hold a string that another build compiles, so the formatter leaves the disabled text of a file alone where such a string could span lines.

## Visible output changes

`···` stands for three spaces and `·` for one space at the end of a line, and `␍` for a `\r` in front of the line break. The Playground shows the same output as the CLI, and `--check` now reports a file whose only difference is one of these line ends.

### 1. Whitespace at the end of a comment's line

```csharp
class C
{
    // one···
    int _a; // two···

    /* three···
       four */
    int _b;

    /// <summary>
    /// Five···
    /// <code>
    /// M();···
    /// </code>
    /// </summary>
    int _c;

    /**
     * <summary>Six</summary>···
     */
    int _d;

    /// <summary>Seven···
    int _e;

    void M()
    {
        /// eight···
        M();
    }
}
```

Before, the input is unchanged. After:

```csharp
class C
{
    // one
    int _a; // two

    /* three
       four */
    int _b;

    /// <summary>
    /// Five
    /// <code>
    /// M();
    /// </code>
    /// </summary>
    int _c;

    /**
     * <summary>Six</summary>
     */
    int _d;

    /// <summary>Seven
    int _e;

    void M()
    {
        /// eight
        M();
    }
}
```

The same holds for a comment that ends the file.

### 2. A documentation line without text

```csharp
class C
{
    /// <summary></summary>
    int _a;

    /// <summary>
    /// One
    ///·
    /// Two
    /// </summary>
    int _b;
}
```

Before:

```csharp
class C
{
    /// <summary>
    ///·
    /// </summary>
    int _a;

    /// <summary>
    /// One
    ///·
    /// Two
    /// </summary>
    int _b;
}
```

After:

```csharp
class C
{
    /// <summary>
    ///
    /// </summary>
    int _a;

    /// <summary>
    /// One
    ///
    /// Two
    /// </summary>
    int _b;
}
```

The RH8305 fix on the summary of `_a` writes the same three lines, before with the space and after without it.

### 3. Line ends inside disabled text, and line breaks inside a block comment

A file whose other line breaks are `\n`:

```csharp
class C
{
    /* a␍
       b */
    int _a;
#if NEVER
    int   _b;···
    string _s = "c";␍
#endif
}
```

Before, the input is unchanged. After:

```csharp
class C
{
    /* a
       b */
    int _a;
#if NEVER
    int   _b;
    string _s = "c";
#endif
}
```

### 4. Disabled text that holds the opening of a verbatim or raw string

```csharp
class C
{
    // one···
#if NEVER
    string _s = @"a···
b␍
c";
    int _b;···
#endif
    int _c;
#if OTHER
    int _d;···
#endif
}
```

Before, the input is unchanged. After, only the comment changes:

```csharp
class C
{
    // one
#if NEVER
    string _s = @"a···
b␍
c";
    int _b;···
#endif
    int _c;
#if OTHER
    int _d;···
#endif
}
```

### 5. In code that a code fix formats

The RH5404 fix on

```csharp
// zero···
class C { int _a;
    // one···
    int _b;···
    int _c; // two···
#if NEVER
    int _d;···
#endif
} // three···
```

Before:

```csharp
// zero···
class C
{
    int _a;
    // one···
    int _b;
    int _c; // two···
#if NEVER
    int _d;···
#endif
} // three···
```

After:

```csharp
// zero···
class C
{
    int _a;
    // one
    int _b;
    int _c; // two
#if NEVER
    int _d;···
#endif
} // three
```

The same holds for every code fix that formats a construct through the formatter's node-level entry points, where a comment stands behind the construct's first token and the fix is offered, such as the fixes of RH3004, RH3208, RH5111, RH5205, RH5206, RH5301, RH5302, and RH7101 and those that lay out a construct around its parts, such as RH5101 and RH5303. A `/* */` comment there also gets the document's line ending. The RH5205 fix:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
            {
                // one···
                M(); // two···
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
        Action a = () =>
                   {
                       // one···
                       M(); // two···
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
        Action a = () =>
                   {
                       // one
                       M(); // two
                   };
    }
}
```

## Decisions

### Taken by the maintainer

1. Every kind of comment loses the whitespace at the end of its lines, wherever it stands: also `/** */` comments, documentation with a missing end tag, `///` comments that document nothing, and the lines of a `<code>` sample. The whitespace is invisible in every comment, so no kind has a reason to keep it.
2. A documentation line with nothing but whitespace behind `///` is written as a bare `///`, whether the author or the formatter wrote it. One space at the end of a line is as invisible as three.
3. In disabled text, the whitespace at the end of the lines goes and foreign line breaks are normalized; everything else stays.
4. When disabled text anywhere in the file holds `@"`, `@$"`, or `"""` — the list is complete — all disabled text of the file stays as written, and comments still lose the whitespace. A string on one line, such as `@"C:\temp"`, counts; an ordinary `"c"` does not. Normalizing such text would change the value of a string that another build compiles.
5. A code fix removes the whitespace from comments inside the construct it formats; disabled text, and comments above the construct, stay as written. The fix is still offered: removing only the whitespace at the end of a comment does not count as changing the line on which the comment stands with code. A fix already removes the whitespace from the other lines it formats, and a comment line that kept it would change again on the next format.

Two cases follow decision 5 by its reason:

- **A comment behind the construct, on its last line**, such as `// three` above, loses the whitespace. The fix already removes whitespace behind the construct's last token there (FMT-PIPE-010), and the line would change again on the next format.
- **A foreign line break inside a `/* */` comment in the construct** becomes the document's line ending. The fix already gives the other lines it formats that line ending (SHARED-FIX-008), and the comment would change again on the next format.

### Taken by the author

- **The requirement names the end of the line, not a list of comment kinds**, so the cleanup phase owns it for every comment, also for those whose text no phase lays out. The documentation-comment phase leaves none in the lines it lays out itself, because the RH8305 and RH8307 fixes take them without a cleanup phase.
- **The refusal for disabled text covers the whole file** and is stated once (FMT-PIPE-043). A string opened in one conditional group can end behind a later one, and finding its end means reading the text as a compiler would.
- **Line-ending detection does not count the line breaks that are newly normalized.** Counting them would change the line ending of files that are consistent apart from a comment or an excluded branch.
- **The using-directive fixes (RH7201 to RH7207) leave the comments of the using block as written.** They order the block and run no other phase (FMT-PIPE-030); whitespace at the end of a comment there is rare.
- **RH8301 keeps accepting a single space behind `///`.** Its requirement pointed to the formatter's shape for such a line, which now has no space, so it states the space itself.

## Alternatives considered

- **Keep the whitespace and the line breaks as the author's text** — rejected: the formatter would leave whitespace at line ends and mixed line endings in every file that holds them.
- **Remove the whitespace only from the comment kinds the documentation-comment phase lays out and from `//` and `/* */`** — rejected by the maintainer (decision 1).
- **Keep a single space the author wrote behind `///`** — rejected by the maintainer (decision 2).
- **Normalize only the line breaks of disabled text, or none of it** — rejected by the maintainer (decision 3).
- **Always normalize disabled text** — rejected by the maintainer (decision 4).
- **Refuse only the conditional group that holds the opening** — rejected: the string can end behind a later group.
- **Leave comments as written in a code fix** — rejected by the maintainer (decision 5).

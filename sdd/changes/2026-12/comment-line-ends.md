# The end of a line in a comment and in disabled text is not content

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, FMT-EOL-006, FMT-PIPE-043, RH5604-006 (added), FMT-CLEAN-001 (reference added), FMT-CLEAN-004, FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-010 (reference added), FMT-CLEAN-011, FMT-DOC-003, FMT-DOC-005, FMT-DOC-006, FMT-DOC-008, FMT-DOC-009, FMT-DOC-010, FMT-DOC-011, FMT-DOC-012, FMT-DOC-013, FMT-DOC-016, FMT-DOC-019 (wording), FMT-DOC-020, FMT-INDENT-007, FMT-INDENT-011, FMT-BREAK-026 (wording), FMT-BREAK-065 (wording), FMT-RAW-009, FMT-RAW-010 (wording), FMT-REGION-006, FMT-USING-006, FMT-USING-010 (wording), FMT-TAB-003, FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-010, FMT-PIPE-015, FMT-PIPE-019, FMT-PIPE-020, FMT-PIPE-030, FMT-PIPE-032, FMT-PIPE-035, FMT-PIPE-037, SHARED-AFTERBRACE-001, SHARED-BLANK-007 (wording), SHARED-DIAG-003 (wording), SHARED-DIAG-010 (wording), SHARED-DOC-017 (wording), SHARED-FIX-003, SHARED-FIX-008, SHARED-FIX-013, SHARED-FIX-017, RH3004-003, RH3004-011, RH5204-003 (wording), RH5404-003, RH5601-002 (wording), RH5604-001, RH5604-002, RH5604-005, RH8301-001 (wording), RH8301-002 (wording), RH8304-002 (wording), RH8305-002 (wording), RH8305-004, RH8307-001 (wording), RH8307-002 (wording), RH8307-004, RH8307-006 (wording), RH8402-002, RH8402-003, RH8402-005, RH8402-006 (wording) |
| Depends on | [Directive lines end without whitespace](directive-line-end-whitespace.md) |

## What

The whitespace at the end of a line, and the characters that break the line, are no longer part of what the formatter keeps in a comment or in disabled text:

- Every line of every comment — `//`, `/* */`, `///`, and `/** */`, wherever it stands, the lines of a `<code>` sample included — loses the whitespace at its end (FMT-CLEAN-012).
- A documentation line with nothing but whitespace behind `///` becomes a bare `///`, a single space included, and an empty `<summary>` gets a bare `///` line between its tags (FMT-DOC-006, FMT-DOC-008).
- A line break inside a `/* */` comment becomes the file's line ending (FMT-EOL-005), as one inside a documentation comment already does.
- When a whole document is formatted, disabled text loses the whitespace at the end of its lines and gets the file's line ending (FMT-CLEAN-013, FMT-EOL-006), unless disabled text anywhere in the file holds `@"`, `@$"`, or `"""`: then all disabled text of the file stays as written (FMT-PIPE-043).
- Every line break that formatting can change counts for the file's line ending, also one inside a `/* */` comment or disabled text (FMT-PIPE-007), for the formatter, every code fix, and RH5604 alike (RH5604-006).
- RH8402 ignores whitespace at the end of the header's lines, in the file and in the configuration, and its fix writes none (RH8402-002, RH8402-003, RH8402-005).
- A code fix removes the whitespace from the comments inside the construct it formats and is still offered; it leaves disabled text, and the comments above the construct, as written.

String literals do not change, and neither does anything else inside a comment or disabled text.

RH5602 and RH8301 do not change, and RH5604 goes on reporting no line that ends inside a `/* */` comment or disabled text. The formatter does more than they do.

## Why

The formatter removes whitespace at the end of code lines and directive lines and gives a file one line ending, but it kept both inside comments and disabled text, because the compiler reads them as part of the text. So a formatted file still held whitespace at its line ends and could hold mixed line endings. At the end of a line, a reader of the source sees neither.

In the XML documentation file the compiler generates, the space of a `///` line without text does have an effect: the compiler removes the space behind `///` only when every line of the comment has one. With a bare `///` in a comment, each of its other lines starts with that space in the generated file, the lines of a `<code>` sample included. The formatter caused this until now for `///` followed by several spaces, and now does so for a single one as well. The maintainer decided on the bare `///` and was told of this effect.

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

The RH8305 fix on the summary of `_a` writes the same three lines, before with the space and after without it. Whitespace behind the summary's end tag is outside the element the fix lays out (FMT-PIPE-032), so the fix leaves it, and formatting the file removes it.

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

### 6. The line ending of a file

Every line break that formatting can change counts for the file's line ending, also one inside a `/* */` comment or disabled text; until now, neither of the two counted. The more frequent kind wins, and a tie gives `\r\n`. Line breaks inside string literals, and those of disabled text kept as in 4, do not count.

Five `\r\n` inside the comment, four `\n` outside it:

```csharp
class C
{
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */
    int _a;
}
```

Before, the input is unchanged. After, every line break is `\r\n`:

```csharp
class C␍
{␍
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */␍
    int _a;␍
}
```

With one `\r\n` inside the comment, the file stays `\n`. Before, the input is unchanged. After, the comment's line break is `\n` too, as in 3:

```csharp
class C
{
    /* a␍
       b */
    int _a;
}
```

```csharp
class C
{
    /* a
       b */
    int _a;
}
```

Four `\r\n` inside a verbatim string and three `\n` outside it: unchanged, before and after.

```csharp
class C
{
    string _s = @"a␍
b␍
c␍
d␍
e";
}
```

A file whose only line break stands inside a `/* */` comment, formatted on Linux:

```csharp
/* a␍
   b */ enum E { A }
```

Before:

```csharp
/* a␍
   b */ enum E
{
    A
}
```

After, on every machine:

```csharp
/* a␍
   b */ enum E␍
{␍
    A␍
}
```

A code fix takes the same line ending. The RH5404 fix on a file with three `\r\n` inside the comment and three `\n` outside it:

```csharp
class C { int _a;
    /* a␍
       b␍
       c␍
       d */
    int _b;
}
```

Before, the fix writes `\n`:

```csharp
class C
{
    int _a;
    /* a␍
       b␍
       c␍
       d */
    int _b;
}
```

After, it writes `\r\n`:

```csharp
class C␍
{␍
    int _a;␍
    /* a␍
       b␍
       c␍
       d */␍
    int _b;␍
}
```

A fix that moves code without laying it out — the member and accessor moves, the brace fixes, and the fixes of RH3004 with a block body, RH7004, and RH7309 — is withheld when that code holds another line ending than the file's (SHARED-FIX-008). In such a file with more `\r\n` in comments than `\n` elsewhere, it is now withheld for code that ends in `\n`; where that code holds only the line ending the comments give the file, it is now offered.

### 7. RH5604 · Code must not contain mixed line endings

The rule counts the same way and still reports no line inside a `/* */` comment or disabled text.

```csharp
class C
{
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */
    int _a;
}
```

Before: not reported. After: the four lines `class C`, `{`, `       f */`, and `    int _a;` are reported, and the fix gives them `\r\n`:

```csharp
class C␍
{␍
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */␍
    int _a;␍
}
```

With one `\r\n` inside the comment instead of five, nothing is reported, before and after.

### 8. RH8402 · Files must start with configured copyright header

The formatter now removes a space at the end of a header's line. The configured header, whose second line is `//` and one space:

```json
{
  "copyright": {
    "copyrightText": "// Copyright (c) Example.\n// \n// Licensed under MIT."
  }
}
```

```csharp
// Copyright (c) Example.
//
// Licensed under MIT.
namespace N;
```

| Second line of the file | Before | After |
|---|---|---|
| `//` | reported; the fix writes `//·` | not reported |
| `//·` | not reported | not reported |
| `// x` | reported; the fix writes `//·` | reported; the fix writes `//` |

The rows are complete for that line, and the first and the third line of the header follow them. With a bare `//` in the configuration, `//·` in the file was reported until now and is not any more. The rule page says that white space at the end of a line of the configured header does not matter.

### 9. An invisible character beside a documentation tag

`‹FEFF›` stands for one `U+FEFF`. The formatter and the RH8307 fix on

```csharp
class C
{
    /// <remarks>‹FEFF›
    /// Only line.
    /// </remarks>
    int _a;
}
```

Before:

```csharp
class C
{
    /// <remarks>
    /// ‹FEFF›
    /// Only line.
    /// </remarks>
    int _a;
}
```

After:

```csharp
class C
{
    /// <remarks>
    /// Only line.
    /// </remarks>
    int _a;
}
```

The same holds for `U+001A`, and for every element the formatter lays out. With no text between the tags, the two tags stay on their two lines; before, the element became `<param name="x">‹FEFF›</param>` on one line.

Neither character counts as content of an element, wherever it stands: the element gets the layout it has with a space in the character's place. The character goes at the end of a line, and stays in front of text and in front of an end tag that does not move. In front of an end tag on a later line:

```csharp
class C
{
    /// <summary>Runs.
    /// ‹FEFF›</summary>
    /// <remarks>First line.
    /// Second line.
    /// ‹FEFF›</remarks>
    /// <example>
    /// ‹FEFF›</example>
    /// <param name="a">‹FEFF›
    ///
    /// ‹FEFF›</param>
    /// <param name="b">
    /// The value.
    /// ‹FEFF›</param>
    /// <returns>
    /// The result.‹FEFF›</returns>
    int M(int a, int b)
    {
        return a + b;
    }
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// ‹FEFF›
    /// </summary>
    /// <remarks>
    /// First line.
    /// Second line.
    /// ‹FEFF›
    /// </remarks>
    /// <example>
    /// ‹FEFF›
    /// </example>
    /// <param name="a">
    /// ‹FEFF›
    ///
    /// ‹FEFF›
    /// </param>
    /// <param name="b">
    /// The value.
    /// ‹FEFF›
    /// </param>
    /// <returns>
    /// The result.‹FEFF›
    /// </returns>
    int M(int a, int b)
    {
        return a + b;
    }
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <remarks>
    /// First line.
    /// Second line.
    /// </remarks>
    /// <example>
    /// ‹FEFF›</example>
    /// <param name="a">
    ///
    /// ‹FEFF›</param>
    /// <param name="b">
    /// The value.
    /// ‹FEFF›</param>
    /// <returns>
    /// The result.
    /// </returns>
    int M(int a, int b)
    {
        return a + b;
    }
}
```

Between two elements, of which one spans lines:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>‹FEFF›<para>Third line.</para>
    /// <para>One line.</para>‹FEFF›<para>Another line.</para>
    /// </remarks>
    int A;
}
```

Before, the input is unchanged. After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <para>Third line.</para>
    /// <para>One line.</para>‹FEFF›<para>Another line.</para>
    /// </remarks>
    int A;
}
```

The RH8307 fix gives the same layout. On

```csharp
class C
{
    /// <remarks>‹FEFF›
    /// ‹FEFF›</remarks>
    int _a;

    /// <remarks>‹FEFF›
    /// Only line.
    /// ‹FEFF›</remarks>
    int _b;
}
```

Before:

```csharp
class C
{
    /// <remarks>
    /// ‹FEFF›
    /// ‹FEFF›
    /// </remarks>
    int _a;

    /// <remarks>
    /// ‹FEFF›
    /// Only line.
    /// ‹FEFF›
    /// </remarks>
    int _b;
}
```

After:

```csharp
class C
{
    /// <remarks>
    /// ‹FEFF›</remarks>
    int _a;

    /// <remarks>
    /// Only line.
    /// ‹FEFF›</remarks>
    int _b;
}
```

The RH8305 fix, which lays out a summary on fewer than three lines, writes the `<summary>` above in the same way. RH8305 and RH8307 report the same elements as before.

## Decisions

### Taken by the maintainer

1. Every kind of comment loses the whitespace at the end of its lines, wherever it stands: also `/** */` comments, documentation with a missing end tag, `///` comments that document nothing, and the lines of a `<code>` sample. The whitespace is invisible in every comment, so no kind has a reason to keep it.
2. A documentation line with nothing but whitespace behind `///` is written as a bare `///`, whether the author or the formatter wrote it. One space at the end of a line is as invisible as three.
3. In disabled text, the whitespace at the end of the lines goes and foreign line breaks are normalized; everything else stays.
4. When disabled text anywhere in the file holds `@"`, `@$"`, or `"""` — the list is complete — all disabled text of the file stays as written, and comments still lose the whitespace. A string on one line, such as `@"C:\temp"`, counts; an ordinary `"c"` does not. Normalizing such text would change the value of a string that another build compiles.
5. A code fix removes the whitespace from comments inside the construct it formats; disabled text, and comments above the construct, stay as written. The fix is still offered: removing only the whitespace at the end of a comment does not count as changing the line on which the comment stands with code. A fix already removes the whitespace from the other lines it formats, and a comment line that kept it would change again on the next format.
6. Every line break that formatting can change counts for the file's line ending, wherever it stands: between tokens, at directives, in every kind of comment, `/* */` included, and in disabled text. The more frequent kind wins, and a tie gives `\r\n`. Line breaks that always stay as written do not count; the list is complete: those inside string literals, and those of disabled text that decision 4 keeps. A line inside a comment is a line of the file like any other.
7. RH5604 counts the same way. It still neither reports nor changes the line breaks inside `/* */` comments and disabled text.
8. RH8402 ignores whitespace at the end of the header's lines, in the file and in the configuration, and its fix writes none. Otherwise the formatter and the fix would undo each other.

One case follows decision 1 by its reason: **an invisible character in a documentation element**, a `U+FEFF` or a `U+001A`, is whitespace and no content of the element, wherever it stands, so the element is laid out as with a space in its place. Because the whitespace is invisible, no layout depends on it. The character itself goes at the end of a line, also where the layout puts it there, and stays in front of text and in front of an end tag that does not move. What RH8305 and RH8307 report does not change.

One case follows decision 6 by its reason: **a code fix** takes the line ending of the same count, because the file has one line ending, and SHARED-FIX-008, which does not change in this, lets a fix write the one the formatter detects. That also decides where a fix that moves code as written is withheld.

Two cases follow decision 5 by its reason:

- **A comment behind the construct, on its last line**, such as `// three` above, loses the whitespace. The fix already removes whitespace behind the construct's last token there (FMT-PIPE-010), and the line would change again on the next format.
- **A foreign line break inside a `/* */` comment in the construct** becomes the document's line ending. The fix already gives the other lines it formats that line ending (SHARED-FIX-008), and the comment would change again on the next format.

### Taken by the author

- **The requirement names the end of the line, not a list of comment kinds**, so the cleanup phase owns it for every comment, also for those whose text no phase lays out. The documentation-comment phase leaves none in the lines it lays out itself, because the RH8305 and RH8307 fixes take them without a cleanup phase.
- **The refusal for disabled text covers the whole file** and is stated once (FMT-PIPE-043). A string opened in one conditional group can end behind a later one, and finding its end means reading the text as a compiler would.
- **The line-ending count reads the whole document in the same way for every caller**, also for a code fix, which leaves disabled text as written. Two counts would give one file two line endings.
- **RH8402 removes the whitespace after the placeholders are filled in**, because a setting's value can end a line with it.
- **The using-directive fixes (RH7201 to RH7207) leave the comments of the using block as written.** They order the block and run no other phase (FMT-PIPE-030); whitespace at the end of a comment there is rare.
- **The formatter has one definition of an element's content** (FMT-DOC-009), with the whitespace of FMT-CLEAN-012. A second one, which counted `U+FEFF` and `U+001A` as text except behind a start tag, gave the element another layout for each further position of the character.
- **RH8301 keeps accepting a single space behind `///`.** Its requirement pointed to the formatter's shape for such a line, which now has no space, so it states the space itself.

## Alternatives considered

- **Keep the whitespace and the line breaks as the author's text** — rejected: the formatter would leave whitespace at line ends and mixed line endings in every file that holds them.
- **Remove the whitespace only from the comment kinds the documentation-comment phase lays out and from `//` and `/* */`** — rejected by the maintainer (decision 1).
- **Keep a single space the author wrote behind `///`** — rejected by the maintainer (decision 2).
- **Normalize only the line breaks of disabled text, or none of it** — rejected by the maintainer (decision 3).
- **Always normalize disabled text** — rejected by the maintainer (decision 4).
- **Refuse only the conditional group that holds the opening** — rejected: the string can end behind a later group.
- **Leave comments as written in a code fix** — rejected by the maintainer (decision 5).
- **Rewrite the line breaks inside `/* */` comments and disabled text without counting them** — rejected by the maintainer (decision 6). It also was not stable: a file whose only line breaks stand inside a comment would get the line ending of the machine in a second run.
- **Let RH5604 report the line breaks inside `/* */` comments and disabled text, or leave them out of its count** — rejected by the maintainer (decision 7).
- **Leave RH8402 as it is, so a project has to remove the whitespace from its configured header** — rejected by the maintainer (decision 8).

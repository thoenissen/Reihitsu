Role: skeptic
Commit: 2a35b95
Verdict: table checked

Table check alone: questions 13 and 14 on `01-spec-author.md`. "Before" comes from a run. "After" of 1A and 2B comes from a run too, with the header as the formatter lays it out as the configured text, which is what these options compare and write.

## Output questions

One further question, which stands only with 4A. The questions of the spec author stand, with the corrections under `Question tables`.

**5 · RH0001 · Configuration file must be valid — the text for a header that holds a documentation comment (only with 4A)**

| Row | `copyrightText` | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `"/// a"` or `"/** a */"` | not reported | text A | text B |
| 2 | `"abc"`, no comment at all | text B | text B | text B |

The rows are complete: the header holds a documentation comment, or it is rejected today already.

Text A:
```text
The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must not hold a documentation comment.
```

Text B, today's sentence:
```text
The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.
```

`reihitsu-format` writes the same sentence behind `Error: <path>: ` and exits with code 2.

Why A: today's sentence does not name the cause, because a reader sees `/// a` as a `//` comment and `/** a */` as a `/* */` comment. Question 1 gives the same reason for a new sentence with 1B.

When question 5 is asked, the last sentence before question 4's `text` block ("With a configuration error, RH0001 reports, as for every other header it rejects today") and that block are replaced by "Question 5 decides the text RH0001 reports."

## Question tables

The rows were compared with the code that decides them: `CopyrightHeaderTemplateResolver.IsCommentHeader`, `ResolveHeader`, and `GetHeaderStart`; `StartsWithHeader` of the RH8402 analyzer; `GetLeadingHeaderSpan`, `ScanLeadingTrivia`, and `EnsureHeaderIsSeparated` of its fix; the formatter's `TabReplacementPhase`, and its blank-line, indentation, documentation-comment, using-directive, and cleanup phases by their specs. Runs: 42 header texts in front of 19 file bodies and 22 headers with a documentation comment in front of 23 bodies through `scripts/format.sh --force` (a second run over the 42 changed nothing), 7 headers in front of 9 further bodies with using directives, and about 40 configurations through `scripts/apply-fix.sh RH8402 <dir> --config <file>`.

No row is to be dropped: formatter, RH8402, its fix, and RH0001 reach every one. A file that starts with `#!` needs no row: RH8402-008, unchanged, treats the text behind that line as the start of any other file, so each answer gives its output there.

### Question 1

The principle question is the right one. Rows 1 to 10 are confirmed. One row is missing, one cell is wrong, and two sentences need a correction.

**Missing row 12** — white space in front of a comment that spans lines; the other side of row 10, because only the comment's first line moves:

| Row | `copyrightText` | Header in a formatted file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|---|
| 12 | `"  /* a\n     b */"` — white space in front of a comment that spans lines | the first line moves to the left, the other lines stay | as row 1 | not reported; the fix writes it with the first line moved and the other lines as configured | configuration error |

Row 12, a file `namespace N;` without a header, after the fix. Before:
```csharp
  /* a
     b */
namespace N;
```
After A, which is also the formatted file:
```csharp
/* a
     b */
namespace N;
```

**Corrected row 11** — "after the fix, format and rule agree" leaves out that the header then stands in the file twice:

| Row | `copyrightText` | Header in a formatted file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|---|
| 11 | the header of row 7, and a file whose using directives the formatter has to sort | the formatter moves `/* c */` down with its directive | reported once after the format; the fix writes the whole header above what is left of the first one, so its comments stand in the file twice; after that, format and rule agree | as before | as before |

Row 11, after the formatter and then the fix, before and after A and B (to stand below the two blocks row 11 has; formatting it again changes nothing, and it is not reported):
```csharp
/* a */

/* c */
/* a */

using System;

/* c */
using System.Text;

class C;
```

With `"/* Copyright a */\n\n/* c */"`, the fix replaces `/* Copyright a */`, and only `/* c */` stands there twice. The header of row 4 behaves like row 11 in such a file with A.

**Corrected text of option B** — the draft's "hold more than one blank line in a row" also describes row 10 (`"/* a\n\n\n b */"`), which B accepts:
```text
The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must not start with white space or a line break, indent a comment, hold more than one blank line in a row outside a comment, or separate two comments with a tab.
```

**Corrected completeness sentence** — "Rows 1 to 6 are complete for a header without a documentation comment, in a file that holds more than the header": in a file that holds only the header, rows 1 to 5 and 12 are the same, and only row 6 differs (question 3). Proposed: "Rows 1 to 6 and 12 are complete for a header without a documentation comment; for line breaks at the end of the header in a file that holds nothing else, see question 3." White space other than spaces and tabs (a no-break space, a form feed) falls under rows 1, 3, and 9: removed in front of a comment that starts a line, kept between two comments on one line.

### Question 2

The principle question is the right one. The sentence "The other settings of question 1, rows 2 to 6, behave like row 1 or 2" is wrong for two of them, and both differ in column B.

**Missing rows 6 and 7:**

| Row | `copyrightText` and start of the file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 6 | `"// a\n\n\n"`, file starts with `// a` and two blank lines | not reported | not reported | not reported: the file starts with the header as the formatter lays it out, `// a` and one blank line, and whatever follows a header that ends with a line break is accepted |
| 7 | `"/* a */\t/* c */"`, file starts with the same text, tab included | not reported | not reported | reported; no fix offered, because the file holds a tab; once it is formatted, it is not reported |

Row 7 holds for every setting with a tab outside a comment's text, `"\t// a"` included.

**Corrected completeness sentence:** "The rows are complete: the file holds the configured form, the formatter's form, or neither; the fix inserts or replaces depending on the word "copyright"; and rows 6 and 7 are the two settings of question 1 that differ with B. The settings of question 1, rows 2, 3, 4, and 12, behave like row 1 or 2."

### Question 3

The principle question is the right one. Rows 1 to 6 are confirmed. One row is missing, the boundary between row 3 and a file that is accepted today: some of the header's line breaks are there, but not all.

**Missing row 7:**

| Row | `copyrightText` and content of the file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 7 | `"// a\n\n"`, file not formatted yet, holds `// a` and one line break, and nothing behind it | reported; the fix writes the header twice | not reported | as before |

Row 7, the fix today:
```csharp
// a

// a
```

The column heading "content of the formatted file" becomes "content of the file, formatted in rows 1 to 5", because rows 6 and 7 are files before the format. The completeness sentence becomes: "the header ends with no, one, or several line breaks; the file holds none, some, or all of them; and behind it stands nothing or something else." A file that holds all of them is not reported today.

Row 4 is the same with code on the next line; "a directive or a note" reads better as "any other text".

### Question 4

The principle question is the right one, but the boundary in it and in the table's fourth column is too narrow. The formatter lays the comment out also when blank lines, other comments, attributes, `#region`, `#pragma`, or an excluded `#if` block stand between it and the type, not only "directly" in front of a type. In front of a top-level statement, a local function, an assembly attribute, an `extern alias`, a `#nullable` line, or nothing at all, it behaves as in front of a namespace.

- **Corrected first sentence of the principle:** "a `///` or `/** */` comment of the header becomes the documentation of a type that is the first code of the file, also when other comments, attributes, or directives stand between them, and the formatter then lays it out as documentation."
- **Corrected heading of column 3:** "First code is a namespace, a using directive, or anything else but a type, before (`main`)".
- **Corrected heading of column 4:** "First code is a type, before (`main`)".

Rows 1 to 9 are confirmed; the fix writes the header twice also when the documentation comment holds the word "copyright".

**Missing rows 10 and 11** — the white space and blank lines of question 1 around a documentation comment. The draft leaves them out: question 1 excludes such headers, and "B: as before" contradicts answer 1A for them:

| Row | `copyrightText` | First code is a namespace, a using directive, or anything else but a type, before (`main`) | First code is a type, before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|---|
| 10 | `"  /// a"` — white space in front of a documentation comment | becomes `/// a`; reported, and the fix writes the header twice | the same | configuration error | as question 1, row 1: with 1A not reported, and the fix writes `/// a`; with 1B configuration error |
| 11 | `"/// a\n\n\n"` — several blank lines behind a documentation comment | one blank line stays; reported, and the fix writes the header twice | no blank line stays; reported, and the fix writes the header twice | configuration error | with 1A not reported in front of a namespace, and in front of a type as before; with 1B configuration error |

Row 10, a formatted file in front of a namespace, and what the fix makes of it today:
```csharp
/// a
namespace N;
```
```csharp
  /// a
/// a
namespace N;
```

Row 11, a formatted file in front of a namespace, and in front of a type:
```csharp
/// a

namespace N;
```
```csharp
/// a
class C;
```

Option B's sentence then reads: "Yes, as today: the white space and blank lines around the comment follow question 1, and where the formatter lays the comment out as documentation, the file is reported after every format."

## Internal choices

Question 14 for each entry of the spec author:

- **Row 1.11 is listed as unchanged** — `yes`: with a formatter that reads the configured header, `/* c */` would stay above `using System;` instead of moving with `using System.Text;`. It is no further output question: FMT-USING-009, unchanged, demands today's output ("only the comments after that blank line MUST move with the directive"), and RH8402-003 and RH8402-005, in the parts no question touches, the report and the fix. The row stays in the table, corrected as above, because it bounds option 1A.
- **The spec states the layout by its cause, not as the issue's list** — `yes`: with the issue's list, `"/* a */\t/* c */"` would stay reported after every format; stated by the cause, it is not. Row 5 of question 1 already asks it, so nothing moves. Recommendation: the cause.
- **One change doc for all answers** — `no`: only the place of the record differs.

Role: spec author
Commit: 9cfbf6b0dd9aaaa54b9bbcfb368cf3971794328c
Verdict: shape question

No spec, change doc, or rule page is written yet; the answers below decide the shape of RH8402-002, RH8402-003, RH8402-005, and RH0001-006. Every "Before" below comes from a run, and every "After" from deriving the option; no option is built.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Fixtures lie outside the repository. None is a requirement's example yet.

- Formatter: 72 header texts RH0001 accepts, each in front of 18 file bodies (namespace, type, using, attribute, top-level statement, `#region`, `#pragma`, `#nullable`, `#define`, `#if`, documented type, note, blank lines, empty file, `#!` line), and 24 further texts in front of 10 bodies (unsorted usings, extern alias, several blank lines, and more), through `scripts/format.sh --force`, twice; the second run changed nothing. Every row below is one of these or a fixture of the next point.
- RH8402 and its fix: `scripts/apply-fix.sh RH8402 <dir> --config <file>` and the same with `--diagnostics-only`, for the headers of every table, on a file without the header, with the header as the formatter lays it out, and with the header as configured. LF and CRLF agree.
- RH0001 reports none of rows 1.1 to 1.5 (`--diagnostics-only RH0001`). For the other headers, RH8402 reports files, which it does only when RH0001 accepts the configuration.
- `scripts/compile-fixture.sh` on the result files shown below: all compile.
- `scripts/format.sh` skips a file that starts with `#!` ("Skipped … with syntax errors"), so the disagreement does not arise there through the CLI.

## Output questions

Requirements touched: question 1 RH8402-002, RH8402-005, RH0001-006; question 2 RH8402-003; question 3 RH8402-003, which states today's report explicitly; question 4 RH0001-006, which states "Documentation comments are comments here". Question 2 falls away with answer 1B. Questions 3 and 4 stand with either answer.

**1 · RH8402 · Files must start with configured copyright header — a configured header the formatter lays out differently**

Principle: the white space and blank lines around the comments of a configured header are not what the formatter leaves in a file. Does RH8402 follow the formatter, or is such a header an invalid configuration?

- **A (recommended)** — RH8402 accepts and writes the header as the formatter lays it out. Every configuration stays valid.
- **B** — RH0001 reports the configuration, RH8402 then reports no file, and `reihitsu-format` stops with exit code 2 before it formats anything.

"Before" is the same for rows 1 to 6: RH0001 accepts the setting, the formatted file is reported after every format, and the fix writes the configured text above the header that is already there. When the header contains the word "copyright", the fix replaces it instead, and the next format undoes that.

| Row | `copyrightText` | Header in a formatted file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|---|
| 1 | `"  // a"` — white space in front of the first comment | `// a` | reported; the fix writes the header twice | not reported; the fix writes `// a` into a file without a header | configuration error |
| 2 | `"\n// a"` — line breaks in front of the first comment | `// a` | as row 1 | as row 1 | configuration error |
| 3 | `"/* a */\n  // b\n/* c */"` — an indented line | no indentation | as row 1 | not reported; the fix writes it without indentation | configuration error |
| 4 | `"/* a */\n\n\n/* c */"` — several blank lines between two comments | one blank line | as row 1 | not reported; the fix writes one blank line | configuration error |
| 5 | `"/* a */\t/* c */"` — a tab between two comments on one line | four spaces | as row 1 | not reported; the fix writes four spaces | configuration error |
| 6 | `"// a\n\n\n"` — several blank lines at the end | one blank line | as row 1 | not reported; the fix writes one blank line | configuration error |
| 7 | `"/* a */\n\n/* c */"` — one blank line between two comments | as configured | not reported | as before | as before |
| 8 | `"// a\n\n"` — one blank line at the end | as configured | not reported; a file without that blank line is reported | as before | as before |
| 9 | `"/* a */  /* c */"` — several spaces between two comments on one line | as configured | not reported | as before | as before |
| 10 | `"/* a\n    b */"` — white space or blank lines inside a comment | as configured | not reported | as before | as before |
| 11 | the header of row 7, and a file whose using directives the formatter has to sort | the formatter moves `/* c */` down with its directive | reported once; after the fix, format and rule agree | as before | as before |

Rows 1 to 6 are complete for a header without a documentation comment, in a file that holds more than the header: white space can stand in front of the first comment, at the start of a line, between two comments on one line, or as blank lines, and the formatter changes it there as shown. White space at the end of a line is already ignored. In a header of `//` lines only, rows 3 to 5 cannot occur, because RH0001 rejects such a header already, `"// a\n  // c"` for example. Questions 3 and 4 hold the two remaining cases. Row 11 shows that a header with a blank line above its last comment can still be taken apart when the formatter sorts the using directives directly below it; neither option changes that.

Row 1, the formatted file:
```csharp
// a
namespace N;
```

Row 1, what the fix makes of it today:
```csharp
  // a
// a
namespace N;
```

Row 1, after A: the formatted file is not reported.

Row 3, a file `namespace N;` without a header, after the fix. Before:
```csharp
/* a */
  // b
/* c */
namespace N;
```
After A:
```csharp
/* a */
// b
/* c */
namespace N;
```

Row 4, the same. Before:
```csharp
/* a */


/* c */
namespace N;
```
After A:
```csharp
/* a */

/* c */
namespace N;
```

Row 6, the same. Before:
```csharp
// a


namespace N;
```
After A:
```csharp
// a

namespace N;
```

Row 11, input:
```csharp
/* a */

/* c */
using System.Text;
using System;

class C;
```

Row 11, after the formatter, before and after A and B:
```csharp
/* a */

using System;

/* c */
using System.Text;

class C;
```

Rows 1 to 6, after B, RH0001 on the `copyright` section:
```text
The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must not start with white space or a line break, indent a comment, hold more than one blank line in a row, or separate two comments with a tab.
```
`reihitsu-format` writes the same sentence behind `Error: <path>: ` and exits with code 2. Today's sentence, "must be a comment header that uses either '//' line comments or '/* */' block comments", would not name the cause, so B needs this new one; its wording is part of option B.

Why A: the header says the same with and without that white space, and B stops the formatter and the rule in projects whose setting works today, for example over an extra blank line.

**2 · RH8402 · Files must start with configured copyright header — a file that holds the header as configured and is not formatted yet (only with 1A)**

Principle: is a file that holds the header exactly as it is configured still accepted?

- **A (recommended)** — Yes: a file is accepted with the header as configured and with the header as the formatter lays it out.
- **B** — No: only the header as the formatter lays it out is accepted.

| Row | `copyrightText` and start of the file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `"  // a"`, file starts with `  // a` | not reported | not reported | reported; the fix writes `// a` above `  // a` |
| 2 | `"  // Copyright a"`, file starts with `  // Copyright a` | not reported | not reported | reported; the fix replaces it with `// Copyright a` |
| 3 | `"  // a"`, file starts with `// a` | reported | not reported | not reported |
| 4 | `"// a"`, file starts with `  // a` | reported; the fix writes `// a` above it | as before | as before |
| 5 | `"  // a"`, file starts with `    // a`, which is neither form | reported; the fix writes `  // a` above it | reported; the fix writes `// a` above it | as A |

The rows are complete: the file holds the configured form, the formatter's form, or neither, and the fix inserts or replaces depending on the word "copyright". The other settings of question 1, rows 2 to 6, behave like row 1 or 2.

Row 1, after B and its fix:
```csharp
// a
  // a
namespace N;
```

Why A: no file that is accepted today becomes a warning, and the fix does not write the header a second time above it.

**3 · RH8402 · Files must start with configured copyright header — a header that ends with a line break, in a file with nothing behind it**

Principle: the formatter removes line breaks at the end of a file. Does the end of the file stand in for the line breaks at the end of the configured header?

- **A (recommended)** — Yes: the file is accepted.
- **B** — No: as today, the file is reported after every format.

| Row | `copyrightText` and content of the formatted file | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `"// Copyright a\n"`, file holds `// Copyright a` and no line break | reported; the fix adds the line break, the next format removes it | not reported | as before |
| 2 | `"// a\n"`, file holds `// a` and no line break | reported; the fix writes the header twice | not reported | as before |
| 3 | `"// a\n\n"`, file holds `// a` and no line break | as row 2 | not reported | as before |
| 4 | `"// a\n\n"`, file holds `// a` and a directive or a note on the next line, so the blank line is missing in front of other text | reported | as before | as before |
| 5 | `"// a"`, file holds `// a` and no line break | not reported | as before | as before |
| 6 | `"// a\n"`, empty file | reported; the fix writes `// a` and a line break | as before; once formatted, the file is that of row 2 | as before |

The rows are complete: the header ends with no, one, or several line breaks, and behind it stands nothing or something else.

Row 2, the fix today:
```csharp
// a
// a
```

Row 2, after A: the file `// a` is not reported.

Why A: the line break separates the header from the text behind it, and here there is none; otherwise such a file can never be both formatted and accepted.

**4 · RH0001 · Configuration file must be valid — a configured header that holds a documentation comment**

Principle: a `///` or `/** */` comment of the header becomes the documentation of a type directly behind it, and the formatter then lays it out as documentation. What it writes depends on the file, so no one form of the header fits every file. Is a documentation comment allowed in the header?

- **A (recommended)** — No: RH0001 reports the configuration, RH8402 then reports no file, and `reihitsu-format` stops with exit code 2.
- **B** — Yes, as today: where the formatter changes the comment, the file is reported after every format.

| Row | `copyrightText` | In front of a namespace or a using directive, before | Directly in front of a type, before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|---|
| 1 | `"/// <summary>a</summary>"` | stays; not reported | put on three lines; reported, and the fix writes the header twice | configuration error | as before |
| 2 | `"///a"` | stays; not reported | becomes `/// a`; reported, and the fix writes the header twice | configuration error | as before |
| 3 | `"/// a\n\n"` | stays; not reported | the blank line is removed; reported, and the fix writes the header twice | configuration error | as before |
| 4 | `"/* a */ /** c */"` | stays; not reported | `/** c */` moves to a line of its own; reported, and the fix writes the header twice | configuration error | as before |
| 5 | `"/* a */\n///b\n/* c */"` — not the last comment | stays; not reported | the middle line becomes `/// b`; reported, and the fix writes the header twice | configuration error | as before |
| 6 | `"/// <copyright>a</copyright>"` — text the formatter keeps | stays; not reported | stays; not reported | configuration error | as before |
| 7 | `"/** a */"` — text the formatter keeps | stays; not reported | stays; not reported | configuration error | as before |
| 8 | `"//// a"`, `"/*** a */"`, `"/**/"` — not documentation comments for C# | stays; not reported | stays; not reported | as before | as before |
| 9 | `"// a"`, `"/* a */"` | stays; not reported | stays; not reported | as before | as before |

The rows show every kind of change found — the comment's text, the blank lines behind it, its line — and the settings that work today and A would reject (rows 6 and 7). A rejects every header that holds a documentation comment, wherever it stands in the header. The list of texts the formatter changes is not complete; it is every text the documentation layout changes. With a configuration error, RH0001 reports, as for every other header it rejects today:
```text
The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.
```

Row 1, a formatted file:
```csharp
/// <summary>
/// a
/// </summary>
class C;
```

Row 1, what the fix makes of it today:
```csharp
/// <summary>a</summary>
/// <summary>
/// a
/// </summary>
class C;
```

Why A: a copyright header should not become the documentation of a type, and only then do the formatter and RH8402 agree for every accepted setting. It costs projects with a header such as rows 6 and 7 a change to `//` or `/* */`.

Where the rows come from: the comment-header check of `CopyrightHeaderTemplateResolver` gives the accepted texts; the formatter's tab replacement, blank-line, indentation, documentation-comment, using-directive, and cleanup phases give the changes, read from their specs (FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-014, FMT-INDENT-006, FMT-INDENT-007, FMT-CLEAN-002, FMT-CLEAN-005, FMT-USING-009) and confirmed by the runs above.

## Internal choices

- Row 1.11 is listed as unchanged, because FMT-USING-009 states that output with an example of its own. Alternative: a question of its own; the formatter would have to read the configured header for any other output.
- Under 1A, the spec would state the layout by its cause — the white space in front of a comment that starts a line, blank lines, and tabs between comments, as the named formatter requirements lay them out — and not as a list of settings. Alternative: the issue's list, which misses rows 1.5 and the cases of questions 3 and 4.
- One change doc for all answers, since they share the cause. Alternative: one per rule.

## Follow-up candidates

_None._ The issue's statement that a text ending with several blank lines is affected is confirmed (row 1.6).

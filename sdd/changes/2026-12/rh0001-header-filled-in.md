# RH0001 checks the copyright header after its placeholders are filled in

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-006, RH8402-002 (references added), RH8402-009 (new), RH8402-010 (new) |

## What

- **RH0001-006**: the comment header is the filled-in header, not the text of `copyrightText` as written. It keeps today's two forms — every line starts with `//`, or the header starts with `/*` and ends with `*/` — and C# must read it as comments, white space, and line breaks throughout. A header with a directive or code in it is an error, also where the files compile with it.
- **RH8402-010** says that a placeholder inside a setting's value is filled in too, whatever the order of the settings, that a placeholder inside its own value stays as written, and that only a placeholder that is written out is filled in, not text that looks like one once another is filled in.
- **RH0001-006** also states which placeholders in `copyrightText` need a setting. RH8402-010 lets every text without a brace be a name, but RH0001 demands a setting only for a name of ASCII letters, ASCII digits, and `_` that does not start with a digit. This writes down today's output and changes none.
- **RH8402-009** says that no fix is offered for a file whose own name makes the header no comment header. RH0001 cannot see that, because it checks the configuration without a file. Where the fix result would not compile, SHARED-FIX-003 already demands this; the few results that would compile are new.

## Why

RH8402 writes the filled-in header at the start of every file. RH0001 judged the text before the values were filled in, and a `/* */` header only by its start and end. It therefore accepted headers that the RH8402 fix wrote as code or directives. Many of these results did not compile; the others put a directive or code into every file that no copyright header should hold. It also reported headers that were valid comments once filled in.

The settings were filled in one after the other, in the order in which they stand in the file. A placeholder inside a value was therefore filled in only when its own setting stood behind the one whose value holds it, text that came to look like a placeholder was filled in on the same condition, and moving a setting changed the header of every file. With RH0001 checking the filled-in header, it would also have changed whether the configuration is an error.

## Visible output changes

`C.cs` is

```csharp
namespace N;
```

An **error** in the tables is this output:

- RH0001 reports `The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.` on the `copyright` section;
- RH8402 reports no file (RH8402-001);
- `reihitsu-format` formats no file, writes `Error: <path>: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.` to standard error, and exits with code 2 (CLI-027).

**Accepted** means that RH0001 reports nothing, RH8402 reports a file without the header and its fix writes the header shown, and `reihitsu-format` runs.

### 1. A header that is not a comment throughout

The filled-in header holds something that C# reads as neither a comment, white space, nor a line break.

**The fix result does not compile today:**

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "// {company}", "company": "A\nB" }` | accepted; the fix writes the lines `// A` and `B` | error |
| `{ "copyrightText": "/* a */ b /* c */" }` | accepted; the fix writes `/* a */ b /* c */` | error |
| `{ "copyrightText": "/* {company} */", "company": "A */ B /* C" }` | accepted; the fix writes `/* A */ B /* C */` | error |
| `{ "copyrightText": "/* a */\n#region x */" }` | accepted; the fix writes the lines `/* a */` and `#region x */` | error |
| `{ "copyrightText": "/*/" }` | accepted; the fix writes `/*/`, a comment that is never closed | error |

For the first row, the fix gave

```csharp
// A
B
namespace N;
```

**The fix result compiles today, so the configuration works and is lost:**

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "/* a */\n#nullable enable\n/* c */" }` | accepted; the fix writes the three lines | error |
| `{ "copyrightText": "/* a */\n#pragma warning disable CS1591\n/* c */" }` | accepted; the fix writes the three lines | error |
| `{ "copyrightText": "/* a */\n#region x\n#endregion\n/* c */" }` | accepted; the fix writes the four lines | error |
| `{ "copyrightText": "/* a */\n#if X\nb\n#endif\n/* c */" }` | accepted; the fix writes the five lines | error |
| `{ "copyrightText": "/* a */ using System; /* c */" }` | accepted; the fix writes `/* a */ using System; /* c */` | error |
| `{ "copyrightText": "/* {company} */", "company": "A */\n#nullable enable\n/* B" }` | accepted; the fix writes the lines `/* A */`, `#nullable enable`, and `/* B */` | error |
| `{ "copyrightText": "// {company}", "company": "A\n#nullable enable" }` | accepted; the fix writes the lines `// A` and `#nullable enable` | error |

For the first row, the fix gave

```csharp
/* a */
#nullable enable
/* c */
namespace N;
```

`reihitsu-format --check` on a project with that configuration and only formatted files wrote `0 of 1 file(s) need formatting.` and exited with code 0; now it writes the `Error:` line and exits with code 2. A directive the files need stands below the header.

### 2. A header that is a comment only once it is filled in

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "{header}", "header": "// A" }` | error | accepted, `// A` |
| `{ "copyrightText": "/* {company}", "company": "A */" }` | error | accepted, `/* A */` |

For the first row, the fix now gives

```csharp
// A
namespace N;
```

### 3. A `//` header of comments with a line that does not start with `//`

The filled-in header holds only comments, but a value gives it a line that does not start with `//`, whatever that line holds instead.

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "// {company}\n// c", "company": "A\n" }` | accepted; the fix writes `// A`, an empty line, and `// c` | error |
| `{ "copyrightText": "// {company}", "company": "A\n/* B */" }` | accepted; the fix writes the lines `// A` and `/* B */` | error |
| `{ "copyrightText": "// {company}", "company": "A\n  // B" }` | accepted; the fix writes the lines `// A` and `  // B` | error |

These fix results compiled. The same headers written directly, `"// A\n\n// c"`, `"// A\n/* B */"`, and `"// A\n  // B"`, are errors before and after.

### 4. A file whose name breaks the header

`copyrightText` is `"// {fileName}"`, and the file's name is `A`, the character U+2028, and `B.cs`.

```csharp
namespace N;
```

Before: reported, and the fix gives code that does not compile:

```csharp
// A
B.cs
namespace N;
```

After: reported, and no fix is offered. With `"/* {fileName} */"`, the fix is offered before and after.

The fix is withheld whenever the header filled in for the file is no comment header as RH0001-006 states it, so also for the rare name whose result compiles: with `"// {fileName}"` and a file named `A`, U+2028, and `#pragma x.cs`, the fix wrote the lines `// A` and `#pragma x.cs`; now none is offered.

### 5. A placeholder inside a setting's value

"Before" is the header RH8402 compares and its fix writes on `main`, where all of these configurations but the last are accepted.

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "// {a}", "a": "{b}", "b": "X" }` | `// X` | `// X` |
| `{ "copyrightText": "// {a}", "b": "X", "a": "{b}" }` | `// {b}` | `// X` |
| `{ "copyrightText": "// {a}", "b": "X\nY", "a": "{b}" }` | `// {b}` | error |
| `{ "copyrightText": "/* {a} */", "b": "X */ Y /* Z", "a": "{b}" }` | `/* {b} */` | error |
| `{ "copyrightText": "// {a}", "a": "{fileName}" }` | `// C.cs` | `// C.cs` |
| `{ "copyrightText": "// {a}", "b": "{fileName}", "a": "{b}" }` | `// {b}` | `// C.cs` |
| `{ "copyrightText": "// {a}", "a": "{c}" }` | `// {c}` | `// {c}` |
| `{ "copyrightText": "// {a}", "a": "{a}" }` | `// {a}` | `// {a}` |
| `{ "copyrightText": "// {a}", "b": "X", "a": "{a} {b}" }` | `// {a} {b}` | `// {a} X` |
| `{ "copyrightText": "// {a}", "a": "{b}", "b": "{a}" }` | `// {a}` | `// {a}` |
| `{ "copyrightText": "// {a}", "b": "{a}", "a": "{b}" }` | `// {b}` | `// {a}` |
| `{ "copyrightText": "// {a} {b}", "a": "1{b}", "b": "2{a}" }` | `// 12{a} 2{a}` | `// 12{a} 21{b}` |
| `{ "copyrightText": "// {a} {b}", "b": "2{a}", "a": "1{b}" }` | `// 1{b} 21{b}` | `// 12{a} 21{b}` |
| `{ "copyrightText": "{a}", "b": "// X", "a": "{b}" }` | error | `// X` |

For the second row, the fix gave

```csharp
// {b}
namespace N;
```

and now gives

```csharp
// X
namespace N;
```

A file that holds the old header is reported from then on, as after every change of the configured header.

### 6. Text that looks like a placeholder only once another one is filled in

"Before" is again the header on `main`, where all of these configurations are accepted.

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "// {{a}}", "a": "b", "b": "X" }` | `// X` | `// {b}` |
| `{ "copyrightText": "// {{a}}", "b": "X", "a": "b" }` | `// {b}` | `// {b}` |
| `{ "copyrightText": "// {{a}}", "a": "b", "b": "X\nY" }` | the lines `// X` and `Y` | `// {b}` |
| `{ "copyrightText": "// {{a}}", "b": "X\nY", "a": "b" }` | `// {b}` | `// {b}` |
| `{ "copyrightText": "// {{a}}", "a": "fileName" }` | `// C.cs` | `// {fileName}` |
| `{ "copyrightText": "// {{a}}", "a": "b" }` | `// {b}` | `// {b}` |
| `{ "copyrightText": "// {a{b}}", "b": "1", "a1": "X" }` | `// X` | `// {a1}` |
| `{ "copyrightText": "// {a}", "a": "{{b}}", "b": "c", "c": "X" }` | `// X` | `// {c}` |

For the first row, the fix gave

```csharp
// X
namespace N;
```

and now gives

```csharp
// {b}
namespace N;
```

### 7. A setting whose name holds a brace

| `copyright` section | Before | After |
|---|---|---|
| `{ "copyrightText": "// {{a}}", "a": "Y", "{a}": "X" }` | `// {Y}` | `// {Y}` |
| `{ "copyrightText": "// {{a}}", "{a}": "X", "a": "Y" }` | `// X` | `// {Y}` |
| `{ "copyrightText": "// {{my key}}", "{my key}": "X" }` | `// X` | `// {{my key}}` |
| `{ "copyrightText": "// {my key}", "my key": "X" }` | `// X` | `// X` |

## Decisions

### The filled-in header must be comments throughout (maintainer, answer 1A)

A configuration error names the cause, while the user otherwise gets code that does not compile (change 1, first table).

### A directive or code is an error also where it works today (maintainer, answer on the second table of change 1)

A `/* */` header with a directive or code between its comments was accepted, and the files compiled with it. The maintainer was shown `#nullable enable`, `#pragma warning disable`, a complete `#region`, and `using System;` between two comments and decided that they are errors too: the header holds only comments, white space, and line breaks. The `#if` row and the `/* */` row with a value follow from the same rule. The `//` row follows from it as well, and from answer 3A below: its second line does not start with `//`.

### Only the filled-in header counts (maintainer, answer 2A)

A `copyrightText` that becomes a comment through its values is accepted (change 2): the header written to the files is a valid comment, so there is nothing to report.

### The two forms stay and apply to the filled-in header (maintainer, answer 3A)

The same header gets the same answer whether it is written directly or comes from a value. This rejects a few configurations that worked (change 3), whether the line is empty, indented, or another kind of comment.

### A file name that breaks the header withholds the fix

The fix is withheld for a rare input class, so the maintainer was not asked (change 4). SHARED-FIX-003 demands it where the result does not compile. The remaining names are withheld by the same check, because a second, finer check is not worth its cost for them. The file stays reported, because it does not start with the header.

### `{fileName}` is left as written in the check of the configuration

The configuration is checked once, without a file. The text `{fileName}` holds nothing that starts or ends a comment, so it stands for every ordinary file name.

### A placeholder that has a setting is always filled in (maintainer)

This holds inside a value too, whatever the order of the settings (change 5). The maintainer was shown the first three rows of its table and those with `{fileName}` in the value of `a` and with `{c}`, and decided as well that a placeholder inside its own value stays as written, so `"a": "{a}"` gives `// {a}`. The other rows follow from this rule. A placeholder that reaches itself through other values is inside its own value there: with `"a": "{b}"` and `"b": "{a}"`, the `{a}` in the value of `b` stands inside the value of `a`, so `// {a}` stays `// {a}` in either order.

### Only a placeholder that is written out is filled in (maintainer)

`// {{a}}` holds the placeholder `{a}` between two more braces. With `"a": "b"` it becomes `// {b}`, and `{b}` is written nowhere, so it stays, also when a setting `b` exists (change 6). Braces around a value stay braces, whatever the value is. The maintainer was shown the rows of the table that have `// {{a}}` as `copyrightText`, except the third. That one and the last two rows follow from this rule.

### The name of a placeholder holds no brace

In `// {{a}}`, both `{a}` and a setting named `{a}` could claim the braces, so without this rule the order of the settings would still decide (change 7). It reads `{{a}}` as the decision above does. A setting whose name holds a brace is no longer filled in, also where no other setting competes with it. The maintainer was not shown this case and asked that further questions be decided as recommended.

### The characters of its name decide whether a placeholder needs a setting

RH0001 reported a placeholder without a setting only when its name starts with an ASCII letter or `_` and holds only ASCII letters, ASCII digits, and `_`, while its requirement demanded a setting for every placeholder. The output stays, and the requirement now states it. Without any other setting, before and after:

| `copyrightText` | RH0001 |
|---|---|
| `"// {my_key}"` | `The placeholder 'my_key' used in 'copyright.copyrightText' has no matching setting in 'copyright'.` |
| `"// {my key}"`, `"// {company-name}"`, `"// {2026}"` | nothing; the header holds the text as written |

Braces around other text can be meant as text of the header. With a setting of that name, such a placeholder is filled in like every other one. The maintainer was not shown this case and asked that further questions be decided as recommended.

## Alternatives considered

- **Demand a setting for every placeholder in `copyrightText`, whatever its name** — not chosen: a header with braces around ordinary text works today and would become an error, which stops RH8402 and `reihitsu-format`.
- **Keep filling in the settings in the order in which they stand** — rejected by the maintainer: moving a setting would change the header, and whether the configuration is an error.
- **Fill in a placeholder that forms only once another is filled in, whatever the order** — rejected by the maintainer: braces around a value would vanish or stay depending on whether the value happens to be the name of a setting.
- **Fill in a setting whose name holds a brace, and prefer the longer or the shorter name where two overlap** — not chosen: it needs a rule of precedence for names hardly anyone gives a setting.
- **Leave RH0001 as it is and only withhold the RH8402 fix** — rejected: RH8402 would report every file without offering a fix, and nothing would name the cause.
- **Accept a directive or code in a header when the result compiles** — rejected by the maintainer: a copyright header holds only comments.
- **Require the form before and after the placeholders are filled in** — rejected with answer 2A.
- **Accept every header that holds only comments** — rejected with answer 3A: the formatter changes some of these headers, such as one with an indented `//` line, so RH8402 would report the file again after each format.
- **Check only that the values hold no line break and no `*/`** — rejected: it reports valid headers, such as a value that holds `// A` and `// B` on two lines, and misses code written in `copyrightText` itself.

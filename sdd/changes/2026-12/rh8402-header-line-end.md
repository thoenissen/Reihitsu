# RH8402 requires a line break or the end of the file behind the header

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-006 (clarified, example added), RH8402-002 (clarified, example added), RH8402-003, RH8402-005 (clarified, example added), RH8402-006 (clarified), SHARED-FIX-003 (clarified) |

## What

- **RH8402-003**: a file is reported when its text continues behind the configured header on the header's last line. Before, the header was compared as a prefix, and the requirement did not cover such a file. White space there stays without effect, and a configured header that ends with a line break brings the required line break itself.
- **RH8402-006** now also states what the fix already does for a run of leading comments in which only some contain the word `copyright`: it replaces the whole run. This is a clarification; the output does not change. It also states the line break the fix already writes between the header and a documentation comment on the line of the run's last comment. **SHARED-FIX-003**, which keeps a fix from dropping a comment, names this run as an exception.
- **RH8402-005** and **RH8402-006** now say that a line break is any line terminator RH8402-003 names. The fix is brought in line with that: it knew only `\r` and `\n`, and wrote a second line break in front of U+0085, U+2028, and U+2029 (change 5).
- **RH8402-002** and **RH0001-006** now say the same of the line breaks of the configured header. The analyzer and the fix left one of the three characters in the header as written instead of writing it in the file's line ending (change 6), and RH0001 accepted a header whose line behind one of them is not a comment (change 7).

## Why

A header states ownership and licence terms in agreed words. `// Copyright (c) Example. All rights reserved.` was accepted for the configured `// Copyright (c) Example.`, although it says something else, while a difference anywhere else in the header was reported.

## Visible output changes

"Before" is the output on `main`. The configured header of changes 1 and 2 is

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>
```

### 1. Text behind the header on its last line

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright> extra
namespace N;
```

Before: not reported. After: reported at the start of the file, "Files must start with configured copyright header", and the fix gives

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>
namespace N;
```

The invisible characters U+FEFF and U+001A behind the header on its last line are such text, because FMT-CLEAN-012 does not count them as white space: a file accepted before is then reported, as it already was with one of them at the end of another line of the header.

### 2. The same with other comments below the header

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright> extra

/* Module: orders */
// see docs
using System;
```

Before: not reported. After: reported, and the fix, which replaces the whole run of leading comments (RH8402-006), those behind a blank line included, gives

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>
using System;
```

This is the output the fix already gives for every old header, such as `// Copyright (c) Old Corp.` in place of the first three lines. Without ` extra`, the file is not reported, before and after, and the comments stay.

### 3. A delimited header with code or a comment on its line

The configured header is `/* Copyright (c) Example. */`.

```csharp
/* Copyright (c) Example. */ namespace N;
```

Before: not reported. After: reported, and no fix is offered, because the comment shares its line with code (SHARED-FIX-017).

```csharp
/* Copyright (c) Example. */ // note
namespace N;
```

Before: not reported. After: reported, and the fix gives

```csharp
/* Copyright (c) Example. */
namespace N;
```

A documentation comment there is kept:

```csharp
/* Copyright (c) Example. */ /// <summary>Type</summary>
class C
{
}
```

Before: not reported. After: reported, and the fix, which already does this for every old header (RH8402-006), gives

```csharp
/* Copyright (c) Example. */
/// <summary>Type</summary>
class C
{
}
```

### 4. A header that does not contain the word `copyright`

The configured header is `// Licensed under MIT.`.

```csharp
// Licensed under MIT. extra
namespace N;
```

Before: not reported. After: reported, and the fix, which keeps a leading comment without the word `copyright` (RH8402-005), gives

```csharp
// Licensed under MIT.
// Licensed under MIT. extra
namespace N;
```

The configured header is `/* Licensed under MIT. */`.

```csharp
/* Licensed under MIT. */ namespace N;
```

Before: not reported. After: reported, and the fix gives

```csharp
/* Licensed under MIT. */
/* Licensed under MIT. */ namespace N;
```

A configured header that is itself a documentation comment, such as `/// <copyright>Example</copyright>`, gives the same result, although it contains the word: the fix keeps a documentation comment, and writes the header above it (RH8402-005). `/// <copyright>Example</copyright> extra` was not reported before, and now stays below the new header.

### 5. A line that ends in U+0085, U+2028, or U+2029

The configured header is `// Copyright (c) Example.`. The first line of the file ends in U+2028, which the blocks show as a line break.

```csharp
// Copyright (c) Old Corp.
namespace N;
```

Before: reported, and the fix gives

```csharp
// Copyright (c) Example.

namespace N;
```

After: reported, and the fix, which keeps the U+2028 as the line break behind the header (RH8402-006), gives

```csharp
// Copyright (c) Example.
namespace N;
```

The same holds for the files changes 1 to 3 newly report, for a file that starts with such a line break in front of a comment without the word `copyright`, and for a configured header that itself ends with one of the three characters: the blank line is no longer added.

### 6. A configured header that holds U+0085, U+2028, or U+2029

`copyrightText` is `"// Copyright (c) Example.\u2028// Licensed under MIT."`; U+0085 and U+2029 give the same.

```csharp
// Copyright (c) Example.
// Licensed under MIT.
namespace N;
```

Before: reported when the first line ends in `\n` or `\r\n`, and the fix writes the U+2028 of the configuration in place of that line break. After: not reported.

```csharp
namespace N;
```

Before and after: reported, and the fix gives

```csharp
// Copyright (c) Example.
// Licensed under MIT.
namespace N;
```

Before, the first line of that result ends in U+2028; after, it ends in the file's line ending. The same holds for such a character at the end of the header.

A file that holds the character inside its header, but whose first line break is another one, was accepted when its header repeats the configured characters, and is now reported. With `copyrightText` set to `"// Copyright (c) Example.\n// Licensed\u2028// under MIT."`, that is the file whose second line ends in U+2028 and whose other lines end in `\n`; the fix writes the header with `\n` throughout. A file whose first line break is that same character stays accepted.

### 7. A configured `//` header with a line that is not a comment

`reihitsu.json` is `{ "copyright": { "copyrightText": "// a\u2028b" } }`, and `C.cs`, which needs no other change, is

```csharp
namespace N;
```

| Surface | Before | After |
|---|---|---|
| RH0001 | not reported | reported on the `copyright` section: `The reihitsu.json configuration is invalid: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.` |
| RH8402 | reported; the fix writes the header, whose second line `b` is code, so the result does not compile | not reported, in any file (RH8402-001) |
| `reihitsu-format` | formats the files | formats no file, writes `Error: <path>: The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.` to standard error, and exits with code 2 (CLI-027) |

The same holds for U+0085 and U+2029. With `\n` in place of the character, the output is that of "After" already. `"// a\u2028// b"` stays valid.

## Decisions

### Text behind the header is reported, and the fix replaces all leading comments (maintainer, answer 1A)

The header must be followed by a line break or the end of the file. The fix replaces the whole run of leading comments, notes behind a blank line included, as it does for every old header (changes 1 and 2). The maintainer thereby also confirmed that output for every old header, which RH8402-006 states. The alternative was to report the file without a fix.

### Code behind a delimited header is reported without a fix (maintainer, answer 2A)

Any text on the header's last line counts, also code behind a `*/`; a `// note` there is reported and removed by the fix (change 3). A documentation comment there is reported too, but kept: it ends the run of comments the fix replaces (RH8402-006), so the fix puts it on the line below the header. The maintainer was not shown that case; it follows from this answer. The alternative was to report only further comment text. The rule compares the characters of the file: a boundary at the end of the comment would accept `/* Copyright (c) Example. */ // note` as the agreed header.

### A leading comment without the word `copyright` stays (maintainer, answer 3A)

RH8402-005 holds for the newly reported files as well: the fix keeps the old line below the new header, also when the header then stands in the file twice (change 4). The alternatives were to replace the line, or to offer no fix.

### The newly reported files get the existing fix

They get the fix that every other wrong header gets. No case of its own is added for a file that starts with the right words.

### The fix recognizes the line breaks the analyzer recognizes

The fix's shorter list of line breaks was a bug against RH8402-006, which has it write a line break only when text follows on the line. It is corrected here, for old headers too, because the newly reported files reach it (change 5).

The same shorter list stood in two more places, and both are corrected here. The configured header's own line breaks are read by it when the header is compared and written (change 6), and RH8402-002 has every one of them written in one line ending. RH0001 split the header by it, so it accepted a header the fix then wrote as code (change 7), although RH0001-006 requires `//` on every line. These corrections follow from the requirements as they stood; the maintainer was not asked about them.

## Alternatives considered

- **Keep the prefix comparison** — rejected: it accepts a header with other words on its last line.
- **Require a line break behind a configured header that ends with one** — rejected: it would demand a blank line, report files whose header is exactly the configured text, and never be satisfied by the fix, which writes one line break.

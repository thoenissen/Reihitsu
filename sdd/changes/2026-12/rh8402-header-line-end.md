# RH8402 requires a line break or the end of the file behind the header

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8402-003, RH8402-005 (example added), RH8402-006 (clarified), SHARED-FIX-003 (clarified) |

## What

- **RH8402-003**: a file is reported when its text continues behind the configured header on the header's last line. Before, the header was compared as a prefix, and the requirement did not cover such a file. White space there stays without effect, and a configured header that ends with a line break brings the required line break itself.
- **RH8402-006** now also states what the fix already does for a run of leading comments in which only some contain the word `copyright`: it replaces the whole run. This is a clarification; the output does not change. It also states the line break the fix already writes between the header and a documentation comment on the line of the run's last comment. **SHARED-FIX-003**, which keeps a fix from dropping a comment, names this run as an exception.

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

## Decisions

### Text behind the header is reported, and the fix replaces all leading comments (maintainer, answer 1A)

The header must be followed by a line break or the end of the file. The fix replaces the whole run of leading comments, notes behind a blank line included, as it does for every old header (changes 1 and 2). The maintainer thereby also confirmed that output for every old header, which RH8402-006 states. The alternative was to report the file without a fix.

### Code behind a delimited header is reported without a fix (maintainer, answer 2A)

Any text on the header's last line counts, also code behind a `*/`; a `// note` there is reported and removed by the fix (change 3). The alternative was to report only further comment text. The rule compares the characters of the file: a boundary at the end of the comment would accept `/* Copyright (c) Example. */ // note` as the agreed header.

### A leading comment without the word `copyright` stays (maintainer, answer 3A)

RH8402-005 holds for the newly reported files as well: the fix keeps the old line below the new header, also when the header then stands in the file twice (change 4). The alternatives were to replace the line, or to offer no fix.

### The code fix is unchanged

The newly reported files get the fix that every other wrong header gets. No case of its own is added for a file that starts with the right words.

## Alternatives considered

- **Keep the prefix comparison** — rejected: it accepts a header with other words on its last line.
- **Require a line break behind a configured header that ends with one** — rejected: it would demand a blank line, report files whose header is exactly the configured text, and never be satisfied by the fix, which writes one line break.

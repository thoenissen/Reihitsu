# RH8402 requires a line break or the end of the file behind the header

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8402-003, RH8402-006 (clarified) |

## What

- **RH8402-003**: a file is reported when its text continues behind the configured header on the header's last line. Before, the header was compared as a prefix, and the requirement did not cover such a file. White space there stays without effect, and a configured header that ends with a line break brings the required line break itself.
- **RH8402-006** now also states what the fix already does for a run of leading comments in which only some contain the word `copyright`: it replaces the whole run. This is a clarification; the output does not change.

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

### 2. The same with a note on the next line

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright> extra
// File note

namespace N;
```

Before: not reported. After: reported, and the fix, which replaces the whole run of leading comments (RH8402-006), gives

```csharp
// <copyright file="C.cs" company="Example">
// Copyright (c) Example.
// </copyright>

namespace N;
```

Without ` extra`, the file is not reported, before and after, and the note stays.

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

With the configured header `/* Licensed under MIT. */`, the fix on `/* Licensed under MIT. */ namespace N;` likewise writes the header on a line of its own above that line.

## Decisions

### The header must be followed by a line break or the end of the file

Round 8 item 21 of thoenissen/Reihitsu#912, option a, as thoenissen/Reihitsu#1316 (Q3) records it.

### The fix replaces the whole run of leading comments

Round 8 item 20 of thoenissen/Reihitsu#912, as thoenissen/Reihitsu#1316 (Q2) records it: a comment without the word `copyright` in the run of an old header is replaced with it.

### The characters of the file decide, not the comment

Any text on the header's last line counts, also code behind a `*/`. The rule compares text, and a boundary at the end of the comment would accept `/* Copyright (c) Example. */ // note` as the agreed header.

### The code fix is unchanged

The newly reported files get the fix that every other wrong header gets. No case of its own is added for a file that starts with the right words.

## Alternatives considered

- **Keep the prefix comparison** — rejected: it accepts a header with other words on its last line.
- **Require a line break behind a configured header that ends with one** — rejected: it would demand a blank line, report files whose header is exactly the configured text, and never be satisfied by the fix, which writes one line break.

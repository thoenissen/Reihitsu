# A comment that starts its line in front of a using directive keeps starting it at the top of the block

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-USING-013 (added), FMT-USING-003, FMT-USING-008, FMT-USING-009, FMT-USING-011, SHARED-USING-010, FMT-PIPE-030, FMT-BREAK-064, FMT-CLEAN-010, RH7201-004, RH7202-004, RH7203-004, RH7204-004, RH7205-004, RH7206-004, RH7207-004 (all changed) |
| Depends on | [Every extern alias, using directive, and file attribute list starts its own line](header-element-line-starts.md) |

## What

When sorting moves a using directive to the top of its block, a comment that started its line in front of that directive, above it or on its line, still starts a line (FMT-USING-013). Until now it joined the line of whatever stood in front of the block's original first directive on the same line: the `{` of a namespace, the `;` of an extern alias directive or a file-scoped namespace, or a comment such as `/* h */` that stays at the top.

- **The line break** is written by the using phase, so the code fixes of RH7201 to RH7207 write it as well as the formatter. It replaces the whitespace behind the token in front of the block, which is the one thing outside the block that these fixes change (FMT-PIPE-030, FMT-CLEAN-010).
- **The columns** in the output of the code fixes, wherever that line break is written: the comment keeps its column, and the directives that shared a line take the comment's column instead of the one of the line that holds the `{` or the `;` (FMT-USING-011, SHARED-USING-010).
- **The blank line** the author wrote above the comment stays, except below a `{` (FMT-BLANK-007); several become one. The code fixes write none where the author wrote none; the formatter adds the one that FMT-BLANK-011 asks for, as before.
- **The code fixes are offered** where the comment ends on the directive's line. They were withheld only because they joined the comment's line to the `{` or the `;` (SHARED-FIX-017).

The earlier change *Every extern alias, using directive, and file attribute list starts its own line* stated that these fixes keep the gap in front of the block as written. That still holds for a directive that no comment leads.

## Why

The author wrote the comment for the directive below or behind it. Behind the `{` or the `;` it reads as a remark on the namespace or the extern alias, and behind the header's comment as a part of the header. A second formatter run did not move it back.

## Visible output changes

The changes cover every kind of comment (`//`, `/* */`, `///`, `/** */`). The complete list of tokens in front of the block is the `{` of a namespace, the `;` of an extern alias directive, and the `;` of a file-scoped namespace. In front of the first directive on its line, a comment can stand as well (change 4). No rule reports anything else than before on the same code, and no rule page changes.

### 1. Formatter: the comment behind a `{` or a `;`

```csharp
namespace N
{ using Microsoft.Win32;
    // v
    using System;

    class C
    {
        int x;
    }
}
```

Before:

```csharp
namespace N
{ // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

After:

```csharp
namespace N
{
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

Behind a `;`, a `//` or `/* */` comment already ended on its own line; a `///` or `/** */` comment now does too:

```csharp
namespace N; using Microsoft.Win32;
/// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; /// v

using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N;

/// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

A comment that the author wrote behind the `{`, as in `{ // h`, stays there.

### 2. Code fixes of RH7201 to RH7207: the comment behind a `{`

The input is the first one of change 1.

Before:

```csharp
namespace N
{ // v
    using System;

using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

After:

```csharp
namespace N
{
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

Without a comment above `using System;`, the fixes still keep it behind the `{`, and `using Microsoft.Win32;` in the column of the brace's line.

### 3. Code fixes of RH7201 to RH7207: the comment behind a `;`

```csharp
namespace N; using Microsoft.Win32;
// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N;
// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

RH5020 then reports the comment, and formatting adds the blank line above it.

### 4. Formatter: a comment in front of the first directive on its line

```csharp
/* h */ using Microsoft.Win32;
// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
/* h */ // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
/* h */
// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The same holds for `/* h */` behind a `{`: it stays on that line, and `// v` starts the next one. Behind a `;`, `/* h */` stays on that line too, and the formatter puts a blank line above the comment (FMT-BLANK-011). As in change 1, `//` and `/* */` already gave this output, and `///` and `/** */` now do too:

```csharp
namespace N; /* h */ using Microsoft.Win32;
/// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; /* h */ /// v

using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N; /* h */

/// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The code fixes are not offered for these inputs, before and after this change (SHARED-FIX-017). Without `// v`, the output stays `/* h */ using System;`.

### 5. Code fixes of RH7201 to RH7207: the columns behind a `;`

```csharp
namespace N; using Microsoft.Win32;
    // v
    using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; // v
    using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N;
    // v
    using System;

    using Microsoft.Win32;

class C
{
    int x;
}
```

The same holds behind the `;` of an extern alias directive:

```csharp
namespace N
{ extern alias X; using Microsoft.Win32;
    // v
    using System;

    class C
    {
        int x;
    }
}
```

Before:

```csharp
namespace N
{ extern alias X; // v
    using System;

using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

After:

```csharp
namespace N
{ extern alias X;
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

When `using Microsoft.Win32;` already stands on a line of its own, that line's column decides, as before.

### 6. Formatter and code fixes of RH7201 to RH7207: a blank line above the comment

The code fixes behind the `;` of a file-scoped namespace or an extern alias directive:

```csharp
namespace N; using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Several blank lines above the comment become one:

```csharp
namespace N; using Microsoft.Win32;


// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The formatter behind a comment in front of the first directive; no code fix is offered:

```csharp
/* h */ using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

Before:

```csharp
/* h */ // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
/* h */

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Behind a `{`, and behind a comment on the line of the `{`, no blank line is written. Behind a `;`, the formatter writes the blank line above a comment on a line of its own whether or not the author did, as in change 1.

The formatter behind the `;` of an extern alias directive, above a comment that ends on the directive's line:

```csharp
extern alias X; using Microsoft.Win32;

/* v */ using System;

class C
{
    int x;
}
```

Before:

```csharp
extern alias X;
/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
extern alias X;

/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

RH5020 reported the comment in the output before, and no longer does. Several blank lines become one here too, and the same holds with `/* h */` behind the `;`, which stays there. For a `/** */` comment, the blank line stays as well, and the comment moves as in change 7.

### 7. Formatter and code fixes of RH7201 to RH7207: a comment that ends on the directive's line

```csharp
namespace N; using Microsoft.Win32;
/** v */ using System;

class C
{
    int x;
}
```

Before, the formatter; no code fix was offered:

```csharp
namespace N; /** v */

using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, the formatter:

```csharp
namespace N;

/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, the code fixes, which are now offered:

```csharp
namespace N;
/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

This input stands for `/** */` behind a `{` and both kinds of `;`. With `/* */`, the formatter's output changes only behind the `;` of an extern alias directive, in the last example of change 6 and the last one of this change; elsewhere behind a `{` or a `;`, only the code fixes are new.

Behind a comment in front of the first directive, no code fix is offered, as before. The formatter's output changes for `/** */` wherever that comment stands, and for `/* */` where that comment starts the file:

```csharp
/* h */ using Microsoft.Win32;
/* v */ using System;

class C
{
    int x;
}
```

Before:

```csharp
/* h */ /* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
/* h */
/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Each holds also for a comment that starts above the directive and ends on its line. Behind the `;` of an extern alias directive, the formatter writes no blank line above a comment that ends on the directive's line when the author wrote none (FMT-BLANK-018), and RH5020 reports the comment. For a `/* */` comment on one line, that was so before. Above one that spans several lines, the formatter wrote a blank line before, and RH5020 reported nothing:

```csharp
extern alias X; using Microsoft.Win32;
/* v1
v2 */ using System;

class C
{
    int x;
}
```

Before:

```csharp
extern alias X;

/* v1
v2 */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After:

```csharp
extern alias X;
/* v1
v2 */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The same holds with `/* h */` behind the `;`. With a blank line above the comment in the source, the output keeps it, as before.

## Decisions

### The comment gets its own line in the formatter's output

The maintainer decided that a comment above a directive that sorting moves to the front keeps a line of its own behind a `{` and a `;`, for every kind of comment, while a comment written behind the `{` stays there.

### Behind a `{`, the code fixes place the directives in the comment's column

The maintainer decided that the comment gets its own line in the output of the fixes too, and that the directives that shared the line of the `{` take the comment's column, so the fixes write what the formatter writes.

### Behind a `;`, the code fixes write no blank line that the author did not write

The maintainer decided this for a comment without a blank line above it, because the fixes leave the blank lines above comments to the author.

### Behind a `;`, the directives take the comment's column too

The maintainer decided this, so that the comment and its directives stay aligned and one rule holds behind a `{` and a `;`. The columns of a block whose first directive starts its own line stay as they are.

### The author's blank line above the comment stays

The maintainer decided this for the formatter behind a comment in front of the first directive and for the code fixes behind a `;`, because the blank line is the author's and the fixes must not cause an RH5020 diagnostic that was not there before. A block whose first directive starts its own line is not part of this change.

### Several blank lines above the comment become one

The maintainer decided that exactly one blank line stays, because the fixes already turn several blank lines above a comment further down in the block into one.

### A comment that ends on the directive's line keeps starting its line

The maintainer decided that such a comment gets the line break as well, because it started its line in front of its directive, and that the code fixes are then offered.

### The same holds behind a comment in front of the first directive

The maintainer decided that a comment on its own line does not join a comment such as `/* h */` that stays at the top either.

### The requirement names the cause

FMT-USING-013 asks whether the text in front of the first position ends its line, not which token it ends in. A list of the three tokens would have missed the header's comment.

### The line break replaces the whitespace in front of it

The whitespace belongs to the token in front of the block, which the fixes otherwise leave alone. No cleanup phase runs behind the using phase in the fixes, so the phase removes it itself, as FMT-CLEAN-010 states for the line breaks it writes between directives.

## Alternatives considered

- **Leave the outputs as they are** — rejected by the maintainer: the comment would describe the namespace or the header instead of its directive.
- **Leave the moved directive in the column of the line that holds the `{` or the `;`** (the fixes) — rejected by the maintainer: behind a `{`, the fixes would leave a directive at the column of the brace, which the formatter moves, and behind a `;`, the comment and its directive would no longer be aligned.
- **Write a blank line above every comment behind a `;`** (the fixes) — rejected by the maintainer: the blank line above a comment is the author's.
- **Drop the author's blank line above the comment** — rejected by the maintainer: the fixes would cause an RH5020 diagnostic.
- **Keep every one of several blank lines above the comment** (the fixes) — rejected by the maintainer: further down in the block, the fixes keep one.
- **Keep a comment that ends on the directive's line behind the text in front, and offer no fix** — rejected by the maintainer.
- **Offer no fix for these inputs** — rejected by the maintainer.
- **Let the line-break phase start the comment's line** — rejected: the fixes run the using phase alone, so their output would not change, and the line-break phase would see a comment behind the `{` that it cannot tell from one the author wrote there.

# A comment above a using directive keeps its own line at the top of the block

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-USING-013 (added), FMT-USING-003, FMT-USING-008, FMT-USING-009, FMT-USING-011, SHARED-USING-010, FMT-PIPE-030, FMT-BREAK-064, FMT-CLEAN-010, RH7201-004, RH7202-004, RH7203-004, RH7204-004, RH7205-004, RH7206-004, RH7207-004 (all changed) |
| Depends on | [Every extern alias, using directive, and file attribute list starts its own line](header-element-line-starts.md) |

## What

When sorting moves a using directive to the top of its block, a comment that stood on a line of its own above that directive keeps a line of its own (FMT-USING-013). Until now it joined the line of whatever stood in front of the block's original first directive on the same line: the `{` of a namespace, the `;` of an extern alias directive or a file-scoped namespace, or a comment such as `/* h */` that stays at the top.

- **The line break** is written by the using phase, so the code fixes of RH7201 to RH7207 write it as well as the formatter. It replaces the whitespace behind the token in front of the block, which is the one thing outside the block that these fixes change (FMT-PIPE-030, FMT-CLEAN-010).
- **The columns behind a `{`** in the output of the code fixes: the comment keeps its column, and the directives that shared a line take the comment's column instead of the one of the brace's line (FMT-USING-011, SHARED-USING-010).
- **No blank line** is written above the comment by the code fixes. The formatter adds the one that FMT-BLANK-011 asks for, as before.

The earlier change *Every extern alias, using directive, and file attribute list starts its own line* stated that these fixes keep the gap in front of the block as written. That still holds for a directive that no comment leads.

## Why

The author wrote the comment above its directive. Behind the `{` or the `;` it reads as a remark on the namespace or the extern alias, and behind the header's comment as a part of the header. A second formatter run did not move it back.

## Visible output changes

The changes cover every kind of comment (`//`, `/* */`, `///`, `/** */`). The complete list of tokens in front of the block is the `{` of a namespace, the `;` of an extern alias directive, and the `;` of a file-scoped namespace. No diagnostic and no rule page changes.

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

The same holds for `/* h */` behind a `{` or a `;`: it stays on that line, and `// v` starts the next one. The code fixes are not offered for these inputs, before and after this change (SHARED-FIX-017). Without `// v`, the output stays `/* h */ using System;`.

## Decisions

### The comment gets its own line in the formatter's output

The maintainer decided that a comment above a directive that sorting moves to the front starts its own line behind a `{` and a `;`, for every kind of comment, while a comment written behind the `{` stays there.

### Behind a `{`, the code fixes place the directives in the comment's column

The maintainer decided that the comment gets its own line in the output of the fixes too, and that the directives that shared the line of the `{` take the comment's column, so the fixes write what the formatter writes.

### Behind a `;`, the code fixes write no blank line above the comment

The maintainer decided this, so that the fixes give the same output whether or not the first directive shared the line of the `;`, and because they leave the blank lines above comments to the author.

### The same holds behind a comment in front of the first directive

The maintainer decided that a comment on its own line does not join a comment such as `/* h */` that stays at the top either.

### The requirement names the cause

FMT-USING-013 asks whether the text in front of the first position ends its line, not which token it ends in. A list of the three tokens would have missed the header's comment.

### The line break replaces the whitespace in front of it

The whitespace belongs to the token in front of the block, which the fixes otherwise leave alone. No cleanup phase runs behind the using phase in the fixes, so the phase removes it itself, as FMT-CLEAN-010 states for the line breaks it writes between directives.

## Alternatives considered

- **Leave the outputs as they are** — rejected by the maintainer: the comment would describe the namespace or the header instead of its directive.
- **Leave the moved directive in the column of the `{` line** (the fixes, behind a `{`) — rejected by the maintainer: the fixes would leave a directive at the column of the brace, which the formatter moves.
- **Write a blank line above the comment behind a `;`** (the fixes) — rejected by the maintainer: the output would differ from that of the same block whose first directive stands on the next line.
- **Offer no fix for these inputs** — rejected by the maintainer.
- **Let the line-break phase start the comment's line** — rejected: the fixes run the using phase alone, so their output would not change, and the line-break phase would see a comment behind the `{` that it cannot tell from one the author wrote there.

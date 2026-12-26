# A comment that moves to the top of a using block whose first directive starts its line: the code fixes drop its column and its blank line

| | |
|---|---|
| Kind | rare shape |
| Component | code fixes of RH7201 to RH7207; the formatter's using-directive ordering phase (FMT-USING-010, FMT-USING-011) |

## Input

A blank line above the comment:

```csharp
namespace N;
using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

The comment and its directive in another column than the first directive:

```csharp
namespace N;
using Microsoft.Win32;
    // v
    using System;

class C
{
    int x;
}
```

## Output today

`scripts/apply-fix.sh RH7207` drops the blank line, and RH5020 then reports the comment:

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

and puts the comment, but not its directive, in the first directive's column:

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

`scripts/format.sh` repairs both. Below a header such as `/* h */` on a line of its own instead of `namespace N;`, the formatter drops the blank line as well. No code is damaged. No corpus hit in `src/`. When the first directive shares its line with the `;` in front of it, the author's blank line and the comment's column stay (FMT-USING-011, FMT-USING-013).

## Question

**1 · RH7201 to RH7207 code fixes and formatter · a blank line above the comment that takes the first position, when the first directive starts its line**

Input: the first one above.

Before (`main`): the first output above.

After, A (recommended): the author's blank line stays.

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

After, B: as today.

Why A: the fix then does not cause a diagnostic that was not there before, and the result does not depend on whether the first directive shares a line.

**2 · RH7201 to RH7207 code fixes · a comment in another column than the first directive, when the first directive starts its line**

Input: the second one above.

Before (`main`): the second output above.

After, A (recommended): the comment keeps its column.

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

After, B: as today.

Why A: the comment stays aligned with its directive.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-26 | using-comment-own-line | #2498 |

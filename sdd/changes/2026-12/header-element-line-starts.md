# Every extern alias, using directive, and file attribute list starts its own line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-064 (added), FMT-USING-003 (scope stated) |

## What

When the formatter formats a whole document, an extern alias directive, a using directive, or a file attribute list (`assembly:` or `module:`) that shares a line with the token in front of it now starts its own line (FMT-BREAK-064). That token is the `;` of an extern alias directive, a using directive, or a file-scoped namespace's head. This holds in the file, in a namespace, and in a file-scoped namespace. A comment written behind that token stays on its line, and the line break comes after the comment. An element that already starts its line is not changed, and no blank line is added.

Until now no requirement decided these gaps, and the formatter kept them as written. The only exception was a using directive behind another using directive, which FMT-USING-003 already starts on its own line. FMT-USING-003 now states that it decides only that gap.

The code fixes of RH7201–RH7207 do not change. They run the using phase alone (FMT-PIPE-030), so they keep the gaps at the block's edges as written: the gap in front of the block because nothing outside the block changes and the first directive's leading trivia stays at the top (FMT-PIPE-030, FMT-USING-009, FMT-USING-012), and the gap behind it because the block keeps its ending (FMT-USING-007).

## Why

The formatter's goal is to decide every gap of trivia-free C# itself (`sdd/policy.md`, *Formatter completeness*). The trivia-free measurement found these gaps left to the author, in thoenissen/Reihitsu#2180. Every other element of a header already starts its own line: a member (FMT-BREAK-007), a using directive behind another one (FMT-USING-003), and the attribute list or code behind an attribute list. The header therefore reads as a list with one element per line.

The decision belongs to the line-break phase, which makes the whole document's line breaks, and not to the using phase. The code fixes that organize one using block change only that block, and their output stays as it is.

## Visible output changes

The formatter's output, in whole-document formatting and the CLI:

```csharp
extern alias X;extern alias Y;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Before: unchanged.

After:

```csharp
extern alias X;
extern alias Y;
using System;
[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

The using directive behind a file-scoped namespace's head:

```csharp
namespace N;using System;
class C
{
    int x;
}
```

Before: unchanged.

After:

```csharp
namespace N;
using System;
class C
{
    int x;
}
```

The using directive behind an extern alias in a namespace:

```csharp
namespace N
{
    extern alias X;using System;
    class C
    {
        int x;
    }
}
```

Before: unchanged.

After:

```csharp
namespace N
{
    extern alias X;
    using System;
    class C
    {
        int x;
    }
}
```

A comment behind the directive stays on the directive's line:

```csharp
using System; /* c */[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Before: unchanged.

After:

```csharp
using System; /* c */
[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

The attribute list behind the directive that the reorder makes the last one in the block:

```csharp
using System.Text;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Before:

```csharp
using System;
using System.Text;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

After:

```csharp
using System;
using System.Text;
[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Unchanged: an element that already starts its line, a member behind a directive, and the code-fix results of RH7201–RH7207. For example, RH7203 on `using System.Text;` followed by `using System;[assembly: CLSCompliant(true)]` still gives `using System;` followed by `using System.Text;[assembly: CLSCompliant(true)]`. No analyzer diagnostic and no rule page changes.

## Decisions

### Header elements start their own line

The maintainer answered option A in the run for thoenissen/Reihitsu#2180: each header element that shares a line with the directive in front of it starts its own line. The answer included the neighbouring cases that were shown with it:

- A comment behind a directive stays on that directive's line.
- A using directive behind a file-scoped namespace's head starts its own line.
- An extern alias and a using directive in a block namespace are split.
- An element that already starts its line is unchanged.
- No blank lines are added.
- The RH7201–RH7207 fix output is unchanged.

### The line-break phase owns the decision

The decision sits in the line-break phase, next to the member line start, so that the RH7201–RH7207 code fixes keep their output. Under FMT-USING-007, their output keeps the block's ending.

## Alternatives considered

- **Keep the gaps as written** (option B of the maintainer's question) — rejected by the maintainer's answer. Without this change, trivia-free input keeps a header on one line, although every other element of a header starts its own line.
- **Let the using phase start the lines** — rejected: the code fixes of RH7201–RH7207 would then change their output as well. Nobody asked for that change, and it conflicts with FMT-USING-007. The using phase also does not see an extern alias behind an extern alias, or a file attribute list behind another one.
- **Stacked `using` statements on separate, aligned lines**, the issue's second shape — not part of this change. Today's output follows the line-breaks non-goal for unbraced embedded statements, together with FMT-SPACE-002 and FMT-INDENT-004, and the aligned layout contradicts FMT-INDENT-004. The shape is carried by a follow-up issue.

# Blank lines behind extern alias directives and file attribute lists, and rules for the blank lines of a header

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-021, FMT-BLANK-026, FMT-BLANK-027, FMT-BLANK-028; the new specs SHARED-HEADER, RH5050, RH5051, RH5052, and RH5053 (every requirement of each); FMT-BREAK-009, FMT-BREAK-064, and FMT-BREAK-070 (examples only); RH5114, RH5119, RH5501, and RH5503 (non-goals only) |
| Depends on | [Blank lines between members, types, and switch sections, and behind the file header](blank-lines-members-types.md), [Where the blank line goes next to a directive such as `#pragma` directly above a member](pragma-blank-line-placement.md) |

## What

**Formatter.** It inserts a blank line in two gaps it left as written until now: behind the last file attribute list (`assembly:` or `module:`), and behind the last extern alias directive of a file or a namespace. The lists stay together, and so do the extern alias directives; a blank line the author wrote between two of them is kept. Next to directives, both gaps are treated like the one behind the using block.

**Analyzers.** Four new layout rules, each a warning that is enabled by default, with a code fix that supports Fix All, report a missing blank line behind a part of the header:

- **RH5050** — behind the last extern alias directive;
- **RH5051** — behind the last using directive;
- **RH5052** — behind the last file attribute list;
- **RH5053** — behind the head of a file-scoped namespace.

They ask for the blank lines the formatter writes behind these elements, also next to a comment or a directive, and their fixes write them where the formatter does. What they share is specified once, in SHARED-HEADER. What every other rule reports, and what every other fix writes, does not change.

## Why

The maintainer asked for the parts of a file's header to be separated from each other and from the code behind them. The formatter did that behind the using directives and behind the head of a file-scoped namespace, and no rule reported any of these gaps, so a user who runs only the analyzers never learned about them. The issue is thoenissen/Reihitsu#2543.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. The result of no existing code fix changes: none of them formats a compilation unit or a namespace, and the fixes of RH7201 to RH7207 run only the phase that orders the using directives.

In the sections about the rules, a diagnostic is shown as the reported span. Before, none of these gaps is reported.

### 1. Formatter — behind the file attribute lists

```csharp
// input
using System;
[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]
class C;
```

```csharp
// before
using System;

[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]
class C;
```

```csharp
// after
using System;

[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]

class C;
```

Whatever follows the last list:

```csharp
// input, and before
[assembly: System.CLSCompliant(true)]
namespace N;

class C;
```

```csharp
// after
[assembly: System.CLSCompliant(true)]

namespace N;

class C;
```

```csharp
// input, and before
[assembly: System.CLSCompliant(true)]
System.Console.WriteLine();
```

```csharp
// after
[assembly: System.CLSCompliant(true)]

System.Console.WriteLine();
```

### 2. Formatter — behind the extern alias directives

```csharp
// input, and before
extern alias X;
using System;

class C;
```

```csharp
// after
extern alias X;

using System;

class C;
```

```csharp
// input, and before
extern alias X;
[assembly: System.CLSCompliant(true)]
class C;
```

```csharp
// after
extern alias X;

[assembly: System.CLSCompliant(true)]

class C;
```

```csharp
// input, and before
extern alias X;
extern alias Y;
class C;
```

```csharp
// after
extern alias X;
extern alias Y;

class C;
```

```csharp
// input, and before
namespace N
{
    extern alias X;
    using System;

    class C;
}
```

```csharp
// after
namespace N
{
    extern alias X;

    using System;

    class C;
}
```

### 3. Formatter — directives in the two gaps

A conditional group stays with the block above it:

```csharp
// input, and before
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif
class C;
```

```csharp
// after
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif

class C;
```

```csharp
// input, and before
extern alias X;
#if NEVER
extern alias Y;
#endif
class C;
```

```csharp
// after
extern alias X;
#if NEVER
extern alias Y;
#endif

class C;
```

```csharp
// input, and before
extern alias X;
#if NEVER
using System.Text;
#endif
using System;

class C;
```

```csharp
// after
extern alias X;
#if NEVER
using System.Text;
#endif

using System;

class C;
```

In a build that compiles the using directive inside the group, that directive ends the gap:

```csharp
// input, and before
extern alias X;
#if !NEVER
using System.Text;
#endif
using System;

class C;
```

```csharp
// after
extern alias X;

#if !NEVER
using System.Text;
#endif
using System;

class C;
```

Other directives are treated as in the gaps the formatter already fills:

```csharp
// input, and before
#pragma warning disable CS3021
[assembly: System.CLSCompliant(true)]
#pragma warning restore CS3021
class C;
```

```csharp
// after
#pragma warning disable CS3021
[assembly: System.CLSCompliant(true)]
#pragma warning restore CS3021

class C;
```

### 4. RH5050 to RH5053 — what is reported, and what the fixes write

```csharp
// input
extern alias X;
using System;
[assembly: CLSCompliant(true)]
namespace N;
class C;
```

Before: not reported.

```csharp
// after: reported
{|RH5050:extern alias X;|}
{|RH5051:using System;|}
{|RH5052:[assembly: CLSCompliant(true)]|}
{|RH5053:namespace N;|}
class C;
```

```csharp
// after: the four code fixes
extern alias X;

using System;

[assembly: CLSCompliant(true)]

namespace N;

class C;
```

### 5. RH5050 to RH5053 — a comment or a region directive directly below

Before, one diagnostic each: RH5020 on `// about C`, RH8303 on the documentation comment, and RH5031 on `#region R`. They stay, and the new rule reports as well; the blank line of either fix, above the comment or the region directive, clears both.

```csharp
// after: reported
{|RH5051:using System;|}
{|RH5020:// about C|}
class C;
```

```csharp
// after: reported
{|RH5051:using System;|}
{|RH8303:///|} <summary>
/// About C
/// </summary>
class C;
```

```csharp
// after: reported
{|RH5051:using System;|}
{|RH5031:#region R|}

class C;

#endregion // R
```

A comment behind the element on its line does not silence the rule either:

```csharp
// after: reported
{|RH5051:using System;|} // note
class C;
```

### 6. RH5050 to RH5053 — a directive in the gap

```csharp
// after: reported
{|RH5051:using System;|}
#pragma warning disable CS0169
class C
{
    int _a;
}
```

```csharp
// after: the code fix
using System;

#pragma warning disable CS0169
class C
{
    int _a;
}
```

```csharp
// after: reported
{|RH5051:using System;|}
#pragma warning disable CS0169

class C
{
    int _a;
}
```

```csharp
// after: the code fix
using System;

#pragma warning disable CS0169

class C
{
    int _a;
}
```

```csharp
// after: reported
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
class C;
```

```csharp
// after: the code fix
using System;
#if NEVER
using System.Text;
#endif

class C;
```

Not reported, before and after:

```csharp
using System;

#pragma warning disable CS0169
class C
{
    int _a;
}
```

### 7. RH5050 to RH5053 — code on the element's line

Unchanged: the first input is not reported, and the second is reported by RH5501 only.

```csharp
using System; class C;
```

```csharp
[assembly: System.CLSCompliant(true)] class C;
```

### 8. Texts and severity

| Rule | Title and message | Code fix |
|---|---|---|
| RH5050 | `Extern alias directives should be followed by a blank line` | `Insert blank line after extern alias directives` |
| RH5051 | `Using directives should be followed by a blank line` | `Insert blank line after using directives` |
| RH5052 | `Assembly and module attributes should be followed by a blank line` | `Insert blank line after assembly and module attributes` |
| RH5053 | `File-scoped namespace declarations should be followed by a blank line` | `Insert blank line after file-scoped namespace declaration` |

Each rule is a warning and is enabled by default. Each gets a page under `documentation/rules/` and a row in the package's rule table.

## Decisions

The maintainer chose the recommended option in each of the questions behind the first nine decisions.

### The file attribute lists stay together

`assembly:` and `module:` lists form one block, as the using directives do. A blank line the author wrote between two lists is kept.

### The blank line behind the last list does not depend on what follows

It is written in front of a type, a namespace, and a top-level statement alike, as the one behind the using directives is.

### Extern alias directives are a block of their own

A blank line separates them from the using directives as well, also inside a namespace: the request was for the parts of the header to be separated from each other.

### The RH5501 and RH5503 fixes stay unchanged

They write the line break their diagnostic is about and no blank line. The new rules then report the missing blank lines, and their own fixes write them. A project that turns the new rules off gets no blank line it did not ask for.

### Four rules, one for each element

RH5050 to RH5053, with the spans and messages of visible output changes 4 and 8, are the complete list. A project can turn each one off alone, as with the rules that put these elements on lines of their own.

### The new rules report next to RH5020, RH8303, and RH5031

Two diagnostics for one missing blank line are accepted. The rules for blank lines behind `break` and in front of statements also report next to a comment, and the result does not depend on another rule being turned on.

### A gap with a directive is reported wherever the formatter writes a blank line

This is about directives such as `#pragma` and `#if`; the decision above is about a region directive directly below the element. The fix writes what the formatter writes, so the reader gets the same layout from the fix as from formatting. Conditional using directives are common in a header.

### Code on the element's line is not reported

Code that shares a line is a line-break question. RH5030, for the blank line behind a closing brace, draws the same boundary.

### A conditional group in the new gaps stays with the block above it

A list or an alias inside an `#if` is part of its block, and separated from it, the layout would change with the build that is formatted. The formatter does not read what a group holds, so this holds for every group. The accepted cost is the group that holds a using directive behind an extern alias directive: where the build compiles that directive, the blank line goes in front of the `#if` instead.

### Documentation written behind the element withholds the fix

Decided without asking the maintainer: a documentation comment of the next declaration that starts on the element's line is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*). The fix would have to separate the comment from its declaration or move it; the RH8303 fix moves it and writes the same blank line.

### The titles of the code fixes

Decided without asking the maintainer: they follow the title of the RH5030 fix, `Insert blank line after closing brace`.

## Alternatives considered

- **Separate every file attribute list** — rejected by the maintainer: the lists form one block.
- **Write the blank line only in front of a type** — rejected by the maintainer: the one behind the using directives does not depend on what follows either.
- **Keep extern alias and using directives together as one block** — rejected by the maintainer: they are different parts of the header.
- **Have the RH5501 and RH5503 fixes write the blank lines** — rejected by the maintainer: each fix changes only what its own diagnostic is about.
- **One rule for all four gaps, or none for the head of a file-scoped namespace** — rejected by the maintainer: with one rule, a project could not turn one gap off alone, and without the fourth, a gap the formatter fills would stay unreported.
- **Stay silent where RH5020, RH8303, or RH5031 reports** — rejected by the maintainer: the verdict would depend on another rule being turned on.
- **Do not report a gap that holds a directive, or only one without any blank line** — rejected by the maintainer: the fix and the formatter would leave different layouts.
- **Report code on the element's line** — rejected by the maintainer: it is a line-break question.
- **Separate a conditional group in the new gaps on both sides, as between two members** — rejected by the maintainer: a list or an alias inside the group belongs to the block.
- **State the shared behavior in each rule's spec** — rejected: `sdd/README.md` wants behavior that several rules share specified once.

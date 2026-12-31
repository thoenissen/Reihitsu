# Blank lines behind extern alias directives and file attribute lists, and rules for the blank lines of a header

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-011, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-026, FMT-BLANK-027, FMT-BLANK-028; the new specs SHARED-HEADER, RH5050, RH5051, RH5052, and RH5053 (every requirement of each); SHARED-DIAG-010; SHARED-USING-009 and FMT-USING-004; FMT-BREAK-009, FMT-BREAK-064, and FMT-BREAK-070 (examples only); RH5114, RH5119, RH5501, and RH5503 (non-goals only) |
| Depends on | [Blank lines between members, types, and switch sections, and behind the file header](blank-lines-members-types.md), [Where the blank line goes next to a directive such as `#pragma` directly above a member](pragma-blank-line-placement.md) |

## What

**Formatter.** It inserts a blank line in two gaps it left as written until now: behind the last file attribute list (`assembly:` or `module:`), and behind the last extern alias directive of a file or a namespace. The lists stay together, and so do the extern alias directives; a blank line the author wrote between two of them is kept. Next to directives, both gaps are treated like the one behind the using block. Where a gap in front of a member, a header element, or a switch section holds text the parser skips, the formatter inserts neither the blank line that separates the two parts nor the one above a comment on its own line. That covers the two new gaps, those the formatter already fills — behind the using block, behind the head of a file-scoped namespace, between two members, and in front of a switch section —, and, for the comment, those between two file attribute lists, two extern alias directives, and two using directives. The blank lines that frame a region directive stay. A using block that holds a preprocessor directive together with such text is no longer reordered, and its groups get no blank line between them; it is treated like every other block with a directive among its directives.

**Analyzers.** Four new layout rules, each a warning that is enabled by default, with a code fix that supports Fix All, report a missing blank line behind a part of the header:

- **RH5050** — behind the last extern alias directive;
- **RH5051** — behind the last using directive;
- **RH5052** — behind the last file attribute list;
- **RH5053** — behind the head of a file-scoped namespace.

They ask for the blank lines the formatter writes behind these elements, also next to a comment or a directive, and their fixes write them where the formatter does. A blank line that only a region directive in the gap needs stays the matter of the region rules. What they share is specified once, in SHARED-HEADER. What every other rule reports does not change, and neither does what every other fix writes, apart from visible output changes 15 and 16. The examples on the pages of RH5502, RH5504, RH6011, and RH6012 gain the blank line.

## Why

The maintainer asked for the parts of a file's header to be separated from each other and from the code behind them. The formatter did that behind the using directives and behind the head of a file-scoped namespace, and no rule reported any of these gaps, so a user who runs only the analyzers never learned about them. The issue is thoenissen/Reihitsu#2543.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. The new blank lines change the result of no existing code fix: none of them formats a compilation unit or a namespace, and the fixes of RH7201 to RH7207 run only the phase that orders the using directives. Text the parser skips is different: the blank lines that are no longer written next to it change the results of the fixes visible output change 15 names, and the fixes of RH7201 to RH7207 are withheld as visible output change 16 states.

In the sections about the rules, a diagnostic is shown as the reported span. Before, none of these gaps is reported by a rule of its own; where another rule reports something in the gap, the section names it, and that diagnostic stays.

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

### 9. RH5050 to RH5053 — a blank line below a comment

Before: RH5020 on `// about C`.

```csharp
// after: reported
{|RH5051:using System;|}
{|RH5020:// about C|}

class C;
```

```csharp
// after: the code fix
using System;

// about C

class C;
```

### 10. RH5050 to RH5053 — region directives that miss a blank line

The new rule asks only for the blank line behind the element. Before: RH5031 on a region directive without a blank line above it, and RH5032 on one without a blank line below it.

```csharp
// after: reported
{|RH5051:using System;|}
#region R
class C;

#endregion // R
```

```csharp
// after: the code fix; RH5032 stays
using System;

#region R
class C;

#endregion // R
```

```csharp
// after: reported
#region Usings

{|RH5051:using System;|}
#endregion // Usings

class C;
```

```csharp
// after: the code fix
#region Usings

using System;

#endregion // Usings

class C;
```

Below a conditional group or a restoring directive that stays with the element, a region directive is treated like code there:

```csharp
// after: reported
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```

```csharp
// after: the code fix
using System;
#if NEVER
using System.Text;
#endif

#region R

class C;

#endregion // R
```

```csharp
// after: reported
{|RH5051:using System;|}
#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

```csharp
// after: the code fix
using System;
#pragma warning restore CS0105

#region R

class C;

#endregion // R
```

A blank line higher in the gap does not stand in for it:

```csharp
// after: reported
{|RH5051:using System;|}

#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

```csharp
// after: the code fix
using System;

#pragma warning restore CS0105

#region R

class C;

#endregion // R
```

Not reported by the new rules, before and after:

```csharp
using System;

#region R
class C;

#endregion // R
```

```csharp
using System;

// about C
#region R

class C;

#endregion // R
```

```csharp
#region Usings

using System;

#endregion // Usings
class C;
```

```csharp
namespace N;

#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```

### 11. RH5050 to RH5053 — code behind a comment that spans several lines

Before: RH5104 on the comment. After: reported as well, and no code fix is offered.

```csharp
{|RH5051:using System;|} /* a
b */ class C;
```

Where the comment starts on a line of its own, the fix is offered:

```csharp
// after: reported
{|RH5051:using System;|}
/* a
b */ class C;
```

```csharp
// after: the code fix
using System;

/* a
b */ class C;
```

### 12. RH5050 to RH5053 — syntax errors

Not reported, before and after: an element with a syntax error in it, or between it and the next element.

```csharp
using System
class C;
```

```csharp
using ;
class C;
```

```csharp
[assembly: ]
class C;
```

```csharp
namespace N;

extern X;
class C;
```

```csharp
using System;
extern alias X;
class C;
```

```csharp
using System;
}
class C;
```

```csharp
using System;
#endregion
class C;
```

```csharp
using System;
#error E
class C;
```

Not reported either, before and after: an element with text the parser skips behind it, also where the compiler reports no error. Here it gives only a warning about the unknown `#pragma`, and the file compiles:

```csharp
using System;
#pragma foo
)
class C;
```

An error elsewhere in the file changes nothing, and neither does one about a part the next element lacks, also where the compiler locates it directly behind the element:

```csharp
// after: reported
{|RH5051:using System;|}
where
async
: x
class C;
```

```csharp
// after: reported
{|RH5051:using System;|}
class C
{
    int x
}
```

```csharp
// after: the code fix
using System;

class C
{
    int x
}
```

### 13. RH5050 to RH5053 — documentation of the next declaration on the element's line

Before: RH8303 on the comment. After, without a blank line, both report, and the new rule offers no code fix:

```csharp
// after: reported
{|RH5051:using System;|} {|RH8303:///|} <summary>C</summary>
class C;
```

With a blank line anywhere in the gap, the new rule does not report; RH8303 does, before and after. The blank line stands directly below the comment or below a restoring directive:

```csharp
using System; {|RH8303:///|} <summary>C</summary>

class C;
```

```csharp
using System; {|RH8303:///|} <summary>C</summary>
#pragma warning restore CS0105

class C;
```

Or it stands lower, below another directive, a comment, or a region directive:

```csharp
using System; {|RH8303:///|} <summary>C</summary>
#pragma warning disable CS0169

class C;
```

```csharp
using System; {|RH8303:///|} <summary>C</summary>
// note

class C;
```

```csharp
using System; {|RH8303:///|} <summary>C</summary>
{|RH5031:#region R|}

class C;

#endregion // R
```

Without the documentation comment, the new rule reports `using System;` in these last three (visible output changes 6, 9, and 5).

### 14. Rule pages — RH5502, RH5504, RH6011, and RH6012

The *Violation* and the *Correction* block of these four pages gain the blank line the new rules ask for; the list is complete. RH5502, *Correction*:

```csharp
// before
[assembly: First]
[assembly: Second]
internal class Example;
```

```csharp
// after
[assembly: First]
[assembly: Second]

internal class Example;
```

RH6011, *Correction*:

```csharp
// before
using System.Collections.Generic;
internal class TestClass
{
    void Method()
    {
        _ = new List<int>();
    }
}
```

```csharp
// after
using System.Collections.Generic;

internal class TestClass
{
    void Method()
    {
        _ = new List<int>();
    }
}
```

### 15. Formatter — text the parser skips in a gap

A stray token such as the `)` below is normally a syntax error, and the formatter returns the file unchanged, before and after. Below a directive the compiler only warns about, the compiler can report no error, and the file compiles. In the new gaps, behind a file attribute list and behind an extern alias directive, the output stays the input:

```csharp
// input, before, and after
[assembly: System.CLSCompliant(true)]
#pragma foo
) class C;
```

In the gaps the formatter already fills, it no longer inserts the blank line. Behind the using block, and in the same way behind the head of a file-scoped namespace and between two members:

```csharp
// input, and after
using System;
#pragma foo
)
class C;
```

```csharp
// before
using System;
#pragma foo
)

class C;
```

With the code behind on the line of the skipped text, the formatter needed two passes:

```csharp
// input, and after
using System;
#pragma foo
) class C;
```

```csharp
// before: the first pass; the second one wrote the output above
using System;
#pragma foo
)
class C;
```

The blank line above a comment on its own line is not written in any of these gaps either, nor between two file attribute lists, two extern alias directives, or two using directives, whether the comment stands above or below the skipped text. Behind the using block:

```csharp
// input, and after
using System;
#pragma foo
) // note
// c
class C;
```

```csharp
// before
using System;
#pragma foo
) // note

// c
class C;
```

Between two using directives:

```csharp
// input, and after
using System;
#pragma foo
)
// c
using System.Text;

class C;
```

```csharp
// before
using System;
#pragma foo
)

// c
using System.Text;

class C;
```

RH5020 reports such a comment, before and after, where no blank line stands above it, and RH8303 a documentation comment in its place. The formatter no longer writes that blank line, so the diagnostic stays in formatted code until the code fix, which does not change, or the author inserts it; the formatter then keeps it. The blank lines that frame a region directive are written as before:

```csharp
// input
using System;
#pragma foo
)
#region R
class C;
#endregion // R
```

```csharp
// before, and after
using System;
#pragma foo
)

#region R

class C;

#endregion // R
```

In front of a switch section behind a section that ends with a closing brace:

```csharp
// input, and after
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma foo
)
            case 2:
                break;
        }
    }
}
```

```csharp
// before
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma foo
)

            case 2:
                break;
        }
    }
}
```

A code fix that lays out a whole node with such a switch statement inside, such as the RH3202 fix on a method that returns a lambda, no longer writes that blank line either. These fixes are the ones that the change doc about directives such as `#pragma`, on which this one depends, names for the gap in front of a switch section.

### 16. Formatter and RH7201 to RH7207 — a using block with a directive and text the parser skips

The parser gives a directive that stands directly above text it skips to the code in front of it, so the directive moved with that using directive. The block is no longer reordered. The rules report its order as before, and their fixes, which wrote the same order as the formatter, are no longer offered:

```csharp
// input, and after; reported by RH7203 and RH7207 before and after, without a fix after
using System.Text;
#if !NEVER
#pragma foo
)
using System;
#endif

class C;
```

```csharp
// before: `using System;` left the `#if` group
using System;
using System.Text;
#if !NEVER
#pragma foo
)
#endif

class C;
```

The same holds for a directive with skipped text behind the last using directive:

```csharp
// input, and after
using System.Text;
using System;
#pragma foo
)
class C;
```

```csharp
// before
using System;
#pragma foo
)
using System.Text;

class C;
```

Using directives and code that share a line still get lines of their own:

```csharp
// input
using S = System;
#pragma foo
) // note
using System.Text; class C;
```

```csharp
// before
using System.Text;

using S = System;
#pragma foo
) // note

class C;
```

```csharp
// after
using S = System;
#pragma foo
) // note
using System.Text;

class C;
```

In a block that is in order, the formatter no longer writes the blank line between two groups, wherever in the block they meet:

```csharp
// input, and after
using System;
#pragma foo
)
using Microsoft.Win32;

class C;
```

```csharp
// before
using System;
#pragma foo
)

using Microsoft.Win32;

class C;
```

With the using directive on the line of the skipped text, the formatter needed two passes there:

```csharp
// input, and after
using System;
#pragma foo
) using Microsoft.Win32;

class C;
```

```csharp
// before: the first pass; the second one wrote the blank line above `using Microsoft.Win32;`
using System;
#pragma foo
)
using Microsoft.Win32;

class C;
```

RH7207 no longer reports the blank lines of such a block, only its order. Before, it reported this block, which is in order, and its fix changed nothing:

```csharp
// before: reported at `System`; after: not reported
using System;
#pragma foo
) using System.Text;

class C;
```

## Decisions

The maintainer chose the recommended option in each question about a visible output, and confirmed the cases that follow from those answers: a region directive below a conditional group behind the head of a file-scoped namespace, a region directive with a blank line higher in the gap, and code behind a comment that starts on a line of its own.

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

### A blank line below a comment does not count

The line below the element is not blank, and with RH5020 turned off nothing else would say so. The decision about a comment directly below the element holds with and without that blank line.

### The new rules ask only for the blank line behind the element

Where that blank line is there, the one a region directive misses, above it or below it, belongs to the region, which has rules of its own. So the fix also writes only the blank line above the region directive, not the one below it.

### A region directive below directives that stay with the element is reported

A conditional group and a restoring directive stay with the block, so the blank line behind the block is missing there as it is in front of code or a comment in the same place, and the result does not depend on RH5031 being turned on. `#endregion` counts like `#region`. The boundary is stated by its cause: the line above the region directive ends what stands above it, as FMT-BLANK-026 defines it. Behind the head of a file-scoped namespace, a conditional group stays with the code behind it instead, so a region directive below such a group is not reported there. A blank line higher in the gap does not stand in for the one above the region directive, just as in front of code.

### Code behind a comment that spans several lines is reported, without a fix

The code is not on the element's line, and RH5030 reports this shape without a fix as well. When the comment starts on a line of its own below the element, there is a line above it for the blank line to go, so the fix is offered, as RH5030 does there.

### An element at a syntax error is not reported

This covers an element that is not complete — a missing `;` or `]`, an `extern` without `alias` — and an error in the element or between it and the next element. The compiler already reports the error, what follows the element is not what the author will end up with, and the element is reported once the error is gone. An error elsewhere in the file changes nothing, also one about a part the next element lacks that the compiler locates directly behind the element, and the fix is offered: it only inserts line breaks, while the formatter would return such a file unchanged.

### A gap with text the parser skips is left as written

The formatter inserts none of the blank lines that separate two parts of a header, two members, or two switch sections there, nor the one above a comment on its own line in such a gap or between two file attribute lists, two extern alias directives, or two using directives, and the new rules do not report, because they ask for the blank lines the formatter writes. The refusal is stated by its cause, the skipped text in the gap, whether or not the compiler reports an error about it. The text belongs neither to the code above nor to the code below, so nothing says on which side the blank line goes, and with the code below on its line, the formatter needed two passes. The shape is rare, so it is left as written instead of being given a placement of its own (`sdd/policy.md`, *Code-fix coverage*). The comment is no exception, because a placement of its own would be reasoning about the rare shape again. The blank lines that frame a region directive stay, because they belong to the directive and not to the gap. The gaps the formatter already filled follow the same requirement, so they change with it. The gap between two using directives is no exception, because one refusal by its cause covers every gap of the header, and the phase that orders the using directives leaves such a block as written too, as the next decision states. Where the formatter withholds the blank line above a comment, RH5020 and RH8303 keep reporting the comment: SHARED-DIAG-010, which otherwise keeps a layout rule from reporting what the formatter leaves, names it as an exception, because a check for the rare shape in the two rules would be more code for it.

### A using block with a directive next to text the parser skips is not reordered

A using block with a directive among its directives was never reordered, but the check looked for the directive only in front of a part of the block, because a directive was thought to stand nowhere else. With text the parser skips below it, the directive belongs to the code in front of it, behind the last using directive too. The formatter then moved it with its using directive, which could take another using directive out of an `#if` group, and without the blank line of the decision above, a second pass changed the output again. The refusal is stated by its cause, a directive that belongs to a part of the block and would move with it, not by the shapes found. It has the consequences it has for every such block: no blank line between the groups, no fix of RH7201 to RH7207, and no report of RH7207 about the blank lines. The shape is rare, so it is left as written (`sdd/policy.md`, *Code-fix coverage*). Without the skipped text, a directive behind the block belongs to the code below, and the block is reordered as before.

### Documentation behind the element, with a blank line anywhere in the gap, is reported by RH8303 only

The only thing wrong is the place of the comment, and the RH8303 fix gives the formatter's blank line above it. So any blank line in the gap counts here: one directly below the comment, and one lower in the gap, below a directive, a comment, or a region directive. Without the documentation comment, a blank line that stands lower does not count, as the decisions about directives and comments state.

### Documentation behind the element, without a blank line, gets no fix

The rule reports next to RH8303. The fix would have to separate the comment from its declaration or move it; the RH8303 fix moves it and writes the same blank line.

### Four existing rule pages gain the blank line

A reader who copies the corrected example of RH5502, RH5504, RH6011, or RH6012 should not get the next warning. The pages of RH5501 and RH5503 stay: their correction is what their own fix writes for a list and a class on one line.

### The titles of the code fixes

They are those of visible output change 8 and follow the title of the RH5030 fix, `Insert blank line after closing brace`.

### One shared owner decides where the blank lines go

The decision where the blank lines of a header gap go moves from the formatter into one type in `Reihitsu.Core` that the formatter, the four rules, and their fixes use. A copy in the analyzers would drift from the formatter. The formatter's output changes only by the new blank lines and by visible output changes 15 and 16.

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
- **Let a blank line below a comment count** — rejected by the maintainer: the line below the element is not blank, and a region directive or a `#pragma` in the comment's place is reported.
- **Ask for every blank line the formatter writes around a region directive in the gap** — rejected by the maintainer: these blank lines belong to the region, which has rules of its own.
- **Leave a region directive below a conditional group or a restoring directive to RH5031** — rejected by the maintainer: the blank line behind the block is missing there as in front of code.
- **Do not report code behind a comment that spans several lines** — rejected by the maintainer: the code is not on the element's line.
- **Report an incomplete element, or one with a syntax error next to it** — rejected by the maintainer: the compiler reports the error first.
- **Report documentation behind the element also where a blank line stands directly below it** — rejected by the maintainer: RH8303 reports the only thing that is wrong.
- **Report it where the blank line stands only lower in the gap, without a fix** — rejected by the maintainer: once the comment is moved, the blank line behind the element is there.
- **Leave the four rule pages as they are** — rejected by the maintainer: their corrected examples would get the next warning.
- **State what is not reported as "where the formatter inserts no blank line"** — rejected: that would exempt every gap of a file the formatter leaves unchanged, such as one with a syntax error elsewhere.
- **Withhold the fix, or do not report, where the gap holds a directive, instead of a shared owner** — rejected by the maintainer: conditional using directives are common in a header.
- **Report an element with skipped text behind it where the compiler reports no error, with or without a fix** — rejected: the rule would ask for a blank line the formatter does not write.
- **Leave only the new gaps as written, and keep the blank line in the gaps the formatter already fills** — rejected: the same lines would read differently behind two parts of one header, and those gaps would keep needing two passes.
- **Keep the blank line above a comment between two using directives as it was** — rejected: the refusal would need an exception that another phase's behavior decides.
- **Reorder a using block with skipped text and repair the spacing behind it** — rejected: the directive would still move with its using directive, and a layout next to skipped text would be reasoning about a rare shape.

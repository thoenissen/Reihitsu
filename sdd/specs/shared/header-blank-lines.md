# Shared — Blank line behind a header element

| | |
|---|---|
| ID prefix | SHARED-HEADER |
| Status | Active |
| Code owners | — |
| Uses | FMT-BLANK-011, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-026, FMT-BLANK-027, FMT-BLANK-028, FMT-BREAK-007, FMT-BREAK-064, FMT-DOC-001, SHARED-BLANK-001, SHARED-BLANK-003, SHARED-BLANK-005, SHARED-COMMENT-001, SHARED-COMMENT-013, SHARED-DOC-004, SHARED-FIX-008 |

This spec covers the rules that ask for a blank line behind a part of a file's or a namespace's header: when the blank line is missing, where the diagnostic is, and what the code fix inserts. Each rule that uses this spec names its element: the last extern alias directive (RH5050), the last using directive (RH5051), the last file attribute list (RH5052), or the head of a file-scoped namespace (RH5053). The formatter's counterparts are FMT-BLANK-028, FMT-BLANK-023, FMT-BLANK-027, and FMT-BLANK-024.

In this spec, the **next element** is the element that follows the rule's element in the same compilation unit or namespace: a directive, a file attribute list, or a member, a top-level statement included. The **gap** is everything between the two. The **element's line** is the line on which the element ends, together with every comment that starts behind the element on that line, down to the last line of such a comment (SHARED-COMMENT-013).

## Non-goals

- Blank lines between two elements of one block — two extern alias directives, two using directives, or two file attribute lists.
- Code on the line of the code in front of it — RH5114, RH5119, RH5501, and RH5503 for a header element.
- Whether a comment, a documentation comment, or a region directive in the gap needs a blank line of its own — RH5020, RH8303, and RH5031.

## Requirements

### SHARED-HEADER-001 — A header element needs a blank line behind it

A rule that uses this spec MUST report its element when the `;` or the `]` that ends it stands in the text, a line break outside any comment stands between the element and the next element, and a blank line (SHARED-BLANK-001) is missing in the gap:

- **A gap without a preprocessor directive or disabled text.** The blank line is missing when the gap holds none. Its place is where FMT-BLANK-021 puts the blank line in front of a member: above the first comment of the gap that stands on its own line, and otherwise above the line on which the next element starts.
- **A gap with a preprocessor directive or disabled text.** A blank line is missing at each place at which the formatter inserts one into this gap because of FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-027, or FMT-BLANK-028: at the separation points FMT-BLANK-026 names, and above a comment on its own line directly below the element's line (FMT-BLANK-011). A blank line elsewhere in the gap does not stand in for it. A blank line is also missing above a region directive directly below the element's line (SHARED-BLANK-005).

A comment behind the element on its line MUST NOT silence the rule, and neither MUST a comment, a documentation comment, or a region directive directly below that line, whether or not another rule reports it. The rule MUST NOT report its element when nothing but the end of the file or a closing brace follows it, or when the formatter inserts no blank line into the gap.

Why: Each part of a header is about something else than the code behind it, and the maintainer decided that a blank line shows where one ends and the next begins. The rules ask for the blank lines the formatter writes behind these elements, so the code looks the same whether a user applies the fixes or formats the file, and a directive in the gap, which is common in a header, changes nothing about that. A comment or a region directive below the element can be reported by a rule of its own for the same missing blank line; a verdict that depended on that rule would change when a project turns it off.

Example — RH5051, for the last using directive, with and without comments:

```csharp
{|RH5051:using System;|}
class C;
```

```csharp
{|RH5051:using System;|} // note
// about C
class C;
```

```csharp
{|RH5051:using System;|}
/// <summary>
/// About C
/// </summary>
class C;
```

```csharp
using System;

// about C
class C;
```

The last one is not reported.

Example — a region directive directly below the element:

```csharp
{|RH5051:using System;|}
#region R

class C;

#endregion // R
```

Example — a directive in the gap: without any blank line, with one on the wrong side of the directive, and behind a conditional group:

```csharp
{|RH5051:using System;|}
#pragma warning disable CS0169
class C
{
    int _a;
}
```

```csharp
{|RH5051:using System;|}
#pragma warning disable CS0169

class C
{
    int _a;
}
```

```csharp
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
class C;
```

Example — a blank line in front of a switching directive, behind a conditional group at the end of the block, and behind a restoring directive:

```csharp
using System;

#pragma warning disable CS0169
class C
{
    int _a;
}
```

```csharp
using System;
#if NEVER
using System.Text;
#endif

class C;
```

```csharp
using System;
#pragma warning restore CS0105

class C;
```

is not reported.

Example — nothing follows the element in its scope:

```csharp
namespace N
{
    using System;
}
```

is not reported.

### SHARED-HEADER-002 — Code on the element's line is not reported

A rule that uses this spec MUST NOT report its element when no line break stands between the element and the next element.

Why: Code that shares a line is a question of the line break, not of the blank line, and SHARED-BLANK-003 draws the same boundary behind a closing brace. The formatter splits such a line (FMT-BREAK-007, FMT-BREAK-064) and then writes the blank line. For a file attribute list, RH5501 and RH5503 report the shared line; once the list has a line of its own, RH5052 reports the missing blank line.

Example:

```csharp
using System; class C;
```

is not reported by RH5051.

```csharp
[assembly: System.CLSCompliant(true)] class C;
```

is reported by RH5501, and not by RH5052.

### SHARED-HEADER-003 — The diagnostic is on the element

A rule that uses this spec MUST report one diagnostic per element, however many blank lines the gap misses, located on the element from its first to its last character: the last directive or list of its block, with its `;` or its `]`, and for a file-scoped namespace its head, from the `namespace` keyword to the `;`.

Why: The element in front of the gap is what the rule's message names, and it is there whatever stands in the gap.

Example — the four rules in one file:

```csharp
{|RH5050:extern alias X;|}
{|RH5051:using System;|}
{|RH5052:[assembly: CLSCompliant(true)]|}
{|RH5053:namespace N;|}
class C;
```

Example — the last element of a block carries the diagnostic, also over several lines:

```csharp
using System;

[assembly: CLSCompliant(true)]
{|RH5052:[module: CLSCompliant(
    true)]|}
class C;
```

### SHARED-HEADER-004 — The fix inserts the missing blank lines

The code fix MUST insert one empty line — a line break in the line ending SHARED-FIX-008 specifies, with no indentation — at each place of the gap at which SHARED-HEADER-001 says a blank line is missing, and MUST NOT remove a blank line or change any other text. A comment on the element's line stays there, with the later lines of a `///` comment (SHARED-COMMENT-013), and the empty line goes below it.

Why: The missing blank lines are the whole correction, and each place is the one at which the formatter inserts its blank line, so formatting the file afterwards moves none of them. A comment behind the element is a remark on that element; a comment on its own line introduces the code below it.

Example — RH5051:

```csharp
{|RH5051:using System;|} // note
// about C
class C;
```

```csharp
using System; // note

// about C
class C;
```

Example — RH5051, a blank line on the other side of the directive is kept:

```csharp
{|RH5051:using System;|}
#pragma warning disable CS0169

class C
{
    int _a;
}
```

```csharp
using System;

#pragma warning disable CS0169

class C
{
    int _a;
}
```

Example — RH5051, two blank lines are missing, and one application inserts both:

```csharp
{|RH5051:using System;|}
#pragma warning disable CS0169
// about C
class C
{
    int _a;
}
```

```csharp
using System;

#pragma warning disable CS0169

// about C
class C
{
    int _a;
}
```

Example — RH5051, a conditional group stays with the block above it, and a region directive gets the blank line above it:

```csharp
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
class C;
```

```csharp
using System;
#if NEVER
using System.Text;
#endif

class C;
```

```csharp
{|RH5051:using System;|}
#region R

class C;

#endregion // R
```

```csharp
using System;

#region R

class C;

#endregion // R
```

Example — RH5051, a `///` comment behind the directive that documents nothing keeps both its lines there:

```csharp
{|RH5051:using System;|} /// a
/// b
[assembly: CLSCompliant(true)]

class C;
```

```csharp
using System; /// a
/// b

[assembly: CLSCompliant(true)]

class C;
```

### SHARED-HEADER-005 — Documentation written behind the element withholds the fix

The code fix MUST NOT be offered when a documentation comment that documents the next element (SHARED-COMMENT-001, SHARED-DOC-004) starts behind the rule's element on its line. The diagnostic is still reported.

Why: The comment belongs to the code below it, but it stands on the element's line. An empty line below the comment would separate the documentation from its declaration, which RH8302 reports and the formatter does not write: it moves the comment onto a line of its own first (FMT-DOC-001). Moving a `///` comment there is the RH8303 fix, which writes the blank line above it as well, so the rule then reports nothing. Such a comment is rare, and a diagnostic without a fix is a supported end state.

Example:

```csharp
{|RH5051:using System;|} /// <summary>C</summary>
class C;
```

```csharp
{|RH5051:using System;|} /** <summary>C</summary> */
class C;
```

is reported, and no code fix is offered.

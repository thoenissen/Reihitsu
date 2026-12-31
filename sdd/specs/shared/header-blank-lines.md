# Shared — Blank line behind a header element

| | |
|---|---|
| ID prefix | SHARED-HEADER |
| Status | Active |
| Code owners | `HeaderElementGapUtilities`, `HeaderElementBlankLineAnalyzerBase`, `HeaderElementBlankLineCodeFixProviderBase` |
| Uses | FMT-BLANK-011, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-026, FMT-BLANK-027, FMT-BLANK-028, FMT-BREAK-007, FMT-BREAK-064, FMT-DOC-001, FMT-UNSUP-026, FMT-UNSUP-027, SHARED-BLANK-001, SHARED-BLANK-003, SHARED-COMMENT-001, SHARED-COMMENT-013, SHARED-DOC-004, SHARED-FIX-008, SHARED-FIX-011 |

This spec covers the rules that ask for a blank line behind a part of a file's or a namespace's header: when the blank line is missing, where the diagnostic is, and what the code fix inserts. Each rule that uses this spec names its element: the last extern alias directive (RH5050), the last using directive (RH5051), the last file attribute list (RH5052), or the head of a file-scoped namespace (RH5053). The formatter's counterparts are FMT-BLANK-028, FMT-BLANK-023, FMT-BLANK-027, and FMT-BLANK-024.

In this spec, the **next element** is the element that follows the rule's element in the same compilation unit or namespace: a directive, a file attribute list, or a member, a top-level statement included. The **gap** is everything between the two. The **element's line** is the line on which the element ends, together with every comment that starts behind the element on that line, down to the last line of such a comment (SHARED-COMMENT-013).

## Non-goals

- Blank lines between two elements of one block — two extern alias directives, two using directives, or two file attribute lists.
- Code on the line of the code in front of it — RH5114, RH5119, RH5501, and RH5503 for a header element.
- Whether a comment, a documentation comment, or a region directive in the gap needs a blank line of its own, above it or below it — RH5020, RH8303, RH5031, and RH5032.

## Requirements

### SHARED-HEADER-001 — A header element needs a blank line behind it

A rule that uses this spec MUST NOT report its element when no blank line (SHARED-BLANK-001) is missing at a place of the gap at which this requirement asks for one. When one is missing and no documentation of the next element starts on the element's line, the rule MUST report the element. The places follow from the lines of the gap, read as FMT-BLANK-026 reads them, also in a gap that holds no directive: from the element's line, which ends what stands above it, to the first line of the next element. The rule asks for a blank line

- **above what starts there** — at every separation point at which FMT-BLANK-026 puts the blank line of the element's gap (FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-027, FMT-BLANK-028), and between the element's line and a comment on its own line directly below it (FMT-BLANK-011);
- **above a region directive** — where the line directly above an active `#region` or `#endregion` ends what stands above it, as FMT-BLANK-026 states it. Behind the head of a file-scoped namespace, a line with the `#if` of a whole conditional group above it does not count, because the group belongs to the code behind it.

So there is one place in a gap without a preprocessor directive or disabled text: directly below the element's line, above the first comment that stands on its own line and otherwise above the next element. A blank line elsewhere in the gap, such as one below a comment that stands directly below the element, is not at such a place. A blank line that only a region directive needs — below it, or above it where a comment, a switching directive, or another region directive stands directly above it — is none of these places, so its absence MUST NOT make the rule report.

When documentation of the next element starts on the element's line (SHARED-COMMENT-001, SHARED-DOC-004), the rule MUST report the element when the gap holds no blank line (SHARED-BLANK-001) at all, and MUST NOT report it when the gap holds one, wherever in the gap that blank line stands: directly below the element's line, or lower, below a directive, a comment, or a region directive.

Any other comment behind the element on its line MUST NOT silence the rule, and neither MUST a comment, a documentation comment, or a region directive directly below that line, whether or not another rule reports it. The rule MUST NOT report its element when nothing but the end of the file or a closing brace follows it. SHARED-HEADER-002 and SHARED-HEADER-006 name the elements the rule does not report although the blank line is missing.

Why: Each part of a header is about something else than the code behind it, and the maintainer decided that a blank line shows where one ends and the next begins. The rules ask for blank lines the formatter writes behind these elements, so formatted code is never reported, and a directive in the gap, which is common in a header, changes nothing about that. A comment or a region directive below the element, or below a conditional group or a restoring directive that stays with the element, can be reported by a rule of its own for the same missing blank line; a verdict that depended on that rule would change when a project turns it off. The rule asks only for the blank line behind the element: a blank line that the region directive alone needs belongs to the region, which has rules of its own. Documentation of the next element behind the element is in the wrong place, which RH8303 reports for a `///` comment. Once the comment is moved to a line of its own below a blank line, the blank line behind the element is there, so where the gap holds a blank line already, the place of the comment is the only thing wrong. The maintainer decided this for a blank line anywhere in the gap, although the same gap without the documentation is reported when the blank line stands lower.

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

Example — a blank line below the comment does not stand in for the one above it:

```csharp
{|RH5051:using System;|}
// about C

class C;
```

Example — a region directive directly below the element, with and without the blank line that the directive itself needs below it:

```csharp
{|RH5051:using System;|}
#region R

class C;

#endregion // R
```

```csharp
{|RH5051:using System;|}
#region R
class C;

#endregion // R
```

```csharp
#region Usings

{|RH5051:using System;|}
#endregion // Usings

class C;
```

Example — the blank line behind the element is there, and only a region directive misses one, below it or below a comment:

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

is not reported.

Example — a region directive below a conditional group and below a restoring directive that stay with the element:

```csharp
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```

```csharp
{|RH5051:using System;|}
#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

Example — a blank line higher in the gap does not stand in for the one above the region directive:

```csharp
{|RH5051:using System;|}

#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

Example — behind the head of a file-scoped namespace, the conditional group belongs to the code behind it, so the blank line behind the head is there:

```csharp
namespace N;

#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```

is not reported by RH5053.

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

Example — documentation of the next element on the element's line, without a blank line in the gap, with one directly below that line, and with one lower in the gap:

```csharp
{|RH5051:using System;|} /// <summary>C</summary>
class C;
```

```csharp
using System; /// <summary>C</summary>

class C;
```

```csharp
using System; /// <summary>C</summary>
#pragma warning restore CS0105

class C;
```

```csharp
using System; /// <summary>C</summary>
#pragma warning disable CS0169

class C;
```

```csharp
using System; /// <summary>C</summary>
// note

class C;
```

```csharp
using System; /// <summary>C</summary>
#region R

class C;

#endregion // R
```

Only the first one is reported.

Example — nothing follows the element in its scope:

```csharp
namespace N
{
    using System;
}
```

is not reported.

### SHARED-HEADER-002 — Code on the element's line is not reported

A rule that uses this spec MUST NOT report its element when no line break stands between the element and the next element. A line break inside a comment counts as one here: when the next element starts behind a comment that spans several lines and starts on the element's line, the rule MUST report the element, and SHARED-HEADER-007 withholds its fix.

Why: Code that shares a line is a question of the line break, not of the blank line, and SHARED-BLANK-003 draws the same boundary behind a closing brace. The formatter splits such a line (FMT-BREAK-007, FMT-BREAK-064) and then writes the blank line. For a file attribute list, RH5501 and RH5503 report the shared line; once the list has a line of its own, RH5052 reports the missing blank line. Behind a comment that spans several lines, the next element does not share the element's line, and the blank line is missing as elsewhere; RH5030 draws this boundary as well.

Example:

```csharp
using System; class C;
```

is not reported by RH5051.

```csharp
[assembly: System.CLSCompliant(true)] class C;
```

is reported by RH5501, and not by RH5052.

```csharp
{|RH5051:using System;|} /* a
b */ class C;
```

is reported.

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

The code fix MUST insert one empty line — a line break in the line ending SHARED-FIX-008 specifies, with no indentation — at each place of the gap at which SHARED-HEADER-001 says a blank line is missing, and MUST NOT remove a blank line or change any other text. A comment on the element's line stays there, with the later lines of a `///` comment (SHARED-COMMENT-013), and the empty line goes below it. The fix only inserts these line breaks and lays nothing out through the formatter, so a syntax error elsewhere in the document does not withhold it (SHARED-FIX-011).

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

Example — RH5051, the fix writes only the blank line behind the element, not the one the region directive needs below it:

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

Example — RH5051, a region directive below a conditional group and below a restoring directive that stay with the element:

```csharp
{|RH5051:using System;|}
#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```

```csharp
using System;
#if NEVER
using System.Text;
#endif

#region R

class C;

#endregion // R
```

```csharp
{|RH5051:using System;|}
#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

```csharp
using System;
#pragma warning restore CS0105

#region R

class C;

#endregion // R
```

Example — RH5051, a syntax error elsewhere in the file:

```csharp
{|RH5051:using System;|}
class C
{
    int x
}
```

```csharp
using System;

class C
{
    int x
}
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

The code fix MUST NOT be offered when a documentation comment that documents the next element (SHARED-COMMENT-001, SHARED-DOC-004) starts behind the rule's element on its line. The diagnostic is still reported where SHARED-HEADER-001 asks for it.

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

### SHARED-HEADER-006 — An element at a syntax error or at text the parser skips is not reported

A rule that uses this spec MUST NOT report its element in either of these cases:

- The compiler reports a syntax error — an error it finds while parsing, not one about the meaning of the code — inside the element or in the gap behind it. So neither an element whose `;`, `]`, or `alias` keyword is missing nor one with an invalid directive between it and the next element is reported.
- The gap holds text the parser skips, as FMT-UNSUP-027 states it, wherever in the gap that text stands, whether or not the compiler reports an error about it, and wherever the compiler locates that error. The gap ends at the first token of the next element that has text of its own: a token without text that the parser fills in for a missing part does not end it, so text skipped behind such a token, in front of the first token with text, stands in the gap too.

A warning alone MUST NOT silence the rule. A syntax error anywhere else in the file, also inside the next element, MUST NOT change what is reported. For an error about something that is missing, the element it is missing from decides, not the position at which the compiler locates the error: when the next element lacks its first part, such as the name of a type, the error is inside the next element, also where the compiler locates it directly behind the `;` or the `]` of the rule's element. That error alone changes nothing; text the parser skips in the gap keeps the element from being reported, whatever the next element lacks.

Why: The compiler already reports the error, and what follows the element is not what the author will end up with; the element is reported once the error is gone. Text the parser skips belongs neither to the element nor to the next one, so nothing says on which side of it a blank line goes, and the code behind can stand on its line. The formatter refuses a file that holds such text (FMT-UNSUP-027), so it writes no blank line there that the rule could ask for, also in the rare file that compiles with it; the author removes the text first. Text the parser skips elsewhere in the file says nothing about the gap and changes nothing. An error elsewhere says nothing about the gap, and neither does one about a part the next element lacks: the compiler places it at the end of the code in front only because there is no text to place it at.

Example — the element is not complete, or the parser fills in what is missing:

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
namespace N
{
    extern X;
    class C;
}
```

is not reported.

Example — the parser skips the text between the element and the next element, or the directive there is an error:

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

is not reported.

Example — the parser skips the `using` in the gap, and the compiler locates its error at the `class` of the next element:

```csharp
[assembly: System.CLSCompliant(true)]
using class C;
```

is not reported by RH5052.

Example — the parser reads the last `;` as a declaration that lacks its type and its name, and skips the text in front of it, so that text stands in the gap, with and without a blank line above it:

```csharp
using System;
partial int x;
```

```csharp
using System;

partial int x;
```

is not reported.

Example — the parser skips the `)`. The compiler reports an error about it in the first file and gives only a warning about the unknown `#pragma` in the other two, which compile:

```csharp
using System;
)
class C;
```

```csharp
using System;
#pragma foo
)
class C;
```

```csharp
using System;
#pragma foo
) class C;
```

is not reported.

Example — the gap holds the same directive and no text the parser skips:

```csharp
{|RH5051:using System;|}
#pragma foo
class C;
```

and one in which that text stands in another gap of the file:

```csharp
{|RH5051:using System;|}
class C;
#pragma foo
)
```

Example — the error is elsewhere, and the gap holds a `#warning`, which is not an error:

```csharp
{|RH5051:using System;|}
class C
{
    int x
}
```

```csharp
{|RH5051:using System;|}
#warning W
class C;
```

Example — the next element is a broken declaration that starts with a missing type name, and the compiler locates the error about that name, "Type expected" (CS1031), directly behind the `;` of the using directive:

```csharp
{|RH5051:using System;|}
where
async
: x
class C;
```

### SHARED-HEADER-007 — Code behind a comment that spans several lines gets no fix

The code fix MUST NOT be offered when the next element starts on the last line of a comment that starts behind the rule's element on its line. The diagnostic is still reported (SHARED-HEADER-002). A comment that spans several lines and starts on a line of its own MUST NOT withhold the fix, also when the next element starts on its last line: the empty line goes above that comment.

Why: The only line break between the two stands inside the comment, so there is no line above which an empty line could go, and splitting the line is another change than this fix's. The formatter refuses the shape (FMT-UNSUP-026), and RH5104 reports the comment. Once the code stands on a line of its own, the fix is offered.

Example:

```csharp
{|RH5051:using System;|} /* a
b */ class C;
```

is reported, and no code fix is offered.

Example — the comment starts on a line of its own:

```csharp
{|RH5051:using System;|}
/* a
b */ class C;
```

```csharp
using System;

/* a
b */ class C;
```

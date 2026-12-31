# Formatter — Using directives

| | |
|---|---|
| ID prefix | FMT-USING |
| Status | Active |
| Code owners | `UsingDirectiveOrderingPhase`, `UsingDirectiveOrderingRewriter`, `UsingGrouping`, `UsingLeadingTriviaBuilder`, `UsingTrailingTriviaBuilder` |
| Uses | FMT-SPACE-046, FMT-UNSUP-002, FMT-UNSUP-005, FMT-UNSUP-026, SHARED-FIX-017, FMT-BREAK-002, SHARED-USING-001, SHARED-USING-004, SHARED-USING-007, SHARED-USING-008, SHARED-USING-009, SHARED-USING-010, SHARED-USING-011, SHARED-BLANK-001, FMT-PIPE-003, FMT-PIPE-030, FMT-BREAK-064, FMT-BLANK-007, FMT-BLANK-011, FMT-BLANK-013, FMT-BLANK-023, FMT-CLEAN-001, FMT-CLEAN-012, FMT-EOL-003, SHARED-FIX-006, SHARED-FIX-007, FMT-DOC-001, FMT-DOC-003, FMT-DOC-014, FMT-PIPE-004, FMT-PIPE-021, SHARED-COMMENT-001, FMT-DOC-015, RH5114-001 |

This spec covers what the `UsingDirectiveOrderingPhase` decides on its own: how a using block is rebuilt once its canonical order is known — blank lines between groups, one directive per line, and where header, leading, and trailing comments end up. The order itself and the safety guard are the shared policy in SHARED-USING. The code fixes of RH7201–RH7207 organize the one block they fix through `ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync`, which runs this phase alone on the block's scope (FMT-PIPE-030), so its output is also their output.

## Non-goals

- The canonical group order, the order within a group, and when a block is safe to reorder — SHARED-USING-001 to SHARED-USING-009.
- The blank line the blank-line phase inserts before a comment where none stood, also before a comment that leads a using directive, and the blank lines between the using block and the code around it (FMT-BLANK).
- The final indentation of each directive in document-level formatting (FMT-INDENT). This phase only places a split-off directive at the scope's indentation (SHARED-USING-010) and keeps the indentation at the top of a reordered block (FMT-USING-011); in the formatter's output the indentation phase decides the column, and in the output of FMT-PIPE-030 that placement is final.
- Adding, removing, or deduplicating using directives, and moving them into or out of a namespace.

## Requirements

### FMT-USING-001 — Safe blocks are rewritten into canonical order

For every using block with at least two directives that SHARED-USING-009 allows to be reordered, the formatter MUST rewrite the block into the canonical order of SHARED-USING-001 to SHARED-USING-007. Each directive MUST keep its own text; only its position and the trivia around it change.

Why: The formatter and the RH72xx code fixes must produce the order the analyzer checks, or a formatted file would still carry diagnostics. Reordering whole directives without touching their text keeps the rewrite equivalent (FMT-PIPE-003). The examples under SHARED-USING-001 to SHARED-USING-007 show the order.

### FMT-USING-002 — Exactly one blank line between groups

In a block it reorders, the formatter MUST separate two adjacent groups (SHARED-USING-004) by exactly one blank line and MUST remove every blank line between two directives of the same group, except the blank line above a comment that leads the second directive, as FMT-USING-010 states. This applies whether or not the order changed.

Why: The block's layout is derived from its groups alone, which is what SHARED-USING-008 and RH7207 require. Rebuilding it from scratch also means stray blank lines inside a group and extra blank lines between groups disappear in one pass.

Example:

```csharp
using System;
using System.Linq;



using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and a blank line inside a group is removed while one is added between groups:

```csharp
using System;

using System.Linq;
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

### FMT-USING-003 — One directive per line

The formatter MUST place every using directive that follows another using directive of its block on a line of its own. A directive that shares a line with the directive in front of it MUST get a line break before it — replacing the whitespace that separated the two — and MUST be placed at the scope's indentation (SHARED-USING-010). When the two directives belong to different groups, the blank line of FMT-USING-002 is added as well.

This requirement decides only the gap between two using directives. The line start of the block's first directive behind an extern alias directive or a file-scoped namespace's head, and of a file attribute list behind the block, is FMT-BREAK-064's, which the line-break phase applies. The output of FMT-PIPE-030 keeps both gaps as written, for two different reasons, apart from the line break that FMT-USING-013 writes in front of a comment that leads the directive taking the first position, with the blank line it keeps above that comment. The gap in front of the block is made of the trailing trivia of the token in front of the block and the first directive's leading trivia: that entry point changes nothing outside the block (FMT-PIPE-030), and the first directive's leading trivia stays at the top of the block (FMT-USING-009, FMT-USING-012). The gap behind the block is the block's ending, which the block keeps (FMT-USING-007).

Why: One directive per line is what RH5114 requires, and it is the only layout in which the group structure and the per-directive comments of this phase are well defined. The gaps at the block's edges are not part of the block this phase rebuilds, although RH5114 also checks the one in front of the block (RH5114-001).

Example:

```csharp
using System; using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

class C
{
    int x;
}
```

and across groups:

```csharp
using Microsoft.CodeAnalysis; using System;

class C
{
    int x;
}
```

```csharp
using System;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and the output of FMT-PIPE-030, which the RH7201–RH7207 code fixes write, keeps the attribute list behind the block's ending; in the formatter's output, it starts its own line (FMT-BREAK-064):

```csharp
using System.Text;
using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
using System;
using System.Text;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

### FMT-USING-004 — Unsafe blocks only get one directive per line

For a block that SHARED-USING-009 forbids to reorder, the using phase MUST keep the order of the directives, their blank lines, and all their trivia, and MUST only separate directives that share a line, as in FMT-USING-003. It MUST NOT add group-separating blank lines to such a block. This binds the using phase only: blank lines that another requirement writes inside such a block, such as those that frame a `#region` or `#endregion` between its directives (FMT-BLANK-013), are not affected.

Why: Splitting a line moves no directive across a preprocessor directive and changes nothing that is compiled, so it is safe where reordering is not. Adding blank lines between groups would only half-organize a block whose order the formatter is not allowed to fix. The requirement is scoped to the using phase because the blank-line phase runs later over the whole document and frames a region inside the block as it frames any region, so the formatter's output can hold blank lines in such a block that the using phase did not write.

Example:

```csharp
using System.Linq; using System;
#pragma warning disable CS0105
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

```csharp
using System.Linq;
using System;
#pragma warning disable CS0105
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and a block with a conditional group in front of it is unsafe as well (SHARED-USING-009), so only its shared line is split; in a build that does not define `DEBUG`:

```csharp
#if DEBUG
using System.Diagnostics;
#endif
using System.Linq; using System;

class C
{
    int x;
}
```

```csharp
#if DEBUG
using System.Diagnostics;
#endif
using System.Linq;
using System;

class C
{
    int x;
}
```

and so is a block with a directive in the trailing trivia of one of its tokens (SHARED-USING-009): the parser skips the `)` with only a warning about the unknown `#pragma`, so the file compiles, and the first directive keeps its place; the blank line behind the block is FMT-BLANK-023's:

```csharp
using S = System;
#pragma foo
) // note
using System.Text; class C;
```

```csharp
using S = System;
#pragma foo
) // note
using System.Text;

class C;
```

and no blank line separates the two groups of such a block, so both of these are left unchanged:

```csharp
using System;
#pragma foo
)
using Microsoft.Win32;

class C;
```

```csharp
using System;
#pragma foo
) using Microsoft.Win32;

class C;
```

### FMT-USING-005 — A line break inside a comment separates two neighbors of the source

The formatter MUST NOT insert a line break between two directives of the same group that were neighbors in the source when the gap between them already contains a line break, also one inside a multi-line block or documentation comment. When the reorder makes two directives neighbors that were not, no line break inside a comment counts: unless line-break trivia already stands between them, the formatter MUST write a line break behind the first directive and the comments that trail it, as FMT-UNSUP-005 states for a comment that spans several lines. Two neighbors of the source of which the second stands behind the closing `*/` of a comment that spans several lines reach this phase only from the code fixes, through `OrganizeUsingDirectivesInDocumentAsync`, which refuses no input (FMT-UNSUP-002); the formatting entry points refuse an input that holds one (FMT-UNSUP-026).

Why: Between two neighbors of the source, the second directive already starts on a later line than the first, so the layout is one directive per line in the sense RH5114 checks. Breaking the line again would split the comment's closing line from the directive the user wrote it in front of. Between two directives the reorder brings together, nobody wrote the second one behind that comment, and leaving it there would write a shape the formatter refuses.

Example:

```csharp
using System; /* first
   second */ using System.Linq;

class C
{
    int x;
}
```

is left unchanged by the phase, and so is

```csharp
using System; /** first
   second */ using System.Linq;

class C
{
    int x;
}
```

Example — `using System;` was the last directive, its comment ends the file without a final line break, and the reorder puts `using System.Linq;` behind it, so a line break stands between them; the output is that of the formatter and of the RH7201–RH7207 code fixes:

```csharp
using System.Linq;
using System; /* core
                 types */
```

```csharp
using System; /* core
                 types */
using System.Linq;
```

Example — `/** d */` documents the type, so it stays in front of the type when `using System;` moves up (FMT-USING-006), and the line break behind it stays with it; the output is that of the formatter:

```csharp
using System.Linq;
using System; /* core
                 types */ /** d */
class C
{
    int x;
}
```

```csharp
using System; /* core
                 types */
using System.Linq;

/** d */
class C
{
    int x;
}
```

The other side: in front of `namespace N;`, `/** d */` documents nothing, so it moves up with `using System;`, and its line break already separates the two directives.

### FMT-USING-006 — Trailing comments travel with their directive

A comment that trails a directive on its line MUST stay on that directive's line when the directive moves. When the moved directive is no longer the last of the block, a single-line comment it carries MUST be followed by a line break, and when it shares a line with a following directive, a block comment it carries MUST stay on its line and the line break MUST come after the comment. A documentation comment that trails a directive documents nothing in front of another directive, an attribute list, or a namespace, so it is such a comment: a `///` comment, the later lines of its run included (FMT-DOC-003), travels like a `//` comment and a `/** */` comment like a `/* */` comment (FMT-DOC-014). This holds behind the block's last directive as well, although the parser gives the comment there to the token behind the block: `using System; /// s` in front of a namespace moves up as a whole. A comment behind the last directive in front of a type is no such comment: it documents the type, so this phase leaves it in front of the type, and FMT-DOC-001 gives it a line of its own.

A documentation comment MUST NOT travel to a place where it would document a declaration (FMT-DOC-015). When the reorder makes its directive the last of the block and the comment, behind the directive, would document the type below the block (SHARED-COMMENT-001), the comment MUST get a line of its own directly above the line of its own directive, at the directive's indentation, with exactly one blank line above it when no other comment leads the directive. The conditions and the details:

- **It would document the type.** In front of a namespace or an attribute list of the file, at the end of the file, or when an ordinary comment or a directive detaches it from a later documentation comment that stays in front of the type, the comment documents nothing there and stays behind its directive. A later documentation comment that itself moves above the directive detaches nothing: what decides is what the comment would document once every such comment has moved (FMT-DOC-015). It also stays there when its directive does not end up last.
- **Only that comment.** An ordinary comment behind the directive stays behind it: `using System.Text; /* c */ /** a */` becomes `/** a */` above `using System.Text; /* c */`. Several documentation comments that would document the type each get a line of their own, in their order, also when an ordinary comment stands between them.
- **The spaces.** These concern an ordinary comment that stays behind the directive with one or more moving comments directly in front of it. The whitespace directly in front of the ordinary comment stays as written, and the whitespace in front of the moving comments goes with them. Where none stands directly in front of the ordinary comment, exactly one space MUST be left there when whitespace stands in front of at least one of those moving comments, however much it is, and this phase MUST write none otherwise: `using System.Text; /** a */// b`, with one space or with several, becomes `/** a */` above `using System.Text; // b`, and `using System.Text;/** a */// b` becomes `/** a */` above `using System.Text;// b`. The code fixes, which run no other phase (FMT-PIPE-030), leave that `// b` touching the directive; whole-document formatting then inserts the space it lacks, as for every comment that touches code (FMT-SPACE-046).
- **The blank line.** This phase writes it, so the code fixes write it too. In front of a new group it is the group's blank line (FMT-USING-002). When comments on lines of their own already lead the directive, the comment goes below them, directly above the directive's line; this phase then adds no blank line, neither between them and the comment nor above them, and FMT-USING-010 decides the one above the first of them.
- **The text.** This phase leaves the comment's text as written, and whole-document formatting changes only the end of its lines (FMT-CLEAN-012, FMT-EOL-003): above its directive it documents nothing (FMT-DOC-003).

From then on the comment leads its directive (FMT-USING-008).

Why: A trailing comment describes the directive it trails, so it moves with it. A `//` comment runs to the end of its line, so it must be closed before the next directive or it would swallow that directive. A comment that documents nothing must not become the documentation of a type by being moved: that would change the documentation the compiler reads, and the next run would move the comment again (FMT-DOC-001, FMT-PIPE-004). On a line above its directive, it still belongs to the directive it was written for; in front of the directive that followed it, it would become a remark on another namespace. The blank line sets it off from the directive above, as in front of every comment that starts its line (FMT-BLANK-011). The spaces in front of the moved comment set that comment off, so they go with it; those in front of the ordinary comment are the author's choice of where that comment stands. One space is left where only the moved comment had some, because the ordinary comment was set off from the directive and must not end up glued to it; how wide the gap was concerned the comment that is gone.

Example:

```csharp
using System.Text; // text
using System.Linq; // linq
using System;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq; // linq
using System.Text; // text

class C
{
    int x;
}
```

and a block comment stays on the line it trails:

```csharp
using System; /* note */ using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

```csharp
using System; /* note */

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

Example — documentation comments that trail directives:

```csharp
using System.Text; /// text
using System.Linq; /** linq */
using System; /** sys */ using System.IO;

namespace N;

class C
{
    int x;
}
```

```csharp
using System; /** sys */
using System.IO;
using System.Linq; /** linq */
using System.Text; /// text

namespace N;

class C
{
    int x;
}
```

Example — sorting makes `using System.Text;` the last directive, where its comment would document `C`, so the comment gets a line of its own above that directive:

```csharp
using System.Text; /// text
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/// text
using System.Text;

class C
{
    int x;
}
```

The other side — `// note` detaches the comment from the documentation of `C`, so it documents nothing behind the last directive and stays there:

```csharp
using System.Text; /// text
using System.Linq;

// note
/// <summary>
/// S
/// </summary>
class C
{
    int x;
}
```

```csharp
using System.Linq;
using System.Text; /// text

// note
/// <summary>
/// S
/// </summary>
class C
{
    int x;
}
```

Example — an ordinary comment behind the directive stays there, and a new group brings its own blank line:

```csharp
using Microsoft.Win32; /* c */ /** a */
using System.Text;
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;
using System.Text;

/** a */
using Microsoft.Win32; /* c */

class C
{
    int x;
}
```

An ordinary comment behind the documentation comment keeps one space in front of it:

```csharp
using System.Text; /** a */ // b
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int x;
}
```

The spaces in front of the documentation comment go with it, while those directly in front of the ordinary comment stay as written:

```csharp
using System.Text;    /** a */ // b
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int x;
}
```

and

```csharp
using System.Text; /** a */    // b
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
using System.Text;    // b

class C
{
    int x;
}
```

Where no space stands directly in front of the ordinary comment, the spaces in front of the documentation comment leave one:

```csharp
using System.Text;    /** a */// b
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int x;
}
```

Where no space stands in either place, whole-document formatting gives the ordinary comment the space it lacks (FMT-SPACE-046):

```csharp
using System.Text;/** a */// b
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int x;
}
```

Where `/* b */` stands between two documentation comments, both move: once `/// c` stands above the directive, `/** a */` would document `C`:

```csharp
using System.Text; /** a */ /* b */ /// c
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System.Linq;

/** a */
/// c
using System.Text; /* b */

class C
{
    int x;
}
```

A comment that already leads the directive stays above:

```csharp
using System.Linq;

// About Text
using System.Text; /// a
using System.IO;

class C
{
    int x;
}
```

```csharp
using System.IO;
using System.Linq;

// About Text
/// a
using System.Text;

class C
{
    int x;
}
```

Example — a comment behind the last directive, in front of a namespace, moves with its directive:

```csharp
using System.Text;
using System; /// s

namespace N;

class C
{
    int x;
}
```

```csharp
using System; /// s
using System.Text;

namespace N;

class C
{
    int x;
}
```

### FMT-USING-007 — The block keeps its ending

The trivia that ended the original last directive — its line break or the whitespace before the next token — MUST end the rebuilt block, whichever directive is last after the reorder. A single-line comment carried by the new last directive MUST be closed by a line break before that ending when the ending contains none. A comment that spans several lines, carried by the new last directive, MUST be closed the same way when code stands behind the block on the line of the original last directive, as FMT-UNSUP-005 states, also when a documentation comment of the type stands in front of that code, which then starts the next line with it. When the code starts a line of its own, when nothing but the end of the file stands behind the block, or when the comment starts and ends on one line, it needs none.

The one exception is the blank line of FMT-USING-010 (*Two `///` comments directly below each other*): where the last comment behind the directive that becomes the last one is a `///` comment, and the first comment that leads the token behind the block is a `///` comment on the next line, the formatter MUST write one blank line between the two, behind the ending. The other side: where the first comment behind the block is a `//` or `/** */` comment, where the block's last directive stays the last one, or where the ending already holds a blank line, the ending stays as it is.

Why: What follows the block (a blank line, a namespace, the end of the file, a closing brace) was laid out for the end of the block, not for one particular directive. Moving the ending with the directive would leave the rest of the file with a layout it never had. Code that stood on the line of the original last directive stands behind the new last one; behind a comment that spans several lines it would read as the comment's last line continued, and the next run would refuse the file. The blank line of the exception keeps the comment behind the block a comment of its own, for the reason FMT-USING-010 gives.

Example — `using System;` moves up with its `// core` comment, which gets a line break of its own, while the block's ending stays after `using System.Text;`:

```csharp
using System.Text;
using System; // core

class C
{
    int x;
}
```

```csharp
using System; // core
using System.Text;

class C
{
    int x;
}
```

and the block's ending is kept even when nothing separates it from the next declaration. This is the output of the using phase, which FMT-PIPE-030 writes; in the formatter's output, the blank-line phase then inserts a blank line behind the block (FMT-BLANK-023):

```csharp
using System.Text;
using System;
using System.Linq;
class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;
using System.Text;
class C
{
    int x;
}
```

Example — `using System.Linq; /// linq` becomes the last directive, directly above `/// n`, so a blank line keeps the two comments apart; the output is that of the formatter and of the RH7201–RH7207 code fixes:

```csharp
using System.Linq; /// linq
using System.IO;
/// n
namespace N;

class C
{
    int x;
}
```

```csharp
using System.IO;
using System.Linq; /// linq

/// n
namespace N;

class C
{
    int x;
}
```

Example — `using System.Linq;` becomes the last directive with a comment that spans several lines, and `class C` stands on the line of the original last directive, so a line break closes the comment; the output is that of the formatter:

```csharp
using System.Linq; /* queries
                      only */
using System; class C
{
    int x;
}
```

```csharp
using System;
using System.Linq; /* queries
                      only */

class C
{
    int x;
}
```

The RH7201–RH7207 code fixes write the same without the blank line and keep the space in front of `class C`, as behind a `//` comment.

### FMT-USING-008 — Leading comments travel with their directive

A comment on the lines directly above a directive that is not the block's first MUST move with that directive and stay directly above it. When the directive starts a new group, the group's blank line MUST be placed above the comment. When the directive takes the block's first position, FMT-USING-013 keeps the comment at the start of a line.

Why: A comment above a directive is written for that directive, like a trailing one. Placing the separator above the comment keeps the comment attached to its directive and the group boundary visible (SHARED-USING-008).

Example:

```csharp
using Alpha.Zeta;
// Keep with Alpha
using Alpha.Alpha;

class C
{
    int x;
}
```

```csharp
// Keep with Alpha
using Alpha.Alpha;
using Alpha.Zeta;

class C
{
    int x;
}
```

and across groups:

```csharp
using Reihitsu.Core;
// About Analysis
using Microsoft.CodeAnalysis;
using System;

class C
{
    int x;
}
```

```csharp
using System;

// About Analysis
using Microsoft.CodeAnalysis;

using Reihitsu.Core;

class C
{
    int x;
}
```

### FMT-USING-009 — The header above the first directive stays at the top

When the reorder moves the block's original first directive away from the top, the comments in its leading trivia up to and including the last blank line among them MUST stay at the top of the block, and only the comments after that blank line MUST move with the directive. When no blank line separates the comments from the directive, all of them MUST stay at the top. What counts as a blank line is SHARED-BLANK-001. Where the comments that stay at the top do not end their line, FMT-USING-013 decides whether a line break follows them. When that leading trivia holds a preprocessor directive, FMT-USING-012 applies instead.

Why: The comments above the first using of a file are most often a file header — a copyright banner or a description of the file — and do not belong to whichever using happens to be first. A blank line is the only signal that separates a header from a comment written for the directive; without it, keeping the comment in place is the conservative choice.

Example:

```csharp
// Copyright header

using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
// Copyright header

using System;
using System.Linq;

class C
{
    int x;
}
```

and a comment after the header's blank line moves with its directive:

```csharp
// Header

// About Analysis
using Microsoft.CodeAnalysis;
using System;

class C
{
    int x;
}
```

```csharp
// Header

using System;

// About Analysis
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and a line that holds only whitespace ends the header like an empty line — in the input, the line below `// Header` holds four spaces; the comment after it moves with its directive and keeps the blank line above it (FMT-USING-010), and the cleanup phase removes the four spaces (FMT-CLEAN-001):

```csharp
// Header
    
// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
// Header

using System;

// About Linq
using System.Linq;

class C
{
    int x;
}
```

while a comment directly above the first directive stays at the top:

```csharp
// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
// About Linq
using System;
using System.Linq;

class C
{
    int x;
}
```

### FMT-USING-010 — The blank line above a comment that leads a directive of the same group is kept

In a block it reorders, the formatter MUST place exactly one blank line above the first comment that leads a directive continuing the group of its predecessor when, in the source, a blank line stood directly above that comment, and MUST place none when no blank line stood there. There are two exceptions: a comment that FMT-USING-006 puts on a line of its own as the first comment of its directive, which has no line in the source and gets the blank line, and a `///` comment that the reorder puts below another one behind a token, as stated below. Every comment counts, on a line of its own or on the directive's line (SHARED-USING-011); a documentation comment behind the previous directive trails that directive and does not lead this one (SHARED-USING-008). This applies whether the directive moves or stays, and whether or not the order changed. When the directive is the block's original first directive and the comment is the first that moves with it (FMT-USING-009), the blank line that ends the header kept at the top stood directly above the comment and counts. The trivia from that comment to the directive is kept as written (FMT-USING-008).

**Two `///` comments directly below each other.** The compiler reads `///` lines directly below each other as one comment, also when the first of them stands behind code. Where the reorder puts two `///` comments below each other that did not stand so in the source, the place of the first one decides, with only whitespace and line breaks between the two:

- **Both lead the same directive, and the first starts its line: they become one comment.** Where nothing but the reorder's own layout stands between them, the formatter MUST treat them as one comment from then on in the tree (FMT-PIPE-021); this phase leaves their text as written, and no phase lays it out (FMT-DOC-003). This is a comment that FMT-USING-006 moves below the comments that lead its directive, and a header without a blank line at its end (FMT-USING-009, FMT-USING-012) above the comment that leads the new first directive. A header whose blank line the reorder keeps stays a comment of its own, also when the blank-line phase removes that line (FMT-PIPE-021).
- **The first trails another token: a blank line keeps them apart.** The formatter MUST write exactly one blank line between the two, although none stood above the second in the source. The token is the directive in front or, for the directive that takes the block's first position, the token in front of the block, such as the `;` of an extern alias directive. FMT-USING-007 states the same for the line behind the block.
- **That token is an opening brace, or both lead the same directive and the first stands behind a comment on its line, as in `/* l */ /// m`: neither.** No blank line may stand below the brace (FMT-BLANK-007, RH5022), and two comments of one directive need none, so the formatter MUST write none, and the two stay two comments, each laid out by its own line (FMT-USING-006, FMT-DOC-003, FMT-PIPE-021).

A `//`, `/* */`, or `/** */` comment on either side is always a comment of its own, so no blank line is written for it. `///` lines that already stand directly below a `///` comment behind a directive in the source are part of that comment and move with it (FMT-USING-006, FMT-DOC-003). No other phase joins or separates two `///` comments for this reason.

Why: SHARED-USING-011 accepts this blank line; removing it would make this phase undo the blank-line phase (FMT-BLANK-011) in every pass and leave the RH7201–RH7207 code fixes with an output that RH5020 reports for an ordinary comment. The phase keeps what the author wrote instead of inserting the blank line itself, so the blank line above a comment keeps one owner, the blank-line phase, which inserts it where none stood. Where none stood, the code fixes therefore leave the comment without one, and formatting their result may add it: that blank line lies between the comment and the code above, which is not what the using rules report, so SHARED-FIX-006 and the *Blank lines* bullet of SHARED-FIX-007 keep it as the author wrote it. Several blank lines become one, as at a group boundary (FMT-USING-002). Below a `///` comment behind a token, the phase cannot leave the blank line to the blank-line phase: without it, the text reads as one comment that trails that token, so the second comment would leave its directive (FMT-USING-008). Behind an opening brace that is accepted, because the line would be removed again (FMT-BLANK-007), and the code fixes would write what RH5022 reports. Two comments in front of the same directive lead it either way; the parser reads their text as one comment, so the tree holds one (FMT-PIPE-021). Joined to a comment that does not start its line, the second would keep its written column (FMT-DOC-003).

Example — the blank line stays, also when the block is reordered around it:

```csharp
using Microsoft.CodeAnalysis;
using System;

// About Linq
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;

// About Linq
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and when its directive moves:

```csharp
using Microsoft.CodeAnalysis;

// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
using System;

// About Linq
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and above a comment on the directive's line:

```csharp
using Microsoft.CodeAnalysis;
using System;

/* c */ using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;

/* c */ using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

and several blank lines become one:

```csharp
using System.Linq;
using System;



// About Text
using System.Text;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

// About Text
using System.Text;

class C
{
    int x;
}
```

and the blank line that ends a header counts for the comment that moves away from the top:

```csharp
// Header

// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
// Header

using System;

// About Linq
using System.Linq;

class C
{
    int x;
}
```

while a comment without a blank line above it in the source gets none, also when its directive moves into the middle of its group:

```csharp
using System;
using Microsoft.CodeAnalysis;
// About Linq
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;
// About Linq
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

Example — the reorder puts `/// text` directly below `/// linq`, and `/// a`, which stands behind the extern alias directive, directly above `/// io`; each pair gets a blank line. The output is that of the formatter and of the RH7201–RH7207 code fixes:

```csharp
using System.Linq; /// linq
using System.IO;
/// text
using System.Text;

namespace N;

class C
{
    int x;
}
```

```csharp
using System.IO;
using System.Linq; /// linq

/// text
using System.Text;

namespace N;

class C
{
    int x;
}
```

```csharp
extern alias A; /// a
using System.Linq;
/// io
using System.IO;

class C
{
    int x;
}
```

```csharp
extern alias A; /// a

/// io
using System.IO;
using System.Linq;

class C
{
    int x;
}
```

Example — behind the opening brace of a namespace, no blank line is written, and `/// v` is placed like the directive it leads; the output is that of the formatter and of the RH7201–RH7207 code fixes:

```csharp
namespace N
{ /// t
    using Microsoft.Win32;
    /// v
    using System.Text;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{ /// t
    /// v
    using System.Text;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

Example — the header stays at the top, above the comment that leads `using System;`, and the two become one comment, whose text stays as written because it documents nothing; the output is that of the formatter and of the RH7201–RH7207 code fixes:

```csharp
/// <summary>h
using Microsoft.Win32;
/// v</summary>
using System;

class C
{
    int x;
}
```

```csharp
/// <summary>h
/// v</summary>
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The other side — `/// text` stands directly below `/// linq` in the source, so both lines are one comment, which trails `using System.Linq;` and moves with it:

```csharp
using System.Linq; /// linq
/// text
using System.Text;
using System.IO;

namespace N;

class C
{
    int x;
}
```

```csharp
using System.IO;
using System.Linq; /// linq
/// text
using System.Text;

namespace N;

class C
{
    int x;
}
```

### FMT-USING-011 — A header changes no directive's indentation

In a block it reorders, the directive that takes the block's first position MUST start at the whitespace that stands at the start of the line on which the block's original first directive stands, kept as written. When a comment leads that directive (FMT-USING-008), its first comment MUST start at that whitespace instead, and the lines below that comment keep their own. When the original first directive moves away from the top, it MUST keep the whitespace at the start of its own line, and every comment that moves with it (FMT-USING-009) the whitespace at the start of its own line. This holds:

- whether or not comments stand above the original first directive — a header kept at the top (FMT-USING-009) changes no directive's indentation, and its own lines stay as written;
- whether or not a blank line separates those comments from the directive, so on both sides of the split FMT-USING-009 makes;
- in every scope the phase organizes — a compilation unit, a file-scoped namespace, and a namespace with a body, at any depth — also where the directives of a compilation unit or a file-scoped namespace are indented.

A directive that shared its line with its predecessor is placed as SHARED-USING-010 states.

**Where a line break starts the block.** Where FMT-USING-013 writes its line break, the block does not start at the whitespace of the line on which the original first directive stands. The first comment that leads the directive taking the first position MUST keep the whitespace at the start of its own line, and every directive that shared a line with the text in front of it in the source and starts a line in the result MUST start at the comment's whitespace, the original first directive included. A directive that started its line in the source keeps its own whitespace. Where FMT-USING-013 writes no line break, the whitespace of the original first directive's line decides, as stated above.

Why: The comments above the first directive are a header or belong to one directive (FMT-USING-009); they say nothing about where the block is indented. The same block without them is organized with every directive at the original first directive's whitespace, and the comments must not change that. The RH7201–RH7207 code fixes take this phase's output as their final layout (FMT-PIPE-030), so a directive the phase leaves in column 0 stays there in the fix's result; in a namespace with a body that is not the column the formatter gives it (SHARED-FIX-007). The whitespace is kept as written, as the fix keeps it in front of the same block without the comments (SHARED-FIX-007, *Whitespace in front of the changed code*). The whitespace of a line that starts with the text in front of the block, such as a `{` or the head of a file-scoped namespace, shows where that text is indented, not the block. Once a comment starts the block on a line of its own, that comment shows it, and the directives that had no column of their own stand below it. Where the comment stands in the formatter's column, these directives then stand in the formatter's column too. Without such a comment, the first directive stays on the line of that text, and nothing starts the block on a line of its own.

Example — the output of `OrganizeUsingDirectivesInDocumentAsync` with the namespace as scope, as the RH7203 fix passes it; the header stays at the top, and both directives stand in column 4:

```csharp
namespace N
{
    // Header
    using System.Linq;
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    // Header
    using System;
    using System.Linq;

    class C
    {
        int x;
    }
}
```

and, on the other side of the split, with a blank line below the header, the directive that takes the first position stands in column 4 below the blank line:

```csharp
namespace N
{
    // Header

    using System.Linq;
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    // Header

    using System;
    using System.Linq;

    class C
    {
        int x;
    }
}
```

and when a comment of its own leads the directive that takes the first position, that comment stands in column 4:

```csharp
namespace N
{
    // Header

    using System.Linq;
    // About System
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    // Header

    // About System
    using System;
    using System.Linq;

    class C
    {
        int x;
    }
}
```

The same holds without the header: both blocks above without `// Header` are organized with both directives in column 4. When the namespace's lines are indented with two spaces instead of four, the two spaces stay in front of `// Header`, `using System;`, and `using System.Linq;`.

In a file-scoped namespace, or a compilation unit, whose directives are indented, the directives keep that indentation as well:

```csharp
namespace N;

    // Header
    using System.Linq;
    using System;

class C
{
    int x;
}
```

```csharp
namespace N;

    // Header
    using System;
    using System.Linq;

class C
{
    int x;
}
```

Formatting the whole document then moves the comment and both directives to column 0 (FMT-INDENT); the code fixes do not.

Example — FMT-USING-013 writes its line break behind an opening brace, in the output of the RH7201–RH7207 code fixes; `using Microsoft.Win32;`, which shared the line of the `{`, takes the column of `// v`:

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

and so does `using System.IO;`, which shared the line of `using System;`:

```csharp
namespace N
{ using Microsoft.Win32;
    // v
    using System; using System.IO;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    // v
    using System;
    using System.IO;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

and behind a `;`, also when the line of the `;` is not indented:

```csharp
namespace N; using Microsoft.Win32;
    // v
    using System;

class C
{
    int x;
}
```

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

and behind the `;` of an extern alias directive:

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

The comment's column decides, also when a directive that started its line in the source stands in another one:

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

The other side — no comment leads `using System;`, so it stays behind the `{`, and `using Microsoft.Win32;` takes the whitespace of the brace's line. Formatting the whole document moves both:

```csharp
namespace N
{ using Microsoft.Win32;
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{ using System;

using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

### FMT-USING-012 — The leading trivia of a block with a directive in front stays at the top

When the leading trivia of a reordered block's original first directive holds a preprocessor directive (SHARED-USING-009) and the reorder moves that using directive away from the top, the whole leading trivia — every preprocessor directive, comment, and blank line in it — MUST stay at the top of the block, in its order, and none of it moves with the using directive. FMT-USING-009's split at the last blank line does not apply to such trivia; it applies unchanged to a leading trivia that holds no preprocessor directive. The trivia that stays at the top is the header of FMT-USING-009, so FMT-USING-010 and FMT-USING-011 treat it as they treat that header. A block whose first directive keeps its position keeps its leading trivia as written, as FMT-USING-009 states.

Why: A preprocessor directive in front of the block stands in front of every directive of the block; only because it stays at the top does a reorder move no using across it (SHARED-USING-009), so no split may carry it away with the using directive, also when it follows a header's blank line. The maintainer decided that the comments around it stay at the top as well, also a comment behind a blank line below the directive, rather than splitting the trivia once more behind the last directive: a block with a directive in front keeps its whole header together, which is one rule with no second split point.

Example — a directive behind a header's blank line stays at the top, where FMT-USING-009 alone would move it with `System.Linq`:

```csharp
// Header

#nullable enable
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
// Header

#nullable enable
using System;
using System.Linq;

class C
{
    int x;
}
```

and a blank line behind the directive stays behind it:

```csharp
#nullable enable

using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
#nullable enable

using System;
using System.Linq;

class C
{
    int x;
}
```

and a comment directly below the directive stays at the top, with no blank line added:

```csharp
#nullable enable
// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
#nullable enable
// About Linq
using System;
using System.Linq;

class C
{
    int x;
}
```

and a comment behind a blank line below the directive stays at the top as well, where FMT-USING-009 alone would move it with `System.Linq`:

```csharp
#nullable enable

// About Linq
using System.Linq;
using System;

class C
{
    int x;
}
```

```csharp
#nullable enable

// About Linq
using System;
using System.Linq;

class C
{
    int x;
}
```

Example — the formatter frames a `#region` in front of the block as any region (FMT-BLANK-013); the `#endregion` behind the block is the leading trivia of `class C` and stays where it is:

```csharp
#region Usings
using System.Linq;
using System;
#endregion

class C
{
    int x;
}
```

```csharp
#region Usings

using System;
using System.Linq;

#endregion // Usings

class C
{
    int x;
}
```

The output of FMT-PIPE-030, which the RH7201–RH7207 code fixes use, keeps the region as written: `#region Usings` directly above `using System;`, and `#endregion` directly below `using System.Linq;`.

A leading trivia without a preprocessor directive keeps FMT-USING-009's split: a comment behind the header's blank line moves with its directive, as FMT-USING-009's examples show.

### FMT-USING-013 — A comment that starts its line keeps starting it at the top of the block

When the reorder moves a directive to the block's first position, the first comment that leads it starts its line in the source, and the text that stays in front of that position does not end its line, the formatter MUST write a line break between that text and the comment, so the comment still starts its line. The comment's kind does not matter: `//`, `/* */`, `///`, or `/** */`. Where the comment ends does not matter either: when it ends on the directive's line, the directive stays behind it as written. A comment behind the directive in front does not start its line; it trails that directive and does not lead this one (SHARED-USING-008). The conditions and the details:

- **The text that stays in front** is what the first position joins: the header kept at the top (FMT-USING-009, FMT-USING-012), or, without a header, the token in front of the block with the comments that trail it. It does not end its line where the block's original first directive shared a line with it. As explanation only, that token is the `{` of a namespace or the `;` of an extern alias directive or a file-scoped namespace's head, and such a header ends in a delimited comment in front of the original first directive on its line. Where that text ends its line, no line break is missing and none is written.
- **A directive that no comment leads** stays behind that text, as the original first directive stood: the phase writes no line break there. In whole-document formatting, the line-break phase then starts the directive's line where FMT-BREAK-002 or FMT-BREAK-064 asks for it.
- **The whitespace** at the end of that text goes, so its line does not end in whitespace; a comment in that text stays on its line.
- **The blank line above the comment.** When one or more blank lines (SHARED-BLANK-001) stand directly above the comment in the source, the phase MUST write exactly one blank line above it, behind the line break, except below an opening brace. When none stands there, the phase MUST NOT write one; in whole-document formatting, the blank-line phase adds the one FMT-BLANK-011 asks for.
- **Below an opening brace.** When the comment comes to stand directly below the line of an opening brace, or below a comment that trails the brace, the phase MUST NOT write a blank line above it, whether or not the source has one there (FMT-BLANK-007).

Why: The author wrote the comment at the start of a line, for the directive below or behind it. On the line of the `{`, the `;`, or a header's comment, it reads as a remark on the namespace, the extern alias, or the header instead (FMT-USING-008). The condition is the line that is not ended, not a list of tokens, because every such text pulls the comment up in the same way. The code fixes run this phase alone (FMT-PIPE-030), so the phase has to write the line break itself and leave no whitespace in front of it. The blank line above a comment is the author's, as inside a group (FMT-USING-010): the phase keeps it, because RH5020 could otherwise report a comment that it does not report in the source, and adds none, because the blank-line phase owns that decision. Several blank lines become one, as inside a group. Where the source has none behind a `;`, RH5020 reports the comment in the output of the code fixes, as it does in the source, and formatting adds the blank line that FMT-BLANK-011 asks for. Below an opening brace, RH5022 would report the blank line.

Example — the formatter's output behind the `{` of a namespace:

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

and behind the `;` of a file-scoped namespace, where the blank line is FMT-BLANK-011's:

```csharp
namespace N; using Microsoft.Win32;
/// v
using System;

class C
{
    int x;
}
```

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

and behind the `;` of an extern alias directive:

```csharp
extern alias X; using Microsoft.Win32;
/// v
using System;

class C
{
    int x;
}
```

```csharp
extern alias X;

/// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Example — the output of the RH7201–RH7207 code fixes behind a `;`, without a blank line above the comment; FMT-USING-011 shows their output behind a `{`:

```csharp
namespace N; using Microsoft.Win32;
// v
using System;

class C
{
    int x;
}
```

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

and with one, which stays:

```csharp
namespace N; using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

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

and with several, of which one stays:

```csharp
namespace N; using Microsoft.Win32;


// v
using System;

class C
{
    int x;
}
```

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

while a blank line above the comment does not stay below a `{`:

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

Example — a comment that ends on the directive's line, in the formatter's output:

```csharp
namespace N; using Microsoft.Win32;
/** v */ using System;

class C
{
    int x;
}
```

```csharp
namespace N;

/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The code fixes write the same without the blank line, since the source has none. They change no line that holds the comment, so SHARED-FIX-017 does not withhold them:

```csharp
namespace N;
/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The comment may also start above the directive's line. The formatting entry points refuse such an input (FMT-UNSUP-026); the RH7201–RH7207 code fixes, which refuse none, write behind the `{` of a namespace:

```csharp
namespace N
{ using Microsoft.Win32;
    /* v1
       v2 */ using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    /* v1
       v2 */ using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

The other side — the comment does not start its line, so it trails `using Microsoft.Win32;` and moves with it (FMT-USING-006); the line break in front of `using System;` and the blank line are the line-break and blank-line phases':

```csharp
namespace N; using Microsoft.Win32; /* v */ using System;

class C
{
    int x;
}
```

```csharp
namespace N;

using System;

using Microsoft.Win32; /* v */

class C
{
    int x;
}
```

Example — a header's comment in front of the original first directive on its line; no code fix is offered for the inputs of this example (SHARED-FIX-017), so the output is the formatter's:

```csharp
/* h */ using Microsoft.Win32;
// v
using System;

class C
{
    int x;
}
```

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

and with a blank line above the comment, which stays:

```csharp
/* h */ using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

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

and with a comment on the directive's line:

```csharp
/* h */ using Microsoft.Win32;
/* v */ using System;

class C
{
    int x;
}
```

```csharp
/* h */
/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

and the same behind a `;`, where `/* h */` trails the `;` and stays on its line, and the blank line is FMT-BLANK-011's:

```csharp
namespace N; /* h */ using Microsoft.Win32;
/// v
using System;

class C
{
    int x;
}
```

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

and behind a `{`, where the comment behind the brace stays on the brace's line:

```csharp
namespace N
{ /* h */ using Microsoft.Win32;
    // v
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{ /* h */
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

The other side — no comment leads `using System;`, so it stays behind the header's comment:

```csharp
/* h */ using Microsoft.Win32;
using System;

class C
{
    int x;
}
```

```csharp
/* h */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

and the text in front ends its line, so the comment behind the brace stays where it is and `// v` starts its line already:

```csharp
namespace N
{ // h
    using Microsoft.Win32;
    // v
    using System;

    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{ // h
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
        int x;
    }
}
```

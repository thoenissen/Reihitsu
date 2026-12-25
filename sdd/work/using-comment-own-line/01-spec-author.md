Role: spec author
Commit: dbc42264fd3b3fa144b43fa00f0a94d0973e9b3d
Verdict: shape question

No spec, change doc, or resource text is written yet. The answers to the questions below decide whether the requirement is a principle or the issue's cases, and which requirements change.

## Changed requirements

_None yet._ The answers affect:

- FMT-USING-008 — changed by questions 1 and 4: a comment that starts its line keeps starting a line when its directive takes the block's first position.
- FMT-USING-003 and FMT-BREAK-064 — changed by questions 1 to 3: both state that the output of FMT-PIPE-030 keeps the gap in front of the block as written.
- FMT-USING-009 — changed by question 4: what stands behind the header kept at the top.
- FMT-USING-011 and SHARED-USING-010 — changed by question 2: the column of the block's lines. As written, FMT-USING-011 puts the comment at the whitespace of the `{` line, which is column 0 here.
- FMT-PIPE-030 — changed by questions 1 to 3: the line break replaces the whitespace behind the token in front of the block.

## Examples for the tests

_None yet._

## Examples checked

Nothing in the specs was changed. For the questions:

- `scripts/apply-fix.sh RH7207` on 82 fixtures, LF and CRLF, and `scripts/format.sh --force` on the same fixtures, twice. Each *Before* below is that output. The second formatter run changed nothing.
- Each formatter *After* that puts the comment on its own line: the text was written by hand and formatted with `scripts/format.sh`. The run gave the *After* shown, and a second run changed nothing.
- The code-fix *After* outputs are not built. `scripts/format.sh` turns 2A and 2B into the formatter output 1A, and 3A into the formatter output with a blank line above the comment.
- `scripts/compile-fixture.sh` on 22 of the inputs and outputs: 18 compile. The four with an extern alias report only CS0430, because no reference with that alias exists.
- `scripts/apply-fix.sh --diagnostics-only RH5020` on the outputs with the comment on its own line: reported behind the `;` of an extern alias directive and of a file-scoped namespace without a blank line above the comment (3A), not reported behind `{` or at the start of a file.

## Output questions

The four questions go into one batch. Each block below can be posted as it stands.

**1 · Formatter · a comment above a using directive that sorting moves to the front, when the first directive shares a line with the `{` or `;` in front of it**

Input 1:
```csharp
namespace N
{ using Microsoft.Win32;
    // v
    using System;

    class C
    {
    }
}
```

Input 2:
```csharp
namespace N; using Microsoft.Win32;
/// v
using System;

class C
{
}
```

Before (`main`), input 1:
```csharp
namespace N
{ // v
    using System;

    using Microsoft.Win32;

    class C
    {
    }
}
```

Before (`main`), input 2:
```csharp
namespace N; /// v

using System;

using Microsoft.Win32;

class C
{
}
```

After, A (recommended), input 1:
```csharp
namespace N
{
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
    }
}
```

After, A, input 2:
```csharp
namespace N;

/// v
using System;

using Microsoft.Win32;

class C
{
}
```

After, B: both as today.

The answer covers every kind of comment (`//`, `/* */`, `///`, `/** */`) and the complete list of tokens in front: `{`, the `;` of an extern alias directive, and the `;` of a file-scoped namespace. Behind a `;`, `//` and `/* */` comments already end on their own line today. A comment that the author wrote behind the `{`, as in `{ // h`, stays there in both options.

Why A: the author wrote the comment on its own line above its directive, and behind the `{` or `;` it reads as a remark on the namespace.

**2 · RH7201 to RH7207 code fixes · the same block behind a `{`**

Input:
```csharp
namespace N
{ using Microsoft.Win32;
    // v
    using System;

    class C
    {
    }
}
```

Before (`main`):
```csharp
namespace N
{ // v
    using System;

using Microsoft.Win32;

    class C
    {
    }
}
```

After, A (recommended): the comment gets its own line, and the directives that shared the line of the `{` take the comment's column.
```csharp
namespace N
{
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
    }
}
```

After, B: only the comment gets its own line. The moved directive stays in the column of the `{` line, as today.
```csharp
namespace N
{
    // v
    using System;

using Microsoft.Win32;

    class C
    {
    }
}
```

After, C: no fix offered; the diagnostic stays.

The other side of the boundary, unchanged in every option: without a comment above `using System;`, the fixes keep the directive behind the `{`. Only whole-document formatting moves it.
```csharp
namespace N
{ using System;

using Microsoft.Win32;

    class C
    {
    }
}
```

Why A: the fix then writes what the formatter writes, so formatting its result changes nothing in the block.

**3 · RH7201 to RH7207 code fixes · the same block behind a `;`**

Input:
```csharp
namespace N; using Microsoft.Win32;
// v
using System;

class C
{
}
```

Before (`main`):
```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
}
```

After, A (recommended): own line, without a blank line above the comment.
```csharp
namespace N;
// v
using System;

using Microsoft.Win32;

class C
{
}
```

After, B: own line, with a blank line above the comment.
```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
}
```

After, C: no fix offered; the diagnostic stays.

The answer covers the `;` of an extern alias directive too, and every kind of comment. In A, RH5020 (*Comments should be preceded by a blank line*) then reports the comment, and formatting adds the blank line.

The neighbour, unchanged in every option: when `using Microsoft.Win32;` already stands on the line below `namespace N;`, the fixes write exactly the output of A today.

Why A: the fixes then give the same output whether or not the first directive shared the line of the `;`, and they leave blank lines above comments to the author everywhere else too.

**4 · Formatter · the same comment when a comment stands in front of the first directive on its line**

Input 1:
```csharp
/* h */ using Microsoft.Win32;
// v
using System;

class C
{
}
```

Input 2:
```csharp
namespace N
{ /* h */ using Microsoft.Win32;
    // v
    using System;

    class C
    {
    }
}
```

Before (`main`), input 1:
```csharp
/* h */ // v
using System;

using Microsoft.Win32;

class C
{
}
```

Before (`main`), input 2:
```csharp
namespace N
{ /* h */ // v
    using System;

    using Microsoft.Win32;

    class C
    {
    }
}
```

After, A (recommended), input 1:
```csharp
/* h */
// v
using System;

using Microsoft.Win32;

class C
{
}
```

After, A, input 2:
```csharp
namespace N
{ /* h */
    // v
    using System;

    using Microsoft.Win32;

    class C
    {
    }
}
```

After, B: both as today.

The answer covers every kind of comment in both places, and also the `;` of an extern alias directive or a file-scoped namespace in front of `/* h */`. The code fixes are not offered for these inputs, today and in both options, because a comment stands on a line of code that they would change.

The other side of the boundary, unchanged in both options: without `// v`, the first input becomes `/* h */ using System;`.

Why A: it is the same misplacement as in question 1, a comment pulled from its own line onto the line in front of it.

## Internal choices

Proposed on the recommended answers; the full draft is written once the maintainer has answered.

- **Principle, not a list.** The requirement is stated by its cause: the first comment that leads the directive taking the first position started its line in the source, so it starts its line in the result, whatever stands in front of it on the line it would join (a token or the header kept at the top). Alternative: list the issue's three tokens. That list misses question 4.
- **Whitespace behind the token in front of the block.** The line break replaces it, so no line of the fixes' result ends in whitespace. The parser gives that whitespace to the `{` or `;`, so FMT-PIPE-030's "MUST change nothing else of the document" needs this one exception. Alternative: leave the whitespace there, which contradicts what `cleanup.md` states for this phase, that a component without a cleanup phase behind it removes such whitespace itself.
- **A blank line above the comment in the source** (`{ using B;`, blank line, `// v`, `using A;`) is not kept by this phase when the directive takes the first position. This is today's behavior for a block whose first directive starts its line, checked behind an extern alias directive and a file-scoped namespace. Alternative: keep it as FMT-USING-010 does inside a group.
- **Column 0 for the comment is not offered in question 2.** FMT-USING-011 as written would give it, with `using System;` left in column 4 below. No reading of the issue asks for that output, and A and B both change that requirement.
- **Declaring the shape unsupported is not raised.** No phase has a special case that it would delete, and `sdd/policy.md` rules out declaring a shape that deletes nothing.
- **Change doc.** Required, because FMT-USING-003 changes. The rule pages of RH7201 to RH7207 stay as they are: what is reported and how to fix it does not change.

Facts for these choices:

- Neither `src/` nor `thoenissen/Scruffy` holds a using directive behind a `{`, a `;`, or a `*/` on its line (searched with a regular expression over all `*.cs` files), so the shape is rare.
- With `// w` behind the first directive on the line of the `{`, no code fix is offered; the formatter still pulls `// v` behind the `{`, so question 1 covers it.
- The issue's text says that a second formatter run on an older head moves `/// v` back. On this head, a second run changes nothing.

## Follow-up candidates

_None._

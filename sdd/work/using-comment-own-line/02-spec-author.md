Role: spec author
Commit: 9edf9e6 (code at 0aabc44 on `main`; no source changed since)
Verdict: change doc written

The change doc is `sdd/changes/2026-12/using-comment-own-line.md`, `Status: Draft`. All four visible output changes it lists are answered (1A, 2A, 3A, 4A). Three neighbouring cases that no answer decides are under *Output questions*. They are left out of the spec and the change doc, so nothing there depends on them until they are answered.

## Changed requirements

- FMT-USING-013 — A comment above a directive keeps its own line at the top of the block — added
- FMT-USING-011 — A header changes no directive's indentation — changed: *Behind an opening brace*
- FMT-USING-003, FMT-USING-008, FMT-USING-009 — changed: they point to FMT-USING-013
- SHARED-USING-010 — changed: the exception of FMT-USING-011
- FMT-PIPE-030 — changed: the whitespace behind the token in front of the block, and the exception of FMT-USING-011
- FMT-BREAK-064, FMT-CLEAN-010 — changed: the line break of FMT-USING-013 and the whitespace it replaces
- RH7201-004 to RH7207-004 — changed: FMT-USING-013 and the one exception to "nothing outside the block"

`sdd/formatter-architecture.md` names the decision in the using phase's row. No code owner is added, so `sdd/specs/README.md` stays as it is. The rule pages stay as they are: what is reported and how to fix it does not change. No diagnostic or code-fix text changes.

## Examples for the tests

FMT-USING-013 and FMT-USING-011 (*Behind an opening brace*). FMT-USING-013 also decides the comment kinds `//`, `/* */`, `///`, and `/** */`, each behind the `{`, the `;` of an extern alias directive, and the `;` of a file-scoped namespace.

Code fixes that format the affected code: only those of RH7201 to RH7207. No code-fix provider formats a compilation unit, a namespace, or a whole document (`rg` over `src/Reihitsu.Analyzer.CodeFixes`), and the RH5114 fix does not reorder.

## Examples checked

Every `csharp` block of FMT-USING-013, the new blocks of FMT-USING-011, and every block of the change doc was extracted into its own file.

- `scripts/compile-fixture.sh`: all compile, except the extern alias input and output of FMT-USING-013, which report only CS0430, because no reference with that alias exists: parsed only.
- `scripts/format.sh --force`, twice: every expected formatter output is left unchanged. The input of each changed example gives today's output, which is the *Before* of the change doc where it lists the example. The two "other side" examples of FMT-USING-013 give the output shown today. The second run changed nothing.
- `scripts/apply-fix.sh RH7207`, LF and CRLF: the inputs of changes 2 and 3 give their *Before*. The "other side" of FMT-USING-011 gives the output shown. No fix is offered for the `/* h */` inputs. The fix outputs of the change are not built yet; they compile, and formatting them changes nothing in the block apart from the blank line behind a `;` (3A).
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` reports FMT-USING-013, which has no test yet.

## Output questions

None blocks the tests of the answered cases. Each needs its answer before a test of its own case.

**1 · RH7201 to RH7207 code fixes · an indented comment behind a `;` whose line is not indented**

Input 1:
```csharp
namespace N; using Microsoft.Win32;
    // v
    using System;

class C
{
    int x;
}
```

Input 2:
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

Before (`main`), input 1:
```csharp
namespace N; // v
    using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Before (`main`), input 2:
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

After, A (recommended), input 1: the comment keeps its column, and the directive that shared the line takes it, as behind a `{`.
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

After, A, input 2:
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

After, B, input 1: the comment and the moved directive take the column of the line that holds the `;`.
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

After, B, input 2:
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

The neighbour, unchanged in both options: when `using Microsoft.Win32;` already stands on a line of its own in column 0, the fixes write the output of B today. Whole-document formatting gives the same text for A and B.

Why A: the comment and its directive stay aligned, and one rule holds behind `{` and `;`.

For the lead: FMT-USING-011, SHARED-USING-010. The answers pull apart: the reason of 2A (what the formatter writes) gives A for input 2, the reason of 3A (the same output as the neighbour) gives B for both. As written, the unchanged part of FMT-USING-011 gives B. Answer A generalizes *Behind an opening brace* to every line break of FMT-USING-013; answer B needs no edit.

**2 · RH7201 to RH7207 code fixes · a blank line above the comment, behind a `;`**

Input:
```csharp
namespace N; using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

Before (`main`):
```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A (recommended): no blank line above the comment.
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

After, B: the author's blank line stays.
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

The answer covers the `;` of an extern alias directive too. Behind a `{`, no blank line is written in either option. The neighbour, unchanged in both options: when `using Microsoft.Win32;` already stands on the line below `namespace N;`, the fixes write the output of A today. Whole-document formatting writes the output of B in every case.

Why A: the fixes then give the same output whether or not the first directive shared the line of the `;`.

For the lead: FMT-USING-013, FMT-USING-010. The two halves of 3A's reason pull apart: "the same output as the neighbour" gives A, "blank lines above comments are left to the author" gives B. FMT-USING-013 says only that no blank line is written that the source does not have. The answer adds one sentence there.

**3 · Formatter · a comment on the directive's own line instead of above it**

Input 1:
```csharp
namespace N; using Microsoft.Win32;
/** v */ using System;

class C
{
    int x;
}
```

Input 2:
```csharp
/* h */ using Microsoft.Win32;
/* v */ using System;

class C
{
    int x;
}
```

Before (`main`), input 1:
```csharp
namespace N; /** v */

using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Before (`main`), input 2:
```csharp
/* h */ /* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A (recommended), input 1:
```csharp
namespace N;

/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A, input 2:
```csharp
/* h */
/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, B: both as today.

Input 1 stands for `/** */` behind each of the three tokens, `{` and both kinds of `;`; input 2 for every comment that can share the directive's line, `/* */` and `/** */`. The neighbour, unchanged in both options: with `/* v */` instead of `/** v */`, input 1 already gives the output of A. The code fixes are not offered for these inputs, today and in both options.

Why A: the comment started its line in front of its directive, and `/* v */` already keeps that place behind a `;` and a `{`.

For the lead: FMT-USING-013, FMT-DOC-014. FMT-DOC-014 (a documentation comment that documents nothing is laid out like an ordinary one) speaks for A in input 1; no requirement decides input 2. Answer A replaces the condition "stands on a line of its own above the directive's line in the source" of FMT-USING-013 by "starts its line in the source"; answer B needs no edit.

## Internal choices

- A requirement of its own (FMT-USING-013) for the line break, with the columns in FMT-USING-011. Alternative: extend FMT-USING-008, which would mix two decisions with different reasons.
- FMT-USING-013 states its condition by the text that does not end its line, and names the tokens only as explanation. Alternative: the list of three tokens, which misses the header's comment.
- A directive that shares the line of the comment's directive, as in `using System; using System.IO;` below `// v` behind a `{`, takes the comment's column too. This follows 2A by its reason: the formatter's output has exactly that column. To be recorded next to the answer, as an answered pattern.
- Several comments above the directive: only the first gets the line break; what follows it stays as written, a blank line between two comments included. Alternative: none that keeps FMT-USING-010's last sentence ("kept as written").

## Follow-up candidates

- The neighbour of question 1: with `using Microsoft.Win32;` on a line of its own in column 0 and `// v` and `using System;` indented by four, the RH7201 to RH7207 fixes write `// v` in column 0 above `using System;` in column 4, as FMT-USING-011 states today. It damages no code, and formatting repairs the columns. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched for it, so the shape counts as rare. A caller reaches it: the fixes themselves. An answer A to question 1 makes the two outputs differ.

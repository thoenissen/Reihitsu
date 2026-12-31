Role: spec author
Commit: 934ea20 (code as on `main` at 27e63c0)
Verdict: shape question

No spec diff and no change doc are written yet. Each question below decides which gaps, elements, or rules the requirements cover. The issue's recommendations and its rationale are treated as proposals.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Every formatter `Before`: `scripts/format.sh --force` on the input gives the output shown.
- Every formatter `After`: formatting it with today's code leaves it unchanged, apart from the line break at the end of the file, which the formatter removes. So no existing requirement works against any option.
- Every `Before` of RH5501 and RH5503: `scripts/apply-fix.sh`, LF and CRLF.
- "Not reported" by an existing rule: checked with `scripts/apply-fix.sh --diagnostics-only` for RH5020, RH5023, RH5031, RH5114, RH5501, RH5503, and RH8303, not for every rule.
- `scripts/compile-fixture.sh`: the inputs and the formatter outputs of the options compile, except as parsed only: every example with `extern alias` (CS0430, no reference with that alias) and the top-level statement (CS8805, the script compiles a library).
- What the new rules would report or fix is not built, so those options are not run.

## Output questions

The order is the order of dependence. Question 5 onwards shows a missing blank line with the span that question 5A gives.

**1 · Formatter and new rule · two file attribute lists**

Input:
```csharp
using System;
[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]
class C;
```

Before (`main`):
```csharp
using System;

[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]
class C;
```

After, A (recommended): the lists stay together, `assembly:` and `module:` lists alike. A blank line the author wrote between two lists stays, as today.
```csharp
using System;

[assembly: CLSCompliant(true)]
[module: CLSCompliant(true)]

class C;
```

After, B: every list is separated.
```csharp
using System;

[assembly: CLSCompliant(true)]

[module: CLSCompliant(true)]

class C;
```

Why A: the lists form one block, as the using directives do.

**2 · Formatter and new rule · a file attribute list in front of a namespace or a top-level statement**

Inputs:
```csharp
[assembly: System.CLSCompliant(true)]
namespace N;

class C;
```
```csharp
[assembly: System.CLSCompliant(true)]
System.Console.WriteLine();
```

Before (`main`): both unchanged.

After, A (recommended): a blank line, whatever follows the last list.
```csharp
[assembly: System.CLSCompliant(true)]

namespace N;

class C;
```
```csharp
[assembly: System.CLSCompliant(true)]

System.Console.WriteLine();
```

After, B: both unchanged; only a type declaration behind the list gets the blank line.

Why A: the blank line behind the using directives is written in front of each of these as well.

**3 · Formatter and new rule · behind the extern alias directives**

Inputs:
```csharp
extern alias X;
using System;

class C;
```
```csharp
extern alias X;
[assembly: System.CLSCompliant(true)]
class C;
```
```csharp
extern alias X;
extern alias Y;
class C;
```
```csharp
namespace N
{
    extern alias X;
    using System;

    class C;
}
```

Before (`main`): all four unchanged.

After, A (recommended): the extern alias directives are a block of their own; they stay together, and a blank line follows the last one.
```csharp
extern alias X;

using System;

class C;
```
```csharp
extern alias X;

[assembly: System.CLSCompliant(true)]

class C;
```
```csharp
extern alias X;
extern alias Y;

class C;
```
```csharp
namespace N
{
    extern alias X;

    using System;

    class C;
}
```

After, B: extern alias and using directives are one block. The first and the fourth input stay unchanged; the second and the third give the output of A.

Why A: the request was for these header parts to be separated from each other.

**4 · RH5501 · Assembly attributes must be on their own line, and RH5503 · Module attributes must be on their own line — what their fix writes**

Inputs:
```csharp
[assembly: System.CLSCompliant(true)] class C;
```
```csharp
using System; [assembly: CLSCompliant(true)] class C;
```

Before (`main`), the fix gives:
```csharp
[assembly: System.CLSCompliant(true)]
class C;
```
```csharp
using System;
[assembly: CLSCompliant(true)]
class C;
```

After, A (recommended): the fix stays as it is. The new rules then report the missing blank lines, and their own fixes write them.

After, B: the RH5501 and RH5503 fixes write the blank lines themselves.
```csharp
[assembly: System.CLSCompliant(true)]

class C;
```
```csharp
using System;

[assembly: CLSCompliant(true)]

class C;
```

Why A: each fix changes only what its own diagnostic is about, and a project that turns the new rules off gets no blank line it did not ask for. The earlier removal of this blank line from the two fixes (thoenissen/Reihitsu#726) then stays in force.

**5 · New rules · which gaps are reported, by which rule, and where**

Input:
```csharp
extern alias X;
using System;
[assembly: CLSCompliant(true)]
namespace N;
class C;
```

Before (`main`): not reported. The formatter already writes the blank lines behind `using System;` and `namespace N;`.

After, A (recommended): four rules, one for each element in front of a gap, each a warning, enabled by default, with a code fix and Fix All. The list is complete. The span is the last directive or list of its block, or the namespace declaration's line.

| New rule | Reported span in the input | Message |
|---|---|---|
| RH5050 | `extern alias X;` | Extern alias directives should be followed by a blank line |
| RH5051 | `using System;` | Using directives should be followed by a blank line |
| RH5052 | `[assembly: CLSCompliant(true)]` | Assembly and module attributes should be followed by a blank line |
| RH5053 | `namespace N;` | File-scoped namespace declarations should be followed by a blank line |

After, B: only RH5050, RH5051, and RH5052; the gap behind `namespace N;` is written by the formatter and not reported.

After, C: one rule for all four gaps, "File header elements should be followed by a blank line", with the spans of A.

If 3B is chosen, `extern alias X;` is not reported in front of a using directive; it stays reported in front of anything else.

Why A: a project can turn each one off alone, as with the rules that put these elements on lines of their own.

**6 · New rules · a comment or a region directly below the element**

Inputs:
```csharp
using System;
// about C
class C;
```
```csharp
using System;
/// <summary>
/// About C
/// </summary>
class C;
```
```csharp
using System;
#region R

class C;

#endregion // R
```

Before (`main`): one diagnostic each, on the comment or the region directive: RH5020 (Comments should be preceded by a blank line), RH8303 (Element documentation header must be preceded by blank line), and RH5031 (Region directives should be preceded by a blank line).

After, A (recommended): the new rule reports `using System;` as well, so there are two diagnostics for one missing blank line; either fix clears both.

After, B: the new rule stays silent; only the diagnostic of today is reported.

In both, the blank line goes above the comment or the region directive. A comment behind the element on its line, as in `using System; // note` directly above `class C;`, does not silence the new rule: no other rule reports that gap.

Why A: the rules for blank lines behind `break` and in front of statements also report next to a comment, and the result does not depend on another rule being turned on.

**7 · New rules · a preprocessor directive in the gap**

Input 1:
```csharp
using System;
#pragma warning disable CS0169
class C
{
    int _a;
}
```
Input 2:
```csharp
using System;
#pragma warning disable CS0169

class C
{
    int _a;
}
```
Input 3:
```csharp
using System;
#if NEVER
using System.Text;
#endif
class C;
```
Input 4:
```csharp
using System;

#pragma warning disable CS0169
class C
{
    int _a;
}
```

Before (`main`): none is reported. The formatter changes inputs 1 to 3 to the outputs below and leaves input 4 unchanged.

After, A (recommended): `using System;` is reported in inputs 1, 2, and 3, wherever the formatter writes a blank line, and the fix writes what the formatter writes. Input 4 is not reported.

Input 1:
```csharp
using System;

#pragma warning disable CS0169
class C
{
    int _a;
}
```
Input 2:
```csharp
using System;

#pragma warning disable CS0169

class C
{
    int _a;
}
```
Input 3:
```csharp
using System;
#if NEVER
using System.Text;
#endif

class C;
```

After, B: a gap that holds a preprocessor directive other than a region directive is never reported; none of the four inputs is.

After, C: such a gap is reported only when it holds no blank line at all: inputs 1 and 3 as in A, input 2 not.

Why A: the reader gets the same layout from the fix as from formatting, and conditional using directives are common in a header.

**8 · New rules · the code behind the element is on its line**

Inputs:
```csharp
using System; class C;
```
```csharp
[assembly: System.CLSCompliant(true)] class C;
```

Before (`main`): the first is not reported; the second is reported by RH5501. The formatter splits both lines.

After, A (recommended): the new rules do not report code on one line. The first input stays unreported; the second is reported by RH5501 only, and by the new rule once the list has a line of its own.

After, B: the new rules report both, the second next to RH5501, and their fix moves the class behind a blank line.
```csharp
using System;

class C;
```
```csharp
[assembly: System.CLSCompliant(true)]

class C;
```

Why A: code that shares a line is a line-break question, and the rule for the blank line behind a closing brace draws the same boundary.

**9 · Formatter and new rules · a conditional group in the gaps that are new**

Inputs, where the build does not compile the code inside the group:
```csharp
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif
class C;
```
```csharp
extern alias X;
#if NEVER
extern alias Y;
#endif
class C;
```
```csharp
extern alias X;
#if NEVER
using System.Text;
#endif
using System;

class C;
```

Before (`main`): all three unchanged.

After, A (recommended): the group stays with the block above it, as it does behind the using directives.
```csharp
[assembly: System.CLSCompliant(true)]
#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif

class C;
```
```csharp
extern alias X;
#if NEVER
extern alias Y;
#endif

class C;
```
```csharp
extern alias X;
#if NEVER
using System.Text;
#endif

using System;

class C;
```

After, B: the group is separated on both sides, as between two members.
```csharp
[assembly: System.CLSCompliant(true)]

#if NEVER
[assembly: System.Reflection.AssemblyTitle("T")]
#endif

class C;
```
```csharp
extern alias X;

#if NEVER
extern alias Y;
#endif

class C;
```
```csharp
extern alias X;

#if NEVER
using System.Text;
#endif

using System;

class C;
```

The third input exists only with 3A. The formatter does not read the code inside such a group, so A and B each hold for every group, whatever it contains.

The neighbour without a group is the same in A and B: `#pragma warning disable` gets the blank line in front of it, `#pragma warning restore` behind it.
```csharp
#pragma warning disable CS3021
[assembly: System.CLSCompliant(true)]
#pragma warning restore CS3021

class C;
```

Why A: a list or an alias inside an `#if` is part of its block, and with B the first two outputs would change with the build that is formatted. The cost of A is the third input: in a build that compiles the `using` inside the group, the blank line goes in front of the `#if` instead, because that `using` then ends the gap.

## Internal choices

- The new requirements are written per gap, next to FMT-BLANK-023 and FMT-BLANK-024, and FMT-BLANK-026 is extended to the new gaps; the alternative, one requirement for all header gaps, is rejected because each gap has its own reason. Written after the answers.
- FMT-BLANK-026 already states that directives outside a whole conditional group read the same in all its gaps, on the maintainer's recorded decision. That is taken over for the new gaps; question 9 shows it with one example, so the maintainer can object.
- What several rules share — where the blank line goes, when it is missing — goes into one `shared/` spec; the alternative, restating it in each rule's spec, is against `sdd/README.md`.

## Follow-up candidates

_None._ `using System; class C;`, which no rule reports, is already in the deferred register (`member-behind-header-element-rule.md`); question 8B would settle it.

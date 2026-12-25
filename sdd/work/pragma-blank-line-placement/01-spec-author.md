Role: spec author
Commit: 521a07f19979e7c282846f068462c6795c93040f
Verdict: shape question

The placement decides whether FMT-BLANK-026 keeps its directive run, or gives each directive the "ends" or "starts" side its own words choose. No spec or change doc is written yet.

## Changed requirements

_None yet._ On the answer: FMT-BLANK-026 changes (run paragraphs, `Why:`, two examples); FMT-BLANK-006 and FMT-BLANK-016 are checked for stale wording. A change doc is required for every option except 1C.

## Examples for the tests

_None yet._

## Examples checked

- **Before** outputs: 27 fixtures plus the inputs of questions 4 and 5, run through `scripts/format.sh --force`; the 27 were run twice, and the second run changed nothing. Where a question says "unchanged", the CLI changed at most the final line break.
- **After** outputs: every one compiles (`scripts/compile-fixture.sh`: 23 of 23). Formatting them with today's code changes only 4B and 5A, each by the one blank line the question is about.
- `#error`: a file with an active `#error` is skipped by the CLI ("syntax errors", CS1029), so no question shows it. It follows the answer for `#warning`.

## Facts for the lead

- **The issue's corpus claim is wrong.** `src/Reihitsu.Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs:768` has a documentation comment directly above the `#pragma`. That is a decided case (blank line above the comment), and no option changes it. `src/Reihitsu.Formatter/Properties/IsExternalInit.cs:6` is the same shape.
- **Corpus files that do hold the open shape**, both from a search of all `*.cs` files:
  - `thoenissen/Scruffy` (0a4f3f0), `Scruffy.Data/Entity/Migrations/20250613185417_Update86.cs:3`: `#nullable disable` between the using block and `namespace …;`, with a blank line on both sides. `ScruffyDbContextModelSnapshot.cs` and 50 `*.Designer.cs` files beside it have the same shape.
  - `CasingCodeFixProviderBase{T}.cs:827-831` holds the neighbour of question 4: `}`, `restore`, blank, `disable`, blank, documentation comment.
- By reading, not by running, no option changes any of these files: their blank lines already stand on every side an option asks for, and authored ones are kept.
- **Lost maintainer input.** The issue says the maintainer raised further options that were not recorded. The accepted change doc records one more than the issue lists, in front of every directive; it is option 1D. The lead may want to say in the message that any other option is welcome.

## Output questions

Questions 2 to 5 apply only when 1B is chosen. With 1A, 1C, or 1D they lapse and today's decided neighbours stay, except that 1D makes question 4 apply to every directive.

Requirements touched (not part of the message): FMT-BLANK-026 by all; FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 by 1; FMT-BLANK-011 by 4. Questions 4 and 5 touch recorded answers in `sdd/changes/2026-12/blank-lines-members-types.md`, *Which cases follow from it*.

**1 · Formatter · blank line next to a `#pragma` directly above a member**

Input:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822
    void O()
    {
    }
}
```

Before (`main`): unchanged. It looks wrong because two members are otherwise always separated by a blank line.

After, A — behind every directive:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822

    void N()
    {
    }
#pragma warning restore CA1822

    void O()
    {
    }
}
```

After, B (recommended) — in front of a directive that switches something for the code below, behind one that restores it, like `#if` and `#endif`:
```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822

    void O()
    {
    }
}
```

After, C: unchanged, as today.

After, D — in front of every directive:
```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }

#pragma warning restore CA1822
    void O()
    {
    }
}
```

The answer holds for all four gaps. Behind the using directives and behind `namespace N;`:

Input (Before: unchanged):
```csharp
using System;
#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130
class C
{
    Action _a;
}
```

After, A:
```csharp
using System;
#pragma warning disable IDE0130

namespace N;
#pragma warning restore IDE0130

class C
{
    Action _a;
}
```

After, B:
```csharp
using System;

#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130

class C
{
    Action _a;
}
```

After, C: unchanged.

After, D:
```csharp
using System;

#pragma warning disable IDE0130
namespace N;

#pragma warning restore IDE0130
class C
{
    Action _a;
}
```

In front of a `switch` section behind one that ends with `}` (Before: unchanged; the section behind `break;` without braces gets no blank line next to a directive under any option, as decided earlier):
```csharp
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162
            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
```

After, A:
```csharp
        switch (x)
        {
            case 1:
                {
                    break;
                }
#pragma warning disable CS0162

            case 2:
                {
                    break;
                }
#pragma warning restore CS0162

            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
```

After, B:
```csharp
        switch (x)
        {
            case 1:
                {
                    break;
                }

#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162

            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
```

After, C: unchanged.

After, D:
```csharp
        switch (x)
        {
            case 1:
                {
                    break;
                }

#pragma warning disable CS0162
            case 2:
                {
                    break;
                }

#pragma warning restore CS0162
            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
```

Several directives in a row. Input (Before: unchanged):
```csharp
class C
{
    void M()
    {
    }
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
}
```

After, A:
```csharp
class C
{
    void M()
    {
    }
#pragma warning restore CA1822
#pragma warning disable CA1801

    void N()
    {
    }
}
```

After, B:
```csharp
class C
{
    void M()
    {
    }
#pragma warning restore CA1822

#pragma warning disable CA1801
    void N()
    {
    }
}
```

After, C: unchanged.

After, D:
```csharp
class C
{
    void M()
    {
    }

#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
}
```

Blank lines the author already wrote are kept under every option, and one on the other side does not replace the missing one, as with `#if` today. So a gap written `}`, blank, `#pragma warning disable`, member gets a second blank line under A and stays as it is under B and D; a gap written `}`, `#pragma warning disable`, blank, member stays under A and gets a second one under B and D.

Two fields of one kind next to each other get no blank line around a directive under any option.

Why B: each directive stays next to the code it is about, so a `disable`/`restore` pair visibly encloses its member, and it reads like the `#if`/`#endif` layout already chosen.

**2 · Formatter · which directives count as restoring (only with 1B)**

Restoring directives, complete list: `#pragma warning restore`, `#nullable restore`, `#line default`. Every other directive counts as switching something for the code below, `#line hidden` and `#line 200 "Other.cs"` included. The open case is `#nullable enable` behind a `#nullable disable`.

Input:
```csharp
class C
{
    void M()
    {
    }
#nullable disable
    void N()
    {
    }
#nullable enable
    void O()
    {
    }
}
```

Before (`main`): unchanged.

After, A (recommended) — the list above decides, so `enable` always goes with the code below:
```csharp
class C
{
    void M()
    {
    }

#nullable disable
    void N()
    {
    }

#nullable enable
    void O()
    {
    }
}
```

After, B — `enable` behind an earlier `disable`, or `disable` behind an earlier `enable`, also counts as restoring:
```csharp
class C
{
    void M()
    {
    }

#nullable disable
    void N()
    {
    }
#nullable enable

    void O()
    {
    }
}
```

On the other side of the boundary, both options treat `#nullable restore` in place of `#nullable enable` as B shows it. For `#line`, both options give:
```csharp
class C
{
    void M()
    {
    }

#line 200 "Other.cs"
    void N()
    {
    }

#line hidden
    void O()
    {
    }
#line default

    void P()
    {
    }
}
```

Why A: the directive's own words decide, so the layout of a gap never depends on a directive elsewhere in the file.

**3 · Formatter · `#warning` directly above a member (only with 1B)**

Input:
```csharp
class C
{
    void M()
    {
    }
#warning N is slow
    void N()
    {
    }
}
```

Before (`main`): unchanged.

After, A (recommended) — with the member below:
```csharp
class C
{
    void M()
    {
    }

#warning N is slow
    void N()
    {
    }
}
```

After, B — with the code above:
```csharp
class C
{
    void M()
    {
    }
#warning N is slow

    void N()
    {
    }
}
```

`#error` follows the same answer.

Why A: such a message is normally written above the code it is about.

**4 · Formatter · a comment between `#pragma warning disable` and the member (only with 1B)**

Input:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    // about N
    void N()
    {
    }
}
```

Before (`main`), also After, C:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822

    // about N
    void N()
    {
    }
}
```

After, A (recommended) — a blank line on both sides:
```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822

    // about N
    void N()
    {
    }
}
```

After, B — only in front, as with an `#if`; this replaces the earlier answer that a comment behind such a directive gets the blank line above it:
```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    // about N
    void N()
    {
    }
}
```

The answer holds for a documentation comment too. For an `#if` directly behind the `disable`, A gives a blank line on both sides, B only the one in front of the `disable`, and C only the one in front of the `#if`, as today. The other side of the boundary stays as today: behind a `#pragma warning restore`, the blank line goes above the comment, with none in front of the `restore`. A blank line the author wrote is kept in every option.

Why A: it keeps the earlier answer, no longer glues the `disable` to the member above, and is how this repository already writes it.

**5 · Formatter · `#pragma warning restore` behind an `#endif` (only with 1B)**

Input:
```csharp
class C
{
    void M()
    {
    }
#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822
    void O()
    {
    }
}
```

Before (`main`), also After, B — the earlier answer for a `#pragma` behind an `#endif`, which was given on a `disable`:
```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif

#pragma warning restore CA1822
    void O()
    {
    }
}
```

After, A (recommended) — the `restore` stays with the code above it:
```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822

    void O()
    {
    }
}
```

After, C — on both sides:
```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif

#pragma warning restore CA1822

    void O()
    {
    }
}
```

The other side of the boundary stays as today: a `#pragma warning disable` in that place keeps the blank line behind the `#endif` and gets none behind itself. Under A, a file already formatted as "Before" keeps its blank line and gets the second one, so it looks like C.

Why A: the `restore` ends what stands above it, as the `#endif` does.

## Internal choices

- Consequences the draft would take from 1B without asking, because its reason gives one output each:
  - `disable A`, `restore B`, member, with nothing between the two directives: a blank line in front of the `disable` and one behind the `restore`.
  - Two `disable` lines or two `restore` lines in a row stay together; the blank line goes in front of the first or behind the last.
  - `#if`, `#pragma warning restore`, member: a blank line behind the `restore`, none between it and the `#if`.
  - A comment on its own line above `#pragma warning disable`: unchanged from today, blank line above the comment. Above a `#pragma warning restore`: also a blank line behind the `restore`.
  - A comment glued to the member's first token (`/* n */ void N()`): the directive is placed as without it.
  - `#pragma checksum` and any other `#pragma` form: as `disable`.
  The lead may add any of them to the message instead.
- 1A is read as filling only a gap that has no decided blank line yet, so a comment or an `#endif` above the directive keeps today's output. The alternative, a blank line behind the directive there too, would split a documentation comment from its member and contradict the recorded answer for `#endif`.
- Scope: statement gaps, sections behind `break;`, gaps behind `{` or in front of `}`, and fields of one group keep their decided placement and become non-goals of the change.

## Follow-up candidates

_None._

Role: skeptic
Commit: 1d4e0d69dea259df711858ea5efe4e89cfaeb8df
Verdict: output question

The change is worth making and the answers are carried out correctly for the shapes they show. Two shapes are written into the draft as decided although the answers read literally give another output (questions 8 and 9), and open question 7 covers a larger class than the draft says (one more input). Three corrections change no output (*Internal choices*).

## Premise

Real. The CLI and whole-document formatting reach every gap; a code fix reaches the switch-section gap (`01-spec-author.md`, `02-spec-author.md`).

- `BlankLineEditor.FindCodeStartLineIndex` returns `-1` when only `#pragma`-like and region directives stand between the two pieces of code, so `FindSeparationPoints` returns nothing and the gap stays as written.
- 65 fixtures through `scripts/format.sh --force` (one directory, two passes): `}`, `restore`, `disable`, member, and the same behind `using System;` and `namespace N;`, keep the gap as written. The second pass changes nothing.
- The issue's corpus claim is wrong, as the spec author says: `CasingCodeFixProviderBase{T}.cs:768` has a documentation comment above the `#pragma`. This changes nothing about the premise; the answers decide the placement.
- Checks on the draft: the 18 outputs of FMT-BLANK-026 compile (`scripts/compile-fixture.sh`), today's formatter leaves 17 of them as they are apart from the final line break (the 18th is the `#endif` example, as the spec author states), and `scripts/apply-fix.sh --diagnostics-only` reports nothing on them under LF and CRLF for RH5011, RH5020, RH5023, RH5028, RH5030, RH5031, RH5032, RH5034, RH8302, and RH8303.

## Mechanism and candidates

_N/A_ (behavior change). The candidates below come from the lines `ReadGapLines` returns and their kinds: last line of the code in front, `#if`, `#elif`/`#else`, `#endif`, region directive, comment, restoring directive, switching directive, disabled text and inactive directives, first line of the code behind.

Notation used below: `c`, `d` a comment on its own line; `S` a switching and `R` a restoring directive; `#if` one that stays open in the gap; `G` a whole group with disabled code.

## Breaking inputs

**The class behind question 7.** A model of the draft's text over all sequences of up to five such lines finds 347 of them unspecified by the last sentence of *Below a comment*, not two. The members share one cause: a restoring directive below a comment, with no `#endif` between the two, whose next line is a switching directive or the code behind, and which the paragraph's shape list ("one kind, or switching with restoring ones below them") does not name. The shortest are `c R S`, `c #if R`, `c S R S`, `c S #if R`, `c #if S R`, `c R S d`, `c R S #if`. Today (run, member gap), none of them has a blank line between `R` and the switching directive or code below it:

| Between `}` and the member | Blank lines today |
|---|---|
| `c R S` · `c #if R` · `c S R S` · `c #if R S` · `c #if S R` | above `c` |
| `c R S d` | above `c`, above `d` |
| `c R S #if` · `c S #if R` | above `c`, in front of the `#if` |
| `c`, `#region`, `R` (the draft specifies it as today) | above `c`, and those of the region |

**Failure classes that reach the change**

| Class | Input to cover | Existing test |
|---|---|---|
| FC-002, FC-020 — inactive directives | `#if NEVER`, `restore`, `disable`, a member, `#endif` between two members: nothing inserted inside the group. The draft's text puts a separation point between the two (*Internal choices*, 2) | none found |
| FC-003 — both sides of each boundary | restoring and switching directive in each of the four gaps; `restore` and `disable` in either order; behind `#endif`; behind `#if`; above a comment | the tests below pin today's output |
| FC-010 | every output a second time, LF and CRLF | the shared assertion of `MemberGapDirectiveBlankLineTests` |
| FC-013 | none found: the rules named under *Premise* report nothing on the new outputs | — |
| FC-031 | the summaries in `BlankLineEditor` (`IsNonConditionalDirective`, `EndsWhatStandsAbove`, `StartsWhatStandsBelow`, `FindCodeStartLineIndex`, `FindSeparationPoints`, `EnsureBlankLineAtFirstSeparationPoint`, `EnsureBlankLineAtLastSeparationPoint`) and `BlankLineMemberSpacingRewriter` describe the run or one single point | — |
| FC-032 | the code-fix tests with a directive in front of a switch section, and RH5404 | see `02-spec-author.md` |
| FC-046 | a gap with many directives below one comment: "does a comment stand above" must not be searched again per line | none found |

**Matrix *Trivia in a gap***, for `}`, directive, member, with a switching and a restoring directive each:

| Cell | Output | Existing test |
|---|---|---|
| none | in front of `S`, behind `R` | `AuthorsBlankLinesAroundDirectiveDirectlyAboveMemberAreKept`, `DirectiveDirectlyAboveSwitchSectionLeavesTheGapAsWritten`, `DirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten`, `NullableDirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten`, `DirectiveDirectlyAboveCodeLeavesTheGapAsWritten` — all pin today's output and change |
| `/* n */` on the member's line | as without it | `DirectiveAboveGluedCommentLeavesTheGapAsWritten` — changes |
| `/** d */` on the member's line | as without it | none found |
| `/* */`, also over two lines, on its own line above the directive | above the comment only | none found |
| `//` or `///` on its own line below the directive | both sides of `S`; only behind `R` | none found for `S` in front |
| `//` or `///` on its own line above the directive | above the comment only | `DirectiveBehindCommentStaysWithTheMember` (`#warning`) — unchanged |
| comment that trails the code in front (`} // x`), then the directive | as without it | none found |
| `#if` below the directive | both sides of `S` | `DirectiveFollowedByIfGetsBlankLineBehindIt` — changes |
| `G` below the directive, between members | both sides of `S`, and behind the `#endif` | none found |
| `G` above the directive | `S`: behind the `#endif`; `R`: only behind `R` | `EndIfAboveDirectiveRunBehindUsingBlockGetsTheBlankLine`, `ConditionalGroupAboveDirectiveRunKeepsItsPlacement` — `S`, unchanged; none found for `R` |
| region directive between or above | the region's own lines | `DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` — `S`, unchanged; none found for `R` |

The other matrices do not apply: no token is removed, no node type is newly handled, no comment moves, no element is picked, no type or column is read. The visitors of `BlankLineMemberSpacingRewriter` and the section rewriter do not change, so one fixture per gap covers the dispatch.

**Boundary cells that hold today and must stay**

- `#if NEVER` / `namespace A;` / `#else` / `namespace N;` / `#endif` / `class C`: the lone `#endif` behind the head is no whole group, so the blank line goes behind it. With `S` behind the `#endif` it goes between the two (as today); with `R` it goes behind `R`. None found.
- Gaps outside the four, unchanged with a directive (run): between enum members, and behind a file attribute list.
- A `const` field, a directive, a `static` field: two groups, so a member gap (FMT-BLANK-021) and placed. The last top-level statement, a directive, a type: likewise. None found for either with a directive.
- `restore` between the last member and the end of the file (`src/Reihitsu.Formatter/Properties/IsExternalInit.cs`): no code behind, no gap of this requirement.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, blank-line phase | must change |
| Other phases, precheck | not involved |
| Node-level entry points of `ReihitsuFormatter` | not involved; no prediction of a phase's result is added (question 10) |
| CLI, Playground | output changes; options, messages, exit codes stay |
| Analyzers | not involved. No rule reports these gaps; allowed by P11, and SHARED-DIAG-010 is not touched |
| Code fixes, Fix All | code must stay; the results the change doc lists change through the formatter |
| `Reihitsu.Core` | not involved; no existing helper decides restoring or switching |
| Rule pages | must stay |
| Tests | seven tests of `MemberGapDirectiveBlankLineTests` named above, and the test of the FMT-STRUCT-031 example, pin outputs that change. Tests of other projects were not run against the new behavior; a full run after the implementation has to show whether more pin the old one |

## Refuse option

Leaving the gap as written is option 1C, which the maintainer rejected. The shape is ordinary code, so withholding it as rare is not available. Declaring it unsupported would refuse files with a `#pragma` between two members, which people commonly write, and would delete no special case that a commoner shape does not need as well: `G` at the end of the using block stays supported either way. Not an option.

A simpler rule exists for the text; see *Internal choices*, 1, and question 9 (option A deletes a special case).

## Output questions

**7 (extended)** — question 7 of `02-spec-author.md` stands, with recommendation A. Add this input, because its reason ("down to the code it describes") does not say what happens when a second comment follows; without it the answer leaves the case open.

Input 3:
```csharp
class C
{
    void M()
    {
    }
    // about the directives
#pragma warning restore CA1822
#pragma warning disable CA1801
    // about N
    void N()
    {
    }
}
```

Before (`main`), also After, A (recommended):
```csharp
class C
{
    void M()
    {
    }

    // about the directives
#pragma warning restore CA1822
#pragma warning disable CA1801

    // about N
    void N()
    {
    }
}
```

After, B — also between the `restore` and the `disable`:
```csharp
class C
{
    void M()
    {
    }

    // about the directives
#pragma warning restore CA1822

#pragma warning disable CA1801

    // about N
    void N()
    {
    }
}
```

A sentence for the message: under A, a comment keeps every directive below it together, up to the next comment, `#if`, or `#endif`, and all these outputs stay as today; a region directive between the comment and the `restore` changes nothing about that.

**8 · Formatter · a directive next to a conditional group at the end of the using block, or directly behind `namespace N;`**

Answers 4A (a blank line on both sides of a `disable` with an `#if` behind it) and 5A (one behind a `restore` that follows an `#endif`), given for all four gaps, ask for blank lines here. The earlier answer keeps the group with the using block. The draft records A as following from the answers; read literally they give B.

Input 1:
```csharp
using System;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
#pragma warning restore CS0105
namespace N;
class C
{
    Action _a;
}
```

Before (`main`):
```csharp
using System;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif

#pragma warning restore CS0105
namespace N;

class C
{
    Action _a;
}
```

After, A (recommended) — the directive in front of the group stays with the using block as the group does:
```csharp
using System;
#pragma warning disable CS0105
#if NET
using System.Text;
#endif
#pragma warning restore CS0105

namespace N;

class C
{
    Action _a;
}
```

After, B — as between two members:
```csharp
using System;

#pragma warning disable CS0105

#if NET
using System.Text;
#endif
#pragma warning restore CS0105

namespace N;

class C
{
    Action _a;
}
```

Input 2:
```csharp
namespace N;
#if NET
using System.Text;
#endif
#pragma warning restore CS0105
using System;
class C
{
    Action _a;
}
```

Before (`main`), also After, A (recommended) — everything below the group stays with the code behind it:
```csharp
namespace N;

#if NET
using System.Text;
#endif
#pragma warning restore CS0105
using System;

class C
{
    Action _a;
}
```

After, B:
```csharp
namespace N;

#if NET
using System.Text;
#endif
#pragma warning restore CS0105

using System;

class C
{
    Action _a;
}
```

The same answer holds for a comment directly below a directive next to such a group. Under A, `#endif`, `#pragma warning disable CA1822`, `/// <summary>` … behind `namespace N;`, and `#pragma warning disable CS0105`, `// about the import`, `#if NET` behind `using System;`, stay together as today; under B, the comment gets a blank line above it in both, and the `disable` in the second also one in front of it.

Why A: the group stays in one piece with the using block or the code it belongs to, as already decided for the group alone.

**9 · Formatter · behind `namespace N;`, a comment below a directive that itself has a comment above it**

Between two members, behind the using block, and in front of a switch section, each comment gets its blank line. The draft keeps today's different output behind the head and derives it from answer 6A, which is about a directive directly above the code.

Input:
```csharp
namespace N;
// The entry point of the tool
#pragma warning disable CA1822
/// <summary>
/// About C
/// </summary>
class C
{
    int _a;
}
```

Before (`main`), also After, B:
```csharp
namespace N;

// The entry point of the tool
#pragma warning disable CA1822
/// <summary>
/// About C
/// </summary>
class C
{
    int _a;
}
```

After, A (recommended) — as in the other gaps:
```csharp
namespace N;

// The entry point of the tool
#pragma warning disable CA1822

/// <summary>
/// About C
/// </summary>
class C
{
    int _a;
}
```

The other side of the boundary: with `using System;` in place of `namespace N;`, `main` already writes A. With nothing below the directive but the class, only the blank line above the comment is written under both options. The answer holds for an `#if` below the directive too, and for a `restore` in place of the `disable`.

Why A: the same lines read the same in all four gaps.

If A is taken, the head's rule loses its clause "no comment on its own line … above it": *Below a comment* already gives every other output there.

## Internal choices

1. **State *Below a comment* by its cause.** "Nothing but directives of one kind, or switching directives with restoring ones below them" is a list of shapes, and the last sentence hands the rest to a question. In the terms the code decides by: *below a comment on its own line, with no `#endif` between the two, a restoring directive ends what stands above it only where the line directly below it is a comment on its own line or an `#if`, as a switching directive does.* Checked with the model over all sequences of up to five lines: it gives the draft's output wherever the draft specifies one, option A of question 7 everywhere else, and today's output for every member gap that starts with a comment and holds no whole group. Recommended if 7 is answered A; it replaces both the list and the leftover sentence. On B, the draft's list has to be restated by its cause as well.
2. **Say "active".** The definition of the two kinds, "a line ends", and "a line starts" name no build condition, so in `#if NEVER`, `#pragma warning restore CA1822`, `#pragma warning disable CA1801`, a disabled member, `#endif`, the text puts a separation point inside the group. Roslyn returns both as directives of the gap, and "next to disabled text" does not cover the place between them; nor the one between an inactive `#endif` and an inactive `#if`. Today nothing is inserted there (run), and no answer asks for it. Recommended: only active directives end or start a line. No output changes.
3. **"A whole conditional group"** is defined with "only disabled text and directives between", so a group with an active branch that holds only a comment is none, and the head's exclusion does not cover it once question 9 removes the comment clause. Recommended: define it by its `#if` and `#endif` both standing in the gap. No other gap depends on it.
4. The change doc's *Cases that follow* lists the shapes of questions 8 and 9 as decided ("A whole conditional group at the end …", "Below a comment behind the head …"). Both entries wait for the answers.

## Issue goals

- "FMT-BLANK-026 states it for `#pragma`, `#nullable`, `#line`, `#warning`, and `#error`" — keep; the draft rightly states it for every directive that is no conditional or region one, which includes them.
- "A covering test for each gap" — keep.
- "The maintainer has chosen the placement" — met by the answers, apart from 7, 8, and 9.
- Nothing to drop; none of this changes visible output.

## Architecture findings

_None._ The restoring/switching decision has one owner in the draft (FMT-BLANK-026) and one place in the code (`BlankLineEditor`).

## Follow-up candidates

_None._

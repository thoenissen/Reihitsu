Role: spec author
Commit: 9de4e3c
Verdict: shape question

Nothing in the prompt carried an intended fix or a hoped-for verdict; the issue's own "Required output" is an `agent-filed` proposal and is judged below, not followed.

The requirement lives in `sdd/specs/formatter/structural-transforms.md` (FMT-STRUCT-031), not in `cleanup.md` as the prompt says; `cleanup.md` only references it. It covers every declaration with a closing brace, not only empty types: the issue's h04 is a type with members.

## Changed requirements

None yet — the draft waits on the shape question below. Planned, on the internal choices below:

- FMT-STRUCT-031 — clarified: the semicolon stays where another build can read it differently (condition under *Internal choices*); "whatever lies between the brace and the semicolon" is narrowed by that condition, and the Why's "in any configuration" claim becomes true.
- FMT-STRUCT-017 — clarified: a semicolon FMT-STRUCT-031 keeps keeps the braces (no `class B;` followed by a second `;`).
- FMT-STRUCT-018 — clarified: the gap behind the closing brace keeps the braces exactly when FMT-STRUCT-031 keeps the semicolon.
- Depending on the answer: a new FMT-INDENT requirement (next free ID; FMT-INDENT-039 is retired and not reused) for the column of a kept semicolon, or none.

## Examples for the tests

Pending the full draft. The issue's six inputs, plus the neighbours `}⏎#if X⏎#endif⏎;` (removed) and `}⏎#if !X⏎;⏎#endif` (removed, maintainer's answer).

## Examples checked

- Question input below: `scripts/compile-fixture.sh` compiles it parsed without `X` and, with the conditions flipped to `#if !X` by hand, in the build where `X` is defined. `scripts/format.sh` on `main` gives the *Before* shown.
- `/tmp/sa/f1`, `scripts/format.sh` on `main`: `class E⏎{⏎    int _x;⏎}⏎#if !X⏎;⏎#endif` gives `…}⏎#if !X⏎#endif` (safe, the maintainer-answered shape); `class E⏎{⏎}⏎#if !X⏎;⏎#else⏎;⏎#endif` gives `class E;⏎#if !X⏎#else⏎;⏎#endif`, which breaks the build that defines `X` (it shows why the condition must look at the group behind the semicolon); `class E⏎{⏎}⏎#if X⏎;⏎#endif` gives `class E;⏎#if X⏎;⏎#endif`, which breaks the `X` build too (see *Follow-up candidates*).

## Output questions

**1 · Formatter · the column of a semicolon kept behind a type's closing brace**

When the semicolon must stay, because another build reads it as the end of different code, it stands on a line of its own behind a directive. No requirement places that line today except the general continuation rule, which indents it one level deeper than the brace (the output the original issue thoenissen/Reihitsu#1960 called wrong, since it reads like an empty statement). The issue proposes that the output equal the input.

Input (compiles with and without `X`):
```csharp
class B
{
}
#if X
class D
#endif
;

class C
{
#if X
    int _x = 1
#else
    class E
    {
    }
#endif
    ;
}
```

Before (`main`), which no longer compiles when `X` is defined:
```csharp
class B;
#if X
class D
#endif

class C
{
#if X
    int _x = 1
#else
    class E;
#endif
}
```

After, A (recommended) — the semicolon stays in the closing brace's column; the output equals the input:
```csharp
class B
{
}
#if X
class D
#endif
;

class C
{
#if X
    int _x = 1
#else
    class E
    {
    }
#endif
    ;
}
```

After, B — the semicolon stays, indented one level deeper as a continuation line:
```csharp
class B
{
}
#if X
class D
#endif
    ;

class C
{
#if X
    int _x = 1
#else
    class E
    {
    }
#endif
        ;
}
```

Neighbour on the other side of the keep boundary (already decided, unchanged under both options): `class P⏎{⏎}⏎#if X⏎#endif⏎;` gives `class P;⏎#if X⏎#endif`, and `}⏎#if !X⏎;⏎#endif` gives `}⏎#if !X⏎#endif`.

Why A: the semicolon ends whatever declaration precedes it in each build, so it belongs in that declaration's column, not one level deeper where it reads as a statement inside a block.

Inputs it needs: none beyond the above. With B no new indentation requirement is written (FMT-INDENT-034 already places it); with A a new FMT-INDENT requirement states the brace's column.

## Internal choices

- **The keep condition.** The semicolon stays when (1) the gap between the closing brace and the semicolon — the brace's trailing trivia and the semicolon's leading trivia — holds disabled text, or (2) the gap holds a conditional directive (`#elif`, `#else`, `#endif`) whose `#if` stands in front of the gap, or (3) the gap opens a conditional group that closes behind the semicolon and has an `#elif` or `#else`. A group that opens and closes in the gap without disabled text, and a one-branch group the gap opens that closes behind the semicolon, do not keep it; a directive of no group (`#pragma`) does not keep it. Cause: the semicolon may be removed only where every build that compiles it compiles it as this declaration's own token and no build compiles other code in its place; a one-branch group compiles the semicolon exactly when it compiles nothing else instead. All three are cheap syntactic checks on directive positions and trivia kinds (`sdd/policy.md`, *Special cases do not grow the source*); no `#if` condition is evaluated.
  Alternative: the issue's condition, which is SHARED-EMPTY-007's (any directive whose partner lies outside the gap). Rejected: it keeps the semicolon in `}⏎#if !X⏎;⏎#endif`, which the maintainer answered explicitly as removed (change doc `sdd/changes/2026-12/type-semicolon-removal.md`, *Decisions*, question 9), and an earlier answer is not re-asked. The issue's goal "the formatter and the fix state the condition once" is dropped for that one class; nothing visible is in question there, since the answer decides it. The empty-type fixes keep SHARED-EMPTY-007 unchanged (withholding is local and allowed to be broader).
- **Disabled text of a type with members.** `class G⏎{⏎    int _x;⏎}⏎#if X⏎;⏎#else⏎;⏎#endif` loses its `#else` semicolon today, which is safe; under condition (1) it keeps it. Telling a disabled `;` from disabled code that the semicolon terminates would mean reading disabled text, which FMT-PIPE-003 ("leave a construct unchanged when they cannot prove the rewrite equivalent") and the policy rule exclude. I treat this as following from FMT-PIPE-003, not as an output question; if the lead reads it as two readings, it can join batch 1 with "keep" recommended.
- **No change doc.** FMT-PIPE-003 and FMT-STRUCT-031's own Why ("in any configuration") already demand that no build changes meaning; the clarification states the condition under which that holds, and every output it changes is one that broke a build. The maintainer's question-9 answer was given on that safety premise, and every shape it showed stays removed. If option A adds a new FMT-INDENT requirement, I still count it as a clarification of where an existing token stands, but a new requirement with its own column rule is the lead's call: if the lead judges it new behavior, a change doc is required for it, with the answer as its decision.

## Follow-up candidates

**Formatter · an empty type converted while another build puts a semicolon behind it.** No semicolon token is removed here, so it is FMT-STRUCT-017's, outside FMT-STRUCT-031. Reached by whole-document formatting (CLI).

Input (compiles with and without `X`):
```csharp
class E
{
}
#if X
;
#endif
```

Real output on `main`:
```csharp
class E;
#if X
;
#endif
```

Why it looks wrong: the build that defines `X` reads `class E; ;` and no longer compiles (FMT-PIPE-003). Requirements: FMT-STRUCT-017, FMT-STRUCT-018, FMT-PIPE-003. Readings: A (recommended) keeps the braces when disabled text or a group with disabled text follows the closing brace before the next token, output = input; B converts as today. The same shape follows a removed semicolon under the keep condition above (`}⏎#if !X⏎;⏎#endif⏎#if X⏎;⏎#endif`), so the lead may prefer to widen this run to it instead of filing it.

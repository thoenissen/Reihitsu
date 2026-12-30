Role: skeptic
Commit: 74c9a8f
Verdict: proceed, after amending the draft (finding 1: a third way in which section braces break another build)

No prompt text pointed at an intended fix or a hoped-for verdict.

## Premise

Real. A whole-document run (CLI, `scripts/format.sh`) and every code fix that has the formatter lay out a `switch` reach it.

- `SwitchCaseBraceRewriter.SectionCarriesDirectives` reads only the leading and trailing trivia of labels and directly owned statements.
- I ran the five inputs of the change doc on `main`'s code: each output equals the doc's *before*. The four CLI inputs in a switch that a cross-section `goto` keeps unbraced (FMT-SWITCH-011) give the unbraced sections of the *after* exactly, and a second pass changes nothing. All five *after* texts compile, also with `X` and `DEBUG` defined.
- Not in the issue: today's output is also **not idempotent** for shape 2. The inserted `}` of the section separates the inner body from the `#if`, so FMT-STRUCT-003 no longer holds on the second pass. Change-doc input 4: pass 2 adds braces to `while (true)` in section 3; the same with `using (null) try { … } finally { … }` in front of `#if`. The change ends this, because both phases then refuse on the same condition.

The issue's text is right about the two shapes and too narrow about the class, see finding 1.

## Mechanism and candidates

Mechanism: section braces go in front of the first statement and behind the last one (or in front of a terminal `break`) after reading one build. They break another build when that build has other code (a) between the label's first token and the closing brace, (b) directly behind the closing brace where it continues the last statement, or (c) elsewhere in the switch block, naming a local or label that the new block now hides.

(a) and (b) are in the draft. **(c) is missing from it.** (c) has no counterpart for a statement body, which can declare neither, so "the conditions of a body hold for a section" is not complete.

### Finding 1 — condition (c), every member run

Each input compiles with and without `X`. Section 1 is braced today; result with `X` after formatting:

| Where the other build's code stands | What it names | Result with `X` |
|---|---|---|
| a later section in the group | local `int z` | CS0103 |
| a later section in the group | local `int y`, and the class has a field `y` | **compiles; `y = 2;` now writes the field: silent change of meaning** |
| a later section in the group | label (`goto again;`) | CS0159 |
| directly behind a section that ends in `return N(1);`, so still in the *same* section there | `out var z` | CS0103 |
| inside the block of an `if` in a later compiled section | `out var z` | CS0103 |
| a section in front of the declaring one | local function | CS0103 |

Example of the fourth row. The draft's sentence "a section that ends in neither statement … is braced, also with an `#if` behind it" demands this damage:

```csharp
case 1:
    if (T(out var z))
        N(3);
    return N(1);
#if X
    again: return N(z);
#endif
```

This is the issue's own subject: its title and *Required output* say a section whose braces would break another build is left as written; "two shapes" is only its list. It breaks FMT-PIPE-003 and damages user code, so it belongs in this run, not in a follow-up. FMT-SWITCH-010 needs a fourth condition, stated by the cause: the section directly declares a local (FMT-SWITCH-014's definition) or a label, and a conditional directive stands anywhere in the switch block outside the section (one inside it is refused already).

Checked and not a member: a pattern variable of the section's own label (its scope is the section, not the block); a local in a nested block; code in front of a label that has no directive of its own (`case`/`default` behind `;` or `}` starts a label in every build); a terminal `break` (a directive in front of it is the first condition).

## Breaking inputs

Classes: FC-001, FC-002, FC-003, FC-010, FC-015, FC-016, FC-020, FC-027, FC-044. *Trivia in a gap* applies (the guard inspects gaps); its comment cells must not count.

Existing pins: `SwitchCaseBraceRequirementTests.SectionWithDirectiveStaysUnbracedWhileTheOthersAreBraced` and `…WithActiveDirective…` (first condition, `#if`), `BracedSwitchSectionCommentLayoutTests.SectionWithADirectiveKeepsItsCommentsUnbraced…`. For everything below: none found.

To cover, two passes each, LF and CRLF for a few:

1. Inside a statement: block of an `if`; argument list; lambda body; one nested switch section of several (outer section unbraced, inner sections decided on their own, the inner one without a directive braced).
2. Shape 1 of the issue.
3. Inside a label: `when` clause; pattern; `#pragma` there does not count.
4. `#if` behind: `try`/`catch`; `try`/`finally`; `if` without `else`; the same behind a label (`foo: if (b) …`) and behind `while`/`using`; a comment between the last token and the `#if`; the last section, where the `#if` leads the switch's `}`.
5. Other side: `#pragma` behind a `try`; `if` with `else`; terminal `break`; `#else`/`#endif` of a group that starts in front; an `#if` directly behind such an `#endif` counts.
6. Each group also parsed with its symbol defined, as a code fix's host can do: `finally` then belongs to the `try`, and the directive is inside the section.
7. Idempotency of change-doc input 4 (fails today).
8. If finding 1 is taken: the six rows above; other side: no declaration, `#pragma` instead of `#if`, a local in a nested block, no directive in the switch block; the other sections still braced.
9. RH5205, change-doc input 5.

No test or spec example I found becomes stale, also not under finding 1: I scanned every `switch (` with a conditional directive in `tests/` and `sdd/`; none with a braced output holds a nested directive or a declaration in a section that braces are added to.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `SwitchCaseBracePhase` | must change |
| Formatter, `ControlFlowBraceTransform` | output must stay; can give its two checks to a shared helper |
| `Reihitsu.Core` | must stay; `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary` already answers "inside" |
| Code fixes | no code change; results change through the formatter only |
| Analyzers, rule docs, Fix All | not involved |
| `FMT-SWITCH-010`, change doc | must change (finding 1) |
| `sdd/formatter-architecture.md` line 28 | must change if the guard is renamed or gains neighbours |
| Tests | formatter regression; one code-fix case |

## Refuse option

The change is the refuse option: leave the section as written. It costs one condition per cause and no new type.

- **Declare it unsupported** (spec author's option C; an `#if` inside or behind an unbraced section): not available under `sdd/policy.md`, "a shape that deletes nothing is not declared"; it deletes no special case that exists. It would refuse files with an ordinary `#if DEBUG` in a switch, and the maintainer declined the same for bodies (`brace-embedded-statements.md`, *Alternatives considered*).
- **Narrower for (c)**, search the uncompiled text for the name: rejected, it models another build from text (FC-044).
- **Wider for (c)**, leave the whole switch unbraced as FMT-SWITCH-014 does: refuses sections that no other build can break.

Frequency: no `switch` in this repository's `src/` holds a conditional directive. `thoenissen/Scruffy` is not in the sandbox and was not searched. Sections that already have braces keep them, so formatted code does not change.

## Output questions

Both questions are written out in `01-spec-author.md`; I confirm their inputs and *before* outputs.

1. **`#if` inside or directly behind a section** — recommend A. In my reading it is resolved: the recorded decision "What cannot be formatted safely is not formatted" (`brace-embedded-statements.md`) holds "for every owner", says a further shape of this kind needs no question of its own, and accepts bodies where braces would do no harm. Its reason gives exactly one output here. If it is asked anyway, drop option C.
2. **A local or label another build uses elsewhere in the switch** — recommend A, inside this run. The same decision covers it: only the declaring section's braces can break the other build, so only that section stays unbraced. If it is asked, correct the text: the damage is not only a compile error (field case), and the using code can also stand directly behind the same section.

Whichever way they are resolved, the change doc must list the output of 2 and the lead records the answer the cases follow.

## Internal choices

- One requirement with four conditions, not a new ID: one cause, one reason. Agree with the spec author.
- FMT-SWITCH-010 should reuse FMT-SWITCH-014's "declared directly" instead of a second list.
- Change doc, *Decisions*, "The conditions of a body hold for a section": add that a section, unlike a body, shares its scope with the rest of the switch.
- Change doc, *Why* or *Visible output changes* 4: mention that a second pass changed the output before.

## Issue goals

- "Done when: a section that a conditional directive reaches in either way" — widen to the cause (finding 1). Visible, covered as stated above.
- "These blocks show the point, not verified output": the `break` and `N(2);` of shape 1 are re-indented; the change doc shows the real output. Nothing else to change.

## Architecture findings

`ControlFlowBraceTransform.EndsInContinuableStatement` and `IsFollowedByIfDirective` are private and decide exactly what the third condition needs. A copy in `SwitchCaseBraceRewriter` would be a second owner of FMT-STRUCT-003's rule (FC-015), and the two phases must agree for idempotency (premise, last bullet). Recommend one shared helper beside `ReihitsuFormatterHelpers.StartsConditionalGroup`, which is shared already; small, no new type.

## Follow-up candidates

_None._ Finding 1 only becomes one if the lead keeps it out: it damages user code, no corpus hit in `src`.

Role: spec author
Commit: b5977a1 (derived from 50b7ae2's `sdd/specs/formatter/line-breaks.md`)
Verdict: text written

No intended behavior changes, so no change doc. The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## What was done

`sdd/specs/formatter/line-breaks.md` (64 requirements) was split mechanically, by a script, into six specs that share the prefix FMT-BREAK. Every requirement block (from its `###` heading to the next one) is byte-identical to the original. The script checked that: all 64 IDs, each in exactly one file, each block equal to the original. Within each file the requirements keep their original relative order.

| File | Requirements | Code owners |
|---|---|---|
| `line-breaks.md` (core) | 001, 029, 030, 031, 044, 063 | `LineBreakPhase`, `BracePlacer`, `TokenGapNormalizer`, `LineBreakDetection`, `LineBreakTriviaUtilities` |
| `line-breaks-statements.md` | 002–006, 008, 028, 033–036 | `LineBreakBlockRewriter`, `LineBreakContainedBlockRewriter`, `SwitchCaseWhenLineBreakRewriter` |
| `line-breaks-declarations.md` | 007, 010, 023, 037, 055, 064 | `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter` |
| `line-breaks-attributes-accessors.md` | 024–027, 032 | `PropertyLayoutLineBreakRewriter`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`, `AccessorListLayout` |
| `line-breaks-lists-expressions.md` | 011–022, 038, 042, 043, 045, 046, 047, 058, 060, 061, 062 | `LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`, `ListElementInteriorJoinRewriter`, `ListElementInteriorUtilities`, `PatternLineStartUtilities`, `LineBreakListRewriter`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter` |
| `line-breaks-joins.md` | 009, 039, 040, 041, 048–054, 056, 057, 059 | `DeclarationSemicolonLineBreakRewriter`, `AttachedPartLineStartRewriter`, `AttachedPartGapUtilities`, `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities` |

The `Uses` row of each file was computed from its own text, excluding the non-goals and FMT-BREAK IDs (same prefix, so the check skips them). The union of the six rows equals the original `Uses` row exactly.

### Placements that depart from the issue's table

The rule: a requirement goes to the file that owns the type implementing it, found by where the source names the ID.

- FMT-BREAK-039, -040, -059: moved from lists-expressions to **joins**. `AttachedPartLineStartRewriter` (a joins owner) implements all three, and each is a join onto the line in front.
- FMT-BREAK-060 (switch-expression arms): moved from statements to **lists-expressions**. It is implemented in `LineBreakInitializerRewriter` and is about an expression.
- FMT-BREAK-020 (split member names / attached parts in chains): moved from joins to **lists-expressions**. It is implemented in `ChainLineBreakRewriter` and sits next to FMT-BREAK-019.
- FMT-BREAK-042 (first base type joins the colon): moved from declarations to **lists-expressions**. `LineBreakListRewriter` implements it, and that type also owns the base list.
- FMT-BREAK-045 (lambda return type joins its parameter list): moved from joins to **lists-expressions**. It is implemented in `LineBreakListRewriter`.
- FMT-BREAK-063 stays in **core** as the issue proposes, even though `LineBreakListRewriter` implements it. Its text is a cross-cutting rule for every join of the phase, and many requirements in other areas refer to it.

### Non-goals

- The core keeps the first four bullets unchanged: indentation, blank lines, FMT-STRUCT/FMT-SWITCH, and line length.
- The old bullet "Unbraced embedded statements, enum member lists, and tuple expressions keep the line breaks the author wrote…" was split three ways:
  - statements: unbraced embedded statements;
  - declarations: enum member lists;
  - lists-expressions: tuple expressions, with the closing-parenthesis clause.
- The switch-expression-arm bullet is unchanged and went to lists-expressions, next to FMT-BREAK-060.
- Each area spec opens its non-goals with a bullet pointing to the core's non-goals.

### Intros

- The core intro (line 10) is unchanged. A new paragraph after it lists the five area specs with links. It also says that the six together are the spec of the phase, so "this spec" in a requirement (for example FMT-BREAK-044) means all six, and that the core's non-goals hold for every area spec.
- Each area spec has a one-sentence intro naming its area and pointing to `line-breaks.md`.

### References updated

- `sdd/specs/README.md`: the one `line-breaks.md` row became six rows, each with its own code owners.
- `sdd/specs/formatter/pipeline.md`: in the phase table, row 6 still links `line-breaks.md` and now also lists the five area specs.
- `sdd/README.md`, *Requirement IDs*: one new bullet. Specs that divide one phase by area share the phase's prefix; a new requirement takes the next free number across all of them; a requirement keeps its ID when it moves between them.
- Not changed:
  - `sdd/specs/formatter/horizontal-spacing.md` non-goal link to `line-breaks.md`: it still resolves, and the core now indexes the area specs.
  - Change docs `sdd/changes/2026-11/list-wrap-by-elements.md` and `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md`, which name `line-breaks.md`: change docs are history and are not edited (`sdd/README.md`).
- No anchor links (`#fmt-break-…`) exist anywhere, so no links broke.
- `sdd/specs/requirement-ids.txt` and all test `[Requirement]` tags are unchanged. No check required otherwise.

## Checks

- `scripts/lane-check.sh docs --head worktree` (new files staged):
  - `TEXT-ONLY PROOF: PASS — base=50b7ae2 head=worktree — 10 changed file(s) (10 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
  - `LANE CHECK: confirmed — claimed docs, diff needs docs`
- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   295, Skipped:     0, Total:   295, Duration: 34 s - Reihitsu.ArchitectureTests.dll (net11.0)`

## Changed requirements

None. All 64 FMT-BREAK requirements moved unchanged; none were added, changed, retired, or clarified.

## Examples for the tests

_None_: no requirement changed, so no tests need to be derived.

## Examples checked

_None_: no example changed. Every requirement block, examples included, is byte-identical to the original.

## Output questions

_None._

## Internal choices

- Placement by implementing type where it differs from the issue's table (listed above). The alternative was the issue's table as written. With it, edits to `AttachedPartLineStartRewriter`, `LineBreakListRewriter`, `ChainLineBreakRewriter`, and `LineBreakInitializerRewriter` would land in two files, which defeats the split's purpose.
- Added `ArrayInitializerBraceLineBreakRewriter` as a code owner of `line-breaks-lists-expressions.md`. It implements FMT-BREAK-046 (its summary names the ID), yet the old header did not list it. `sdd/README.md` says a type whose behavior a spec specifies belongs to that spec. The alternative was to keep the header list exactly as it was and file a follow-up.
- Split the shared "keep the author's line breaks" non-goal bullet by area. The alternative was to keep it whole in the core, which would leave a shared bullet that every area run edits.
- Added the shared-prefix bullet to `sdd/README.md`. The alternative was to leave unstated how the "next free number" works when several files share a prefix.

## Follow-up candidates

_None._

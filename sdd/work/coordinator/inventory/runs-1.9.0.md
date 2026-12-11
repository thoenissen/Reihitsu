# Runs of 1.9.0 (milestone 17) — run plan

Planned 2026-12-11 against `origin/main` `962b68507`, after the maintainer answered the question round of `survey-1.9.0.md` (answers 1A with the field exception, 2A, 3A, 4A, 5A, 6A, 7A, 8B with the brace-indent correction). Every decision is posted on its issue. Rules: at most three issues per run, one mechanism, one lane (`squad/several-issues.md`). "Shares" names the spec files and phases a run edits; `sdd/specs/requirement-ids.txt` is ignored.

New issues filed from the survey: #2227 (setting), #2228 (wrap engine: chains, argument and parameter lists), #2229 (operators, `? :`, `or` / `and`), #2230 (collections, initializers, property patterns, tuples, base lists), #2231 (tooling: accepted gaps in `trivia-free.sh`). #2176 stays open as their umbrella; the coordinator closes it when R7c merges. The blank line between braced switch sections joined #2177 by comment (no issue of its own). The Q8 brace-indent defect was **not** filed: the CLI built from `962b68507` already indents a braced `return`-only section four columns under its label (output on #1659), so the question's Before example was wrong, not the formatter. #1928 is closed.

## Runs

| Run | Issues | Lane | Mechanism / shares | Predecessors | Change doc |
|---|---|---|---|---|---|
| R1 | #2180 | bug-fix | `LineBreakPhase` (using directive + file attribute list, stacked `using` statements), the space behind `)` of a stacked `using`, its indentation; `line-breaks.md`, `indentation.md`, possibly `horizontal-spacing.md` | — (start now) | no (bug fix against stated requirements) |
| R2 | #2177 #2065 | behavior-change | `BlankLinePhase`: blank line behind the using block, behind a file-scoped namespace, between types, between members (no blank line between two fields, an authored one between undocumented fields removed), between switch sections when the first ends with `}`; `blank-lines.md` | — (start now) | **yes** — replaces the `blank-lines.md` non-goal (blank lines between members) |
| R3 | #1440 #2179 #2153 | behavior-change | `HorizontalSpacingPhase` / `SpacingPolicy`: Q6 rows a, b, d, e, f plus #1440's decided remainder (initializer braces, `arr[0]`, `typeof(`, `::`); `horizontal-spacing.md` | — (start now; rebase on R1 if R1 touched `horizontal-spacing.md`) | **yes** — replaces the `horizontal-spacing.md` non-goals (`when`, the uncovered pairs) |
| R4 | #1559, #1550 (spacing part, `Refs`) | behavior-change | `HorizontalSpacingPhase`: Q6 rows c and g, FMT-SPACE-024; `horizontal-spacing.md` | R3 | yes |
| R5 | #2178 | behavior-change | `LineBreakPhase`: enum members one per line, always; `line-breaks.md` | R1 | **yes** — replaces the `line-breaks.md` non-goal "enum member lists" (Q5) |
| R6 | #2227 | behavior-change | the setting: RH0001 schema (`formatting.maximumLineLength`, default 150), CLI reading of the nearest `reihitsu.json` and `--max-line-length`, formatter options, code fixes; `configured-limits.md`, `RH0001.md` and rule page, `cli/reihitsu-format.md`. No wrapping | — (start now) | **yes** — replaces the CLI spec non-goal "reading `reihitsu.json`" and extends RH0001 (Q2) |
| R8 | #2103 #2104 #2108 | behavior-change | `LineBreakPhase` joins of a token left alone: `yield⏎return`, `..` alone, a member's or directive's `;`; `line-breaks.md` | R5 | yes |
| R9 | #2097 #2105 #2106 | behavior-change | `LineBreakPhase` joins inside one construct: `global⏎using`, `orderby y,⏎-y`, `int⏎?` / `*` / `<T>`; `line-breaks.md` | R8 | yes |
| R10 | #2098 #2172 #1550 (join part, `Closes`) | behavior-change | `LineBreakPhase` joins of a head or arrow: `=>` of a kept async body (FMT-STRUCT-025), an attribute list's `]`, a wrapped `ref` of a declaration's tuple type; `line-breaks.md`, `indentation.md` | R9, R4 | yes |
| R7a | #2228 | behavior-change | wrap engine (outermost first, only lines over the limit, authored wraps and blank lines kept) with chains, argument lists, parameter lists; `line-breaks.md`, `fluent-chain-layout.md` (SHARED-CHAIN-002), `indentation.md` | R6, R10 | **yes** — replaces the `line-breaks.md` non-goal "starting a wrap because a line is long" and SHARED-CHAIN-002 (Q3, Q4) |
| R7b | #2229 | behavior-change | break points `&&` / `\|\|` / binary operators, `? :`, `or` / `and`; same engine and spec | R7a | yes (or extends R7a's) |
| R7c | #2230 | behavior-change | break points collections, initializers, property patterns, tuples, base lists; same engine and spec | R7b | yes (or extends R7a's) |
| R11 | #1518 #950 | bug-fix | `SwitchCaseBraceRewriter`: inserted braces get their placement through the line-break phase, the unreachable removal path goes; `switch-case-braces.md` | R2 (R2's switch-section blank line touches the same output) | no |
| R12 | #1659 #1538 | tests | Q8 answer B: a regression test pins today's braced `return`-only section with its braces one level under the multi-line label; FMT-STRUCT-003 Why text corrected; `switch-case-braces.md`, `structural-transforms.md` | R11 | no (no behavior change; Q8 kept today's output) |
| R13 | #1095 | behavior-change | deconstruction declaration as a local declaration: RH5029, RH5021, `BlankLinePhase`; `blank-lines.md`, the two rule specs | R2 | yes (decided in round 4, reading B) |
| R14 | #2231 | tooling | `Reihitsu.Tooling` trivia-free measurement: kept authored wraps within the limit and kept authored blank lines counted as accepted; `scripts/README.md`, `sdd/policy.md` (*Formatter completeness*) | — (start now; reads the limit from `reihitsu.json` once R6 has merged, 150 until then) | no |

## Shared files and why the order is so

- `line-breaks.md` / `LineBreakPhase`: R1 → R5 → R8 → R9 → R10 → R7a → R7b → R7c. The joins come before the wrap engine so it starts from their settled gaps; the three wrap runs share the engine and serialize.
- `blank-lines.md` / `BlankLinePhase`: R2 → R13. R2 changes the expected output of many existing formatter tests (two members without a blank line), so the other formatter runs should rebase on it early: start it first among the behavior changes.
- `horizontal-spacing.md` / `HorizontalSpacingPhase`: R3 → R4. R1 may add the space behind a stacked `using`'s `)`; if so, R3 rebases on R1.
- `switch-case-braces.md` / `SwitchCaseBraceRewriter`: R2 → R11 → R12.
- RH0001, `configured-limits.md`, `cli/reihitsu-format.md`, the code fixes' formatter options: R6 only; R7a needs it for the limit.
- `#1550` is split over two runs: R4 carries its spacing with `Refs #1550`, R10 its join with `Closes #1550`.

## Start order

Wave 1, now, in parallel: R1, R2, R3, R6, R14. Then as predecessors merge: R5 (after R1), R4 (after R3), R11 and R13 (after R2); R8 (after R5), R12 (after R11); R9; R10 (after R9 and R4); R7a (after R10 and R6); R7b; R7c; then close #2176.

```text
/squad 2180                 # R1, now
/squad 2177 2065            # R2, now
/squad 1440 2179 2153       # R3, now
/squad 2227                 # R6, now
/squad 2231                 # R14, now
/squad 2178                 # R5, after R1
/squad 1559 1550            # R4, after R3 (spacing of #1550 only, Refs)
/squad 1518 950             # R11, after R2
/squad 1095                 # R13, after R2
/squad 2103 2104 2108       # R8, after R5
/squad 1659 1538            # R12, after R11
/squad 2097 2105 2106       # R9, after R8
/squad 2098 2172 1550       # R10, after R9 and R4 (join of #1550, Closes)
/squad 2228                 # R7a, after R10 and R6
/squad 2229                 # R7b, after R7a
/squad 2230                 # R7c, after R7b; then close #2176
```

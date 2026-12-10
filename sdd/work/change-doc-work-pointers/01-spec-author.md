Role: spec author
Commit: feb00ca4
Verdict: text written — lane not confirmed: `scripts/lane-check.sh docs --head worktree` exits 1 and names behavior-change

## Lane check

```
TEXT-ONLY PROOF: PASS — base=29cc728 head=worktree — 5 changed file(s) (5 non-compiled, 0 C# comment/layout-only); xml-doc impact: none
LANE CHECK: mismatch — claimed docs, diff needs behavior-change
```

Every path the run changes is under `sdd/changes/**`, which the lane-check table (`scripts/README.md`, *The lane check*) classifies as `Change doc`, not `Text`; rule 5 sends a change doc without production, tooling, or wording paths to `behavior-change`. The docs lane cannot admit an edit of an existing change doc, whatever its content. The text is written and committed; the lane has to widen to `behavior-change` (a claim that the check passes, since the diff holds change docs). No compiled file changes; the proof covers the whole diff.

## Changed requirements

None. No spec, requirement ID, rule page, or code owner changes. Four change docs change their *Decisions* text only; no `Status` changes.

- `sdd/changes/2026-11/comma-behind-comment-unsupported.md`, *Declare the shape*: the pointer to `sdd/work/comma-comment-layout/04-skeptic.md`, §1 is replaced by the definition (as FMT-UNSUP-009 states it, including the multi-line-comment line count) and by the skeptic's measured facts with their commits: `scripts/format.sh` run twice and stable at 1ebfdda (PR #1749's branch), whose `src/` equals `main` at 6ab3d75 (verified: `gh api .../compare/6ab3d75...1ebfdda` shows 10 commits ahead, 0 behind, no `src/` file changed); argument, parameter, and constraint variants laid out correctly and stably on `main`; initializer variant broken (statement column, #1738); the CLI parse leaves `DEBUG` undefined, so `, d` is the active held comma; enum member lists kept as written.
- `sdd/changes/2026-11/ordering-move-refuses-conditional-groups.md`, *Decisions*: pointer to `sdd/work/ordering-move-directives/01-spec-author.md` removed; each answer bullet now names the question it settles (rule and input, from the question headings) — 1668-1 RH7103, 1668-2 RH7109 and its condition on 1668-1.
- `sdd/changes/2026-11/ordering-move-warning-nullable-pairs.md`, *Decisions*: pointer to `01-spec-author.md`, `02-skeptic.md` removed; the four bullets name their question, and the lead sentence says which role asked which.
- `sdd/changes/2026-11/raw-string-tab-indentation.md`, *The maintainer's answers*: pointer to `sdd/work/raw-string-tab-alignment/01-spec-author.md` removed; its four numbered answers already name each question's input and the rejected options, so only the lead sentence changes.

Sources: the deleted handovers were read from the PR branches through `gh api repos/thoenissen/Reihitsu/contents/<path>?ref=<sha>`, at the parent of each run's removal commit: cf0c9ad~1 (PR #1749), bed8516~1 (PR #1940), 2fa82c2~1 (PR #1923). The local clone is shallow and does not hold them.

`grep -rn "sdd/work/" sdd/changes sdd/specs` now finds only the five descriptive sentences of `sdd/changes/2026-10/introduce-sdd.md` (lines 16, 151, 190, 208, 220).

## Examples for the tests

None: no requirement changes.

## Examples checked

None: the edits add no C# example. The inline fragments in the comma paragraph (`b⏎#if DEBUG⏎, c⏎#else⏎, d⏎#endif`, `A // k⏎, B⏎, C`, `A⏎, B`) are quoted from the skeptic's measurements, not new examples.

## Output questions

_None._

## Internal choices

- Editing merged change docs: `sdd/README.md` line 110 says change docs are not edited "to track later changes". These edits track no later change; they restore the doc's own record that its pointer had made unreadable. Alternative: a new change doc carrying the facts — rejected, since it would be a change doc about no change of behavior.
- The comma paragraph states the definition in full rather than only citing FMT-UNSUP-009, because the issue's "Done when" asks for the definition in the paragraph and the spec may change later while the decision stays history.
- The SHA 1ebfdda is not on `main` (squash merge); the paragraph names the PR it lives in and the `main` SHA 6ab3d75 whose `src/` it measured. Alternative: name only 6ab3d75 — rejected, the issue asks for the commits the measurements were taken at.

## Follow-up candidates

_None._

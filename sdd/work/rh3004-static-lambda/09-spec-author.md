Role: spec author
Commit: a8a7baa3d71050cac9a24f90c6cadeaa1fb828e9
Verdict: text written

Repair round for audit finding #1 (`08-auditor.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict; it named the finding and called its wording a suggestion.

## Changed requirements

No requirement statement changed. Two explanatory sentences were narrowed so they agree with RH3004-006 and FMT-INDENT-028 (block anchor: `async`, otherwise the parameter list's `(`):

- `sdd/specs/analyzer/RH3004.md`, the sentence introducing the second RH3004-003 example: "the block of a `static` lambda aligns under its parameter list" became "the block aligns under `async` where the lambda has it, otherwise under its parameter list, wherever `static` stands (RH3004-006)". It reuses RH3004-006's own phrasing, so example `c` (`static async`) no longer contradicts it.
- `sdd/changes/2026-11/rh3004-keeps-static.md`, entry 2: "as for every `static` lambda (FMT-INDENT-028)" became "as for every `static` lambda without `async` (FMT-INDENT-028)", consistent with entry 3 below it.

No example, requirement ID, code, test, or rule page changed. I searched both files for other sentences that tie the block anchor to `static` alone; the remaining ones (change doc lines 85, 114, 196, 206; spec line 222) are either about an input without `async` or already state the `async` case.

## Proof

- `scripts/verify-text-only.sh --base 0bdbe9d --head worktree`: `TEXT-ONLY PROOF: PASS — base=0bdbe9d head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`.
- `scripts/lane-check.sh docs --base 0bdbe9d --head worktree`: `LANE CHECK: mismatch — claimed docs, diff needs behavior-change`, only because an edit to a change doc classifies as `ChangeDoc`. The run's lane is behavior-change, so this is expected and needs no widening.

## Examples for the tests

_None._ (no example changed)

## Examples checked

_None._ (no example changed)

## Output questions

_None._

## Internal choices

- Spec sentence: reused RH3004-006's wording ("wherever `static` stands") instead of the auditor's shorter suggestion, so the two read the same; the alternative was the suggestion as written.

## Follow-up candidates

_None._

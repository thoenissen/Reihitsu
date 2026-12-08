Role: spec author
Commit: 0fb9644
Verdict: spec written

Amendment pass on the skeptic's three corrections (03-skeptic.md, *Findings on the spec diff and change doc*) and the lead's decisions 6–9 (00-lead.md). The change doc is set to `Status: Accepted`, as the lead decided. My prompt carried no intended fix or hoped-for verdict beyond those decisions.

## Changed requirements

- FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list — changed (still new in this run):
  - lambda paragraph: a lambda whose parameter list is left on one line is also an element on one line of an index list FMT-BREAK-014 joins; `this[([A]⏎int x, int z) => x, y]` becomes `this[([A] int x, int z) => x, y]` (skeptic finding 2, decision 6);
  - first bullet: a blank line the join removes counts for nothing either; `void P([A]⏎⏎int a, int b)` becomes one line (decision 7);
  - third bullet narrowed to the line breaks this phase keeps inside an attribute list (between attributes, in an attribute argument list that stays multi-line, behind `[` or in front of `]`); a line break the phase removes there is decided by the requirement that removes it, with `void P([A(1⏎)] int a, int b)` (FMT-BREAK-059) staying one line as today (skeptic finding 1, decision 8); the matching sentence of `Why:` narrowed the same way;
  - example 1 gains `U` (blank line behind `[A]`); example 2 gains an indexer and `var v = this[([A]⏎int x, int z) => x, y];`.
- Change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md`: `Status: Accepted`; *What* names the blank line and the index list; the *Unchanged* bullet on inside-the-list line breaks narrowed; both visible-output blocks extended with `U` and the index-list line; a new *Existing tests whose expected value changes* section names all five tests (skeptic finding 3, decision 9); two new *Decisions* (blank line and index list follow 1A; a removed line break inside an attribute list is not this change's).
- No other requirement and no rule page changes.

## Examples for the tests

- FMT-BREAK-062 — the four examples, now including `U` (blank line) in the first and the index list in the second.
- The five existing tests listed in the change doc change their expected value (decisions 9, answers 1A/2A); the skeptic recommends renaming the four whose names state the old outcome — the test implementer's call.
- The third bullet's `[A(1⏎)]` case is an unchanged-output boundary; a test of it is optional and pins today's output.

## Examples checked

- FMT-BREAK-062, all four examples extracted from the spec into `/tmp/sa8/in` and `/tmp/sa8/after`: `scripts/compile-fixture.sh` 4/4 compile on both. `scripts/format.sh` on a copy of the inputs, twice: stable (second pass "Formatted 0 of 4"); outputs equal the change doc's *before* blocks, including `void U([A] int a,⏎int b)` and `var v = this[([A] int x,⏎int z) => x, y];`; example 4's output equals the spec's output block exactly. `scripts/format.sh` on a copy of the *after* files: only the missing final newline differs, so every *after* is a fixed point of today's formatter.
- Third-bullet boundary, `/tmp/sa7/in/E3.cs` (`[A(⏎1)]`, `[A(1⏎)]`): compiles; today's output is `void U([A(1)] int a, int b)` and `void V([A(1)] int a, int b)`, one line, as the bullet now says.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-BREAK-062: no test covers it`, expected until the test implementer adds tests.

## Output questions

_None._ Decisions 6–8 settle the new cases under answer 1A or as unchanged output.

## Internal choices

- The third bullet names the line breaks the phase removes inside an attribute list only by deferral ("decided by the requirement that removes it") and one example tied to FMT-BREAK-059, rather than naming the join behind the `(` of a single-line attribute argument list. Reason: FMT-BREAK-012's enumeration omits that join, which is thoenissen/Reihitsu#2146's drift (already a follow-up candidate in 00-lead.md); naming it here would restate it in a fifth place. Alternative: list both joins in the bullet.
- The blank-line case and the index-list case are added to the existing examples 1 and 2 rather than as new examples, so each example stays one compiling fixture.

## Follow-up candidates

_None_ beyond those already in 00-lead.md.

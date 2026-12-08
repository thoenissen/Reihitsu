Role: spec author
Commit: 83f27b7
Verdict: spec written

Written on the maintainer's answers 1A and 2A (`00-lead.md`, *Maintainer answers*). My prompt carried no intended fix or hoped-for verdict beyond those answers.

## Changed requirements

- FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list — added (`sdd/specs/formatter/line-breaks.md`, placed after FMT-BREAK-061; ledger updated).
- FMT-BREAK-012 — A list is on one line or one element per line — changed: the line breaks behind a parameter's attribute lists that FMT-BREAK-027 joins (FMT-BREAK-062) join the list of joins that do not count.
- FMT-BREAK-027 — Attribute lists of declarations start their own line — changed (pointer only): the line break it removes behind a parameter's attribute lists does not wrap the list (FMT-BREAK-062).
- FMT-BREAK-061 — pointer only: FMT-BREAK-062 named among the other joins inside a list element.
- FMT-STRUCT-029 — The lists of one target on a parameter are merged — changed: the sentence on what the line-break phase does with the kept line break (no longer "lays out its list as for any element written so", now joined without wrapping, FMT-BREAK-062 / FMT-BREAK-014), the last sentence of its `Why:`, and its second example (`P`, `Q`, `S` now one line each; the `R` case, which no longer contrasts with anything, removed). Its `Uses` row loses FMT-BREAK-013 (no longer referenced) and gains FMT-BREAK-062.
- Change doc: `sdd/changes/2026-12/attribute-join-list-unwrap.md`, `Status: Draft`, with both answers recorded under `Decisions`.
- No rule page changes: what RH5523, RH5524, RH5102, and RH5109 report and how to fix it is unchanged.

## Examples for the tests

- FMT-BREAK-062 — four examples: the parameter-list kinds (delegate, record primary constructor, constructor, method with `ref`, a later parameter, a line break behind `(`, local function); a lambda's parameter list and the argument lists around it (nested, and in a variable initializer); a line break between two attribute lists (merged, different targets, merge dropping a line break inside the first list, lambda in an argument list); the other side of the condition (line break inside attribute arguments, inside one list, `//` comment in the gap, `/* */` comment in front of the parameter's type, line break between parameters).
- FMT-STRUCT-029 — the changed second example (`P`, `Q`, `S`). The existing test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` asserts today's wrapped output of the merged lambda case and changes its expected value (decided by answer 2A).
- Code-fix results in the change doc (RH5101, RH5110, RH5111): visible output changes through the formatter, listed for the record; whether they get their own tests is the test implementer's call under coverage-first.

## Examples checked

Fixtures outside the repository; every *after* was formatted with today's formatter to show it is a fixed point.

- FMT-BREAK-062, all four examples: input in `/tmp/sa4/in`, expected output in `/tmp/sa4/after`. `scripts/compile-fixture.sh` on both: 4/4 compile. `scripts/format.sh` on a copy of the inputs, twice: stable; the output equals the change doc's *before* blocks, and the fourth example's output (unchanged side) equals the spec's output block exactly. `scripts/format.sh` on a copy of `/tmp/sa4/after`: only the missing final newline differs, so every *after* is left unchanged by today's formatter.
- FMT-STRUCT-029 second example: `/tmp/sa5/in`, `/tmp/sa5/after`. Parsed only — CS0246 for `A`, `B`, `C` (no attribute declarations, as in the spec's other FMT-STRUCT-029 examples). Today's output of the input is the old wrapped output; the *after* is left unchanged by today's formatter.
- Change doc code fixes: `scripts/apply-fix.sh RH5101|RH5110|RH5111 /tmp/sa3/fx /tmp/sa3/fx2` (both compile): the *before* blocks are their current results. RH3202 and RH3208 format only the body and leave the parameter list as written (no change). RH5102, RH5205: no diagnostic. The *after* lines, compiled together in `/tmp/sa6/F.cs`, compile and are left unchanged by `scripts/format.sh`.
- Neighbours unchanged today and after: `this[([A]⏎int a) => a, y]` is already joined (FMT-BREAK-014), and `class T<[A]⏎[B] T, U>` already gives `class T<[A, B] T, U>` (`/tmp/sa3/out/E2Lambda.cs`, `E3Merged.cs`). `[A] /* c */⏎int a` keeps its line break and one parameter per line, like `// c` (`/tmp/sa3/out/E4Kept.cs`); only the `// c` and leading `/* c */` cases are in the spec.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed — `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-BREAK-062: no test covers it`, expected until the test implementer adds the tests. The spec-structure, ledger, and `Uses` checks pass.

## Output questions

_None._ Every case in the draft is decided by answer 1A or 2A or by an unchanged requirement (FMT-BREAK-001 for a comment in the gap, FMT-BREAK-012 for a line break between parameters or inside an attribute argument list, FMT-BREAK-022 for a collection expression, FMT-BREAK-014 and FMT-BREAK-058 for type parameter and indexer lists).

## Internal choices

- FMT-STRUCT-029's merge keeps its "MUST keep one line break in the stretch" rule; only its statement of the line-break phase's handling, its `Why:`, and its example change. Reason: no output depends on it now, and the merge's contract is outside the issue. Alternative: relax it to "MAY drop every line break in the stretch", which would let the implementer delete that code — recorded in the change doc's alternatives; the lead may prefer it under *Special cases do not grow the source*.
- The boundary of FMT-BREAK-062 is stated by its cause, the gap FMT-BREAK-027 joins (`]` of a parameter's attribute list to the token behind it), with examples on both sides, rather than by a list of shapes. Alternative: extend FMT-BREAK-012's sentence only — rejected, the reach and boundary need their own examples.
- The line break behind a lambda's own attribute list (in front of its parameter list) is left undecided by FMT-BREAK-062: no spec requirement places it beyond FMT-BREAK-014's index-list mention, and it is not a parameter's attribute list. Alternative: specify it here — outside the issue.
- A collection expression between a list and the lambda keeps FMT-BREAK-022's judgment on the lines as written; stated in FMT-BREAK-062 as a coverage sentence, following FMT-BREAK-061's precedent.

## Follow-up candidates

_None._

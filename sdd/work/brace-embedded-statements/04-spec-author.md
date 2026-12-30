Role: spec author
Commit: f1e306d04dfa0e1392d31dfa9752a5d2ea754eed
Verdict: change doc written

Amendment of `02-spec-author.md`; what is not named here stands as that handover describes it. Change doc: `sdd/changes/2026-12/brace-embedded-statements.md`, now `Accepted`.

## Changed requirements

- FMT-STRUCT-002 — Comments of a braced body stay with it — changed (example of `/** d */` behind the body of a `do`; decision 2)
- FMT-STRUCT-003 — A body with directives is not braced — changed (the group may also start in front of the body and end inside it, `Why:` names the opening brace, new example with both sides; batch 2, answer 2)
- FMT-BREAK-044 — changed (example gains a body next to an ordinary comment; batch 2, answer 1A; normative text unchanged by this amendment)
- FMT-BREAK-073, FMT-BREAK-074 — changed (the condition *Left without braces* stated by its cause, one new example each)

No requirement ID and no `Uses` row changes.

Change doc: *What*, item 4, and *Decisions* state the conditional-group boundary by its cause; item 2 has the RH3102 consequence (decision 3); item 4 a second example; item 7 the ordinary comment; item 8 is stated by its cause, with RH5102 as second example (decision 1); *Decisions* records the batch 2 answers, and *Alternatives considered* the declined 1B.

## Examples for the tests

New since `02-spec-author.md`: FMT-STRUCT-002 (`/** d */` of a `do`), FMT-STRUCT-003 (group that starts in the header), FMT-BREAK-044 (`u`, C# 10), FMT-BREAK-073 (group that starts in the header), FMT-BREAK-074 (group that starts in front of the `do`), and the RH5102 example of item 8 in the change doc.

## Examples checked

Fixtures outside the repository, with `scripts/format.sh --force`, then `--check`, which reported nothing to format; inputs and outputs compile with `scripts/compile-fixture.sh`.

- FMT-STRUCT-003, FMT-BREAK-073, FMT-BREAK-074, bodies left unbraced: today's real output of the input as written; the new inputs and unbraced outputs also compile with `#define X`. The same header in front of an `if` body leaves that body unbraced today.
- FMT-STRUCT-003, second loop, and FMT-STRUCT-002: output obtained from the input with the braces written by hand.
- FMT-BREAK-044, `--lang-version 10`: `y` is today's output. `t` and `u` are what `if` in place of `while` gives today, and the hand-braced `while` form is unchanged by formatting. No run has shown the braces being inserted for a `while`.
- Change doc, RH5102: `scripts/apply-fix.sh RH5102` on the input (*before*) and on the hand-braced input (*after*); the fix braces an `if` body in the same place today.
- Change doc, item 8, the other IDs: not run again. RH5303, RH5305, and RH5404 rest on `03-skeptic.md`; RH3202, RH5205, RH7101, RH5113, and RH5405 on `02-spec-author.md`. The RH3102 sentence rests on `03-skeptic.md` and RH3102-003.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._ Items 4 and 7 follow the batch 2 answers; item 8 follows the unchanged FMT-PIPE-035 with answers 1A to 3A.

## Internal choices

- Item 8 names a few IDs per cause and says that the list is not complete, instead of keeping the 22 IDs of the first draft. Alternative: keep the full list as examples; rejected, it reads as closed.
- The interpolation exception is a decision of its own in the change doc, not a third condition of FMT-STRUCT-003; FMT-BREAK-044 stays its one statement.

## Follow-up candidates

_None._

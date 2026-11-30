Role: spec author
Commit: cb8eac1
Verdict: #2023: spec written; #2025: spec written (no spec change required)

## thoenissen/Reihitsu#2023

### Changed requirements

- FMT-BREAK-016 — Assignments keep target, operator, and value together — clarified: it is named the one owner of the gap between an assignment operator and the opening brace of the collection initializer it assigns (`Items = { … }`); it joins the brace onto the operator line also when written on a later line, and the gap's blank lines go with the join (FMT-BREAK-030). Added a sentence to `Why:` and a new example (brace on the line below `=`, and brace behind a blank line).
- FMT-BREAK-021 — Object initializers are always laid out over several lines — clarified: the brace stays on the `=` line "where FMT-BREAK-016 keeps or joins it; this requirement does not decide the gap in front of that brace" (the same wording pattern FMT-BREAK-046 already uses for an array initializer behind a declaration's `=`).

No requirement ID added, no change doc: the behavior is today's (clarification).

### Examples for the tests

FMT-BREAK-016 — the new example "the opening brace of a collection initializer assigned to a member joins the `=`, also across a blank line". This is the test the issue's Done-when asks for (`{` written on the line below `=`); tag it FMT-BREAK-016.

### Examples checked

- FMT-BREAK-016 new example: input and output written as fixtures; `scripts/format.sh` on the input gives exactly the spec's output; a second `scripts/format.sh` run changes nothing ("Formatted 0 of 1 file(s)"); `scripts/compile-fixture.sh` on input and output: both compile.
- `scripts/test.sh --project architecture`: 281 passed.

### Output questions

_None._

### Internal choices

- The spec names a requirement (FMT-BREAK-016) as the owner, not a rewriter: specs specify behavior, not implementation (`sdd/README.md`, *Layout*). Which rewriter carries the join is the implementer's choice; the natural mapping is `LineBreakAssignmentRewriter` for FMT-BREAK-016. Alternative: make FMT-BREAK-021 the owner — rejected, because FMT-BREAK-016 already owns every other gap behind an assignment operator (the `[` of a collection expression included), and FMT-UNSUP-020 refuses comments in exactly that gap.
- Observation for the skeptic and implementer, not a spec matter: for a node-level root that is the initializer itself (the `AssignedCollectionInitializer` fact, FMT-PIPE-024 table in `pipeline.md`), `LineBreakInitializerRewriter` still has to know the assigned case so that it does not put the brace on its own line (`EnsureBraceOnOwnLine`) and does put the closing brace on its own line; only the removal of the line break in front of `{` is the duplicated decision. The root's leading trivia is written back as in the document (FMT-PIPE-018), so removing it there is not visible in that entry point.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2025

No spec change. FMT-BREAK-022 states behavior for six constructs and names no implementation; sharing the helper changes no output, so its text stays correct. The issue's "the FMT-BREAK-022 requirement under `sdd/specs/`" needs no edit. Checked that the three named constructs' extra steps are already specified: the property-pattern brace with the `case` exception and the parenthesized pattern's `(` on its own line are stated in FMT-BREAK-022; the complex element initializer's `{` starting its line follows from FMT-BREAK-021 (every element of a collection initializer starts its own line) — verified with `scripts/format.sh` on `new Dictionary<int, int> { { 1,⏎2 }, { 3, 4 } }`, which gives `{`, `1,`, `2`, `},` on lines of their own and keeps `{ 3, 4 }` on one line.

### Changed requirements

_None._

### Examples for the tests

FMT-BREAK-022 — the existing examples; the regression tests that pin outputs of the property pattern clause (with and without a `case` label), the parenthesized pattern, and the complex element initializer tag FMT-BREAK-022.

### Examples checked

- Complex element initializer layout as above (format.sh, one run; not a spec example).

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

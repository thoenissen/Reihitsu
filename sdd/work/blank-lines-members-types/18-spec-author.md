Role: spec author
Commit: ec32a9d3
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Scope: repair after the merge of `origin/main` (fdad815f; #2307, #2308, #2310). Swept every C# example main added or changed (`git diff f9aa54ed fdad815f^2 -- sdd/ documentation/ scripts/README.md`): 36 blocks in `horizontal-spacing.md` (32), `pipeline.md` (2, FMT-PIPE-040), `shared/code-fixes.md` (2, SHARED-FIX-014). Every block was formatted with `scripts/format.sh`; each output was checked for idempotency and each input against the output that follows it. `documentation/` and `sdd/specs/cli/` gained no C# from main.

## Changed requirements
- FMT-SPACE-038 — One space behind a declaration's modifier in front of a tuple type — clarified (example output only): the blank lines between `G`, `A`, `O` are removed, with one sentence naming FMT-BLANK-022 as the cause; `FMT-BLANK-022` added to the spec's `Uses` row. Input unchanged.
- `scripts/README.md`, trivia-free measurement: "between two type members" replaced by "between two enum members" in the list of blank lines that are not accepted, plus one sentence that between other type members no such gap arises (the formatter inserts the blank line there, or removes it inside a field group, in A and B alike). Wording; the tool is unchanged.

## Examples for the tests
FMT-SPACE-038 (already followed by `ModifierTupleTypeSpacingTests.SpecExampleModifierInFrontOfATupleTypeGetsOneSpace`, 17).

## Examples checked
- FMT-SPACE-038: input formatted with `scripts/format.sh` equals the new output; the output formatted again is unchanged; `scripts/compile-fixture.sh` compiles input and output.
- Every other block of main's (35): format(input) equals the next block and every output is idempotent — FMT-SPACE pairs at main's lines 177, 239, 2366, 2414, 2471, 2519, 2557, 2724, 2768, 2876, 2914, 2968, 3002, and FMT-PIPE-040. SHARED-FIX-014's input holds RH3202 markup (skipped as a syntax error by the formatter); its output is idempotent.
- `scripts/test.sh --project architecture`: 331/331.

## Output questions
_None._

## Internal choices
- Main's change docs (`sdd/changes/2026-12/token-pair-spacing.md`, `max-line-length.md`) left as written: a change doc records its own decision at the time; the specs carry the current output. Alternative: update their examples too.
- The FMT-SPACE-038 input keeps its authored blank lines, so the test's input and the spec stay the same and the example also shows FMT-BLANK-022's removal. Alternative: drop them from the input.

## Follow-up candidates
_None._

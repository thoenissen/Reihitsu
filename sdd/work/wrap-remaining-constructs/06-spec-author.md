Role: spec author
Commit: 609aeec
Verdict: change doc written

The answers of batch 5 (`10C 11A`) are written. `sdd/changes/2026-12/wrap-remaining-constructs.md` is now `Accepted`: no visible output of the two issues is undecided. This file lists what changed on top of `05-spec-author.md`, which stays the full list; its *Output questions* and *When the questions are answered* are done. My task named no intended fix.

## thoenissen/Reihitsu#2229

### Changed requirements

Answer 10 C, a `for` header with an empty part:

- FMT-BREAK-099 — The header of a `for` statement is on one line or one part per line — *An empty part* replaces *A part without code*; new example (six headers)
- FMT-INDENT-042 — The parts of a `for` header align under its first token — the column holds for the line behind each `;`, whatever token starts it: a part's first token, the second `;`, or the closing parenthesis; new example
- FMT-BREAK-041 — clarified: the exception for a header with one part per line covers an empty part
- FMT-BREAK-051 — clarified: the second `;` of a header can start a line; its `Why` no longer says that a `;` alone on a line reads as an empty statement everywhere
- FMT-BLANK-019 — clarified: the closing parenthesis of a header without an incrementor can start a line, without a blank line in front of it

Answer 11 A, a method chain around a line that is too long:

- FMT-BREAK-077 — the "unspecified" sentence is replaced: a member-access chain is broken fully like the other constructs
- FMT-BREAK-082 — A chain with several calls breaks behind its first call — changed: any line of the chain that is too long breaks it; new example
- SHARED-CHAIN-002 — changed: the formatter wraps a chain when *one of its lines* is too long, no longer only *its line*. What analyzers report is unchanged.

Also changed: the CLI README (one line per empty part, method chains), and in the change doc the affected requirements, *What*, new items 25 (empty parts) and 26 (method chains), the Decisions, and the rejected alternatives. The new items stand at the end, so the item numbers in 05 stay valid.

### Examples for the tests

On top of 05: the last example of FMT-BREAK-082, of FMT-BREAK-099, and of FMT-INDENT-042; change doc items 25 and 26.

### Requirements that place or join a `;` or a `)`

Checked against the outputs of 10 C: FMT-BREAK-009, FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-059, FMT-BREAK-073, FMT-INDENT-034, FMT-SPACE-004, FMT-SPACE-011, FMT-BLANK-019, and FMT-UNSUP-017. Those not listed above agree without a change: FMT-SPACE-004 and FMT-SPACE-011 decide spaces on one line only, and FMT-UNSUP-017 refuses a comment behind either `;`, so none can stand in front of the `;` or the `)` of an empty part behind it.

### Examples checked

See *Whole run*.

### Output questions

_None._

### Internal choices

- `for (;;)` follows 10 C as well: when it cannot stand on one line, such as behind a comment that follows the opening parenthesis, it gets three lines.
- A `;` or a closing parenthesis that a comment keeps on its own line *behind the code of its part* keeps the column of FMT-INDENT-034, as before. Only one that starts the line of an empty part aligns under the first token.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

None beyond FMT-BREAK-077, which both issues share.

### Examples for the tests

As in 05.

### Examples checked

See *Whole run*.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

### How the examples were checked

As in 05, in a throwaway clone outside the repository that follows the requirements, with 10 C and 11 A switched on.

- 87 example pairs (those of 05 and the new ones) at 80 characters, formatted twice; the second run changes nothing. 81 outputs are the ones shown. The other six are the exceptions 05 explains: FMT-BREAK-041 (first), FMT-BREAK-059 (the block that is no pair), FMT-BREAK-098, FMT-BREAK-100 (second), and items 13 and 20.
- Every *Before* of items 1 to 22, 25, and 26 is the output of `main`'s formatter.
- `scripts/compile-fixture.sh`: the inputs and outputs of the new examples of FMT-BREAK-082 and FMT-BREAK-099 compile, and so does the input of FMT-INDENT-042's.
- `scripts/apply-fix.sh --diagnostics-only` with every RH5 and RH6 rule on formatted versions of both shapes, which hold the same constructs as the examples: nothing is reported on a `;` or a `)` alone on its line, or on a stacked chain. The three diagnostics (RH5039, RH5104, RH6006) are about a comment in a header I added as an edge case.
- `scripts/test.sh --project architecture`: 329 passed, 2 failed, the two 05 names; both wait for the tests (no covering test for the new requirements, 10 tags of the retired FMT-BREAK-086). SpecStructureTests and SpecConsistencyTests pass.

### For the test implementer and the implementer

- 05 says a header can have no line break to write (`for (…;;)`). That no longer holds: every header has two, one behind each `;`.
- In `found` of FMT-BREAK-082's example, breaking the chain moves the lambda's block to the left, and the call inside then fits. It is measured only after that break.

### Facts about the corpus

At 150 characters, 876 of the 2,408 files in `src/` and `tests/` change, the same files with the same text as with options A of both questions in 05, and a second run changes none. No header there gets an empty part on a line of its own.

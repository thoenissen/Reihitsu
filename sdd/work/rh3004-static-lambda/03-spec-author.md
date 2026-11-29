Role: spec author
Commit: 19c61e1
Verdict: spec written

Follow-up round. My prompt carried no intended fix, suspected cause, or hoped-for verdict; it routed the maintainer's answer, decision row 3, and the skeptic's entry-2 note.

## Changed requirements

- RH3004-006 — The lambda is laid out as the formatter lays it out — clarified (wording only): the anchor is now "`async`, otherwise the opening parenthesis of the parameter list, wherever `static` stands", so "behind `static`" can no longer be read as applying to the parenthesis only. Same output under both readings (example c, FMT-INDENT-028).

Change doc `sdd/changes/2026-11/rh3004-keeps-static.md`:

- `Status: Accepted` (as the lead asked; `sdd/README.md` gives the lead that step in a squad run).
- `Decisions` gains "The maintainer's answer": "as recommended" = 1A, 2A, 3A, 4A, spelled out per entry.
- `Decisions` / *Requirement wording*: the RH3004-006 sentence follows the new wording.
- Entry 2 gains the skeptic's note with its own before/after: a block the formatter already laid out (at `delegate`, FMT-INDENT-031) keeps its column under A, and moved left by the width of `static ` before.

## Examples for the tests

Unchanged from `01-spec-author.md`: RH3004-003 (examples a-d), RH3004-006, RH3004-011. Entry 2's new formatter-laid-out input may serve as one more RH3004-006 case.

## Examples checked

- Change-doc entry 2, formatter-laid-out input: `scripts/format.sh` on the one-line input gives the block at column 31 (under `delegate`), as quoted; `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh RH3004` on it today gives the quoted "before" (block at column 24), LF and CRLF, 2 fixed; the "after" is stable under `scripts/format.sh` (only the final newline differs, a fixture artifact). The change is not built, so the "after" is not run through the fix.

## Output questions

_None._

## Internal choices

- Entry-2 note placed as a second input in entry 2 with its own before/after, rather than prose only; alternative was a sentence without code.

## Follow-up candidates

_None._

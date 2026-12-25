Role: spec author
Commit: 56ca96f (production code as on `main` at c0c1e29)
Verdict: change doc written

Amendment of the draft in `02-spec-author.md`: the four findings of `03-skeptic.md` (*Internal choices*) are taken, and `sdd/changes/2026-12/section-block-brace-behind-comment.md` is `Accepted` (decision 5). No visible output changes against the draft.

## Changed requirements

- FMT-BREAK-103 — The opening brace of a switch section's block behind a comment — added by this run, amended: it decides only this brace, and every other brace follows the requirements that place it (finding 2); the case of a `//` comment above the brace moved from the first example to the second as `case 5` (finding 4). The normative sentence and its two bullets are unchanged.
- FMT-BREAK-008, FMT-BREAK-035, SHARED-COMMENT-012 — as in `02-spec-author.md`, unchanged here.

Change doc: entry 2 states the cause by which a code fix lays out the block, with RH3202, RH5111, and RH7101 as examples instead of a closed list (finding 1); the last paragraph of *Visible output changes* says that no rule changes and that RH5104 can report fewer comments on the new output (finding 3). This corrects the RH5104 statement in `02-spec-author.md`.

## Examples for the tests

FMT-BREAK-103, both examples, LF and CRLF, two passes. First example: `case 1` is green on `main`; `case 2`, `case 3`, and `default` are red. Second example: green on `main` as a whole. The RH3202 case in entry 2 of the change doc is unchanged and red on `main`.

## Examples checked

- FMT-BREAK-103, first example: `scripts/compile-fixture.sh` compiles input and output; `scripts/format.sh` on the input differs from the output only in the brace's line break in `case 2`, `case 3`, and `default`; the output is left unchanged. LF and CRLF; a second run changes nothing.
- FMT-BREAK-103, second example: input and output compile; `scripts/format.sh` on the input gives the output exactly, LF and CRLF; a second run changes nothing.
- Change doc, entry 1, `scripts/apply-fix.sh --diagnostics-only RH5104`: *Before* 4 diagnostics, `/* g */` among them; *After* 3, without it. With `A(); break;` in place of each block, the formatter's output has the same 3.
- `scripts/test.sh --project architecture`: 367 pass; only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for FMT-BREAK-103 alone, until its test exists.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._

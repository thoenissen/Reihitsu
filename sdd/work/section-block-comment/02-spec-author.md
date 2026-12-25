Role: spec author
Commit: cc2682b (production code unchanged since)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/section-block-brace-behind-comment.md` (`Status: Draft`). Both visible output changes it lists are covered by maintainer answer 2A (entry 2 is the same placement through the code fixes).

## Changed requirements

- FMT-BREAK-103 — The opening brace of a switch section's block behind a comment — added (`formatter/line-breaks-statements.md`)
- FMT-BREAK-008 — Switch braces start their own line — changed (points to FMT-BREAK-103)
- FMT-BREAK-035 — The first statement of a switch section starts its own line — changed (points to FMT-BREAK-103)
- SHARED-COMMENT-012 — A comment that spans several lines belongs to the line it starts on — changed (names the brace as a further exception, decided by FMT-BREAK-103; `Uses` extended)

No rule page changes: no diagnostic changes, and a layout corner case is no rule-page text. `sdd/formatter-architecture.md` needs no change: the decision stays in the line-break phase.

## Examples for the tests

FMT-BREAK-103, both examples, LF and CRLF, two passes. The first is red on `main` for `case 3`, `case 4`, and `default`; `case 1` and `case 2` are green. The second is green on `main` as a whole. Entry 2 of the change doc gives a code-fix case (RH3202), red on `main`.

## Examples checked

- FMT-BREAK-103, first example: `scripts/compile-fixture.sh` compiles input and output. `scripts/format.sh` on the input differs from the output only in the brace's line break behind the `*/` of `case 3`, `case 4`, and `default`; on the output, two runs change nothing.
- FMT-BREAK-103, second example: input and output compile; `scripts/format.sh` on the input gives the output exactly, LF and CRLF, stable on a second run.
- Change doc, entry 1: as the first example; *Before* is the output of `scripts/format.sh`, *After* compiles and is stable.
- Change doc, entry 2: `scripts/apply-fix.sh RH3202` gives *Before* exactly, `fixed` under LF and CRLF; *After* compiles and is stable under `scripts/format.sh`.
- The mixed case named in the change doc: with the statement `A();` in place of the block, `case 1: /* a⏎b */ /* c */ A();` moves the statement below the comments on `main`.
- Further shapes run on `main`, two runs: several labels, a pattern label with `when`, `/** a⏎b */ /* c⏎d */ {`, `/// t` above `/* c */ {`, a blank line in front of `/* c */ {`, and a brace two lines below the comment. All follow the requirement or change only as it states.
- The list of code fixes in the change doc: `scripts/apply-fix.sh` on fixtures with such a block inside each construct; each listed fix writes `*/ {` with the block laid out today. RH3004, RH5102, RH5303 to RH5305, RH5308, RH5402, RH5403, RH5417, and others were run too; of these only RH5303 lays the block out.
- RH5204 reports neither today's output nor the new one; RH5104 reports the same comments in both; RH5020 reports none.
- `scripts/test.sh --project architecture`: 367 pass; `EveryRequirementOfAnEnforcedSpecIsCovered` fails for FMT-BREAK-103 only, until its test exists.

## Output questions

_None._ The answers 1A, 2A, and 3A decide every shape the requirement covers. One case follows an answered pattern and is for the lead to record next to 2A: `case 1: /* a⏎b */ /* c */ {` moves the brace, because 2A's reason, that the section's first statement already moves below such a comment, holds there as well.

## Internal choices

- A requirement of its own, FMT-BREAK-103, instead of more text in FMT-BREAK-008 as the issue asks: it has a different reason, covers one of the braces FMT-BREAK-008 names, and can be tagged by itself. Alternative: extend FMT-BREAK-008.
- The condition is stated by its cause, whether a line break outside a comment's text stands between the last label's colon and the brace, not by comment kinds. Alternative: one bullet per answer.
- The requirement holds for every block that is a section's first statement, also one with a `break` behind it, which is what the formatter treats as the section's block. Alternative: only a block that is the section's sole statement, which would leave today's identical treatment unstated.
- A change doc, not a bug fix, because the unchanged FMT-BREAK-008 and SHARED-COMMENT-012 were not explicit about the comment. Alternative: a bug fix on SHARED-COMMENT-012.

## Follow-up candidates

No new ones. For the lead, on the deferred register:

- `line-start-token-behind-multi-line-comment-tail.md`: its sighting from `switch-doc-mode` (the `{` of a section's block) is settled by this run; the other constructs remain.
- `doc-comment-between-case-label-and-section-block.md`: answer 3A settles its question.

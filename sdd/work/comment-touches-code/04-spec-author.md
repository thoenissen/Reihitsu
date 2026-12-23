Role: spec author
Commit: b27cf26 (production code as on `dedcf31`)
Verdict: change doc written

One amendment pass over `sdd/changes/2026-12/comment-touches-code.md`, now `Accepted`, and its specs. No input carried an intended fix; the changes came as maintainer answers (batch 2) and as decision 7 of `00-lead.md`.

## Changed requirements

| ID | Title | Amendment |
|---|---|---|
| FMT-PIPE-010 | Node-level entry points format only their target | clarified: a comment in the trivia written back that touches the target keeps touching it; a comment inside the result gets its space (batch 2, answer 1) |
| SHARED-FIX-007 | The changed code is laid out as the formatter lays it out | clarified: new bullet *A comment next to the changed code*, and an RH3202 example (batch 2, answer 1) |
| FMT-SPACE-046 | A comment that touches code gets one space | new bullet *Only in the code that is formatted*, which points at FMT-PIPE-010; `/***` named (choice 5) |
| FMT-SPACE-008 | One space after a comma, except in compact comma forms | the comment paragraph covers a gap on one line only; new example with a line break (choice 1) |
| FMT-SPACE-042 | One space behind a label's colon in front of the statement on its line | the missing space across lines also applies in front of the statement, the empty one included; new example (choice 4) |
| SHARED-TOUCH-001 | A comment touches code where nothing stands between it and a token | new bullet and example for `/***` (choice 5) |
| SHARED-TOUCH-002 | A token that takes no space on a side next to code may touch a comment on that side | bracket boundary stated by its cause, `stackalloc []` included; the `;` behind a label's colon on whatever line; new example (choices 3 and 4) |
| RH6025-004 | The fix puts one space on each side that lacks it | `Why:` reworded (choice 2) |

SHARED-TOUCH-003, SHARED-TOUCH-004, and RH6025-001 to RH6025-003 are unchanged. No ID was added. The `Uses` rows of `shared/comment-spacing.md`, `shared/code-fixes.md`, `formatter/pipeline.md`, and `formatter/horizontal-spacing.md` follow.

In the change doc: the RH3202 row now ends in `}// d`; the sentence about other fixes has the boundary; two new output blocks (other brackets with the empty statement below its label, and `/***` in front of a declaration); `Decisions` records both answers of batch 2, the bracket boundary, and `/***`; the rejected options are under `Alternatives considered`. The texts and the rule page stay as drafted, as answered.

## Examples for the tests

All of `02-spec-author.md`, and the new ones: SHARED-FIX-007 (RH3202), FMT-PIPE-010 (tested through that example), FMT-SPACE-008 (gap with a line break), FMT-SPACE-042 (comment below the label), SHARED-TOUCH-001 (`/***`), SHARED-TOUCH-002 (brackets and empty statement).

## Examples checked

RH6025 and FMT-SPACE-046 are not built, so the "after" side comes from the throwaway prototype named in `02-spec-author.md`, corrected for the `[` of an element initializer. It shares my reading, so it shows that the examples are consistent, not that the requirements are right.

- Every new or changed example, input and output: `scripts/compile-fixture.sh`, 14 of 14 files compile.
- FMT-SPACE-008, FMT-SPACE-042, SHARED-TOUCH-001: `scripts/format.sh` plus prototype gives the shown output, and a second round changes nothing.
- SHARED-TOUCH-002, brackets: markup and output match the prototype. The formatter refuses the file for the comment behind `stackalloc`; without that line, `format.sh` plus prototype gives the other lines as shown, also stable.
- SHARED-FIX-007 and the change doc's fix table: `scripts/apply-fix.sh` for RH3202, RH5111, and RH7101, LF and CRLF, gives the "before" results and leaves `/* b */` and `// d` glued. The spaces inside the changed code are derived, not run.
- A scan of the specs' `csharp` blocks for glued comments, apart from the three spec files that hold most of this change's examples: one fix result shows a comment outside the changed code, the new RH3202 example, and it follows the answer. No other example changed.
- `scripts/test.sh --project architecture`: 364 pass, 3 fail, all because the rule, its tests, and its types do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`, the same three as after the draft.

## Output questions

_None._

## Internal choices

- `/***` counts as an ordinary comment also where documentation comments are not parsed. Decision 7 names only the parsed kind; the text clause of SHARED-COMMENT-001 alone would leave the comment unreported there, against that requirement's own sentence that the verdict does not depend on the setting. The maintainer already answered this for RH5104 (RH5104-009, `sdd/changes/2026-12/rh5104-comment-kinds.md`) with a reason that holds here: the compiler never reads such a comment as documentation. The alternative is the text clause in that mode.
- The boundary of answer 1 is stated once in FMT-PIPE-010; SHARED-FIX-007 says it is no difference it counts. The alternative, a condition inside FMT-SPACE-046 only, would leave SHARED-FIX-007 contradicting the answer.
- A comment that the formatting leaves behind a token inside the result, as in a body that gets braces, counts as inside and gets its space, following FMT-PIPE-010's existing treatment of such a comment.

## Follow-up candidates

_None._

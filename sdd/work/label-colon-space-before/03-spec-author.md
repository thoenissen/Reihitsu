Role: spec author
Commit: 59775f82
Verdict: spec written

Written on the maintainer's answer in `00-lead.md` (option A). Change doc: `sdd/changes/2027-01/label-colon-space-before.md`, `Status: Draft`.

## Changed requirements

- FMT-SPACE-047 — No space in front of a label's colon — added (next free number on `main`; the lead confirms the final one). It stands in `sdd/specs/formatter/horizontal-spacing.md`, the ledger, the change doc, and the `Uses` row and table of `sdd/specs/shared/comment-spacing.md`.
- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed: the rule order names FMT-SPACE-047 next to FMT-SPACE-042.
- FMT-SPACE-042 — One space behind a label's colon in front of the statement on its line — clarified: points to FMT-SPACE-047 for the gap in front of the colon.
- SHARED-TOUCH-002 — A token that takes no space on a side next to code may touch a comment on that side — changed: the table names a label's colon; the example shows both label kinds.
- SHARED-TOUCH-003 — Where the author's spacing is kept, the token's usual form decides — changed: the label's colon is gone from the list and the example. RH6025's reports stay the same.

## Examples for the tests

- FMT-SPACE-047: all four examples (label kinds; comments; code aligned behind the colon; line breaks and colons that end no label).
- SHARED-TOUCH-002 and SHARED-TOUCH-003: both examples changed. Tests tagged SHARED-TOUCH-003 exist in `RH6025CommentsMustNotTouchCodeSpecExampleTests`, `RH6025CommentsMustNotTouchCodeTokenTests`, `CommentTouchesCodeSpacingSpecExampleTests`, and `CommentTouchesCodeSpacingTests`.
- Change doc, *Code fixes*: RH3202 (`L: M();`) and RH5417 (`L :M(x);` kept).
- Existing expectation that contradicts the new output: `SwitchSectionBlockBehindCommentTests.CommentBehindTheLastLabelDecidesForEveryKindOfLabel` expects `case int y when y > 5 /* g h */ :`; FMT-SPACE-047 gives `case int y when y > 5 /* g h */:`.

## Examples checked

- FMT-SPACE-047, inputs: `scripts/compile-fixture.sh` compiles all four. `scripts/format.sh`, run twice, is stable. Today's output is the *Before* of the change doc.
- FMT-SPACE-047, outputs: derived from today's output by removing the space in front of the label colons, and in the aligned example one column in front of `b`. All compile, and `scripts/format.sh` leaves them unchanged. The change itself is not built, so the step from input to output is not run.
- FMT-SPACE-047, line breaks and other colons: `scripts/format.sh` leaves the input unchanged today.
- FMT-SPACE-047, aligned example: with `L: M(a,` and `b` one column too far right, `scripts/format.sh` moves `b` under `a`.
- Named-argument sibling: `M(a /* c */ : a)` gives `M(a /* c */: a)` today.
- SHARED-TOUCH-002: 34 diagnostics of RH6025 for 34 marked spans; the fix gives the second block (`scripts/apply-fix.sh RH6025 <dir> --max-iterations 60`); both blocks compile.
- SHARED-TOUCH-003: 8 diagnostics for 8 marked spans; the fix gives the second block; both blocks compile.
- RH3202: today's fix writes `L : M();`. The *After* is derived. RH5417: today's fix writes the block shown, with `L :M(x);` kept.
- RH3208 on `L : int F(int a,` ⏎ `int b) => a + b;`, for information: today's fix keeps the gaps in front of the local function and leaves `int b` under `int a`. FMT-PIPE-010 and FMT-PIPE-017 demand the same after the change.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because no test covers FMT-SPACE-047 yet.

## Output questions

_None._

## Internal choices

- A new requirement instead of a clause in FMT-SPACE-042. The two gaps have different reasons and treat comments differently. Alternative: extend FMT-SPACE-042.
- The label's colon moves from SHARED-TOUCH-003 to SHARED-TOUCH-002, because SHARED-TOUCH-003 covers only tokens whose spacing no requirement decides. Alternative: none that keeps SHARED-TOUCH-003 true.
- FMT-SPACE-047 stands at FMT-SPACE-042's place in the rule order, in front of the no-space rules. No conflict with another rule was found. Alternative: any other place.
- `Code owners` is unchanged: `LabelColonSpacingRule` and `LabelColonSpacingUtilities` are listed. A new rule type would have to be added there and in `sdd/specs/README.md`.
- No rule page and no new non-goal: no analyzer checks the gap, and RH6021's non-goal already leaves a label's colon out.

## Follow-up candidates

_None._

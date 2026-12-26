Role: spec author
Commit: 063f2ba
Verdict: spec written

## Changed requirements

- RH5104-012 — The fix is withheld when the code around the comment would read differently once it touches — clarified: the third bullet and the end of the `Why:` (skeptic findings 1 and 2, decision 5 in `00-lead.md`). The normative sentence, the other bullets, and the examples are unchanged.
- Header of `RH5104.md`: `Uses` gains SHARED-TOUCH-002 and RH6025-004, which the `Why:` now names.

## Examples for the tests

RH5104-012: the three examples of `01-spec-author.md`, unchanged. No example block was added for the third bullet; its two offered cases are under *Examples checked*.

## Examples checked

Each fixture compiles (`scripts/compile-fixture.sh`) and was run under LF and CRLF, with the same result for both.

- Third bullet, `scripts/apply-fix.sh RH5104` on two comments, the second spanning lines (`a = a -/* 1 */ /* 2⏎*/ -b;`): both move, the line break stays, `fixed`.
- Third bullet, the same command on `return a/* 1 *//* 2 *// b;`: both move, `return a/ b;`, `fixed`.
- `Why:`, `scripts/apply-fix.sh RH6025` on the withheld example: all 8 comments are fixed and get a space in front.
- `Why:`, `scripts/apply-fix.sh RH5104` on the code RH6025 gives there: all 8 comments move, the tokens stay apart, `fixed`.
- `Why:`, `return -/* c */ -b;`: RH6025 gives `no-diagnostic`; RH5104 gives `return --b;` today, which the requirement withholds.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which names only RH5104-012; it stays until the first test tagged with the ID exists. The run came before a last rewording of the two sentences, which changed no requirement ID.

## Output questions

_None._

## Internal choices

- The `Why:` names SHARED-TOUCH-002 as well as RH6025-004, because the prefix-operator exception is specified there. The alternative, RH6025 alone, leaves the exception without its source.

## Follow-up candidates

_None._

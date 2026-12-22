Role: spec author
Commit: 71eaaeb08c675aaf0585c84181b29954e38999db
Verdict: spec written

Repair round 1, finding 1 of `07-spec-checker.md`. It holds: `SpacingPolicy` asks `NoSpaceSpacingRule`, which decides FMT-SPACE-045, before the comma rule and before `RangeOperatorSpacingRule`; the order in FMT-SPACE-002 did not say so. The changes serve thoenissen/Reihitsu#2040 and thoenissen/Reihitsu#1556 alike. The prompt carried no intended fix, cause, or hoped-for verdict; the finding's suggestion was checked against the code.

## Changed requirements

- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — clarified: the no-space entry of the order names FMT-SPACE-045 for the gap behind a comment that follows an opening bracket or a `->`. No output changes.
- Change doc `sdd/changes/2026-12/space-behind-bracket-comment.md`: FMT-SPACE-002 is an affected requirement, and the decision *Decided by the token that asks for no space* names the order. No visible output change is added or altered.

FMT-SPACE-013, FMT-SPACE-040, and FMT-SPACE-045 stay as they are: with the order, FMT-SPACE-045 decides `b[/* c */ ..2]` before FMT-SPACE-040. The other specs that name FMT-SPACE-002 do not repeat the order's entries (`rg`).

## Examples for the tests

None new; the existing tests of FMT-SPACE-045 cover the case.

## Examples checked

- FMT-SPACE-002 and FMT-SPACE-045, a fixture for the order, with `scripts/format.sh` on this branch: `b[/* c */ ..2]` stays, `b[/* c */.. 2]` becomes `b[/* c */ ..2]`, `b[ .. 2]` becomes `b[..2]`. The output compiles (`scripts/compile-fixture.sh`).
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- FMT-SPACE-045 is named inside the no-space entry, not as an entry of its own: one rule decides both, and between them FMT-SPACE-045 itself says which applies.

## Follow-up candidates

_None._

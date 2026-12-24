# Lead — RH5308 parenthesized nested conditional

- **Issue:** thoenissen/Reihitsu#2135, `agent-filed` (goals are proposals). The premise is about a diagnostic, which is visible output.
- **Slug:** `rh5308-parenthesized-nested`; branch `claude/wizardly-pasteur-rkyr2r`; PR thoenissen/Reihitsu#2471 (draft).
- **Intake check:** goal does not hold on `main` (9d4b0ff). `scripts/apply-fix.sh RH5308` on the issue's input, under LF and CRLF: only `w` (no parentheses) is reported and fixed. Not reported: `v` (`? (b ? 1 : 2)`), `t` (`: (b ? 2 : 3)`), doubled parentheses, and `(b ? 1 : 2) + 1` as a branch. `scripts/format.sh` spreads `v`, `t`, the doubled form, and `a ? (b ? 1 : 2) : 3` on one line; it keeps `(b ? 1 : 2) + 1`.
- **Accepted change docs:** `2026-12/parenthesized-conditionals-and-case-patterns.md` leaves the report expressly to a change of its own, so the goal contradicts none. `2026-12/layout-fix-parts-keep-their-code.md`, question 7, holds an answer on RH5308's fix and a conditional in parentheses.
- **Lane:** behavior-change — the shapes a rule reports change, and the issue names an output question. All roles run; none is skipped.
- **Maintainer clarifications:** none. Both issue comments carry the agent footer; they are proposals.

## Maintainer answers

Questions as worded in `01-spec-author.md`, *Output questions*.

- **Question 1: A.** A branch that is a one-line conditional in parentheses, one pair or several, at any depth of nesting, is reported inside a conditional that spans several lines, and the fix spreads it. A conditional that is only a piece of the branch, and a conditional written on one line as a whole, stay unreported.
- **Question 2: A.** One diagnostic for the whole conditional, on the first misplaced operator, and one fix that lays out all of it, the parts in parentheses included; it is offered in a tuple and in a `for` header too. This replaces the earlier decision that the outer fix keeps the part in parentheses on one line (`2026-12/layout-fix-parts-keep-their-code.md`, change 7).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Done: spec author, `shape question` (`01-spec-author.md`), answered 1A and 2A. Next: spec author, full draft; then the skeptic.

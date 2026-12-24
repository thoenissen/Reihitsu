# Lead — RH5308 parenthesized nested conditional

- **Issue:** thoenissen/Reihitsu#2135, `agent-filed` (goals are proposals). The premise is about a diagnostic, which is visible output.
- **Slug:** `rh5308-parenthesized-nested`; branch `claude/wizardly-pasteur-rkyr2r`; PR thoenissen/Reihitsu#2471 (draft).
- **Intake check:** goal does not hold on `main` (9d4b0ff). `scripts/apply-fix.sh RH5308` on the issue's input, under LF and CRLF: only `w` (no parentheses) is reported and fixed. Not reported: `v` (`? (b ? 1 : 2)`), `t` (`: (b ? 2 : 3)`), doubled parentheses, and `(b ? 1 : 2) + 1` as a branch. `scripts/format.sh` spreads `v`, `t`, the doubled form, and `a ? (b ? 1 : 2) : 3` on one line; it keeps `(b ? 1 : 2) + 1`.
- **Accepted change docs:** `2026-12/parenthesized-conditionals-and-case-patterns.md` leaves the report expressly to a change of its own, so the goal contradicts none. `2026-12/layout-fix-parts-keep-their-code.md`, question 7, holds an answer on RH5308's fix and a conditional in parentheses.
- **Lane:** behavior-change — the shapes a rule reports change, and the issue names an output question. All roles run; none is skipped.
- **Maintainer clarifications:** none. Both issue comments carry the agent footer; they are proposals.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Done: spec author, `shape question` (`01-spec-author.md`). Waiting for the maintainer: its questions 1 and 2, asked in the chat with unchanged labels. Next: record the answers here, continue the spec author with them for the full draft.

# Lead — RH5011, `break` with a trailing comment above a directive

- Slug: `rh5011-break-comment-directive`
- Branch: `claude/issue-2626-break-comment-above-directive`; PR: thoenissen/Reihitsu#2636 (draft)
- Issue: thoenissen/Reihitsu#2626
- Intake check: `scripts/apply-fix.sh --diagnostics-only RH5011` on the issue's input, on `fdd8624`: the `break; // done` above `#if X` is reported in LF and CRLF, the same switch without the comment is not. The goal does not hold yet.
- Lane: behavior-change. The issue asks for a changed diagnostic, and RH5011-002 as written exempts a directive only when it is the first trivia behind the semicolon.
- Roles: all of the lane; none skipped.
- Started by the coordinator session (`@parent`).

## Maintainer answers

None yet in this session's chat. The issue states a maintainer decision of 2027-01-02; by `sdd/policy.md`, *Issue intake*, it counts as a proposal.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Done: claim, intake check, lane, spec author (`01-spec-author.md`, shape question), skeptic's table check (`02-skeptic.md`, table checked with corrections).
- Waiting: the maintainer's answer to the run's first batch, question 1 (which comments between a `break` and a directive leave it unreported; A recommended), asked in the chat with the skeptic's corrected wording and rows. The batch ends with the standing offer.
- Next: record the answer, then continue the spec author with it for the full draft, then a fresh skeptic for the full pass.

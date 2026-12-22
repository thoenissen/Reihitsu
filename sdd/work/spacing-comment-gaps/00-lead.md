# Lead — spacing-comment-gaps

- Issue: thoenissen/Reihitsu#1078 (`agent-filed`: goals are proposals)
- Branch: `claude/upbeat-lovelace-i6of8l`; draft PR thoenissen/Reihitsu#2440
- Lane: `behavior-change` — the issue asks that diagnostics reported today are no longer reported; needs a change doc.
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator).

## Intake check

Run on `main` (1787428) with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike. The goal does not hold yet:

- Issue body: RH6003, RH6006, RH6007, RH6011, RH6012 — every named input is reported.
- Comment 1 (agent text): RH6013, RH6014, RH6015, RH6016 (all three forms), RH6017, RH6018, RH6019, RH6020, RH6022 — the same-line input of each is reported; the `after a comment line` variants were not run.
- Comment 2 (agent text): RH6021 — `class G :/* c */ B` is reported; so is `class H /* c */: B`.
- RH6004, RH6023, and RH6024 report nothing on the fixture; other rules were not run.

## Clarifications

- The issue body records a maintainer decision (2026-10-18): whitespace between a comment and the token a spacing rule checks is not reported. The body and both comments are agent-written; the comments carry the agent footer and are proposals: the first names more rules of the same shape, the second extends the decision to a missing space next to a comment (RH6021) and says thoenissen/Reihitsu#1160, a separate open issue for a new rule, takes over that missing space.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Spec author handed over `shape question` (01-spec-author.md, f22d54b). First batch asked in the chat, waiting for the answer:

1. Which spacing rules stop reporting a gap that touches a comment: 1A all (recommended), 1B only the rules the issue and its comments name, 1C all, but only where the formatter leaves the gap as written.
2. RH6016 and RH6021, comment on one side and wrong spacing on the other: 2A the fix is offered for the side without the comment (recommended), 2B the fix stays withheld.

Next: record the answers, then continue the spec author with the full draft (its context is large, so by the lead playbook's table a fresh one when its cache is cold).

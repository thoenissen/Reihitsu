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

1. Which spacing rules stop reporting a gap that touches a comment (question 1 of 01-spec-author.md): **1A** — every spacing rule, RH6001 to RH6024 (complete list), in both directions (whitespace that should not be there, and missing whitespace). A gap without a comment, and whitespace that a line break separates from the comment, stay reported. Accepted with it: RH6001, RH6002, RH6005, RH6009, and RH6010 lose the fixes they offer next to a comment today, no rule reports the missing space until thoenissen/Reihitsu#1160 is built, and the formatter does not change.
2. RH6016 and RH6021 (complete list), a comment on one side of the token and wrong spacing on the other: **2A** — the token stays reported for the side without the comment, and the fix is offered and corrects only that side (`class D:/* c */ B` gives `class D :/* c */ B`; `s . /* c */ Length` gives `s. /* c */ Length`).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Spec draft written (02-spec-author.md, e7d4d18, f946b61). Open output question for the batch before the test implementer: RH6002 also checks both sides of its token, but answer 2 named RH6016 and RH6021 as the complete list. `M(a ,/* c */b)`: A (recommended) the fix gives `M(a,/* c */b)`; B it gives `M(a,/* c */ b)` as today. The draft is written on A.

Next: skeptic (03-skeptic.md), then ask the batch.

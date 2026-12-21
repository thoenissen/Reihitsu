# Run: disabled-text-line-endings

- **Issues:** thoenissen/Reihitsu#1394 — `agent-filed`.
- **Intake check (text goal, read on `main` at 6890905):** the issue's update says only item 12 remains. Item 8 is stated by RH5111-005 and item 10 by SHARED-FIX-007 (*The fixes it applies to*). Item 12 does not hold yet: SHARED-FIX-008 names literals and the text of comments other than documentation comments as the line breaks that stay, and does not name disabled text; FMT-PIPE-007 and SHARED-FIX-003 do name it.
- **Slug:** `disabled-text-line-endings`. **Branch:** `claude/busy-wozniak-06mo5m`. **PR:** thoenissen/Reihitsu#2407 (draft).
- **Lane:** tests (specs and tests for existing behavior). The issue proposes docs, but its "Done when" allows a characterization test, so the run is claimed as tests from the start (`squad/lead.md`, section 3).
- **Roles run:** spec author, skeptic, test implementer, cleaner, spec checker, validator. **Skipped:** implementer and auditor — the lane has none.

## Maintainer clarifications

- Round 9, item 12 (thoenissen/Reihitsu#912, sources thoenissen/Reihitsu#1363 Q4), option (a): today's behavior is confirmed; a fix does not normalize line endings inside disabled text.

## Facts for every role

- thoenissen/Reihitsu#959 is open and proposes that the formatter normalizes line terminators inside block comments and disabled text (`sdd/specs/formatter/line-endings.md`, Non-goals, points to it). It is not built and has no accepted change doc.
- thoenissen/Reihitsu#1380 and thoenissen/Reihitsu#1377, which the issue asks to coordinate with, are closed.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Next step: spec author.

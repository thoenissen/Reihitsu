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
| 1 | Spec | Main example RH5403 or the issue's RH4106 | RH5403, with RH4106 as a sentence | The rename leaves the disabled text outside the code it changes | Spec wording | 3914b6f |
| 2 | Spec | Clarify the paragraph on moves without the formatter too | Yes | Both paragraphs then list the same kinds of content | "Any line break" already covered it | 3914b6f |
| 3 | Spec | Name disabled text in SHARED-BRACE-003, RH7004, RH7309 | No | They refer to SHARED-FIX-008 and already say "a line break other than" | Spec wording | – |
| 4 | Skeptic | `Why:` says the fix "does not read" disabled text | Reword to what SHARED-FIX-009 allows | Contradicts SHARED-FIX-003 and SHARED-FIX-009 | A `Why:` text | 82683a1 |
| 5 | Skeptic | Directive line breaks: "gets the detected line ending like any other" lacks the scope | Limit it to the code the fix changes; it counts in the detection everywhere | Breaks on directive lines outside that code stay, as the paragraph's scope sentence says | States today's output | 82683a1 |

## Follow-up candidates

None.

## State

- Spec author done (3914b6f, no open questions). Skeptic done (b836c27, proceed). Spec amended (82683a1). Tests written (07b5efd). Cleaner done (43c52e7, clean). Spec checker done (2c6e2f1, consistent). Next step: validator, then publish.

# Lead — diag-004-partial-wording

- Issue: thoenissen/Reihitsu#1615, `agent-filed`; no comments.
- Branch `claude/focused-pascal-iimj3c`, PR thoenissen/Reihitsu#2406 (draft).
- Lane: **docs** — the issue asks for spec wording only, no behavior change, no new requirement.
- Roles: spec author, spec checker. Skipped by the lane: skeptic, test implementer, implementer, cleaner, auditor. The validator is skipped when the diff is build-free and touches no rule page.

## Intake check

Text goal, read on `main` at 6890905: does not hold yet. In `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-004:

- the second paragraph now also names RH8201 and RH8203 (added after the issue was written), but SHARED-NESTED-002's per-part reports are named nowhere;
- RH8306's summaries are named nowhere;
- the last paragraph on "members and regions that one part holds" does not say where the region a partial member's part lies in is decided.

The goal agrees with the accepted change doc `sdd/changes/2026-11/documentation-rules-reported-elements.md`, which keeps RH8306 out of the per-part paragraph.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Where are SHARED-NESTED-002's per-part reports named? | In a paragraph of their own, not in the second paragraph's list as the issue proposes | The list is of text a part writes; a nested part is reported as a declaration | Spec wording only | 18c68fa |
| 2 | Spec author | Where is RH8306 named? | In the last paragraph, pointing to RH8306-001 | The accepted change doc keeps it out of the per-part paragraph | Spec wording only | 18c68fa |
| 3 | Spec author | Change SHARED-NESTED-002 too? | No | It already states the per-part report | Spec wording only | – |

## Follow-up candidates

_None._

## Next step

Spec author done (18c68fa), lane check confirmed docs. Spec checker next, then publish; the validator is skipped.

# Lead — rh7501-blank-before-break

- Issue: thoenissen/Reihitsu#1437 — RH7501 fix drops the blank line before the moved `break` (behavior change). Label `agent-filed`: its goals are proposals. Milestone 1.8.0.
- Branch: `claude/pensive-galileo-z1c4a6` (session-designated). Draft PR: thoenissen/Reihitsu#2201.
- Slug: `rh7501-blank-before-break`.
- Lane: `behavior-change`. Reason: the issue asks for a changed code-fix result of RH7501 (a visible output) and a change of RH7501-004, which today states it does not decide the fix for a `break` with a blank line in front of it; that needs a change doc and a production change.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH7501` on `main` (1cff47b) with a switch section `case 1: { A(); <blank> break; }`: the fix is offered and gives `{ A(); }`, a blank line, then `break;` — under LF and CRLF. The goal (no blank line between `}` and `break`) does not hold yet; the run goes on.

## Issue context (summarized)

- The issue says the maintainer chose, in a round of open-question decisions tracked on thoenissen/Reihitsu#912 and thoenissen/Reihitsu#1305 (Q10, option B), that the RH7501 fix drops the blank line in front of the `break`, as a stated exception to principle P14a. The comments recording this on #912 and #1305 carry the agent footer, so they are agent text, not a verified maintainer clarification; the visible output change is asked as an output question before the test implementer.
- The related bug part, thoenissen/Reihitsu#1332, is closed.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: spec author handed over `shape question` (01-spec-author.md, ed37fd9); Q1 and Q2 asked to the maintainer as the first batch.
- Next: record the answers, continue the spec author with them for the full draft.

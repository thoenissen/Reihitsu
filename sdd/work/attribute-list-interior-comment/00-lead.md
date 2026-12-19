# Run: attribute-list-interior-comment

- Issue: thoenissen/Reihitsu#2063 — `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/wonderful-carson-b23c5f` (session-designated). Draft PR: thoenissen/Reihitsu#2337.
- Slug: `attribute-list-interior-comment`.
- Lane: behavior change — the issue asks to decide (and change) where the formatter places an attribute list that holds a comment or directive between its brackets (FMT-BREAK-027 leaves it unspecified), and how RH5530 / the RH55xx family relates to it. Requested changed behavior of the formatter's visible output, so a change doc is expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-ups are marked `issue`. None skipped.

## Intake check

Ran on `main` d459ad6 with the issue's input in a temp directory:

- `scripts/format.sh`: output keeps `[System.Obsolete /* c */] get;` on the accessor's line, as the issue says.
- `scripts/apply-fix.sh RH5530` on that output: RH5530 reports, `no-fix-offered` under LF and CRLF.

Result: the goal does not hold yet; the run goes on.

## Maintainer clarifications

- Triage comment (2026-12-01, by the maintainer): milestone 1.8.0, to be run on its own after #1557 and #1549 (both closed). Nothing on the output itself.
- The issue's text frames the placement as an open output question for the maintainer (option A: the list starts its own line; option B: keep today's output, specify it, and make RH5530 not report it). Not answered yet.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn spec author (01).

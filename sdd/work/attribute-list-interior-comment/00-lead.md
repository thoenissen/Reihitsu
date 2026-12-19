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
| 1 | spec author 01 | Placement of an attribute list with a comment or directive between its brackets (01, question 1, A vs B) | 1A: placed like every other list, both directions — unless the maintainer picks 1C (escalation 10) | Spec author's recommendation; comment stays inside the brackets, output becomes clean for the placement rules | Rare shape (`maintainer.md`, *Rare shapes are the lead's*): no corpus hit in `src/` or Scruffy, damages no user code; listed in PR `Review notes` | pending |
| 2 | spec author 01 | Placement code fixes on such a list (01, question 2) | 2A: offered, rewriting only the gap behind `]` — only under 1A | Spec author's recommendation; fix then writes what the formatter writes | Rare shape, same facts as row 1; listed in PR `Review notes` | pending |
| 3 | spec author 01 | Change doc required? | Yes | Intended formatter and code-fix output changes | Internal | pending |

## Follow-up candidates

- 01: `[/* c */ A]` loses the space behind the comment — rare shape, no damage → `register`.
- 01: `[A /* c */, B]` not split, one-attribute-per-list rule reports with no fix — rare shape, no damage → `register` (unless 1C).

## Worklist / next step

- Done: spec author 01 (`shape question`), commit ef3bdfb.
- Waiting: escalation 10 (declare the shape unsupported, option 1C) asked to the maintainer as the run's first batch; 1A/2A decided as rare shapes unless overruled.
- Next: continue spec author 01 with the answer for the full draft.

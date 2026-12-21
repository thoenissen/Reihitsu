# Run token-alone-joins — lead record

- Issues (prompt order): thoenissen/Reihitsu#2103, thoenissen/Reihitsu#2104, thoenissen/Reihitsu#2108 — all three carry `agent-filed`; their goals are proposals.
- Branch: `claude/kind-planck-3e4mgj` (designated by the session). Draft PR: thoenissen/Reihitsu#2382.
- Slug: `token-alone-joins`.
- Lane: behavior change, for every issue. Each asks for a changed formatter output (a join of a line break that leaves a token alone on its line), a visible output that needs a change doc. Shared mechanism: the line-break phase's joins (`sdd/specs/formatter/line-breaks.md`). One change doc may cover all three (shared cause).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when candidates are marked `issue`. None skipped.

## Issues

- #2103 — `yield⏎return 1;` and `yield⏎break;`: should the two keywords be joined?
- #2104 — a range operator `..` on its own line outside an index/list (`var r = 1⏎..⏎2;`): joined on both sides, a continuation line starting with `..`, or kept.
- #2108 — the `;` of a member or directive on its own line (`using System⏎;`, `abstract void M()⏎;`, `record R(int X)⏎;`): joined onto its declaration's line. Done-when includes a comment or directive in front of the `;`.

## Intake check (scripts/format.sh on main a3b5b25, fixtures in /tmp/intake)

- #2103: goal does not hold — both second keywords stay on their own line.
- #2104: goal does not hold — `..` stays on its own line.
- #2108: goal does not hold — all three `;` stay on their own line.

## Clarifications on the issues

Each issue has a comment (maintainer's account, agent footer) recording a "maintainer decision, 1.9.0 question round": #2103 → join (option A); #2104 → join both sides, tight (`1..2`; question 6 row f makes the range operator tight everywhere); #2108 → join each `;` (option A). By `sdd/policy.md`, *Issue intake*, a comment with the agent footer is agent text, not a maintainer clarification, so these are recorded proposals; each issue's main question is asked again in the first output batch (precedent: run async-arrow-join, where the maintainer confirmed such a recorded answer). A third comment on each records the triage decision to run the three together.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: claim, intake check, lane claimed.
- Next: spec author (01).

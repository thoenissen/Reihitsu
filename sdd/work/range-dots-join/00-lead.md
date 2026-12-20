# Lead — range-dots-join

- Issue: thoenissen/Reihitsu#2360 — Formatter: line-break join glues two `..` tokens into `....`. Labels `bug`, `formatter`, `agent-filed` (goals are proposals). No comments.
- Branch: `claude/exciting-heisenberg-9g2ux1` (session-designated). Draft PR: #2374.
- Slug: `range-dots-join`.
- Intake check: `scripts/format.sh` on the issue's input (temporary directory) on `main` fbb4eb8 writes `var q = a[1....2];` and `var r = a[....];` — the goal does not hold yet; the run goes on.
- Lane: **bug fix** — a reported observed-versus-expected difference in formatter output.
- Roles: skeptic (premise and reachability), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator. Spec author skipped unless a clarification is needed.
- Timing log: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log`.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Worklist

- Next: skeptic.

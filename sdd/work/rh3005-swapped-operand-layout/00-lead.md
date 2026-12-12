# Lead — rh3005-swapped-operand-layout

- Issue: thoenissen/Reihitsu#2253 — RH3005 swapped operand keeps its multi-line layout as the formatter lays it out. Labels: `bug`, `analyzer`, `agent-filed` (goals are proposals). Milestone triage comment is agent text, no maintainer clarification.
- Slug: `rh3005-swapped-operand-layout`
- Branch: `claude/bold-ramanujan-0ir6zd` (session-designated). Draft PR: #2282.
- Lane: **bug fix** — reported observed-versus-expected difference against the unchanged requirement SHARED-FIX-007 (`sdd/specs/shared/code-fixes.md`).
- Roles: skeptic → test implementer (reproduction + matrix) → implementer → cleaner → spec checker → auditor → validator. Spec author only if a clarification is needed.

## Intake check

`scripts/apply-fix.sh RH3005` on main (dc12bb4), fixture `var b7 = 1 < Get(x,\n _a);` with `_a` aligned under `x`: under LF and CRLF the fix yields `var b7 = Get(x,` / `_a) > 1;` with `_a` left at its old column (4 columns right of the new anchor). Goal does not hold yet — run goes on.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Last step: claim, intake check.
- Next: skeptic.

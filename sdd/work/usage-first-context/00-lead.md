# Run: usage-first-context

- Issue: thoenissen/Reihitsu#2006 — `agent-filed` (goals are proposals). Labels: maintenance, agent-filed.
- Slug: usage-first-context
- Branch: claude/magical-franklin-fofcsx (designated by the session)
- PR: #2009 (draft claim)
- Lane: tooling — the change is to `scripts/usage.sh` and its documentation in `scripts/README.md` (and possibly `squad/` docs), all classified as tooling or text by the lane-check table.
- Roles run: implementer, cleaner, spec checker, auditor, validator.
- Roles skipped: spec author, skeptic (the tooling lane runs neither); test implementer — `scripts/usage.sh` has no tests in any test project (no test references it), so the lane's "when the tool has tests" condition does not hold.
- Maintainer clarifications: none beyond the issue.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Run the test implementer? | Skip | `scripts/usage.sh` has no tests anywhere in the repository | Tooling only; no end-user surface | — |

## Follow-up candidates

None yet.

## State

- Last step finished: auditor pass; audited SHA 18bc3d18f3793057822a83c35f6c16b3a4ea531b (base 6bb4a8a). Two non-blocking hints, not taken (pre-existing JSON behavior; unreachable "-" branch).
- Next: validator, then publish.

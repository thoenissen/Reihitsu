# Run: special-cases-scope

- Issue: thoenissen/Reihitsu#2269 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.8.0.
- Branch: `claude/hopeful-hawking-owy8qm` (session-designated). Draft PR: #2299.
- Slug: `special-cases-scope`.
- Lane: **tooling** — the issue changes only `sdd/policy.md` and `squad/*.md`, which the lane-check table classifies as tooling.
- Roles run: implementer → spec checker → auditor → validator.
- Roles skipped: spec author, skeptic (not in the tooling lane); test implementer (the changed files are instructions, no tool with tests changes); cleaner (no C# or build file changes).
- Intake check: text goal, read on `main` at 851157a. `sdd/policy.md` line 15 says the rule is the one statement "for code fixes and the formatter" but nowhere states that analyzer analysis code is outside it; `squad/maintainer.md` escalation 9 names "a new type" with no scope limit. The goal does not hold yet; the run goes on.
- Maintainer clarifications: none. The only comment (triage, milestone 1.8.0) carries the agent footer, so it is agent text.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Last step: claim, prepare, 00-lead.md.
- Next: implementer.

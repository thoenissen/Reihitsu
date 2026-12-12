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
| 1 | implementer | Does escalation 9 still apply to a structural change in analyzer analysis code? | No: escalation 9 is scoped to code fixes and the formatter; analysis code gets the ordinary design review | The issue's Done when states the rule's scope is code fixes and the formatter, not analysis code; the triggering case was a new type in analysis code | Agent instructions only; no visible surface changes | 2f3e729 |

## Follow-up candidates

None.

## State

- Last step: implementer (01-implementer.md, verdict tests pass).
- Next: spec checker.

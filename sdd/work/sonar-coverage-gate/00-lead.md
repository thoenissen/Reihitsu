# Run: sonar-coverage-gate

- Issue: thoenissen/Reihitsu#2381 — SonarCloud: new-code coverage gate reflects the coverage the test suite executes. Labels `maintenance`, `agent-filed`: its premise, goals, and "Done when" are proposals. No comments.
- Branch: `claude/elegant-goldberg-nyannk` (session-designated). Draft PR: #2386.
- Intake check: none. The issue's input is the CI job `.github/workflows/SonarCloud.yml` and SonarCloud's report; no repository script runs it, and its goal is not a text goal. The tooling lane runs no skeptic; the implementer establishes the cause and reports it in its handover.
- Lane: **tooling**. The issue changes the coverage collection in `.github/workflows/` (and possibly `binaries/`, build files), all classified as tooling; no visible surface is involved.
- Roles: implementer → cleaner (only if a C# or build file changes) → spec checker → auditor → validator. Skipped: spec author, skeptic (not in the tooling lane); test implementer (the workflow has no tests; runs only if the change touches a tool with tests).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Test implementer for a workflow change | Skipped unless the change touches code with tests | Tooling lane runs it only when the tool has tests; a GitHub workflow has none | CI configuration only | – |

## Follow-up candidates

None yet.

## State

- Last step: claim, lane claimed.
- Next: implementer.

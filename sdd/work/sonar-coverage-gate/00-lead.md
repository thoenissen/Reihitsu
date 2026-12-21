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
| 1 | Lane | Test implementer for a workflow change | Skipped | Tooling lane runs it only when the tool has tests; the diff changes only a workflow and a dotnet-coverage settings file | CI configuration only | – |
| 3 | Audit | Comment finding #1 of 03-auditor.md in `.github/dotnet-coverage.settings.xml` | Route to a fresh cleaner; the text-only proof does not cover XML, so it runs as repair round 1 (cleaner, spec checker, auditor on the repair, validator) | lead.md section 7 | Comment in a CI settings file | – |
| 2 | Implementer | Cleaner | Skipped | Diff changes no C# file and no file the build reads (lanes.md) | CI configuration only | – |

## Follow-up candidates

None yet.

## State

- Last step: auditor pass with one comment finding (03-auditor.md); audited SHA c392dbc, base a3b5b25.
- Next: repair round 1 — cleaner fixes the comment, then spec checker, auditor on the repair, validator.

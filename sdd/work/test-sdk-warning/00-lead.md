# Lead — test-sdk-warning

- Issue: thoenissen/Reihitsu#2356 — `agent-filed` (goals are proposals). Labels: maintenance, tests. Milestone 1.9.0.
- Branch: `claude/loving-maxwell-t8rsax` (session-designated). Draft PR: #2369.
- Slug: `test-sdk-warning`.
- Lane: **tooling**. The issue changes test-project `*.csproj` files and/or `scripts/test.sh`; the lane-check table classifies both as tooling. No visible surface (`squad/maintainer.md`) is involved.
- Roles: test implementer (the tool has tests: `scripts/test.sh` is covered by `Reihitsu.ArchitectureTests`; it decides whether a test is warranted — "no new test" is a valid outcome), implementer, cleaner (a `*.csproj` is a build file), spec checker, auditor, validator. Skipped by the lane: spec author, skeptic.
- Maintainer clarifications: none (no comments on the issue).

## Intake check

`scripts/test.sh --project core` on `main` (4826d71) prints, once per test project run:

```
VSTEST_ARTIFACTS_DIRECTORY environment variable was not found, falling back to a user-private temporary directory. This is most likely caused by an outdated Microsoft.NET.Test.Sdk package reference in the test project.
```

The goal does not hold yet; the run goes on. All eight test projects reference `Microsoft.NET.Test.Sdk` 18.12.0. SDK used: 11.0.101.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Last step: claim, intake check.
- Next: test implementer.

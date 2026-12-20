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
| 1 | Test implementer | Write a test for the warning? | No new test | A nested `dotnet test` run would repeat the validator's default run; a test of the mechanism would not show the effect (01-test-implementer.md) | Tooling only; no visible surface | b9e9bc1 |
| 2 | Implementer | The issue proposes a newer `Microsoft.NET.Test.Sdk`; keep that goal? | Dropped; the fix sets `VSTEST_ARTIFACTS_BASE_DIRECTORY` in `scripts/test.sh` | 18.13.0 still prints the warning; the SDK's `dotnet test` prints it when `/run/user/<uid>` is missing (02-implementer.md). The issue is `agent-filed` and offered the script variable as an alternative | Tooling only | 631b10b |
| 3 | Implementer | Run the cleaner? | Skipped | Tooling lane: the diff changes no C# and no build file (Bash and Markdown only) | Tooling only | — |

## Follow-up candidates

- The SonarCloud workflow calls `dotnet test` directly, so its log may still print the warning where the runner lacks `/run/user/<uid>` (02-implementer.md). Tooling/CI follow-up, not filtered: `issue`.

## State

- Last step: audit passed, audited SHA 03ba875 (handover c6256da). Spec checker consistent.
- Next: validator, then issue manager (one candidate), note, publish.

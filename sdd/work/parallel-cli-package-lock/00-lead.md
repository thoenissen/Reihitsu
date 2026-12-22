# Run: parallel-cli-package-lock

- Issue: thoenissen/Reihitsu#2418, `agent-filed` (goals are proposals). No comments.
- Branch: `claude/laughing-davinci-fbr9vl`; draft PR: 2419
- Lane: **tooling**. The named areas are a `*.csproj` and `scripts/`, both tooling paths in the lane-check table.
- Roles: test implementer, implementer, cleaner (a build file changes), spec checker, auditor, validator.
- Skipped: spec author and skeptic, which the tooling lane does not run.

## Intake check

The goal does not hold yet. On `main` at cbf45cd, three parallel `scripts/trace.sh src/Reihitsu.Cli/Program.cs --no-install` per round, with `src/Reihitsu.Cli/bin/Debug/*.nupkg` deleted before each of 8 rounds: 10 of 24 runs exited with 2, each with
`error : The process cannot access the file '.../src/Reihitsu.Cli/bin/Debug/Reihitsu.Cli.1.8.0.nupkg' because it is being used by another process.`

Reachability: the callers are the repository's own scripts. `format.sh`, `apply-fix.sh`, `compile-fixture.sh`, `lane-check.sh`, and `trivia-free.sh` are named by the issue as expected but not measured.

Where the package is needed: `.github/workflows/release.yml` runs `dotnet build -c Release` and pushes `src/Reihitsu.Cli/**/bin/Release/*.nupkg`.

## Maintainer answers

- None on the issue's outcome. On working style: slow commands are to finish sooner without dropping or thinning any check: independent slow parts run at the same time, and a measuring script takes about a minute unless a reliable answer needs longer. Never overload the machine or make a result less reliable for it. Nothing a role did not create is deleted before looking at it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Test implementer.

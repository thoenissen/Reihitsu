# Run: scripts-build-output-stderr

- Issue: thoenissen/Reihitsu#2417 (`agent-filed`; its goals are proposals)
- Branch: `claude/clever-lovelace-jf98ii`; draft PR: thoenissen/Reihitsu#2427
- Lane: tooling. Only `scripts/`, `scripts/README.md`, and `tests/Reihitsu.Tooling.Test` are named; no production path.
- Roles: test implementer, implementer, cleaner (tests are C#), spec checker, auditor, validator; issue manager when a candidate is marked `issue`. Skipped by the lane: spec author, skeptic.
- Intake check: the goal does not hold on `main` (1eda53f). Read in the files: only `scripts/trace.sh` builds its app with the output on standard error; the seven listed wrappers call `dotnet run` with an implicit build, and `reihitsu_ensure_dotnet` prints its installation message on standard output with `--quiet`.
- Maintainer clarifications: none (the one issue comment is agent text: runs after thoenissen/Reihitsu#2410, which is closed).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Next: test implementer.

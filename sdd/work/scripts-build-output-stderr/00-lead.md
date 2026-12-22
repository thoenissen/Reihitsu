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
| 1 | Tests | Exit code of `verify-text-only.sh` when its own build fails | `2` instead of today's `1` | Its header documents `2` for a tool error and `1` for a completed, failed proof; the issue's "exit codes are unchanged" is about builds with warnings | Scripts are internal tooling, not a visible surface | the implementer's |
| 2 | Tests | Exit code of `format.sh` when its build fails | `2` instead of today's `1`, and its header states it | `1` is the CLI's code for files that need formatting, so a failed build read as a result | Scripts are internal tooling, not a visible surface | the implementer's |
| 3 | Tests | `lane-check.sh` drops the build warnings of the proof it runs | Kept | It prints only the proof's verdict line by design; nothing reaches standard output | Scripts are internal tooling, not a visible surface | none |

## Follow-up candidates

None.

## State

- Done: test implementer (01, reproduced; 30 red cases). Next: implementer.

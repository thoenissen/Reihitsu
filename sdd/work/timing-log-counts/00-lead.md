# Run: timing-log-counts

- Issue: thoenissen/Reihitsu#2439 (`agent-filed`; goals are proposals). Branch `claude/dazzling-keller-80cqdi`, draft PR thoenissen/Reihitsu#2477, base `62a9563`.
- Intake check: the goal does not hold on `main`. `REIHITSU_TIMING_LOG=<tmp> scripts/test.sh --project tooling --filter "FullyQualifiedName~Timing" --logger "console;verbosity=normal"` exits 0 with 30 of 30 tests passed and logs `passed=15 failed=2 skipped=3`. The output holds no one-line summary of the run; it ends with `Total tests: 30` / `     Passed: 30`. Summary-shaped text occurs inside the display names of data-driven tests (`  Passed <Test> ("Failed!  - Failed:     2, Passed:    15, ...",3,...) [54 ms]`).
- Lane: tooling — `scripts/lib/timing.sh`, `tests/Reihitsu.Tooling.Test`, `scripts/README.md`; no production path.
- Roles run: test implementer, implementer, cleaner (test C# changes), spec checker, auditor, validator. Skipped: spec author, skeptic (the lane has none).
- Maintainer clarifications: none. The one issue comment carries the agent footer; it asks to start after thoenissen/Reihitsu#2433, which is on `main` (`1787428`).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | test implementer | Must the crash of a test host at `normal` verbosity, after a raw summary-shaped line, be covered? | No test is required for it. The implementer covers it when the chosen mechanism does so at no extra cost; otherwise it is an accepted limit that `scripts/README.md` states | The run has no counts of its own there, its line already says `result=failure`, and it needs a crash, a non-default verbosity, and raw output of that shape together | The timing log is internal tooling | `8f5f0bf` |
| 2 | spec checker | A non-English `DOTNET_CLI_UI_LANGUAGE` matches neither the summary nor `Total tests:` | Left as on `main`, no follow-up | The log has only ever read the English summary, no repository script sets the variable, and it was derived from reading, not run | The timing log is internal tooling | - |
| 3 | auditor | With `DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION=1` the run's own summary is no longer read and the log says `-` | Accepted | `-` is an allowed value, never a wrong count; nothing in the repository sets the variable | The timing log is internal tooling | - |
| 4 | repair round 1 | Run the validator only after the repair audit? | Both run at the same time, the auditor in its own worktree; the validator runs again if the audit changes a path outside the handovers | The repair adds only two tests, and the two roles do not depend on each other; it saves the wait | Process only | - |

## Follow-up candidates

None.

## State

Last step finished: repair audit passed (audited SHA `eb75b66a620a1fac045a5a676ec093cdd0e04f6f`, `47335a1`). Running: validator (10). Next: publish; no follow-up candidates, so no issue manager.

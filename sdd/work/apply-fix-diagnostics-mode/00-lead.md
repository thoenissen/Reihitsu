# Lead — apply-fix-diagnostics-mode

- Issue: thoenissen/Reihitsu#2159 — `agent-filed` (goals are proposals), milestone 1.8.0.
- Branch: `claude/kind-ride-8lf2xi` (session-designated). Draft PR: #2163.
- Slug: `apply-fix-diagnostics-mode`.
- Lane: **tooling**. Reason: the change touches `scripts/apply-fix.sh`, the code-fix runner in `Reihitsu.Tooling` with its tests, `scripts/README.md`, and squad role files — all tooling paths by the lane-check table.
- Roles run: test implementer (the runner has tests in `Reihitsu.Tooling.Test`), implementer (also writes `scripts/README.md` and the squad role-file lines, all tooling paths), cleaner (C# changes), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane does not run them; no spec covers the tooling).

## Intake check

Ran `scripts/apply-fix.sh RH2009 /tmp/intake` on `main` (RH2009 has no code fix): it exits with `apply-fix: no code fix provider declares 'RH2009' as fixable.` The goal does not hold yet; the run goes on.

## Maintainer clarifications

None. The only comment on the issue is agent text (coordinator ordering: the squad tooling issues #2156, #2157/#2158, then #2159, one at a time). #2156, #2157, #2158 are closed, so this run's turn has come.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Test implementer | Interface of the mode (option name `--diagnostics-only`, output lines, exit codes, `FixtureRunner.CollectDiagnosticsAsync`) — no spec covers the tooling | Accept the interface the tests pin (01-test-implementer.md) | Matches the existing runner's output style and exit-code mapping; `--max-iterations` refused because no fix iterates | Repository tooling only; no shipped surface | acce1b6 |

## Follow-up candidates

None yet.

## State

- Last step finished: test implementer (acce1b6, handover 201499e); lane check confirmed tooling.
- Next: implementer.

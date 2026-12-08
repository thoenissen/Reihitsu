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
| 2 | Implementer | `squad/lead.md` intake check: the implementer dropped "a diagnostic of a rule without a code fix" from the inputs that get no intake check | Keep | The new mode runs that input, so the intake check now reaches it — the issue's own purpose (premises found wrong late) | Squad process text only | 24560d6 |
| 3 | Implementer | `CodeFixTargetResolver.TryResolveAnalyzers` is a new public method | Keep | `Reihitsu.Tooling` is not packaged; no assembly is a public API | Internal API | 24560d6 |
| 4 | Implementer | `squad/roles/issue-manager.md` line 27 also names `apply-fix.sh` for a "before" output | Adjacent fix, taken in | One line in a file of the same kind the run changes; same purpose; lane unchanged | Squad process text only | 30b9eb8 |
| 5 | Implementer | Architecture test `TestSourcesQuoteNoResourceText` fails on literals in `CodeFixRunCommandDiagnosticsOnlyTests.cs` | Route to the test implementer (fresh agent) | A test convention the new test file breaks; expected outputs must read the resource text | Test-only | 3597f98 |
| 6 | Auditor (round 1) | #1 off-by-default rule (RH7305A) reads as `no-diagnostic` | Repair: the runner turns the requested ID on in its temporary project, in both modes; a test on RH7305A pins it | Refusing would leave the one off-by-default rule without the mode the issue asks for; enabling is a cheap config line | Tooling only | ea81e2d |
| 7 | Auditor (round 1) | #2 pinned lines cannot tell title from message, unformatted from formatted, or a one-line from a multi-line span | Repair: test implementer adds a test on a rule whose message has arguments and a span that crosses a line | Same requirement as the mode's output line | Tooling only | 6d73a08 |
| 8 | Auditor (round 1) | #3 `options` doc omits `ExceedingLanguageVersion`; hint: RH0001, RH0002, RH2109 take input outside the C# file | Repair: implementer fixes the doc and adds one README line on rules this mode cannot show | Small, in files the run changes | Tooling only | ea81e2d |
| 9 | Auditor (round 2) | #4 README list of rules the mode cannot show misses RH4009 and RH8402 | Repair: implementer describes them by why they cannot report and names all five | Complete list, same line the run added | Tooling docs only | fd8f1c3 |
| 10 | Auditor (round 2) | #5 `GetDefaultReportDiagnostic` has unreachable severity branches | Repair: implementer turns the ID on as a warning and deletes the helper; README and summary say "turned on" | Every descriptor is created as a warning and no output shows severity; the RH7305A test pins the behavior | Tooling only | fd8f1c3 |

## Follow-up candidates

- `scripts/apply-fix.sh` code-fix mode cannot give its temporary project the Reihitsu configuration file, so RH8402 (the only fixable rule that needs it) always reads `no-diagnostic`, and the code-fix section of `scripts/README.md` does not say so. Pre-existing on `main`. Options: a `--config <file>` option, or one README sentence. Source: 15-auditor.md.

## State

- Last step finished: test implementer (acce1b6, handover 201499e); lane check confirmed tooling.
- Implementer done (24560d6, handover e66ef7d).
- Cleaner 3d41b19, spec checker a7d42ce (consistent). Audit 1 of a7d42ce against main 4e53486: findings (06-auditor.md, 0802c0e).
- Repair round 1: test implementer (findings #1 test, #2), then implementer (#1, #3, README hint), cleaner, spec checker, auditor on the repair, validator.
- Audit 2 (repair 1) of aafb222: findings #4, #5 (11-auditor.md). Repair round 2: implementer, cleaner, spec checker, auditor on the repair, validator.
- Repair 2: implementer fd8f1c3; cleaner 72d4758 clean (tooling 309/309, reported in its hand-back; its handover omits the line).
- Audit 3 (repair 2) of 7cdb40b: pass (15-auditor.md, 82a66dc). Audited SHA: 7cdb40b. Hint on an early line wrap in the `AnalyzeAsync` summary not taken (cosmetic, no rule broken).
- Next: validator, issue manager, note, publish.
- Issue manager: follow-up filed as #2164 (17-issue-manager.md, 32bf90e).

# Lead — trivia-free-measurement

- Issue: thoenissen/Reihitsu#2175 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.9.0.
- Slug: `trivia-free-measurement`
- Branch: `claude/trusting-brahmagupta-mhqnbw` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2185
- Lane: **tooling** — the issue adds a repository script (`scripts/**`), its tooling code and tests, and changes `sdd/policy.md` and `.claude/commands/coordinator.md`; the lane-check table classifies all of these as tooling (or tests/text). The issue's own `Lane: tooling` line agrees.
- Roles run: test implementer (the tool gets tests — the issue asks for argument-handling tests), implementer, cleaner (C# expected), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the tooling lane). Issue manager only if follow-up candidates arise.

## Intake check

`scripts/trivia-free.sh` does not exist on `main` (`09320fb7`); `sdd/policy.md` and `.claude/commands/coordinator.md` do not name the goal. The goal does not hold yet; the run goes on.

## Context from the issue

- The harness the script is built from lives on branch `coordinator` (`origin/coordinator`, `49e6bc43`) under `sdd/work/coordinator/inventory/trivia-free-harness/`; the 2026-12-08 result is `sdd/work/coordinator/inventory/trivia-free-status.md` on that branch. Read them with `git show origin/coordinator:<path>`.
- Maintainer clarification (coordinator comment, agent footer — so a proposal, not a binding clarification): 1.9.0 is a pilot of deciding per area first; this issue runs first in 1.9.0, after #2156 and #2159 (both closed). Its measurement feeds a milestone survey later.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | test implementer | Exit code when files differ | `Success` whenever the measurement ran; it is a measurement, not a check | The issue asks for a report of the pass rate, not a gate | Repository tooling only, no end-user surface | c6a09907 |
| 2 | test implementer | Where cloning happens | In the C# command, not the Bash shim | Keeps the shim thin like the other script shims; testable offline via `file://` | Tooling only | c6a09907 |
| 3 | test implementer | Report labels and `TRIVIA-FREE:` summary line | Taken as the handover states | Internal tooling output | Tooling only | c6a09907 |
| 4 | implementer | Architecture finding: the CLI's file-selection rule (skip `bin`/`obj`, `.Designer.cs`/`.g.cs`/`.g.i.cs`) is restated in `TriviaFreeCommand.SelectFiles` | Fix narrowly (keep the restatement, naming the CLI as owner) and file one shared owner as a follow-up | `Reihitsu.Cli` is not a component this run changes; sharing it needs production paths, which would take the run out of the tooling lane; the rule is already stated in two architecture-test helpers too | Tooling only; the CLI's behavior is unchanged | a0ad8fad |
| 5 | implementer | Scope: ~1,850 lines of new tooling C# (8 types, one public) | Accept | It is the port of the harness the issue names; no production assembly grows | Tooling only | a0ad8fad |
| 6 | implementer | Gap classes: gap kind plus the syntax kind of the smallest enclosing node, instead of the harness's hand-written classes | Accept | Mechanical classes stay valid as the formatter changes; the totals reproduce the 2026-12-08 numbers exactly | Tooling only | a0ad8fad |
| 7 | implementer | Default `src/` resolution (nearest parent with `Reihitsu.sln`) | Accept | Lets the script run from any directory in the repository | Tooling only | a0ad8fad |
| 8 | audit 1 | Auditor hints (undecodable files measured; a text difference with equal gaps unlisted; no wrapper test for `--`/`--no-install`) | Not routed, not follow-ups | Non-UTF-8 sources and an unconstructible case are rare inputs of a measurement tool; the wrapper mirrors `compile-fixture.sh` | Tooling only | — |

## Follow-up candidates

- Give the CLI's file-selection rule (skip `bin`/`obj` below the root, skip `.Designer.cs`/`.g.cs`/`.g.i.cs`) one shared owner: today `Reihitsu.Cli` (`FormatCommandHandler`), `Reihitsu.Tooling` (`TriviaFreeCommand.SelectFiles`), and two architecture-test helpers state it — `02-implementer.md`.

## Worklist / next step

- Claimed (empty commit `Claim issue #2175`), draft PR #2185, `scripts/prepare.sh` green.
- Test implementer done (c6a09907): 17 tests / 24 cases for `TriviaFreeCommand`, failing on the missing type.
- Implementer done (a0ad8fad, handover f8bc4e4e): tests pass; reproduces `10 / 1851 (0.5 %)` on `69c6a114`. Release build fails on S4036 (`ProcessStartInfo("git")`) → cleaner.
- Cleaner done (d2826c41): Release build 0 warnings; S4036 resolved by resolving `git` to an absolute path from PATH (no suppression).
- Spec checker done (a536fdb6): consistent, no findings.
- Audit 1 of 191c62b4 (handover 31757999): findings #1 (medium, missing assertions) and #2 (low, comments/README). Both PR-introduced → repair round 1: #1 test implementer, #2 implementer (fresh, sequential), then cleaner, spec checker, auditor on the repair.
- Repair 1 test implementer done (31298573): finding #1 a–c covered, 27 tests pass, each shown to fail on a seeded regression.
- Repair 1 implementer done (2a12f18f, handover d8dfb5c9): finding #2 fixed, text-only proof PASS.
- Repair 1 cleaner done (7a4b4aa9): clean.
- Repair 1 spec checker done (2943e79c): consistent.
- Audit of repair 1 passed (handover 7b683c9d). **Audited SHA: fb1ea278.**
- Issue manager done (69019509): follow-up filed as #2187.
- Next: validator on the final tree; then note, delete sdd/work, trigger commit, publish.

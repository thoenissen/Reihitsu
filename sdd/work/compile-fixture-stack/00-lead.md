# Lead — compile-fixture-stack

- Issue: thoenissen/Reihitsu#2372 — `agent-filed` (goals are proposals), milestone 1.9.0, labels `maintenance`, `agent-filed`. No comments.
- Slug: `compile-fixture-stack`
- Branch: `claude/nifty-euler-exmf7a` (designated by the session). Draft PR: #2388.
- Lane: **tooling**. The issue changes only `scripts/compile-fixture/*` (the fixture compile shim and its build props), `scripts/README.md`, and a test under `tests/Reihitsu.Tooling.Test/`; the lane-check table classifies the shim as tooling. No visible surface (`squad/maintainer.md`) is touched.
- Roles run: test implementer (the tool has tests in `Reihitsu.Tooling.Test`), implementer, cleaner (a C# and a `.props` file change), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).

## Intake check

Read on `main` (a3b5b25): `scripts/compile-fixture/Directory.Build.props` sets no `System.Threading.DefaultStackSize`, and `scripts/compile-fixture/compile-fixture.cs` does not run its command through `Task.Run`, while `scripts/apply-fix/` has both. The goal does not hold yet; the run goes on. The reproduction under `ulimit -s 1024` is the test implementer's first test.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Who writes the `scripts/README.md` sentence in a lane without a spec author | The implementer, with the tooling change | The tooling lane runs no spec author; the sentence documents the tool the implementer changes | `scripts/README.md` is repository tooling documentation, not a visible surface | — |

## Follow-up candidates

None yet.

## Worklist

- Test implementer (01): reproduced at 91cc759 — `Stack overflow.` under `ulimit -s 1024` (and at 8 MB for 6400 levels). Lane check: confirmed.
- Next: implementer.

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
| 1 | Claim | Who writes the `scripts/README.md` sentence in a lane without a spec author | The implementer, with the tooling change | The tooling lane runs no spec author; the sentence documents the tool the implementer changes | `scripts/README.md` is repository tooling documentation, not a visible surface | 4ed4729 |
| 2 | Implementer | The 64 MB stack setting now stands in both shims' `Directory.Build.props` | Keep one setting per shim; no architecture finding, no follow-up | Each shim is a standalone file-based app whose runtime config is its own; a shared props would couple their builds for one line | Tooling only | 4ed4729 |

## Follow-up candidates

| # | Candidate | From | Decision |
|---|---|---|---|
| 1 | `scripts/trace.sh` overflows its stack on a deeply nested fixture (6400 levels: `Stack overflow.` under `ulimit -s 1024`, `Insufficient stack` failure under 8 MB); `scripts/trace/trace.cs` runs its command on the main thread and `scripts/trace/Directory.Build.props` sets no `DefaultStackSize`. A third copy of the setting suggests a shared props under `scripts/` for the fixture tools | `05-auditor.md` | `issue` → #2389 — a script/tooling follow-up, not filtered (`sdd/policy.md`, *Follow-up filter*); another tool than the run's, so not an adjacent fix |

## Worklist

- Test implementer (01): reproduced at 91cc759 — `Stack overflow.` under `ulimit -s 1024` (and at 8 MB for 6400 levels). Lane check: confirmed.
- Implementer (02): tests pass at 4ed4729. Note: it used `git stash` in the shared tree to see the tests fail; no other role was running, nothing was lost. Lane check: confirmed.
- Cleaner (03): clean at 7fed83d; Release build 0 warnings.
- Spec checker (04): consistent, no findings.
- Auditor (05): full audit passed, no findings, audited SHA 1b1aa63c2ce6021ace429cb825ebac2dab59d36e (handover commit 1bb840a).
- Next: validator, then issue manager (candidate 1), note, publish.

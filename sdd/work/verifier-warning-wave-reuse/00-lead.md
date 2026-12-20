# Lead — verifier-warning-wave-reuse

- Issue: thoenissen/Reihitsu#2355 — "Tests: the code-fix verifier rebuilds the warning-wave compilations on every verification". Label `agent-filed`: its goals and "Done when" items are proposals. No comments; no maintainer clarifications.
- Branch: `claude/inspiring-mayer-9lnofp` (session-designated). Draft PR: #2373.
- Slug: `verifier-warning-wave-reuse`.
- Intake check: none. The goal is the runtime of the analyzer test harness's code-fix verifier; no repository script runs that input, and the tooling lane runs no skeptic, so the premise (that a source-state result is recomputed where it could be reused) is checked by the test implementer's coverage pass and the implementer's analysis.
- Lane: **tooling**. The issue's `Lane:` line proposes tooling; the change is to test infrastructure (`tests/Reihitsu.Analyzer.Test/Verifiers/`), which the lane check classifies as test paths (narrowest lane `tests`). The tests lane runs no implementer and no auditor, but this change rewrites harness logic that guards every code-fix test, so it needs both; tooling is wider than tests along docs → tests → tooling and the lane check admits the claim.
- Roles run: test implementer (the verifier has tests: `CodeFixWarningWaveCheckTests`, `CodeFixWarningWaveCheckBaseTests`), implementer, cleaner (C# changes), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the tooling lane).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | tooling, not tests | Harness logic change needs implementer and auditor; tooling admits a test-only diff | Test harness only; no shipped surface | claim |

## Follow-up candidates

None yet.

## Worklist / next step

- Next: test implementer (coverage-first pass over the warning-wave check tests).

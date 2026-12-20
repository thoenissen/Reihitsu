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
| 3 | Auditor | Class of the `.editorconfig` IDE0061 candidate | Build/tooling follow-up, filed as an issue | Formatter behavior is specified; the conflicting statement is the build configuration | Follow-up text only | — |
| 2 | Implementer | Issue goal: reuse the source-state result between verifications of a test | Adjusted (agent-filed): compile the fixed states first and the source state only when a fixed state holds a warning-wave diagnostic, once for both; no cross-verification cache | Each test runs its own verifier; a cross-verification cache needs a key over every compilation input, the stale reuse the new tests catch. Measured analyzer run: 389.2 s -> 364.7 s mean (about -6 %) | Test harness only | f1505d5 |

## Follow-up candidates

- 02-implementer: `scripts/format.sh` rewrites an expression-bodied local function to a block body, which the repository's `.editorconfig` (`csharp_style_expression_bodied_local_functions = when_on_single_line:warning`, IDE0061) then fails in the build. Reclassified after 05-auditor: the formatter side is specified (FMT-STRUCT-005; RH3208 reports every expression-bodied local function), so the conflict is the repository's `.editorconfig` line 88 — a build/tooling follow-up, which the follow-up filter does not filter -> `issue` — filed as #2379 (07-issue-manager).

## Worklist / next step

- Done: test implementer (01, 3 tests, 0c0aaaf), implementer (02, f1505d5/64e2d80).
- Done: cleaner (03, clean, c2b2beb).
- Done: spec checker (04, consistent, 79abebb).
- Done: auditor (05, pass, full audit). Audited SHA: d7f1c4d (origin/main 82ad10a).
- Next: validator, then issue manager, then publish.

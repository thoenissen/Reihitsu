# Lead — thoenissen/Reihitsu#2221

- Issue: thoenissen/Reihitsu#2221 — make the linear-cost timing assertion of `LongExpressionCostTests` robust under load. Label `agent-filed`: goals are proposals.
- Slug: `linear-cost-timing`
- Branch: `claude/blissful-davinci-5qgw5g` (session-designated); draft PR thoenissen/Reihitsu#2261 (claim).
- Intake check: none. The issue's input is a timing flake of a test under machine load; no repository script runs that input. The skeptic keeps the premise check (load noise vs. a real super-linear processor-time cost).
- Lane: **tests** — the issue changes test code only (`tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`); no production behavior is requested. If the skeptic shows a real super-linear formatter cost, the lane widens (bug fix) by the lane rules.
- Roles run: skeptic → test implementer → cleaner → spec checker → validator. Skipped: spec author (the run adds no spec; no visible output involved), implementer and auditor (not in the tests lane).

## Maintainer clarifications

None. The two issue comments carry the agent footer, so they are agent text (proposals): triage note (milestone 1.8.0), and further evidence — the CRLF arm failed again under load (processor-time ratio 25.9, wall-clock ratio 18.1, bound 16) while passing 3/3 alone; a second case, `ConditionalChainInFalseBranchOnOneLineGrowsLinearly`, failed with wall-clock ratio 16.6; a lingering `VBCSCompiler` used ~170% of 4 cores between the failing runs. The comment proposes that the fix cover the whole `AssertCostGrowsLinearly` helper, not one case.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Premise: load noise or real super-linear cost? | Load noise; lane stays tests | Allocation ratio identical under quiet and loaded runs (9.4); quiet time ratios 10.6-13.9 vs bound 16; quadratic would be ~64 (01-skeptic.md) | Test-only change | f5938a1 |
| 2 | Skeptic | Scope: one case, `AssertCostGrowsLinearly`, or both helpers? | Both helpers of `LongExpressionCostTests` (`AssertCostGrowsLinearly` and `AssertCostComparableToControl`) | Same measurement loop, same thin headroom (3.1-3.2 vs 4); same file and mechanism | Test-only change | - |
| 3 | Skeptic | Issue's proposed solutions (more rounds; drop the time assertion) | Not prescribed; the time guard stays and must still fail a quadratic cost and a time-only super-linear cost (FC-017); the misleading doc comments about load are corrected (FC-031) | More rounds do not help against load lasting the whole test; dropping time contradicts "cost guard stays in place" | agent-filed goals, test-only | - |
| 5 | Test implementer | Time bound is now twice the allocation bound (32 / 8); a time-only cost with ratio 16-32 that allocates linearly (e.g. n^1.5) no longer fails | Accept | Margin over worst recorded loaded ratio (18.1) is 1.77x; quadratic (~64) still fails, and known-cost tests prove both assertions fire | Test-only change | 6e61587, b98a8d8 |
| 4 | Skeptic | Follow-up: deep conditional chains (depth 3200+) grow faster than depth in CLI | Dropped | Rare input class nobody writes at that depth; not a defect at the test's sizes | Nothing changes | - |

## Follow-up candidates

1. Six analyzer cost-test classes each carry their own copy of the cost measurement; bounds and round counts have drifted (16 or 20; 7 or 9 rounds) — 01-skeptic.md.
2. `scripts/test.sh` default run stops at the first failing project (`set -euo pipefail`), hiding later projects; `scripts/README.md` does not say whether intended — 01-skeptic.md.

## State

- Merged origin/main at f1c2115.
- Issue manager: extended #2206 (cost-measurement copies), created #2271 (test.sh stops at first failing project); #2270 was filed in error for the dropped candidate (decision 4) and closed as not planned.
- Last step: issue manager done.
- Next: validator result, then publish.

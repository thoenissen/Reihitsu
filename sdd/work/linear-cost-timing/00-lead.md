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

## Follow-up candidates

None yet.

## State

- Last step: claim, lane claimed.
- Next: skeptic.

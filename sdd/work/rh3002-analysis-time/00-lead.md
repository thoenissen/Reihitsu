# Lead — rh3002-analysis-time

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2077, thoenissen/Reihitsu#2092, thoenissen/Reihitsu#2093 (prompt order) |
| `agent-filed` | all three — goals, "Done when", and prescribed directions are proposals |
| Slug | `rh3002-analysis-time` |
| Branch | `claude/awesome-hypatia-evbhv7` (designated by the session) |
| Draft PR | thoenissen/Reihitsu#2190 |
| Base at claim | `2e9d7afdbb64ab0aeb10f1073c9c1ab786c5ce45` |
| Lane | bug-fix |

## Intake check

Probes run with `scripts/apply-fix.sh --diagnostics-only RH3002` on `main` (timings include ~3.6 s tool start-up, measured with a one-line fixture, for two line endings):

- #2077 — one member with 2000 statements `s = (a);`: 19.9 s total (≈ 8 s per ending), 4000 diagnostics. Goal does not hold yet.
- #2092 — `if`/`else if` chain of 4000 arms `else if ((a + b) * c > k) { }`: 5.2 s total (≈ 0.8 s per ending), no diagnostics. Goal does not hold yet.
- #2093 — text/code goal: `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments` still exists and is called from the analyzer (`RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs:633`); RH3002-004 in `sdd/specs/analyzer/RH3002.md` still carries both paragraphs. Goal does not hold yet.

## Lane and reason

All three issues share one mechanism: RH3002's analyzer files (`RH3002OperatorSpanUtilities`, `RH3002TypeArgumentListUtilities`, the analyzer's parse check, `RewriteParseUtilities`). None changes a reported diagnostic or a fix output by its own terms.

- #2077 — analysis time not bounded by the pair: observed-versus-expected difference in production code, no visible output change → bug fix.
- #2092 — analysis time quadratic in nesting depth: same → bug fix.
- #2093 — removing a duplicated decision from production code and stating RH3002-004 once in the spec, with no output change → production path without a change doc → bug fix; the spec edit is a clarification by the spec author.

Roles: spec author (for the #2093 spec clarification; nothing for #2077 and #2092 unless a clarification turns up), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Issue manager before publishing if follow-up candidates exist.

## Maintainer clarifications

Comments on the issues carry the agent footer, so they are agent text, not maintainer clarifications. They record the triage: milestone 1.8.0, the three issues as one run, and that #2075 (closed) ran before. A further comment on #2077 adds measurements: the parse check rewrites the whole root per pair (cost grows with the file); and an untraced slow case — a field initializer `{ (i << 3) | 4, ... }` of 8000 elements taking about 2 s with super-linear growth — which may or may not share the cause.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## Progress

- Claimed; draft PR #2190; `scripts/prepare.sh` passed.
- Next: spawn the spec author.

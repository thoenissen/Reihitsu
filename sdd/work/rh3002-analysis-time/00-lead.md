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
| 1 | spec author | #2093: which RH3002-004 paragraph to narrow | Narrow the first (argument-join) paragraph to the pair holding the `<` and, behind it, only the declaration-identifier follower; the second paragraph decides `(`, `[`, `&`, `^` followers | Second paragraph is the general rule; first's remaining case is smaller | Spec wording only; examples checked with apply-fix and compile-fixture to give today's output | 41f4c77 |
| 2 | spec author | Change `documentation/rules/RH3002.md`? | No | Nothing reported or fixed changes | Rule page unchanged | 41f4c77 |
| 3 | skeptic | #2077 goals: stale mechanism-B probes and "linear in pairs" target | Replace the stale probes with the skeptic's `ltkept`, `ltafter`, `widelt`, `wideltmid`; target is the FC-046 cost criterion (never quadratic on any cell of the matrix), not "linear in pairs"; same diagnostics kept | Probes stale since #2084; target as stated misses single-pair cost growing with the member | Analysis time only; diagnostics unchanged | |
| 4 | skeptic | Architecture finding: span and operator positions derived along two routes (`GetJoiningOperatorPositions` uncached, `GetOperatorPositionsOfSpan` cached) | Change the structure in this run: one owner of an operator span's operator positions, computed once per span and shared by the operand guard and the between-operators check. Within the run's components; escalation 9 if it exceeds ~100 production lines or needs a new type | The narrow fix would keep a second derivation of one decision; the uncached route is mechanism B | No output change; same decision, one place | |
| 5 | skeptic | Scope of #2077 cause C (list-boundary neighbour tokens, field initializer case) and D (`WouldLeaveCast` ancestor walk on deep expressions) | Both are follow-up candidates, outside the run's matrix. If the run's change rewrites `WouldLeaveCast` anyway, D's cell may be taken in as an adjacent fix | C untraced, own cause; D a different guard; keeps the run to the issues' mechanisms | Analysis time only | |
| 6 | skeptic | #2092 narrow fix (skip spans without both operators) leaves `nestops` quadratic | The run's result must be linear in nesting depth on every probe, `nestops` included; the mechanism is the implementer's, under escalation 9's size limit | FC-046 would fail the `nestops` cell at audit; one owner (row 4) covers the walk too | Analysis time only | |
| 7 | skeptic | #2093 "duplicated cases gone from the code" | Delete code in `WouldJoinTypeArgumentListAcrossArguments` only where it deletes more production code than it adds; otherwise drop that "Done when" item and state RH3002-004 once in the spec alone | Opening-pair scan still needs the joining branch | No output change either way (skeptic shows the branches never decide a result) | |
| 8 | skeptic | Spec wording "whatever follows the `>`" readable as including `-` | Spec author rewords (continued once) | Leaves no second reading | Spec wording only | 61d2990 |
| 9 | skeptic | Stale cost claim in `RewriteParseUtilities.ParsesAsWritten` doc comment | Taken in: the parse-check change of #2077 corrects it | Component the run changes | Comment only | |
| 10 | test implementer | Skeptic's `ltparsepair` cell (identifier `<` chain) as a cost test | Not a test: its growth is Roslyn's parse; the literal-operand variant covers the rule's cost and is a linear control | FC-046 excludes cells that fail in the parser | Test selection only | b2a08cd |

## Follow-up candidates

- #2077 cause C: RH3002 time super-linear when a pair begins or ends an element of a long list (field initializer `{ (i << 3) | 4, ... }`), own cause, untraced — 02-skeptic.md
- #2077 cause D: many kept pairs along one very deep expression, `WouldLeaveCast` walks every ancestor per pair — 02-skeptic.md (drop if taken in as adjacent fix)

## Progress

- Claimed; draft PR #2190; `scripts/prepare.sh` passed.
- Spec author done (01-spec-author.md, 41f4c77): no spec change for #2077/#2092; RH3002-004 clarified for #2093.
- Skeptic done (02-skeptic.md, 2f12abf): all three proceed; no output questions; decisions 3–9.
- Spec author amendment done (61d2990). No output questions open, so no batch before the test implementer.
- Test implementer done (03-test-implementer.md, b2a08cd): 17 cost tests fail on main (9 for #2077, 8 for #2092); #2093 tests green.
- Next: implementer.

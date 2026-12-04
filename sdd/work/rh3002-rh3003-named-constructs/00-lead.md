# Run: rh3002-rh3003-named-constructs — CI repair

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1278 (`agent-filed`) |
| Branch | claude/bold-wright-xcsgef |
| PR | thoenissen/Reihitsu#2069 (published) |
| Lane | behavior-change |
| Run note | squad/notes/2026-12-03-rh3002-rh3003-named-constructs.md (maintainer answers, decisions summary) |

The earlier working docs were deleted before publishing; the change doc `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md` and `sdd/specs/analyzer/RH3002.md` hold every decision on behavior.

## CI failure (final commit d3ffd5a)

Job `build-and-test`/sonarcloud run 47212432246, job 144633074158. One test failed in the CI's analyzer run (with coverage): `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported` — "The analysis did not finish within the bound." (30 s bound, `AssertAnalyzedWithinBoundAsync`, a 20000-operand `+` chain). The test was added in this PR; it passed in the local validator run. 13301 of 13302 analyzer tests passed in CI.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | CI | Is the failure the PR's? | Yes: the test and the analyzer path it measures are new in this PR. Route to implementer as CI repair (counts as repair round 2 of the run). The test's bound is not to be relaxed | PR-introduced | Performance only | – |

| 2 | CI audit (03) | Finding #4 (medium, PR-introduced): left-end deep-chain test cannot catch a quadratic regression | Repair: test implementer adds a 100000-operand left-end twin | Same requirement, PR-introduced | Test only | – |
| 3 | CI audit (03) | Finding #5 (low, PR-introduced): `<` chain still quadratic in `WouldJoinTypeArgumentListAcrossOperands` (10000 operands: 47.5 s vs main 3.4 s) | Repair in this round: test implementer adds a time-bounded `<`-chain test (user-defined operators), implementer removes the quadratic scan without changing what is reported | PR-introduced regression vs main; small | Performance only | – |
| 4 | CI audit (03) | Pre-existing: per-pair re-parse in `ParsesAsWrittenWithoutParentheses` grows superlinearly with thousands of reported pairs per member | Follow-up candidate | Predates the PR; mechanism change out of scope | – | – |
| 5 | Implementer 06 | New internal static type `RH3002OperatorSpanUtilities` (moved span helpers + one new method) because the inlined fix pushed the utilities class over the 500-line limit | Accepted; not escalation 9 (no architecture finding or special case calls for it; it splits a file for RH2111) | File-size split | Internal | 2b6fafb |
| 6 | Implementer 06 | `<`-chain test measures Roslyn's own parse of `a < a < …` (about 9 s), so it fails its bound under suite load whatever the analyzer does | Test is wrong in its input, not its asserted output: test implementer switches to literal operands `(a) < 1 < 1 < …` (parses in ~20 ms; separates old 62 s from new 0.17 s), and adds the untested `(a) > (a) > …` chain the fix also covers | Same diagnostics asserted | Test only | – |

Repair rounds: 1 (audit 1), 2 (CI timeout), 3 (this worklist) — last allowed round.

## Follow-up candidates

- RH3002: `ParsesAsWrittenWithoutParentheses` costs as much as Roslyn's parse of the rewritten text even for one reported pair (10000-operand `a < a < …`: 18 s) (06-implementer.md); same mechanism as the next item.
- RH3002: the span's operator positions are collected per pair, not once per span, so work per pair grows with the span also for kept pairs (6000-operand `(a) < (a) < … > (b)`: 14.9 s at head, 2.2 s before round 3) (09-auditor.md); same family as the next item.
- RH3002: time grows superlinearly with the number of reported pairs per member, since `ParsesAsWrittenWithoutParentheses` rebuilds the root and re-parses the enclosing member per pair (5000 operand pairs in one statement: 116 s; 2000 statement pairs: 9.9 s at head, 8.5 s on main) (03-auditor.md).

## Progress

- Implementer 01 (ee9060c, abb9673): quadratic GetFirstToken walk replaced; chain 11.3 s -> 130 ms; all tests pass.
- Cleaner 02 clean. Auditor 03 (2e32ccd): findings #4, #5 -> decisions 2, 3. Validator 04 running in parallel (on f2461aa).
- Test implementer 05 (c58a297), implementer 06 (2b6fafb, dcd3f39): `<` scan linear; test disputed -> decision 6.
- Test implementer 07 (f049757): `<` test on literal operands, new `>` chain test; both fail before 2b6fafb, pass at head; analyzer 13305/13305.
- Cleaner 08 clean; auditor 09 (5d1022d) PASS on ca8b178; validator 10 (93f83a9) PASS.
- Next: issue manager 11 (three follow-up candidates, one issue is fine), then note update, delete folder, push without [skip ci].

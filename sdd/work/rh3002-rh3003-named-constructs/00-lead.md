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

## Progress

- Next: implementer (01) -> cleaner (02) -> validator (03), then delete this folder and push.

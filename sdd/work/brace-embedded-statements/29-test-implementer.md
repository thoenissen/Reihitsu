Role: test implementer
Commit: 2a60390 (test and handover committed on top)
Verdict: tests written

Repair round 2, decision 19 only.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeBehindEmptyStatementTests.EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement` | FMT-BREAK-006, FMT-STRUCT-001 (tag added) | `AssertRuleResult` | green; it failed before the change (`27-validator.md`) |

The part `while (b) ; ; i++;` now expects the empty body in braces. The second `;` is a statement of the list behind a closing brace, so it gets a blank line above it and starts its own line (FMT-BREAK-006, the clause that names FMT-BLANK-005). The label and `for (;;) { ... }` parts are unchanged. The documentation comment states both halves.

## Other tests of a28f32e

No other test or fixture pins an unbraced body in formatter output. I searched the added test lines of `git diff a28f32e^1 a28f32e -- tests` for every owner keyword and read each match:

- `RH5513...ListBehindCodeTests.SpecExampleListBehindAnEmptyStatementIsReported` holds `while (i > 9) ;` as analyzer input, with no formatter output. It stays.
- Every other match has a braced body, or is C# code of the test itself.

All test classes the commit changed ran green: 195 formatter tests and 801 analyzer tests. The architecture project ran green (368).

## Not covered, and why

No new test: the braces around an empty loop body are the behavior the run's own FMT-STRUCT-001 tests cover, and this repair changes no production code.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~CodeBehindEmptyStatementTests."`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._

Role: test implementer
Commit: 8d50e7ee1518682d13a204e995a244a8b4b39f11
Verdict: tests written

Covers the third example of RH2010-006 (10). No production code changed; the tests describe behavior the shipped code already has, so they pass.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzerTests.cs`; every expected message is the full text.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RowOfTheDefiningPartDecidesWhenTheImplementingPartStandsFirst`: the spec example, `M` and `N` | RH2010-006 | `Verify` | pass |
| `RowOfTheDefiningPartDecidesWhenTheDefiningPartStandsFirst`: the same methods with the parts swapped | RH2010-006 | `Verify` | pass |
| `RowOfTheDefiningPartDecidesForPartsInTwoFiles`: three rows of three frameworks, both file orders | RH2010-006; *Picking the last element* (three elements) | `Verify` | pass |

Seen red against two wrong analyzers in a throwaway worktree, now deleted. In both runs all 38 other RH2010 tests passed, so no earlier test pins this order.

- Rows ordered by file path, then position: the first and the third test fail, with `[MemberData]` instead of `[TestCaseSource]`.
- Rows of the part with a body first: all three fail.

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- The order of rows within one declaration: `FirstRowDecidesBetweenTwoFrameworks` and `FirstOfThreeRowsDecides` pin it.
- Which part is reported: the RH2010-005 tests pin it.
- An implementing part without a body (`extern`): not tested.
- CRLF, trivia, and rewrite classes: the rule edits nothing and judges no layout.

## Commands

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2010"` | 41 passed, 0 failed |
| `scripts/test.sh --project architecture` | 368 passed, 0 failed |

`scripts/format.sh` over the changed file: 0 formatted. `timing.log` also holds the worktree runs, two of which stopped at a build error in the trial edit.

## Follow-up candidates

_None._

Role: test implementer
Commit: d5219e2
Verdict: tests written

Repair round 1, decision 10. One new test in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionBlockBehindCommentTests.cs` (`SBC`), with one row for each case of the whitespace example in entry 1 of the change doc. `AssertRuleResult` checks LF and CRLF, and the second run.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SBC.SpacingOfTheCommentsOfTheLabelsLineStaysAsWritten`, row `Several spaces in front of the comment` (`case 1`) | FMT-BREAK-103, FMT-SPACE-001, FMT-SPACE-046 | `AssertRuleResult` | green |
| Same, row `Several spaces between two comments` (`case 2`) | the same | `AssertRuleResult` | green |
| Same, row `Two comments without a space` (`case 3`) | the same | `AssertRuleResult` | green |

The expected texts are the *after* of the change doc. On `origin/main` each row is red, derived from the *before* and not run: the brace stays behind the last comment, and the kept or missing spaces are one space.

## Not covered, and why

- The tab in front of a comment: pinned by `SBC.BraceStartsTheLineBelowTheCommentsOfTheLabelsLine`, row `Tabs around the comment`.
- The three cases in one document: each section is placed by itself, and `SBC.BlockBehindCommentsOfTheLabelsLineStartsTheLineBelow` pins several sections in one document.
- `/** */` with this spacing: the change doc gives no such case, and rows of `SBC` pin the brace's place behind it.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchSectionBlockBehindCommentTests"`: 42 passed, 0 failed
- `scripts/test.sh --project architecture`: 368 passed, 0 failed

## Follow-up candidates

_None._

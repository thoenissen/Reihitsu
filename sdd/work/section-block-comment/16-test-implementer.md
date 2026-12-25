Role: test implementer
Commit: 4e26fdc (tree the tests were changed on)
Verdict: tests written

Repair round 2: finding 1 of `15-auditor.md`, as decision 13 settles it. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 13.

All changes are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionBlockBehindCommentTests.cs` (`SBC`). The four `; {` tests (10 cases) are replaced by one test with 9 rows. No expected text with `; {` is left, and the names and documentation comments no longer say that the brace stays.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SBC.BlockBehindAnEmptyStatementThatHoldsASectionBlockIsStableInTheSecondRun`, 9 rows | FMT-PIPE-004 | `AssertSecondPassIsStable` (second run and every phase alone on the output, LF and CRLF) | green |

Where the 10 cases went:

| Old test | Now |
|---|---|
| `BlockBehindAnEmptyStatementStaysWhenTheSwitchItHoldsIsLaidOut`, 7 rows | The same inputs, 7 rows of the same display names |
| `SectionBlockIsPlacedInABlockThatStaysBehindAnEmptyStatement` | Row `Section block behind the tail of a comment of the label's line`. The tag FMT-BREAK-103 is gone with the assertion on the inner brace |
| `BlockBehindAnEmptyStatementOfASectionThatHoldsASectionBlockStays` | Row `Empty statement in a switch section` |
| `LaidOutBlockBehindAnEmptyStatementThatHoldsASectionBlockStays` | Removed: `07-test-implementer.md` lists it as red in the first run, so a stability assertion guards nothing there |

## The regression of 159cbbc

The new test file, run in a worktree outside the repository (removed) with `src/` of 159cbbc and everything else of this branch: 9 failed, 32 passed. The 9 are exactly the 9 rows, each with `Formatter is not idempotent under LF line endings`. On this branch's `src/` all 41 pass.

The worktree run is in `timing.log` as a failed focused run; it is not a failure of the branch.

## Not covered, and why

- **Which line the `{` of a block behind `;` stands on:** undecided (decision 13); the register entry carries the question.
- **An already laid out `; {` block that 159cbbc changed in the first run:** the changed output is itself stable, so only an assertion on the undecided line would catch it.
- **The inner brace of the removed exact assertion (FMT-BREAK-103):** pinned by `LaidOutBlockBehindACommentTailStartsTheLineBelow`, `BlockIsPlacedWhateverItHoldsAndWhateverFollowsIt`, and `BlocksOfNestedSwitchesStartTheirLinesInOneRun`.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchSectionBlockBehindCommentTests"`: 41 passed
- `scripts/test.sh --project architecture`: 368 passed

## Follow-up candidates

_None new._

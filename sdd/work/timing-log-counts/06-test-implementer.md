Role: test implementer
Commit: 4db73db
Verdict: tests written

Repair round 1, worklist: finding 1 of `05-auditor.md`.

## Tests

Both in `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs`; no requirement tags (a tool).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SummaryInADisplayNameIsNotRecordedForAKilledRun` | FC-003, FC-017; the reported shape (FC-034) | `TimingLogFixture` | green |
| `SummaryInCapturedTestOutputIsNotRecordedForAKilledRun` | FC-003, FC-017; sibling shape (FC-016) | `TimingLogFixture` | green |

Each output ends after an indented summary-shaped line, with no summary and no `Total tests:` line, and the stand-in `dotnet` exits with 137. Each test expects exactly `-` for all three counts: such a run printed no counts of its own. No existing test changed.

## How the tests were shown to fail

In a clone outside the shared tree, at the same head with the changed test file, the `TimingLog` tests ran against three versions of `scripts/lib/timing.sh`:

| Script | Result |
|---|---|
| Unchanged | 37 passed |
| `^` of the summary pattern removed | 35 passed, 2 failed: exactly the two new tests, each with expected `-,-,-` and actual `15,2,3` |
| `^` replaced by `^\ *` (leading spaces allowed) | 36 passed, 1 failed: `SummaryInCapturedTestOutputIsNotRecordedForAKilledRun`, expected `-,-,-` and actual `15,2,3` |

The third row is why both shapes have a test: in the captured output only a space stands in front of the summary, in the display name other text does as well.

The finding itself was confirmed as well: with the `^` removed, all 35 earlier tests pass.

## Not covered, and why

- A summary-shaped line in the first column of a run that ends with neither block: the limit decision 1 accepts.
- The first-column side of the condition: pinned by the existing tests that record a summary, such as `WholeProjectRunAppendsOneLineWithTheSummaryCounts`.
- The `Total tests:` branch: pinned by `SummaryInAFailureMessageIsNotRecorded` and `SummaryInTestHostOutputIsNotRecorded` (`05-auditor.md`; not run again here).

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~TimingLog"
scripts/test.sh --project architecture
```

Results in the shared tree: 37 passed; architecture 368 passed. The format command changed nothing.

The worklist names a suggested change; the shapes and expected values above were derived from the issue's "Done when" and the observed outputs in `01-test-implementer.md`.

## Follow-up candidates

_None._

Role: test implementer
Commit: <see git log; the commit that adds this file>
Verdict: tests written

Repair round for decision row 16 (`00-lead.md`). The prompt carried the lead's verdict that the four tests are wrong in their mock setup. I set that verdict aside and checked the claim myself before changing anything.

Verification: `ISourceFormatter.FormatSyntaxTree(SyntaxTree syntaxTree, int? maximumLineLength, CancellationToken cancellationToken)` (`src/Reihitsu.Cli/Abstractions/ISourceFormatter.cs:22`) puts the token at argument index 2. `rg "ArgAt<" tests/Reihitsu.Cli.Test` finds two `ArgAt<CancellationToken>(1)` callbacks, both on `FormatSyntaxTree` setups, so they read the `int?` slot. The other `ArgAt<string>` hits belong to file-system mocks and are unaffected. The claim holds.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatCommandHandlerTests.ExecuteAsyncLargeRunConfirmedUsesContentReadAfterConfirmation` (mock at line 1347: `ArgAt<CancellationToken>(1)` -> `(2)`) | unchanged tags | NSubstitute mock | pass |
| `FormatCommandHandlerParallelTests` shared formatter setup (line 224: `ArgAt<CancellationToken>(1)` -> `(2)`), used by `WriteModeWritesEveryChangedFileAndKeepsSelectionOrder`, `CancellationSpecExampleNamesEveryFinishedFileInSelectionOrder`, `CancellationNamesFinishedFilesInSelectionOrderWhenLaterFileFinishedFirst` | unchanged tags | NSubstitute mock | pass |

No assertion, input, or requirement tag changed; only the argument index the mock reads.

## Scenarios (bug fix)
_N/A (repair round)._

## Not covered, and why
No new tests: the finding was a stale mock index, not a missing test.

## Commands
`SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project cli`: Passed 639, Failed 0, Skipped 1 (the Windows-only case). The implementer's run had 635 passed and 4 failed.

`scripts/format.sh` over both files: `Formatted 0 of 2 file(s).`

## Follow-up candidates
_None._

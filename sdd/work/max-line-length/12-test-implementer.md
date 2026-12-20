Role: test implementer
Commit: 71d19abcb002b520e3a3e9ebb8aebb1c573db8e1
Verdict: tests written

Repair round 1, worklist items 1 (audit finding #1, FMT-PIPE-040) and 2 (audit hint 2, SHARED-FIX-014). Test-only; no production code touched. The prompt carried no intended fix, suspected cause, or hoped-for verdict; I took the auditor's suggested changes as suggestions and derived the tests from FMT-PIPE-040 and SHARED-FIX-014.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ReihitsuFormatterMaximumLineLengthTests.EveryPathOfTheContextEntryPointPassesTheCallersMaximumLineLength` (`SplitFieldOnItsOwnLine`, 1 run; `SplitFieldBehindAMember`, 2 runs; `TargetIsTheContext`, 1 run) | FMT-PIPE-040 (FC-016) | `FormattingPipeline.ObserveContexts`; asserts the number of distinct contexts (one per run of the phases) and that each carries 40; for the split rows, that the result holds `private int _x;` and `private int _y;` | pass |
| `ReihitsuFormatterMaximumLineLengthTests.EveryPathOfTheContextEntryPointWithoutMaximumLineLengthPassesTheDefault` (same 3 rows) | FMT-PIPE-040, SHARED-LIMIT-003 | same, with 150 when no length is passed | pass |
| `CodeFixMaximumLineLengthTests.EveryCodeFixCallOfANodeLevelEntryPointPassesTheLargestMaximumLineLength` (strengthened) | SHARED-FIX-014 (FC-017) | Semantic scan. It now asserts that the scanned compilation has no errors, so every call binds. It also asserts that the checked call count is at least the number of calls written as `ReihitsuFormatter.<entry point>(…)`, counted from syntax alone (`CountCallsWrittenOnTheFormatter`) | pass |

Watched fail for the right reason, in a throwaway `git worktree` under `/tmp` that I have since removed, never on the branch:
- I changed the second `FormatContext` call in `FormatSplitFieldInContext` and the `targetNode == contextNode` delegation to pass 150. `SplitFieldBehindAMember` and `TargetIsTheContext` then failed with "A phase on the path … received another maximum line length." `SplitFieldOnItsOwnLine` stayed green, as it should, because it makes only one run.
- I renamed the receiver of one code-fix call to an unbound `ReihitsuFormatterX`, without the `NoLimit` argument, built beforehand and ran with `--no-build`. The architecture test then failed with "The scanned code-fix project must compile, so every call binds: … CS0103". The audit says the previous version skipped such a call silently.

How each path is reached:
- `SplitFieldBehindAMember` uses the shape of `ReihitsuFormatterFieldSplitTests.FirstFieldBehindACommentThatSpansLinesInTheGapInFrontKeepsItsPlace`. In it, `private int _p; /* a⏎ b */ private int _x, _y;` makes the first layout leave the first field on its line, so `FormatSplitFieldInContext` lays the context out a second time. Two distinct contexts prove that both `FormatContext` runs were observed.
- A plain `int x; int a, b;` takes only one run, because the phases start the field's line.

## Scenarios (bug fix)
_None._ This is not a bug fix.

## Not covered, and why
- A CRLF variant or a second pass for the new rows: they observe the contexts and make no assertion about layout. The output being the same for every length is pinned by `WholeDocumentOutputIsTheSameForEveryMaximumLineLength` and `NodeLevelOutputIsTheSameForEveryMaximumLineLength`.
- An exact count of the 16 code-fix call sites: a fixed count would fail on every new fix. The syntactic floor together with "no compile errors" closes the gap hint 2 names.
- `Assert.IsGreaterThan(0, callCount)` became `Assert.IsGreaterThan(0, writtenCallCount)`. Because callCount must be at least writtenCallCount, it still implies at least one checked call.
- Other failure classes: as the audit dismissed them. The repair adds no production condition.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterMaximumLineLengthTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project architecture
```
Results on the branch: formatter class 31/31 passed; architecture 331/331 passed.

## Follow-up candidates
_None._

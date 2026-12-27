Role: cleaner
Commit: 9beb407
Verdict: behavior finding

Format and Release build are clean; no file changed. The finding is an intermittent failure of one of the run's cost tests in Release. The prompt carried no intended fix or suspected cause.

## Formatted
_None._ (`scripts/format.sh` over the 21 changed `.cs` files: `Formatted 0 of 21 file(s).`)

## Warnings resolved
_None._

## Unresolved
No warning.

`DocumentationTextAnalysisCostTests.NestedElementsWithoutTextAreAnalyzedInLinearTime` (RH8030, depth 1000 and 8000, bound 20) failed in 2 of 4 runs of the Release cost filter. All other six tests of the class passed in all four.

| Run | Result | CRLF ratio, processor / wall-clock | LF ratio, processor / wall-clock |
|---|---|---|---|
| 1 | failed | 21.2 / 24.2 | 17.1 / 11.0 |
| 2 | failed | 32.3 / 26.5 | 16.9 / 12.0 |
| 3, 4 | passed | not printed | not printed |

- `06-implementer.md` reports 7 passed with `--configuration Debug`; these runs are Release.
- The base input takes about 57 ms under CRLF, the large one 152 to 232 ms.
- Machine: 4 cores, load average 2.3 to 3.4 during the runs. A `VBCSCompiler` process that was already running before this role started averaged 116 % CPU over its lifetime; it was left running.
- Not established: whether the ratio exceeds the bound on an idle machine or on CI, or how it behaves on the unchanged code.

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer`, filter of `05-test-implementer.md` plus RH8105, RH8107, RH820x: `Passed! - Failed: 0, Passed: 1391, Skipped: 0, Total: 1391`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`: see *Unresolved* (`Failed: 1, Passed: 6` twice, `Passed: 7` twice)
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 368, Skipped: 0, Total: 368`
- Text-only proof: not applicable, no comment fix.

## Follow-up candidates
_None._

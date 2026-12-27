Role: cleaner
Commit: 360c017d5db2b5e69797b44cfdfa450ced557b27
Verdict: clean

## Formatted

_None._ (`scripts/format.sh` over the 14 files of `git diff --name-only origin/main...HEAD -- '*.cs'`: `Formatted 0 of 14 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved

_None._

## Checks

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- Analyzer, the changed test classes and the other RH5601UseTabsCorrectly classes: 264 passed, 0 failed
- Formatter, TabReplacement, PhaseColumnOwnershipTests, ReihitsuFormatterNodeRegionTests, ObservedPipeline, FormattingPipeline: 108 passed, 0 failed
- Formatter, the 18 classes that use `ObservedPipeline` or `SecondPassInput` (changed helper): 548 passed, 0 failed
- Core, FormattingTextAnalysis and SyntaxTriviaUtilities: 103 passed, 0 failed
- Cost, ReportedTabCheckCostTests, run on its own: 9 passed, 0 failed

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

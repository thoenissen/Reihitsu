Role: cleaner
Commit: abaf3b53105f8b7b253890c55f58e554e94e7d07
Verdict: clean

## Formatted

_None._ (`scripts/format.sh` over the 14 files of `git diff --name-only origin/main...HEAD -- '*.cs'`: `Formatted 0 of 14 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved

_None._

## Checks

- Since the commit of `08-cleaner.md` (360c017), the only change outside `sdd/work/` is four `[Requirement]` attributes in `RH5601UseTabsCorrectlyFormatterTests.cs` (ae53ff8).
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- Analyzer, the RH5601UseTabsCorrectly, RH5103...OnOneLineTab and RH5602 classes: 267 passed, 0 failed
- Formatter, TabReplacement, PhaseColumnOwnershipTests, ReihitsuFormatterNodeRegionTests, ObservedPipeline, FormattingPipeline: 108 passed, 0 failed
- Formatter, the 18 classes that use `ObservedPipeline` or `SecondPassInput`: 548 passed, 0 failed
- Core, FormattingTextAnalysis and SyntaxTriviaUtilities: 103 passed, 0 failed
- Cost, ReportedTabCheckCostTests (`--project cost`): 9 passed, 0 failed

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It relayed a wish for shorter waits, which changed no check.

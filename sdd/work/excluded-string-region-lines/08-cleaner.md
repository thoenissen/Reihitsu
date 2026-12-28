Role: cleaner
Commit: the commit that adds this file, on top of 368db87
Verdict: clean

The prompt carried no intended fix.

## Formatted
_None._ (`scripts/format.sh --check` over `git diff --name-only origin/main...HEAD -- src tests`: "0 of 47 file(s) need formatting.")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| IDE0028 | `src/Reihitsu.Analyzer/Rules/Layout/RH5602CodeMustNotContainTrailingWhitespaceAnalyzer.cs`, `GetKeptDirectiveLines` | `return new HashSet<int>(lineNumbers);` became `return [.. lineNumbers];` |

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s)
- analyzer, the changed test classes: Passed 1119, Failed 0
- formatter, filter on `KeptDirectiveLine`, `LineEnding`, `Tab`, `Region`, `Cleanup`, `KeptPart`: Passed 1284, Failed 0
- core: Passed 1234, Failed 0
- architecture: Passed 368, Failed 0
- cost, filter on `KeptDirectiveLineCost`, `RH7004`, `ReportedTab`, `SpacingAnalysis`: Passed 19, Failed 0

## Follow-up candidates
_None._

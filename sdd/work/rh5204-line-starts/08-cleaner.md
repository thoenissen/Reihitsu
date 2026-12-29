Role: cleaner
Commit: 5a195a2
Verdict: clean

## Formatted
_None._ `scripts/format.sh` on the 10 C# files of `git diff --name-only origin/main...HEAD`: `Formatted 0 of 10 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
`scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`.

Focused tests, Release, `--no-build` after that build:

| Project and filter | Result |
|---|---|
| core: `FormattingTextAnalysisUtilitiesTests`, `SyntaxIndentation`, `TokenGapAnalysis` | 59 passed, 0 failed |
| formatter: `TestCategory~FMT-INDENT`, `Indentation`, `SHARED-BLANK-008`, `SHARED-COMMENT-011` | 1286 passed, 0 failed |
| architecture: all | 368 passed, 0 failed |
| analyzer: `RH5204`, `SHARED-BLANK-008`, `SHARED-COMMENT-011`, `RH7304` | 265 passed, 0 failed |

## Follow-up candidates
_None._

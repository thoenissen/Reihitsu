Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` on the 3 files changed since `80581d7`: formatted 0 of 3; a later run formatted the one line edited below to its own layout, no further change.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| MSTEST0037 (error under TreatWarningsAsErrors) | `tests/Reihitsu.Analyzer.Test/Formatting/RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.cs`, skipped-token premise assert | `Assert.IsTrue(x.Any(p))` became `Assert.Contains(p, x, message)`; same condition, same message |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- Focused: RH5514 and RH5506 analyzer test classes, run result below in the report.

## Follow-up candidates
_None._

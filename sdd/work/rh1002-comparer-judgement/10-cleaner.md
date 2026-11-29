Role: cleaner
Commit: see git log (subject "Cleaner: extract nested ternary [skip ci]")
Verdict: clean

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 7 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S3358 nested ternary | src/Reihitsu.Analyzer/Rules/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.cs, conditional case in HasExplicitEqualityComparerInitializer | Replaced the nested ternary with an if/else assigning `branches`; same branches selected |

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
Analyzer tests filtered to RH1001|RH1002: Passed 112, Failed 0.

## Follow-up candidates
_None._ No intended fix, cause, or verdict was in my prompt.

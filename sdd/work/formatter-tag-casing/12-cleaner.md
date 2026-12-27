Role: cleaner
Commit: 00f54b0
Verdict: clean

Pass after repair round 1. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the 4 C# files of `git diff --name-only 11b231a1 HEAD`: `Formatted 0 of 4 file(s).`

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`

| Command (`scripts/test.sh`, default stack limit) | Result |
|---|---|
| `--project formatter --filter "FullyQualifiedName~DocumentationElementNestingCostTests"` | 4 passed, 0 failed |
| `--project cost --filter` naming the 14 test classes that use `AnalysisCostVerifier` | 66 passed, 0 failed (`Reihitsu.Analyzer.Test`) |

## Follow-up candidates
_None._

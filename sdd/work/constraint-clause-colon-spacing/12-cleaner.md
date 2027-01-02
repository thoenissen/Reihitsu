Role: cleaner
Commit: 49c62d9
Verdict: clean

Repair round 1.

## Formatted
_None._ (`scripts/format.sh` over the 12 changed C# files: 0 formatted)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6028|FullyQualifiedName~RH6021|FullyQualifiedName~RH6005|FullyQualifiedName~SpacingNextToCommentsTests|FullyQualifiedName~SpacingRulesTogetherTests"`: 322 passed, 0 failed
- `scripts/test.sh --project core --filter "FullyQualifiedName~AdjacentTokenSpacingUtilitiesTests"`: 65 passed, 0 failed
- `scripts/test.sh --project selfhosting --filter "Name~EditorConfigReportsLayoutOrSpacingRuleAsWarning"`: 9 passed, 0 failed

## Follow-up candidates
_None._

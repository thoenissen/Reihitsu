Role: cleaner
Commit: 5dcfa00
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 10 changed C# files: 0 formatted)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6028|FullyQualifiedName~RH6021|FullyQualifiedName~SpacingNextToCommentsTests|FullyQualifiedName~SpacingRulesTogetherTests"`: 275 passed, 0 failed
- `scripts/test.sh --project selfhosting --filter "Name~EditorConfigReportsLayoutOrSpacingRuleAsWarning"`: 9 passed, 0 failed

## Follow-up candidates
_None._

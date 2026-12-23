Role: cleaner
Commit: 5c4489cac6de397545187b430c32b30ed8a9408d
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the three changed C# files (`git diff --name-only origin/main...HEAD -- '*.cs'`): 0 of 3 changed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8106ElementReturn|FullyQualifiedName~RH8107VoidReturn"`: Passed, Failed: 0, Passed: 40, Skipped: 0, Total: 40.

## Follow-up candidates
_None._

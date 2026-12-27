Role: cleaner
Commit: 576c53523b5b4692085673b4ad35322bb40d9527
Verdict: clean

My session carried background messages of the user to the coordinator; I took nothing from them. Cleaned: what changed since b571d22.

## Formatted

_None._ `scripts/format.sh <3 changed C# files> --check`: `0 of 3 file(s) need formatting.`

## Warnings resolved

| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved

_None._

## Checks

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --no-install --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests"`: `Failed: 0, Passed: 79, Skipped: 0, Total: 79`
- `scripts/test.sh --no-install --project analyzer --filter "FullyQualifiedName~RH7101DoNotCombineFieldsTypeShapeTests"`: `Failed: 0, Passed: 78, Skipped: 0, Total: 78`
- No C# file was changed, so there is no text-only proof to give.

## Follow-up candidates

_None._

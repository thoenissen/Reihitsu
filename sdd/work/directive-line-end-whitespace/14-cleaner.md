Role: cleaner
Commit: 70872277
Verdict: #960: clean; #1579: clean

Repair round 2. No intended fix or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#960

Both issues change the same files; the results are under *Whole run*.

## thoenissen/Reihitsu#1579

Both issues change the same files; the results are under *Whole run*.

## Whole run

### Formatted

_None._ `scripts/format.sh --max-line-length 2147483647` over the 10 changed C# files: `Formatted 0 of 10 file(s).`

### Warnings resolved

| Warning | Location | Form-only change |
|---|---|---|

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~Cleanup"`: Passed, 232 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404|FullyQualifiedName~RH5205"`: Passed, 523 passed, 0 failed

### Follow-up candidates

_None._

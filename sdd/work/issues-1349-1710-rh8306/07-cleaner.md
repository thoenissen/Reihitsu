Role: cleaner
Commit: c875635
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1349

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1710

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Follow-up candidates
_None._

## Whole run

### Checks
- `scripts/format.sh` on the two changed C# files (the RH8306 analyzer and its test file): `Formatted 0 of 2 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8306Property"`: `Passed!  - Failed: 0, Passed: 81, Skipped: 0, Total: 81`

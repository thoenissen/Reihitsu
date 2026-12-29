Role: cleaner
Commit: 9168b02cff5da22a245441a0bbbaf77fad4b4d1f
Verdict: clean

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#1154

### Formatted
_None._ (all 4 changed C# files checked)

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
- Focused: `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5110"`: Passed: 501, Failed: 0.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so its sections above hold for it. Follow-up candidates: _None._

## Whole run

- `scripts/format.sh` over the 4 changed C# files: `Formatted 0 of 4 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --no-build --project architecture`: Passed: 368, Failed: 0.

Role: cleaner
Commit: 39965ce
Verdict: clean

The prompt carried no intended fix or suspected cause. This pass concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so it has one section.

## Whole run

### Formatted
_None._ (`Formatted 0 of 77 file(s).` over every changed `.cs` file, base `origin/main`; run with `--force`, since the multi-file confirmation prompt cannot be answered here.)

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project formatter`, the changed test classes: 1525 passed, 0 failed, 0 skipped
- `--project analyzer`, the changed test classes: 941 passed, 0 failed, 0 skipped
- Text-only proof: not applicable (no comment fix after an audit)

### Follow-up candidates
_None._

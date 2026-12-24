Role: cleaner
Commit: this handover's own commit (code checked at 2639a9e)
Verdict: clean

The prompt carried no intended fix or verdict. This pass concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so it has one section.

## Whole run

### Formatted
_None._ (`Formatted 0 of 6 file(s).`: the `.cs` files that are both in `git diff dacbecb..HEAD` and in `git diff origin/main...HEAD`.)

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

### Unresolved
_None._

### Checks
- `scripts/build.sh --no-incremental`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project formatter`, classes with `UsingDirective`, `DocumentationComment`, or `PhaseTreeRoundTrip` in the name: 2224 passed, 0 failed
- `--project analyzer`, RH7207: 203 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed
- Text-only proof: not applicable (no comment fix after an audit)

### Follow-up candidates
_None._

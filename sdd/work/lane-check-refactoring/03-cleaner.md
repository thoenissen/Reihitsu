Role: cleaner
Commit: 3506ca8abbc0b0b3353ccd917c39e1821ce1c146
Verdict: clean

Issue: thoenissen/Reihitsu#2416.

## Formatted
_None._ (`Formatted 0 of 5 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

The Release build reported no warning.

## Unresolved
_None._

## Comment fix (decision 3 of 00-lead.md)
"escalates" became "decides" in the exit-code line of the `scripts/lane-check.sh` header and in the summary of `ExitCodes.NoLane`. No other text changed.

## Checks
- `scripts/format.sh` on the 5 changed C# files: `Formatted 0 of 5 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneC"`: `Passed!  - Failed: 0, Passed: 208, Skipped: 0, Total: 208`
- `scripts/verify-text-only.sh --base a956155a --head worktree` (comment edits, run before the commit): `TEXT-ONLY PROOF: FAIL — 1 of 2 changed file(s) carry compiled behavior`. The file is `scripts/lane-check.sh`, which the tool cannot analyze ("not a C# file and not a known non-compiled text path"); its diff is one `#` comment line. `ExitCodes.cs` is reported `text-only` (changed trivia: documentation).

## Follow-up candidates
_None._

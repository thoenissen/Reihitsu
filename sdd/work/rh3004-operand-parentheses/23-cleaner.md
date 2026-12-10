Role: cleaner
Commit: ea67b84
Verdict: warning needs a decision

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 3 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
NU1903 (error under TreatWarningsAsErrors): package `System.Text.Json` 11.0.0 has a known high severity vulnerability (GHSA-jhxf-6qff-p2jg), reported for `src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj`. The run changes no project or props file, so it is not caused by this run (environmental or pre-existing on main). Only a package version bump, `NuGetAudit` change, or `NoWarn` would resolve it; none is a form-only change and all are forbidden to me.

## Checks
- `scripts/build.sh`: 0 Warning(s), 1 Error(s) (the NU1903 restore failure above).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004"`: not run; restore failed with the same NU1903.

## Follow-up candidates
Resolve NU1903 for System.Text.Json 11.0.0 in the repository.

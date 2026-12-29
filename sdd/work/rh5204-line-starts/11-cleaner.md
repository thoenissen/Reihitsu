Role: cleaner
Commit: 37afd11f1b8aa2c32d240d866c59ff6072f6d0f5
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was in my prompt beyond the task of correcting finding 1 of 10-auditor.md.

## Formatted
_None._ `scripts/format.sh` on `tests/Reihitsu.Analyzer.Test/Formatting/RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzerTests.cs`: "Formatted 0 of 1 file(s)."

Comment fix (finding 1 of 10-auditor.md): removed the outdated second sentence of the summary of `VerifyNoDiagnosticsForUnbracedWhileBody`.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
No `scripts/build.sh` or test run, as the task asked for none.

`scripts/verify-text-only.sh --base 831f5ec757ae0d95b0f54977c8c6cd80c0a322d5 --head worktree`:

`TEXT-ONLY PROOF: PASS — base=831f5ec head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._

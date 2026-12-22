Role: cleaner
Commit: 6c7c0d96
Verdict: clean

Repair round 2, the two files of 2695f5ca. The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#2357

Nothing to do: neither file of 2695f5ca changes for this issue.

## thoenissen/Reihitsu#2358

### Formatted

_None._ (`Formatted 0 of 2 file(s).`)

### Warnings resolved

_None._

### Unresolved

_None._

### Follow-up candidates

_None._

## Whole run

### Checks

- `scripts/format.sh tests/Reihitsu.Analyzer.Test/Verifiers/WarningWaveDiagnostics.cs tests/Reihitsu.Cli.Test/EndToEnd/CliTokenAloneGapEndToEndTests.cs`: `Formatted 0 of 2 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project cli --filter "FullyQualifiedName~CliTokenAloneGapEndToEndTests"`: passed 13, failed 0
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~WarningWave"`: passed 18, failed 0

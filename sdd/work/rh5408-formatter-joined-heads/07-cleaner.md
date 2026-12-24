Role: cleaner
Commit: 18dfb17
Verdict: clean

Both issues of the run share the changed tree and there is nothing to report per issue, so every result is under *Whole run*.

## thoenissen/Reihitsu#2120

See *Whole run*.

## thoenissen/Reihitsu#2124

See *Whole run*.

## Whole run

### Formatted

`tests/Reihitsu.Analyzer.Test/Naming/RH4115LocalVariableCasingAnalyzerTests.cs` (unchanged by the run before; accepted by the maintainer): four method heads with a wrapped tuple return type are joined, 10 insertions, 21 deletions. The 39 changed C# files of the run needed no formatting.

`scripts/format.sh src tests --check` before formatting reported that file as the only one of 2472 to need formatting, so the new formatter changes no other file of `src/` or `tests/`.

### Warnings resolved

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- formatter, the filter of 05: Passed 503, Failed 0.
- analyzer, filter `RH5401|RH5408|RH5419|RH5108|RH5109|RH3202|RH4115`: Passed 1227, Failed 0.
- core, filter `SyntaxNodeUtilitiesTests`: Passed 119, Failed 0.
- architecture: Passed 367, Failed 0.

### Follow-up candidates

_None._

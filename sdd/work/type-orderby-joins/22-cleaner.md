Role: cleaner
Commit: 6f06705
Verdict: clean

After repair round 3 (C# changes of `85c198c..HEAD`: one test file).

## thoenissen/Reihitsu#2105

No cleanup needed; the checks are in *Whole run*.

## thoenissen/Reihitsu#2106

Nothing to do.

## Whole run

### Formatted

_None._ `scripts/format.sh tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineHeaderTests.cs --force`: "Formatted 0 of 1 file(s)."

### Warnings resolved

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: "Build succeeded.", 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests"`: Failed: 0, Passed: 70, Total: 70.
- No text-only proof: no comment was fixed.

### Follow-up candidates

_None._

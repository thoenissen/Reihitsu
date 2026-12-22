Role: cleaner
Commit: 6f9bef0
Verdict: clean

After the final repair round (C# changes of `9d577b0..6f9bef0`: two production files, two test files).

## thoenissen/Reihitsu#2105

No cleanup needed; the checks are in *Whole run*.

## thoenissen/Reihitsu#2106

Nothing to do.

## Whole run

### Formatted

_None._ `scripts/format.sh <the four files> --force`: "Formatted 0 of 4 file(s)."

### Warnings resolved

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: "Build succeeded.", 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~InterpolatedAttributeListLayoutTests"`: Failed: 0, Passed: 24, Total: 24.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests"`: Failed: 0, Passed: 72, Total: 72.
- No text-only proof: no comment was fixed.

### Follow-up candidates

_None._

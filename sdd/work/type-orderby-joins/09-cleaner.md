Role: cleaner
Commit: 354f22b
Verdict: clean

## thoenissen/Reihitsu#2105

No cleanup needed; the checks are in *Whole run*.

## thoenissen/Reihitsu#2106

No cleanup needed; the checks are in *Whole run*.

## Whole run

### Formatted

_None._ `scripts/format.sh <the 29 changed C# files of 6890905...HEAD> --force`: "Formatted 0 of 29 file(s)." Without `--force` the CLI stops at its confirmation prompt (exit 2, standard input not interactive).

### Warnings resolved

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: "Build succeeded.", 0 Warning(s).
- `scripts/test.sh --project formatter`, filter over the changed test classes: Failed: 0, Passed: 482, Total: 482.
- `scripts/test.sh --project analyzer`, filter over the changed test classes: Failed: 0, Passed: 823, Total: 823.
- `scripts/test.sh --project cli`, filter over the changed test class: Failed: 0, Passed: 4, Total: 4.
- No text-only proof: no comment was fixed.

### Follow-up candidates

_None._

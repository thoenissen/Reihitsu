Role: cleaner
Commit: d23cb05
Verdict: #1158: clean; #1843: clean

The prompt and the handovers carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1158

### Formatted
_None._

### Warnings resolved
_None._ The Release build reported no warning.

### Unresolved
_None._

### Checks
In *Whole run*.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1843

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
In *Whole run*.

### Follow-up candidates
_None._

## Whole run

### Checks

| Command | Result |
|---|---|
| `scripts/format.sh` over the three changed C# files (`git diff --name-only --diff-filter=d origin/main...HEAD -- '*.cs'`) | `Formatted 0 of 3 file(s).` |
| `scripts/build.sh --no-install` | `Build succeeded.` `0 Warning(s)` `0 Error(s)` |
| `scripts/test.sh --no-install --project analyzer --filter "FullyQualifiedName~RH5108"` | `Passed!  - Failed: 0, Passed: 116, Skipped: 0, Total: 116` |

No comment was changed, so no text-only proof applies.

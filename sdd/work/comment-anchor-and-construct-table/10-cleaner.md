Role: cleaner
Commit: 9882f10
Verdict: clean

## thoenissen/Reihitsu#1097

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

## thoenissen/Reihitsu#1098

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

## Whole run

### Checks
- `scripts/format.sh <35 changed C# files> --check`: `0 of 35 file(s) need formatting.` (A first call without `--check` or `--force` stopped at the confirmation prompt, exit 2, and wrote nothing.)
- `scripts/build.sh --no-incremental` (Release): 0 Warning(s), 0 Error(s).
- Focused tests on that build (`--no-build`):
  - analyzer, classes of the changed test files: 1323 passed, 0 failed
  - formatter, classes of the changed test files except the cost class: 215 passed, 0 failed
  - core, `FluentChainUtilitiesTests`: 2 passed, 0 failed
  - cost, `CommentPositionAnalyzerBaseCostTests` and `LongExpressionCostTests`: 8 and 37 passed, 0 failed
- Text-only proof: not applicable, no comment fix.

### Follow-up candidates
_None._

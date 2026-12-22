Role: cleaner
Commit: the commit that adds this file (checked at 3c1de81)
Verdict: clean

## Formatted
_None._ (`Formatted 0 of 5 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh <the 5 changed C# files> --no-install`: 0 of 5 changed.
- `scripts/build.sh --no-install`: `Build succeeded. 0 Warning(s) 0 Error(s)`.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~CliPackageTests|FullyQualifiedName~TextOnlyProof" --no-install` (Release): `Passed! - Failed: 0, Passed: 22, Skipped: 0, Total: 22`.

## Follow-up candidates
_None._

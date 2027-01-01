Role: cleaner
Commit: b5d7e2c6e23b04274b066c2263d6180fc69ae09b
Verdict: clean

Repair round 3, on the tree with origin/main merged. `Commit` is the head that was checked.

## Formatted
_None._ (`scripts/format.sh` over the 14 changed C# files: "Formatted 0 of 14 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- Analyzer, RH3108 classes and the RH5110 and RH5404 another-build classes: Passed 181 of 181, 0 failed, 0 skipped.
- Formatter, `DeclarationClosingBraceSemicolonExtensionBlockTests`: Passed 12 of 12.
- Architecture: Passed 375 of 375.
- The self-hosting project was not run here; decision 15 gives it to the validator.

## Follow-up candidates
_None._

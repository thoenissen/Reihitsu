Role: cleaner
Commit: dd06ada (tree checked; no code changed by this step)
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the analyzer and the four RH5309 test files changed since 4064dff: 0 of 5 formatted. The three tooling test files in that diff came with the merge of `origin/main` and are not the run's.)

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `--project analyzer --filter "FullyQualifiedName~RH5309&TestCategory!=Cost"`: Passed 243, Failed 0.
- `--project architecture`: Passed 375, Failed 0.
- `--project cost --filter "FullyQualifiedName~RH5309"`: Passed 6, Failed 0.

## Follow-up candidates
_None._

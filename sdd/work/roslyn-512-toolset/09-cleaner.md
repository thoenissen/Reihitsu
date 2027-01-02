Role: cleaner
Commit: 803c5dc1 (tree checked; this handover is the only change on top)
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the eight changed C# files formatted none. It skipped `scripts/proof/verify-text-only.cs` as having syntax errors (the `#:` directives of a file-based app).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-incremental`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5103|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests|FullyQualifiedName~RH5601"`: Passed, 543 of 543, 0 skipped.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterEntryPointTests"`: Passed, 36 of 36, 0 skipped.
- `scripts/test.sh --project architecture`: Passed, 375 of 375, 0 skipped.

## Follow-up candidates
_None._

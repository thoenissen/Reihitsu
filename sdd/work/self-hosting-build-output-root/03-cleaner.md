Role: cleaner
Commit: 6047e2baf0e1401662b7ea8251b6fa4ece318abd
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 6 changed C# files: "Formatted 0 of 6 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --no-build --project selfhosting --filter 'FullyQualifiedName!~FormatterSelfHostingTests'`: Failed: 1, Passed: 442, Total: 443. The failure is `WorkingDocumentsDirectoryContainsNoFiles`, expected while `sdd/work/` exists.
- Formatter rows of the changed files: Passed: 18, Failed: 0

## Follow-up candidates
_None._

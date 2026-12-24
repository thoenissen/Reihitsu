Role: cleaner
Commit: 575c9b1de6ae830b2983cc35f57939d0f2f1780e
Verdict: clean

Repair round 1, after the merge of origin/main.

## Formatted
_None._ (`scripts/format.sh` over the six changed C# files: 0 of 6 formatted.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMember|FullyQualifiedName~RH8203|FullyQualifiedName~XmlDocumentationExpander"`: `Passed!  - Failed: 0, Passed: 427, Skipped: 0, Total: 427`.

## Follow-up candidates
_None._

Role: cleaner
Commit: (this commit)
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over every changed and new C# file reformatted 0 files.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2101 | `KeptParts.Part` | Moved to its own file as `KeptPart` (same members) |
| S2365 | `KeptParts.Spans` | Now the method `GetSpans()`; the one caller updated |
| RH2009 | `KeptParts.Restore` | Per-part loop moved to `CollectRestoredTokens` |
| RH2009 | `KeptParts.KeepAfterLineBreakRewriter` | Gap computation moved to `MarkJoinedGaps` |
| RH2008, S6966 | `ReihitsuFormatter.FormatNodeInDocumentAsync(…parts…)` | Re-layout loop moved to private `FormatAroundPartsAsync`, which awaits `GetRootAsync` |
| RH5025 | `ReihitsuFormatter.cs` | No longer reported after the above |
| CS0419 | 70 crefs in 26 formatter test files | cref names the three-parameter overload in full (comments only) |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter`: Passed 9093, Failed 0.
- `scripts/test.sh --project analyzer` filtered to RH5101, RH5102, RH5403, RH5404: Passed 432, Failed 0.

## Follow-up candidates
_None._

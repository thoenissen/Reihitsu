Role: cleaner
Commit: 1bffed2
Verdict: clean

## Formatted
The first run over the 32 changed C# files changed none. The run after the DynamicData conversion reformatted the object initializers in the three converted test files. The format command needed `--force`, because it asks for confirmation for this many files.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7110 (3) | `AttachedPartLineBreakCodeFixProviderBase.cs` | The protected methods moved above the private ones |
| RH8201 | `RH5124...CodeFixProvider.cs`, `JoinOutsideChainAsync` | `<inheritdoc/>` with the former summary as `<remarks>` |
| RH2010 (4, self-hosting run, not the build) | RH5124 and RH5125 analyzer tests, `UnsupportedAttributeArgumentListCommentTests.cs` | The `DataRow` cases moved to `DynamicData` properties; same values, display names, and order (15, 15, 16, 14 rows) |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- analyzer (changed and affected rules): 1452 passed, the same count before and after the conversion
- formatter (unsupported, opening bracket spacing, line start, list element interior): 5392 passed, the same count before and after
- cli (`CommentOrDirectiveInFrontOfAnAttachedPart`): 8 passed
- cost (RH5124, RH5125, `WrappedListAnalysisCostTests`): 21 passed
- architecture: 375 passed
- selfhosting (whole project): 8333 passed, 1 failed, `WorkingDocumentsDirectoryContainsNoFiles`, which fails while the run's `sdd/work/` files exist

The cli and cost runs came before the conversion, which touches neither.

## Follow-up candidates
_None._

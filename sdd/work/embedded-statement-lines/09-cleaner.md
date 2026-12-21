Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

My prompt carried no intended fix, suspected cause, or verdict; none was used.

## thoenissen/Reihitsu#2250
Formatted: _None._ Warning resolved: IDE0032 at `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` (see Whole run).

## thoenissen/Reihitsu#2232
Formatted: _None._ No warnings in its files.

## Whole run

## Formatted
`BracePlacer.cs` only (after my edit). `scripts/format.sh` over the 17 changed C# files: `Formatted 0 of 17 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| IDE0032 (use auto property) | `BracePlacer.cs:19` | Removed the `_gapNormalizer` field; `GapNormalizer` is a get-only auto property set in the constructor; uses renamed |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- formatter filter (BracePlac, EmbeddedStatementLineBreakTests, ContainedBlockRewriterTests, LabelColonSpacingTests): `Passed: 66, Failed: 0`

## Follow-up candidates
_None._

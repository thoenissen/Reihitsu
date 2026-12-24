Role: cleaner
Commit: 405017c
Verdict: clean

The lead's prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the one C# file of `git diff 28bdf59..HEAD -- src tests` (`RH6021ColonsMustBeSpacedCorrectlyFormatterTests.cs`): `Formatted 0 of 1 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- analyzer, filter `FullyQualifiedName~RH6021`: Failed: 0, Passed: 32, Total: 32.
- Text-only proof: not applicable, no comment fix after an audit.

## Follow-up candidates
_None._

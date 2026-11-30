Role: cleaner
Commit: see git log
Verdict: clean

## Formatted
`src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2008 | `ParseConfiguration` | The section switch moved into new private `ParseSection`, which returns whether the section is known. |
| RH2008 | `ParseDesign` | The setting switch moved into new private `ParseDesignSetting`, which returns whether the setting is known. |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- Focused analyzer tests (RH0001, RH2008, RH4009, RH8402): Passed! Failed 0, Passed 378.

## Follow-up candidates
_None._

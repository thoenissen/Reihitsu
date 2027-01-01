Role: cleaner
Commit: 976f407
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 24 C# files changed against `origin/main`: 0 formatted; again over the edited file: 0.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7110 (9 errors, members ordered from most to least accessible) | `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | The private `StartsLine` moved, unchanged, from between the public members to the end of the private members |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `--project analyzer`, filter of `05-test-implementer.md`: 568 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCostTests"`: 14 passed, 0 failed.
- `--project analyzer`, `SelfHosting|FixAllProviderCreation|RH5103|RH5030|RH3208`: 410 passed, 0 failed.

## Follow-up candidates
_None._

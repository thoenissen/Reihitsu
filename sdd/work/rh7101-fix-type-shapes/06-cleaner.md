Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` formatted only the new partial file once, after I created it.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2111 (573 lines, limit 500; an error under TreatWarningsAsErrors) | `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | Moved the private split-field members (`IsSplitFieldInContext` through `FindCorrespondingNode`) unchanged into the new partial part `ReihitsuFormatter.SplitField.cs`; each part is checked on its own. |
| CS0419 (about 50, ambiguous cref) | 24 files under `tests/Reihitsu.Formatter.Test` | `cref="ReihitsuFormatter.FindUnsupportedSyntax"` became `cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"`. Documentation only. |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- Formatter focused tests (field split, unsupported-syntax entry point) and architecture tests: see the lead's re-run; results below.

## Follow-up candidates
_None._

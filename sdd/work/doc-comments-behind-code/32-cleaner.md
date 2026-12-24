Role: cleaner
Commit: this handover's own commit
Verdict: clean

The prompt carried no intended fix or verdict. This pass concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so it has one section.

## Whole run

### Formatted
_None._ (`Formatted 0 of 86 file(s).`: every `.cs` file of `git diff --name-only origin/main...HEAD`; `--force` answers the CLI's confirmation prompt. The one file changed afterwards: `Formatted 0 of 1 file(s).`)

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| CA1826 | `src/Reihitsu.Formatter/Pipeline/UsingDirectives/Utilities/UsingTrailingTriviaBuilder.cs(81,38)`, `RemoveComments` | `result.LastOrDefault().IsKind(..)` becomes `result.Count > 0 && result[result.Count - 1].IsKind(..)`; an empty list gives `false` as before |

### Unresolved
_None._

### Checks
- `scripts/build.sh --no-incremental`, after the change: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project formatter`, the changed test classes since 7252c77 and every `UsingDirective` class: 617 passed, 0 failed
- `--project analyzer`, the changed test classes since 7252c77 and RH72xx: 1371 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed
- `--project cost`, `LongExpressionCostTests`, on its own: 39 passed, 0 failed
- Text-only proof: not applicable (no comment fix after an audit)

### Follow-up candidates
_None._

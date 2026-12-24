Role: cleaner
Commit: this handover's own commit (code checked at 784f349, origin/main b2dd44e merged)
Verdict: clean

The prompt carried no intended fix or verdict. This pass concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so it has one section.

## Whole run

### Formatted
_None._ (`Formatted 0 of 14 file(s).`: the `.cs` files that are both in `git diff 3cc14cf..HEAD` and in `git diff origin/main...HEAD`; `--force` answers the CLI's confirmation prompt.)

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

### Unresolved
_None._

### Checks
- `scripts/build.sh --no-incremental`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `--project formatter`, classes with `UsingDirective`, `DocumentationComment`, `PhaseTreeRoundTrip`, `CommentBehindOpeningBrace`, `SeveralComments`, `Semicolon`, `Cleanup`, or `Whitespace` in the name: 3319 passed, 0 failed
- `--project analyzer`, RH5022, RH5205, RH7207: 343 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed
- Text-only proof: not applicable (no comment fix after an audit)

### Follow-up candidates
_None._

Role: cleaner
Commit: 383cb2412b369d653b096baf12c8153c64c36d3a
Verdict: clean

The run's two issues share these files, so both sections point at the whole run.

## thoenissen/Reihitsu#960

Nothing separate; see *Whole run*.

## thoenissen/Reihitsu#1579

Nothing separate; see *Whole run*.

## Whole run

### Formatted
`scripts/format.sh` without options, as `AGENTS.md` on the merged tree gives it, over the 10 files of `git diff --name-only origin/main HEAD -- '*.cs'`. It changed 4; a second run changed 0.

- `src/Reihitsu.Formatter/Pipeline/Cleanup/CleanupPhase.cs`
- `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5602CodeMustNotContainTrailingWhitespaceFormatterTests.cs`
- `tests/Reihitsu.Formatter.Test/Regression/Cleanup/DirectiveLineEndWhitespaceTests.cs`
- `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeDirectiveLineEndTests.cs`

All changes are line wraps (pattern, collection expressions, argument lists, a binary expression).

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

### Unresolved
_None._

### Checks
- `scripts/build.sh`: exit 0, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~EndOfFileWhitespaceTests|FullyQualifiedName~CleanupPhase"`: 154 passed, 0 failed, 0 skipped.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5205|FullyQualifiedName~RH5404"`: 525 passed, 0 failed, 0 skipped.

### Follow-up candidates
_None._

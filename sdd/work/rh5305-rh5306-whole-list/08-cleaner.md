Role: cleaner
Commit: d569846
Verdict: clean

No intended fix, cause, or hoped-for verdict was in the prompt.

## Formatted
_None._ (20 changed C# files, 0 changed by the formatter.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7110 | `src/Reihitsu.Analyzer/Base/CommentPositionAnalyzerBase.cs(49,19)` | `internal IsReportedComment` moved above `protected abstract IsMisplaced` |
| S3267 | `src/Reihitsu.Analyzer/Base/CommentPositionAnalyzerBase.cs(65,32)` | The `if` in the loop of `OnSyntaxTree` became `.Where(IsReportedComment)` |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `test.sh --project analyzer` (RH5305, RH5306, RH5207, RH503x, RH504x, MisplacedCommentUtilities): 1133 passed, 0 failed
- `test.sh --project cost` (WrappedListAnalysis, CommentPositionAnalyzerBaseCost): exit 0, Failed: 0, Passed: 14
- `test.sh --project architecture`: 368 passed, 0 failed

## Follow-up candidates
_None._

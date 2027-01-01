Role: implementer
Commit: 6506897a
Verdict: tests pass

Repair round 2, items 1, 2, and 4 of the worklist. The prompt carried no intended fix, cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | Where the last placement of the parts records the parts that cannot keep their lines, it also records the target's embedded statement when RH5120-009 says so (`IsWrittenFromOwner`, `IsOneOrTwoLevelsRightOf`). `PlaceLine` takes the written column and the move instead of their sum. `RecordRawStringLinesLeftOfTarget` is now `RecordRawStringLines`, because it also counts the lines; its own condition is unchanged | RH5120-009, FMT-PIPE-045 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartPlacement.cs` | Holds the first token of the embedded statement when that statement is a part (read from `FormattingContext.AddsBraces`), the column of the owner's first token, and the leftmost later line that moves with the part's first token | RH5120-009 |
| `KeptParts.cs`, `ReihitsuFormatter.cs`, `ReihitsuFormatter.KeptParts.cs` | Summaries only | RH5120-009 |
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs`, `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | Summaries only: the two lists of finding 2 are complete | item 2 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ReportedSingleLineCodeUtilities.cs` | New: `IsInsideCodeReportedForOneLine` with its private `StartsOnHeaderLine`, moved unchanged out of the RH5120 fix; both fixes call it | item 4; RH5120-008, RH5121-007 |
| `sdd/specs/analyzer/RH5120.md`, `sdd/specs/README.md` | The new type under `Code owners`, header and index row; no requirement text changed | `sdd/README.md`, *Spec format* |

Which lines count is not decided again: a line counts exactly where the placement moves it, by the same number of columns as the part's first token.

## Policy owners
- **Whether the embedded statement is written from itself:** `rg -n "RH5120-009|IndentSize != 0" src -g '*.cs'`. One owner, `KeptPartLayout.IsWrittenFromOwner`; the fix holds no condition of its own.
- **Code that waits for another rule's fix:** `rg -ln "IsReported\(" src/Reihitsu.Analyzer.CodeFixes -g '*.cs'`. One owner, `ReportedSingleLineCodeUtilities`.

## Production diff size
Run: 25 files changed, 803 insertions(+), 127 deletions(-). This round: 10 files changed, 203 insertions(+), 63 deletions(-); about 33 of the insertions are the moved methods. New type: `ReportedSingleLineCodeUtilities` (internal). No new public member.

## Deleted special cases
_N/A._

## Tests run
All in Debug. Before the change, the two classes of runs in `14-test-implementer.md` gave its numbers: 36 failed and 107 passed, 1 failed and 6 passed. After it:

- `--project analyzer --filter "FullyQualifiedName~RH5120|FullyQualifiedName~RH5121|FullyQualifiedName~RH540|FullyQualifiedName~RH5204|FullyQualifiedName~RH5417|FullyQualifiedName~RH3208|FullyQualifiedName~RuleOrder"`: 2324 passed, 0 failed
- `--project formatter --filter "FullyQualifiedName~LayoutOnlyMode|FullyQualifiedName~FormatNodeInDocument|FullyQualifiedName~Indentation"`: 1178 passed, 0 failed
- `--project architecture`: 375 passed, 0 failed, with the spec headers changed
- `scripts/format.sh` on the changed C# files: nothing left to format

`apply-fix.sh RH5120`, LF and CRLF, on shapes no test holds: an interpolated raw string with a line in its hole, in the column of the statement (keeps its code) and one level right of the `do` (laid out); a raw string that a join moves with its argument (keeps its code); a hole of a verbatim interpolated string (keeps its column and its code); a `#pragma` line between arguments (does not count).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Role: implementer
Commit: 38736e4
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/TriviaFreeCommentRemover.cs` | Deleted the private `IsComment` (four comment kinds); `IsRemoved` now calls `Reihitsu.Core.SyntaxTriviaUtilities.IsCommentTrivia`; added `using Reihitsu.Core;` | none (tooling; issue thoenissen/Reihitsu#2203) |

`IsCommentTrivia` tests `SingleLineCommentTrivia`, `MultiLineCommentTrivia`, and, through `IsDocumentationCommentTrivia`, `SingleLineDocumentationCommentTrivia` and `MultiLineDocumentationCommentTrivia` — the same truth table as the deleted method. `IsRemoved`'s XML summary still describes the code (FC-031). `Reihitsu.Core` is reached transitively through the existing `Reihitsu.Analyzer` project reference (`Reihitsu.Analyzer.csproj` references `Reihitsu.Core`); no project reference was added.

## Policy owners
`rg -n "MultiLineDocumentationCommentTrivia" src --type cs -l`: in `src/Reihitsu.Tooling` only `TriviaFreeCommentRemover.cs` remains, through `EndsWithOwnLineBreak` (documentation-comment and region-directive kinds that end with a line break — a different predicate, not a comment-kind test). The shared owner of the comment-kind predicate is `SyntaxTriviaUtilities.IsCommentTrivia` in `src/Reihitsu.Core/SyntaxTriviaUtilities.cs`. The other hits are in Core, Formatter, Analyzer, CodeFixes, and Playground and are outside this run's lane (the Core copy in `SyntaxIndentationUtilities` is the lead's decision 1).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 3 insertions(+), 14 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"`: Passed 65, Failed 0. (The handed-over row passed before the change too, as the handover states.)
- `scripts/test.sh --project architecture`: Passed 331, Failed 0.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Role: implementer
Commit: bd99787
Verdict: tests pass

Repair round 2, finding 3 of `15-auditor.md`. Before the change, filter `FullyQualifiedName~RH3201`: 7 of 236 tests failed, as `16-test-implementer.md` says. The finding carries a suggested change; the change below was derived from RH3201-002 and the code, and comes to the same condition in the same method.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/CommentBlockLines.cs` | `AddCode`: code whose last character is a line break ends the line, so a comment on the next line does not follow it. This is the text of a misplaced directive, which Roslyn keeps as a skipped token; every member of the finding goes through this method | RH3201-002, *follows code* |

The code fix is unchanged.

## Policy owners
- What a line break character is: `rg "IsLineTerminator|SyntaxFacts.IsNewLine" src` — `LineEndingUtilities.IsLineTerminator`, reused. `PlaygroundHighlighter` asks `SyntaxFacts.IsNewLine` for its own highlighting; not touched.
- Which trivia ends its line: `SyntaxTriviaUtilities.EndsLine`, unchanged, because its other consumers would change with it. It still decides for line breaks and `///` comments here.

## Production diff size
Run: 3 files changed, 372 insertions(+), 119 deletions(-). This round: 1 file changed, 3 insertions(+), 2 deletions(-). No new type in this round.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh --max-line-length 2147483647` over the file: 0 of 1 changed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3201"`: 236 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH3201|FullyQualifiedName~CommentPositionAnalyzerBase"`, alone: 8 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

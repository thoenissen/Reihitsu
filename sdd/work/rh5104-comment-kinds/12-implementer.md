Role: implementer
Commit: 3b404af
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineAnalyzer.cs` | Finding 1 of `11-auditor.md`: `OnSyntaxTree` walks `syntaxRoot.DescendantTokens()`; the walk into trivia, its filter, and the wrong comment are removed. The method summary was re-read and still holds: directives are not visited | RH5104-001, -002; no output changes |

## Policy owners

_N/A._ The repair touches no policy.

## Production diff size

3 files changed, 150 insertions(+), 90 deletions(-). This round: 1 file changed, 1 insertion(+), 5 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

All in Debug:

- Finding checked with a temporary test (removed), before and after the repair, in `None` and `Parse`: `M(); ) /* a */ ] /** b */ M(); // c` below `#if X // d` and `#endif`. The same three comments are reported each time: `a`, `b`, `c`.
- `--project analyzer --filter "FullyQualifiedName~RH5104"`: 156 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~RH5104"`: 8 passed, 0 failed.
- `--project architecture`: 367 passed, 0 failed.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

The prompt named the auditor's suggested change as a suggestion only; the repair matches it after the check above.

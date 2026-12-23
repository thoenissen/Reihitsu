Role: implementer
Commit: 2b8c50d9
Verdict: #960: tests pass; #1579: tests pass

Repair round 2. Both issues share the requirement and the method, so the change is written once. No intended fix or hoped-for verdict was in the prompt.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Cleanup/CleanupPhase.cs` | `RemoveWhitespaceAtLineEnd` also shortens the token whose text reaches behind the line's content, in the same replacement as the trivia. The trimming loop is now the helper `TrimEnd(string)`, which the overloads for a token and for a trivia share. The summaries no longer say that whitespace in a token's text stays. | FMT-CLEAN-011, FMT-CLEAN-004 |

FMT-CLEAN-007 needed no code change: its behavior was already as decided.

In a probe of 20 directive lines, the token that ends in whitespace was always a `StringLiteralToken`, also for the content of `#:`, so one way to build the shortened token is enough. The value of the token is trimmed by itself and not cut by the same number of characters, because the compiler gives `"""a` an empty value.

## Policy owners

- Whitespace at a directive's line end: `rg -n 'SyntaxFacts.IsWhitespace\(' src/Reihitsu.Formatter src/Reihitsu.Core -g '*.cs'`: `CleanupPhase` only.

## Production diff size

`1 file changed, 105 insertions(+), 3 deletions(-)`; the round: 46 insertions, 18 deletions. No new type, no new non-private member.

## Deleted special cases

_N/A._

## Tests run

All in Debug. Before the change, the filters of `12-test-implementer.md` gave its numbers: Formatter 25 failed, 52 passed; Analyzer 3 failed, 197 passed. After it:

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~Cleanup|FullyQualifiedName~RegionLineForm|FullyQualifiedName~ReihitsuFormatterNodeRegion|FullyQualifiedName~PipelineInvariant"`: 293 passed, 0 failed
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404|FullyQualifiedName~RH5205"`: 523 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed

`scripts/format.sh` on `CleanupPhase.cs` changes nothing. The Release build was not run.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

Role: implementer
Commit: 14c84b42
Verdict: #960: tests pass; #1579: tests pass

Repair round 3, finding 5 of `16-auditor.md`. Both issues share the requirement and the method, so the change is written once. The audit's suggested change was not taken as input; the condition follows FMT-CLEAN-011 as amended by `17-spec-author.md`.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Cleanup/CleanupPhase.cs` | `RemoveWhitespaceAtLineEnd` no longer picks a token of the kind `IdentifierToken` for shortening, so the identifier stays as written; whitespace trivia behind it is still removed. Its summary and that of `TrimEnd(SyntaxToken)` name the identifier. | FMT-CLEAN-011, *Not a character of an identifier* |

The condition excludes identifiers, as the requirement does, instead of admitting only `StringLiteralToken`.

## Policy owners

- Whitespace at a directive's line end: `rg -n 'SyntaxFacts.IsWhitespace\(' src/Reihitsu.Formatter src/Reihitsu.Core -g '*.cs'`: `CleanupPhase` only.

## Production diff size

`1 file changed, 109 insertions(+), 3 deletions(-)`; the round: `1 file changed, 9 insertions(+), 5 deletions(-)`. No new type, no new non-private member.

## Deleted special cases

_N/A._

## Tests run

All in Debug. Before the change: Formatter 12 failed, 82 passed; Analyzer 2 failed, 160 passed, as `18-test-implementer.md` says. After it:

- `scripts/test.sh --configuration Debug --no-build --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~Cleanup|FullyQualifiedName~RegionLineForm|FullyQualifiedName~ReihitsuFormatterNodeRegion|FullyQualifiedName~PipelineInvariant"`: 310 passed, 0 failed
- `scripts/test.sh --configuration Debug --no-build --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404|FullyQualifiedName~RH5205"`: 525 passed, 0 failed
- `scripts/test.sh --configuration Debug --no-build --project architecture`: 367 passed, 0 failed

`scripts/format.sh --force` over 144 fixtures (LF): 18 line forms, among them keywords, `@x`, unclosed strings and character literals, and numbers, each with `U+FEFF` alone, with spaces behind it, with a space and a second `U+FEFF` behind it, and with spaces only, active and inactive. None throws; three are skipped for syntax errors (active `#nullable disable` with `U+FEFF` directly behind it). In the others, a `U+FEFF` directly behind a word stays and everything behind it is removed.

`scripts/format.sh` on `CleanupPhase.cs` changes nothing. The Release test run was not done.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

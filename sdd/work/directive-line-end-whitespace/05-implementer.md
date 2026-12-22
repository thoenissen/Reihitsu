Role: implementer
Commit: f02c77d
Verdict: #960: tests pass; #1579: tests pass

## thoenissen/Reihitsu#960

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Cleanup/CleanupPhase.cs` | The leading trivia of every token also goes through the new private `CleanDirectiveLineEnds`. For each directive other than `#region` / `#endregion`, `RemoveWhitespaceAtLineEnd` finds the end of the line's content and drops the whitespace trivia behind it, the trivia behind skipped text included; `TrimEnd` shortens a `//` comment that reaches behind it. Whitespace in a token's own text is in no trivia, so it stays without a check of its own. | FMT-CLEAN-011, FMT-CLEAN-004, FMT-CLEAN-007 |
| `sdd/formatter-architecture.md` | `CleanDirectiveLineEnds` added to the guard column of the `CleanupPhase` row, which `01-spec-author.md` leaves to the implementer | — |

### Policy owners

- Whitespace at a directive's line end: `rg -n 'DirectiveTriviaSyntax|IsWhitespace\(' src/Reihitsu.Formatter -g '*.cs'`: `CleanupPhase` only. `RegionNamingRewriter` keeps the region lines; `TabReplacementPhase` replaces tabs and removes nothing.
- Trimming whitespace trivia from the end of a list (`TriviaListUtilities.RemoveTrailingWhitespace`): no copy added. The new code removes trivia by position inside one directive, over several tokens and skipped text.

## thoenissen/Reihitsu#1579

### Changes

The same method: `TrimEnd` also shortens the message text of a directive (`CleanupPhase.cs`, FMT-CLEAN-011).

### Policy owners

As for #960.

## Whole run

### Production diff size

`1 file changed, 77 insertions(+), 3 deletions(-)`; no new type, no new non-private member.

### Deleted special cases

_N/A._

### Tests run

All in Debug. Before the change, the handed-over filters gave the numbers of `04-test-implementer.md`: Formatter 58 failed, 34 passed; Analyzer 9 failed, 226 passed. After it:

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~Cleanup|FullyQualifiedName~RegionLineForm|FullyQualifiedName~ReihitsuFormatterNodeRegion|FullyQualifiedName~PipelineInvariant"`: 278 passed, 0 failed
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404|FullyQualifiedName~RH5205"`: 523 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed
- After a last edit of one documentation comment: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~Cleanup"`: 217 passed, 0 failed

`scripts/format.sh` on `CleanupPhase.cs` changes nothing. The Release build was not run.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

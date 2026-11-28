Role: implementer
Commit: e4f2707
Verdict: tests pass

My prompt named decision 10 and the failing tests of 06-test-implementer.md. It carried no intended fix, suspected cause, or hoped-for verdict beyond that.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | `ContainsDirectiveWithPartnerOutside` and its private helper `GetPositionSensitiveDirectiveKind` removed. The file is identical to `origin/main` again | Decision 10 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | `TryCreateChanges` refuses when `SyntaxTriviaUtilities.SplitsDirectivePair(root, firstToken.SpanStart, lastToken.Span.End)` holds: the opening brace goes in front of the body's first token and the closing brace behind its last token. Inline comment rewritten | SHARED-BRACE-003 → SHARED-FIX-003 (RH5405–RH5407) |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ExpressionBodyCodeFixUtilities.cs` | `BracesWouldSplitDirectivePair` calls `SplitsDirectivePair(root, expression.SpanStart, semicolon end)`, so the opening brace sits where `=>` is and the closing brace where `;` is. A directive in the `;`'s leading trivia counts as inside. XML summary rewritten; the unused `Microsoft.CodeAnalysis.Text` using removed | SHARED-BODY-005 → SHARED-FIX-003 (RH3202–RH3208) |

The registrations in `ExpressionBodyToBlockCodeFixProviderBase{TNode}`, RH3202, and RH3203 are unchanged. Their comments already say "split a directive pair". The RH7310 and `ControlFlowBraceTransform` changes of 8dc1854 are untouched: the formatter guard keeps FMT-STRUCT-003's scope.

## Policy owners

- `rg -n "SplitsDirectivePair|ContainsDirectiveWithPartnerOutside|DirectivePairSplitScan" src --type cs`: one owner, `SyntaxTriviaUtilities.SplitsDirectivePair` with `DirectivePairSplitScan`. Its callers are RH7004, `StatementBracesCodeFixProviderBase`, and `ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair`. The kind comparison is gone.
- `OrderingMoveSafety` and `GetPositionSensitiveDirectives` (moves) are unchanged. They answer a different question (05-spec-author.md, observation on SHARED-ORDER-006).

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 135 insertions(+), 10 deletions(-). The previous round had 8 files, 197/10. `SyntaxTriviaUtilities.cs` dropped out of the diff.

- No new type.
- No new Core member.
- Remaining new member: internal-class public `ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair`.

## Deleted special cases

_N/A._ No shape is declared unsupported.

## Tests run

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "<06-test-implementer.md's filter: RH3202–RH3208, RH5406, RH5407, RH7310, RH7203, RH7004>"
```
Result: `Passed! - Failed: 0, Passed: 697, Total: 697`. The 6 failing cases of 06 now pass, and no test was changed.

Full projects in Debug:

| Project | Result |
|---|---|
| analyzer | `Passed: 12562` |
| core | `Passed: 935` |
| formatter | `Passed: 7674` |
| architecture | `Passed: 247` |

The architecture run ran with the spec author's uncommitted working-tree edit to `sdd/specs/shared/expression-body-conversion.md` in place. That file is not part of my commit.

## Disputed tests or scope

_None._

## Architecture findings

_None._ Decision 10 resolves the finding of 04-implementer.md: one owner for the pair split.

## Follow-up candidates

_None._

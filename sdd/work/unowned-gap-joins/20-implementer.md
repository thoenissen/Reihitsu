Role: implementer
Commit: 0d1841d
Verdict: tests pass

Repair round 2, lane behavior change. Worklist: FMT-SPACE-030 (answers 16A, 17B; decisions 18, 19) so that the tests of `19-test-implementer.md` pass. My prompt carried no intended fix, suspected cause, or hoped-for verdict. I edited no spec and no test.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/QueryKeywordSpacingRule.cs` (new) | `ISpacingRule` that returns 1 when the pair is a gap next to a keyword of the innermost query clause holding both tokens (read from `JoinedGapUtilities.IsQueryKeywordGap`, FMT-BREAK-048's gaps), or when the right token is the keyword that starts a clause or a query continuation other than the query's first `from` (`from` of a `FromClauseSyntax` whose parent is `QueryBodySyntax`; `join`, `let`, `where`, `orderby`, `select`, `group`; a continuation's `into`); `null` otherwise | FMT-SPACE-030 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs` | Rule appended last to `_rules`, so every earlier rule decides first (`descending,` stays tight via FMT-SPACE-004, `in` via FMT-SPACE-024); the order summary names it | FMT-SPACE-002 (rule order) |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | New `public static bool IsQueryKeywordGap(previousToken, token)`: the existing two-sided `IsQueryKeywordOfClauseHolding` check that `GetGap` already made, extracted so that the line-break phase (join), the precheck (refusal), and the spacing phase (space) read the query-keyword gaps from one place. `GetGap` calls it; behavior unchanged | FMT-BREAK-048, FMT-SPACE-030 |

The comment between clauses (decision 18) needed no extra code: the comment is trailing trivia of the clause's last token, so the rule's 1 is written behind the comment by `SyntaxTriviaUtilities.SetTrailingWhitespace` while the whitespace in front of it is collapsed (`)  /*c*/select` → `) /*c*/ select`).

Rule type for the spec's code-owner lines: `QueryKeywordSpacingRule` (`src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/QueryKeywordSpacingRule.cs`). The spacing phase now also reads `JoinedGapUtilities.IsQueryKeywordGap`.

## Policy owners
- Query-keyword gaps: `rg -n "QueryKeyword|IsQueryKeywordOfClauseHolding" src --type cs` — `JoinedGapUtilities` (the one predicate, now `IsQueryKeywordGap`), consumed by `ContinuationJoinRewriter` (join, via `JoinedGap.QueryKeyword`), `PrecheckPhase.JoinedGap` (refusal), and `QueryKeywordSpacingRule` (space). No private copy.
- Clause-start keyword: `rg -n "WhereClauseSyntax|QueryBodySyntax|QueryContinuationSyntax" src --type cs` — `JoinedGapUtilities.GetQueryClauseOfKeyword` (maps a keyword to its clause, all keywords, not "starts a later clause"), `SyntaxIndentationUtilities` (indentation, unrelated), analyzer range-variable helpers (unrelated). No existing owner of "keyword starting a clause behind another clause", so it lives in the new rule.
- Space behind the query `in`: `PrefixKeywordSpacingRule` (FMT-SPACE-024) stays the owner; it runs earlier and decides the same 1.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (with this round): 12 files changed, 518 insertions(+), 122 deletions(-). This round: 3 files, 2 changed (+19/−3) and 1 new (58 lines). New type: `QueryKeywordSpacingRule` (internal sealed). New member: `JoinedGapUtilities.IsQueryKeywordGap` (public on an internal static class; extracted from `GetGap`).

## Deleted special cases
_N/A._

## Tests run
```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Spacing.QueryKeywordSpacingTests"
# Passed!  - Failed: 0, Passed: 70, Skipped: 0, Total: 70
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyFixWritesTheSpace"
# Passed!  - Failed: 0, Passed: 6, Skipped: 0, Total: 6
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ListElementInteriorJoinTests.RangeWrapped"
# Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
scripts/test.sh --configuration Debug --project formatter
# Passed!  - Failed: 0, Passed: 8581, Skipped: 0, Total: 8581
scripts/test.sh --configuration Debug --project analyzer
# Passed!  - Failed: 0, Passed: 13869, Skipped: 0, Total: 13869
scripts/test.sh --configuration Debug --project architecture
# Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282
scripts/test.sh --configuration Debug --project cli
# Passed!  - Failed: 0, Passed: 482, Skipped: 1, Total: 483
```
Changed files formatted with `scripts/format.sh`.

## Disputed tests or scope
- Spec code owner (for the spec author; I did not edit specs): `QueryKeywordSpacingRule` belongs in the `Code owners` line of `sdd/specs/formatter/horizontal-spacing.md` (and wherever the spacing rule types are listed), next to `ForEachInSpacingRule`; `JoinedGapUtilities` may be named for FMT-SPACE-030's scope as well.
- `JoinedGapUtilities.IsQueryKeywordGap` is a newly public member of an internal class, extracted so the spacing rule reads FMT-BREAK-048's gaps from the one owner instead of a copy (FC-015). No other change of scope.

## Architecture findings
_None._

## Follow-up candidates
_None._

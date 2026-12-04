Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/rh5111-fix-guard-span/11-implementer.md`)
Verdict: tests pass

Repair round 1, worklist: finding #1 of `10-auditor.md` (FC-015). The prompt carried no intended fix, suspected cause, or hoped-for verdict; the auditor's suggested change was re-derived from the formatter's call sites below rather than taken as given.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | `ContainsJoinBlockingTrivia` no longer inlines the two `ContainsUnjoinableTrivia` calls with Roslyn's `GetPreviousToken()`. It calls `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(equalsToken), equalsToken)`, which is the predicate and the navigation the formatter uses for the same gap (`LineBreakAssignmentRewriter.NormalizeOperatorPlacement`, `ListElementInteriorJoinRewriter.CanJoin`; the formatter's `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` delegates to the Core helper). The XML summary now says the guard uses the formatter's gap predicate and previous-token navigation (FC-031). | RH5111-005 |

## Policy owners
- `rg "WouldJoinAcrossUnjoinableTrivia" src --glob '*.cs'`: the one owner is `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Core); `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (formatter, internal) delegates to it. Callers: formatter rewriters, RH5101, RH5105, RH5106, RH5107, RH5108, RH5113, RH5408, RH5419, the attribute-placement bases, `FluentChain`, `FluentChainLink`, `SyntaxNodeUtilities`, and now the RH5111 fix. The fix no longer holds a copy.
- `rg "GetPreviousToken\(" src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakAssignmentRewriter.cs src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs`: both use `SyntaxTokenNavigationUtilities.GetPreviousToken` (Core, public); the fix now uses the same.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` (before this commit): 1 file changed, 31 insertions(+), 8 deletions(-).
- Delta of this round: 1 file changed, 3 insertions(+), 3 deletions(-). No new type or member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"`: Passed! Failed 0, Passed 254, Skipped 0, Total 254.
- `scripts/format.sh` on the changed file: Formatted 0 of 1 file(s).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

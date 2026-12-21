Role: implementer
Commit: <see `git log -1 -- sdd/work/core-dead-public-members/03-implementer.md`>
Verdict: tests pass

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside. Step 1 ("see them fail") does not apply: this is a dead-code removal, and the test implementer's tests already passed on the unchanged code (02-test-implementer). The check here is that they still pass and the solution still builds after the removal.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/LineEndingUtilities.cs` | removed `CountLineTerminators(string)` | — (issue list) |
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | removed `HasCommentDirectlyAbove(SyntaxToken)` and `GetLineIndentationTrivia(SyntaxTriviaList)` | — (issue list) |
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | removed `IsAdjacentToNonFormattableLine(int, int, ISet<int>)` | — (issue list) |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | removed `SpanContainsComment(SyntaxNode, TextSpan)` | — (issue list) |
| `src/Reihitsu.Core/TokenGapAnalysis.cs` | removed `OfLeadingTrivia(SyntaxToken, int)` | — (issue list) |
| `src/Reihitsu.Core/FluentChain.cs` | removed `HasPrefix` | — (00-lead decision 3) |

Each removal takes out the member and its XML documentation, and nothing else. No using directive became dead. The Release build, which treats IDE0005 as an error, succeeds with 0 warnings. `System.Collections.Generic` in `RegionDirectiveBlankLineUtilities.cs` is still used (`ISet`/`HashSet`). No `<see cref>` or prose in `src/` named a removed member, so no comment changed (FC-031).

## Policy owners
No policy is touched; only unreferenced members are removed. The helpers the removed members called (`GetLineTerminatorLength`, `OfTriviaRange`, `IsCommentTrivia`, `EndsWithLineBreak`, `GetNonFormattableLineIndices`) stay unchanged (01-skeptic).

Run after the removal: `rg -nw "HasPrefix|HasCommentDirectlyAbove|OfLeadingTrivia|CountLineTerminators|GetLineIndentationTrivia|IsAdjacentToNonFormattableLine|SpanContainsComment" src tests`. Result: no hits.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 150 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/format.sh <the six files>   # Formatted 0 of 6 file(s).
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/build.sh                     # Build succeeded. 0 Warning(s) 0 Error(s)
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.SyntaxTriviaUtilitiesTests|FullyQualifiedName~Reihitsu.Core.Test.TokenGapAnalysisTests|FullyQualifiedName~Reihitsu.Core.Test.FluentChainTests|FullyQualifiedName~Reihitsu.Core.Test.LineEndingUtilitiesTests|FullyQualifiedName~Reihitsu.Core.Test.RegionDirectiveBlankLineUtilitiesTests|FullyQualifiedName~Reihitsu.Core.Test.SyntaxNodeUtilitiesTests"
# Passed!  - Failed: 0, Passed: 340, Skipped: 0, Total: 340
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project architecture
# Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331
```

(The `RegionDirectiveBlankLineUtilitiesTests` term of the filter matches no class. The region test class is `RegionDirectiveUtilitiesTests`, and it has no test of the removed member.)

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._ (The skeptic's candidates are already recorded in 00-lead.)

No memory notes were used; nothing in this handover comes from memory.

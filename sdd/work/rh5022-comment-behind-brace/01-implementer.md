Role: implementer
Commit: 6644f26fca8041423e3bac152386a5cebbd21fe0
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Base/RegionDirectiveBlankLineAnalyzerBase.cs` | Conflict. Main: layout only (two calls wrapped). Branch: more than layout (`openBraceLineEndIndices` from `GetOpeningBraceLineEndIndices`). Result: the branch's code in main's layout | SHARED-BLANK-010 |
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | Conflict. Main: layout only (two signatures, one `return`). Branch: more than layout (new parameter, new condition, `IsLastTokenOfLine` removed). Result: the branch's code in main's layout; the new parameter has its own line | SHARED-BLANK-010, SHARED-BLANK-011 |
| `src/Reihitsu.Formatter/Data/PrecedingTokenFacts.cs` | Conflict. Main: layout only (constructor signature wrapped). Branch: more than layout (`HasTrailingComment` removed). Result: wrapped signature without that parameter | SHARED-BLANK-010 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | Two conflicts. Main: layout only (six wrapped places). Branch: more than layout (`openBraceLineBelowStartIndex` replaces `tokenBeforeIsOpenBraceWithoutComment`). Result: the branch's code in main's layout | SHARED-BLANK-010 |

In all four files the two sides differed in more than layout only through the branch; main's side was layout alone.

The 11 auto-merged files under `src/`, `tests/`, and `sdd/specs/requirement-ids.txt` that both sides changed lost nothing: for each, the added and removed lines of merged-against-branch equal those of main-against-base, and merged-against-main equal those of branch-against-base. `sdd/specs/formatter/blank-lines.md` was resolved and staged by the spec author; not edited here.

## Policy owners
_N/A: no policy changed by the merge._ `rg "tokenBeforeIsOpenBraceWithoutComment|openBraceEndLineIndices|HasTrailingComment" src` finds nothing, so no name the branch removed came back.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 12 files changed, 268 insertions(+), 128 deletions(-). No new type from the merge.

## Deleted special cases
_N/A._

## Tests run
All in Debug; the build ended with 0 warnings and 0 errors.

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer`, filter RH5022, RH5031, RH5032, RH5301, RH5404, RH7303, RH7310, RH8302 | 811 passed, 0 failed |
| `scripts/test.sh --project formatter`, filter BlankLine, RegionDirectlyAfterOpeningBrace, CommentBehindOpeningBrace | 1077 passed, 0 failed |
| `scripts/test.sh --project architecture` | 367 passed, 0 failed |
| `scripts/test.sh --project cost`, filter RH5022 | 3 passed, 0 failed |

## Open for the cleaner
Main removed the `--max-line-length` option from the formatting rule in `AGENTS.md`, so the default of 150 now applies. `scripts/format.sh --check` over the 29 C# files that differ from main reports four files, none of them a conflicted one, left as they are:

- `src/Reihitsu.Core/TokenGapAnalysis.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzerTests.cs`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Role: implementer
Commit: 894ddc2
Verdict: tests pass

Before the change, the Analyzer test project did not compile (CS0246, the two RH6028 types), as 04-test-implementer.md says.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer.cs` | new; reads the colon of `TypeParameterConstraintClauseSyntax`, skips a missing one | RH6028-001, RH6028-002, RH6028-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Spacing/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider.cs` | new; calls the shared gap edit | RH6028-004, RH6028-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/CommentSafeSpanReplacementCodeFixProviderBase.cs` | new protected `TryGetAdjacentGapSpacing`, next to `TryGetAdjacentGapRemoval` | RH6028-004, RH6021-004, SHARED-SPACING-002, SHARED-GAP-001 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Spacing/RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider.cs` | its private gap edit is replaced by the shared one (decision 2). For a wrong gap on one side only, the replaced span now also holds the colon, which is written back unchanged | RH6021-004 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs` | the RH6028 texts of answer 3A | change doc, *The texts of the rule and its page* |
| `.editorconfig`, `Reihitsu.sln` | RH6028 severity and rule page | none |

## Policy owners
- Is a side spaced: `rg -n DetermineLineBreakTolerantSpacing src` — owner `AdjacentTokenSpacingUtilities`, unchanged; read by the analyzers of RH6021 and RH6028 and by `TryGetAdjacentGapSpacing`.
- The edit that puts one space on both sides: `rg -n 'GetWhitespaceRunInFront|GetWhitespaceRunBehind' src` — owner `CommentSafeSpanReplacementCodeFixProviderBase.TryGetAdjacentGapSpacing`. RH6005 and RH6026 also read the runs, each for its one side. `OperatorSpacingCodeFixProviderBase` corrects operators under a different gap decision (SHARED-OPSPACE) and is unchanged.

## Production diff size
 8 files changed, 168 insertions(+), 34 deletions(-) (includes the README row of the spec author). New types: the analyzer and the code-fix provider of RH6028.

## Deleted special cases
_N/A._

## Tests run
All in Debug:
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6028|FullyQualifiedName~RH6021|FullyQualifiedName~SpacingNextToCommentsTests|FullyQualifiedName~SpacingRulesTogetherTests|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~ResourcesTests"` — 297 passed, 0 failed
- `scripts/test.sh --project selfhosting --filter "Name~EditorConfigReportsLayoutOrSpacingRuleAsWarning"` — 9 passed, 0 failed
- `scripts/test.sh --project architecture` — 375 passed, 0 failed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

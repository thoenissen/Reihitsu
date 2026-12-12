Role: implementer
Commit: 3ba4186
Verdict: tests pass

Repair round 1. I worked from `00-lead.md` (decisions 15 and 16), `13-auditor.md` (findings #1 and #2), `14-spec-author.md`, `15-test-implementer.md`, `06-implementer.md`, and the spec diff of 89bfc8c. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New private `HasConditionalDirectiveInsideDeclaration(closeBrace)`: a conditional directive in the trivia of the declaration's tokens from the end of its first token up to the closing brace's start (the brace's leading trivia included, its trailing trivia excluded). `KeepsSemicolonBehindClosingBrace` keeps the semicolon when it holds, or when the gap is read by another build as before. Every caller of the keep decision (the removal transform, `KeepsBracesForAnotherBuild` → `CanConvertSafely`, so FMT-STRUCT-018 and the RH5412 family's fixes) gets it through that one method. Summaries of `KeepsSemicolonBehindClosingBrace`, `HasConditionalBoundaryInFrontOfSemicolon`, and `KeepsBracesForAnotherBuild` updated (FC-031). | FMT-STRUCT-031 *Another build* (decision 15), FMT-STRUCT-018, SHARED-EMPTY-004 |
| same file, `KeepsBracesForAnotherBuild` | Dropped the dead `ContainsDisabledText(closeBrace.TrailingTrivia)` branch. | decision 16 (finding #2) |
| `src/Reihitsu.Core/ConditionalGroupUnitUtilities.cs` | Summary names the new consumer; no code change. | — |

The removal transform, `ContinuationLineContributor`, and `HasConditionalBoundaryInFrontOfSemicolon`'s code are unchanged. A `};` kept on the brace's line is not a line start, so FMT-INDENT-040 placement needs nothing new (the test `SemicolonKeptByADirectiveInsideTheDeclarationWrittenDeeperMovesToTheBracesColumn` passes as is).

## Policy owners
- `rg -n "IsConditionalDirective" src --include=*.cs`: the span reader `ConditionalGroupUnitUtilities.GetConditionalDirectives` (Core, internal) — reused, not copied; `SyntaxTriviaUtilities.IsConditionalDirective` is the kind owner. Other hits (`OrderingDeclarationUtilities.DeclarationHoldsConditionalDirective`, `UsingDirectiveOrderingSafety`, RH2001/RH7004 fixes) decide other policies (ordering, using placement, property fixes) over other spans.
- `rg -n "KeepsSemicolonBehindClosingBrace|HasConditionalBoundaryInFrontOfSemicolon" src --include=*.cs`: the keep decision has one owner (`KeepsSemicolonBehindClosingBrace`); callers are `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon` and `KeepsBracesForAnotherBuild`. The fix-withholding reading (`HasConditionalBoundaryInFrontOfSemicolon`, used only by `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`) stays gap-only, as 14-spec-author.md states; the declaration condition reaches those fixes through `CanConvertSafely`.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 7 files changed, 283 insertions(+), 48 deletions(-).
- This round: 2 files changed, +56/−22 (one private method, one removed branch, summaries). No new type, no new public member.

## Deleted special cases
_N/A._ Nothing is declared unsupported.

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonDirectiveInsideTests|FullyQualifiedName~EmptyTypeDeclarationAnotherBuildTests|FullyQualifiedName~KeptDeclarationSemicolonColumnTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"`: Passed 58, Failed 0 (was 26 failing).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnotherBuildTests|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests"`: Passed 254, Failed 0 (was 7 failing).
- Full projects (Debug): formatter Passed 9297; analyzer Passed 15750; core Passed 1013; architecture Passed 295; all Failed 0. After a final summary-only edit: build 0 warnings, core 1013, architecture 295, analyzer `RH5412|RH5110|RH5404` 654, all passing.
- `scripts/format.sh` on both changed files: 0 of 2 formatted.
- The auditor's fixtures `a1`, `a2`, `c1`, `c2`, `c3` (copies in `/tmp/impl16`): `scripts/format.sh` keeps the semicolon in each. The other differences in `c1`/`c2` (member and initializer indentation, final line break) are layout on `main`, outside this run, as 14-spec-author.md notes.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ new.

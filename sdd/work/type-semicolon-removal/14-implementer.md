Role: implementer
Commit: 799a1ec
Verdict: tests pass

Repair round 1. This round covers the production side of audit findings #1 and #2 (`11-auditor.md`; `00-lead.md` decisions 12 and 13) and the FMT-PIPE-021 round-trip failure that `13-test-implementer.md` observed. The prompt named the worklist and held no intended fix or hoped-for verdict. I derived each change from FMT-STRUCT-031 as of 0e20de9 (*A line that ends at a line break*, *The end of the file*), FMT-CLEAN-005/-007, and RH5110-005/RH5404-004. The auditor's suggestions were treated as suggestions only.

Before the change (Debug, head 6e5ba02), the handed-over tests failed as `13-test-implementer.md` says:
- formatter: 9 failed, 75 passed;
- core: 6 failed, 24 passed;
- analyzer RH5110: 8 failed, 68 passed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New public `IsSemicolonBehindClosingBrace(SyntaxToken)`, moved from the transform's private copy. It is true for the `SemicolonToken` of a `BaseTypeDeclarationSyntax` or `NamespaceDeclarationSyntax` that is present and has a present `}`. `HasMeaningfulTriviaInFrontOfSemicolon` now uses it instead of `SemicolonToken.IsKind` only, so a declaration without a body no longer counts as having trivia in the gap. Class and method summaries updated. | RH5110-005, RH5404-004, SHARED-EMPTY-005, FMT-STRUCT-031 (decision 13) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | Private `IsSemicolonBehindClosingBrace` and `IsPresentCloseBrace` deleted; both call sites now use the Core owner. In `BuildRemainingTrivia`, the end-of-file directive branch and `RemoveEndingLineBreak` are deleted, so the transform no longer decides the file's final line break. A `//` comment nearest in front of the `;` now keeps its own line break, and from then on it is handled like a directive or `///` comment, which already end at a line break. When only whitespace and a line break stood behind the `;`, that whitespace and line break go. This removes the whitespace that was joining the comment's line. Summary rewritten. | FMT-STRUCT-031 (*A line that ends at a line break*, *The end of the file*), FMT-CLEAN-005/-007 via cleanup, FMT-PIPE-021 (decision 12) |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | Comment only: the trivia is "between its closing brace and its own semicolon", and a declaration without a body keeps its semicolon (FC-031) | RH5110-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | Comment only, same wording (FC-031) | RH5404-004 |

## Policy owners
- The declaration's own `;` behind its closing brace:
  - `rg -n "IsSemicolonBehindClosingBrace|IsPresentCloseBrace" src` finds only `EmptyTypeDeclarationSemicolonAnalysisUtilities`.
  - It is used by the transform (2 calls) and by `HasMeaningfulTriviaInFrontOfSemicolon`.
  - `rg -n "SemicolonToken ==|CloseBraceToken.IsMissing" src` finds no other owner of this decision. `RH5404ElementMustNotBeOnSingleLineAnalyzer` and `ShouldReport` check braces for other decisions.
  - Result: one owner.
- A gap between the brace and the `;` holds trivia: `HasMeaningfulTriviaInFrontOfSemicolon`, unchanged in its callers (`HasMeaningfulBodyTrivia`, RH5110, RH5404). One owner.
- The file's final line break:
  - `rg -n "EndOfFileToken" src/Reihitsu.Formatter/Pipeline/StructuralTransforms` finds nothing now.
  - `rg -ln "RemoveTrailingEndOfLineTrivia" src` finds `CleanupPhase` and two unrelated line-break helpers.
  - Result: `CleanupPhase` is the only owner.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 296 insertions(+), 16 deletions(-). The merge base is older than the merged `origin/main`. `git diff --shortstat origin/main -- src` gives 6 files, 276 insertions(+), 17 deletions(-).
- This round's delta: 4 files changed, 67 insertions(+), 88 deletions(-) (net −21).
- No new type. One new public Core member, `IsSemicolonBehindClosingBrace`, which is the transform's former private method made public in Core under decision 13.

## Deleted special cases
_N/A._ The run declares no shape unsupported. Decision 12 removed the transform's end-of-file directive branch and `RemoveEndingLineBreak`.

## Tests run
Focused tests (Debug):
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests"`: Passed, 84 of 84.
- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests"`: Passed, 30 of 30.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5404"`: Passed, 145 of 145.

Full projects (Debug):
- `--project formatter`: Passed, 7905 of 7905.
- `--project analyzer`: Passed, 13165 of 13165.
- `--project core`: Passed, 955 of 955.
- `--project architecture`: Passed, 282 of 282.

Other checks:
- `scripts/build.sh --configuration Debug`: 0 errors, 0 warnings.
- `scripts/format.sh` on the four changed files: Formatted 0 of 4.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

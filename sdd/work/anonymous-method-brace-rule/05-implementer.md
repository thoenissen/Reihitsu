Role: implementer
Commit: 561fefc
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer.cs` | new analyzer; a missing opening or closing brace is not reported, as in RH5417 | RH5207-001, -002, -003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider.cs` | new fix: formats the anonymous method in place; Fix All in document order | RH5207-004 |
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | new public method `GetBlockAnchorToken(AnonymousFunctionExpressionSyntax)` (decision 5) | FMT-INDENT-028, FMT-INDENT-031 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/LambdaAlignmentContributor.cs` | three private anchor methods removed, reads the shared one | no output change |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.cs` | two private anchor methods removed, reads the shared one; one handler for both lambda kinds | no output change |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider.cs` | Fix All through `DocumentOrderFixAllProvider` instead of `BatchFixer` (decision 6) | SHARED-FIX-002 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs` | title and message of answer 2, code-fix title of decision 3 | - |
| `Reihitsu.sln`, `.editorconfig` | rule page listed; severity `warning` next to RH5206 | - |

The rule page and the package README row were already there.

## Policy owners
- Anchor of an anonymous function: `rg "GetAnchorToken|AsyncKeyword|AnonymousMethodExpressionSyntax" src` finds one owner, `SyntaxTokenPositionUtilities.GetBlockAnchorToken`, read by `LambdaAlignmentContributor`, RH5205, and RH5207. The other hits decide something else (async void, modifier order).
- Whether a token starts its line, and in which column: existing owners reused, `SyntaxTokenPositionUtilities.IsFirstOnLine` and `IsBehindMultiLineCommentTail`, and `CommentPositionUtilities.GetLineStartColumn`.
- Fix All in document order: existing `DocumentOrderFixAllProvider`.

## Production diff size
10 files changed, 246 insertions(+), 146 deletions(-). New types: the RH5207 analyzer and its code-fix provider.

## Deleted special cases
_N/A._

## Tests run
All in Debug; the solution builds without warnings.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5207|FullyQualifiedName~RH5205|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~ResourcesTests"`: 163 passed
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Lambda|FullyQualifiedName~AnonymousMethod"`: 461 passed
- `scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxTokenPositionUtilitiesTests"`: 8 passed; none of them calls `GetBlockAnchorToken`, which the analyzer and formatter tests above cover
- `scripts/test.sh --project architecture`: 368 passed

The tests were not run before the change: without the two RH5207 types the Analyzer test project does not compile. That they fail against a stub is the test implementer's result, not repeated here.

## Disputed tests or scope
No test disputed. Scope: `GetBlockAnchorToken` is a new public member of `Reihitsu.Core`, as decision 5 asks.

## Architecture findings
_None._ The finding of `02-skeptic.md` is resolved by decision 5.

## Follow-up candidates
_None._

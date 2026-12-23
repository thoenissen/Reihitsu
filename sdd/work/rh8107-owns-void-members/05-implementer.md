Role: implementer
Commit: 28fee54414060684c872bf108a89db98e55b4834
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8106ElementReturnValueDocumentationMustHaveTextAnalyzer.cs` | `OnDeclaration` returns early for a declaration whose return type is the `void` keyword, through `DocumentationAnalysisUtilities.IsVoidReturnType`; a comment states why. The method's summary already says "a declaration with a return value" and holds now | RH8106-003, RH8106-001 |

## Policy owners
`rg -n "IsVoidReturnType|TryGetNonVoidReturnType|SyntaxKind.VoidKeyword" src`:

- `DocumentationAnalysisUtilities.IsVoidReturnType` — the owner for the documentation rules; RH8107 already used it, RH8106 now calls the same method.
- `DocumentationAnalysisUtilities.TryGetNonVoidReturnType` — the complement in the same class, which also hands out the type; existing, unchanged.
- `ExpressionBodiedTransformUtilities` in `Reihitsu.Formatter` — a keyword check of the formatter's own for expression bodies; existing, unchanged.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 3 insertions(+), 1 deletion(-). No new type or member.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8106ElementReturn|FullyQualifiedName~RH8107VoidReturn"`: 39 passed, 1 failed (`VerifySpecificationExampleVoidMembersAreNotReported`), as handed over.
- After it, the same filter plus `|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting` (the run changes a rule page): 56 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

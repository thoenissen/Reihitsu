Role: implementer
Commit: d2e071dcd0ca5041f0f74622a9dfe3668e25c2dd
Verdict: tests pass

Decision 18 of `00-lead.md`. No output changes. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that decision.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs` | `HasTag(DocumentationCommentTriviaSyntax, XElement, string)` removed | none (decision 18) |
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `HasRequiredDocumentation`: the branch without a semantic model and its `<remarks>` removed | none (decision 18) |
| same file | `IsUnjudgedUnion`: both checks for a null semantic model removed | none (decision 18) |

The null checks went because no production caller can pass null: the callers are RH8108, RH8203, `SplitElementDocumentationAnalyzerBase`, and, through `IsDocumentationDiscarded`, RH8030, and each passes the `SemanticModel` of its `SyntaxNodeAnalysisContext`, which Roslyn always sets.

Nothing else was used only by the removed code: `GetDocumentationComment` still serves RH8030, RH8201, and RH8203, and `GetDirectTags(comment, …)` serves `GetFirstDirectTag` and `GetDirectTags(declaration, …)`.

## Policy owners

Unchanged against 06. `rg -n 'HasTag\(' src`: one definition is left, `XmlDocumentationExpander.HasTag(XElement, string)`. `grep -rn 'semanticModel?\|SemanticModel?' src/Reihitsu.Analyzer --include=*.cs`: no hit.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 39 files changed, 1113 insertions(+), 585 deletions(-). This round: 2 files changed, 2 insertions(+), 26 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the final code: one `scripts/build.sh --configuration Debug` (0 warnings), then the three runs at the same time with `--no-build`.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared."`: 2655 passed.
- `scripts/test.sh --project core --filter "FullyQualifiedName~Document"`: 135 passed.
- `scripts/test.sh --project architecture`: 368 passed.

The cost tests of 06 were not run again: the change only removes code.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._

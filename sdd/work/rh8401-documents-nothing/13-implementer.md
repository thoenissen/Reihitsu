Role: implementer
Commit: 42cad6613e3e5d2105e09ae6686fb3a8433769af
Verdict: tests pass

Repair round 1, decision 8 of `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider.cs` | `CouldChangeDocumentation` also withholds the fix in a document that holds a conditional directive, under the three conditions of RH8401-009. The check for an earlier documentation comment moved unchanged into `HasEarlierDocumentationComment`, so RH8401-008 and RH8401-009 share it. The document is searched for a conditional directive once per registration call | RH8401-006, RH8401-008, RH8401-009 |

No condition is evaluated and no disabled text is read. The analyzer is unchanged.

## Policy owners
- Which directives are conditional: `rg "IsConditionalDirective" src`; owner `SyntaxTriviaUtilities.IsConditionalDirective` (`Reihitsu.Core`), reused.
- Whether a document holds one: `rg "GetFirstDirective" src`; one line of Roslyn API in the provider. `RH8201InheritdocShouldBeUsedCodeFixProvider` has a similar search, but over the files of several types and for `#if` only.
- XML in a comment and which comment documents a declaration: `DocumentationAnalysisUtilities.HoldsXml` and `DocumentingCommentUtilities`, unchanged.

## Production diff size
Run: 3 files changed, 84 insertions(+), 12 deletions(-). This round: 1 file changed, 31 insertions(+), 7 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8401"`: 10 failed, 61 passed, as handed over.
- After it, the same command: 71 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

Not run: the cost test of RH8401, which covers only the analyzer, and the self-hosting tests, because this round changes no rule page or package README.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

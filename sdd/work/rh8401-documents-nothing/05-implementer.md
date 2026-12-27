Role: implementer
Commit: f651a5daa4b5419db9ffce4897a063eea1735351
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.cs` | A `///` comment is skipped only when it holds XML and documents a declaration. Where the documentation starts is looked up once per token, so the analysis stays linear | RH8401-001, RH8401-002, RH8401-006, RH8401-007 |
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | New internal helper `HoldsXml`, moved out of the analyzer because the code fix needs the same check | RH8401-001, RH8401-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider.cs` | New guard `CouldChangeDocumentation` withholds the fix | RH8401-006, RH8401-008 |

The guard reads only leading trivia, although `03-spec-author.md` says trailing trivia must be read for mode `None`: the provider already decides on the text parsed with documentation comments, where a documentation comment behind code is leading trivia of the next token.

## Policy owners
- Which comment documents a declaration: `rg "GetDocumentingCommentsStart|IsDocumentingComment" src`; owner `DocumentingCommentUtilities` (`Reihitsu.Core`), reused by both files.
- Whether a comment holds XML: `rg "IsKind\(SyntaxKind.XmlText\)" src`; before the change only the RH8401 analyzer, now `DocumentationAnalysisUtilities.HoldsXml`.
- Parsing in mode `None`: `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation`, unchanged.

## Production diff size
 3 files changed, 60 insertions(+), 12 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8401"`: 21 failed, 35 passed, as handed over (the cost test is the 57th).
- After it, the same command: 56 passed, 0 failed.
- `scripts/test.sh --configuration Debug --no-build --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8401"`, run alone: 1 passed, 0 failed.

Not run: `--project selfhosting`, which the default run leaves out. It applies the wider rule to this repository's own source for the first time, in CI.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

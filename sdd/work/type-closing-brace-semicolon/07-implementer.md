Role: implementer
Commit: bf34ef5
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | `KeepsSemicolonBehindClosingBrace` also keeps the semicolon of an extension block with a conditional directive in the leading trivia of its first token (new private `IsExtensionBlockBelowConditionalDirective`); summaries updated | FMT-STRUCT-031, RH3108-003, RH5404-004, RH5110-003 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3108…Analyzer.cs` | New analyzer over the nine declaration kinds; the boundary is the formatter's own check | RH3108-001 to RH3108-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3108…CodeFixProvider.cs` | New code fix with the batch Fix All; removes one text span, offered only when nothing but whitespace lies between brace and semicolon | RH3108-005 to RH3108-007 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs` | Title, message, and code-fix title, exactly as in the change doc | RH3108 |
| `src/Reihitsu.Analyzer.Package/README.MD`, `Reihitsu.sln`, `.editorconfig` | Row (code fix and formatter column set), rule page entry, severity warning | RH3108 |

## Policy owners
- Which semicolon stands behind a declaration's closing brace, and which one stays for another build: `rg -n 'KeepsSemicolonBehindClosingBrace\(' src -g '*.cs'` finds one definition, in `EmptyTypeDeclarationSemicolonAnalysisUtilities`. Its callers are `DeclarationClosingBraceSemicolonRemovalTransform`, the new analyzer, and `KeepsBracesForSemicolon` in the same class.
- Whitespace-only text in the gap: `FormattingTextAnalysisUtilities.IsWhitespaceOnly`, reused by the code fix.
- The code fix does not use `SplitTriviaAroundRemovedSemicolon`: where something stands behind a semicolon that starts its line, RH3108-006 removes other text than FMT-STRUCT-031. It formats nothing, because the requirements leave all layout as written.

## Production diff size
 7 files changed, 244 insertions(+), 3 deletions(-). New types: the analyzer and the code-fix provider, both named in `Code owners` and in the index.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change: the formatter filter below failed 8 of 145 (`~DeclarationClosingBraceSemicolon`), and the analyzer test project failed to compile with CS0246 only, both as the test handover says.

| Command | Result |
|---|---|
| `--project analyzer`, `~RH3108`, `~RH3102`, `~RH5404`, `~RH5110`, `~RH5412`, `~SelfHosting`, `~AnalyzerPackageMetadata`, `~ResourcesTests` | 1449 passed, 1 failed: the README's formatter column, since corrected |
| `--project analyzer`, `~Reihitsu.Analyzer.Test.SelfHosting`, after the correction | 16 passed |
| `--project analyzer`, `~RH3108`, `~RH5404ElementMustNotBeOnSingleLineAnotherBuild`, on the final code | 151 passed |
| `--project formatter`, `~Semicolon`, `~ExtensionBlock` | 966 passed |
| `--project core`, `~EmptyTypeDeclarationSemicolon` | 30 passed |
| `--project cost`, `~RH3108` | 3 passed |
| `--project architecture` | 375 passed |

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

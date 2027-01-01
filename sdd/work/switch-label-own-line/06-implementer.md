Role: implementer
Commit: 528929582fd728b29dea73c50b0657895b4058b3
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.cs` (new) | Reports each label on the line of the token in front of it. It walks the labels of a `switch` statement in order | RH5122-001, -002, -006 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer.cs` (new) | Reports the first statement of a section that is not empty, on the line of the last label's colon | RH5123-001 to -003, -007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5122…CodeFixProvider.cs` (new) | Rewrites the gap in front of the label; withheld for a comment, a stray `;`, and code reported for standing on one line; Fix All in document order | RH5122-003 to -005, -007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5123…CodeFixProvider.cs` (new) | Rewrites the gap behind the last label; withheld for a comment, a stray `;`, and a first label behind other code; Fix All in document order | RH5123-004 to -006, SHARED-STMT-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | New `GetMovedLabelIndentation`, the one column of a moved label | RH5122-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5011…CodeFixProvider.cs` | A label behind the `break` takes that column; the choice of the indentation is a method of its own | RH5011-010 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | A label behind the wrapped body takes that column; Fix All runs in document order instead of through the batch fixer (decision 6) | SHARED-BRACE-002, SHARED-FIX-002 |
| `RH5405…`, `RH5406…`, `RH5407…CodeFixProvider.cs` | Pass their analyzer to the base, which the document-order Fix All needs | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ReportedSingleLineCodeUtilities.cs` | Summaries name RH5122 as the third consumer (decision 4) | RH5122-007 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `src/Reihitsu.Analyzer.Package/README.MD`, `.editorconfig`, `Reihitsu.sln` | Entries of the two rules; the texts are those of item 9 of the change doc | — |

## Policy owners

- Column of a moved label: `rg -n "GetMovedLabelIndentation" src` — one owner, `BlankLineCodeFixUtilities`; used by the fixes of RH5122, RH5011, and `StatementBracesCodeFixProviderBase`.
- Column of a moved statement: `GetMovedStatementIndentation` in the same class, unchanged; the RH5123 fix uses it.
- "A label stands behind other code": `rg -n "StandsBehindOtherCode" src` — one owner, the RH5122 analyzer; the RH5123 fix reads it.
- Code reported for standing on one line: `ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine`, reused.
- Interpolation before C# 11: `StringInterpolationUtilities.IsInsideSingleLineInterpolation`, reused.
- Line of a token: `SyntaxTokenPositionUtilities.GetLine`, reused. `rg -n "SharesLineWithTokenInFront" src` finds a comparison of the same kind in `TargetAttributePlacementAnalyzerBase`, for attribute lists; it looks the token in front up by itself and was not used.
- "A label starts its line" for the column is read from the text (`BlankLineCodeFixUtilities.StartsLine`, through `FormattingTextAnalysisUtilities.IsWhitespaceOnly`), not through `SyntaxTokenPositionUtilities.StartsLine`, which looks up the token in front of each label.

## Production diff size

`15 files changed, 569 insertions(+), 31 deletions(-)`. New types: the two analyzers and the two code-fix providers, all named in the spec headers and the spec index.

## Deleted special cases

_N/A._

## Tests run

The analyzer test project did not compile before the change, as the test handover says, so the failures listed there were not seen again. All runs in Debug, on the committed code:

- `scripts/test.sh --project analyzer` with the filter of the test handover: 568 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCostTests"`: 14 passed, 0 failed, with the real analyzers. On a first version of RH5122 that looked up the token in front of each label, `LabelsOfOneSectionAreAnalyzedInLinearTime` and `LabelsOfManySectionsAreAnalyzedInLinearTime` failed (ratios 52 and 59, limit 20); hence the walk.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting|FullyQualifiedName~AnalyzerResources|FullyQualifiedName~ResourceTextLiteral"`: 20 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~FixAllProviderCreation|FullyQualifiedName~RH5120|FullyQualifiedName~RH5121|FullyQualifiedName~RH5103|FullyQualifiedName~BracedSwitchSection"`: 417 passed, 0 failed.

`scripts/format.sh` ran over the changed C# files under `src`; a second run changed nothing. No Release build was run.

## Disputed tests or scope

_None._

## Architecture findings

_None._ The finding behind decision 5 is resolved: one helper decides the column of a moved label.

## Follow-up candidates

- None new. `squad/deferred/rh5011-label-behind-break-on-one-line.md` is now specified and implemented; the file is still there, for the lead to delete.

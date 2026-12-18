Role: implementer
Commit: 73736058 (tests); the production change is in the commit that adds this handover
Verdict: tests pass

My prompt named the issue, the slug, the lane, the handovers, and the test commit. It carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | New public overload `FindUnsupportedSyntax(SyntaxNode targetNode, SyntaxNode contextNode)`: for a field the split splits it prechecks the reduced copy and maps the location back to the caller's tree; for any other target it prechecks the context as before; it returns null where the entry point rejects the call (different trees, context does not contain the target). | FMT-UNSUP-007, SHARED-FIX-010 |
| same | New private `CreatePhaseInput`: builds the copy of the context that the phases receive. For a split field it keeps, of the declaring type's members, only the target and its direct neighbours that share a line in the document. Each left-out member is removed whole, with its trivia. The type's own tokens stay. For other targets it builds the whole context, as before. `FormatContext` now builds its copy through this helper, so the entry point and the query share one input. The facts (columns, indent level, disabled text that follows) are still read from the context as it stands in the document. | FMT-PIPE-039, FMT-PIPE-023, FMT-PIPE-024, FMT-UNSUP-002 |
| same | `IsSplitFieldInContext`: the one condition for the reduced input. | FMT-PIPE-039 |
| same | `MayShareLineWithPrecedingMember` / `MayShareLineWithFollowingMember` moved out of `FormatSplitFieldInContext` into their own methods. Both the write-back and the choice of members to leave out read them, so "shares a line" has one owner. | FMT-PIPE-029, FMT-PIPE-039 |
| same | `MapToCallerTree` takes the full spans of the left-out members, and the new `MapPastLeftOutSpans` moves the start and end of a location past the left-out text in front of them. | FMT-UNSUP-001 |
| same | Updated XML docs on `FormatNodeInDocumentWithContextAsync`, `FindUnsupportedSyntax(SyntaxNode)`, `SplitsFieldDeclaration` (cref disambiguated), `FormatContext`, and `FormatSplitFieldInContext`. | FC-031 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | Class summary cref disambiguated; now names both query overloads. | FMT-UNSUP-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7101DoNotCombineFieldsCodeFixProvider.cs` | Registration asks `FindUnsupportedSyntax(fieldDeclaration, fieldDeclaration.Parent)` instead of `FindUnsupportedSyntax(fieldDeclaration.Parent)`; summary updated. | RH7101-008, SHARED-FIX-010 |

## Policy owners
- "Does another member share the target's line": `rg -n "AreSeparatedByEndOfLine\(SyntaxTokenNavigationUtilities.GetPreviousToken|MayShareLine" src` found only the two new `MayShareLine*` methods in `ReihitsuFormatter`. `FormatSplitFieldInContext` and `CreatePhaseInput` both call them. Before this change the condition was inline in `FormatSplitFieldInContext`, and that copy is gone.
- Precheck predicate: both query overloads and the phase call `PrecheckPhase.FindUnsupportedSyntax`. No copy.
- Location mapping into the caller's tree: `rg -n "Location.Create\(" src/Reihitsu.Formatter` found `ReihitsuFormatter.MapToCallerTree`, which I extended, and the precheck's own construction in the input tree. No second mapper.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 215 insertions(+), 30 deletions(-). Most of the insertions are XML documentation.
- New public member: the `FindUnsupportedSyntax(SyntaxNode, SyntaxNode)` overload, which FMT-UNSUP-007 and the tests require.
- New private methods: `IsSplitFieldInContext`, `CreatePhaseInput`, `MayShareLineWithPrecedingMember`, `MayShareLineWithFollowingMember`, `MapPastLeftOutSpans`.
- No new type.

## Deleted special cases
_N/A._ The run declares no shape.

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests|FullyQualifiedName~UnsupportedSyntaxEntryPointTests"`: Passed 81 of 81.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7101"`: Passed 288 of 288.
- `scripts/test.sh --configuration Debug --project formatter`: Passed 10298 of 10298.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 16771 of 16771.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302 of 302.
- `scripts/test.sh --configuration Debug --project cli`: Passed 509, Skipped 1, of 510.
- `scripts/format.sh` on the three changed source files: 0 of 3 formatted.

The full formatter, analyzer, and architecture runs used the build from before my last edit, which only changed XML documentation (the rewrap of one remark line, and one sentence and cref in the `FindUnsupportedSyntax(SyntaxNode)` summary). After that edit I rebuilt and re-ran the two focused runs and the CLI run, and all passed.

## Disputed tests or scope
- **Warnings for the cleaner (CS0419).** The new overload makes about 50 existing `<see cref="ReihitsuFormatter.FindUnsupportedSyntax"/>` references in `tests/Reihitsu.Formatter.Test` ambiguous, so they raise CS0419 "Ambiguous reference in cref attribute". They are warnings, not errors, and the build succeeds. I fixed the source crefs (`ReihitsuFormatter.cs`, `PrecheckPhase.cs`). I left the test files alone because they belong to the test implementer and the cleaner. The fix is mechanical: `FindUnsupportedSyntax(SyntaxNode)`.
- **Syntax-error inputs.** The new query does not check the tree for syntax errors. `FormatNodeInDocumentWithContextAsync` returns such a document unchanged and reports nothing, so on a tree with a syntax error and a refused shape, the query and the entry point give different answers. The single-node query has the same gap today, and FMT-UNSUP-002 already says those requirements apply first. The code-fix base handles syntax errors before registration (SHARED-FIX-011), so no fix reaches this. I did not add the check, because it would put a per-registration whole-tree diagnostic walk into the query. The lead may want the spec author to say whether FMT-UNSUP-007's "the UnsupportedSyntax that FormatNodeInDocumentWithContextAsync reports" includes this input.

## Architecture findings
_None._

## Follow-up candidates
_None._

Memory: I used none and wrote none.

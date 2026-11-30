Role: implementer
Commit: 7b580b3
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The work follows the test implementer's tests (`06-test-implementer.md`), the change doc `sdd/changes/2026-11/assigned-initializer-brace-joins.md`, and decisions 3, 5, 6, 7, 8, and 11 of `00-lead.md`.

## thoenissen/Reihitsu#2023

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakAssignmentRewriter.cs` | `NormalizeCollectionInitializerAssignment` (removed only the `=`'s trailing end-of-line, for collection initializers only) deleted. `NormalizeCollectionExpressionAssignment` renamed to `NormalizeDelimitedValueAssignment` and widened to `Right is CollectionExpressionSyntax or InitializerExpressionSyntax`. It now owns both halves of the gap for every initializer kind: the `=`'s joined trailing trivia with the minimal separator, and the brace's leading end-of-lines and whitespace, blank lines included. Summary rewritten (FC-031). | FMT-BREAK-016, FMT-UNSUP-020 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | New private `IsAssignedInitializer`: `Parent is AssignmentExpressionSyntax`, any kind, or the existing root fact. `VisitInitializerExpression` uses it. An assigned initializer no longer edits its opening brace's leading trivia. The `ContainsUnjoinableTrivia` guard (FC-042, decision 3) and its comment are removed. The initializer keeps only the closing brace on its own line and the first content on a new line. Every other non-array, non-complex initializer still gets `EnsureBraceOnOwnLine`. `IsAssignedCollectionInitializer` stays kind-gated, because it captures the root fact (decision 11, choice 1a). Its summary now names that difference. `<remarks>` added to the visit. | FMT-BREAK-016, FMT-BREAK-021, FMT-PIPE-024 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ObjectInitializerContributor.cs` | Dead branch removed (decision 11, choice 2a): "a brace that starts its line takes the column of the assigned member". The assigned-initializer case is now the same as the brace-anchored case, so the two were merged into one `case`. This also fixes S1871, which the removal raised. Comment rewritten. | FMT-INDENT-023 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.cs` | The `skipValuePlacementCheck` exemption for a non-collection initializer is removed, together with its parameter on `CheckAssignment`, its `<param>` doc, and its comment block. Every simple assignment's value is now checked for its line. | RH5111-002 (RH5111-004 through the formatter-delegating fix, unchanged) |

### Policy owners

- `rg -n "CollectionInitializerExpression|ObjectInitializerExpression" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/BlankLines src/Reihitsu.Formatter/Pipeline/Indentation`: one hit, `IsAssignedCollectionInitializer`, which is the root-fact check. No other kind-gated owner of the brace's line remains.
- `rg -ln "Parent is AssignmentExpressionSyntax" src/Reihitsu.Formatter`:
  - `LineBreakInitializerRewriter`: the layout's in-tree check.
  - `ObjectInitializerContributor`: the anchor.
  - `OperatorSpacingRule`: spacing, not involved.
- The `=`–`{` gap now has one writer, `LineBreakAssignmentRewriter.NormalizeDelimitedValueAssignment`. The same method already owned the collection expression's `[`. `NormalizeAssignmentValuePlacement` still excludes both kinds, so it does not write that gap a second time.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 101 insertions(+), 128 deletions(-). The count covers both issues. No new type. The only new member is the private `IsAssignedInitializer`.

### Deleted special cases

_N/A._ No shape is declared unsupported. The FC-042 guard was removed by decision 3, not by a declaration.

### Disputed tests or scope

_None._

### Architecture findings

_None._ Decision 8 changed the structure in this run: the join of the `=`–`{` gap was split across two rewriters, and it now has one owner.

### Follow-up candidates

_None_ beyond the one in `00-lead.md`: no rule reports a misaligned assigned initializer whose brace is already on the `=` line.

## thoenissen/Reihitsu#2025

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | New private helper `LayOutDelimiters`: first content on a new line, then the closing delimiter on its own line. `LayOutDelimitedList` and `VisitParenthesizedPattern` both call it (decision 6). | FMT-BREAK-022 |
| same | The complex element initializer is now a plain `LayOutDelimitedList` call, which runs before the separator collapse that the other kinds share. Its `EnsureBraceOnOwnLine` step is dropped (decision 5). | FMT-BREAK-022, FMT-BREAK-038 |
| same | The property pattern clause is now laid out by `LayOutDelimitedList` on the clause. Its opening-brace step (`EnsureOpenBraceOnOwnLine`, skipped for a `case` label) runs after the helper, on the recursive pattern, when the clause spans several lines (decision 7). The helper only adds line breaks, so this check gives the same answer it gave before. | FMT-BREAK-022 |
| same | FC-031: the summary of `LayOutDelimitedList` now lists every user. The `<remarks>` of `VisitInitializerExpression` says that the enclosing collection initializer places the complex element's opening brace. | — |

### Policy owners

`rg -n "EnsureFirstContentOnNewLine\(" src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` finds these calls:
- **`LayOutDelimiters`:** every construct of FMT-BREAK-022.
- **The FMT-BREAK-021 paths:** the collection/object initializer, the object creation, the implicit object creation, the `with` expression, and the anonymous object creation. They are outside FMT-BREAK-022 and outside the issue (`02-skeptic.md`).

### Production diff size

See #2023: one shared diff in the same file.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._

### Architecture findings

_None._ Decision 8: the complex element's second owner of its brace line is removed.

### Follow-up candidates

_None._

## Whole run

### Tests run

All runs on 7b580b3 (Debug):
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~AssignedInitializerBraceJoinTests|FullyQualifiedName~PatternAndComplexElementLayoutTests|FullyQualifiedName~AttachedPartLineStartTests"`: `Passed! - Failed: 0, Passed: 45, Total: 45`.
- `scripts/test.sh --configuration Debug --project formatter`: `Passed! - Failed: 0, Passed: 7774, Total: 7774`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 12893, Total: 12893`. This run includes the 14 RH5111, RH5301, RH5303, and RH5304 tests that failed before.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281, Total: 281`.
- `scripts/test.sh --configuration Debug --project cli`: `Passed! - Failed: 0, Passed: 473, Skipped: 1, Total: 474`.
- `scripts/test.sh --configuration Debug --project core`: `Passed! - Failed: 0, Passed: 938, Total: 938`.

Other checks:
- `scripts/format.sh` on the four changed files: `Formatted 0 of 4 file(s).`
- `scripts/build.sh --configuration Debug`: 0 errors, 0 warnings, after the case merge above.

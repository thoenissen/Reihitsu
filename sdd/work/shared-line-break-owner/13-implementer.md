Role: implementer
Commit: see the commit that adds this file (subject "Switch the five remaining shared-line callers to document-order Fix All [skip ci]")
Verdict: test disputed

Repair round 1, worklist item A1 (`10-auditor.md` finding #1). The prompt named the tests and the filter only; it carried no intended fix or cause beyond the auditor's finding. The change follows the auditor's finding and the run's own pattern (decision 16).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | `GetFixAllProvider` returns `DocumentOrderFixAllProvider.Create(new RH5111…Analyzer())` instead of `BatchFixer` | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5113DeclarationSemicolonMustStayOnDeclarationLineCodeFixProvider.cs` | same | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedCodeFixProvider.cs` | same | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider.cs` | same | SHARED-FIX-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider.cs` | same | SHARED-FIX-002 |

`GetFixAllProvider` carries `<inheritdoc/>` only; no summary to update (FC-031).

## Policy owners
- Sequential Fix All: `rg -n "DocumentOrderFixAllProvider\.Create|BatchFixer" src` — one owner, `DocumentOrderFixAllProvider`, reused. After the change no caller of `FormatMemberOnLinesOfItsOwnAsync` or `SeparateMemberAsync` returns `BatchFixer`.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (before this commit): 32 files changed, 317 insertions(+), 126 deletions(-). Delta of this round: 5 files changed, 5 insertions(+), 5 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~ChainedAcrossLinesBefore"` → `Failed: 10, Passed: 0` (all 10 in the Fix All leg, `Verify`, line 75), as `12-test-implementer.md` says. The same 10/10 failure in the Fix All leg in three more runs with the change stashed.
- After the change, same filter: first run `Passed: 10`; three repeated runs `Failed: 1 / 3 / 3, Passed: 9 / 7 / 7`. Every failure is in the raw single-fix leg (`VerifyEachCodeFixWithEndOfLine`, line 168, `Assert.AreEqual(fixedSourceWithEndOfLine, currentSource)`); the Fix All leg (`Verify`) passed in every run for all 10.
- `scripts/test.sh --configuration Debug --project analyzer` → `Failed: 5, Passed: 14521, Total: 14526`. The 5 failures are tests of this filter, in the same raw leg; no other test fails.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111"` → `Passed: 264`.
- `scripts/format.sh` over the 5 files: formatted 0 of 5.

## Disputed tests or scope
The 10 tests of `12-test-implementer.md` are nondeterministic in the raw single-fix leg of `VerifyFixAllInOneIterationWithEndOfLine` → `VerifyEachCodeFixWithEndOfLine`, independent of the production change (that leg never calls `GetFixAllProvider`):

- `AnalyzerTestsBase<TAnalyzer, TCodeFix>.TryApplyCodeFixAsync` (`tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, line ~299–301) fixes `diagnostics.FirstOrDefault(...)` from `compilation.WithAnalyzers(...).GetAnalyzerDiagnosticsAsync`, which is not ordered by location; `DiagnosticAnalyzerBase` calls `EnableConcurrentExecution()`, so the order varies from run to run.
- In these inputs the single fixes are order-dependent: when the second member (Q) is fixed first, its line begins with the tail of P (`=> 1;`, `;`, `}`), so SHARED-FIX-007 *The line begins with a member* is false and R stays on Q's line; fixing P afterwards does not separate R. The observed raw-leg outputs are exactly that (`int _b; int _c;`, `public int Q { get; } = 2; public int R { get; } = 3;`, `int Q { get; } int R { get; }`), while the expected text is the document-order sequence.
- SHARED-FIX-002 names document order ("as applying the single fixes one after another in document order does"), so the expected values are right; the helper's order is what is wrong. Before this run the leg never ran for these inputs (the Fix All leg failed first), which is why the test implementer saw it pass.
- Suggested route (test implementer, test infrastructure, not mine to change): order the diagnostics by `Location.SourceSpan.Start` in `TryApplyCodeFixAsync` before picking the first. Other users of the helper with several diagnostics are order-independent today, so ordering should not change their results; run the analyzer project to confirm.

## Architecture findings
_None._

## Follow-up candidates
_None._

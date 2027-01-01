Role: implementer
Commit: 54c2b971e8453a350755e31db97f990bed42e5ef
Verdict: tests pass

Repair round 2: decisions 8 to 10, findings 1 and 2 of `13-auditor.md`.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` | Fix All creates every change from the starting document and applies them together, through the base's `CreateFixAllProvider`. Bodies that end at one token share one closing change, with their braces from the inner body to the outer one and the code behind them written once. The single fix is the same method with one span | SHARED-FIX-002, SHARED-FIX-003, SHARED-BRACE-002 |
| same | The line ending is detected once per document; the walk over all directives runs only for a body that holds a directive. A pair is split only when one of its directives stands between the two braces, so the verdict does not change | cost (decision 9) |
| same | The fix is withheld for a label behind the body whose column another fix can change. The three directive guards are now the method `IsWithheldForDirective`, unchanged, because the method around them exceeded the limit of RH2008 | SHARED-BRACE-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | New `IsMovedLabelIndentedFromOtherCode`, the check of that class; `FindLabelAbove` is taken out of `GetMovedLabelIndentation`, so both use one search | SHARED-BRACE-003, RH5122-004 |
| `RH5405…`, `RH5406…`, `RH5407…CodeFixProvider.cs` | Back to the text of `main`: the analyzer that decision 6 passed to the base is gone | — |
| `RH5123…CodeFixProvider.cs` | Batch fixer; the false comment of finding 2 is gone | SHARED-FIX-002 |

## Policy owners

- Column of a moved label: `rg -n "GetMovedLabelIndentation|IsMovedLabelIndentedFromOtherCode" src -g '*.cs'` — one owner, `BlankLineCodeFixUtilities`.
- Whether a Fix All that does not register its fixes may change a document: `CreateFixAllProvider` of `ReihitsuCodeFixProviderBase`, reused.
- Split directive pairs: `SyntaxTriviaUtilities.SplitsDirectivePair`, unchanged.

## Production diff size

Run: 12 files, 692 insertions, 73 deletions. This round: 6 files, 156 insertions, 75 deletions (81 lines net, the moved directive guards included). No new type.

## Deleted special cases

_N/A._

## Tests run

Before the change, the filter of `15-test-implementer.md` gave 16 failures of 438, as handed over; the two cost tests were not run red. After it, all in Debug, on the committed code:

- `scripts/test.sh --project analyzer` with the filters `RH5122`, `RH5123First`, `RH5011`, `EmbeddedStatementRuleOrder`, `RH5405Braces`, `RH5406Braces`, `RH5407Use`, `FixAll`: 2,023 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCostTests"`: 16 passed, 0 failed, the two of RH5405 included.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/build.sh --configuration Debug`: no warnings. `scripts/format.sh` changes nothing. No Release build was run.

A throw-away harness outside the repository (deleted) compared this tree with the commit before it on 4,392 generated documents (nested `if`/`else`, loops, blocks, `switch` statements, lambdas in the header, comments, `#pragma warning`, top-level statements without a final line break; LF and CRLF):

- 21,529 single fixes of RH5405, RH5406, and RH5407: 6 are newly withheld, and every other result is unchanged.
- 6,638 Fix All runs, 1,981 of them with bodies that end at one token: one application equals the offered single fixes applied one after another, and repeated application ends at the same text as the document-order provider. No difference, and no result with a syntax error.

## Disputed tests or scope

_None._ Two facts for the audit:

- A body whose guard another fix releases, such as the `else` of `if (a) x++; else x--;`, now keeps its diagnostic in the first Fix All and is fixed by the next, as on `main`. SHARED-FIX-002 allows it.
- The walk over all directives still runs once for each reported body that holds a directive, so the cost is quadratic in the number of such bodies. They are rare.

## Architecture findings

_None._

## Follow-up candidates

_None._

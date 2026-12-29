Role: implementer
Commit: 806e76ed
Verdict: test disputed

Every handed-over test passes but one, `VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` of RH5101 (rows LF and CRLF), which fails because of the helper it calls, not because of an output. Before the change, the handed-over filters gave 225 (formatter) and 18 (analyzer) failures, the 243 of `05-test-implementer.md`. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

## Changes

| File (below `src/Reihitsu.Formatter/`) | What changed | Requirement |
|---|---|---|
| `Pipeline/LineBreaks/Rewriter/QueryClauseLineBreakRewriter.cs` (new) | Starts a line at every clause behind the first `from`; does not descend into interpolated strings; `LiesInInterpolatedString` is the one predicate for "inside a string" | FMT-BREAK-104, FMT-BREAK-106 |
| `Pipeline/LineBreaks/LineBreakPhase.cs` | Runs it behind the join of the `for` headers and the tuples and in front of every rewriter that reads whether a construct spans several lines | FMT-BREAK-104 |
| `Pipeline/Core/Enumerations/JoinedGap.cs`, `Pipeline/Core/Utilities/JoinedGapUtilities.cs` | New gap `QueryContinuation`, in front of a continuation's `into` | FMT-BREAK-105 |
| `Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Joins that gap, unless it holds a comment, a directive, or disabled text or lies in a string | FMT-BREAK-105, FMT-BREAK-106 |
| `Pipeline/LineBreaks/Utilities/JoinedLineStarts.cs` | `IsMarked`, read by the new rewriter to drop the separator space a tuple's or a header's join wrote in front of a new line break | FMT-PIPE-027 |
| `Data/Enumerations/RootConstructs.cs`, `Utilities/ReihitsuFormatterHelpers.cs` | New root fact `InterpolatedString` | FMT-PIPE-024 |
| `Pipeline/Precheck/PrecheckPhase.JoinedGap.cs`, `ListElementInteriorJoinRewriter.cs` | Comments only: the new gap has no reason and is not refused | FMT-UNSUP-017 |

Specs: `QueryClauseLineBreakRewriter` under `Code owners` of `line-breaks-lists-expressions.md` and in its index row, and among the guards of the line-break phase in `sdd/formatter-architecture.md`.

The break and the join of the `into` are two rewriters because the kept parts are judged after each rewriter: one rewriter that removes the line break in front of `into y` and writes one behind it counts as moving it (`KeptParts.KeepAfterLineBreakRewriter`), against FMT-BREAK-105, *In a part a code fix keeps*.

## Policy owners

- `rg "QueryBody|QueryContinuation|SelectOrGroup" src`: `QueryClauseContributor` (column), `QueryKeywordSpacingRule` (space), `JoinedGapUtilities` (joined gaps), the new rewriter (line breaks). No earlier owner of a line break between clauses.
- `rg "InterpolatedStringExpressionSyntax" src/Reihitsu.Formatter src/Reihitsu.Core`: `StringInterpolationUtilities.IsInsideSingleLineInterpolation` answers another question (which interpolations cannot hold a line break in a language version). No earlier predicate for "inside any interpolated string".
- `rg "GetGap\(" src`: the consumers of `JoinedGapUtilities.GetGap` are the precheck, `ContinuationJoinRewriter`, `DeclarationSemicolonLineBreakRewriter`, `GenericConstraintLineBreakRewriter`, `ListElementInteriorJoinRewriter`, and `SpreadAndSliceSpacingRule`; only `ContinuationJoinRewriter` acts on the new gap.

## Production diff size

`10 files changed, 206 insertions(+), 16 deletions(-)`. New type: `QueryClauseLineBreakRewriter` (internal).

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --project formatter` with the filter of `05-test-implementer.md`: 2224 passed, 0 failed.
- `scripts/test.sh --project analyzer` with the filter of `05-test-implementer.md`: 695 passed, 2 failed (the disputed test).
- The test classes that hold a query, found with `rg`, those above included (formatter 44 classes; analyzer 45 classes, plus every class of RH5201 and RH5111; before the last format run, which changed only wrapping): formatter 3096 passed; analyzer 3506 passed, the same 2 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~LongExpressionCostTests"`, run alone: 40 passed.
- `scripts/test.sh --project architecture`: 368 passed.
- `scripts/format.sh` on a fixture with queries in a tuple, a `for` header, a collection, a conditional, strings in strings, and with comments, directives, and blank lines in the gaps: the second run changes nothing, and the output compiles.

## Disputed tests or scope

- `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` (LF, CRLF): the source marks two diagnostics, but `VerifyCodeFixWithEndOfLine` compares the expected text with the result of applying **one** single fix, so the second call is still unfixed and the comparison cannot succeed for any production code. Its input and expected text agree with FMT-BREAK-105 and FMT-PIPE-035: the markup-based verification in front of that comparison passes, and `scripts/apply-fix.sh RH5101` on the same source gives exactly the expected text in two iterations, LF and CRLF. `VerifyEachCodeFixWithEndOfLine` is documented for a source with several diagnostics.
- Scope: one new internal type, as above; no new public member or dependency.

## Architecture findings

_None._

## Follow-up candidates

_None._

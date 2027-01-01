Role: implementer
Commit: 4f0ce47
Verdict: tests pass

`00-lead.md` says one check replaces the special handling. SHARED-JOIN-002, its other users, and the tests lead to the same code.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.cs` | Reports nothing in a tree with a syntax error, through `SyntaxTreeErrorVerdictCache`, created per compilation; each brace is judged without a check whether it is missing | RH5310-001, RH5310-002, SHARED-JOIN-002 |
| `src/Reihitsu.Analyzer/Core/ArrayInitializerUtilities.cs` | `SpansSeveralLines` compares the lines of the two braces and nothing else | RH5310-003 |

The code fix is unchanged; it held no handling of a missing brace.

The six other rules ask for the verdict last, just before they report. RH5310 asks once per array, before it walks the rows, because an array has several reports. The verdict is computed once per tree in both orders.

## Policy owners
- Whether a file has a syntax error, `rg "SyntaxTreeErrorVerdictCache|tree.GetDiagnostics" src`: `SyntaxTreeErrorVerdictCache`, reused, as in RH5105, RH5106, RH5115, RH5116, RH5118, and RH7101.
- When an array initializer spans several lines, `rg "SpansSeveralLines|IsMultiLineArrayInitializer" src`: `ArrayInitializerUtilities.SpansSeveralLines` for the analyzer and the fix; the formatter's `ArrayInitializerBraceLineBreakRewriter.IsMultiLineArrayInitializer` is unchanged.

## Production diff size
` 9 files changed, 370 insertions(+), 21 deletions(-)`; this step alone: `2 files changed, 24 insertions(+), 34 deletions(-)`. No new type.

## Deleted special cases
No shape is declared unsupported; these are the removals that answer 14 asks for:

- `ArrayInitializerUtilities.GetBraceLine`, which took the line of the next token, or of the end of the file, in place of a missing brace.
- The two `IsMissing` conditions in `ReportMisplacedBraces`.
- Every mention of RH5310-007 in the production code; RH5310-008 was not mentioned there.

None is left in the analyzer, `ArrayInitializerUtilities`, or the code fix. The handling of a comma without an element (11A) had never been written.

## Tests run
All in Debug.

- Before the change, `--project analyzer --filter "FullyQualifiedName~RH5310"`: 1 failed (`UnrelatedSyntaxErrorSuppressesTheWholeFile`), 110 passed, as handed over.
- After, `--project analyzer --filter "FullyQualifiedName~RH5310|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 127 passed.
- `--project cost --filter "FullyQualifiedName~RH5310|FullyQualifiedName~WrappedListAnalysisCost"`: 16 passed.
- `--project architecture`: 375 passed.

## Disputed tests or scope
Left as is, for the lead to know: `ArrayInitializerBraceLineBreakRewriter` has three `IsMissing` checks (two in `IsMultiLineArrayInitializer`, one in `MoveTokenBelowItsLine`). They are on `origin/main`, not from this run, and belong to the formatter, where such checks are common (30 lines with `IsMissing`). I did not check whether every entry point of the formatter makes them unreachable. Removing them is not needed for RH5310.

## Architecture findings
_None._

## Follow-up candidates
_None._

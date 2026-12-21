Role: implementer
Commit: c821fe7
Verdict: test disputed

Every handed-over test passes except four (7 rows), which contradict the spec or use the wrong helper; see *Disputed tests or scope*. No production change can satisfy them without breaking a requirement.

## Changes

All paths are below `src/Reihitsu.Formatter/Pipeline/`.

| File | What changed | Requirement |
|---|---|---|
| `LineBreaks/Rewriter/LineBreakListRewriter.cs` | New `VisitOrderByClause`: decides wrapped or on one line and writes both in one rewrite; asks `SpansLinesAfterThisPass`, as an argument list does | FMT-BREAK-073 |
| `LineBreaks/Utilities/LineBreakTriviaUtilities.cs` | `JoinGaps` rewrites through `TokenRewriter` instead of `ReplaceTokens`, whose cost is quadratic in the number of gaps; same result | FC-046 |
| `Indentation/Contributors/QueryClauseContributor.cs` | Later orderings align under the first | FMT-INDENT-041 |
| `Core/Enumerations/JoinedGap.cs`, `Core/Utilities/JoinedGapUtilities.cs` | Three gaps, decided by the node that owns the token | FMT-BREAK-074 |
| `LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Joins the three gaps | FMT-BREAK-074 |
| `LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs` | Leaves every gap `GetGap` states to its owner; before, only a name's separator | FMT-BREAK-037, FMT-BREAK-074 |
| `LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs`, `LineBreaks/LineBreakPhase.cs` | Comments only; the list-element join already leaves every `GetGap` gap alone | FMT-BREAK-015 |
| `Precheck/PrecheckPhase.cs`, `Precheck/PrecheckPhase.JoinedGap.cs` | Three reasons; in these gaps FMT-UNSUP-024's reason goes first where both refuse the same trivia | FMT-UNSUP-017, FMT-UNSUP-024 |

## Policy owners

- The three gaps: `rg -n "NullableTypeSyntax|PointerTypeSyntax|TypeArgumentListSyntax" src/Reihitsu.Formatter` — `JoinedGapUtilities.GetGap` is the one statement; the join and the precheck read it, and the two other joins leave its gaps alone.
- The layout of orderings: `rg -n "OrderByClauseSyntax|OrderingSyntax" src` — `LineBreakListRewriter` (breaks) and `QueryClauseContributor` (column); the other hits are about keywords.
- "Does an element span lines after this pass": `LineBreakListRewriter.SpansLinesAfterThisPass`, reused.

## Production diff size

 11 files changed, 196 insertions(+), 37 deletions(-). No new type and no new public member.

## Deleted special cases

The change doc lists no code to delete, and I found none. `GenericConstraintLineBreakRewriter` no longer joins in front of a constraint's `<` and `?`.

## Tests run

All with `--configuration Debug`:

| Command | Result |
|---|---|
| `--project formatter --filter` Regression, Precheck, Indentation, JoinedGap, LineBreaks, Idempotency | 10569 passed, 1 failed (disputed) |
| `--project analyzer --filter` RH5403, RH3202, RH5404, RH5102, RH5401, RH5419, RH6011, RH6015 | 1329 passed, 6 failed (disputed) |
| `--project cli --filter` CliTypePartComment | 4 passed |
| `--project cost --filter "Name~OrderByClause"` | 2 passed |
| `--project architecture` | 331 passed |

The formatter filter is broader than step 7 asks for, because `GetGap` and `JoinGaps` serve most joins. After these runs, only a summary comment in `LineBreakPhase.cs` changed. A fixture outside the repository with 12 further shapes (conditional, chain, hole, nested query, directive, blank line, `List⏎<⏎int⏎>⏎()`) was stable on the second pass.

## Disputed tests or scope

1. `OrderByClauseLayoutTests.OrderingOverSeveralLinesWrapsTheClause`, row "Line kept behind a line comment inside an ordering" (`orderby ( // c⏎y), -y`). It expects `y` four columns right of the **first ordering** (column 28). FMT-INDENT-034 measures from the start of the **line** the construct starts on; that line starts at `orderby` (column 16), so `y` belongs in column 20, which is the output. The example of FMT-INDENT-041 shows column 28 only for a later ordering, which starts its own line.
2. `RH3202….VerifyFixJoinsAnOrderByClauseAndAPartOfTheReturnType` (LF, CRLF). It expects `int⏎? N() => 1;` to become `int? N()`. SHARED-BODY-003 keeps everything in front of the `=>` as written, so the fix leaves the `int⏎? N()`. The `orderby` half of the test holds.
3. `RH5403…HeaderTests.VerifyFixAlignsTheOrderingsOfAWrappedOrderByClauseInTheHeader` (LF, CRLF). It expects the `-y` behind `orderby y, // c` in the header to be aligned under the first ordering. RH5403-003 and SHARED-FIX-013 keep the header's own code apart from joined line breaks, so `-y` keeps its written column.
4. `RH5419….VerifySpecificationExampleLineBreakInFrontOfAPartOfATypeDoesNotWithholdTheFix` (LF, CRLF). The spec example holds and the markup verification passes; the failing assertion applies one fix to a source with three diagnostics. `VerifyEachCodeFixWithEndOfLine` is the helper for that.

**Change doc**, section *Code fixes*: the *After* of RH3202 shows `int? N()`, against SHARED-BODY-003. The sentences "RH3202 formats the method" and "writes these layouts for each `orderby` clause and each type inside that node" claim too much: RH3202 replaces only the body, and RH5403 only joins inside the header. The specs are right.

**Scope:** `JoinGaps` is a shared helper with other consumers (the continuation, list-element, and constraint joins, among others). Without the change, `OrderByClauseWithOneOrderingPerLineGrowsLinearly` failed with a ratio of 34 against a bound of 32, and 20,000 orderings took 42 s; now 9 s.

The prompt carried no intended fix or hoped-for verdict.

## Architecture findings

_None._

## Follow-up candidates

_None._

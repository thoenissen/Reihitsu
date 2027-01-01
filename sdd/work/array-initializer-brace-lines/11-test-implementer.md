Role: test implementer
Commit: d89028c
Verdict: tests written

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests.cs`. On this head, 12 of the class's 54 cases fail, each with "Mismatch between number of diagnostics returned, expected N, actual 0": the analyzer returns early for a missing brace.

The handovers carry one intended fix, the removal of that early return (`09-spec-author.md`, `00-lead.md`), which I ignored: the expected values come from RH5310-007.

With a throwaway analyzer that follows the requirement, in a clone outside the repository that is now deleted, all RH5310 tests passed. A syntax-tree dump of the 18 statements in the two tables of data rows showed the intended missing brace in each.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WrittenBracesOfAnInitializerWithAMissingBraceAreReported` (first example) | RH5310-007, SHARED-FIX-011 | `VerifyNoCodeFixIsOffered`, LF and CRLF | fails: expected 6, actual 0 |
| `OpeningBraceIsReportedWhenTheLineEndsBeforeTheClosingBraceIsWritten` (second example) | RH5310-007, SHARED-FIX-011 | same | fails: expected 3, actual 0 |
| `OpeningBraceOfAnUnclosedInitializerAtTheEndOfAMethodIsReported` (third example) | RH5310-007, SHARED-FIX-011 | same | passes: the array has both braces |
| `BraceIsReportedWhenAnInitializerWithAMissingBraceSpansSeveralLines`, 9 rows: trailing comma, comment, line break in a comment, directive, line break inside the last or first token, no elements, declaration, brace that starts its line (FC-003, FC-019, FC-022) | RH5310-007 | same | fails: expected 1, actual 0 |
| `InitializerWithAMissingBraceIsNotReported`, 9 rows: one line with either brace missing, line break in front of the written code, line break behind a written closing brace, brace in its place, both braces missing (FC-003) | RH5310-007 | `Verify`, LF and CRLF | passes |
| `InitializerWithoutAClosingBraceIsNotReportedWhenTheFileEndsOnItsLine`, 3 rows | RH5310-007 | `Verify` | passes |
| `InitializerWithoutAClosingBraceIsReportedWhenTheFileEndsOnALaterLine` | RH5310-007 | `VerifyNoCodeFixIsOffered`, LF and CRLF | fails: expected 1, actual 0 |

`InitializerWithoutAClosingBraceIsAnalyzed` agrees with RH5310-007: in its three rows the written code and the end of the file stand on one line, so nothing is reported. Its name and summary said only that no exception is thrown, so it is renamed to `InitializerWithoutAClosingBraceIsNotReportedWhenTheFileEndsOnItsLine` and tagged; its rows and its assertion are unchanged.

The passing tests hold the other side of the conditions and must stay green.

## Not covered, and why

- Cost of deeply nested unclosed arrays (FC-046): `AnalysisCostVerifier` refuses a source with a syntax error. Reading the last written token and the token behind it once per array took about 1.3 ms for 50 nested unclosed arrays and about 65 ms for 400, so that reading grows quadratically with the depth. I added no test, because hundreds of unclosed nested arrays are not code people write and a linear bound would need state shared between the arrays. The existing cost tests cover complete arrays and must stay green.
- `stackalloc` and the other syntaxes with a missing brace: the analyzer registers one action, for `ArrayInitializerExpression`, and `EveryArrayCreationIsReported` covers the syntaxes.
- A row without its opening brace: the compiler reads no row there.
- The neighbors `c`, `d`, `e`, and `f` of the spec examples are covered by the example tests only.
- The other failure classes: the change touches no fix, formatter phase, rename, or type.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5310"
scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysisCost"
scripts/test.sh --project architecture
```

The architecture tests pass (375), `EveryRequirementOfAnEnforcedSpecIsCovered` included. I did not run the cost tests: no cost test changed.

## Follow-up candidates

_None._

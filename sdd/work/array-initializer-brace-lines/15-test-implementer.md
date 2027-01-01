Role: test implementer
Commit: 5592b0d
Verdict: tests written

All changes are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests.cs`. On this head, 1 of the 111 RH5310 tests fails, as intended.

The handovers name the code that answer 14 makes unnecessary and say that one check replaces it (`00-lead.md`). I did not use that: the expected values come from the spec examples.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UnrelatedSyntaxErrorSuppressesTheWholeFile` | RH5310-001, RH5310-002, SHARED-JOIN-002 (FC-003) | `Verify`, compiler diagnostics off | fails: expected 0 diagnostics, actual 2 (both braces) |
| `SameArrayIsReportedInAFileWithAnUnknownType` | RH5310-001, RH5310-002, SHARED-JOIN-002 (FC-003) | `Verify`, with CS0246 as the only compiler error | passes, and must stay green |

Both hold the same array and differ only in the field above it: `int _x = ;` and `Missing _x;`.

## Removed

The seven tests tagged RH5310-007 and their helper `VerifyUnfinishedCode`:

- `WrittenBracesOfAnInitializerWithAMissingBraceAreReported`
- `OpeningBraceIsReportedWhenTheLineEndsBeforeTheClosingBraceIsWritten`
- `OpeningBraceOfAnUnclosedInitializerAtTheEndOfAMethodIsReported`
- `BraceIsReportedWhenAnInitializerWithAMissingBraceSpansSeveralLines` (9 rows)
- `InitializerWithAMissingBraceIsNotReported` (9 rows)
- `InitializerWithoutAClosingBraceIsNotReportedWhenTheFileEndsOnItsLine` (3 rows)
- `InitializerWithoutAClosingBraceIsReportedWhenTheFileEndsOnALaterLine`

No test referenced RH5310-008. The code-fix, comment and directive, and formatter test classes needed no change: none of them turns the compiler diagnostics off or marks a compiler error, so the verifier fails on a source with a syntax error. `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixCostTests` asserts that its input parses without one, and `AnalysisCostVerifier` refuses such a source (`11-test-implementer.md`).

## Not covered, and why

- Single shapes of broken code, such as an array with a missing brace: SHARED-JOIN-002 makes no difference between them, and the test has the error outside the array, the place a check of the array alone would miss.
- The fix in a file with an unknown type: the change adds no condition to the fix. `14-spec-author.md` records a run of it.
- CRLF: the added condition does not depend on line endings.
- The other failure classes: the change touches no fix, formatter phase, rename, or type.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5310"
scripts/test.sh --project architecture
```

The architecture tests pass (375), `EveryRequirementReferenceNamesAnActiveRequirement` included.

## Follow-up candidates

_None._

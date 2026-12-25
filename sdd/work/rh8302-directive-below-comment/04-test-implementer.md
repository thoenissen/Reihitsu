Role: test implementer
Commit: ec2858a (production code as at base c0c1e29)
Verdict: reproduced

All tests are in the new class `tests/Reihitsu.Analyzer.Test/Formatting/RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineKeptBlankLineTests.cs`, on `BatchCodeFixTestsBase`. Every test runs its fixtures under LF and CRLF, except the two that name one line ending below. Focused run on the unchanged code: 83 results, 35 failed, 48 passed (the 48 include the existing RH8302 tests). No prompt or handover carried an intended result to ignore, apart from the handovers' recommendations on how the provider could take the guard, which the tests do not depend on.

## Tests

K = RH8302-004, SHARED-BLANK-011. D = K and SHARED-FIX-003.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBlankLineThatPragmaNeedsIsReportedWithoutFix` (reproduction, the issue's exact input) | D; FC-033, FC-034 | `VerifyNoCodeFixIsOffered` | fails |
| `VerifySpecificationExampleKeptBlankLinesAreReportedWithoutFix` | D | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixIsWithheldAboveDirectiveOrComment` (15 rows: what follows the run) | D; FC-003, FC-005, FC-020 | `VerifyNoCodeFixIsOffered` | all rows fail |
| `VerifyFixIsWithheldAboveDirectiveThatEndsBranch` (`#else`, `#endif`) | D; FC-020 | `VerifyNoCodeFixIsOffered` | both rows fail |
| `VerifyFixIsWithheldBelowOrdinaryDelimitedComment` (8 rows: what stands above the run) | D; FC-016 | `VerifyNoCodeFixIsOffered` | all rows fail |
| `VerifyRunThatDirectiveNeedsIsReportedOnceWithoutFix` (4 rows: two lines, spaces) | D, RH8302-003 | `VerifyNoCodeFixIsOffered` | all rows fail |
| `VerifyFixIsWithheldAtStartOfFile` | D | `VerifyNoCodeFixIsOffered` | fails |
| `VerifyFixRemovesSecondRunWhenFirstRunStays` | D; FC-008 | `Verify` with the remaining diagnostic marked | fails |
| `VerifyFixAllLeavesKeptRunWithCarriageReturnLineFeed` (CRLF only) | K; FC-008 | same | fails |
| `FixAllCorrectsEveryDiagnostic` (inherited; mixed document, LF only) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `GetFixAllScenario` | fails |
| `VerifySpecificationExampleBlankLinesNoDirectiveNeedsAreRemoved` | K | `VerifyEachCodeFixWithEndOfLine` | passes |
| `VerifyFixRemovesBlankLineThatDirectiveDoesNotNeed` (6 rows) | K; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixRemovesRunDirectlyInFrontOfDeclaration` (4 rows) | K; FC-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `CodeFixProvidesFixAllProvider` (inherited) | none | base class | passes |

Failure reasons, read from the output: 32 results fail with one registered action where none is expected, after the marked diagnostics were verified; the three that apply the fix fail because the first run's blank line is missing from the result.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The issue's input | LF | code fix, analyzer test | reproduced | 1 action offered; expected 0 |
| The issue's input | CRLF | code fix, `apply-fix.sh` | reproduced (lead's intake check, not repeated) | `invalid-result`; expected no fix. The test stops at its LF part today, so its CRLF part has not been seen failing |
| Mixed document | LF and CRLF | code fix | reproduced | the line above `#pragma` is removed; expected to stay |

## Not covered, and why

- Existing tests with a changed output: none. The existing RH8302 tests hold no ordinary `/* */` in front of a `///` comment on its line, and they all pass.
- `#region` below the run: not reported, pinned by `VerifySpecificationExampleBlankLineBeforeRegionDirectiveDoesNotProduceDiagnostics` and its siblings.
- Formatter (FC-010 to FC-013): not changed; its side is pinned by `BlankLineThatDirectiveNeedsTests`.
- Documentation mode `Diagnose`: pinned for the shared check by `RH5022...KeptBlankLineTests.VerifyFixIsWithheldInDocumentationModeDiagnose`.
- A tab on the blank line (SHARED-FIX-015): no fix today with or without a directive (skeptic). It is not a condition this change adds, and no RH8302 test pins it.
- Comments behind an opening brace or an enum member's comma: the same leading-trivia arrangement as the tested row behind `;`; the brace is pinned by the RH5022 class.
- FC-006, FC-018, FC-022 to FC-030, FC-036, FC-045: the fix only deletes a run of blank lines. FC-038 to FC-043: no shape is declared unsupported. FC-046: no walk per node is added by the requirement; the shared check is existing code.
- An end-of-line `//` on a joined line (FC-021): the fix joins no lines.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8302"`
- `scripts/test.sh --project architecture`: 368 passed, 0 failed. Run before the last edit, which added `int _y;` to two `DataRow` strings.

## Follow-up candidates

_None._

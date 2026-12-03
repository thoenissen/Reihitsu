Role: test implementer
Commit: 67c1be6
Verdict: tests written

One issue, thoenissen/Reihitsu#1278 (behavior change), batch-3 round. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the maintainer's batch-3 answer A in `00-lead.md`, RH3002-001, -002, and -004, and the RH3002-004 example as the spec author's uncommitted working-tree draft shows it (I read it and did not touch it).

**Correction to `00-lead.md`, batch 3:** it records the end result for line 1 as `M(G < A, (B > 7))`. That came from my question in `05-test-implementer.md`, and it was wrong. Once `(7)` is gone, `(B > 7)` is an argument with no parenthesis behind `>`, so RH3002-001 reports it and RH3002-004 does not keep it. The already-pinned `ParenthesesAroundArgumentsWithoutTypeArgumentFollowerAreReportedAndFixed` (`M((G < A), (B > 7))` → `M(G < A, B > 7)`) shows this, and the new test `ParenthesesAroundClosingArgumentWithoutTypeArgumentFollowerAfterBareOpeningArgumentAreReportedAndFixed`, green on this head, pins the intermediate state `M(G < A, (B > 7))`. Both lines therefore end in `M(G < A, B > 7)`. This follows from requirements that were already decided, not from a new reading, and the spec author's draft already says `M(G < A, B > 7)`. Under answer A, `(7)` stays reported. Only the recorded end state was misquoted.

Head 67c1be6 plus my changes: across `AmbiguousShapeTests` and the new `GenericReadingTests`, 15 tests fail and 74 pass (`/tmp/ti7.txt`). The 15 are the 11 updated tests, 4 new ones, and the round-05 deep-end test. Every failure is `Mismatch between number of diagnostics returned`, with the new diagnostics missing. All 35 fixtures of the changed and new tests compile with `scripts/compile-fixture.sh` (`/tmp/ti7fx`), both the source with the markup removed and the fixed source. `scripts/test.sh --project architecture` passes 282 of 282.

**File split:** adding the tests pushed `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests` to 3074 lines. That trips RH2111 (3000-line limit) and breaks the test build. I moved the 8 newly added tests into a new class, `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesGenericReadingTests.cs` (GR). It is a `BatchCodeFixTestsBase` class whose Fix All scenario is `M((G < A), (B > 7))`, two diagnostics fixed together. The 11 updated tests stay in `...AmbiguousShapeTests.cs` (AMB).

**Iteration counts:** every multi-pass test sets `NumberOfIncrementalIterations` and `NumberOfFixAllIterations` explicitly. The incremental count is the number of pairs removed between the source and the final state. The Fix All count is the number of passes until the pair kept for the generic reading is reported.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| AMB `ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair` (spec example, mirrors the draft: `(B > (A + 1))` keeps its pair, `(7)` ×2 and `(d)` reported, final `M(G < A, B > 7)` ×2 and `M(a < b, c > d)`) | RH3002-004 | `Verify`, incremental 8, Fix All 2 | fails: 2 of 5 |
| AMB `ParenthesesAroundArgumentsJoiningIntoGenericInvocationKeepTheClosingPairUntilTheLiteralIsFixed` (was `…KeepTheClosingPair`): `M((G < A), (B > (7)))` → `M(G < A, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 3 / 2 | fails: 1 of 2 |
| AMB `ParenthesesAroundClosingArgumentAfterBareOpeningArgumentAreNotReported` (fixture now `M(G < A, (B > (C + 7)))`; the `(7)` shape moved to GR) | RH3002-004 | `Verify(source)` | passes, must stay |
| AMB `ParenthesesAroundOpeningArgumentBeforeBareClosingArgumentAreNotReported` (fixture now `M((G < A), B > (C + 7))`; the `(7)` shape moved to GR) | RH3002-004 | `Verify(source)` | passes, must stay |
| AMB `ParenthesesAroundNamedArgumentsJoiningIntoGenericInvocationAreReportedAndFixed`: `+ (7)`, final `M(x: G < A, y: B > 7)` | RH3002-002, RH3002-004 | `Verify`, 3 / 1 | fails: 2 of 3 |
| AMB `ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed` (renamed): final `M3(G < A, C, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 4 / 2 | fails: 2 of 3 |
| AMB `ParenthesesAroundLiteralMiddleArgumentAreReportedAndFixed`: `+ (7)` nested in `(B > (7))`, final `M3(G < A, 1, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 4 / 1 | fails: 3 of 4 |
| AMB `ParenthesesAroundTupleElementsJoiningIntoGenericInvocationKeepTheClosingPairUntilTheLiteralIsFixed` (renamed): final `(G < A, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 3 / 2 | fails: 1 of 2 |
| AMB `ParenthesesAroundArgumentsJoiningThroughAliasQualifiedMiddleKeepTheClosingPairUntilTheLiteralIsFixed` (renamed): final `M3(G < A, global::N.C.Ci, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 3 / 2 | fails: 1 of 2 |
| AMB `ParenthesesAroundOpeningArgumentEndingInConditionalKeepTheClosingPairUntilTheLiteralIsFixed` (renamed): final `M(z ? x : G < A, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 3 / 2 | fails: 1 of 2 |
| AMB `ParenthesesAroundMiddleArgumentWithParenthesizedReceiverKeepTheClosingPairUntilTheLiteralIsFixed` (renamed): final `M3(G < A, _t.B, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 5 / 2 | fails: 3 of 4 |
| GR `ParenthesesAroundArgumentsJoiningIntoGenericInvocationAroundNonPrimaryOperandKeepTheClosingPair`: `M((G < A), (B > (C + 7)))` → `M(G < A, (B > (C + 7)))` | RH3002-004 | `Verify` | passes, must stay |
| GR `ParenthesesAroundClosingArgumentAfterBareOpeningArgumentAreReportedOnceTheLiteralIsFixed`: `M(G < A, (B > (7)))` → `M(G < A, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 2 / 2 | fails: 0 of 1 |
| GR `ParenthesesAroundClosingArgumentWithoutTypeArgumentFollowerAfterBareOpeningArgumentAreReportedAndFixed`: `M(G < A, (B > 7))` (the intermediate state) | RH3002-004 | `Verify` | passes, must stay |
| GR `ParenthesesAroundOpeningArgumentBeforeBareClosingArgumentAreReportedOnceTheLiteralIsFixed`: `M((G < A), B > (7))` → `M(G < A, B > 7)` | RH3002-002, RH3002-004 | `Verify`, 2 / 2 | fails: 0 of 1 |
| GR `ParenthesesAroundOperandsJoiningArgumentsIntoGenericInvocationAreReportedOneAfterTheOther` (skeptic's cell): `F(a < (b), c > (d))`, `(d)` reported first, final `F(a < b, c > d)` | RH3002-002, RH3002-004 | `Verify`, 2 / 2 | fails: 0 of 1 |
| GR `ParenthesesAroundOperandBeforeBareOperandOfLaterArgumentAreReportedAndFixed`: `F(a < (b), c > d)` | RH3002-002, RH3002-004 | `Verify` | fails: 0 of 1 |
| GR `ParenthesesAroundOperandJoiningArgumentsIntoGenericInvocationBeforeNonPrimaryOperandAreNotReported`: `F(a < (b), c > (d + 1))` | RH3002-004 | `Verify(source)` | passes, must stay |
| GR `ParenthesesAroundOperandsOfAChainJoiningIntoGenericInvocationAreReportedOneAfterTheOther` (skeptic's `a < (b) > (c)`, user-defined `<`/`>` so it compiles): `(c)` first, final `a < b > c` | RH3002-002, RH3002-004 | `Verify`, 2 / 2 | fails: 0 of 1 |
| GR `FixAllCorrectsEveryDiagnostic` (`GetFixAllScenario`) | FC-008 | batch base | passes |

## Scenarios (bug fix)

_N/A._ This is a behavior change.

## Not covered, and why

- **Keeping both sides for each middle shape:** the seven middle-shape tests (alias-qualified, type-shaped, literal, parenthesized receiver, named, tuple, conditional) now carry the `(7)` reading. Their first-pass diagnostics still show the closing pair unreported. The `(C + 7)` non-primary variant, where the closing pair stays in the final state, has one test per argument arrangement (GR and the two AMB `…AreNotReported`) instead of one per middle shape. All of them reach the same generic-name check, which takes only the token sequence. That is the requirement's own mechanism, not a proven shared call site, so the implementer should run every RH3002 class.
- **CRLF, comments, and directives in the gap:** the change adds no trivia handling. The trivia cells are pinned in round 05.
- **Failure classes:** as in `05-test-implementer.md`. This round adds only FC-007/FC-008 cells (nested pairs and Fix All) that the explicit iteration counts pin.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesGenericReadingTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

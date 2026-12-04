Role: test implementer
Commit: 00cddb6
Verdict: tests written

Prompt check: the prompt named the issue, slug, lane, handovers, the change doc, the spec, and lead decision 2. It carried no intended fix, suspected cause, or hoped-for verdict.

Files:
- new `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesBetweenOperatorsTests.cs` (`BatchCodeFixTestsBase`)
- changed `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`
- changed `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests.cs`

## Tests

Every test uses `Verify` on `AnalyzerTestsBase<RH3002…Analyzer, RH3002…CodeFixProvider>`: analyzer only for no-diagnostic tests, code fix with Fix All for the others. The exception is the directive test, which uses `VerifyNoCodeFixIsOffered`. "Red" means the test fails at 00cddb6 with a diagnostic-count mismatch (expected fewer diagnostics than reported). No red test fails on a compile error or on missing markup.

### New class `…BetweenOperatorsTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ReceiversInMiddleArgumentsBetweenLessThanAndGreaterThanAreNotReported` (issue, `int` form; lead decision 2) | RH3002-004 | `Verify(source)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsOnSeveralLinesAreNotReported` | RH3002-004; FC-027 | `Verify(source)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsWithACommentInFrontAreNotReported` | RH3002-004; FC-019 | `Verify(source)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsWithADirectiveBetweenTheOperatorsAreNotReported` (`#if DEBUG`/`#else`/`#endif` with disabled text) | RH3002-004; FC-019, FC-020 | `Verify(source)` | red (0 vs 2) |
| `TupleElementsBetweenLessThanAndGreaterThanAreNotReported` | RH3002-004; FC-016 | `Verify(source)` | red (0 vs 2) |
| `ArgumentOfNestedInvocationBetweenLessThanAndGreaterThanIsNotReported` (`K((a))`, reading A) | RH3002-004 | `Verify(source)` | red (0 vs 1) |
| `ReturnedExpressionOfBlockLambdaBetweenLessThanAndGreaterThanIsNotReported` | RH3002-004; FC-027 | `Verify(source)` | red (0 vs 1) |
| `ReceiverInInterpolationBetweenLessThanAndGreaterThanIsNotReported` | RH3002-004; FC-027 | `Verify(source)` | red (0 vs 1) |
| `ElementAccessArgumentBetweenLessThanAndGreaterThanIsNotReported` | RH3002-004; FC-027 | `Verify(source)` | red (0 vs 1) |
| `ReceiverInCollectionExpressionBetweenLessThanAndGreaterThanIsNotReported` | RH3002-004; FC-027 | `Verify(source)` | red (0 vs 1) |
| `ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByHatAreNotReported` | RH3002-004; FC-003 | `Verify(source)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByOpenBracketAreNotReported` | RH3002-004; FC-003 | `Verify(source)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByAmpersandAreNotReported` (unsafe) | RH3002-004; FC-003 | `Verify(source, transform)` | red (0 vs 2) |
| `ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByIdentifierAreReportedAndFixed` (`c > d`) | RH3002-002, RH3002-004; FC-003 | `Verify(source, fixed)` | green |
| `ReceiverBetweenOperatorsOfDifferentSpansIsReportedAndFixed` (`F(K(a < b), (x).Length, c > (d + 1))`) | RH3002-002, RH3002-004; FC-003 | `Verify(source, fixed)` | green |
| `ReceiverInFrontOfLessThanIsReportedAndFixedWhileTheReceiverBetweenStays` | RH3002-002, RH3002-004; FC-003 | `Verify(source, fixed)` | green |
| `ReceiverBehindGreaterThanIsReportedAndFixedWhileTheReceiverBetweenStays` | RH3002-002, RH3002-004; FC-003 | `Verify(source, fixed)` | green |
| `ReceiverInsideAPairBetweenLessThanAndGreaterThanIsReportedAndFixed` (`((s).Length)`, spec example) | RH3002-002, RH3002-004 | `Verify(source, fixed)` | green |
| `PairDirectlyInsideAPairBetweenLessThanAndGreaterThanIsReportedAndFixed` (`((a))`, spec example) | RH3002-001, RH3002-004 | `Verify(source, fixed)` | green |
| `TupleElementsInsideAPairBetweenLessThanAndGreaterThanAreReportedAndFixed` (`(((a), (b)))` → `((a, b))`, Fix All compiles) | RH3002-001, RH3002-004; FC-008 | `Verify(source, fixed)` | green |
| `OperandsOfOperatorsInsideAPairBetweenLessThanAndGreaterThanAreNotReported` (skeptic cell 02, spec example) | RH3002-004; FC-001 | `Verify(source)` | red (0 vs 1) |
| `OperandsOfAChainDirectlyInsideAPairBetweenLessThanAndGreaterThanAreNotReported` (cell 03) | RH3002-004; FC-001 | `Verify(source)` | red (0 vs 1) |
| `ReceiversBetweenOperatorsInsideAPairBetweenLessThanAndGreaterThanAreNotReported` (cell 08) | RH3002-004; FC-016, FC-027 | `Verify(source)` | red (0 vs 2) |
| `ReceiverBeginningLeftOperandOfGreaterThanInsideAPairStaysUntilTheLiteralIsFixed` (cell 13: pass 1 `(G < A)`, `(7)`; end `M(G < A, s.Length > 7)`) | RH3002-002, RH3002-004; FC-001 | `Verify(source, fixed)`, 4 incremental / 2 Fix All iterations | green |
| `PairInDirectiveConditionBetweenLessThanAndGreaterThanIsReportedWithoutCodeFix` (`#if {|RH3002:(X)|} && Y`) | RH3002-004, RH3002-011; FC-020 | `VerifyNoCodeFixIsOffered` | green |
| `FixAllCorrectsEveryDiagnostic` (inherited; scenario: the issue line plus `var n = (x).Length; var m = (z).Length;`, and the issue line stays) | (inherited SHARED-FIX-001, SHARED-FIX-002); FC-008 | `GetFixAllScenario` | red (2 vs 4) |

### Changed existing tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `…AmbiguousShapeTests.ParenthesesAroundNamedArgumentsJoiningIntoGenericInvocationKeepTheClosingPairUntilTheLiteralIsFixed`, formerly `…AreReportedAndFixed`. Pass 1 now expects `(G < A)` and `(7)` only, Fix All iterations go from 1 to 2, the end `M(x: G < A, y: B > 7)` is unchanged, and the summary is rewritten | RH3002-002, RH3002-004 | `Verify(source, fixed)` | red (2 vs 3) |
| `…AmbiguousShapeTests.ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed`. `(C)` is no longer marked, so pass 1 expects 2 diagnostics. The end `M3(G < A, C, B > 7)` is unchanged and the summary is rewritten | RH3002-002, RH3002-004 | `Verify(source, fixed)` | red (2 vs 3) |
| `…AmbiguousShapeTests.ParenthesesAroundLiteralMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed`, formerly `…AreReportedAndFixed`. Pass 1 expects `(G < A)` and `(7)`, Fix All iterations go from 1 to 2, and the end `M3(G < A, 1, B > 7)` is unchanged | RH3002-002, RH3002-004 | `Verify(source, fixed)` | red (2 vs 4) |
| `…AmbiguousShapeTests.ParenthesesAroundMiddleArgumentWithParenthesizedReceiverKeepTheClosingPairUntilTheLiteralIsFixed`. Pass 1 expects `(G < A)`, `(_t)`, and `(7)`; `((_t).B)` is no longer marked. The end `M3(G < A, _t.B, B > 7)` is unchanged | RH3002-002, RH3002-004 | `Verify(source, fixed)` | red (3 vs 4) |
| `…AmbiguousShapeTests.ParenthesesAroundNamedClosingArgumentWithBinaryRightOperandStay` (new; `M(x: G < A, y: (B > (A + 1)))`) | RH3002-004 | `Verify(source, fixed)` | red (1 vs 2) |
| `…AmbiguousShapeTests.ParenthesesAroundMiddleArgumentBeforeClosingArgumentWithBinaryRightOperandStay` (new; `M3(G < A, (C), (B > (A + 1)))`) | RH3002-004 | `Verify(source, fixed)` | red (1 vs 2) |
| `…TypeArgumentListJoinTests.OperandNotStartingABinaryOperandOfLessThanIsNotReported`, formerly `…IsReportedAndFixed`. It is now a no-diagnostic test, and the RH3002-002 tag is dropped | RH3002-004 | `Verify(source)` | red (0 vs 1) |
| `…TypeArgumentListJoinTests.ReceiverNotStartingABinaryOperandOfLessThanIsNotReported`, formerly `…IsReportedAndFixed`. Same change as the test above | RH3002-004 | `Verify(source)` | red (0 vs 1) |
| `…TypeArgumentListJoinTests.OperandNotStartingABinaryOperandOfGreaterThanIsNotReported` (new; `F(a < b, c + (d) > (d + 1))`) | RH3002-004 | `Verify(source)` | red (0 vs 1) |
| `…TypeArgumentListJoinTests.OperandNotStartingTheLeftOperandOfLessThanIsReportedAndFixed` (new; `F(1 + (b) < a, (c) > (d + 1))` → `F(1 + b < a, (c) > (d + 1))`). It is the other side of "between": a non-leading operand pair in front of the `<` | RH3002-002, RH3002-004; FC-003 | `Verify(source, fixed)` | green |

How I searched for affected tests: `rg --pcre2 '<[^<>]*\{\|[^\n]*[^=\-]> *[\(\[&\^{]'` over `tests/Reihitsu.Analyzer.Test/Clarity/RH3002*.cs` for marked pairs between a `<` and a later `>` on one line, plus a multiline variant for a `<` and a `>` on adjacent lines. Hits that stay unchanged:
- `F(K(a < (b)), (c) > …)` and `F(a < (b), K((c) > …))`: the operators are in different spans.
- `a <=`, `>>`, and `N<int>(c)`: these are not the operators the paragraph names.
- `F(a < ((b)), …)` (`PairInsideAKeptOperandOfLessThanIsReportedAndFixed`): the inner pair begins no operand and stands inside an outer pair between the same operators.
- The SpanTests collection and interpolation lines: different spans.
- The multi-statement lines: different statements.

`rg -l RH3002 tests/` outside `Clarity/RH3002*` finds only the verifier probes and the warning-wave checks, which use no `<`/`>` shapes. The spec examples are not run as tests (`rg -l "sdd/specs" tests/` finds only architecture and tooling tests).

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- **CRLF variant.** The change decides whether a diagnostic is reported from token positions, and the code fix does not change (RH3002-008, RH3002-009 unchanged per the change doc). No layout and no line join is involved, so the line-ending matrix does not apply.
- **Formatter parity (FC-013, FC-014).** The formatter and the CLI do not remove these pairs. The skeptic's *Surfaces* section reports that `rg` finds no RH3002 logic there.
- **"A long argument list with many pairs, no analyzer timeout"** (skeptic row). The analyzer test harness has no time budget I could assert against, so a test would only restate that the analyzer completes, which every test above already shows. Left to the auditor, who can read the implementation's complexity.
- **Follower `^` with an operand pair**: pinned by `TypeArgumentListJoinTests.OperandsOfLessThanAndGreaterThanFollowedByHatAreNotReported`. The between-pair cells for `^`, `[`, and `&` are new here.
- **The spec's first `M3((G < A), (E), (B > (7)))` example**: pinned by the updated `ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed` (with `C` instead of `E`).
- **The `F(a < (b), (c) > (d + 1))` family and the `&&`/`=`/`=>` example**: pinned by the existing `TypeArgumentListJoinTests` no-diagnostic tests and `PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported`. The change leaves them alone.
- **Failure classes that cannot reach the change**:
  - FC-004, FC-021, FC-030: the code fix and its trivia handling do not change.
  - FC-006, FC-022–FC-025: no rewrite is added.
  - FC-009: no action is newly registered.
  - FC-010–FC-012: no formatter phase.
  - FC-018, FC-036: no rename.
  - FC-028, FC-038–FC-043: no formatter entry point and no unsupported shape.
  - FC-026: no element is picked by position.
- **Documentation-comment ownership and *Tokens that touch once elastic trivia is removed***: the change moves no declaration and builds no node.
- The *Picking the last element* matrix does not apply.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesBetweenOperatorsTests"
scripts/test.sh --project architecture
```

At 00cddb6 with these tests: RH3002 filter gives 26 failed and 420 passed (446 total). The architecture tests pass (282).

## Follow-up candidates

_None._

## Repair round 1

Role: test implementer
Commit: 37be3a1 (base of this repair)
Verdict: tests written

Prompt check: the prompt named the issue, slug, lane, the lead note, this handover, and auditor finding #2. It carried no intended fix, suspected cause, or hoped-for verdict. The level condition it names is the one the finding describes, and I used it only for the mutation check.

File: changed `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesBetweenOperatorsTests.cs` (three tests added in front of `ReceiverBeginningLeftOperandOfGreaterThanInsideAPairStaysUntilTheLiteralIsFixed`).

### Tests

Each fixture declares a class `Operand` with `<` and `>` for `(Operand, (int, int))` and `(Operand, Operand)`. The pair under test is a tuple element inside the nested bracket `u < ((a), (b)) > (w ?? u)`, so no bracket pair stands around the operators, and the span is the holder. This is the auditor's fixture `/tmp/aud/fx2/s05_holder_hazard.cs`, split into one test per parent.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TupleElementsBetweenLessThanAndGreaterThanInLocalVariableInitializerAreNotReported` (`var x = …;`) | RH3002-004; FC-027 | `Verify(source)` | green |
| `TupleElementsBetweenLessThanAndGreaterThanInReturnStatementAreNotReported` (`return …;`) | RH3002-004; FC-027 | `Verify(source)` | green |
| `TupleElementsBetweenLessThanAndGreaterThanInExpressionBodyAreNotReported` (`=> …;` of a method) | RH3002-004; FC-027 | `Verify(source)` | green |

### Mutation check

In a separate worktree of 37be3a1 with these tests, I reduced the level condition in `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators` from `(opener != default || IsSpanHolder(node) || node.Parent == null)` to `(opener != default)`. The RH3002 filter then gave 3 failed and 446 passed. The 3 failures are exactly the new tests, and each one fails with `Mismatch between number of diagnostics returned, expected "0" actual "2"` (`(a)` and `(b)`). So every one of the three fails under the mutation. The worktree was removed afterwards, and production code in the checkout was not touched.

### Not covered, and why

- **A code-fix test for these shapes**: nothing is reported, so there is no fix to apply. The broken Fix All output (`u < (a, b) > (w ?? u)`, CS0246/CS0307) only happens when the pairs are reported, and the no-diagnostic assertion already excludes that.
- **Other holders (accessor body, attribute argument, field initializer)**: they reach the same `IsSpanHolder(node)` disjunct. One failing test pins that branch, and the three parents the finding names cover the matrix it asked for.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project architecture
```

At 37be3a1 with these tests: RH3002 filter gives 449 passed, 0 failed. The architecture tests pass (282).

### Follow-up candidates

_None._

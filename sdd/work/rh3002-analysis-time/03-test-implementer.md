Role: test implementer
Commit: 1085e88
Verdict: #2077: tests written (reproduced); #2092: tests written (reproduced); #2093: tests written (existing behavior pinned, all green)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The handovers' prescribed directions (decisions 4, 6, 7) were not used to derive any expected value: every expected diagnostic below comes from RH3002-001, RH3002-002, and RH3002-004 as changed on the branch, and every cost expectation from FC-046 and decision 3 (no cell may grow quadratically).

**Cost tests: how they measure.** All cost tests live in the new class `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs` (`[DoNotParallelize]`, no code-fix verifier). They follow the repository's ratio pattern of `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests` and `TargetAttributePlacementCodeFixProviderBaseCostTests`, not an absolute budget. Each test does the following:

- It builds one input of a base size and one 8× as large along one axis, under LF and CRLF.
- It parses each input before measuring, so the measurement leaves out the original parse.
- It asserts the exact RH3002 count of both inputs and that no other diagnostic, such as AD0001, appears. It runs `CompilationWithAnalyzers.GetAnalyzerSyntaxDiagnosticsAsync` with only the RH3002 analyzer.
- It compares the cheapest of 3–7 alternating samples, as processor time and as wall-clock time, and requires `min(ratio) <= 20`. Linear growth gives about 8 and quadratic growth about 64.

On the unchanged code, every failing cell measures a ratio between 42 and 92 (table below). The two linear controls measure 5–7. The nesting cells are capped by the parser: 2000 levels of nested argument lists, tuples, element accesses, and lambdas failed to parse. So they use 200 → 1600 levels with four kept pairs per level. That raises the absolute time to 230–1000 ms, so noise cannot hide the ratio. In an earlier draft with one pair per level, one run of the nested-argument-list cell passed at a ratio below 20. That draft was too weak and is not what was committed.

## thoenissen/Reihitsu#2077

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ReportedPairsInManyStatementsOfOneBlockAreAnalyzedInLinearTime` (`stmts`, 100 → 800, N diagnostics) | FC-046 | ratio cost helper | fail (ratio 50.4) |
| `ReportedPairsInManyMembersOfOneTypeAreAnalyzedInLinearTime` (`members`, 200 → 1600, N) | FC-046 | ratio cost helper | fail (54.3) |
| `ReportedPairsInManyTypesOfOneCompilationUnitAreAnalyzedInLinearTime` (`types`, 200 → 1600, N) | FC-046 | ratio cost helper | fail (41.9) |
| `ReportedPairsInManyArgumentsOfOneListAreAnalyzedInLinearTime` (`args`, 100 → 800, N) | FC-046 | ratio cost helper | fail (79.3) |
| `ReportedOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` (`pluspairs`, 100 → 800, N) | FC-046 | ratio cost helper | fail (76.2) |
| `OneReportedPairInAMemberWithALongLessThanChainIsAnalyzedInLinearTime` (`a < 1 < 1 …`, `return (s);`, 500 → 4000, 1) | FC-046 | ratio cost helper | pass (5.6–5.8); linear today |
| `OneReportedPairInAMemberWithManyStatementsIsAnalyzedInLinearTime` (one pair behind N plain statements, 500 → 4000, 1) | FC-046 | ratio cost helper | pass (5.5–6.7); linear today |
| `KeptOperandPairsAlongOneLessThanChainAreAnalyzedInLinearTime` (`ltkept`, 100 → 800, 0) | FC-046 | ratio cost helper | fail (53.3) |
| `KeptOperandPairsAlongALessThanChainBehindAJoiningGreaterThanAreAnalyzedInLinearTime` (`ltafter`, 100 → 800, 0) | FC-046 | ratio cost helper | fail (52.8) |
| `KeptLessThanOperandPairsInManyInitializerElementsAreAnalyzedInLinearTime` (`widelt`, 100 → 800, 0) | FC-046 | ratio cost helper | fail (55.6) |
| `KeptPairsStartingTheRightOperandOfLessThanInManyInitializerElementsAreAnalyzedInLinearTime` (`wideltmid`, 100 → 800, 0) | FC-046 | ratio cost helper | fail (55.6) |

The ratios shown are the smaller of the processor and wall-clock ratios under LF in the final run. The helper stops at the first failing line ending, so CRLF is measured only once LF passes. No cost test carries a `[Requirement]` tag: no requirement states time, and the diagnostic counts they assert only touch RH3002-001 and RH3002-002 incidentally. Expected counts are those the skeptic recorded on `main` and that RH3002-001/002/004 give for these shapes. Every count assertion passed on the unchanged code before the ratio assertion failed.

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Statements, members, types, arguments, operand chain of reported pairs (A) | LF (CRLF after LF passes) | analyzer, syntax diagnostics | reproduced | time ratio for 8× size 42–92, expected ≤ 20 (linear ≈ 8) |
| Kept operand pairs of `<`, deep and wide (B: `ltkept`, `ltafter`, `widelt`, `wideltmid`) | LF | analyzer | reproduced | ratio 52.8–55.6, expected ≤ 20 |
| `ltparsepair` with identifier operands (`a < a < … < a; return (s);`) | LF | analyzer | reproduced as super-linear, **not used as a test** | ratio 65.4–66.0. Roslyn's own `CSharpSyntaxTree.ParseText` of that member alone, measured in a scratch console program, takes 2.5 ms at 500 and 153 ms at 4000 (8000: 646 ms), a ratio of about 60. The analysis took about 18–19× one such parse at both sizes. With literal operands (`a < 1 < 1 …`) the parse is linear (0.5 / 13 / 10 ms) and the analysis ratio is 5.6, so the cell passes today |
| Old issue probes `ltchain`, `newarr` | — | — | not written | stale since f96d023 (decision 3); replaced by the B cells |

### Not covered, and why
- **`ltparsepair` with identifier operands.** The parser itself grows quadratically on an `identifier <` chain (measured above). A ratio test on it would fail in the parser, not in the rule, which FC-046 excludes for a time-bounded test. The literal-operand variant covers the "one pair in a large member" axis instead, and it passes today.
- **Causes C (list-boundary neighbour tokens) and D (`WouldLeaveCast` depth walk):** follow-up candidates outside the run's matrix (decision 5). They have no test.
- **The existing stack-depth tests** (`ParenthesesAtDeepEndOfLongerBinaryChainAreReported`, the `<`/`>` chain tests, `ParenthesesInLastBranchOfDeepElseIfChainAreReported`) already pin the deep single-pair cells; no new test duplicates them.
- **Code fix and Fix All:** the run does not change them (skeptic, *Surfaces*). The existing RH3002 suite, 457 tests, pins them.
- **Failure classes:**
  - FC-004/005/019/020/021 (trivia), FC-006/022–029 (rewrite semantics), FC-007–009/018/030 (code fixes), FC-010–014 (formatter), and FC-038–045 cannot reach a change that keeps every diagnostic and fix output and touches no formatter, rewrite, or type reading. Every count assertion and the unchanged RH3002 suite cover "same diagnostics".
  - FC-017 and FC-033 are covered by the ratio design and the CRLF pass.
  - FC-035: the expected counts were not derived from patched code.
  - FC-015/016 (two derivations of one span) is a structure finding (decision 4). It has no observable value beyond the cost cells, which both routes reach.
  - FC-031 (stale comments) is an audit check, not a test.
- **`RewriteParseUtilities` other callers** (RH3001, RH3005, RH3101, RH3105, RH3201 fixes): `tests/Reihitsu.Core.Test/RewriteParseUtilitiesTests.cs` and those rules' suites pin them. No new test was written, because no changed value exists yet. If the implementer changes `RewriteParseUtilities`, those suites must be run.

## thoenissen/Reihitsu#2092

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptPairsAlongAnElseIfChainAreAnalyzedInLinearTime` (`elseif`, 500 → 4000 arms, 0) | FC-046 | ratio cost helper | fail (53.5) |
| `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` (nested `if` without braces, four kept pairs per condition, 250 → 2000, 0) | FC-046 | ratio cost helper | fail (46.8) |
| `KeptPairsInNestedArgumentListsAreAnalyzedInLinearTime` (`F((a + b) * c ×4, F(…))`, 200 → 1600, 0) | FC-046 | ratio cost helper | fail (42.0) |
| `KeptPairsInNestedLambdaBlockBodiesAreAnalyzedInLinearTime` (`G(… ×4, () => { … })`, 200 → 1600, 0) | FC-046 | ratio cost helper | fail (68.3) |
| `KeptPairsInNestedBracketedArgumentListsAreAnalyzedInLinearTime` (`x[… ×4, x[…]]`, 200 → 1600, 0) | FC-046 | ratio cost helper | fail (43.7) |
| `KeptPairsInNestedInitializersAreAnalyzedInLinearTime` (`new object[] { … ×4, new object[] { … } }`, 250 → 2000, 0) | FC-046 | ratio cost helper | fail (55.8) |
| `KeptPairsInNestedTuplesAreAnalyzedInLinearTime` (`(… ×4, (…))`, 200 → 1600, 0) | FC-046 | ratio cost helper | fail (46.7) |
| `KeptPairsInNestedArgumentListsWithJoiningOperatorsAreAnalyzedInLinearTime` (`nestops`, 200 → 1600, 0) | FC-046 | ratio cost helper | fail (49.5) |

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Every link kind of the skeptic's list (span holders `if`/`else if`/lambda block, argument list, bracketed argument list, initializer braces, tuple) nested, plus `nestops` | LF | analyzer | reproduced, every cell | ratio 42.0–68.3, expected ≤ 20 |

### Not covered, and why
- The **small-input cell** is each test's base size. The RH3002 suite pins the small-input diagnostics.
- **Deeper nesting:** 2000 levels of nested argument lists, tuples, element accesses, or lambdas do not parse (the helper asserts "must parse without a syntax error"). 1600 is the largest round size used. FC-046 asks for the deep end to stay parseable.
- **Failure classes:** as for #2077. The change must keep the set of pairs the between-operators check returns, which every count assertion and `RH3002…BetweenOperatorsTests` / `…TypeArgumentListSpanTests` pin.

## thoenissen/Reihitsu#2093

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParenthesesAroundContinuingTupleElementBeforeBareClosingElementAreNotReported` (spec line `u`) | RH3002-004 | `Verify(source)` | pass |
| `ParenthesesAroundContinuingTupleElementBeforeParenthesizedClosingElementAreReportedAndFixed` (spec line `v`) | RH3002-004 | `Verify(source, fixedSource, …)` | pass |
| `ParenthesesAroundContinuingArgumentAfterOutOpeningArgumentAreNotReported` (`M(out G < A, (E), B > c)`) | RH3002-004 | `Verify(source)`, compiler diagnostics off | pass |
| `ParenthesesAroundContinuingArgumentAfterOutOpeningArgumentBeforeParenthesizedClosingArgumentAreReportedAndFixed` (`(E)` reported when the closing argument is `(B > c)`) | RH3002-004 | `Verify(source, fixedSource, …)`, compiler diagnostics off | pass |
| `ParenthesesAroundContinuingArgumentAfterIsOpeningArgumentAreNotReported` (`M(x is G < A, (E), B > c)`) | RH3002-004 | `Verify(source)`, compiler diagnostics off | pass |
| `ParenthesesAroundContinuingArgumentAfterIsOpeningArgumentBeforeParenthesizedClosingArgumentAreReportedAndFixed` | RH3002-004 | `Verify(source, fixedSource, …)`, compiler diagnostics off | pass |
| existing `ParenthesesAroundOpeningTupleElementBeforeClosingElementEndingInIdentifierKeepTheClosingPair` (spec line `t`), tag added | RH3002-004 | unchanged | pass |
| existing `ParenthesesAroundClosingTupleElementAfterBareOpeningElementAreNotReported`, tag added | RH3002-004 | unchanged | pass |
| existing `ParenthesesAroundClosingArgumentEndingInIdentifierAreReportedAndFixed` (spec line `M`), tag added | RH3002-004 | unchanged | pass |

The six new tests are in `RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests.cs`, whose class summary was extended. They did not fit into `…AmbiguousShapeTests`, which then exceeds RH2111's 3000-line limit. The three tag additions are in `…AmbiguousShapeTests.cs`, with no other change. These tests pin existing behavior that the code part of #2093 (decision 7) must keep. They pass on the unchanged code, as the bug-fix lane requires for a test that pins behavior.

### Scenarios (bug fix)
_N/A_ — the issue reports no wrong output; the code part removes a duplicated decision.

### Not covered, and why
- **Joining-follower cells** (`(`, `[`, `&`, `^`) for opening, continuing, and closing pairs in argument, bracketed, attribute, and tuple lists already have tests (coverage first). The skeptic names them under *Breaking inputs*, and `ParenthesesAroundMiddleArgumentBeforeClosingArgumentWithBinaryRightOperandStay` (`…AmbiguousShapeTests.cs`) holds `M3((G < A), (C), (B > (A + 1)))` for the continuing pair with a `(` follower. `OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed` pins the `-` follower.
- **The identifier follower in a bracketed or attribute argument list:** no declaration can follow there in code people write (`x[out G<A, E, B> c]` is not valid C#), so no caller reaches it.
- **Spec example text change** for `F(a < (b), (c > (d + 1)))` / `[A(G < (X), (B > (Y + 1)))]`: prose only. The existing tests pin the code block.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"
```

The cost tests print their measured times through `TestContext` when they fail. A passing test does not print them.

## Follow-up candidates

- Roslyn's parser takes time quadratic in the length of an `identifier < identifier < …` chain (2.5 / 153 / 646 ms at 500 / 4000 / 8000 operands). RH3002's analysis of one pair in such a member costs a constant multiple of about 18–19 of that parse. This is outside the rule's control and only a note for the auditor's FC-046 check of `ltparsepair`. It is not an issue to file.

## Whole run

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"` on the tree with these tests: 474 total, 457 passed, and the 17 failing cost tests listed above (2 m 35 s). Every other RH3002 test passed, the nine #2093 tests and the two linear cost controls included.
- `scripts/format.sh` ran over the three changed test files and changed nothing further.
- No production code was touched.

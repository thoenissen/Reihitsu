Role: test implementer
Commit: fd9c0ac91be26f882431a7a625f7188812f63a86
Verdict: #1603: reproduced; #877: tests written

My prompt carried no intended fix or suspected cause. The decisions in `00-lead.md` narrow the goals, and I wrote the tests against those narrowed goals and against the unchanged requirements RH3002-001, -004, -006, and SHARED-DIAG-001.

Test files:

- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests.cs` is a new class (`BatchCodeFixTestsBase`). I put these tests in a new class because adding them to `…AmbiguousShapeTests` pushed that type past RH2111's 3000-line limit.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` gets one deep-chain test and the change to the bound helper.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests.cs` gets the generated-code tests.
- `tests/Reihitsu.Core.Test/RewriteParseUtilitiesTests.cs` gets the deep-member tests.

## thoenissen/Reihitsu#1603

### Tests

Class abbreviations: `DR` = `…DeclarationReadingTests`, `AS` = `…AmbiguousShapeTests`, `Core` = `RewriteParseUtilitiesTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DR.ParenthesesAroundAwaitOperandInFirstForInitializerAreNotReported` (reproduction) | RH3002-004; FC-044 | `Verify(source)` | fail: 1 diagnostic at (7,20)-(7,26), 0 expected |
| `DR.ParenthesesAroundAwaitOperandInFirstForInitializerAreNotReportedWithCarriageReturnLineFeed` | RH3002-004; FC-033 | `Verify(NormalizeToCarriageReturnLineFeed(…))` | fail: same |
| `DR.ParenthesesAroundAwaitedFieldInFirstForInitializerAreNotReported` (`for (await (_task); ; )`) | RH3002-004; FC-016 | `Verify` | fail: 1 diagnostic, 0 expected |
| `DR.ParenthesesAroundAwaitOperandBehindCommentInFirstForInitializerAreNotReported` (`for (await /* c */ (task); ; )`) | RH3002-004; FC-033 (omitted trivia) | `Verify` | fail: 1 diagnostic, 0 expected |
| `DR.ParenthesesAroundReceiverOfAwaitedInvocationInFirstForInitializerAreNotReported` (`for (await (task).ConfigureAwait(false); ; )`) | RH3002-004; FC-016 | `Verify` | fail: 1 diagnostic, 0 expected |
| `DR.NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair` (`for (await ({\|#0:(task)\|}); ; )` → `for (await (task); ; )`) | RH3002-004, RH3002-006; FC-008, FC-027 (one level deeper) | `Verify(src, fixed, …)` | fail: 2 diagnostics, inner (7,21)-(7,27) and outer (7,20)-(7,28); 1 expected |
| `DR.ParenthesesAroundAwaitOperandInFirstForInitializerStayWhenOtherPairsAreFixed` (Fix All with `_i = (1); _j = (2);` in the loop body) | RH3002-004; FC-008 | `Verify(src, fixed, 2 diagnostics)` | fail: 3 diagnostics, 2 expected |
| `DR.ParenthesesAroundConditionalOutArgumentAreNotReported` (`M(out (_a ? _f : 1))`, `CompilerDiagnostics.None`) | RH3002-004 | `Verify` | fail: 1 diagnostic at (10,15)-(10,28), 0 expected |
| `DR.ParenthesesAroundAwaitOperandInUsingResourceAreReportedAndFixed` | RH3002-001; FC-003 (other side) | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundAwaitOperandInSecondForInitializerAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundAwaitOperandInForIncrementorAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundAwaitOperandInFirstTupleElementAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundAwaitOperandInSecondTupleElementAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundAwaitOperandInLambdaBodyAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR.ParenthesesAroundRefConditionalOutArgumentAreReportedAndFixed` | RH3002-001; FC-003 | `Verify(src, fixed, …)` | pass |
| `DR` Fix All scenario (`for (_i = 1, await {\|#0:(plain)\|}; ; await {\|#1:(plain)\|})`) | FC-008 | `GetFixAllScenario` | pass |
| `AS.ParenthesesInMemberWithDeepBinaryChainAreReported` (100000-term `a + a + …` chain, then `return (s);`, count 1) | none (crash guard on the analyzer path) | `AssertAnalyzedWithinBoundAsync` | pass |
| `Core.ParsesAsWrittenReturnsTrueForRewriteInMemberWithDeepBinaryChain` (reproduction of (c)) | none | direct call | fail: `Stack overflow.`, `HaveSameTokensAndStructure` repeated 29063 times ← `ParsesAsWritten`; the test host aborts |
| `Core.ParsesAsWrittenReturnsFalseForRewriteThatReadsAsGenericNameInMemberWithDeepBinaryChain` | none; FC-003 (false side) | direct call | fail: same overflow |
| `Core.ParsesAsWrittenReturnsTrueForRewriteInMemberWithDeepElseIfChain` (100000 branches) | none | direct call | fail: same overflow |

**Warning (c):** until `HaveSameTokensAndStructure` is bounded, each of the three `Core…Deep…` tests kills the Core test host. Any Core run that includes them aborts with `Test Run Aborted`, and the other tests of that run go unreported. The other 14 `RewriteParseUtilitiesTests` pass (`Name!~Deep`).

**Expected value I settled on, for the lead to confirm.** In `NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair`, the inner pair is reported and the outer stays. No requirement names this exact case. I read the general clause of RH3002-006's second bullet ("any other expression that needs a pair where the outermost pair stands … every pair but the outermost is reported") as deciding it, because the operand of `await` in the first `for` initializer needs a pair (RH3002-004). The fixed text is `for (await (task); ; )` whichever pair is chosen. Only the diagnostic location depends on this reading. Observation: removing either pair alone leaves `await (task)`, which parses as written. Removing both gives `await task`, which reads as a declaration.

### Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `for (await (task); ; )` | LF | analyzer | reproduced | 1 RH3002 vs none |
| same | CRLF | analyzer | reproduced | 1 RH3002 vs none |
| same | LF | code-fix path | covered by the analyzer test: no diagnostic means no fix | the skeptic observed `invalid-result` with `scripts/apply-fix.sh RH3002`; I did not re-run it |
| same | — | formatter (counterpart) | not involved | RH3002 is not a formatter rule, and the formatter has no unnecessary-parentheses phase |
| sibling: field operand, comment in front of `(`, receiver inside the operand, one nesting level deeper | LF | analyzer + fix | reproduced | see table above |
| `M(out (_a ? _f : 1))` | LF | analyzer | reproduced | 1 RH3002 vs none |
| 100000-term chain / 100000-branch `else if`, `ParsesAsWritten` direct | n/a | Core | reproduced | stack overflow vs an answer |

### Not covered, and why

- `await (task);` at statement start: pinned by `…AnalyzerTests.AwaitWithoutSpaceBeforeParenthesesKeepsTheTokensSeparate`.
- Spacing of the replacement text (`return(value)`, `throw(…)`, `await(…)`, `ref(…)`), which a veto that re-parses the wrong text would break (decision 2): pinned by `…AnalyzerTests.ReturnWithoutSpaceBeforeParenthesesKeepsTheTokensSeparate`, `ThrowStatement…`, `ThrowExpression…`, `AwaitWithoutSpaceBefore…`, `AwaitWithoutSpaceAfter…`, and `RefArgumentWithoutSpace…`.
- Pairs inside a directive (`#if ((A))`), which a veto has to re-parse inside structured trivia: pinned by `…AnalyzerTests.ParenthesesInIfConditionInFrontOfClassWithPrimaryConstructorAreReportedOnce` and `…InFrontOfClosingBraceOfClassWithPrimaryConstructorAreReportedOnce`.
- A comment or conditional directive inside the pair (RH3002-009/-010: still reported, fix withheld): pinned by the tests tagged RH3002-009 and RH3002-010 in `…AnalyzerTests`, for example `VerifyConditionalDirectiveInsideReturnedParenthesesIsReportedWithoutCodeFix`.
- The pair of two joining arguments (RH3002-004 example): pinned by `AS.ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair` and `AS.ParenthesesAroundArgumentsJoiningIntoGenericInvocationKeepTheClosingPair`.
- `out` argument `M(out await (x))`: does not compile, and the skeptic marked it n/a. Not written.
- An RH3001/RH3005/RH3101/RH3105/RH3201 code-fix test on a deep member: no new test. These fixes reach the bounded function through one call site, `rg "RewriteParseUtilities.ParsesAsWritten" src` (five code-fix files, shared symbol `Reihitsu.Core.RewriteParseUtilities.ParsesAsWritten`). The Core tests and the RH3002 analyzer test cover it. A verifier test with a 100000-term member would also run the formatter and the compiler on it, and could fail on their own stack guards (`scripts/format.sh` reports `Insufficient stack` on the 20000-term file, per the skeptic).
- `TokenSeparationUtilities.WouldMergeIntoOneToken`: decision 5 keeps it unchanged. Its tests stay as they are.
- Failure classes that do not apply:
  - FC-004/FC-019/FC-020/FC-021 (trivia in a gap): the fix's rewrite is unchanged, and RH3002-008/-009 are pinned.
  - FC-006/FC-022–FC-026, FC-036: no new rewrite.
  - FC-009: a withheld diagnostic offers no fix.
  - FC-010–FC-014, FC-028, FC-029: no formatter change.
  - FC-018: not a naming fix.
  - FC-038–FC-043: no unsupported shape.
  - FC-030: the fix does not format.
  - FC-031: production comments are the implementer's.
  - FC-037: no text-only change.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.RewriteParseUtilitiesTests.ParsesAsWrittenReturnsTrueForRewriteInMemberWithDeepBinaryChain"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.RewriteParseUtilitiesTests.ParsesAsWrittenReturnsFalseForRewriteThatReadsAsGenericNameInMemberWithDeepBinaryChain"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.RewriteParseUtilitiesTests.ParsesAsWrittenReturnsTrueForRewriteInMemberWithDeepElseIfChain"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.RewriteParseUtilitiesTests"
```

Current results:

- The RH3002 filter: 8 failed, 273 passed. The 8 failures are the not-reported tests listed above, each with an extra RH3002 diagnostic.
- Each `Deep` Core test: aborts the host with a stack overflow.
- `RewriteParseUtilitiesTests&Name!~Deep`: 14 passed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#877

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Item 1: the #1603 tests above | as listed there | | |
| `…AnalyzerTests.ParenthesesInTypeMarkedWithGeneratedCodeAttributeAreNotReported` (a `[GeneratedCode]` type with `return (value);` next to an unmarked type with the same pair, which is reported) | SHARED-DIAG-001 | `Verify(source, 1 diagnostic)` | pass |
| `…AnalyzerTests.ParenthesesInFileWithAutoGeneratedHeaderAreNotReported` | SHARED-DIAG-001 | `Verify(source)` | pass |
| `…AnalyzerTests.ParenthesesInFileWithGeneratedFileNameAreNotReported` (`Test.g.cs`) | SHARED-DIAG-001 | `Verify(source, onConfigure)` | pass |
| `AS.AssertAnalyzedWithinBoundAsync` (item 3, test helper) | none (test tooling) | — | changed. The helper now runs the analysis on a `CancellationTokenSource` linked to `TestContext.CancellationToken` and calls `CancelAsync()` when the 30-second bound wins. Its summary states the limit: cancellation is observed between analyzer callbacks, not inside one. The four tests that use it pass |

Why the generated-code tests: decision 7 moves RH3002 to one callback per tree. The shared test `Shared/GeneratedCodeTests.cs` runs only through RH1003, a node-action rule. No RH3002 test pinned SHARED-DIAG-001 for a `[GeneratedCode]`-attributed type, an `<auto-generated>` header, or a `.g.cs` name. These tests pass on the unchanged code and must keep passing after the move.

### Scenarios (bug fix)

Item 2 is a cost issue with no wrong output to reproduce. The skeptic measured it, at ×7.5–8.4 per doubling of depth. Items 3 and 4 are test hygiene. I wrote no reproduction for #877. Item 1 is reproduced under #1603.

### Not covered, and why

- Item 2, decision preservation under the moved cache: pinned by
  - `AS.DeeplyNestedRelationalTupleElementsAreAnalyzedWithoutRepeatingDecisions`, `…OutArgumentIsAnalyzed…`, `…AssignmentTargetIsAnalyzed…` (count 40 each);
  - the two directive `…ReportedOnce` tests (structured trivia, repeated runs);
  - the RH3002-006 tests the skeptic lists (`…ReceiverTests.NestedPairsKeepOnePairAroundCastLambdaAndBinaryReceiver`, `…ReceiverTests.NestedParenthesesAroundBinaryExpressionInMemberAccessChainKeepTheNecessaryPair`, `…AssignmentTargetTests.NestedParenthesesAroundRefConditionalAssignmentTargetKeepTheNecessaryPair`, `…AnalyzerTests.NestedParenthesesAroundConditionalInThrowExpressionKeepTheNecessaryPair`);
  - `AS.ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair`.

  No new test. A speed assertion, for example depth 160 under a tighter bound, is a wall-clock check that only shows the speed-up and would be flaky under CI load (FC-017). I did not write one.
- Item 3: no test exercises the cancellation path. It only runs after a regression has already failed the bound.
- Item 4: dropped by decision 9. No fixture was edited.
- Concurrency (`EnableConcurrentExecution`): decision 7 chooses a local map per callback, with no shared state. No test can observe a race deterministically.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests.ParenthesesIn"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.Deep"
```

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` was run over the four test files.
- `scripts/test.sh --project architecture`: 281 passed.
- No production file was touched.

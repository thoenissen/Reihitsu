Role: test implementer
Commit: bc293f4
Verdict: tests written

Repair round 1: tests for audit 10 findings 1 and 2, as `sdd/specs/analyzer/RH3002.md` states them after a22e307 (RH3002-004 `using` resource paragraph and example; RH3002-013 and RH3002-014 stack-depth paragraphs, decisions 12, 13, 15). My prompt said a test for finding 1 is expected to fail on the current code. I took that as a statement about the spec and the code, not as a hoped-for result, and derived every expected value from the spec text.

## Tests

New file `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests.cs` (finding 1). Each input puts the expression as the leftmost operand of `expr + a + a + …` with 20 000 operands, so the pair is at the deep end. The helper `AssertReportedPairsAsync` runs the analyzer through `CompilationWithAnalyzers` and asserts the exact source text of each reported span in document order and no other diagnostic (an AD0001 fails it), with a 60 s bound against a hang.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PairAroundAWithInvocationAsAnElementIsNotReportedInADeepStatement` (`F([(with(5))])`) | RH3002-013 | `AssertReportedPairsAsync` | fails: `(with(5))` reported |
| `PairAroundARangeWithoutLeftOperandAsAnElementIsNotReportedInADeepStatement` (`F([(..a)])`) | RH3002-013 | `AssertReportedPairsAsync` | fails: `(..a)` reported |
| `PairAroundAWithInvocationAsTheReceiverAtTheStartOfAnElementIsNotReportedInADeepStatement` (`F([(with(5)).ToString()])`) | RH3002-013 | `AssertReportedPairsAsync` | fails: `(with(5))` reported |
| `PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent` (`[(a), (a + b), (a).ToString()]`) | RH3002-013 | `AssertReportedPairsAsync` | fails: all three reported |
| `PairThatDoesNotStartAnElementIsReportedInADeepStatement` (`[F((a)), 1 + (b), ((a))]`: expects `(a)`, `(b)`, inner `(a)`) | RH3002-013, RH3002-001, RH3002-002 | `AssertReportedPairsAsync` | fails: the outer `((a))`, whose `(` starts the element, is reported too |
| `PairInFrontOfIntoAroundContentEndingInAQueryIsNotReportedInADeepStatement` (`select (from q in ys select q) into`, `select (f = y => from q in ys select q) into`) | RH3002-014 | `AssertReportedPairsAsync` | fails: both reported |
| `PairInFrontOfIntoIsNotReportedInADeepStatementWhateverItsContent` (`select (p + 1) into`, `join … equals (q) into`) | RH3002-014 | `AssertReportedPairsAsync` | fails: both reported |
| `PairInAQueryClauseThatNoIntoFollowsIsReportedInADeepStatement` (`where (p > 0) select (p + 1)`, both reported) | RH3002-014, RH3002-001 | `AssertReportedPairsAsync` | passes |
| `PairsAtTheStartOfAnElementAndInFrontOfIntoAreReportedInAShallowStatement` (same pairs, chain of 2: `(a)`, `(a + b)`, `(p + 1)`, `(q)` reported) | RH3002-001, RH3002-013, RH3002-014 | `AssertReportedPairsAsync` | passes |

Added to `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests.cs` (finding 2):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParenthesesOpeningAUsingResourceShapedLikeAPointerDeclarationAreNotReported` (the new RH3002-004 example, verbatim, input and output) | RH3002-004 | `Verify(source, fixed)` | passes |
| `ParenthesesOpeningAUsingResourceShapedLikeADeclarationAreNotReportedWhateverFollowsTheName` (`using ((a * b + c))`, `using ((a < b > c))`, both compiling with user-defined operators) | RH3002-004 | `Verify(source)` | passes |

Watched failures: the seven failing tests fail on their assertion, with the kept pairs listed as reported. None fails on a compile error, an AD0001, or the time bound. All other RH3002 tests pass: 521 passed, 7 failed, of 528. Architecture tests: 282 passed.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **Existing tests whose output changes:** none. Decision 12 does not take the auditor's wider refusal, so `ParenthesesAtDeepEndOfBinaryChainAreReported` and its siblings in `…AmbiguousShapeTests` keep their expected reports. Their pairs are arguments or chain operands, not element starts or pairs before `into`. Checked with `rg "Enumerable.Repeat|Enumerable.Range"` over the RH3002 test files.
- **The `into` cost tests in `…AnalysisCostTests`** (sizes 100 and 800) stay as they are. I probed whether depth 800 is already deep enough for the re-parse to be refused, which would make the stack-depth paragraph apply. The probe put `F([(with(5))])` 800 nested `(a + …)` levels inside `select (…) into`. `(with(5))` was not reported, so the re-parse still ran at that depth. `PairInFrontOfIntoAroundAQueryClosedByNestedKeptPairsIsReportedInLinearTime` (expects 1) therefore stays decided by the first paragraph of RH3002-014. I removed the probe.
- **Normal-depth side of the `using` shape:** pinned by the RH3002-004 example test itself (`(a + b)` and the inner `(b)` reported). `using ((A * B) = 5)` in `…AmbiguousShapeTests` already pins the assignment form.
- **Line endings, comments, and directives in the gap:** RH3002 is not a layout rule. Neither repair changes the fix path (`CreateReplacement` / `IsFixable`, per audit 10). The existing D/O cells cover it.
- **Code-fix path for the deep statements:** the analyzer reports nothing there once the pairs are kept, so there is nothing to fix. Decision 14 dropped the "Insufficient stack" abort of the code-fix run.
- **Multiple `*` tokens and aliased names in the `using` shape:** `a * * b` needs pointers in unsafe code, and an aliased name in a user-defined-operator expression is the same token-shape arm. The spec names them, but the guard's one token walk is shared. These are rare cells, not added.
- **Failure classes:** FC-001 and FC-044 are the finding-1 cells above. FC-003: both sides of each condition are covered (deep versus shallow, element start versus not, `into` versus another clause, the `using` shape versus another shape). FC-017: exact span lists, not counts. The formatter, rename, trivia, and unsupported-shape classes cannot reach the change, because only the analyzer's keep decision changes.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests.ParenthesesOpeningAUsing"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
```

## Follow-up candidates

_None._

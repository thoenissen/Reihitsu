Role: test implementer
Commit: 30174eb
Verdict: tests written

Lane tests, existing behavior: every test passes on the unchanged production code. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs` unless noted. Each analyzer test runs as `DataRow("\n")` and `DataRow("\r\n")` through `ConvertEndOfLine`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyOperatorThatDoesNotStartItsLineIsReported` (updated: the RH5308-001 example as changed — `x`, `y`, `z`, `w`, `v`, `u`, `t`, signature `int M(bool a, bool b)`; LF and CRLF rows added) | RH5308-001, RH5308-003 | `Verify(source)` | pass: `x` on `?`, `y` on `:`, `u` on its nested `?`; `z`, `w`, `v`, `t` not reported |
| `VerifyOneLineConditionalWithAConditionalInBothBranchesIsNotReported` (`a ? b ? 1 : 2 : c ? 3 : 4`) | RH5308-001; FC-027 (Nesting) | `Verify(source)` | pass, no diagnostic |
| `VerifyOneLineConditionalWithAConditionalTwoLevelsDeepIsNotReported` (`a ? 1 : b ? 2 : c ? 3 : 4`) | RH5308-001; FC-027 (one level deeper) | `Verify(source)` | pass, no diagnostic |
| `VerifyOneLineConditionalWithACommentInItsNestedConditionalIsNotReported` (`a ? 1 : b ? /* c */ 2 : 3`) | RH5308-001; FC-019 (comment in a gap) | `Verify(source)` | pass, no diagnostic |
| `VerifyOneLineConditionalInTheTrueBranchOfAWrappedConditionalIsReported` (skeptic's `utrue`) | RH5308-001, RH5308-003; FC-002, FC-003 (the "is itself a branch" side) | `Verify(source)` | pass, diagnostic on the nested `?` |
| `VerifyOneLineConditionalInAnArgumentInABranchOfAWrappedConditionalIsNotReported` (skeptic's `argwrapped`) | RH5308-001; FC-002, FC-003 (the "only lies inside a branch" side) | `Verify(source)` | pass, no diagnostic |
| `VerifyOneLineConditionalInALambdaBodyInABranchOfAWrappedConditionalIsNotReported` (skeptic's `lambdawrapped`) | RH5308-001; FC-002, FC-003 | `Verify(source)` | pass, no diagnostic |
| `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyFormatterTests.cs` `VerifyFormatterSpreadsUnreportedOneLineConditionalWithANestedConditional` (`w` and `v`) | RH5308-001, FMT-BREAK-018; FC-013 / SHARED-DIAG-010 (P11 side) | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource)` | pass: input not reported, formatter spreads both one branch per line, output not reported, second pass stable, LF and CRLF |

Teeth: removing the markup of `u` and of the `utrue` nested `?` made both reported-side tests fail under LF and CRLF (4 failures); restored.

## Scenarios (bug fix)

_N/A._ Existing behavior written down; no reproduction.

## Not covered, and why

- `paren1` (`a ? 1 : (b ? 2 : 3)`, outer on one line): no new test. The outer conditional returns at the `IsSingleLine` check before anything looks at its branches, the same path `w`/`v`/`z` pin; the parenthesized side of the branch boundary is pinned by `t` in the spec-example test.
- Parent axis of *Parents of the handled node* for an outermost one-line conditional: one test suffices. `rg "IsSingleLine|Parent is ConditionalExpressionSyntax" src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs` finds one call site each in `OnConditionalExpression`; neither reads any parent kind except `ConditionalExpressionSyntax`. `return` parent is pinned by `VerifySingleLineConditionalIsNotReported`; equals-value clause by the spec-example test; argument / lambda body by the new tests.
- Directive in a gap (FC-019/FC-020): a directive needs a line of its own, so a conditional holding one is never on one line and the case leaves the decision under test; the directive case of a wrapped conditional is pinned by `NoFixIsOfferedForADirectiveBehindTheQuestionMark`.
- Code fix, Fix All, convergence (FC-007, FC-008): not involved — no outermost one-line conditional is reported, so no fix is offered; the `utrue` / `u` fix path is the stair layout already pinned by `VerifyFixLaysOutConditionalAsStair` (nested one-line conditional in the false branch) and `VerifyNestedConditionalStairIsDetectedAndFixed`.
- Formatter phase output of a one-line nested conditional (FMT-BREAK-018 statement unchanged; only its `Why:` changed): pinned by `ConditionalOperatorSpacingTests.NestedConditionalsAreSpaced` (`b?c?1:2:3` spread, `b?(c?1:2):3` kept on one line); the new parity test adds the analyzer side.
- Existing tests asserting a changed output: none — the run changes no output. `rg` for `nested in`/one-line nested shapes in RH5308 tests found only `VerifyOperatorThatDoesNotStartItsLineIsReported` (updated) and `NoFixIsOfferedWhenTheConditionalHoldsAConditionalWithACommentBehindItsOperatorInABranch` / `VerifyFixAllCorrectsAReportedConditionalInsideABranchOfAReportedConditionalInOneApplication`, which agree with the revised wording and are left as they are.
- Unsupported-shape, naming, trivia-ownership, removed-token, elastic-trivia, and position-pick matrices: no condition met (no shape declared unsupported, no rename, no token removed or built, no element picked by position).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5308ConditionalExpressionsShouldBeFormattedCorrectly"
scripts/test.sh --project architecture
```

Both green on this head (analyzer: 56 passed; architecture: 282 passed).

## Follow-up candidates

_None._

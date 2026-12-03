Role: test implementer
Commit: (this commit; tests written against spec commit 8934b1e, head 32319bb)
Verdict: tests written

Decision 13 / 15 in `00-lead.md`: the RH3002-004 second paragraph now states the span of a `<` and a `>` by tokens. Expected values come from the RH3002-004 text, its three changed example blocks, and the change doc's receiver example only. My prompt carried no intended fix or hoped-for verdict.

New class `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListSpanTests.cs` (1003 lines, `BatchCodeFixTestsBase`). The join class grew to 2119 lines (3000-line limit); every member stays below the 120-line RH2008 test limit (the reported spec example's iteration setup is written on one line for that).

Every `Verify(source, fixedSource, …)` test also runs Fix All (document, project, solution), so each reported test is a Fix All test across its diagnostics in one document.

Result on head 32319bb, all RH3002 tests: 412, 15 fail, 397 pass. Every failure is a count mismatch from extra RH3002 diagnostics on pairs the span refuses (2 per member line; receivers 8; over-refusal example 4; Fix All 17 instead of 3; Fix All scenario 4 instead of 2; join spec example 14 = F1 to F7). No compile error, no harness error (`grep -c "error CS"` = 0).

## Tests

New class unless marked (J = `RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests`, changed).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| OperandsOfLessThanAndGreaterThanInOneCollectionExpressionAreNotReported (F1) | RH3002-004; FC-044 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInACollectionExpressionArgumentAreNotReported (F2) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanAfterASpreadElementAreNotReported (F3) | RH3002-004 | `Verify(source)` | fails now |
| LeftOperandOfLessThanBeforeGreaterThanInOneCollectionExpressionIsNotReported (F4) | RH3002-004 | `Verify(source)` | fails now |
| ReceiversStartingOperandsOfLessThanAndGreaterThanInOneCollectionExpressionAreNotReported (F5) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneOrderByClauseAreNotReported (F6) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneArraySizeAreNotReported (F7, class `I`) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInOneCollectionInitializerAreNotReported (holds) | RH3002-004 | `Verify(source)` | passes |
| OperandOfLessThanInALambdaBodyAndOfGreaterThanInTheSameArgumentListAreNotReported (holds) | RH3002-004 | `Verify(source)` | passes |
| OperandsOfLessThanAndGreaterThanJoinedByConditionalAndAreNotReported (over-refusal, `&&`) | RH3002-004 | `Verify(source)` | passes (head already refuses) |
| OperandsOfLessThanAndGreaterThanInTwoDeclaratorsOfOneDeclarationAreNotReported (over-refusal, `=`) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanAndGreaterThanInTwoArmsOfOneSwitchExpressionAreNotReported (over-refusal, `=>`, arms on several lines; FC-027) | RH3002-004 | `Verify(source)` | fails now |
| OperandsOfLessThanInAWhenClauseAndOfGreaterThanInTheArmAreNotReported (`when` and arm of one switch expression) | RH3002-004 | `Verify(source)` | fails now |
| ReceiversStartingOperandsOfLessThanAndGreaterThanInOneSpanAreNotReported (change doc's receiver example: collection, `orderby`, `if`, declarators, switch arms) | RH3002-004 | `Verify(source)` | fails now (8) |
| PairsOfOneSpanSeparatedByOtherOperatorsAreNotReported (spec over-refusal example, verbatim) | RH3002-004 | `Verify(source)` | fails now (4) |
| FixAllKeepsPairsOfOneSpanInCollectionsQueriesAndArraySizes (F1 to F7, initializer, lambda body, next to 3 reportable pairs) | RH3002-004; FC-008, FC-044 | `Verify` + Fix All | fails now (17 instead of 3) |
| OperandsOfLessThanAndRightShiftAreReportedAndFixed (`>>`) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInTwoBranchesOfOneIfStatementAreReportedAndFixed (condition 1: two statements, no braces) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInTwoAccessorsOfOnePropertyAreReportedAndFixed (condition 1 alone: same accessor-list braces, different accessors) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInTwoFieldDeclarationsAreReportedAndFixed (condition 1 alone: same class braces, different members) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInDifferentBracketPairsOfOneStatementAreReportedAndFixed (condition 2 alone: `K2([a < (b)], (c) > (d + 1))`) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| OperandsOfLessThanAndGreaterThanInTwoInterpolationsAreReportedAndFixed (condition 2: interpolation braces) | RH3002-002, RH3002-004 | `Verify` + Fix All | passes |
| ParenthesizedLambdaBodyIsReportedAndFixedWhileOperandOfGreaterThanStays (parenthesized-expression pair does not count) | RH3002-004 | `Verify` | passes |
| FixAllCorrectsEveryDiagnostic (base scenario: condition-2 pairs fixed, collection line kept) | – (base) | batch base | fails now |
| ProviderMatchesBase (inherited) | – | batch base | passes |
| J: PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported — updated to the spec's not-reported block verbatim (adds F1 to F7, initializer, lambda body) | RH3002-004 | `Verify(source)` with a nullable annotation context, as the example declares `I? z` | fails now (14) |
| J: PairsOutsideTheJoinedRangeAreReportedAndFixed — updated to the spec's reported block and fixed block verbatim (`{|RH3002:…|}` markup; adds `FI … >>`, if/else, lambda body); 15 incremental, 2 Fix All iterations | RH3002-002, RH3002-004 | `Verify` with iteration counts | passes (head already gives these results, as 19-spec-author.md found) |

Also in J: two summaries reworded from "range" to "span" (no assertion changed).

## Not covered, and why

- **Existing tests whose output changes.** The changed outputs are new refusals where `<` and a later `>` followed by `(`, `[`, `&`, `^` share a span through a list the old range did not name, a declarator, a switch arm, or a `when` clause. I searched every RH3002 test class for a binary `>` followed by one of those tokens (`grep -nE " > ?[(\[&^]"` and `"[^=>-]> ?[(\[&^]"`, plus `>` at line end) outside the join class: 11 lines, all argument-list shapes whose `>` left operand is not a parenthesized operand, or already refused on the head (GR line 381). None asserts a report the new span refuses. Outside the two verbatim tests above, no existing test was changed. The full RH3002 run confirms it: only the new and the two updated tests fail.
- **Token behind `>` (`[`, `&`, `^`) per new span shape.** The token set is unchanged by this paragraph; the join class's `^`, `[`, `&` tests pin it, and the span decision is separate from it.
- **CRLF.** A reporting condition; the fix is unchanged and RH3002 is not a layout rule. The existing `VerifyEachCodeFixWithEndOfLine` tests cover the fix's line endings.
- **"Neither stands in one" (no bracket pair around either operator).** Only top-level statements reach it, which need a console output kind in the test project. Each member of a type stands inside the type's braces.
- **Attribute as the span holder.** An attribute's expressions always stand inside its argument list's parentheses (19-spec-author.md); the existing attribute tests in J cover it.
- **Failure classes that cannot reach the change:** FC-010 to FC-014, FC-028, FC-029 (no formatter); FC-038 to FC-043 (no unsupported shape); FC-018, FC-036 (no rename); FC-024, FC-025 (no member rewrite); FC-022, FC-023 (texts unchanged); FC-004, FC-005, FC-019 to FC-021 (the fix and the gap behind `>` are unchanged; J's comment, `#pragma`, line-break tests cover the gap); FC-037 (no text-only claim).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentList"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
```

`scripts/test.sh --project architecture`: 282 passed with the new class.

## Follow-up candidates

_None._ The middle-receiver safety-rail candidate in `00-lead.md` stands.

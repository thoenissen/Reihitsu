Role: test implementer
Commit: 0151174
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH3004-003, -004, -006, -009, -011 and their examples, change-doc entries 1-4 (accepted 1A-4A), and the skeptic's candidate list. They were not taken from a patched copy of the code. Before the tests ran, every expected fixed source was checked with `scripts/compile-fixture.sh` (28 of 28 compile, and the C# 9 one with `--lang-version 9`) and with `scripts/format.sh` on a copy. All expected outputs of the block and layout tests are unchanged by the formatter. The only differences were whole-document decisions outside the node the fix formats (see *Not covered*).

New file: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxModifierTests.cs` (`BatchCodeFixTestsBase`, Fix All scenario: two `static` anonymous methods passed as arguments).
Changed: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxAnalyzerTests.cs`. Its characterization test `FixOfStaticAnonymousMethodDropsTheStaticModifier` asserted the output that the change doc changes. It is renamed `FixOfStaticAnonymousMethodKeepsTheStaticModifier`, now expects `static (int x) => x`, and is tagged RH3004-003.

Run on 0151174: 30 tests fail and 194 pass in the `RH3004` filter. Every failure is "Iterative code fix application … did not match". Each diff differs only by the missing `static` and, for block bodies, by the block standing 7 columns further left (under `(` without `static`). I checked every diff. The 9 withheld-fix tests pass, as they must, because they pin guards that stay.

## Tests

All in `RH3004UseLambdaSyntaxModifierTests` unless marked *(Analyzer)*. "Fails" means it fails now and must pass after the change. "Passes" means it pins behavior that stays.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixOfStaticAnonymousMethodKeepsTheStaticModifier *(Analyzer)* | RH3004-003 | Verify | Fails (rewritten existing test) |
| SpecExampleStaticAndAsyncAreKeptInTheOrderWritten | RH3004-003, RH3004-006; FC-006 (modifier order), FC-008 (Fix All over 4) | Verify | Fails |
| FixOfAStaticAnonymousMethodInAnArgumentKeepsStatic | RH3004-003; FC-034 (issue's exact input, entry 1) | Verify | Fails |
| FixOfAStaticBlockBodyAlignsTheBlockUnderTheParameterList | RH3004-003, RH3004-006 (entry 2) | VerifyCodeFixWithEndOfLine LF + AssertFormattingChangesNothing | Fails |
| FixOfAStaticBlockBodyAlignsTheBlockUnderTheParameterListWithCarriageReturnLineFeed | RH3004-003, RH3004-006 | same, CRLF | Fails |
| FixOfAStaticAsyncBlockBodyAlignsTheBlockUnderAsync | RH3004-003, RH3004-006 (entry 3) | same, LF | Fails |
| FixOfAStaticAsyncBlockBodyAlignsTheBlockUnderAsyncWithCarriageReturnLineFeed | RH3004-003, RH3004-006 | same, CRLF | Fails |
| FixOfAStaticBlockTheFormatterLaidOutKeepsItsColumn | RH3004-006 (entry 2, second input; statement shift of 0) | same, LF | Fails |
| FixOfAStaticBlockTheFormatterLaidOutKeepsItsColumnWithCarriageReturnLineFeed | RH3004-006 | same, CRLF | Fails |
| FixOfAStaticBlockOnLinesOfItsOwnInAnArgumentMovesTheBlockUnderTheParameterList | RH3004-003, RH3004-006; FC-027 (multi-line form; non-zero shift) | same, LF | Fails |
| FixKeepsStaticInAReturnAndAYieldReturnStatement | RH3004-003; FC-027 parents | Verify | Fails |
| FixKeepsStaticInAnArrowExpressionClauseAndAnAssignment | RH3004-003; FC-027 | Verify | Fails |
| FixKeepsStaticInBothBranchesOfAConditionalAndInASwitchExpressionArm | RH3004-003; FC-027 | Verify | Fails |
| FixKeepsStaticInAnArrayInitializerACollectionExpressionAndAnObjectInitializer | RH3004-003; FC-027 | Verify | Fails |
| FixKeepsStaticInAParenthesizedOperandOfACast | RH3004-003; FC-027 | Verify | Fails |
| FixKeepsStaticOnAnAnonymousMethodNestedInTheExpressionBodyOfAnother | RH3004-003; FC-008, FC-026 (two `static delegate` on one line) | Verify | Fails |
| FixAllKeepsStaticOnAnAnonymousMethodNestedInTheBlockOfAnother | RH3004-003, RH3004-006; FC-008 | Verify (2 incremental, 1 Fix All iteration) | Fails |
| FixKeepsStaticWhenCompiledWithCSharp9 | FC-006 (language-version gate) | Verify + C# 9 transform | Fails |
| FixJoinsALineBreakBetweenStaticAndDelegate | RH3004-006; FC-004/FC-021 (gap with a line break) | VerifyCodeFixWithEndOfLine LF + AssertFormattingChangesNothing | Fails |
| FixJoinsALineBreakBetweenStaticAndDelegateWithCarriageReturnLineFeed | RH3004-006 | same, CRLF | Fails |
| FixJoinsALineBreakBetweenStaticAndAsync | RH3004-006 | same, LF | Fails |
| FixWritesOneSpaceBetweenStaticAndTheParameterList | RH3004-006 | Verify | Fails |
| FixKeepsACommentInFrontOfStatic | FC-004 (leading trivia), FC-030 (whole-document formatting would write `/* lead */static`; the fix keeps the space) | Verify | Fails |
| CommentBetweenStaticAndDelegateWithholdsTheFix | RH3004-004; FC-019/FC-021 | VerifyNoCodeFixIsOffered | Passes |
| DocumentationStyleCommentBetweenStaticAndDelegateWithholdsTheFix | RH3004-004; trivia `/** */` | VerifyNoCodeFixIsOffered | Passes |
| EndOfLineCommentBehindStaticWithholdsTheFix | RH3004-004; FC-021 | VerifyNoCodeFixIsOffered | Passes |
| ConditionalDirectiveWithDisabledTextBetweenStaticAndDelegateWithholdsTheFix | RH3004-004, RH3004-009; FC-005, FC-020 | VerifyNoCodeFixIsOffered | Passes |
| PragmaDirectiveBetweenStaticAndDelegateWithholdsTheFix | RH3004-004, RH3004-009; FC-020 | VerifyNoCodeFixIsOffered | Passes |
| CommentBetweenStaticAndAsyncWithholdsTheFix | RH3004-004 | VerifyNoCodeFixIsOffered | Passes |
| CommentBetweenAsyncAndStaticWithholdsTheFix | RH3004-004 | VerifyNoCodeFixIsOffered | Passes |
| CommentBetweenStaticAsyncAndDelegateWithholdsTheFix | RH3004-004 | VerifyNoCodeFixIsOffered | Passes |
| SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumn | RH3004-011 (spec example, entry 4; `second */` stays in column 53) | VerifyCodeFixWithEndOfLine LF + AssertFormattingChangesNothing | Fails |
| SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumnWithCarriageReturnLineFeed | RH3004-011 | same, CRLF | Fails |
| FixKeepsTheLaterLineOfAParameterListCommentOfAStaticAsyncAnonymousMethod | RH3004-011 (last modifier `async`) | Verify | Fails |
| FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncStaticAnonymousMethod | RH3004-011 (last modifier `static`) | Verify | Fails |
| FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentOfAStaticAnonymousMethod | RH3004-011 (`)` on a later line, in column 35 under `int`) | VerifyCodeFixWithEndOfLine LF + AssertFormattingChangesNothing | Fails |
| FixOfAStaticAnonymousMethodIsWithheldOnlyForAParameterListCommentBetweenAParameterAndALaterComma | RH3004-011; FC-043 (precheck on the lambda as built, `static` included) | Verify, fixed state with markup (`MarkupMode.Allow`) | Fails (`a` only; `b` stays withheld) |
| FixAllCorrectsEveryDiagnostic (inherited, from `GetFixAllScenario`) | FC-008 | BatchCodeFixTestsBase | Fails |

## Scenarios (bug fix)

Not applicable: behavior-change lane.

## Not covered, and why

- **Both sides of "the anonymous method was `static`"**: the side without a modifier and the `async`-only side are already pinned by `FixWritesAnExpressionBodyOnlyForASingleReturnStatement` (`a`, `b`, `c`) and `AsyncAnonymousMethodIsConvertedToAsyncLambda` in `RH3004UseLambdaSyntaxAnalyzerTests`. No new test was added for them.
- **Analyzer reporting `static delegate`**: the analyzer does not change. Every new test's `{|RH3004:delegate|}` markup pins it.
- **RH3004-008 wording** ("first token (`static`, `async`, or `delegate`)"): a clarification with no behavior change. A carrier between `static` and `delegate` is a comment or directive, which the RH3004-004/-009 gap tests above pin. Existing -008 tests pin the rest.
- **FC-043 beyond the comma cell**: registration and application build the lambda through one shared method. `rg -n "CreateLambdaExpression" src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` returns line 114 (apply) and line 566 (`FindUnsupportedSyntax(CreateLambdaExpression(...))` at registration). So the comma test covers both paths.
- **Parents (FC-027)**: equals-value, argument, return, `yield return`, arrow clause, assignment, both conditional branches, switch arm, array initializer, collection expression, object initializer, and parenthesized cast operand are covered. An interpolation parent is RH3004-010, which is independent of modifiers and covered by the existing -010 tests. A direct cast or binary operand stays withheld (RH3004-005), whatever the modifiers.
- **Nested block Fix All without `AssertFormattingChangesNothing`**: whole-document formatting inserts a blank line between the inner `};` and `b(x);`. That is a whole-document decision outside the node the fix formats. The existing non-static nested test does not assert it either.
- **FC-013 (RH5205 parity)**: the block outputs are asserted equal to the formatter's output (`AssertFormattingChangesNothing`). The skeptic checked RH5205 on the formatted `static` and `static async`/`async static` blocks (clean). No separate RH5205 test was added: the formatter does not change in this run.
- **Formatter stability (FC-010/011/012), FMT-UNSUP (FC-038 to FC-042), documentation-comment ownership, picking the last element**: no formatter phase changes and no shape is declared unsupported. An anonymous method is not a declaration, and no element is picked by position.
- **FC-018/FC-036 (renames), FC-022/023 (literals, identifiers), FC-024/025 (declaration kinds), FC-029, FC-044**: the change only adds a keyword in front of the parameter list, so none of these can reach it.
- **Tokens that touch once elastic trivia is removed**: the pairs `static async`, `async static`, and `static (` are each in a test (spec example, -011 tests). The verifier compiles every fixed state, so a joined pair fails as a compiler error.
- **C# 8**: the input already fails there with CS8400 (spec author), so no fix input exists.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxModifierTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxAnalyzerTests.FixOfStaticAnonymousMethodKeepsTheStaticModifier"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"
```

`scripts/test.sh --project architecture`: 281 passed.

## Follow-up candidates

_None._

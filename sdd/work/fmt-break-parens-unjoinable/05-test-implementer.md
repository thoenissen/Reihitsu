Role: test implementer
Commit: 2f28d81
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. The expected values come from the requirement text (FMT-BREAK-013, -017, -018, -022, -041, FMT-INDENT-020, -026, FMT-PIPE-004, -024). I recomputed each column by hand: the `?` of a conditional stands at the first token of its own condition + 4, the content of a parenthesized pattern at its `(` + 4, and the `)` under the label pattern's first token. I did not copy any block from the spec author's patched copy (FC-035). For the list cells of thoenissen/Reihitsu#2127 and the parents, I checked the layout of the parts this run does not change (list, initializer, switch arm, `when`) against the bare form's output on unchanged `main` code, measured twice to stability under `/tmp/ti1442/`, and against FMT-BREAK-013 and FMT-BREAK-022.

Each `AssertRuleResult` test runs LF and CRLF, compares the first pass, compares a second pass, and checks that no phase changes the result when run alone. So every formatter row below also covers the idempotency and CRLF cells.

## Tests

"Fails now" means the test is red on 2f28d81, and only on the difference the issue states (diffs under *Observed*). "Passes now" means the test guards behavior that must not change.

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParenthesizedNestedConditionalLayoutTests.cs` (item 17):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleABranchThatIsAConditionalInParenthesesIsANestedConditional | FMT-BREAK-018 | AssertRuleResult | fails |
| SpecExampleAConditionalInParenthesesStartsAStairOfItsOwn | FMT-INDENT-020 | AssertRuleResult | passes (clarified, today's behavior) |
| ParenthesizedConditionalInTheFalseBranchIsANestedConditional | FMT-BREAK-018 | AssertRuleResult | fails |
| ParenthesizedConditionalInABranchOfABareStairIsSpread | FMT-BREAK-018; FC-027 | AssertRuleResult | fails |
| ConditionalWhoseConditionHoldsAParenthesizedNestedConditionalIsSpread | FMT-BREAK-018; FC-027 | AssertRuleResult | fails |
| ParenthesizedConditionalInsideAParenthesizedBranchIsSpreadAtEveryLevel | FMT-BREAK-018; FC-027 | AssertRuleResult | fails |
| ParenthesizedBranchHoldingABareStairIsSpread | FMT-BREAK-018; FC-027 | AssertRuleResult | fails |
| CastNegationOrMemberAccessOfAParenthesizedConditionalIsNotANestedConditional | FMT-BREAK-018; FC-003 | AssertRuleResult (unchanged) | passes |
| ParenthesizedNestedConditionalIsSpreadInAConstructorInitializerAnExpressionBodyAPropertyInitializerAndAnAttributeArgument | FMT-BREAK-018; FC-027 parents | AssertRuleResult | fails |
| ParenthesizedNestedConditionalIsSpreadInAnArgumentALambdaBodyAnAssignmentAnIfConditionAndAYieldReturn | FMT-BREAK-018; FC-027 parents | AssertRuleResult | fails |
| ParenthesizedNestedConditionalIsSpreadInAnObjectInitializerAndAnAnonymousObject | FMT-BREAK-018; FC-027 parents | AssertRuleResult | fails |
| ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndStable | FMT-BREAK-018; FC-010 | AssertSecondPassIsStable plus line checks (tuple/array list layout unspecified, see follow-ups) | fails |
| ParenthesizedNestedConditionalIsSpreadInAWhenClauseAndASwitchExpressionArm | FMT-BREAK-018; FC-027 parents | AssertRuleResult | fails |
| ParenthesizedNestedConditionalIsSpreadInsideAnInterpolationHoleFromCSharp11 | FMT-BREAK-018; FC-006 language version | AssertRuleResult | fails |
| ParenthesizedNestedConditionalStaysOnOneLineInsideAnInterpolationHoleBeforeCSharp11 | FMT-BREAK-044; FC-003 | AssertRuleResult, C# 10 | passes |
| CommentsInFrontOfTheOperatorsOfAParenthesizedNestedConditionalStayBehindTheirTokens | FMT-BREAK-018; FC-019, FC-004 | AssertRuleResult | fails |
| CommentsInFrontOfTheOuterOperatorsKeepTheirLineWhenAParenthesizedBranchIsSpread | FMT-BREAK-018; FC-019, FC-021 (`/* */` and end-of-line `//`) | AssertRuleResult | fails |
| DirectiveInFrontOfTheOuterOperatorStaysWhenAParenthesizedBranchIsSpread | FMT-BREAK-018; FC-019, FC-020 | AssertRuleResult | fails |
| CommentsInsideTheParenthesesOfASpreadNestedConditionalAreKept | FMT-BREAK-018; FC-004 | AssertSecondPassIsStable plus line checks (spacing next to these comments unspecified) | fails |

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/NestedConditionalListLayoutTests.cs` (the thoenissen/Reihitsu#2127 class, decision 6). Each container has a bare row and a parenthesized row, with the conditional written on one line, and the expected layout must come from one pass:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ArgumentListHoldingABareNestedConditionalGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004; FC-010 | AssertRuleResult | fails |
| ArgumentListHoldingAParenthesizedNestedConditionalGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004 | AssertRuleResult | fails |
| ArgumentListWhoseArgumentHoldsABareNestedConditionalDeeperGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004; FC-027 | AssertRuleResult | fails |
| ArgumentListWhoseArgumentHoldsAParenthesizedNestedConditionalDeeperGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004; FC-027 | AssertRuleResult | fails |
| AttributeArgumentListHoldingABareNestedConditionalGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004 | AssertRuleResult | fails |
| AttributeArgumentListHoldingAParenthesizedNestedConditionalGetsOneArgumentPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004 | AssertRuleResult | fails |
| ParameterListWithABareNestedConditionalDefaultValueGetsOneParameterPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004 | AssertRuleResult | fails |
| ParameterListWithAParenthesizedNestedConditionalDefaultValueGetsOneParameterPerLineInOnePass | FMT-BREAK-013, FMT-PIPE-004 | AssertRuleResult | fails |
| ComplexElementInitializerHoldingABareNestedConditionalGetsOneElementPerLineInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |
| ComplexElementInitializerHoldingAParenthesizedNestedConditionalGetsOneElementPerLineInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |
| CollectionExpressionHoldingABareNestedConditionalGetsOneElementPerLineInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |
| SpecExampleCollectionExpressionHoldingAParenthesizedNestedConditionalGetsOneElementPerLineInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |
| CollectionExpressionWhoseOnlyElementHoldsABareNestedConditionalGetsItsElementOnALineOfItsOwnInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |
| CollectionExpressionWhoseOnlyElementHoldsAParenthesizedNestedConditionalGetsItsElementOnALineOfItsOwnInOnePass | FMT-BREAK-022, FMT-PIPE-004 | AssertRuleResult | fails |

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/CaseLabelParenthesizedPatternLayoutTests.cs` (item 18):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleOpeningParenthesisOfAPatternTheCaseLabelIntroducesStaysOnItsLine | FMT-BREAK-022 | AssertRuleResult | fails |
| SpecExampleParenthesisWrittenBelowACombinatorOfACaseLabelJoinsTheCombinator | FMT-BREAK-017 | AssertRuleResult | fails |
| ParenthesisBehindNotJoinsTheNotInACaseLabelAndKeepsItsLineBehindIsNot | FMT-BREAK-041; FC-003 | AssertRuleResult | fails |
| ParenthesizedLabelPatternFollowedByAWhenClauseKeepsItsParenthesisOnTheLabelLine | FMT-BREAK-022 | AssertRuleResult | fails |
| ParenthesizedLeftOperandOfACombinatorInACaseLabelKeepsItsParenthesisOnTheLabelLine | FMT-BREAK-022 | AssertRuleResult | fails |
| ParenthesesBehindAndAndNotInAChainOfACaseLabelJoinTheirCombinatorAndTheNot | FMT-BREAK-022 | AssertRuleResult | fails |
| PropertyPatternInsideAParenthesizedPatternOfACaseLabelIsNotIntroducedByTheLabel | FMT-BREAK-022; FC-003 | AssertRuleResult | fails |
| ParenthesizedPatternInsideTheParenthesizedPatternOfACaseLabelStartsItsOwnLine | FMT-BREAK-022; FC-003 | AssertRuleResult | fails |
| ParenthesizedPatternInAListPatternElementOfACaseLabelStartsItsOwnLine | FMT-BREAK-022; FC-003 | AssertRuleResult | passes |
| ParenthesizedPatternOfASwitchExpressionArmStartsItsOwnLine | FMT-BREAK-022; FC-003 | AssertRuleResult | passes |
| ParenthesizedLabelPatternOnOneLineStaysOnOneLine | FMT-BREAK-022; FC-003 | AssertRuleResult (unchanged) | passes |
| DelimitedCommentBetweenCaseAndTheParenthesisKeepsTheParenthesisOnTheLabelLine | FMT-BREAK-022; FC-019, FC-021 | AssertRuleResult | fails |
| CommentBehindTheOpeningParenthesisOfALabelPatternStaysBehindIt | FMT-BREAK-022; FC-021 | AssertRuleResult | fails |
| ParenthesisWrittenBelowCaseBehindAnEndOfLineCommentKeepsItsLine | FMT-BREAK-022; FC-019, FC-021 | AssertRuleResult | passes |
| ParenthesisWrittenBelowCaseBehindADirectiveKeepsItsLine | FMT-BREAK-022; FC-019, FC-020 | AssertRuleResult | passes |
| CommentBetweenNotAndAParenthesisOnTheNextLineInACaseLabelIsUnsupported | FMT-UNSUP-017; FC-038 | AssertUnsupportedFor | passes |
| CommentBetweenOrAndAParenthesisOnTheNextLineInACaseLabelIsUnsupported | FMT-UNSUP-017; FC-038 | AssertUnsupportedFor | passes |

Node-level, `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeColumnTests.cs` (FC-028; parenthesis analogs of the two existing brace tests):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| CaseLabelNotPatternTargetJoinsTheParenthesisOfItsParenthesizedPatternOntoNot | FMT-PIPE-024, FMT-BREAK-041; FC-028 | AssertFormatsTarget (`FormatNodeInDocumentAsync`, `not` pattern target, LF/CRLF, space/tab, 2 passes) and AssertRuleResult | fails |
| CaseLabelNotPatternTargetKeepsTheParenthesisWrittenBehindNot | FMT-PIPE-024, FMT-BREAK-022; FC-028 | same | fails |

Code-fix surface (analyzer tests, `[DataRow]` LF and CRLF, `VerifyCodeFixWithEndOfLine`, which checks iterative convergence and that no diagnostic is left):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202…Tests.VerifyFixSpreadsAConditionalWhoseBranchIsAConditionalInParentheses | FMT-BREAK-018; FC-028, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| RH5308…Tests.VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional | RH5308-004, FMT-BREAK-018; FC-007, FC-013 | VerifyCodeFixWithEndOfLine | fails |
| RH5205…Tests.VerifyFixKeepsTheParenthesisOfAPatternACaseLabelInTheLambdaBodyIntroduces | FMT-BREAK-022; FC-028, FC-032 | VerifyCodeFixWithEndOfLine | fails |

Existing tests changed, because the change doc or the spec diff changes the output they assert:

| Test | Requirement / failure class | Change | Expected now |
|---|---|---|---|
| PatternAnchorBehindWrapperTests.SpecExampleTypedAndParenthesizedPatternsBehindAndOrNotStandUnderTheOutermostPatternsFirstToken | FMT-INDENT-026 | `TypedAndParenthesizedExpected` now holds the updated spec example (`and (`, `or (`, `not (`) | fails |
| PatternAnchorBehindWrapperTests.PropertyPatternsWithoutAWrapperKeepTheirAnchors | FMT-INDENT-026, FMT-BREAK-022 (tag added) | was an already-formatted input with `case⏎(`; now input → expected `case (`, content at `(` + 4 | fails |
| PatternAnchorBehindWrapperTests.ParenthesizedPatternBehindNotInACaseLabelClosesUnderTheNot (renamed from `…StandsUnderTheNot`) | FMT-INDENT-026, FMT-BREAK-022 (tag added) | `case not (` | fails |
| PatternAnchorBehindWrapperTests.ParenthesizedPatternBehindAndInACaseLabelClosesUnderTheLabelPatternsFirstToken (renamed from `…StandsUnder…`) | FMT-INDENT-026, FMT-BREAK-022 (tag added) | `and (` | fails |
| PatternAnchorBehindWrapperTests.ParenthesizedPatternBehindOrInACaseLabelClosesUnderTheLabelPatternsFirstToken (renamed from `…StandsUnder…`) | FMT-INDENT-026, FMT-BREAK-022 (tag added) | `or (` | fails |
| ConditionalOperatorSpacingTests.NestedConditionalsAreSpaced | FMT-SPACE-018 | `b ? (c ? 1 : 2) : 3` is now spread. I added `var y = b?(c?1:2)+1:3`, which keeps the "inside parentheses on one line" spacing case | fails |
| LongExpressionLayoutTests.ParenthesizedChainOnOneLineIsSpreadAtEveryLevel (renamed from `…StaysOnOneLine`) | FMT-BREAK-018 (tag added) | asserted the old one-line output; now spread at every level | fails |
| RH5308…Tests.VerifyOperatorThatDoesNotStartItsLineIsReported | RH5308-001, RH5308-003 | updated to the changed RH5308-001 spec example (adds `var w = a ? (b ? 1 : 2) : 3;`, not reported) | passes |

I left these unchanged: the switch-arm, list-element, and slice analogs in `PatternAnchorBehindWrapperTests`, and `PatternChainLayoutTests.CombinatorInFrontOfAMultiLineParenthesizedPatternStartsItsLine` (an `is` expression). `DelimitedDocumentationInExpressionTests` and RH3202 `VerifyNoFixForDelimitedDocumentationBehindColonOfParenthesizedNestedConditional` still assert a refusal (FMT-UNSUP-008), which does not change. `PositionalPatternLayoutTests` (`case (1,⏎2):`) is a positional clause and does not change. `SwitchCaseBraceRewriterTests` with `case (int⏎or long)` runs the switch-case phase alone, not the line-break phase.

## Observed vs expected on 2f28d81

Every failing test fails only on the difference the change makes. I checked each failing diff (`/tmp/ti1442/diff1.txt`):
- Item 17 cells: the parenthesized conditional stays on one line (`? (b ? 1 : 2)`) where the test expects `? (b⏎? 1⏎: 2)`.
- Bare list cells: the list keeps `: 3, 4)` / `{ "a", a⏎…⏎: 3 }` / `[a⏎…⏎: 3, 4]` on the first pass, which is thoenissen/Reihitsu#2127 reproduced.
- Item 18 cells: `case⏎(`, `or⏎(`, `and not⏎(`, `case /* c */⏎(`, `case⏎( // e` where the test expects the `(` on the label line.
- The two tuple/array and comment-in-parentheses tests fail on their spread checks only.

## Not covered, and why

- **Item 15**: no test. Answer 1C moves it to a change of its own, and this run leaves its output unchanged.
- **Inner conditional already over several lines** (`a ? (b ?⏎1 : 2) : 3`): spread today, and covered by the FMT-INDENT-020 spec example test.
- **Comments or directives behind `?`/`:` of a parenthesized nested conditional** (`? /* c */ 1`, `: /** d */ 2`): refused by FMT-UNSUP-008. Already pinned by `UnsupportedConditionalOperatorCommentTests` ("Nested in the true branch"), `DelimitedDocumentationInExpressionTests`, and RH3202 `VerifyNoFixForDelimitedDocumentationBehindColonOfParenthesizedNestedConditional`.
- **`/** */` and `#pragma` in the gaps** (trivia matrix): `/** */` in front of a conditional's `:` is a rare input class, dropped by decision 9. The `#if` directive rows stand for the directive member. The ternary rewriter's line break goes in front of the operator, and a directive there already ends a line, so a `#pragma` meets the same gap.
- **`case 5 or // c⏎(` and `case not /* c */⏎(`**: refused (FMT-UNSUP-017); I added tests for both. `o is not /* c */⏎(` is also refused today (measured); the existing "Behind not" DataRow in `UnsupportedJoinedGapCommentTests` pins the gap kind.
- **`case (1,⏎2):`** (positional clause): pinned by `PositionalPatternLayoutTests`, around line 244.
- **FMT-PIPE-024 with a parenthesized-pattern root** (`ParenthesizedPatternSyntax` as the target): no caller passes such a root (skeptic, *Entry points*; `sdd/policy.md`, *Supported inputs*). With a `(` root, the line break in front of the root's first token is in leading trivia that FMT-PIPE-018 does not write back, so a test there would pass for the wrong reason. The `not`-pattern targets above test the fact where it decides a token inside the root.
- **Fix All**: no code fix changes. The three fix-result tests are on Batch bases whose existing `GetFixAllScenario` tests still run. A fix result here changes only through delegation to the formatter.
- **FC-005, FC-006 (beyond language version), FC-008, FC-009, FC-011, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-044**: the change only adds or removes line breaks in the line-break phase. It rewrites no token, literal, identifier, or declaration, adds no guard and no loop, and touches no code-fix registration.
- **FC-038 to FC-043**: this run declares no shape unsupported. The precheck's refusal in the joined gaps is retested above.
- **FC-015, FC-031, FC-037**: implementation and audit concerns; no test can show them. The skeptic's FC-015 note (the list rewriters must not restate FMT-BREAK-018's nested rule) applies to the implementer.
- **FC-012**: the blank-line and indentation phases are covered in every `AssertRuleResult` by the per-phase stability check.
- **Self-hosting**: `rg` over `src/`, the CLI, playground, and self-hosting tests found no parenthesized nested conditional on one line and no wrapped parenthesized `case` pattern. The self-hosting scan should not change.

## Commands

```shell
scripts/build.sh --configuration Debug
scripts/test.sh --no-build --configuration Debug --project formatter --filter "FullyQualifiedName~ParenthesizedNestedConditionalLayoutTests|FullyQualifiedName~NestedConditionalListLayoutTests|FullyQualifiedName~CaseLabelParenthesizedPatternLayoutTests|FullyQualifiedName~PatternAnchorBehindWrapperTests|FullyQualifiedName~ConditionalOperatorSpacingTests.NestedConditionalsAreSpaced|FullyQualifiedName~LongExpressionLayoutTests.ParenthesizedChain|FullyQualifiedName~ReihitsuFormatterNodeColumnTests.CaseLabelNotPattern"
scripts/test.sh --no-build --configuration Debug --project analyzer --filter "Name~VerifyFixSpreadsAConditionalWhoseBranchIsAConditionalInParentheses|Name~VerifyOperatorThatDoesNotStartItsLineIsReported|Name~VerifyFixSpreadsAParenthesizedConditionalInTheBranchOfAReportedConditional|Name~VerifyFixKeepsTheParenthesisOfAPatternACaseLabelInTheLambdaBodyIntroduces"
```

On 2f28d81 the formatter filter gives 48 failed and 28 passed (76 tests). The analyzer filter gives 6 failed (3 tests × LF/CRLF) and 1 passed. `scripts/test.sh --project architecture` passes (282).

## Follow-up candidates

- **Tuple expressions and array initializers** are lists no requirement lays out once an element spans several lines. On `main`, `(a ? b ? 1 : 2 : 3, 4)` and `new[] { a ? b ? 1 : 2 : 3, 4 }` keep `: 3, 4` on the conditional's last line (stable; measured under `/tmp/ti1442/e/`). Argument, parameter, and attribute lists split there instead (FMT-BREAK-013). This is a spec gap, outside this run. Whether to split them is an output question.

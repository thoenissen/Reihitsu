Role: test implementer
Commit: 93a847f
Verdict: reproduced

The prompt carried no intended fix, suspected cause, or hoped-for verdict; the issue's *Affected* section names a suspected cause, which I did not use. Expected values come from FMT-BREAK-022 and FMT-BREAK-056 as written, laid out by taking the same input with the author's line break moved from the declaration gap to just in front of the construct's closing delimiter (a line break the phase does not remove, so the construct spans several lines as written), formatting that variant with `scripts/format.sh` on this head, and confirming it is a fixed point (a second pass changes nothing). No value was taken from patched code. Fixtures compiled with `scripts/compile-fixture.sh`.

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/JoinedDeclarationInsideWrappedConstructTests.cs` (helper `AssertRuleResult`: exact output, LF and CRLF, second pass, phase-stability check), unless stated otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCollectionExpressionAndListPatternWrappedOnlyBetweenTheTypeAndTheNameOfADeclarationGetOneElementPerLine` (the issue's input, rows 1 and 3) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionWrappedOnlyBetweenVarAndTheDesignationOfAnOutArgumentGetsOneElementPerLine` (row 2) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionWrappedOnlyInADeclarationPatternOrAVarPatternOfAnElementGetsOneElementPerLine` (row 5) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionWrappedOnlyInATypedRangeVariableOfASpreadQueryGetsOneElementPerLine` (row 6) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `NestedCollectionExpressionsWrappedOnlyInADeclarationOfTheInnerOneGetOneElementPerLineBoth` (row 7) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionAsTheOnlyArgumentWrappedOnlyInADeclarationGetsOneElementPerLine` (row 8) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionNextToASecondArgumentWrappedOnlyInADeclarationGetsOneElementPerLineAndSplitsTheArguments` (row 9) | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-013 | `AssertRuleResult` | fail |
| `ConditionalAroundACollectionExpressionWrappedOnlyInADeclarationGetsOneBranchPerLine` (row 10) | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-018 | `AssertRuleResult` | fail |
| `ConditionalInsideAnElementWrappedOnlyInADeclarationStaysOnOneLineWhileTheCollectionExpressionGetsOneElementPerLine` (row 11) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionsInAnExpressionBodyALambdaBodyAndAReturnWrappedOnlyInADeclarationGetOneElementPerLine` (row 12) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `CollectionExpressionInAnInterpolationWrappedOnlyInADeclarationGetsOneElementPerLine` (row 13) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `ComplexElementInitializerWrappedOnlyInADeclarationGetsOneElementPerLine` (row 14) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `PositionalPatternInACollectionExpressionWrappedOnlyInADeclarationPatternGetsOneSubpatternPerLine` (skeptic fixture `a14`: both constructs nest) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `PropertyPatternWithItsBraceBelowIsAndWrappedOnlyInADeclarationPatternKeepsTheBraceOnItsOwnLine` (row 16) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `TypedPropertyPatternWrappedOnlyInAVarPatternGetsOneSubpatternPerLine` (row 17) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `PositionalPatternWrappedOnlyInAVarPatternWithAParenthesizedDesignationGetsOneSubpatternPerLine` (row 19) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `ParenthesizedPatternWrappedOnlyInADeclarationPatternGetsItsOwnLines` (row 20) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `ListPatternInAPatternChainWrappedOnlyInAVarPatternWrapsTheChain` (row 21) | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-017 | `AssertRuleResult` | fail |
| `PropertyPatternOfACaseLabelWrappedOnlyInADeclarationPatternKeepsItsBraceOnTheLabelsLine` (row 22) | FMT-BREAK-022, FMT-BREAK-056, FMT-SWITCH-004 | `AssertRuleResult` | fail |
| `ListPatternOfACaseLabelWrappedOnlyInAVarPatternGetsOneElementPerLine` (row 23) | FMT-BREAK-022, FMT-BREAK-056, FMT-SWITCH-004 | `AssertRuleResult` | fail |
| `PropertyPatternOfASwitchExpressionArmWrappedOnlyInADeclarationPatternGetsOneSubpatternPerLine` (row 24) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | fail |
| `FormatNodeLaysOutACollectionExpressionWrappedOnlyInADeclarationOneElementPerLine` (detached `FormatNode`, LF and CRLF; FC-028) | FMT-BREAK-022, FMT-BREAK-056 | `ReihitsuFormatter.FormatNode` by hand | fail |
| `CollectionExpressionBehindAJoinedDeclarationHeadOrNextToAJoinedArgumentStaysOnOneLine` (other side of the condition: the joined break lies outside the construct — field head, local head, sibling argument; FC-003) | FMT-BREAK-022, FMT-BREAK-056 | `AssertRuleResult` | pass |
| `DeclarationPatternBehindAPropertyPatternOnOneLineInAPatternChainStaysOnOneLine` (`o is { } and int⏎i`; FC-003) | FMT-BREAK-056, FMT-BREAK-017 | `AssertRuleResult` | pass |
| `CommentBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression` (`/* c */` and `// c` in the gap; FC-019, FC-021) | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-001 | `AssertRuleResult` | pass |
| `DirectiveBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression` (`#pragma` in the gap; FC-019, FC-020) | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-001 | `AssertRuleResult` | pass |
| `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` — **changed** (lead decision 3): `var a`, `var b`, `var d` now expect one subpattern per line (rows 15, 18, 4); `var c` unchanged; tag FMT-BREAK-022 added | FMT-BREAK-056, FMT-BREAK-022 | `AssertRuleResult` | fail |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixLaysOutACollectionExpressionWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument` (row 25, `DataRow` LF and CRLF; one-pass convergence, FC-007, FC-028) | RH5305-004 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixAllLaysOutCollectionExpressionsWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument` (two diagnostics in one document, the second with the gap in its middle element of three; FC-008) | RH5305-004 | `Verify` with `NumberOfFixAllIterations = 1` | fail |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyFormatterTests.VerifyFormatterLaysOutCollectionExpressionWrappedOnlyBetweenTheTypeAndTheDesignationOfAnOutArgument` (analyzer–formatter parity; FC-013) | FMT-BREAK-022, FMT-BREAK-056 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource, …)` | fail |

Every failing test fails on the issue's own difference: the actual output keeps the construct on one line (`case [var e, 2]:`, `int[] P => [Ov(out int z), 2];`, `int[] a = [Ov(out int z), 2];` from the fix, …) where the expected output has one element per line. No compile error, no unrelated layout difference.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue input `int[] a = [Ov(out int⏎z), 2];`, `bool r = q is [var⏎y, 2];` | LF, CRLF | formatter, whole document (`AssertRuleResult`) | reproduced | `[Ov(out int z), 2]` / `q is [var y, 2]` on one line vs one element per line |
| Same collection expression | LF, CRLF | RH5305 code fix (`FormatNodeInDocumentAsync`), single and Fix All | reproduced | fix writes one line vs one element per line |
| Same, in a property's expression body | LF, CRLF | `FormatNode` (detached) | reproduced | `int[] P => [Ov(out int z), 2];` vs one element per line |
| Rows 2, 4–24 of `01-skeptic.md` (sibling constructs and parents) | LF, CRLF | formatter | reproduced, each | one line vs the layout above |
| Comment or `#pragma` in the gap | LF, CRLF | formatter | holds | line break kept, construct one element per line |

## Not covered, and why

- **`/** */` in the gap** (Trivia matrix): its output carries the quirk the lead dropped (decision 4); pinning it would freeze a dropped layout. The construct still wraps today (skeptic `a4`).
- **`#if` group in the gap inside a construct**: the gap's directive guard is FMT-BREAK-001's and is pinned outside constructs by `DeclarationTypeNameJoinTests.ConditionalGroupKeepsTheLineBreaks` and `ConditionalGroupWithDisabledTextKeepsTheLineBreaks`; the `#pragma` test covers a directive inside the construct. If the implementer touches the comment/directive guard, a `#if` cell should be added.
- **List and conditional judged as the line they become** (`N(Ov(out int⏎z), 2)`, `b ? Ov(out int⏎w) : 0`): pinned by `LineBreakRequirementTests.ListAndConditionalAroundJoinedDeclarationExpressionAreJudgedAsTheLineTheyBecome`.
- **`int⏎P { get; set; }`, split fields, auto property with accessors**: pinned by `DeclarationTypeNameJoinTests.SpecExampleAutoPropertyAndSplitFieldsFollowTheJoinedHead` and `AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass`.
- **`o is var⏎v`, `t is var⏎(p, q)` outside a construct**: pinned by `VarPatternsJoinTheirDesignation`. **`o is int⏎i and > 0`**: `var c` of the changed test.
- **`var⏎d = new D { X = 1 };`**: the object initializer is spread by FMT-BREAK-021 regardless of the head; not a FMT-BREAK-022 construct, so no condition of this change sits on its boundary. Left to existing FMT-BREAK-021 tests.
- **RH5306**: does not report a list pattern with a multi-line inner pattern (skeptic, P11); no analyzer surface changes.
- **Failure classes not applicable**: FC-006, FC-022–FC-026, FC-029, FC-036 (no token rewritten or renamed); FC-018 (no naming fix); FC-038–FC-043 (no shape declared unsupported); FC-044 (no modelled result); FC-009 (the fix is offered today and changes the document); FC-030 (the fix test asserts the code around the collection stays); FC-031, FC-032, FC-035, FC-037 (process classes for the implementer and auditor). Matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element* do not apply: the change removes trivia, not tokens, and picks no element by position.
- **Existing tests whose output the change could move**: `rg` of the test projects for a type keyword at the end of a line inside `[`, `(`, or `{` found only argument lists, tuples, parameter lists, and declaration heads outside FMT-BREAK-022 constructs, apart from the changed `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation`. Left unchanged.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~JoinedDeclarationInsideWrappedConstructTests|FullyQualifiedName~DeclarationTypeNameJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5305"
```

## Follow-up candidates

_None._

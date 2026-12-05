Role: test implementer
Commit: 5fdf6ca
Verdict: #1648: tests written; #1863: tests written; #1646: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples, the change doc, and the maintainer's answers in `00-lead.md`. Where a row's expected output is not printed in a spec, I wrote it by hand as the layout the joined form has, and checked that `main`'s formatter leaves it unchanged: all 56 expected strings of the three new regression classes, each wrapped as its test wraps it, are fixed points of `scripts/format.sh` on 5fdf6ca (`/tmp/ti/fpA`). None was copied from a formatter output of the input under test (FC-035).

Every new test and every changed row was run on 5fdf6ca, with production code unchanged. The whole formatter project gives 104 failed and 7993 passed. All 104 failures are new or changed tests listed below as *fails now*, and each fails on the difference the change makes: `main` keeps the wrap, or formats instead of refusing. RH5205 and RH5417 give 80 passed and 6 failed, the 6 new rows below. Their failure diffs match the change doc's Before against its After. `scripts/test.sh --project architecture` passes (282 of 282), and the Release build is clean.

New helper constant: `FormatterTestsBase.LambdaParameterListCommentReason = "a comment or directive in front of the => of a lambda"` (FMT-UNSUP-017's new row).

## thoenissen/Reihitsu#1648

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LambdaArrowJoinTests.SpecExampleArrowOfEveryLambdaJoinsItsParameterList` (new example f, g, h, k) | FMT-BREAK-041 | `AssertRuleResult` (LF, CRLF, second pass, phase stability) | fails |
| `LambdaArrowJoinTests.ArrowJoinsTheParameterListInEveryEnclosingConstruct`, 16 rows: local (simple, `()`), blank line in the gap, both gaps, assignment, argument, object-initializer member, switch-arm expression, nested lambda, `$"…"` hole, `$$"""…"""` hole, conditional branch, `static` simple and parenthesized, `async`, explicit return type | FMT-BREAK-041; FC-016, FC-027 | `AssertRuleResult` | fails, 13 rows; the argument, `$"…"` hole, and `$$"""…"""` hole rows pass (already joined today; the argument row is the ownership-transfer cell) |
| `LambdaArrowJoinTests.ArrowJoinsTheParameterListInEveryEnclosingMember`: field initializer, property expression body, `return` | FMT-BREAK-041; FC-027 | `AssertRuleResult` | fails |
| `LambdaArrowJoinTests.ArrowJoinsTheParameterListInEveryForm`: multi-line parameter list, multi-line expression body, block body (simple and `async`, FMT-INDENT-028 anchor), collection-expression element | FMT-BREAK-041; FC-027 | `AssertRuleResult` | fails |
| `LambdaArrowJoinTests.JoinAppliesInANodeLevelRoot`: `FormatNode` of the lambda and of its statement, `FormatNodeInDocumentAsync` of the lambda | FMT-BREAK-041; FC-028 | direct entry points, LF and CRLF | fails |
| `LambdaArrowJoinTests.ArrowOnTheParameterLineKeepsItsLayout` | FMT-BREAK-041 (stable valid code) | `AssertRuleResult(input)` | passes |
| `UnsupportedLambdaArrowLeadingCommentTests.SpecExampleCommentOrDirectiveInFrontOfTheArrowOfALambdaIsUnsupported` (a to e, location (7,30)) | FMT-UNSUP-017 | `AssertUnsupportedFor` + `LinePosition` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaIsUnsupported`, 20 rows: spec lambdas b, c, d; the three table-row examples; `()`; `/* */` at the end of the parameter's line, at the start of the arrow's line, multi-line, without whitespace; two comments (first reported); `static`, `async`, explicit return type; nested inner arrow; argument; interpolation hole; switch-arm expression; inside another lambda's block | FMT-UNSUP-017; FC-019, FC-021, FC-027, FC-039 | `AssertUnsupportedFor` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaArgumentIsUnsupported` (change doc, (11,13)) | FMT-UNSUP-017 | `AssertUnsupportedFor` + `LinePosition` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaInAMemberIsUnsupported`: field initializer, lambda as a property's expression body | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.DirectivesAndDocumentationCommentsInTheGapAreUnsupported`: `#pragma`, `#if false` with disabled text, `#region`, `/** */`, `///` behind the parameter and on its own line, each in documentation modes None, Parse, and Diagnose | FMT-UNSUP-017; FC-005, FC-020, FC-040 | `AssertUnsupportedFor` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.ConditionalGroupInFrontOfTheArrowIsUnsupportedInEveryBuild` (spec lambda e; `#if DEBUG` reported in both builds, as in the spec's `return` example) | FMT-UNSUP-017; FC-020 | `AssertUnsupportedFor` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.LambdaInDisabledTextIsNotChecked` | FMT-UNSUP-017 | `AssertUnsupportedFor` / `AssertSupported` | X defined: fails; X not defined: passes |
| `UnsupportedLambdaArrowLeadingCommentTests.CommentOutsideTheGapIsSupported`, 8 rows: above the statement, behind it, in front of the last parameter's comma, in front of `)`, in front of `(`, in front of the parameter, behind a block body's `=>`, anonymous method | FMT-UNSUP-017 (other side); FC-003 | `AssertSupported` | passes |
| `UnsupportedLambdaArrowLeadingCommentTests.ChangeExampleCommentAboveTheStatementIsFormatted` (lambda d) | FMT-UNSUP-017, FMT-BREAK-041 | `AssertRuleResult` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.FormatDocumentAsyncRefusesTheShape` | FMT-UNSUP-017 | `FormatDocumentAsync` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` (`FormatNode` lambda and statement, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync` with the type as context, a method beside it formatted) | FMT-UNSUP-017; FC-043 | entry points | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.NodeThatHoldsOnlyPartOfTheGapDoesNotHoldTheShape` (simple lambda's body, parenthesized lambda's `ParameterList` and body: not refused; both lambdas refused) | FMT-UNSUP-003, FMT-UNSUP-017; FC-041 | `FindUnsupportedSyntax`, `FormatNode` | fails, on the lambda's reason |
| `UnsupportedLambdaArrowLeadingCommentTests.FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003, FMT-UNSUP-017 | `FindUnsupportedSyntax` | fails |
| `UnsupportedLambdaArrowLeadingCommentTests.OutputOfTheJoinedGapIsNotUnsupported`, 5 rows: two passes, not refused, stable, and no output line starts with `=>` | FMT-UNSUP-005, FMT-UNSUP-017; FC-038, FC-010 | `FormatSyntaxTree` twice, LF and CRLF | fails, 4 rows; the argument row passes (joined today) |
| `ListElementInteriorJoinOwnershipTests.ListElementJoinLeavesTheGapsOfTheContinuationJoinToIt`, new rows `N(x⏎=> x + 1)` and `N((int x)⏎=> x)` | FMT-BREAK-015, FMT-BREAK-041; FC-015 | rewriter run alone | fails (today `ListElementInteriorJoinRewriter` joins the gap) |
| `RH5205…AnalyzerTests.VerifyFixJoinsAnArrowWrittenBelowTheParameter` (change doc, LF and CRLF) | RH5205-003, FMT-BREAK-041; FC-028, FC-032 | `VerifyCodeFixWithEndOfLine` | fails (the fix keeps `x⏎=>`) |
| `RH5205…AnalyzerTests.NoFixIsOfferedForALambdaWithACommentInFrontOfItsArrow` (change doc) | SHARED-FIX-010, FMT-UNSUP-017; FC-043 | `VerifyNoCodeFixIsOffered`, LF and CRLF | fails (fix offered) |
| `RH5417…AnalyzerTests.NoFixIsOfferedForAMemberThatHoldsALambdaWithACommentInFrontOfItsArrow` (change doc) | SHARED-FIX-010, FMT-UNSUP-017; FC-043 | `VerifyNoCodeFixIsOffered`, LF and CRLF | fails (fix offered) |

Existing tests whose asserted output the change doc or the spec diff changes. I searched with `rg` over every test project for a comment in front of a lambda's `=>` (`) /* */ =>`, `x /* */ =>`, `// …\n =>`), for lines that start with `=>` and the line above them, and for escaped `\n =>` strings. Changed:

| Test | Change | Tags |
|---|---|---|
| `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaIsSupported` | flipped: renamed `…GivesTheReasonOfTheLambda`, each of the 5 rows is now refused with the new reason, and the reported comment is a data-row parameter | FMT-UNSUP-013, FMT-UNSUP-017 (added) — fails now |
| `UnsupportedExpressionBodyArrowLeadingCommentTests.SpecExampleCommentsOutsideBothGapsAreSupported` | `() /* c5 */ => 1` → `() => 1; // c5`, as in the spec diff | unchanged — passes |
| `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentOutsideTheGapIsSupported` | row `Func<int> F => () /* c */ => 1;` → `… => () => 1; // c`; the refused form moved to `CommentInFrontOfTheArrowOfALambdaInAMemberIsUnsupported` | unchanged — passes |
| `UnsupportedJoinedGapCommentTests.SpecExampleCommentsOutsideTheGapsAreSupported` | `() /* c6 */ => a.Length` → `() => a.Length; // c6`, as in the spec diff | unchanged — passes |
| `UnsupportedJoinedGapCommentTests.SpecExampleCommentsOutsideTheGapsOfCombinatorModifierCastAndLetAreSupported` | rewritten to the new spec example (`using System;`, `(int y /* c4 */, int z) => y + z`, comments renumbered) | unchanged — passes |
| `UnsupportedJoinedGapCommentTests.CommentOutsideTheGapsIsSupported` | row `() /* c */ => 1` replaced by `(int y /* c */, int z) => y + z` (the spec's new "These gaps only" item) | unchanged — passes |
| `UnsupportedJoinedGapCommentTests.OutputOfJoinedGapsIsNotUnsupported` | row `() /* c */ =>⏎1` (now refused) replaced by `()⏎=>⏎1; // c` | unchanged — passes |
| `StrandedDocumentationLineStartTests.WrappedLambdaArrowBehindStrayDocumentationCommentIsPlacedAsBehindSingleLineComment` | flipped: renamed `…IsUnsupported`, `x /// x⏎=> x` is refused in documentation modes None, Parse, and Diagnose | FMT-INDENT-034 → FMT-UNSUP-017 — fails now |

Left unchanged, after checking them: `CliHiddenCodeEndToEndTests` (member and accessor arrows only), `ExpressionBodyArrowCommentTests` (member arrows), and `ContinuationJoinTests.GapsOutsideTheListKeepTheirLineBreak` (the gap behind a block body's `=>`, which is unchanged). The RH5401, RH5419, RH2008, RH2111, and RH2001 inputs with a line that starts with `=>` are member arrows in analyzer-only tests. No formatter or code-fix test expects a lambda arrow alone on its line.

### Not covered, and why
- A lambda with an attribute list (`[A] (int x)⏎=> x`): on `main`, `[Obsolete] (int x) =>⏎x` already formats to `[Obsolete]⏎    (int x) => x`, a layout of the attribute list that no requirement of this run touches. A row would pin that layout. The gap itself has the same token in front (`)`) as the explicit-return-type and parenthesized rows.
- RH5404 withheld on a type that holds the shape. The withholding goes through one call: `rg -n FindUnsupportedSyntax src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` shows line 75, `ReihitsuFormatter.FindUnsupportedSyntax(declaration) == null`, on the whole declaration the fix formats. The new row changes only what that public method answers, which `FindUnsupportedSyntaxAnswersForABuiltNode` and the entry-point tests pin. RH5205 and RH5417 cover the code-fix path. Also, `RH5404ElementMustNotBeOnSingleLineAnalyzerTests` already holds 3084 lines.
- RH5111 and RH5305 fix results: they change only through the formatter they delegate to. The two direct cases the change doc names (RH5205, RH5417) are covered.
- Fix All, and multi-pass convergence of a fix: no code fix changes. The new fix tests run the framework's iterative application and re-analysis.
- FC-006, FC-022 (a raw-string hole is a row), FC-023, FC-024 (explicit interface: accessor row), FC-025 (no member arrow changes), FC-026, FC-029, FC-036, FC-018 (no rename), FC-011, FC-012, FC-013/FC-014 (no analyzer change; the skeptic's conflict check), FC-031/FC-037 (no production code by this role), FC-042 (it is a review item for the implementer: the join must not get a refusal of its own; the closure and refusal tests cannot see a dead guard).

## thoenissen/Reihitsu#1863

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AccessorArrowJoinTests.SpecExampleArrowOfEveryAccessorJoinsItsKeyword` | FMT-BREAK-026 | `AssertRuleResult` | fails |
| `AccessorArrowJoinTests.ArrowOfEveryAccessorJoinsItsKeyword`, 10 rows: get/set with the arrow below, the expression below, both gaps; a blank line in front of `=>`; `private set`; `[A]⏎get` with `init`; static property; explicit interface implementation; indexer; event `add`/`remove` | FMT-BREAK-026; FC-016, FC-027 | `AssertRuleResult` | fails |
| `AccessorArrowJoinTests.ArrowOfAnInterfaceAccessorJoinsItsKeyword` (default get and set) | FMT-BREAK-026 | `AssertRuleResult` | fails |
| `AccessorArrowJoinTests.MultiLineExpressionOfAnAccessorStartsOnTheKeywordLine`: binary continuation, switch expression (brace anchor), conditional | FMT-BREAK-026; FC-027 | `AssertRuleResult` | fails |
| `AccessorArrowJoinTests.AccessorOnItsKeywordLineAndBlockBodiedAccessorKeepTheirLayout` | FMT-BREAK-026 (other side, FMT-BREAK-002) | `AssertRuleResult(input)` | passes |
| `AccessorArrowJoinTests.JoinAppliesInANodeLevelRoot` (`FormatNode` of the property) | FMT-BREAK-026; FC-028 | `FormatNode`, LF and CRLF | fails |
| `RH5417…AnalyzerTests.VerifyFixJoinsTheArrowOfASiblingAccessor` (change doc, LF and CRLF) | FMT-BREAK-026; FC-030, FC-032 | `VerifyCodeFixWithEndOfLine` | fails (the fix keeps `get⏎=> _v;`) |

No existing test asserts an output this change flips. `rg` for accessor keywords followed by an arrow line found only analyzer-only inputs (RH2001, RH5419, RH3209, RH7101) and refused-comment inputs.

### Not covered, and why
- Trivia in either gap of an accessor's arrow is already refused, and these tests pin it: `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfEveryExpressionBodyIsUnsupported` (get, set, init, indexer get, add, remove), its `#pragma` row in front of a getter's arrow, and `UnsupportedExpressionBodyArrowCommentTests` rows 101, 195–200, and 305 behind the arrow. No new test.
- The already-joined accessor is pinned by `ExpressionBodiedAccessorTests.ExpressionBodiedAccessorsStayUnchanged`.
- A get-only accessor list (`int G { get⏎=> _v; }`) is lifted by FMT-STRUCT-014 and is not this case. Existing structural tests pin it.
- An accessor as a `FormatNode` root on its own: no caller passes one. RH5417 formats the whole member, which `VerifyFixJoinsTheArrowOfASiblingAccessor` covers, so under *Supported inputs* an accessor root needs no test.

## thoenissen/Reihitsu#1646

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingAliasEqualsJoinTests.SpecExampleEqualsOfAUsingAliasJoinsTheAliasName` (with ordering, the `global` group's blank line, and `Kept // c`) | FMT-BREAK-016; FC-012 | `AssertRuleResult` | fails |
| `UsingAliasEqualsJoinTests.ChangeExampleEqualsAndTargetJoinTheAliasName` | FMT-BREAK-016 | `AssertRuleResult` | fails |
| `UsingAliasEqualsJoinTests.EqualsOfEveryAliasJoinsTheAliasName`, 11 rows: front gap, behind gap, both, blank line, `global`, `using unsafe` pointer, `global::` target, array, nullable, generic over several lines, tuple | FMT-BREAK-016; FC-016, FC-027 | `AssertRuleResult` | fails |
| `UsingAliasEqualsJoinTests.EqualsOfAnAliasInsideANamespaceJoinsTheAliasName`: file-scoped namespace, nested namespace block | FMT-BREAK-016 | `AssertRuleResult` | fails |
| `UsingAliasEqualsJoinTests.TriviaInFrontOfTheEqualsKeepsItOnAContinuationLine`, 6 rows: end-of-line `//`, end-of-line `/* */`, own-line `//` (blank line above, FMT-BLANK-011), `#pragma`, `#if false` with disabled text, one-line `/* */` | FMT-BREAK-016, FMT-INDENT-034; FC-003, FC-004, FC-005, FC-019, FC-020, FC-021 | `AssertRuleResult` | passes (must stay) |

No existing test asserts an output this change flips. `rg -U '^\s*using \w+\s*\n\s*='` over `src` and `tests` found only the new fixtures.

### Not covered, and why
- A comment behind the alias's `=` is refused, pinned by `UnsupportedNameEqualsCommentTests.UsingAliasIsUnsupported`.
- The RH7201–RH7207 fix results are unchanged. Proof: `src/Reihitsu.Analyzer.CodeFixes/Core/UsingDirectiveCodeFixUtilities.cs` `OrganizeScopeUsingsAsync`, the one formatting call of `UsingDirectiveOrderingCodeFixProviderBase` and RH7207, calls `ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync`. That runs the using-directive phase alone (FMT-PIPE-030), not the line-break phase. A test would only characterize unchanged behavior.
- A using directive as a node-level root: no code fix formats a node that holds one (the skeptic's `rg` over every `ReihitsuFormatter` caller), so under *Supported inputs* it needs no test.
- A wrap behind `global` or `using static`: this is outside the run, already a follow-up candidate in `00-lead.md`.

## Whole run

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~LambdaArrowJoinTests|FullyQualifiedName~AccessorArrowJoinTests|FullyQualifiedName~UsingAliasEqualsJoinTests|FullyQualifiedName~UnsupportedLambdaArrowLeadingCommentTests|FullyQualifiedName~UnsupportedJoinedGapCommentTests|FullyQualifiedName~UnsupportedExpressionBodyArrowLeadingCommentTests|FullyQualifiedName~StrandedDocumentationLineStartTests|FullyQualifiedName~ListElementInteriorJoinOwnershipTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"
```

Files: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/{LambdaArrowJoinTests,AccessorArrowJoinTests,UsingAliasEqualsJoinTests}.cs` and `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedLambdaArrowLeadingCommentTests.cs` (new). Changed: `FormatterTestsBase.cs`, `UnsupportedJoinedGapCommentTests.cs`, `UnsupportedExpressionBodyArrowLeadingCommentTests.cs`, `StrandedDocumentationLineStartTests.cs`, `ListElementInteriorJoinOwnershipTests.cs`, and the RH5205 and RH5417 analyzer test classes. All are formatted with `scripts/format.sh`.

`rg` over `src` found no lambda arrow, accessor arrow, or alias `=` that starts its own line in repository code, so the self-hosting rows should not change for these joins.

### Follow-up candidates
_None._

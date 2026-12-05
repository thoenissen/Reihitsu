Role: test implementer
Commit: cbda4ec
Verdict: tests written

Lane: behavior change. Worklist from the lead: answer 15B (FMT-SPACE-029), decision 11 (RH3209/RH3210 getter block `return _value /* d */;` without a fix), decision 12 (deleted comment carry in `ExpressionBodyToBlockConverter`, kept directive carry). I worked from `00-lead.md`, `08-implementer.md`, `09-spec-author.md`, and the spec diff of 8a2bca8. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. No production code was touched.

Status on this head (production unchanged since 8aa2eef): the focused formatter run (`ForEachInSpacingTests`, `ExpressionBodyDirectiveGuardTests`, `ContinuationJoinTests`) fails 6 of 87, the focused analyzer run (RH3209, RH3210, RH5403) fails 2 of 199, and `architecture` passes 282 of 282 (`EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-SPACE-029 covered). Every failure is the missing space of FMT-SPACE-029: the actual output differs from the expected only in `)in` where `) in` is expected. Nothing else differs.

## thoenissen/Reihitsu#1927

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ForEachInSpacingTests.SpecExampleEveryLoopHeaderGetsOneSpaceInFrontOfIn` (new) | FMT-SPACE-029 | `AssertRuleResult` (LF, CRLF, second pass, phase stability) | fails: `(a, b)in`, `(e, f)in` |
| `ForEachInSpacingTests.SpecExampleJoinedInBehindADeconstructionGetsTheSpace` (new) | FMT-SPACE-029, FMT-BREAK-041 | `AssertRuleResult` | fails: `(a, b)in` |
| `ForEachInSpacingTests.HeadersWithOneSpaceInFrontOfInStayUnchanged` (new; the other side: name, typed name, designation, tuple, `await foreach`, already spaced) | FMT-SPACE-029 | `AssertRuleResult(input)` | passes |
| `ForEachInSpacingTests.TabInFrontOfInBecomesOneSpace` (new; tab alone and tab with spaces behind a name, a designation, a tuple) | FMT-SPACE-029 | `AssertRuleResult` | passes (FMT-SPACE-002 already collapses a tab; pins that the new rule keeps it) |
| `ForEachInSpacingTests.EveryParenthesizedLoopVariableFormGetsTheSpace` (new; nested designation `var ((a, b), c)`, discard `var (_, d)`, `(var e, var f)`, tuple of existing variables `(x, y)`) | FMT-SPACE-029 | `AssertRuleResult` | fails: all four `)in` |
| `ForEachInSpacingTests.NestedLoopsGetTheSpace` (new; parents: loop body, lambda block body, local function) | FMT-SPACE-029 | `AssertRuleResult` | fails: all four `)in` |
| `ForEachInSpacingTests.CommentInFrontOfInBehindADeconstructionIsUnsupported` (new; 3 rows: `/* c */` behind a space, without whitespace, behind a tuple of declarations) | FMT-SPACE-029, FMT-UNSUP-017 | `AssertUnsupportedFor(ForEachInCommentReason, …)` | passes |
| `ForEachInSpacingTests.DirectiveInFrontOfInBehindADeconstructionIsUnsupported` (new; `#if false` with disabled text) | FMT-SPACE-029, FMT-UNSUP-017 | `AssertUnsupportedFor` | passes |
| `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyFixWritesTheSpaceInFrontOfTheInOfAForEachBehindADeconstruction` (new; change doc *Code fixes* item, LF and CRLF rows) | RH5403-003, FMT-SPACE-029 | `Verify(source, fixedSource)` (one pass, re-analysis) | fails: fix writes `(c, d)in` |
| `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.DelimitedCommentTrailingTheExpressionStaysBehindIt` (changed: property B removed, A unchanged) | SHARED-GETONLY-005 (tag unchanged) | `Verify` | passes |
| `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.DelimitedCommentInFrontOfTheReturnSemicolonOnTheExpressionsLineWithholdsFix` (new; property B of SHARED-GETONLY-003's new no-fix block) | SHARED-GETONLY-003, SHARED-GETONLY-006 | `VerifyNoCodeFixIsOffered` | passes |
| `RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzerTests.DelimitedCommentInFrontOfTheReturnSemicolonOnTheExpressionsLineWithholdsFix` (new; indexer counterpart on one line) | SHARED-GETONLY-003, SHARED-GETONLY-006 | `VerifyNoCodeFixIsOffered` | passes |
| `ExpressionBodyDirectiveGuardTests.LocalFunctionWithDirectiveAfterExpressionIsStillConverted` (new; `#pragma` in front of a local function's `;`) | FMT-STRUCT-006, FMT-STRUCT-007 | `AssertRuleResult` | passes |
| `ExpressionBodyDirectiveGuardTests.LocalFunctionWithBalancedConditionalAfterExpressionIsStillConverted` (new; `#if DEBUG` group with disabled text in front of a local function's `;`) | FMT-STRUCT-006, FMT-STRUCT-007 | `AssertRuleResult` | passes |

Existing tests that assert a changed output, each searched separately:

- `)in` / `) in` behind a deconstruction (`rg "foreach \(var \(" tests`, `rg "\)in " tests`): `ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin` and the `EachGapOfABlockStatementIsJoined` row "In of a foreach statement behind a deconstruction" keep `(a, b) in` / `(p, q) in` as FMT-SPACE-029 and FMT-BREAK-041's clarified example now demand. Left unchanged; both still fail on this head for the same `)in` difference. Their tags stay FMT-BREAK-041 (FMT-SPACE-029 is incidental to them; the new spacing tests carry it). Every other `foreach (var (` hit in the test projects is already spaced and unaffected.
- RH3209/RH3210 getter block `return _value /* d */;` (`rg "return [a-z_()]+ /\*" tests`): only RH3209 `DelimitedCommentTrailingTheExpressionStaysBehindIt` asserted the fix; changed as above (decision 11). RH3210 had no same-line case expecting a fix; `DelimitedCommentOnALineOfItsOwnInFrontOfTheReturnSemicolonWithholdsFix` (own line) already withheld and is unchanged. Formatter-side `ExpressionBodiedAccessorTests.BlockCommentBeforeTheSemicolonOfTheReturnIsUnsupported` already pins the refusal.
- Comment carried from in front of an expression body's `;` (decision 12; `rg -U '=>[^\n]*\n(\s*(//|/\*)[^\n]*\n)+\s*;' tests` and `rg '=> [^;"]*/\*[^*]*\*/ ?;'` over the structural and RH3202–RH3208 tests): no remaining test pins the deleted carry. The transform-level tests that did (`ExpressionBodiedTransformTests.PreservesCommentLeadingSemicolonIn{Method,Constructor,Operator,Conversion,Finalizer}`, `ExpressionBodiedLocalFunctionTransformTests.PreservesCommentLeadingSemicolonInLocalFunction`) were already retired under decision 5 in `05-test-implementer.md`. Every remaining hit asserts the refusal or the no-fix result at an entry point (`ExpressionBodiedMethodTests.CommentBeforeSemicolonIsUnsupported`, `UnsupportedUnownedGapCommentTests.CommentInFrontOfTheSemicolonOfALocalFunctionGivesTheStatementsReason`, `RH3202…VerifySpecExampleNoFixIsOfferedForACommentInFrontOfTheSemicolon` and its RH3205/RH3206/RH3208 counterparts), or concerns a property, indexer, or accessor whose body is not converted (`ExpressionBodiedTransformTests.KeepsCommentLeadingSemicolonInIndexer`, `GetOnlyMemberExpressionBodyTests`, stranded-documentation tests), which 13A' keeps supported. Nothing to retire in this pass.
- Kept directive carry (decision 12): already pinned for a method with `#pragma` (`ExpressionBodyDirectiveGuardTests.MethodWithDirectiveAfterExpressionIsStillConverted`, transform-level `ExpressionBodiedTransformTests.PreservesDirectiveLeadingSemicolonInMethod`, `IdempotencyTests` fixture `LeadingSemicolonDirective`), for a method with a group of disabled text (`MethodWithBalancedConditionalAfterExpressionIsStillConverted`, `UnsupportedUnownedGapCommentTests.SpecExampleKeptBodiesAndADirectiveInFrontOfTheSemicolonAreSupported`), and for a constructor's expression statement through the RH3203 fix (`VerifyExpressionBodyWithBalancedGroupBeforeSemicolonIsFixed`). A local function was not covered; its `;` is decided by the precheck's statement row rather than the expression-body row, so the two new local-function tests cover the other guard arm in front of the same converter.

### Not covered, and why

- The query `in` (`from x in xs`, `join y in ys`): FMT-SPACE-029 says the rule does not decide it, but a range variable's name always stands in front of it, so FMT-SPACE-002's collapse and FMT-SPACE-029 give the same output for every input; no test can tell the two apart. The collapse of `from x  in` is FMT-SPACE-002's, unchanged.
- The space behind `in`: FMT-SPACE-024's, unchanged by this pass.
- Trivia in a gap (matrix): the gap holds no comment, directive, or disabled text by FMT-UNSUP-017. The `var x` side is already pinned for every comment and directive kind by `UnsupportedUnownedGapCommentTests.GapTriviaCases` and `EachCommentOfTheSpecExampleAloneIsUnsupported`; the deconstruction side by the `// c` row of `TableExamplesAreUnsupported` plus the new block-comment and `#if false` tests. A `/** */` comment there is pinned by the documentation-comment cases of the same class for the `foreach` gap.
- Node-level entry points: `ReihitsuFormatter`'s node-level entry points run the same `FormattingPipeline` and the same horizontal-spacing phase over the node (`sdd/formatter-architecture.md`); a node that holds a `foreach` header holds both tokens of the pair, so no partial-node cell exists for a two-token same-line gap. No separate test.
- Code fixes other than RH5403 whose formatted node holds such a header: one call path, `ReihitsuFormatter` from the fix, which the RH5403 test exercises; the change doc names RH5403 as the direct case.
- Fix All for the RH5403 case: the class's existing `GetFixAllScenario` covers Fix All of RH5403; the new spacing adds no condition to the fix itself.
- FC-033 sibling shapes, CRLF: covered by `AssertRuleResult` (LF and CRLF, second pass) and the RH5403 LF/CRLF rows.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ForEachInSpacingTests|FullyQualifiedName~ExpressionBodyDirectiveGuardTests|FullyQualifiedName~ContinuationJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3209GetOnlyProperties|FullyQualifiedName~RH3210GetOnlyIndexers|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"
scripts/test.sh --project architecture
```

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1905

Nothing to do in this pass: the worklist touches no qualified-name requirement.

## thoenissen/Reihitsu#1875

Nothing to do in this pass: the worklist touches no postfix-operator requirement.

## thoenissen/Reihitsu#1876

Nothing to do in this pass: the worklist touches no array-rank or `stackalloc` requirement.

## Whole run

Files changed: `tests/Reihitsu.Formatter.Test/Regression/Spacing/ForEachInSpacingTests.cs` (new), `tests/Reihitsu.Formatter.Test/Regression/Structural/ExpressionBodyDirectiveGuardTests.cs`, `tests/Reihitsu.Analyzer.Test/Formatting/RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.cs`, `tests/Reihitsu.Analyzer.Test/Formatting/RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzerTests.cs`, `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs`, and this handover. All test files were run through `scripts/format.sh`.

Expected failing on this head: formatter 6 (the four new `ForEachInSpacingTests` that need the space, plus the two existing `ContinuationJoinTests` cases), analyzer 2 (the RH5403 LF and CRLF rows). Every one fails only on `)in` versus `) in`.

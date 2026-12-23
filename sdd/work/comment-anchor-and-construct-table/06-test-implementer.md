Role: test implementer
Commit: 0186fec (tests)
Verdict: tests written

Run on the unchanged `src/`. "Fails" is the expected state until the implementer is done; the failures are diagnostics missing or too many, or the unjoined text, and none is a compile error or a markup mistake. No expected value comes from the prototype: they are spec examples, or follow from a requirement's sentence. The joined statements, written by hand, were also given to main's formatter, which left all of them unchanged.

Totals: analyzer filter 966 tests, 112 fail; formatter filter 298 tests, 69 fail; cost tests written here 7, 1 fails; architecture 367 pass.

File names are short: `RH5038Tests` is `RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzerTests`, and so on.

## thoenissen/Reihitsu#1097

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5038ChainAnchorAnalyzerTests` (new): `VerifySpecificationExampleOfAnchoredLinks`, `VerifySpecificationExampleOfDottedNames`, `VerifyChangedPositionsInsideAChain` (LF, CRLF) | SHARED-COMMENT-009 | `Verify` | fails |
| same: `VerifySpecificationExampleOfPointerMemberAccess` (LF, CRLF) | SHARED-COMMENT-009 | `Verify` | passes |
| same: `VerifyCommentBeforeAnchoredLinkIsNotReported` (23 rows) | SHARED-COMMENT-009; FC-002, FC-003 | `Verify` | 18 rows fail, 5 keep their verdict |
| same: `VerifyCommentWithoutAnchorOrInsideAnElementIsReported` (31 rows) | SHARED-COMMENT-009; FC-002, FC-003 | `Verify` | 7 rows fail, 24 keep their verdict |
| same: `VerifyCommentInsideANameInATypePositionOrAPatternIsReported` (12 rows) | SHARED-COMMENT-009 | `Verify` | 1 row fails (`N /*c*/ .P { }`, in front of a pattern's brace, so it needs SHARED-COMMENT-006 too), 11 pass |
| `RH5038Tests`, rewritten and renamed: `VerifyNoDiagnosticForCommentBeforeLaterMemberAccessThatIsNotCalled`, `VerifyNoDiagnosticForCommentBeforeNullForgivingConditionalLinkInArgument`, `VerifyNoDiagnosticForCommentBeforePropertyAfterCallInArgument`, `VerifyNoDiagnosticForCommentBeforeSecondPrefixLinkInArgument`, `VerifyCommentBeforeConditionalElementAccessInArgumentIsReported` | SHARED-COMMENT-009 | `Verify` | fails |
| `RH5038Tests`, rewritten and renamed: `VerifyCommentBeforeTypeTestIsReported`, `VerifyCommentBeforeAsOperatorIsReported` | SHARED-COMMENT-007 | `Verify` | fails |
| `RH5038Tests.VerifySpecificationExampleOfBinaryOperators` (new; LF, CRLF) | SHARED-COMMENT-007 | `Verify` | fails |
| `RH5039Tests.VerifyCommentBeforeTypeTestInHeaderIsReported`, rewritten and renamed | SHARED-COMMENT-007 | `Verify` | fails |
| `RH5049Tests.VerifyCommentAfterPatternIsKeywordIsReported`, rewritten and renamed | RH5049-001 | `Verify` | fails |
| `RH5049TypeTestAndConversionAnalyzerTests` (new): `VerifySpecificationExample` (LF, CRLF) | RH5049-001 | `Verify` | fails |
| same: `VerifyCommentBehindEveryFormOfIsAndAsIsReported` (14 rows) | RH5049-001 | `Verify` | 11 rows fail, 3 pass |
| same: `VerifyCommentInFrontOfIsOrBehindAPatternOperatorIsNotReported` (7 rows) | RH5049-001 | `Verify` | passes |
| `CommentPositionAnalyzerBaseCostTests.CommentBehindALongChainIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fails on the number of diagnostics (0 expected, 1 today); with today's number the cost is linear |
| same: `CommentBehindALongChainOfConditionalAccessesIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | passes |

### Scenarios (bug fix)

_N/A_ (behavior change).

### Not covered, and why

- **The other region rules** (RH5035, RH5043, RH5044, RH5046, RH5047): `rg "IsValidInsideRegion\(" src` gives one caller, the `sealed` `CommentRegionAnalyzerBase.IsMisplaced`, which every region rule inherits. RH5038 and RH5039 are tested. The overridable `IsMisplacedBeforeRegion` is not touched by the change.
- **A comment in front of *every* link of a long chain** (cost cell of the skeptic): already superlinear on main (growth 51 for eight times the links, 26 for conditional accesses; bound 20), because each comment walks its own ancestors. A linear bound would demand more than the issue. The two cost tests instead put one comment behind a long chain, which measures the new anchor search. If the implementer makes the search quadratic for one comment, they fail; the superlinear cost of many comments in one chain is not guarded.
- **Fix All, code fixes, formatter**: no region rule and not RH5049 has a code fix; FMT-UNSUP-011 is clarified only and its tests hold.
- FC-013: the formatter keeps comments, so there is no parity to test.
- Directives next to a chain: the verdict depends on the token behind the comment, not on the trivia next to it.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5038NestedConstructDelimiterAnalyzerTests` (new): `VerifySpecificationExampleOfCommentsOutsideDelimiters`, `VerifyChangedPositionsAroundDelimiters` (LF, CRLF) | SHARED-COMMENT-006 | `Verify` | fails |
| same: `VerifySpecificationExampleOfCommentsBetweenDelimiters`, `VerifyUnchangedPositionsBetweenDelimiters` (LF, CRLF) | SHARED-COMMENT-006 | `Verify` | passes |
| same: `VerifyCommentOutsideTheDelimitersIsReported` (27 rows) | SHARED-COMMENT-006; FC-003 | `Verify` | 26 rows fail, 1 passes |
| same: `VerifyCommentNextToAConstructIsReported` (6 rows), `VerifyCommentBetweenTheDelimitersIsNotReported` (21 rows) | SHARED-COMMENT-006; FC-003 | `Verify` | passes |
| `RH5038Tests`, rewritten and renamed: `VerifyCommentBeforeLambdaBlockIsReported`, `VerifyCommentBeforeSwitchKeywordIsReported`, `VerifyCommentBetweenNewAndAnonymousObjectBracesIsReported`, `VerifyCommentBeforeCollectionInitializerIsReported`, `VerifyCommentBeforeRecursivePatternBracesIsReported`, `VerifyCommentBeforeParenthesizedPatternIsReported` | SHARED-COMMENT-006 | `Verify` | fails |
| `RH5039Tests.VerifyCommentBeforeLambdaBlockInHeaderIsReported`, rewritten and renamed | SHARED-COMMENT-006 | `Verify` | fails |
| `CommentPositionUtilitiesTests.IsOwnedByNestedConstructReturnsTheOwnershipOfEachConstruct`, 7 rows rewritten, 7 added | SHARED-COMMENT-006 | direct call | the 7 rewritten rows fail |
| `ConstructInsideListElementJoinTests` (new): `SpecExampleLineBreaksInFrontOfTheOpeningDelimiterAreJoined`, `AJoinedLineOverTheMaximumLineLengthIsBrokenByWidth` | FMT-BREAK-015, FMT-BREAK-046 | `AssertRuleResult` | fails |
| same: `SpecExampleSwitchBehindAStringOverSeveralLinesIsJoined`, `SwitchBehindAClosingBraceJoinsTheLineOfTheBrace`, `CommentBehindTheJoinedSwitchKeepsTheBraceOnItsLine`, `SwitchBehindAnyExpressionIsJoined` (14 rows), `ConstructAnywhereInAnElementIsJoined` (8 rows) | FMT-BREAK-015 | `AssertRuleResult` | fails |
| same: `PropertyPatternOnOneLineIsJoined` (13 rows) | FMT-BREAK-015 | `AssertRuleResult` | 11 rows fail, 2 pass (a clause with a line break inside keeps its brace) |
| same: `SpecExampleACommentAndAStatementOutsideAListKeepTheLineBreak`, `CommentOrDirectiveInFrontOfTheOpeningDelimiterKeepsTheLine` (24 rows: matrix *Trivia in a gap* for `switch`, a pattern, an array initializer) | FMT-BREAK-015, FMT-BREAK-001 | `AssertRuleResult` | passes |
| same: `LineBreakBetweenTheDelimitersOrOutsideAListElementStays` (6 rows) | FMT-BREAK-015 | `AssertRuleResult` | passes |
| `ArrayInitializerBraceInListElementTests` (new): `SpecExampleBraceOfAOneLineInitializerInsideAListElementIsJoined` | FMT-BREAK-046, FMT-BREAK-063, FMT-PIPE-004 | `AssertRuleResult` | fails |
| same: `BraceOfAnInitializerOnOneLineIsJoinedInOnePass` (20 rows; defect 1 of the skeptic, one pass) | FMT-BREAK-046, FMT-BREAK-063; FC-010 | `AssertRuleResult` | 19 rows fail, 1 passes |
| same: `BraceInAnAttributeArgumentIsJoined` | FMT-BREAK-046 | `AssertRuleResult` | fails |
| same: `BraceOfAnInitializerOnSeveralLinesKeepsItsLine` (4 rows), `BraceBetweenTheDelimitersOrOutsideAListElementStays` (4 rows) | FMT-BREAK-046 | `AssertRuleResult` | passes |
| `ReihitsuFormatterNodeJoinedConstructTests.TargetInFrontOfTheDelimitersInsideAListElementIsJoined` (10 rows; defect 2; holds the targets of the example of FMT-PIPE-024) | FMT-PIPE-024, FMT-BREAK-015, FMT-BREAK-046; FC-028 | `FormatNodeInDocumentAsync`, LF and CRLF | fails |
| same: `TargetBetweenTheDelimitersInsideAListElementKeepsItsWrap` (5 rows) | FMT-PIPE-024; FC-028 | as above | passes |
| `ArgumentContinuationLineAlignmentTests.SpecExampleKeptLineInFrontOfAnOpeningDelimiterIsPlacedByTheElementOrItsConstruct` | FMT-INDENT-013 | `AssertRuleResult` | passes |
| `RH5206Tests.VerifyFixJoinsTheLineBreaksInFrontOfTheArmsInsideAnArgument` (LF, CRLF; two diagnostics, Fix All) | RH5206-003, FMT-PIPE-024 | `Verify` with a fix | fails |
| `RH5302Tests` and `RH5308Tests`: `VerifyFixJoinsALineBreakInFrontOfAnOpeningDelimiterInsideAnArgument` (LF, CRLF) | FMT-PIPE-024 | `Verify` with a fix | fails |
| `RH5111Tests.VerifyFixJoinsTheBraceOfAOneLineArrayInitializerInsideAnArgument` (LF, CRLF) | FMT-BREAK-046 | `Verify` with a fix | fails |
| `RH5401Tests.VerifyFixIsOfferedWhenTheFormatterJoinsTheBraceOfAnArrayInitializer` (LF, CRLF) | RH5401-004, FMT-BREAK-046 | `Verify` with a fix | fails (no fix offered) |
| `RH5419Tests.VerifyFixIsOfferedWhenTheFormatterJoinsTheBraceOfAnArrayInitializer` (LF, CRLF) | RH5419-004, FMT-BREAK-046 | `Verify` with a fix | fails (no fix offered) |
| `CommentPositionAnalyzerBaseCostTests`: `CommentsInManyArrayRowsAreAnalyzedInLinearTime`, `CommentInNestedPatternsIsAnalyzedInLinearTime`, `CommentInNestedArrayCreationsIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | passes |
| `LongExpressionCostTests.ArrayCreationsNestedInArgumentsCostAboutAsMuchAsOnOneLine` | FMT-BREAK-046; FC-046 | `AssertCostComparableToControl` | passes |
| `LongExpressionCostTests.SwitchExpressionsBehindEachOtherGrowLinearly` | FMT-BREAK-015; FC-046 | `AssertCostGrowsLinearly` | passes |

`AssertRuleResult` checks LF, CRLF, and a second pass each time.

### Scenarios (bug fix)

_N/A_ (behavior change).

### Existing tests that assert a changed output

- The skeptic's 16 (9 of the first issue, 7 of this one) are rewritten and renamed as the tables show. **A 17th was missing in the handovers**: `CommentPositionUtilitiesTests.IsOwnedByNestedConstructReturnsTheOwnershipOfEachConstruct`, 7 rows of which asserted the old boundary.
- That test also asserted the same answer from `ListElementInteriorUtilities.FindOwningConstruct`. That half is dropped: the formatter now has two boundaries (FMT-BREAK-015 and FMT-INDENT-013), so which of them the helper answers is the implementer's choice. The formatter tests pin both. The analyzer half still calls `IsOwnedByNestedConstruct(region, token)`; renaming that helper needs a change here.
- A search of all test projects for a line break in front of `switch`, `new[]⏎{`, `is T⏎{`, `checked⏎(`, and `name:⏎new` inside a list, in raw strings and in `DataRow` escapes, found no other test whose output changes.

### Not covered, and why

- **Kinds of list**: whether a node is a list element is decided by `ListElementInteriorUtilities.IsListElement` alone; the join reaches it only through `ListElementInteriorJoinRewriter.FindInnermostListElement`. Arguments, an index, a tuple, and attribute arguments are tested. If the implementer places the array initializer's brace elsewhere, it has to ask the same helper; the attribute-argument test is the check for that.
- **`with(capacity: a⏎switch …)` of a collection expression**: an argument list like any other, same proof.
- **The other region rules**: same proof as in the first issue.
- **Many comments nested in each other** (cost): near the bound on main already (growth up to 17, bound 20), so the test would be unstable; one comment in the innermost construct is measured instead.
- **Nested array creations on one line** grow superlinearly on main (memory 25 times for eight times the depth, bound below that), because each one-line construct is judged again. The formatter test therefore compares the joined shape with the same code written on one line.
- **FC-013**: the skeptic ran the layout rules on the settled output of 172 fixtures without a report; the code-fix tests re-analyze their results.

### Follow-up candidates

_None._

## Whole run

### Questions

- No output question and no spec contradiction found. The one-pass result of FMT-BREAK-046 that no run had confirmed (`new object[]⏎{ Get(⏎a) }`, list around it included) is covered by the spec example and the 20 rows. Its layout is a fixed point of main's formatter; that one pass reaches it is for the implementation to show.
- Small note for the spec author, no change needed: the first example of SHARED-COMMENT-009 compiles with a nullable warning (`CS8604` at `items.ToArray()[0]`, behind `items?`). The verifier treats it as an error, so the test marks it.
- The prompt held no intended fix, suspected cause, or hoped-for verdict.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5038|FullyQualifiedName~RH5039|FullyQualifiedName~RH5049|FullyQualifiedName~CommentPositionUtilitiesTests|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests|FullyQualifiedName~RH5206|FullyQualifiedName~RH5302|FullyQualifiedName~RH5308|FullyQualifiedName~RH5401|FullyQualifiedName~RH5419"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ConstructInsideListElementJoinTests|FullyQualifiedName~ArrayInitializerBrace|FullyQualifiedName~ListElementInterior|FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests|FullyQualifiedName~ArgumentContinuationLineAlignmentTests"
scripts/test.sh --project cost --filter "FullyQualifiedName~CommentPositionAnalyzerBaseCostTests|FullyQualifiedName~LongExpressionCostTests"
scripts/test.sh --project architecture
```

The cost tests do not run without `--project cost`.

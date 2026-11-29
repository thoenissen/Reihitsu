Role: test implementer
Commit: cc8000b
Verdict: #1517: reproduced; #1519: tests written; #1654: reproduced; #862: tests written; #1937: tests written; #1989: reproduced

My prompt carried no intended fix or hoped-for verdict. Expected values come from the spec examples and requirements of 81353a7. Where an output no spec example states is pinned (#1519, #1937, #862, and the final outputs of #1654), I ran `scripts/format.sh` on the unchanged code, checked the result against the requirement, and ran it twice. The change doc says these outputs do not change, so they characterize the unchanged code, not a patched copy.

Discovery method for #1517, stated so it can be challenged. To find every existing test that asserts the line-break phase's trimmed output, I made a throwaway `git worktree` of cc8000b under the session scratchpad, outside the repository. In it I disabled both removals: `PlaceTokenOnOwnLine` never trims, and `CleanupTrailingWhitespaceBeforeToken` returns its node unchanged. I then ran the whole formatter test project (with my new #1517 tests copied in) and the whole analyzer test project against it. Nothing from that copy was committed, and no expected value was taken from it. Its only results are the two run summaries quoted under *Whole run*.

## thoenissen/Reihitsu#1517

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LineBreakResidueWhitespaceTests.LineBreakPhaseKeepsTheWhitespaceWhereItRewritesTheTrailingTriviaOfThePreviousToken` (FMT-BREAK-029 example 2, phase output) | FMT-BREAK-029 | `ObservedPipeline.GetPhaseOutput(…, "LineBreakPhase")`, LF and CRLF | fail (reproduction) |
| `LineBreakResidueWhitespaceTests.FinalOutputHoldsNoWhitespaceWhereThePhaseRewritesTheTrailingTriviaOfThePreviousToken` (example 2, final output) | FMT-BREAK-029 | `AssertRuleResult` | pass |
| `LineBreakResidueWhitespaceTests.LineBreakPhaseKeepsTheWhitespaceInFrontOfALineBreakItWrites`, 14 rows: closers of a collection expression, a list pattern, a positional pattern, a property pattern, a parenthesized pattern, an array initializer, and an object initializer; the opening brace behind `new()` and behind `with`; a complex element initializer's closer; a `/* c */` in front of a `}`; two event accessors on one line; two statements on one line; two members on one line | FMT-BREAK-029; FC-019, FC-021 | phase output plus final output (no line ends in whitespace, second pass stable), LF and CRLF | 12 rows fail (reproduction); 2 rows pass (statements and members on one line: these go through the path that already keeps the whitespace) |
| `LineBreakResidueWhitespaceTests.LineBreakPhaseKeepsTheWhitespaceInFrontOfALineBreakItKeeps` (`new C   ⏎{`) | FMT-BREAK-029 | same | pass |
| `LineBreakResidueWhitespaceTests.JoinedGapLosesTheWhitespaceInFrontOfTheRemovedLineBreak` (`var x =   ⏎Foo();` gives `var x =Foo();` in the phase output and `var x = Foo();` in the final output) | FMT-BREAK-029, FMT-BREAK-031; FC-003 (the join side of the condition) | phase output and one formatter pass, LF and CRLF | pass |

Changed existing test: the doc comment of `LineBreakResidueWhitespaceTests.FinalOutputHoldsNoWhitespaceInFrontOfANormalizedBraceGap` and the class summary. Both cited the old reach ("may go with the rewrite"). No assertion changed.

Every reproduction fails on the issue's difference. The phase output lacks the whitespace in front of the line break: for example, `M();` + LF + `}` instead of `M();   ` + LF + `}`, and `2` + LF + `]` instead of `2   ` + LF + `]`. The moved token already stands on its own line in every row, so no failure is caused by unrelated layout.

### Not covered, and why
- **No existing test changes.** With both removals disabled, the whole formatter test project passed (7701 of 7701, including the new tests). The whole analyzer test project also passed (see *Whole run*). So no existing test asserts the trimmed phase output. That includes the phase-level classes the skeptic named: `LineBreakPhaseIntegrationTests`, `PhaseCombinationTests`, `LineBreakRewriterTests`, `LineBreakPhaseBlankLineTests`, `JoinSeparatorPhaseTests`, and `BracePlacerTests`.
- **`/** c */` in front of a moved `}`.** I dropped this row. With documentation comments parsed, the comment becomes leading trivia of the `}`. The phase writes the line break between the comment and the whitespace behind it, so that whitespace starts a line, which FMT-BREAK-029 leaves undecided. The phase output `M(); /** c */` + LF + `   }` therefore meets the requirement today. I did not test the same text with documentation comments not parsed (FC-040).
- **`//` comment in the gap, and a directive.** A `//` comment ends the line, so the gap already holds a line break and the normalizer returns early. A directive cannot stand on the token's line. In both cases the line break is kept, and the "kept" test covers that clause.
- **Node-level entry point (FC-028).** Already pinned. `ReihitsuFormatterNodeBraceTests.MethodBodyTargetGetsItsClosingBracePlaced` formats a body target with `Foo(); }` (whitespace in front of the moved `}`, both inside the target) and expects no whitespace in the final output.
- **The two cleanup-coverage shapes from 02-skeptic.** These are adjacent whitespace trivia, and whitespace in front of the line break in the moved token's leading trivia. The parser does not produce either. Left to the auditor, as the skeptic wrote.
- **FC-031 (stale production comments).** Implementer and auditor.

### Commands
`scripts/test.sh --project formatter --filter "FullyQualifiedName~LineBreakResidueWhitespaceTests"`

## thoenissen/Reihitsu#1519

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AccessorListBracePlacementTests.EventClosingBraceBehindTheLastAccessorStartsItsOwnLine` | FMT-BREAK-025; FC-016 (event sibling, decision 5) | `AssertRuleResult` | pass |
| `AccessorListBracePlacementTests.EventOpeningBraceAndFirstAccessorOnTheSignatureLineStartTheirOwnLines` | FMT-BREAK-025; FC-016 | `AssertRuleResult` | pass |
| `AccessorListBracePlacementTests.EventFirstAccessorBehindTheOpeningBraceStartsItsOwnLine` | FMT-BREAK-025; FC-016 | `AssertRuleResult` | pass |
| `AccessorListBracePlacementTests.IndexerClosingBraceBehindAReflowedAccessorStartsItsOwnLine` (detached list: block bodies reflowed in the same pass) | FMT-BREAK-025; FC-027 | `AssertRuleResult` | pass |
| `AccessorListBracePlacementTests.NestedTypePropertyWithReflowedAccessorsGetsItsBracesOnOwnLines` (02-skeptic: "none checked") | FMT-BREAK-025; FC-027 | `AssertRuleResult` | pass |

These are refactor tests: they pin output that must not change.

### Not covered, and why
- **Already pinned.** The other cells of the skeptic's *Parents* matrix:
  - Property and indexer lists with `{` on the signature line and accessors on one line, auto, block, expression, and init, including the detached cell `public int X { get { return _x; } set { _x = value; } }`: `AccessorListAccessorLineBreakTests` (24 tests).
  - The indexer and event `{` with reflowed bodies, inactive `#if` branches, and empty lists: `AccessorListDeclarationBraceTests`.
  - Comment or directive inside the list, FMT-BREAK-024 collapse, and attributed accessors: `AutoAccessorListLayoutTests` and `AutoPropertyTrailingCommentTests`.
  - Event lists on one line with expression or block bodies: `EventAccessorsStartOwnLines` and `EventBlockAccessorsStartOwnLines`. An auto event list: `AutoEventAccessorListRemainsUnchanged`.
- **Node-level accessor-list target.** Dropped (decision 4). No caller passes one.
- **Code fixes RH5401, RH5408, RH5419, RH5530, RH5531.** Their existing tests pin the results.

### Commands
`scripts/test.sh --project formatter --filter "FullyQualifiedName~AccessorListBracePlacementTests|FullyQualifiedName~AccessorListAccessorLineBreakTests|FullyQualifiedName~AccessorListDeclarationBraceTests|FullyQualifiedName~AutoAccessorListLayoutTests"`

## thoenissen/Reihitsu#1654

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParameterDefaultValueGapTests.SpecExampleMultiLineRawStringDefaultStartsOnTheEqualsLine` (the FMT-BREAK-016 example of 81353a7) | FMT-BREAK-016; FC-022 | `AssertRuleResult` | pass |
| `ParameterDefaultValueGapTests.MultiLineVerbatimStringDefaultStartsOnTheEqualsLine` | FMT-BREAK-016; FC-022 | `AssertRuleResult` | pass |
| `ParameterDefaultValueGapTests.MultiLineInterpolatedRawStringDefaultStartsOnTheEqualsLine` | FMT-BREAK-016; FC-022 | `AssertRuleResult` | pass |
| `ParameterDefaultValueGapTests.OneLineDefaultWrappedBehindTheEqualsIsJoined`, 6 rows: primary constructor, constructor, indexer, delegate, lambda, local function | FMT-BREAK-016; FC-027 | `AssertRuleResult` | pass |
| `ListElementInteriorJoinOwnershipTests.ListElementJoinLeavesTheGapBehindAParameterDefaultsEqualsToItsOwner`, 8 rows: one-line literal, `-1`, `nameof(C)`, indexer, lambda, and primary-constructor parameter; multi-line raw and multi-line verbatim default | FMT-BREAK-015, FMT-BREAK-016; FC-015 | `ListElementInteriorJoinRewriter` run alone on the parsed input, LF and CRLF | 6 rows fail (reproduction: the rewriter joins `int a =⏎1` into `int a =1`); the 2 multi-line-literal rows pass |
| `ListElementInteriorJoinOwnershipTests.ListElementJoinJoinsTheWrapsNoOtherRequirementOwns`, row "In front of a parameter's default equals" (`int a⏎= 1` is joined) | FMT-BREAK-015; FC-003 | same | pass |

The skeptic showed that a pipeline test cannot detect a second owner: `LineBreakAssignmentRewriter` runs first, and FMT-UNSUP-020 refuses trivia in the gap. So the only test that falsifies the double ownership runs `ListElementInteriorJoinRewriter` alone. The spec backs this test: FMT-BREAK-016 says it is "the one owner of the gap behind a parameter's default `=`; FMT-BREAK-015 leaves that gap to it", and the rewriter's own class remark requires every gap another owner lays out to be excluded. The test names the rewriter that implements FMT-BREAK-015. If the implementer instead moves FMT-BREAK-016's decision into that rewriter, the test fails, and so does the spec sentence.

### Not covered, and why
- **The method-level one-line default** is pinned by `EnumMemberValueLayoutTests.SpecificationExampleIsLaidOutAsAssignments` (`string s =⏎null`).
- **The gap in front of `=`** is pinned through the pipeline by `ParameterDefaultEqualsBelowNameIsJoined` and `WrappedIndexerParameterDefaultIsJoined`.
- **Trivia in the gap behind `=`.** Refused by the precheck (FMT-UNSUP-020) and pinned by `UnsupportedAssignmentCommentTests`. The run does not change it.

### Commands
`scripts/test.sh --project formatter --filter "FullyQualifiedName~ParameterDefaultValueGapTests|FullyQualifiedName~ListElementInteriorJoinOwnershipTests"`

## thoenissen/Reihitsu#862

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5047…AnalyzerTests.VerifyNoDiagnosticForCommentInsideAccessorListWhoseSecondAccessorHasAnExpressionBody` (`get;` + `set => field = value;`) | RH5047-001; FC-003 (all versus any) | `Verify` | pass |
| `RH5047…AnalyzerTests.VerifyNoDiagnosticForCommentInsideAccessorListWhoseFirstAccessorHasABlockBody` (`get { return field; }` + `set;`) | RH5047-001; FC-003 | `Verify` | pass |
| `RH5408…AnalyzerTests.VerifyPropertyWithExpressionBodiedAccessorsIsNotFlagged` | RH5408-001; FC-003 (the expression-body side; before this, only the block-body side was tested) | `Verify` | pass |
| `RH5408…AnalyzerTests.VerifyPropertyWhoseSecondAccessorHasAnExpressionBodyIsNotFlagged` | RH5408-001; FC-003 | `Verify` | pass |
| `RH5408…AnalyzerTests.VerifyPropertyWhoseFirstAccessorHasABlockBodyIsNotFlagged` | RH5408-001; FC-003 | `Verify` | pass |
| `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseWhenTheOtherAccessorHasAnExpressionBody` | none (Core helpers own no spec, and the class's existing tests carry no tag); FC-003 | direct call | pass |
| `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseWhenTheOtherAccessorHasABlockBody` | none; FC-003 | direct call | pass |
| `MixedAccessorListLayoutTests.PropertyWhoseSecondAccessorHasAnExpressionBodyIsLaidOut` | FMT-BREAK-024, FMT-BREAK-025; FC-003 | `AssertRuleResult` | pass |
| `MixedAccessorListLayoutTests.PropertyWhoseFirstAccessorHasAnExpressionBodyIsLaidOut` | FMT-BREAK-024, FMT-BREAK-025; FC-003 | `AssertRuleResult` | pass |
| `MixedAccessorListLayoutTests.LaidOutPropertyWithAnExpressionBodiedAccessorIsNotCollapsed` | FMT-BREAK-024, FMT-BREAK-025; FC-003 | `AssertRuleResult` | pass |

Each surface that calls the predicate now has the mixed cells, where some accessors have a body and some do not, in both orders. A consolidated helper that tests only the first accessor, or uses `Any` instead of `All`, fails on these cells. I tested through the stable surfaces (the analyzers, `AttributeTargetUtilities`, and the pipeline), not `LineBreakDetection.IsAutoPropertyAccessorList`, which the refactor may remove. The mixed cells use C# 14 `field` and compile under the test projects' latest language version.

### Not covered, and why
- **Auto, block-body, expression-body, event-list, and init cells.** Already pinned:
  - RH5047: `VerifyNoDiagnosticForAccessorWithBody`, `VerifyNoDiagnosticForAccessorWithExpressionBody`, `VerifyNoDiagnosticForCommentInEventAccessorList` (also the owner restriction, FC-002), and `VerifyCommentInInterfaceIndexerAccessorListIsReported`.
  - RH5408: `VerifyPropertyWithAccessorBodyIsNotFlagged` and `VerifyMultiLineGetInitAutoPropertyIsDetectedAndFixed`.
  - `AttributeTargetUtilitiesTests`: the `…ExpressionBodiedAccessor` and `…BlockBodiedAccessor` tests.
  - `LineBreakDetectionTests`: the auto and body tests.
- **Empty accessor list `{ }`.** A property without accessors does not compile (CS0548). The formatter's output for it is pinned by `AccessorListDeclarationBraceTests.EmptyAccessorListRemainsUnchanged`.
- **RH5408 code fix copy.** It is reached only after the analyzer reports, so no mixed cell reaches it. Its auto-list cells are pinned by the RH5408 fix tests.

### Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5047CommentsMustNotBePlacedInsideAutoPropertyAccessorListAnalyzerTests|FullyQualifiedName~RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests"`
- `scripts/test.sh --project core --filter "FullyQualifiedName~AttributeTargetUtilitiesTests"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~MixedAccessorListLayoutTests"`

## thoenissen/Reihitsu#1937

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DelimitedListLayoutParityTests.WrappedDelimitedListGetsOneElementPerLineIndentedFromItsOpeningDelimiter`, 9 rows: collection expression, list pattern, and positional pattern, each with one element, with three elements (first element on the opener's line, closer behind the last element), and nested in itself (`[[1,⏎2], [3]]`, `[[1,⏎2], ..]`, and `(1, (2,⏎3))` without a type) | FMT-BREAK-022, FMT-INDENT-025; FC-015, FC-027 | `AssertRuleResult` | pass |

The same shapes run through all three constructs, so a shared helper that drifts for one of them fails a row. Each value was checked against the requirements: elements 4 columns right of the opening delimiter, the closer in its column, and a nested list on one line staying on one line.

### Not covered, and why
- **Two-element cells, argument and initializer parents, and `case`/`switch` arms.** Pinned by the 20 FMT-BREAK-022 and 16 FMT-INDENT-025 tests, among them:
  - `WrappedPositionalPatternsAreLaidOutLikeListPatternsInEveryPlaceAPatternStands`;
  - `NestedWrappedPositionalPatternsIndentFromTheirOwnOpeningParenthesis`;
  - `CollectionExpressionElementsIndentFromTheOpeningBracket`;
  - `ListPatternElementsIndentFromTheOpeningBracket`.
- **Node-level entry point (FC-028).** The RH5305 and RH5306 code-fix tests pin it.
- **Comments between elements and in front of the closer (FC-019, FC-021).** Pinned by the FMT-BREAK-022 comment tests and the precheck tests of FMT-UNSUP-009.
- **Closing-delimiter list.** Already met (decision 9). No test.

### Commands
`scripts/test.sh --project formatter --filter "FullyQualifiedName~DelimitedListLayoutParityTests"`

## thoenissen/Reihitsu#1989

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ListElementInteriorJoinOwnershipTests.ListElementJoinLeavesTheGapsOfTheContinuationJoinToIt`, 10 rows: behind a lambda's `static` and `async`, behind an anonymous method's `static`, behind a lambda's `=>`, behind `await`, behind `new` of an object and of an array creation, behind `throw` of a throw expression, behind a cast, and in front of `with` | FMT-BREAK-015, FMT-BREAK-041; FC-015, FC-016 | `ListElementInteriorJoinRewriter` run alone, LF and CRLF | all 10 fail (reproduction: the rewriter joins each gap, for example `N(await⏎t)` into `N(await t)`) |
| `ListElementInteriorJoinOwnershipTests.ListElementJoinJoinsTheWrapsNoOtherRequirementOwns`, rows behind `out`, behind a named argument's `:` in front of a lambda's `(`, and behind a parameter's modifier | FMT-BREAK-015; FC-003 | same | pass |
| `ListElementInteriorJoinTests.LambdaExpressionBodyWrappedAfterArrowIsJoined` | retagged FMT-BREAK-015 → FMT-BREAK-041 (decision 11) | existing | pass |
| `ListElementInteriorJoinTests.AwaitWrappedBeforeOperandIsJoinedWithSeparatingSpace` and `NewWrappedBeforeTypeIsJoined` | retagged FMT-BREAK-015 → FMT-BREAK-041 (the same misattribution: `await` and `new` are FMT-BREAK-041 gaps) | existing | pass |
| `ListElementInteriorJoinTests.LambdaParameterListWrappedAfterStaticModifierKeepsItsSpace` (the issue's `N(static⏎(int x) => x)`) | FMT-BREAK-041 tag added | existing | pass |
| `ParenthesizedLambdaLineStartTests.LambdaParenthesisBehindStaticModifierInArgumentIsJoinedOntoTheModifierLine` | FMT-BREAK-041 tag added; doc comment "because the join inside a list element owns that gap" corrected | existing | pass |
| `ParenthesizedLambdaLineStartTests.LambdaBehindNamedArgumentColonIsJoinedOntoTheNameLine` (the new FMT-BREAK-015 example `N(f:⏎(x) => x)`) | FMT-BREAK-015 tag added | existing | pass |

I wrote the rewriter-level test for the same reason as #1654: the pipeline tests that decision 11 names pass whichever rewriter joins the gap. This does not reverse decision 11, which concerns the pipeline test of the issue's case. I added the test because only it shows the second joiner; the lead may drop it. I also corrected the doc comment of `ReihitsuFormatterDetachedRootTests.ObjectCreationTargetInsideArgumentGetsItsInteriorWrapJoined`, which said the list-element join joins `Use(new⏎Example())`; the gap behind `new` is FMT-BREAK-041's. No assertion changed.

### Not covered, and why
- **Trivia in these gaps.** Refused by FMT-UNSUP-017 and pinned by its precheck tests. The run does not change it.
- **Carve-outs.** The pattern behind `is`/`not`, the anonymous-object `new`, a block lambda's `=>`, and the initializer behind `with`. FMT-BREAK-015 already excludes them as owning constructs. `BlockLambdaArgumentBodyIsNotJoined` and the FMT-BREAK-022 tests pin them.
- **Node-level root standing in a list element.** No new test: the change leaves the continuation join, which decides these gaps for every root, untouched.

### Commands
`scripts/test.sh --project formatter --filter "FullyQualifiedName~ListElementInteriorJoinOwnershipTests|FullyQualifiedName~ListElementInteriorJoinTests|FullyQualifiedName~ParenthesizedLambdaLineStartTests|FullyQualifiedName~ReihitsuFormatterDetachedRootTests"`

## Whole run

- `scripts/format.sh` was run on every changed test file.
- `scripts/test.sh --project formatter` (whole project, this tree): 7720 passed, 29 failed. The 29 are exactly the intended reproductions: 13 for #1517, 6 for #1654, and 10 for #1989.
- Focused runs on cc8000b plus these tests:
  - formatter: the classes above, 173 tests, 30 failing. These are the 1 + 12 #1517 reproductions, the 6 #1654 ownership rows, the 10 #1989 ownership rows, and one fixture defect I have since fixed: the primary-constructor row became an empty type and was turned into a semicolon declaration, so the fixture got a member. `ParameterDefaultValueGapTests` passes 9 of 9 after the fix.
  - analyzer (RH5047, RH5408): 95 passed.
  - core (`AttributeTargetUtilitiesTests`): 31 passed.
- Discovery copy (see the top):
  - formatter test project: 7701 passed, 0 failed;
  - analyzer test project: 12569 passed, 0 failed.
- Failure classes left out across the run:
  - FC-004 to FC-006, FC-022 to FC-026, and FC-036: no rewrite of tokens or names beyond the gap edits covered above.
  - FC-007 to FC-009, FC-018, and FC-030: no code fix changes.
  - FC-011 and FC-012: no loop or neighbor phase is added.
  - FC-013 and FC-014: no rule is added, and outputs are unchanged.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-044: no modelled result.

## Follow-up candidates

- Not tested here: FMT-BREAK-029 with documentation comments not parsed (`DocumentationMode.None`), where `/** c */` behind `M();` may be ordinary trailing trivia of `;`. This belongs to the documentation-mode matrix of the whole phase, not to this run's change. I am noting it for the auditor; it is not a defect.

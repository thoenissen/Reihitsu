Role: test implementer
Commit: (the commit that adds this file; production code as on main e9b2395, specs as of 8591298)
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Every new test that asserts the refusal or the withheld fix fails on this tree, and each fails on the expected difference. For the refusals, the formatter formats the input or reports another reason (`a region directive inside a member`, or the assignment reason). For the fixes, `No code fix may be offered … actual count: 1`, with the diagnostics matched. Every other-side test passes on this tree. Full runs on this tree: formatter 53 failed of 9672, CLI 4 failed of 502, analyzer 16 failed of 16513. Every failure is one of the tests below, and nothing else fails. Architecture passes 302 of 302, so `EveryRequirementOfAnEnforcedSpecIsCovered` is green for FMT-UNSUP-025.

## Tests

Formatter tests use `AssertUnsupportedFor`, `AssertSupported`, and `AssertRuleResult`, all on LF and CRLF. New reason constant: `FormatterTestsBase.AccessorListGapCommentReason`.

`tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedAccessorListGapCommentTests.cs` (new):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleCommentInFrontOfTheOpeningBraceIsUnsupported (location (2,10) zero-based) | FMT-UNSUP-025 | AssertUnsupportedFor, FormatSyntaxTree | fail |
| EachPlaceOfTheSpecExampleIsUnsupported (R, S, T, V initializer, indexer) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| SpecExampleConditionalGroupInFrontOfTheOpeningBraceIsUnsupported (location (3,0)) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| SpecExampleMembersOfAnInterfaceAreUnsupported | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| SpecExampleNeighboursAreFormatted (the spec's other-side example, exact output) | FMT-UNSUP-025 | AssertSupported + AssertRuleResult | pass |
| EveryTriviaInTheGapIsUnsupported (`/* */` on one line and on its own line, `/** */` on one line and on its own line, `//` at line end and on its own line, `#if`/`#endif`, `#if false` with disabled text, `#pragma`) — FC-019/020/021, *Trivia in a gap* | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| TriviaOnEitherSideOfTheGapIsUnsupported (trailing trivia of the name, leading trivia of `{`, both sides with the first one reported, both sides of an indexer) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| DocumentationCommentInTheGapIsUnsupportedInEveryDocumentationMode (Parse/None/Diagnose: `/** */`, `///` on its own line in front of `{`, `///` behind the name) — FC-040 | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| GapOfEveryKindOfPropertyAndIndexerIsUnsupported (`init`, `required`, static with an initializer, get-only, abstract, partial declaring part, struct, record, interface, explicit interface property and indexer reabstracted, static abstract) — FC-024, *Parents* | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| GapIsCheckedWhereverTheDeclarationStands (nested type, namespace block, two levels deep) — FC-039 | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| GapInFrontOfAListWithABodyIsSupported (block bodies, expression bodies, get-only with a body, mixed `get; set => field = value;`, indexer with a body) — FC-003 | FMT-UNSUP-025 | AssertSupported | pass |
| GapInFrontOfAListWithAnAttributedAccessorIsSupported — FC-003 | FMT-UNSUP-025 | AssertSupported | pass |
| GapInFrontOfAListWithSomethingBetweenItsBracesIsSupported (comment behind an accessor, in front of the first accessor, in front of `}`, conditional group inside) — FC-003 | FMT-UNSUP-025 | AssertSupported | pass |
| GapInFrontOfAnEventsAccessorListIsSupported — FC-003 | FMT-UNSUP-025 | AssertSupported | pass |
| TriviaOutsideTheGapIsSupported (a comment above, behind `{`, behind `}`, behind `;` of an initializer; whitespace or a blank line alone in the gap joins the list) — FC-003 | FMT-UNSUP-025 | AssertSupported, AssertRuleResult | pass |
| RegionDirectiveInTheGapGivesTheReasonOfTheList (auto list: this reason at (3,4); bodied list: region reason at (5,4)) | FMT-UNSUP-025, FMT-UNSUP-023 | AssertUnsupportedFor | fail (first assertion) |
| FirstShapeInTheTextDecidesTheReason (type/name comment first: FMT-UNSUP-017 reason; gap first, in front of `= // b`: this reason) | FMT-UNSUP-025 | AssertUnsupportedFor | fail (second assertion) |
| GapInDisabledTextIsNotChecked (X undefined: formatted; X defined: refused) | FMT-UNSUP-025 | AssertSupported / AssertUnsupportedFor | X defined fails, X undefined passes |
| FormatDocumentAsyncRefusesTheShape | FMT-UNSUP-025 | FormatDocumentAsync | fail |
| NodeLevelEntryPointsRefuseATargetThatHoldsTheShape (FormatNode, FormatNodeInDocumentAsync, FormatNodeInDocumentWithContextAsync; the method beside is formatted) — FC-028/041 | FMT-UNSUP-025 | entry points | fail |
| NodeThatHoldsOnlyTheListOrAnAccessorDoesNotHoldTheShape (the accessor list alone, also with the comment in the `{`'s leading trivia, and an accessor alone: not refused; the property, indexer, and type: refused) — FC-041/043 | FMT-UNSUP-003, FMT-UNSUP-025 | FindUnsupportedSyntax, FormatNode | fail (refused half) |
| FindUnsupportedSyntaxAnswersForABuiltNode (a built property or indexer is refused; without the comment, or with a body, it is not) | FMT-UNSUP-025 | FindUnsupportedSyntax | fail |
| OutputOfTheFormatterIsNotUnsupported (the join with a comment behind `}`, behind `{`, above, behind the initializer; a wrapped indexer; a bodied get-only list; a comment between the braces) — FC-038 | FMT-UNSUP-005, FMT-UNSUP-025 | two passes | pass |

Existing tests rewritten to the refusal. They pin the deleted guard of `AccessorListLayout.Apply` (FC-042):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| WrappedDeclarationAccessorListLayoutTests.ListBehindADelimitedCommentInFrontOfTheOpeningBraceIsUnsupported (was …IsLaidOut) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| WrappedDeclarationAccessorListLayoutTests.ListBehindADelimitedCommentInFrontOfTheOpeningBraceOfAWrappedDeclarationIsUnsupported (was …IsLaidOut) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| WrappedDeclarationAccessorListLayoutTests.ListBehindADirectiveInFrontOfTheOpeningBraceOfAWrappedDeclarationIsUnsupported (was …IsLaidOut) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| AutoPropertyTrailingCommentTests.CommentInSignatureGapIsUnsupported (was …IsNotCrossed); class summary updated | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| AutoPropertyTrailingCommentTests.CommentOnOwnLineBeforeAccessorListIsUnsupported (was …IsNotCrossed) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |
| CommentJoinTests.AutoPropertyWithHeaderTrailingCommentIsRefused (was AutoPropertyIsNotCollapsedIntoHeaderTrailingComment, which ran `LineBreakPhase` alone and so pinned the guard) | FMT-UNSUP-025 | the class's AssertRefusedAsUnsupported | fail |
| AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsUnsupported (was …IsLaidOut) | FMT-UNSUP-025 | AssertUnsupportedFor | fail |

CLI: `tests/Reihitsu.Cli.Test/EndToEnd/CliAccessorListGapEndToEndTests.cs` (new; `Program.Main`, `[DoNotParallelize]`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| TriviaInFrontOfTheOpeningBraceOfAnAccessorListIsReportedAsUnsupported (change doc 1: issue example (3,11); interface (3,11); 2: directive (4,1); 3: region in front of an auto list (4,5)) | FMT-UNSUP-025 | write mode, error line, exit 2 | fail |
| RegionDirectiveInFrontOfABodiedListKeepsTheReasonOfARegionInsideAMember (change doc 3, other side (6,5)) | FMT-UNSUP-025, FMT-UNSUP-023 | write mode | pass |
| NeighboursAreFormatted (change doc 4: written output equals the shown output, then `--check` exits 0) | FMT-UNSUP-025 | write mode + `--check` | pass |

Code fixes: change doc section 5, under LF and CRLF, with `VerifyNoCodeFixIsOffered`, the diagnostic marked:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.NoFixIsOfferedForACommentInFrontOfTheOpeningBraceOfTheAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH7101DoNotCombineFieldsCommentAndDirectiveTests.NoFixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfAnAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH7101DoNotCombineFieldsCommentAndDirectiveTests.FixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfABodiedAccessorList (other side, FC-003/043) | FMT-UNSUP-025 | GetCodeFixActionsAsync, not empty | pass |
| RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyNoFixIsOfferedForACommentInFrontOfTheOpeningBraceOfAnAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.NoFixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfAnAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5201MethodChainsShouldBeAlignedFirstCallTests.NoFixIsOfferedForAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList (in the FirstCall class: the main RH5201 class would exceed RH2111's 3000 lines; class summary widened) | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzerTests.NoFixIsOfferedForAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests.NoFixIsOfferedForAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests.FixIsOfferedOutsideAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList (plain join, `"ab"[0]`) | FMT-UNSUP-025 | VerifyCodeFixWithEndOfLine | pass |
| RH5116NullForgivingOperatorMustStayOnExpressionLineAnalyzerTests.NoFixIsOfferedForAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList | SHARED-FIX-010, FMT-UNSUP-025 | VerifyNoCodeFixIsOffered | fail |
| RH5116NullForgivingOperatorMustStayOnExpressionLineAnalyzerTests.FixIsOfferedOutsideAChainInTheInitializerOfAPropertyWithACommentInFrontOfItsAccessorList (plain join, `S!`) | FMT-UNSUP-025 | VerifyCodeFixWithEndOfLine | pass |

## Scenarios (bug fix)
_N/A (behavior change)._

## Not covered, and why

- **The precheck's conditions on the code-fix path.** One other-side test (RH7101, bodied list) and no per-condition fix tests. Every fix reaches the shape through one call site, `ReihitsuFormatter.FindUnsupportedSyntax`. `rg -l 'FindUnsupportedSyntax' src/Reihitsu.Analyzer.CodeFixes` lists 31 files, and all of them call that shared method, with no condition of its own on the list. The conditions of the list (bodies, attribute, interior, event, gap sides) are each tested on both sides in the formatter file, through `FormatSyntaxTree`, `FindUnsupportedSyntax`, and the node-level entry points.
- **Code-fix convergence and Fix All (FC-007/008).** No fix rewrite changes. `VerifyNoCodeFixIsOffered` asserts that no action is registered, so no Fix All provider receives one.
- **RH5417.** The change doc says it is not affected: its fix formats a member with an accessor body, which is never refused. Its existing tests stay as they are.
- **RH3209/RH3210 (`HasLayoutOnlySeams` kept), RH5408 (RH5408-003), RH2001 (RH2001-007).** Their outcomes do not change. Existing tests already pin the kept side: `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyFormatterTests.VerifyFormatterKeepsPropertiesWithCommentsAndDirectives`, `GetOnlyMemberExpressionBodyTests` (the gap comment in front of the bodied getter, around lines 724, 746, 1448, and 1486), `RH5408…VerifyCommentInSignatureGapAutoPropertyIsNotFlagged`, `VerifyDirectiveInSignatureGapAutoPropertyIsNotFlagged`, and `VerifyCommentInSignatureGapAutoPropertyIsNotOfferedACodeFix`.
- **Existing tests I checked and left as they are.** Each one's list has a body, an attribute, or something between its braces, or the test does not go through the formatter:
  - `AutoAccessorListLayoutTests.AttributedAutoAccessorsWithSignatureCommentAreLaidOut` (attributed; it pins the attribute side);
  - `IndexerParameterListJoinTests` (inputs at lines 785 and 823, bodies);
  - `AccessorListDeclarationBraceTests.CommentBeforeAccessorListOpenBraceIsPreserved` (body);
  - `DelimitedDocumentationBeforeBlockStatementTests` (input at line 415, body);
  - the rows of `UnsupportedExpressionBodyArrowLeadingCommentTests` at lines 726 to 738 (bodies);
  - the RH6009 tests with `int R/* note */ { get; set; }` (the RH6009 fix does not use `ReihitsuFormatter`; `rg 'ReihitsuFormatter' -g '*RH6009*' src/Reihitsu.Analyzer.CodeFixes` finds nothing);
  - the RH5047 test (body);
  - the RH5111 test at line 350 (a head gap, FMT-UNSUP-017);
  - the `SyntaxNodeUtilitiesTests` in Core (predicates that do not change).
- **Extension-block member (skeptic's *Parents*).** An extension property cannot be an auto property, so every list there has a body and is not refused under answer B. No refused input reaches it.
- **`field`-backed accessors.** They have bodies. The mixed list `{ get; set => field = value; }` is covered as supported.
- **Throw sites of `SyntaxNotSupportedException`.** The shape adds none: the precheck alone refuses it.
- **Cost (FC-046).** The check reads the trivia of two tokens and the accessors of one list for each property or indexer, with no recursion. No cost test.
- **FC-018, FC-036, FC-045, *Picking the last element*, *Tokens that touch*, *Converted type*, *Anchor token*, *Directive in an ordering move*.** No naming, typing, positional, or ordering rule is involved.
- **FC-031 (stale comments).** That check is the implementer's and the auditor's. In tests, I updated the class summary of `AutoPropertyTrailingCommentTests`.
- **The `///` behind the name (`int P /// x⏎{ get; }`).** I did not check how Roslyn attaches it. The test asserts the refusal in every documentation mode, whichever token holds it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedAccessorListGapCommentTests|FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~AutoPropertyTrailingCommentTests|FullyQualifiedName~CommentJoinTests|FullyQualifiedName~AutoAccessorListLayoutTests"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliAccessorListGapEndToEndTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AccessorList"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._

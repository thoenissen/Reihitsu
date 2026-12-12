Role: test implementer
Commit: 1589d43
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples, the change doc's *Visible output changes*, and the requirements (FMT-PIPE-037, SHARED-FIX-013, RH5404-003, RH5303-005, RH5304-004). Where the change leaves an aspect alone, I took that aspect from today's output on this branch: a blank line the phases decide, and the layout of a token of the target. Each such case is marked below.

All tests sit at the code-fix level. FMT-PIPE-037 says "where the caller asks for it", and the run has not decided how a caller asks, so I wrote no direct `FormatNodeInDocumentAsync` test that would force a new public signature on the implementer. The caller that asks is the RH5404 fix. The FMT-PIPE-037 examples say they are "as the RH5404 fix passes them", so the RH5404 tests carry the FMT-PIPE-037 tag. The side where the caller does not ask is covered by RH5303/RH5304, and by the unchanged `ReihitsuFormatterLayoutOnlyModeTests`, which pass no flag.

New files (separate classes, because RH2111 caps a type at 3000 lines and the RH5404 and RH5403 test classes would exceed it):
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineCodeFixCostTests.cs`

Changed files: RH5404, RH5417, RH5305, RH5303, and RH5304 `...AnalyzerTests.cs`.

Every test with an `endOfLine` parameter runs LF and CRLF as separate DataRows. Every `VerifyCodeFixWithEndOfLine` and `Verify` re-analyzes the fixed source, which checks one-pass convergence (FC-007, FC-017).

## Tests

"Fails now" means it fails on the right difference. Each failure was read from the diff. Only the lines the requirement changes differ, or the fix is offered where the requirement withholds it. Each test has its LF and CRLF rows, and documentation-mode tests also have parsed and not-parsed rows.

### RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixKeepsAOneLineDocumentationCommentAboveAMember (RH5404-003 example, issue input) | RH5404-003, FMT-PIPE-037, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails now (summary spread over 3 lines) |
| FixMovesTheLinesAboveAMemberWithTheMember (FMT-PIPE-037 example 1, change doc 2) | FMT-PIPE-037, RH5404-003, FMT-INDENT-009, FMT-INDENT-010 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesTheFirstLineOfACommentThatSpansLinesAboveAMemberAndKeepsTheColumnOfItsLaterLine (example 2, change doc 3) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesTheLinesAboveAMemberByTheShiftOfItsFirstTokenBehindACommentOnItsLine (example 3, change doc 11, skeptic row 20) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixLaysOutADocumentationCommentWrittenBehindAMemberAndACommentInFrontOfTheClosingBrace (example 4, *Unchanged*) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | passes now (other side) |
| FixLaysOutOnlyTheLinesAboveAMemberThatWouldLandLeftOfTheDeclarationsLine (example 5, change doc 4) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now (`// d` laid out) |
| FixLaysOutACommentAboveAMemberOneColumnLeftOfTheDeclarationsLine (land-left boundary, one column left, FC-003) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | passes now |
| FixKeepsTheLinesAboveAMemberWhenOnlyLinesThatKeepTheirColumnStandLeftOfTheDeclarationsLine (a column-0 comment and `#pragma` do not count, skeptic row 21) | FMT-PIPE-037, RH5404-003, FMT-INDENT-009 | VerifyCodeFixWithEndOfLine | fails now |
| FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode (a part that falls back takes its lines above along). Blank line in front of `// c`: today's, decided by the phases | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | passes now (other side) |
| FixKeepsTheColumnsOfAnIndentedConditionalDirectiveAndItsDisabledTextAboveAMemberThatMoves (skeptic row 9, indented `#if`) | FMT-PIPE-037, RH5404-003, FMT-INDENT-009 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesARegionDirectiveAboveOneMemberAndAnEndRegionDirectiveAboveTheNextWithTheirMembers (skeptic row 10; the blank line between parts stays) | FMT-PIPE-037, RH5404-003, FMT-INDENT-010 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesEveryLineOfADocumentationCommentThatSpansLinesWithTheMember (skeptic row 4) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixKeepsADocumentationCommentInColumnZeroAboveAMemberThatMoves (skeptic rows 5, 6) | FMT-PIPE-037, RH5404-003 | Verify + documentation-mode transform | fails now (parsed and not parsed) |
| FixKeepsTheTextOfADocumentationCommentAboveAMemberWithoutAttributesWhetherParsedOrNot (ownership matrix: `///`, no attributes) | FMT-PIPE-037, RH5404-003 | same | fails now |
| FixMovesTheFirstLineOfADelimitedDocumentationCommentAboveAMemberAndKeepsTheColumnOfItsLaterLine (skeptic row 7; ownership: `/** */`, no attributes) | FMT-PIPE-037, RH5404-003 | same | fails now |
| FixMovesADocumentationCommentInFrontOfTheFirstAttributeListWithTheMember (ownership: `///`, first attribute list) | FMT-PIPE-037, RH5404-003 | same | fails now |
| FixMovesADelimitedDocumentationCommentInFrontOfTheFirstAttributeListWithTheMember (ownership: `/** */`, first attribute list) | FMT-PIPE-037, RH5404-003 | same | fails now |
| FixMovesACommentAboveTheAttributeListThatStartsAMemberWithTheMember (skeptic row 13) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixKeepsABlockCommentAndADocumentationCommentOnOneLineAboveAMemberAsOneLine (skeptic row 8) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixKeepsTheColumnAndTheTabBetweenTheTokensOfAPragmaLineAboveAMember (skeptic row 11) | FMT-PIPE-037, RH5404-003, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine + ExpandWhitespaceMarkers | fails now |
| FixKeepsTheEndOfLineCommentOfTheMemberInFrontAndMovesTheCommentAboveTheNextMember (skeptic row 12, FC-021) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesACommentInTheMembersColumnWithAMemberWrittenOffItsColumn (change doc 9, skeptic row 1) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesARegionDirectiveInTheMembersColumnWithAMemberWrittenOffItsColumn (change doc 10, skeptic row 2) | FMT-PIPE-037, RH5404-003, FMT-INDENT-010 | VerifyCodeFixWithEndOfLine | fails now |
| FixMovesACommentAboveAnEnumMemberWithTheEnumMember (parents matrix: enum member). Blank line after `A,`: today's, phases' gap behind a comma | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | fails now |
| FixAllMovesTheLinesAboveTheMembersOfAnOuterAndANestedTypeWithTheirMembers (skeptic row 22) | FMT-PIPE-037, RH5404-003, SHARED-FIX-002 | VerifyFixAllInOneIterationWithEndOfLine | fails now |
| NoFixIsOfferedForATabInFrontOfACommentAboveAMember (SHARED-FIX-013 example, shift 0) | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails now (fix offered) |
| FixIsOfferedForATabInFrontOfAPragmaLineAboveAMemberAndKeepsTheTab (SHARED-FIX-013 example, other side) | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine + markers | fails now (tab dropped, line moved to column 0) |
| NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails now |
| NoFixIsOfferedForATabInFrontOfTheFirstLineOfACommentThatSpansLinesAboveAMember | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails now |
| NoFixIsOfferedForATabInFrontOfARegionDirectiveAboveAMember | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails now |
| NoFixIsOfferedForATabInFrontOfACommentAboveAMemberThatSpansLines ("whether or not the part spans lines") | SHARED-FIX-013 | VerifyNoCodeFixIsOffered | fails now |
| FixIsOfferedForATabInFrontOfTheLaterLineOfACommentThatSpansLinesAboveAMemberAndKeepsTheTab | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine + markers | passes now (must stay) |
| FixIsOfferedForATabInFrontOfDisabledTextAboveAMemberAndKeepsTheTab | SHARED-FIX-013, FMT-PIPE-037 | same | passes now (must stay) |
| FixIsOfferedForATabOnABlankLineAboveAMember. The blank line's content is today's (empty): FMT-PIPE-037 does not decide blank lines | SHARED-FIX-013 | same | passes now (must stay) |
| FixIsOfferedForATabInFrontOfAMemberBehindADocumentationCommentWrittenBehindCode (skeptic row 18) | SHARED-FIX-013, FMT-PIPE-037 | same | passes now (must stay) |
| FixIsOfferedForATabInFrontOfACommentAboveTheReportedDeclaration (target's own leading trivia) | SHARED-FIX-013 | same | passes now (must stay) |
| FixAllCorrectsEveryDiagnostic (inherited; `GetFixAllScenario`: two classes, a comment above the second member of each) | SHARED-FIX-002 (base) | BatchCodeFixTestsBase | fails now |

### Other classes

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests.FixMovesACommentAboveAStatementOfTheOtherBlockWithTheStatement (change doc 6) | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | fails now |
| ….FixLaysOutACommentAboveTheElseAndMovesACommentAboveAStatementOfTheElseBlockWithTheStatement (skeptic row 14). `// c` and the blank line in front of it: today's, a comment in front of a target token | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | fails now (only `// d`) |
| ….FixAllCorrectsEveryDiagnostic (inherited; scenario: change doc 6 twice) | SHARED-FIX-002 (base) | BatchCodeFixTestsBase | fails now |
| RH5417…AnalyzerTests.FixMovesACommentAboveAStatementOfTheOtherAccessorWithTheStatement (change doc 7) | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | fails now |
| RH5417…AnalyzerTests.FixLaysOutACommentAboveTheSetAccessorAndMovesACommentAboveItsStatementWithTheStatement (skeptic row 15; `// c` as today) | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | fails now (only `// d`) |
| RH5305…AnalyzerTests.FixMovesACommentAboveAnElementWithTheElement (SHARED-FIX-013 example, change doc 5) | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | fails now |
| RH5303…AnalyzerTests.FixLaysOutACommentAboveAnElementWithTheElements (RH5303-005 example) | RH5303-005, SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | passes now (must stay) |
| RH5303…AnalyzerTests.FixLaysOutAPragmaLineAboveAnElementWithTheElements (skeptic row 16) | RH5303-005, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | passes now (must stay) |
| RH5303…AnalyzerTests.FixIsOfferedForATabInFrontOfACommentAboveAnElement (skeptic row 17) | RH5303-005, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine + markers | passes now (must stay) |
| RH5304…AnalyzerTests.FixLaysOutACommentAboveAnElementWithTheElements (RH5304-004 example) | RH5304-004, SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLine | passes now (must stay) |
| RH5404ElementMustNotBeOnSingleLineCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfMembers (400 and 3200 members, each with a comment above; ratio bound 20) | FC-046 (no tag) | own harness, copied from the RH5101 cost test | fails now on its output assertion. With the output assertion removed for one local run (restored, not committed), today's ratio was 8.5 (LF) and 8.3 to 9.9 (CRLF), so the bound is not tripped today |

### Changed existing test

- `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers`: the expected output now keeps `/// <summary>e</summary>` on one line. Tag FMT-PIPE-037 added. Summary reworded from "laid out as the formatter lays it out" to "keeps its text". Fails now. Skeptic row 3 named it as the test to update rather than duplicate.

### Existing tests checked and left

I ran `/tmp/ti2181/scan.py` over every test of the RH5404 (both classes), RH5403, RH5417, and RH5305 fixes whose input has a line that starts with a comment or a directive. It found 34 such tests. I compared each of them with FMT-PIPE-037. Each one is either the target's own leading trivia, a line inside a part, a token of the target, or a line above a part that does not move with a shift of 0 and keeps its column, so its output does not change. Examples: `VerifyFixKeepsTheColumnOfACommentInAnotherColumnThanTheStatement` and `VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheDeclaration` (target trivia), `FixMovesTheCommentLinesInsideAStatementWithIt` (inside a part), `FixInsertsNoBlankLineAboveACommentBetweenTwoStatements` (shift 0), `VerifyDirectiveInABodyWhoseFirstMemberSharesTheOpeningBraceLineIsKeptByTheFix` and the three `RH5404…AnotherBuildTests` (column-0 directives, shift 0), and `VerifyFixLeavesNoBlankLineAboveTheFirstCommentOfTheCollectionExpression` (comment in the element's column, so it moves the same as today). The RH5303/RH5304 tests are unaffected by definition, because those fixes do not ask. `ReihitsuFormatterLayoutOnlyModeTests` passes no flag and has no lines above its parts.

## Not covered, and why

- **Direct `FormatNodeInDocumentAsync` tests of FMT-PIPE-037.** Not written. How a caller asks is an API decision of the implementation that no requirement fixes, and RH5404 is the requirement's own named caller (`sdd/policy.md`, *Supported inputs*: tests may call through the caller). The not-asked side is covered by RH5303/RH5304 and by the unchanged layout-only-mode tests.
- **Second formatting pass / formatter idempotency (FC-010).** The changed mode runs only through a code fix. After the fix the rule no longer reports, as every `Verify` checks, so no second application exists. Whole-document formatting does not change (change doc, *What stays*), and `FormatterSelfHostingTests` covers it.
- **Combined pipeline with a neighbour phase.** No new phase interaction. The documentation-comment and indentation phases are exercised through the fix outputs above.
- **RH5403 `try` and `if`-block parents, and RH5417 getter/function bodies.** Both providers get their parts from `ConstructPartsCodeFixUtilities.GetStatementParts` (`rg -n "GetStatementParts" src`: RH5403 and RH5417 providers), so a single call site serves every block kind. One test per rule covers them.
- **RH5101, RH5102, RH5107, RH5109, RH5306, RH5307, RH5308.** These do not reach the case (change doc *What*, skeptic *Mechanism*). Their existing withholding tests already pin that.
- **Failure classes that cannot reach the change.** FC-006, FC-022 to FC-026, FC-029, FC-036, and FC-045 do not apply: there is no semantic rewrite, rename, literal, or type reading. FC-018 does not apply: this is not a naming fix. FC-038 to FC-043 do not apply: no shape is declared unsupported. FC-009 is covered by the withheld and offered tab tests. The matrices for *removed token*, *tokens that touch*, *picking the last element*, *converted type*, and *anchor token* also do not apply: no token is removed or built, nothing is picked by position, no type is read, and no analyzer computes a column.
- **Ownership matrix, positions between attribute lists and between modifiers.** These lie inside the part, which is part code that the change does not touch (skeptic *Breaking inputs*).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineCodeFixCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces|FullyQualifiedName~RH5305CollectionExpressions|FullyQualifiedName~RH5303CollectionInitializer|FullyQualifiedName~RH5304NestedCollection"
scripts/test.sh --project architecture
```

Results on 1589d43, before any production change:
- The last analyzer filter gives 81 failed and 674 passed. The 81 failures are exactly the tests and rows marked "fails now", counted per row.
- `scripts/test.sh --project architecture` gives 295 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-PIPE-037.

## Follow-up candidates

_None._

Role: test implementer
Commit: 0d7d76c
Verdict: #1773: tests written; #1443: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the SHARED-FIX-007 and RH5417-003 examples and sentences in the spec diff (`git diff e9b2395 0d7d76c -- sdd/specs`), from the change doc `sdd/changes/2026-12/shared-line-scope.md`, and, for the lines the change does not touch (the member's laid-out body), from today's output measured with `scripts/apply-fix.sh` on 0d7d76c (production code equals `main` e9b2395). The keep-side coverage follows `00-lead.md` *Decisions taken* row 9: one test per keep-side mechanism, LF and CRLF.

Every test runs under LF and CRLF. `VerifyCodeFixWithEndOfLine` checks the markup diagnostics, the iterative and Fix All result, and a single raw application (one-pass convergence, FC-007); `VerifyEachCodeFixWithEndOfLine` applies the single fixes in document order; `VerifyFixAllInOneIterationWithEndOfLine` adds one Fix All iteration equal to the single fixes (SHARED-FIX-002).

## thoenissen/Reihitsu#1773

### Tests

All pass on 0d7d76c, as the change doc states no output changes. Each one fails if the shared-line rule (or the brace move of #1443) is applied to that fix.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzerTests.FixKeepsTheMemberAndTheClosingBraceOnTheLineOfTheFixedMember` (spec example: gap fix; member and brace behind kept) | SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.FixKeepsTheMemberBehindADeclaratorAndSeparatesTheMemberBehindAProperty` (spec example: declarator keeps, property separates) | SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests.FixKeepsTheMemberInFrontAndTheClosingBraceBehindOnTheMethodsLine` (parameter-list mechanism) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH4106PrivateFieldCasingAnalyzerTests.FixKeepsTheMemberAndTheClosingBraceBehindTheRenamedField` (rename) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests.FixKeepsTheMemberInFrontAndTheClosingBraceBehindOnTheReorderedMembersLine` (modifier reorder; the skeptic's literal-reading case) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |

### Not covered, and why

- RH5111 on an enum member with a member in front: pinned by `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests.VerifyEnumMemberBehindAnotherEnumMemberAndSeveralSpacesKeepsTheWrappedOperatorUnderTheValue` (skeptic's coverage check, re-read).
- RH5111 on a property, member in front / behind: pinned by `RH5111…AnalyzerTests.VerifyFixGivesAPropertyThatSharesItsLineWithAFieldInFrontALineOfItsOwn` and `…BehindItALineOfItsOwn`.
- RH6023, RH5106, RH5107, RH5109: same mechanism as RH6024 and RH5105 respectively (row 9: one test per mechanism, not per fix).
- RH5113 on the separating side: pinned by `RH5113…AnalyzerTests.VerifyFixGivesADeclarationThatSharesItsLineWithAMemberInFrontALineOfItsOwn` and `VerifyFixSeparatesADeclarationFromAMemberInFrontAcrossAComment`.
- The list of fixes as a whole is not tested by enumeration beyond the representatives under #1443: the spec makes the list normative; the auditor checks it against `rg FormatMemberOnLinesOfItsOwnAsync src`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Tests

New class `tests/Reihitsu.Analyzer.Test/Formatting/RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests.cs` (`BatchCodeFixTestsBase`; its `GetFixAllScenario` is two methods and the brace on one line, so the inherited Fix All test `FixAllCorrectsEveryDiagnostic` also fails today). Every "fail" below was watched failing on 0d7d76c, and every failure diff is only the brace (or braces) left behind on the member's last line, e.g. `-    }` / `+    } }` / `-}` — no other line differs.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `…ClosingBraceTests.FixGivesTheClosingBraceOfTheTypeBehindTheMemberALineOfItsOwn` (RH5417-003 example) | RH5417-003, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `…ClosingBraceTests.FixSeparatesTheMemberInFrontAndTheClosingBraceBehind` (spec example) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesSeveralClosingBracesBehindTheMemberLinesOfTheirOwn` (spec example; `} } }`, FC-026) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceOfATypeWithItsOpeningBraceOnItsHeadLineALineOfItsOwn` (spec example, K&R one-line head) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceOfATypeWithAWrappedHeadTheColumnOfTheTypesFirstLine` (spec example, row 6; brace col 0, not 4) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceTheColumnOfTheTypesLineAndNotOfTheOpeningBracesLine` (`class C⏎  {`: col 0, skeptic's neighbour cell) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceOfATypeWithAttributesTheColumnOfItsFirstAttributeList` (`[System.Obsolete]` at col 0, `  class C`: brace col 0) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixRepeatsATabInFrontOfTheOwnersLineForTheMovedBrace` (tab bytes; `\t}` then `}`) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceOfEachKindOfTypeALineOfItsOwn` (struct, interface, record, record struct) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBracesOfAnExtensionBlockAndItsTypeLinesOfTheirOwn` | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceOfATypeInAFileScopedNamespaceALineOfItsOwn` | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixGivesTheClosingBraceBehindAPropertysAccessorListALineOfItsOwn` | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixKeepsTheSemicolonBehindTheMovedClosingBrace` (`};` → `}` / `};`) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixKeepsACommentInTheGapBehindTheMemberAndMovesTheClosingBrace` (spec example `/* c */`) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixKeepsAnEndOfLineCommentBehindTheMovedClosingBrace` (change doc `} // c`) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixPlacesTheLineBreakInFrontOfTheBraceByTheOwnerOfADelimitedDocumentationComment` (`/** c */` in the gap; Parse and Diagnose: `    }⏎/** c */ }`; None: `    } /** c */⏎}`; FC-040) | SHARED-FIX-007 | `Verify` with `ApplyDocumentationModeToTestProject`, `ConvertEndOfLine` | fail |
| `…ClosingBraceTests.FixKeepsAMemberOfTheOuterListBehindTheMovedClosingBraceOfANestedType` (spec example `} int _x; }`) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `…ClosingBraceTests.FixAllGivesTwoMembersAndTheClosingBraceOnOneLineLinesOfTheirOwn` (FC-008) | SHARED-FIX-007 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `…ClosingBraceTests.FixAllAcrossANestedTypeGivesEachClosingBraceALineOfItsOwn` (skeptic row 21; both orders traced to the same result) | SHARED-FIX-007 | same | fail |
| `…ClosingBraceTests.FixAllCorrectsEveryDiagnostic` (inherited, from `GetFixAllScenario`) | — | `BatchCodeFixTestsBase` | fail |
| `…ClosingBraceTests.FixKeepsAClosingBraceBehindAnotherMemberThanTheFixedOne` (spec example, other side) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |
| `…ClosingBraceTests.FixKeepsTheClosingBraceBehindTheLastOfThreeMembersOnTheFixedMembersLine` (*Picking the last element*, three elements) | SHARED-FIX-007 | same | pass |
| `…ClosingBraceTests.FixKeepsAClosingBraceBehindAMultiLineComment` (spec example, other side; FC-003) | SHARED-FIX-007 | same | pass |
| `…ClosingBraceTests.FixKeepsTheClosingBraceWhereTheChainStartsOnTheTailOfAComment` (chain not on a member line) | SHARED-FIX-007 | same | pass |
| `…ClosingBraceTests.FixKeepsADirectiveInTheGapInFrontOfTheClosingBrace` (`#if DEBUG … #endif` in the gap; FC-019) | SHARED-FIX-007 | same | pass |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.FixGivesTheClosingBraceOfTheTypeBehindTheConvertedMethodALineOfItsOwn` (change doc example; direct caller) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.FixGivesTheClosingBraceOfTheTypeBehindTheConvertedOperatorALineOfItsOwn` (`ExpressionBodyToBlockCodeFixProviderBase` path) | SHARED-FIX-007 | same | fail |
| `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.FixGivesTheClosingBraceOfTheTypeBehindTheConvertedPropertyALineOfItsOwn` (`GetOnlyMemberExpressionBodyCodeFixProviderBase` path) | SHARED-FIX-007 | same | fail |
| `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceBehindTheConvertedClassALineOfItsOwn` (`EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` path) | SHARED-FIX-007 | same | fail |
| `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests.FixGivesTheClosingBraceOfTheTypeBehindTheCreatedFieldALineOfItsOwn` (replaced declaration) | SHARED-FIX-007 | same | fail |
| `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.FixGivesTheClosingBraceThatTheMovedSemicolonReachesALineOfItsOwn` (change doc example; own `formatAsync`) | SHARED-FIX-007 | same | fail |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceOnALineTheFixDoesNotEditALineOfItsOwn` (spec example, row 7) | SHARED-FIX-007 | same | fail |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceBehindTheLaidOutTypeALineOfItsOwn` (change doc example) | SHARED-FIX-007 | same | fail |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.FixGivesTheClosingBraceOfTheTypeBehindAPropertyALineOfItsOwn` (property branch of RH5111) | SHARED-FIX-007 | same | fail |
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.FixKeepsTheClosingBraceOfTheTypeBehindAFieldsDeclarator` (declarator branch, other side) | SHARED-FIX-007 | same | pass |
| `RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests.FixSeparatesTheMemberInFrontAndKeepsTheClosingBraceBehindTheConstructor` (SHARED-ATTR-026 exception; change doc *Unchanged*) | SHARED-FIX-007 | same | pass |
| `RH7101DoNotCombineFieldsAnalyzerTests.FixSeparatesTheFieldsAndKeepsTheClosingBraceBehindTheLastMember` (RH7101-004 exception) | SHARED-FIX-007 | same | pass |

Existing tests whose output the change could alter: I searched every test file of the listed fixes (`RH2001*`, `RH3202*`–`RH3207*`, `RH3209*`, `RH3210*`, `RH5110*`, `RH5111*`, `RH5113*`, `RH5401*`, `RH5404*`, `RH5408*`, `RH5412*`–`RH5419*`) with `rg` for a line ending in a closing brace behind code (`[;}]\s+(/\*…\*/)?\}+;?`) and for brace runs (`^\s+\}( \})+;?$`). Every hit is either an input (the RH5404 `LinesAboveMembers` tests, where the brace is the fixed type's own), an expression context (RH5111 `} };` in an initializer, `}; int  y = x; };` in a lambda), an enum (`VerifyEnumMemberBehindTheOpeningBraceStays…`), or a chain that starts on a type header, which stays under the new text: `RH5417…AnalyzerTests.FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine`, `FixLeavesTheMembersOnTheLinesOfAMemberOfATypeWrittenOnOneLine`, `RH3202…ChainedMemberTests.FixLeavesAMethodWhoseChainStartsOnTheConstraintClauseOfTheContainingType`. I changed no existing test.

### Not covered, and why

- Spec example `class C { void M() {|RH5417:{|} } }` (type on one line, brace stays): pinned by `RH5417…AnalyzerTests.FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine` (`class C { int _x; void M() { } }` → `} }`), the same cell with a member in front.
- Remaining callers of `FormatMemberOnLinesOfItsOwnAsync` (RH3203, RH3206, RH3207, RH3210, RH5401, RH5408, RH5413–RH5416, RH5418, RH5419): `rg FormatMemberOnLinesOfItsOwnAsync src` shows four paths — direct calls with the default formatter step, `ExpressionBodyToBlockCodeFixProviderBase`, `GetOnlyMemberExpressionBodyCodeFixProviderBase`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` — plus the callers with their own step or node (RH2001, RH5110, RH5113, RH5111 property). One representative per path and per own step is tested (FC-016); the remaining fixes reach the helper through one of these.
- RH5404 on a type nested in a class (skeptic row 5): `C` is itself reported by RH5404, so the cell tests two diagnostics' interplay rather than the brace; the RH5404 path is covered by the namespace test.
- A top-level-statements file (skeptic row 24): the class there is a compilation-unit member as in `FixGivesTheClosingBraceOfTheTypeBehindTheMemberALineOfItsOwn`; the global statements stand before the type and are not on the brace's line. A file-scoped namespace is tested.
- Union declarations (RH5418, brace owner): the empty-type base is tested through RH5412; RH5418's input is a semicolon conversion of an empty type, the same path.
- RH5204 / RH5404 re-analysis of the results (skeptic row 25, FC-007/FC-013): the expected outputs are pinned exactly; the spec author ran `--diagnostics-only RH5204` and `RH5404` on these outputs (`04-spec-author.md`) with no diagnostic. No test runs those analyzers on a fixed text, since that would test the analyzers on a constant, not the fix.
- A directive on the brace's line: a directive must start its line, so a gap on one line cannot hold one; the directive cell is the gap across lines (`FixKeepsADirectiveInTheGapInFrontOfTheClosingBrace`).
- Formatter phases, `ReihitsuFormatter` entry points, analyzers: not changed by the spec diff (skeptic *Surfaces*); no formatter test.
- FC-018, FC-036 (renames): RH4106 is used only as a keep-side mechanism; the Renamer path is not changed. FC-022/FC-023/FC-045/FC-046: no literal, identifier, type, or cost dimension in the change; the brace chain outward is bounded by the nesting of the line.
- Unsupported-shape classes (FC-038–FC-043): no shape is declared (skeptic *Refuse option*).

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` over all 16 changed test files: one file reformatted (the new class), the rest unchanged.
- `scripts/test.sh --project architecture`: passed, 302 of 302.
- On 0d7d76c: the #1443 "fail" tests above fail (62 failing test cases, counting each line ending and DataRow), every keep-side and other-side test passes (26 cases in the second command below).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~FixKeepsTheMemberBehindADeclaratorAndSeparatesTheMemberBehindAProperty|FullyQualifiedName~FixKeepsTheMemberAndTheClosingBraceOnTheLineOfTheFixedMember|FullyQualifiedName~FixKeepsTheMemberInFrontAndTheClosingBraceBehindOnTheMethodsLine|FullyQualifiedName~FixKeepsTheMemberAndTheClosingBraceBehindTheRenamedField|FullyQualifiedName~FixKeepsTheMemberInFrontAndTheClosingBraceBehindOnTheReorderedMembersLine|FullyQualifiedName~FixSeparatesTheMemberInFrontAndKeepsTheClosingBraceBehindTheConstructor|FullyQualifiedName~FixSeparatesTheFieldsAndKeepsTheClosingBraceBehindTheLastMember|FullyQualifiedName~FixKeepsTheClosingBraceOfTheTypeBehindAFieldsDeclarator|FullyQualifiedName~FixKeepsAClosingBraceBehindAnotherMemberThanTheFixedOne|FullyQualifiedName~FixKeepsTheClosingBraceBehindTheLastOfThreeMembersOnTheFixedMembersLine|FullyQualifiedName~FixKeepsAClosingBraceBehindAMultiLineComment|FullyQualifiedName~FixKeepsTheClosingBraceWhereTheChainStartsOnTheTailOfAComment|FullyQualifiedName~FixKeepsADirectiveInTheGapInFrontOfTheClosingBrace"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~FixGivesTheClosingBrace|FullyQualifiedName~FixKeepsTheSemicolonBehindTheMovedClosingBrace|FullyQualifiedName~FixAllGivesTwoMembersAndTheClosingBrace|FullyQualifiedName~FixAllAcrossANestedType"
```

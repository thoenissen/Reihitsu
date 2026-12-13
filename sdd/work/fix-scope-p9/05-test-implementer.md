Role: test implementer
Commit: 498e303
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the accepted change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`, the spec diff `035a71b..498e303`, and `00-lead.md` decisions 1–14. Where a requirement says "as on `main`" or "as the formatter lays out that gap", I measured `main`'s output with `scripts/apply-fix.sh` on a fixture whose other code was already formatted, so the two sides agree. Production code is untouched: `src/` equals 498e303.

## Tests

"Fails on HEAD" means the test fails on 498e303 for the difference the change doc names. I read every failure message: each one is the respaced header, the formatted body, the split attribute list, the removed semicolon, or a fix that is offered where the test expects it withheld. None is a compile error or a harness artifact. "Passes on HEAD" marks a boundary or stable-code cell whose output the change keeps. Every test with a `DataRow` for LF and CRLF runs under both.

### RH5110

`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests` is a new class with its own Fix All scenario. The old class went over RH2111's 3000-line limit, so I moved the semicolon tests I rewrote into this class.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfCodeAroundTheClauseIsKept` | RH5110-003, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheStatementsOfTheBodyWithoutBlankLines` (change doc §1) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfAnExpressionBodyBehindTheClauseIsKept` (method and local function) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfAnOpeningBraceOnTheClausesLineIsReportedWithoutCodeFix` | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyNoFixIsOfferedForAnOpeningBraceBehindACommentOnTheClausesLine` | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyAnOpeningBraceOnTheLineOfTheLastOfTwoClausesWithholdsTheFixOnlyThere` (both sides of the brace condition) | RH5110-003 / FC-003 | `VerifyNoCodeFixIsOffered` + `VerifyCodeFixWithEndOfLine` | fails on HEAD (withheld side; the offered side equals HEAD's output, measured) |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfABodyOnALaterLineIsPlacedAsTheFormatterPlacesIt` (decision 8) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | passes on HEAD (spec: as on `main`) |
| `CodeAroundTheClausesTests.VerifyFixMovesABodyInAnotherColumnAsOnePieceWithItsOpeningBrace` | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfAnEmptyClassAndAKeptSemicolonIsFixed` | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheHeaderAndTheBodiesOfAnEmptyClassAClassWithASemicolonAndANestedEnum` (§4) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfShapesTheFormatterRefusesInTheKeptCodeIsFixed` (§12, decision 4) | RH5110-003, SHARED-FIX-010 / FC-043 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyNoFixIsOfferedForACommentInFrontOfTheArrowOnTheClausesLine` (refused shape in a laid-out gap) | RH5110-003, SHARED-FIX-010 / FC-043 | `VerifyNoCodeFixIsOffered` | passes on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsASemicolonBehindACommentOnTheClausesLine` | RH5110-003 / FC-021 | `VerifyCodeFixWithEndOfLine` | passes on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsALineCommentBehindTheLastClause` | RH5110-003 / FC-019, FC-021 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsADelimitedCommentOnALineOfItsOwnInFrontOfTheBody` (`/* */` and `/** */`) | RH5110-003 / FC-019 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsDirectivesInFrontOfTheBody` (`#if`/`#endif`, `#pragma`) | RH5110-003 / FC-020 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsAnAttributeListThatHoldsSeveralAttributes` (§14) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheHeaderInFrontOfTheClauseAndLaysOutTheConstraints` (the RH5404 result that RH5110 still reports; skeptic 03's FC-007 pair) | RH5110-003 / FC-007 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheSemicolonOnALineOfItsOwnBehindTheClass` (was `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheMembersOfANestedEnumOnTheirLine` (was `VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyNoFixIsOfferedForAOneLineClassWithASemicolonOnItsBraceLine` (was `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass`) | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheCommentsInFrontOfTheSemicolonsOfTwoClasses` (was `VerifyNoFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon`) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsAnOwnLineCommentInFrontOfTheSemicolon` (was `…OwnLineCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifySpecificationExampleOfLineCommentBehindTheBraceIsFixedAndKept` (was `…IsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsABlockCommentInFrontOfTheSemicolon` (was `…BlockCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsADirectiveInFrontOfTheSemicolon` (was `…DirectiveInFrontOfTheSemicolonIsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsDisabledTextInFrontOfTheSemicolon` (was `VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheSemicolonWithACommentBehindIt` (was `VerifySpecificationExampleOfCommentBehindTheSemicolonIsFixed`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyFixKeepsTheCommentInFrontOfTheSemicolonOfANestedClass` (was `…CommentInFrontOfTheSemicolonOfANestedClassIsFixed`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `CodeAroundTheClausesTests.VerifyNoFixIsOfferedForANestedOneLineClassWithASemicolonBehindIt` (was `VerifyFixOfNestedClassRemovesItsSemicolon`) | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `CodeAroundTheClausesTests.FixAllCorrectsEveryDiagnostic` (inherited, tagged by the base class) | SHARED-FIX-001, SHARED-FIX-002 / FC-008 | `GetFixAllScenario` | fails on HEAD |
| `AnalyzerTests.VerifyFixIsOfferedForACommentBetweenTheReturnTypeAndTheName` (was `VerifyNoFixIsOffered…`) | RH5110-003, SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.FixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses` (was `NoFixIsOffered…`) | RH5110-003, SHARED-FIX-010 | `Verify` | fails on HEAD |
| `AnalyzerTests.FixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside` (was `NoFixIsOffered…`) | RH5110-003, SHARED-FIX-010 | `Verify` | fails on HEAD |
| `AnalyzerTests.FixKeepsACombinedFieldBehindARegionOfTheConstrainedType` (was `FixSplitsACombinedField…`) | RH5110-003 | `Verify` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsABlockCommentInFrontOfTheSemicolonOfAnExtensionBlock` (was `…IsReportedWithoutCodeFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsTheSemicolonOfAnExtensionBlockWithACommentBehindIt` (was `VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.VerifyNoFixIsOfferedForAClassBetweenTwoFieldsWithItsBraceOnTheClausesLine` (was `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment`) | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsTheWrappedParameterListOfAnIndexerOfTheType` (was `VerifyFixJoinsTheWrappedParameterList…`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.VerifyFixesOfTwoTypesKeepTheWrappedParameterListsOfTheirIndexers` (was `…JoinTheWrappedParameterLists…`) | RH5110-003 | `Verify` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsTheLineBreakBehindAnAttributeListInTheParameterList` (was `VerifyFixLeavesTheParameterListOnOneLineWhen…`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.VerifyNoFixIsOfferedForACommentInFrontOfTheArrow` (retagged; summary rewritten) | RH5110-003, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | passes on HEAD |
| `AnalyzerTests.VerifyFixIsOfferedFor{AClass,ANestedClass,ARecord}WithoutBraces…` and `…WithDisabledTextInFrontOfItsSemicolon` (4 tests: RH5110-005 tag dropped, summaries rewritten) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes on HEAD |
| `AnotherBuildTests.VerifyFixKeepsTheSemicolonOfANestedClassThatAnotherBuildReadsDifferently` (was `VerifySpecificationExampleOfKeptSemicolonOfANestedClassIsFixed`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes on HEAD |
| `AnotherBuildTests.VerifyEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix`, `…NestedEmptyClass…`, `VerifySemicolonOfANestedClassWithADirectiveInsideStaysInTheFix`, `VerifyOwnSemicolonOfAClassWithADirectiveInsideStaysInTheFix` (retagged from FMT-STRUCT-018/031; `ReihitsuFormatterNodeClosingBraceSemicolonTests` pins those requirements at the formatter level) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes on HEAD |

`AnalyzerTests.GetFixAllScenario`: I replaced only the comment, which described the old fix's overlap. The expected text and `NumberOfFixAllIterations = 1` are unchanged.

### RH5403

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderTests.VerifySpecificationExampleOfTheHeaderALambdaInItAndTheCodeBehindADoBlockIsKept` | RH5403-003, SHARED-FIX-006 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyAnAnonymousMethodInTheHeaderIsKept` | RH5403-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifySpecificationExampleOfTheHeaderOfAnElseIfIsKept` | RH5403-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyTheHeaderOfAnElseIfWhoseBlockIsReportedIsKept` (§7) | RH5403-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyTheHeadersAlongAnElseIfChainAreKept` (`if`/`else  if`/`else` chain) | RH5403-003 / FC-027 | `Verify` | fails on HEAD |
| `HeaderTests.VerifySpecificationExampleOfEmbeddedStatementsAndATrailingCommaIsKept` (§13, class T) | RH5403-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyTheHeadersOfUsingLockForAndForEachStatementsAreKept` | RH5403-003 / FC-016 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyACommentBetweenTheHeaderAndTheOpeningBraceStaysBehindTheHeader` (`/* */`, `//`) | RH5403-003 / FC-019, FC-021 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyADirectiveBetweenTheHeaderAndTheOpeningBraceStaysOnItsLines` | RH5403-003 / FC-020 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyAHeaderThatSpansLinesKeepsItsLines` (the no-tab side) | RH5403-003 / FC-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine` (§11) | RH5403-003, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `HeaderTests.FixAllCorrectsEveryDiagnostic` (inherited) | SHARED-FIX-001, SHARED-FIX-002 / FC-008 | `GetFixAllScenario` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsTheInOfAForEachWrittenDirectlyBehindADeconstruction` (was `VerifyFixWritesTheSpaceInFrontOfTheIn…`; FMT-SPACE-029 tag dropped, because `ForEachInSpacingTests.SpecExampleEveryLoopHeaderGetsOneSpaceInFrontOfIn` pins it) | RH5403-003 | `Verify` | fails on HEAD |
| `AnalyzerTests.FixOfAnElseIfWithAWrappedConditionKeepsTheWrappedLineAndPutsTheBracesUnderTheElse` (was `…KeepsTheAnchoredLine…`; `2))` stays in column 16) | RH5403-003, FMT-PIPE-036 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |

### RH5404

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderTests.VerifySpecificationExampleOfTheHeaderIsKept` (A, E, B) | RH5404-003, SHARED-FIX-006 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifySpecificationExampleOfAnAttributeListThatHoldsSeveralAttributesIsKept` | RH5404-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `HeaderTests.VerifyADocumentationCommentInTheHeaderStaysInFrontOfItsModifier` (parsed and not parsed) | RH5404-003 / FC-040, *Documentation-comment ownership* | `Verify` + `ApplyDocumentationModeNoneToTestProject` | fails on HEAD |
| `HeaderTests.VerifyALineBreakBehindTheColonOfTheBaseListIsJoined` (the no-tab side of §11, a join inside the header) | RH5404-003, FMT-PIPE-035 / FC-003 | `VerifyCodeFixWithEndOfLine` | passes on HEAD |
| `HeaderTests.VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine` (§11) | RH5404-003, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `HeaderTests.FixAllCorrectsEveryDiagnostic` (inherited) | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | fails on HEAD |
| `AnalyzerTests.FixOfSingleLineUnionKeepsItsAttributeListOnTheHeadersLine` (was `…SplitsItsAttributeListAsTheFormatterDoes`) | RH5404-003 | `Verify` | fails on HEAD |

### RH5417

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SignatureTests.VerifySpecificationExampleOfTheSignatureAndTheAccessorsModifiersIsKept` | RH5417-003, SHARED-FIX-006 | `Verify` | fails on HEAD |
| `SignatureTests.VerifyAParameterDefaultInTheSignatureIsKept` (§9 `N`) | RH5417-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `SignatureTests.VerifyAnAccessorWithoutABlockBodyKeepsItsCode` (`get  =>  _x;`) | RH5417-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |
| `SignatureTests.VerifyTheSignaturesOfOperatorsAndAFinalizerAreKept` | RH5417-003 / FC-016, FC-027 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `SignatureTests.VerifySpecificationExampleOfAnAttributeListAndAWrappedParameterListIsKept` (§14, §15) | RH5417-003 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `SignatureTests.VerifySpecificationExampleOfAConstructorInitializerIsKept` (§10) | RH5417-003, FMT-PIPE-035 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `SignatureTests.VerifyNoFixIsOfferedForASignatureThatSpansLinesWithATabInFrontOfALine` (§11) | RH5417-003, SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails on HEAD |
| `SignatureTests.FixAllCorrectsEveryDiagnostic` (inherited) | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsAWrappedInitializerColonAndJoinsAWrappedWhere` (was `VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere`; FMT-BREAK-055 tag dropped, because `ConstructorInitializerColonJoinTests` pins it) | RH5417-003, FMT-PIPE-035, FMT-BREAK-037 | `VerifyEachCodeFixWithEndOfLine` | fails on HEAD |
| `AnalyzerTests.VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt` (FMT-BREAK-055 tag replaced) | RH5417-003 | `VerifyCodeFixWithEndOfLine` | fails on HEAD |

### Formatter and Core

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Formatter.Test.Unit.ReihitsuFormatterDetachedRootTests.ElseIfTargetWithAWrappedConditionKeepsTheAnchoredLineUnderItsAnchor` (decision 14: FMT-PIPE-036's anchored-line coverage moves out of the RH5403 test; the `else if` is the target of `FormatNodeInDocumentAsync`, space and tab, LF and CRLF, second pass) | FMT-PIPE-036 | `AssertFormatsTarget` | passes on HEAD |
| `Reihitsu.Core.Test.EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests.HasMeaningfulTriviaInFrontOfSemicolon…` (2 tests; the RH5110-005 tag is dropped and RH5404-004 kept, because `HasMeaningfulTriviaInFrontOfSemicolon` still serves the RH5404 fix and the empty-type fixes) | RH5404-004 | — | passes on HEAD |

### Existing tests whose expectation changes, and how I found them

I did not rely only on the change doc's lists. A throwaway Roslyn script (outside the repository, since deleted) paired the raw-string input and expected output of every test method in the code-fix test classes of the four rules. It then printed every gap between two tokens whose text differs, apart from the gaps each rule now lays out. For RH5110 those are the clauses and the gaps next to them. For RH5403, RH5404, and RH5417 they are the gaps next to braces and between members or statements. I read every hit. Beyond the change doc's lists, I found three RH5110 tests that the new RH5110-003 changes:
- `VerifyFixJoinsTheWrappedParameterListOfAnIndexerOfTheType` and `VerifyFixesOfTwoTypesJoinTheWrappedParameterListsOfTheirIndexers`: the body keeps its code, and its later lines keep their offset, so the indexer's wrap stays.
- `VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList`: the code in front of the first clause keeps its lines, "also where formatting the document would … join a line break inside it".

The change doc's *Tests* lines do not name these three. Every other hit was a join or a move inside a part that the spec keeps, a SHARED-FIX-007 separation, or a member or enum-member separation. The script also confirmed that `VerifyFixJoinsTheNewGapsOfTheStatementsHeader`, `VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine`, `VerifyFixJoinsTheArrowOfASiblingAccessor`, and the RH5417 indexer-join tests are joins inside a part, which the spec keeps. I left them unchanged.

No `[Requirement("RH5110-005")]` is left in the test projects. `scripts/test.sh --project architecture` passes 302 of 302.

## Not covered, and why

- **RH5110, an expression body on a later line behind the last clause** (`int M<T>() where T : class⏎        => 1+2;`). RH5110-003 says that its first token "is placed as the formatter places it". Formatting the document turns a method's expression body into a block body, though, so no formatter placement of that `=>` exists to derive the value from. HEAD gives a block body. The lead's worklist already holds "measure once built". The value has to be measured on the implementation and decided before a test pins it.
- **RH5403, a comment line above the `else` part** (`}⏎ // c⏎else { a--; }`). HEAD inserts a blank line above `// c`. RH5403-003 does not say whether the lines above the new header and `else` parts stay with them (FMT-PIPE-037 leaves it to the caller), so no requirement decides the value. Rare shape (a comment between `}` and `else`); no corpus hit named.
- **RH5403, `/** c */` between the header and `{`.** HEAD writes `if (a > 0)⏎⏎/** c */ {` and leaves the brace behind the comment. That gap is the phases' (FMT-PIPE-035) and the change does not touch it, so I do not pin HEAD's odd output. See *Follow-up candidates*.
- **RH5404, a wrapped record parameter list in the header**, and **a comment in front of the removed brace of an empty type** (`[Obsolete]  public  class B /* c */ { }`). The skeptic asked to measure the first rather than derive it. For the second, no requirement states where the comment goes once the braces become `;`. Both need the implementation to measure.
- **Owner-level attribute-list merge (`[typevar: A][typevar: B]`) in an RH5417 or RH5110 header.** Rare (skeptic 03, not measured), and the attribute-list split cells already cover class T for attribute transforms.
- **`fixed` statement for RH5403.** It needs an unsafe compilation. The `using`, `lock`, `for`, `foreach`, `while`, `do`, and `if` chain cells cover the header parts.
- **Documentation-comment ownership for RH5417 and the RH5110 header.** Only the RH5404 cell (a `///` between an attribute list and the first modifier, parsed and not parsed) is pinned. All three fixes pass the header as one part that keeps its code, but I have no static proof that they share one call site, so the other two cells are a gap.
- **FC-046 (cost).** No test added. Whether the change adds a walk per node depends on the implementation. The existing `RH5404ElementMustNotBeOnSingleLineCodeFixCostTests` stays. The auditor checks the matrix against the built code.
- **Not reachable by this change:** FC-018 and FC-036 (no rename); FC-013 and FC-014 (no analyzer and no new rule); FC-038, FC-039, FC-041, and FC-042 (no shape declared unsupported); FC-045 (no type reading); FC-022 and FC-023 (literals and identifiers in a header are kept as written, so a kept part cannot change them).

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraints|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces"
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterDetachedRootTests"
scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests"
scripts/test.sh --configuration Debug --project architecture
```

On 498e303 plus these tests, the analyzer filter gives 131 failed and 781 passed (912 total). The 131 are the "fails on HEAD" rows, counted per data row. The formatter, core, and architecture runs pass. No RH2111 warning is left: the RH5110 analyzer test class was at 3052 lines of code before I split it.

## Follow-up candidates

- **RH5403 fix with a `/** */` comment between the header and the opening brace** (`if (a > 0) /** c */ { a++; }`). On HEAD, and after this change because the gap is the phases', the result is `if (a > 0)`, a blank line, then `/** c */ {` with the brace behind the comment. The fix converges and nothing is lost: no damage. No corpus hit (a documentation comment in a statement header is rare). → deferred register.

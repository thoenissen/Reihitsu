Role: test implementer
Commit: 6807c36
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. `02-spec-author.md`, `03-skeptic.md`, and `04-spec-author.md` name a scratch copy of the code (`/tmp/a2063`) and the two conditions it removes; I did not use it. Every expected value below comes from the text and examples of FMT-BREAK-069, FMT-BREAK-027, SHARED-ATTR-029, the RH55xx fix requirements, and the change doc (FC-035). For lines the change does not touch (bodies, columns of a `]` behind a directive or a line comment, the column of a wrapped type parameter), I took today's output from the failing run and checked that it differs from the expected text only in the gap behind a `]`.

"Expected now" is the result on the unchanged tree at 6807c36 (Release, `scripts/test.sh`). Every red test fails for the right reason. Either the fix is not offered, so the iterative verifier shows the source unchanged with the list still on the token's line, or the formatter output differs from the expected text only in the gap between a list's `]` and the next token. I checked each failure message in turn.

## Tests

Analyzer project, `tests/Reihitsu.Analyzer.Test/Formatting/` (code fixes):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5501…AnalyzerTests.VerifyCodeFixKeepsACommentBetweenTheListsBrackets` (LF, CRLF) — rewritten from `VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent` | RH5501-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | red: no fix |
| `RH5503…` same name, rewritten | RH5503-003, SHARED-ATTR-029 | same | red |
| `RH5505…` same name, rewritten | RH5505-003, SHARED-ATTR-029 | same | red |
| `RH5507…` same name, rewritten | RH5507-003, SHARED-ATTR-029 | same | red |
| `RH5509…` same name, rewritten | RH5509-003, SHARED-ATTR-029 | same | red |
| `RH5511…` same name, rewritten | RH5511-003, SHARED-ATTR-029 | same | red |
| `RH5513…` same name, rewritten | RH5513-004, SHARED-ATTR-029 | same | red |
| `RH5515…` same name, rewritten | RH5515-003, SHARED-ATTR-029 | same | red |
| `RH5517…` same name, rewritten (field; the formatter refuses it, the fix is offered) | RH5517-003, SHARED-ATTR-029 | same | red |
| `RH5519…` same name, rewritten (event field) | RH5519-003, SHARED-ATTR-029 | same | red |
| `RH5521…` same name, rewritten | RH5521-003, SHARED-ATTR-029 | same | red |
| `RH5523…` same name, rewritten | RH5523-003, SHARED-ATTR-029 | same | red |
| `RH5525…` same name, rewritten | RH5525-003, SHARED-ATTR-029 | same | red |
| `RH5527…` same name, rewritten | RH5527-003, SHARED-ATTR-029 | same | red |
| `RH5530…` same name, rewritten | RH5530-004, SHARED-ATTR-029 | same | red |
| `RH5505….VerifyCodeFixKeepsADirectiveBetweenTheListsBrackets` (LF, CRLF) — rewritten from `VerifyDiagnosticWithoutCodeFixWhenDirectiveIsInsideAttributeList` | RH5505-003, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | red |
| `RH5513….VerifyDiagnosticAndCodeFixWithDocumentationCommentInFrontOfList` — retagged from SHARED-ATTR-011 | RH5513-004, SHARED-ATTR-029 | `Verify` | green (unchanged behavior) |
| `RH5513….SpecificationExampleACommentOrDirectiveBetweenTheBracketsDoesNotWithholdTheFix` (LF, CRLF): block comment, line comment with `]` on a later line, `#if DEBUG` disabled text; single fixes and Fix All in one iteration | SHARED-ATTR-029, RH5513-004; FC-007, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `RH5513….VerifyCodeFixKeepsACommentInsideTheArgumentListOfTheListsAttribute` (LF, CRLF) | SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine` | red |
| `RH5513….VerifyCodeFixKeepsADelimitedDocumentationCommentBetweenTheListsBrackets` (`DocumentationMode` Parse, None) | SHARED-ATTR-029; FC-040 | `Verify` with a parse-options transform | red |
| `RH5513….VerifyFixAllPlacesTwoListsWithCommentsBetweenTheirBracketsOnLinesOfTheirOwn` (LF, CRLF) | SHARED-ATTR-029; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `RH5513….VerifyACommentBehindAListWithACommentBetweenItsBracketsKeepsTheListUnreported` (LF, CRLF) | SHARED-ATTR-005, SHARED-ATTR-029; FC-001 | `Verify(source)` | green (must stay) |
| `RH5523….SpecificationExampleACommentBetweenTheBracketsDoesNotWithholdTheFix` (LF, CRLF) | SHARED-ATTR-029, RH5523-003; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `RH5527….VerifyCodeFixKeepsACommentBehindTheTargetsColon` (LF, CRLF) | SHARED-ATTR-029, RH5527-003 | `VerifyCodeFixWithEndOfLine` | red |
| `RH5507….NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace` (LF, CRLF) | RH5507-004, SHARED-ATTR-012 | `VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing` | green (must stay) |
| `RH5509….NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace` | RH5509-004, SHARED-ATTR-012 | same | green |
| `RH5515….NoFixIsOfferedWhenTheEnclosingClassIsMissingItsClosingBrace` | RH5515-004, SHARED-ATTR-012 | same | green |
| `RH5519….NoFixIsOfferedWhenTheEnclosingClassIsMissingItsClosingBrace` | RH5519-004, SHARED-ATTR-012 | same | green |
| `RH5521….NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace` | RH5521-004, SHARED-ATTR-012 | same | green |
| `RH5525….NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace` | RH5525-004, SHARED-ATTR-012 | same | green |
| `RH5527….NoFixIsOfferedWhenTheEnclosingClassIsMissingItsClosingBrace` | RH5527-004, SHARED-ATTR-012 | same | green |
| `RH5401….VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn` (LF, CRLF) — renamed from `VerifyFixKeepsAnAttributeListWithACommentBetweenItsBracketsOnThePropertysLine`; expected `[Obsolete /* c */]⏎int E => 1;` | RH5401-003, RH5401-004 (tags kept) | `VerifyCodeFixWithEndOfLine` | red: list stays on the property's line |
| `RH5401….VerifyFixKeepsTheBlankLinesAndCommentsOfAttributeListsThatTheFormatterKeeps` (LF, CRLF) — `U` changed to the RH5401-003 example's new output | RH5401-003, RH5401-004 (tags kept) | `Verify` | red: only `U` differs |
| `RH5419….VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn` (LF, CRLF) — change doc, visible output 4 | RH5419-003 | `VerifyCodeFixWithEndOfLine` | red |
| `RH5408….VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn` (LF, CRLF) — change doc, visible output 4 | RH5408-005 | same | red |
| `RH5412….VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn` (LF, CRLF) — change doc, visible output 4 | RH5412-001 | same | red |
| `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix` (LF, CRLF) — expected changed to `[System.Obsolete /* c */]⏎A = 1,` | RH5111-005 (tag kept) | `VerifyCodeFixWithEndOfLine` | red: list stays on the member's line |

Analyzer project, `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/` (formatter output against the rule, LF and CRLF, second pass, FC-013):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5501…FormatterTests.VerifyFormatterStartsAFileAttributeListBehindAListWithACommentBetweenItsBracketsOnItsOwnLine` (third FMT-BREAK-069 example) | FMT-BREAK-069; FC-013 | `VerifyFormatter(source, fixed, diagnostics)` | red |
| `RH5503…FormatterTests` same name | FMT-BREAK-069; FC-013 | same | red |
| `RH5513…FormatterTests.VerifyFormatterPlacesAListWithACommentOrDirectiveBetweenItsBracketsOnALineOfItsOwn` | FMT-BREAK-069; FC-013 | same | red |
| `RH5523…FormatterTests.VerifyFormatterJoinsAParameterOntoTheLineOfAListWithACommentBetweenItsBrackets` | FMT-BREAK-069; FC-013 | same | red |
| `RH5530…FormatterTests.VerifyFormatterPlacesAnAccessorsListWithACommentBetweenItsBracketsOnALineOfItsOwn` (the issue's input) | FMT-BREAK-069; FC-013 | `VerifyFormatter(source, fixed)` | red |

Formatter project, new file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributeListInteriorTriviaPlacementTests.cs` (`AssertRuleResult` checks LF and CRLF, a second pass, and every phase run alone):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleListsWithACommentOrDirectiveBetweenTheirBracketsArePlacedLikeEveryOtherList` (first example) | FMT-BREAK-069, FMT-BREAK-027 | `AssertRuleResult` | red |
| `SpecificationExampleALineCommentAnArgumentCommentAnUnsplitListAndTheBoundary` (second example; `Q` and `R` are the other side of the boundary) | FMT-BREAK-069; FC-003 | same | red |
| `SpecificationExampleAFileAttributeListBehindAListWithACommentBetweenItsBracketsStartsItsOwnLine` (third example) | FMT-BREAK-069, FMT-BREAK-064 | same | red |
| `ACommentBehindTheTargetsColonDoesNotChangeThePlacement` | FMT-BREAK-069 | same | red |
| `AnAccessorsListWithACommentBetweenItsBracketsStartsItsOwnLineInTheAccessorListItLaysOut` | FMT-BREAK-069, FMT-BREAK-024; FC-012 | same | red |
| `AFieldWithACommentBetweenItsListsBracketsIsRefused` | FMT-BREAK-069, FMT-UNSUP-004 | `AssertUnsupported` | green (must stay) |
| `AnEventFieldWithACommentBetweenItsListsBracketsIsRefused` | FMT-BREAK-069, FMT-UNSUP-004 | `AssertUnsupported` | green (must stay) |
| `AFieldWithOnlyADirectiveBetweenItsListsBracketsIsPlaced` | FMT-BREAK-069 | `AssertRuleResult` | red |
| `TheTokenBehindATypeParametersOrAnIndexerParametersListWithACommentBetweenItsBracketsIsJoined` (skeptic finding 2) | FMT-BREAK-069; FC-012 | same | red |
| `ADelimitedDocumentationCommentBetweenTheBracketsDoesNotChangeThePlacement` (Parse, Diagnose, None) | FMT-BREAK-069; FC-040 | same, with parse options | red |
| `ASingleLineDocumentationCommentInFrontOfTheClosingBracketDoesNotChangeThePlacement` (Parse, Diagnose, None) | FMT-BREAK-069; FC-040, FC-021 | same | red |
| `ADocumentationCommentInFrontOfAListWithACommentBetweenItsBracketsStaysInFrontOfTheList` (`///` and `/** */` in front of `[`; Parse, None) | FMT-BREAK-069; matrix *Documentation-comment ownership* | same | red |
| `DirectivesAndDisabledTextBetweenTheBracketsDoNotChangeThePlacement` (`#pragma`, `#if false` before a second list, `#if !DEBUG … #else` with a disabled declaration) | FMT-BREAK-069; FC-005, FC-020, FC-044 | `AssertRuleResult` | red |
| `AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` | FMT-BREAK-069; FC-020 | `FormatWithPipeline` + `AssertSecondPassIsStable` | red |
| `EveryListOfADeclarationStartsItsOwnLineWhenOneOrBothHoldACommentBetweenTheirBrackets` | FMT-BREAK-069; FC-016 | `AssertRuleResult` | red |
| `TheListsOfFurtherDeclarationsWithACommentBetweenTheirBracketsStartTheirOwnLine` (class, delegate, enum member, constructor, operator, indexer, `add` accessor, `return:` list, local function) | FMT-BREAK-069; FC-016, FC-027 | same | red |
| `ABlockCommentBehindAListWithACommentBetweenItsBracketsStaysOnTheListsLine` | FMT-BREAK-069; FC-004, FC-019 | same | red |
| `TriviaBehindAParametersListWithACommentBetweenItsBracketsKeepsTheLineBreak` (block comment, line comment, `#if`/`#else` in the gap) | FMT-BREAK-069; FC-001, FC-004, FC-019, FC-020, FC-021 | `AssertLineBreakIsKept` | green (must stay) |
| `Structural/UnionDeclarationStructuralTests.UnionAttributeListWithACommentInsideStaysOneList`: expected output changed from unchanged to each list on its own line | FMT-STRUCT-028, FMT-BREAK-069 | `AssertRuleResult` | red: the declaration stays on the list's line |

Totals on the unchanged tree: the focused analyzer run (placement rules, RH5401, RH5419, RH5408, RH5412, RH5111 fix guards) gives 1065 passed and 61 failed, and every failure is one of the red rows above. The new formatter file gives 5 passed and 20 failed. `UnionDeclarationStructuralTests` gives 14 passed and 1 failed, the changed test. `scripts/test.sh --project architecture` passes, 302 of 302. No tag names SHARED-ATTR-011, RH5501-004, RH5503-004, or RH5523-004 any more, and FMT-BREAK-069 and SHARED-ATTR-029 have covering tests. The two failures that 02 and 04 reported are therefore gone.

## Scenarios (bug fix)

_N/A._ This is a behavior change.

## Not covered, and why

- **A changed output that the change doc does not name: RH5111.** The RH5111 fix formats an enum member through `FormatNodeInDocumentWithContextAsync`, with the enum as context. Under FMT-BREAK-069, the existing test `VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix` therefore flips from `[System.Obsolete /* c */] A = 1,` to `[System.Obsolete /* c */]⏎A = 1,`, and I changed it that way. The change doc's visible output 4 lists RH5401, RH5419, RH5408, and RH5412–RH5418, and says the list is not complete. RH5111 is a further fix whose output changes. It follows decision row 6 of `00-lead.md`. I report it so the lead can record it, and the spec author can name it in the change doc if wanted. RH5111's spec has no example of this shape. The parameter case (`VerifyCommentInTheAttributeListOfAParameterDoesNotWithholdTheFix`) does not flip, because a parameter's list already stays inline.
- **RH5413–RH5416 and RH5418.** The change doc says they share RH5412's fix, so I wrote one test, for RH5412. Running `rg -l "ConstructPartsCodeFixUtilities|EmptyType" src/Reihitsu.Analyzer.CodeFixes` shows they share a base, but I did not prove that they reach one call site with no override. The auditor may want one test per rule.
- **Other formatter-based fixes and other existing tests.** RH3202, RH3203, RH3208, RH5110, RH5404, RH5105–RH5109, RH5113, and RH5417 were reported unchanged by 02 and 03. I searched every test project for an attribute list with a comment between its brackets and code behind its `]` on the same line (`rg '\[[A-Za-z][^\]\n"]*/\*[^\]\n]*\]\s*[A-Za-z_\[(]' tests`), and for a `]` on a later line with code behind it (`rg '^\s*\]\s*(\[|[A-Za-z_]+[ (<;])' tests`). Apart from the tests in the table, the hits are:
  - Core utility tests (`AttributeTargetUtilitiesTests` line 507, `SyntaxNodeUtilitiesTests` line 973), which do not format.
  - Precheck refusals (`UnsupportedLinkDotNameCommentTests`, `UnsupportedNameEqualsCommentTests`, `UnsupportedAttachedPartCommentTests`). The input is refused before any phase runs, as before.
  - RH5401's `VerifyFixIsWithheldForADirectiveInFrontOfTheClosingBracketOfAnAttributeListOnThePropertysLine`. RH5401-004, which is unchanged, withholds that fix.
  - Directive-free structural tests whose lists hold no comment.
  - `UnionDeclarationStructuralTests.UnionAttributeListWithACommentInsideStaysOneList`. It asserted `[A /* c */, B] struct S;` and `[A /* c */, B] union U(int, string);` as kept on one line (`expected: null`). FMT-BREAK-069 changes that output, because a list the structural transforms leave whole is placed the same way. I changed the expected output to `[A /* c */, B]⏎struct S;` and `[A /* c */, B]⏎union U(int, string);`, and added the tag FMT-BREAK-069. It is now red on the unchanged tree, and only the gap behind `]` differs. 02 had expected this test to be unaffected.
- **Node-level entry points (FC-028).** No direct `FormatNode` or `FormatNodeInDocumentAsync` test. The detached and in-document paths are reached through the RH5401, RH5419, RH5408, RH5412, and RH5111 fix tests, which go through `FormatNodeInDocumentAsync` / `FormatNodeInDocumentWithContextAsync`. FMT-BREAK-069 adds no requirement of its own for node-level targets.
- **`/** d */` behind the `]` with an interior comment.** The skeptic observed the same relocation by the documentation phase today and after the change, so it is not caused by this change. Not tested.
- **A comment in front of the target's `:` (`[return /* c */ : A]`).** Its spacing is decided by no requirement of this change. The removed check is a single condition with no per-position branch, so the behind-the-colon example stands for the position axis.
- **`#region` between the brackets** (FMT-UNSUP-023), and **`#if DEBUG` with `DEBUG` defined** (FMT-UNSUP-009). The refusals are unchanged and already pinned by the FMT-UNSUP tests. The change adds no condition there.
- **One test per owner on the placement fix.** Each of the 15 fixes has its spec example. Every owner in the formatter's separate-line mode reaches `TryApplyPlacementToList` through `ApplyPlacement` (`rg -n "TryApplyPlacementToList" src/Reihitsu.Formatter` gives one call site). The mode differs by owner through `ResolvePlacementMode`, which is a condition, so I covered both modes (declaration, and parameter / type parameter / lambda), the accessor pass, and the compilation unit, and I listed nine further owners in one test.
- **Failure classes walked and left out.** FC-006, FC-022–FC-026, FC-029, FC-036, and FC-045: no rewrite of tokens, literals, names, or types. FC-009: the fix now changes the document in every red test. FC-011: no new loop; `ApplyPlacement`'s existing loop is unchanged. FC-018: no rename. FC-030: the placement fix rewrites only the gap behind `]`, and the formatter-based fixes are pinned by their exact output. FC-038–FC-043: no shape is declared unsupported. FC-046: a check is removed and nothing is walked. Matrices *Picking the last element*, *Converted type*, *Cost*, *Anchor token*, *Directive in an ordering move*, and *Elastic trivia*: their condition is not met.

## Commands

```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/attribute-list-interior-comment/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributeListInteriorTriviaPlacementTests|FullyQualifiedName~UnionDeclarationStructuralTests"
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/attribute-list-interior-comment/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~PlacementRules|FullyQualifiedName~RH5401ExpressionStyle|FullyQualifiedName~RH5419ExpressionStyle|FullyQualifiedName~RH5408SimpleAuto|FullyQualifiedName~RH5412EmptyClasses|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests"
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/attribute-list-interior-comment/timing.log scripts/test.sh --project architecture
```

## Follow-up candidates

_None new._ The two candidates already in `00-lead.md` stand.

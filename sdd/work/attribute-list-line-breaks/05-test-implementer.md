Role: test implementer
Commit: d7e4709
Verdict: #1549: tests written; #2237: tests written

My prompt named the issues, the slug, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (answers 1A and 2A, rows 1–10), `02`–`04`, the accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md`, and the spec diff `origin/main...HEAD -- sdd/specs`. I used nothing from memory.

I took expected outputs from the spec and change-doc examples verbatim. Where I wrote a new input, I derived the expected output by formatting the code without its attribute lists with today's `scripts/format.sh`, then put the lists back. Tokens aligned behind a list move right by the list's width. A lambda's block goes under `(` or `async` (FMT-INDENT-028).

"Red" means the test fails today for the reason the requirement names, and I checked each failure message. "Green" means today's behavior already meets the requirement. A green test is either the other side of a new rule (trivia keeps a line break; a parameter's or local function's list stays reported) or a summary/tag-only update.

## thoenissen/Reihitsu#1549

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AttributeListBracketJoinTests.SpecExampleLineBreaksInsideTheBracketsAreJoined` | FMT-BREAK-068, FMT-BREAK-024, FMT-BREAK-062 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.SpecExampleCommentAndLineBreakBetweenTwoAttributesKeepTheirLineBreaks` | FMT-BREAK-068, FMT-BREAK-062 | `AssertRuleResult` | green |
| `AttributeListBracketJoinTests.GapsAreJoinedOnTheCompilationUnitTypesEnumMembersAndTypeParameters` | FMT-BREAK-068 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.GapsAreJoinedOnIndexerParametersAccessorsLocalFunctionsAndLambdas` | FMT-BREAK-068, FMT-BREAK-027 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.LineBreakInFrontOfTheClosingBracketBehindATrailingCommaIsJoined` | FMT-BREAK-068, FMT-BREAK-062 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.SplitListWithAWrappedSpecifierGivesEveryCreatedListTheJoinedSpecifier` | FMT-BREAK-068, FMT-STRUCT-028 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.DocumentationCommentInFrontOfAJoinedListKeepsDocumentingTheMethod` | FMT-BREAK-068 | `AssertRuleResult` | red |
| `AttributeListBracketJoinTests.TriviaInAGapKeepsItsLineBreak` (8 rows: block, own-line block, `/** */`, pragma, disabled text, end-of-line comment in front of `]` / behind `:`, block in front of `:`) | FMT-BREAK-068, FMT-BREAK-001 | `AssertLineBreakIsKept` | green |
| `AttributeListBracketJoinTests.CommentBehindTheOpeningBracketOfAParameterListKeepsOneParameterPerLine` | FMT-BREAK-068, FMT-BREAK-062 | `AssertLineBreakIsKept` | green |
| `ParameterAttributeJoinInsideListTests.LineBreakBehindTheOpeningBracketIsJoinedAndLeavesTheListOnOneLine` (changed expectation) | FMT-BREAK-062, FMT-BREAK-068 | `AssertRuleResult` | red |
| `ParameterAttributeJoinInsideListTests.LineBreakInFrontOfTheClosingBracketIsJoinedAndLeavesTheListOnOneLine` (changed expectation) | FMT-BREAK-062, FMT-BREAK-068 | `AssertRuleResult` | red |
| `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketIsJoinedInTheLastCreatedList` (changed expectation `[B]`) | FMT-STRUCT-028, FMT-BREAK-068 | `AssertRuleResult` | red |
| `AttributeListStructuralFinalOutputTests.AccessorTriviaInFrontOfTheClosingBracketIsRemoved` (changed expectation `[F]`) | FMT-BREAK-032, FMT-BREAK-068 | `AssertRuleResult` | red |
| `RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyFormatterTests.VerifyContinuationLineClosingAttributeBracketIsJoinedAndStaysAnalyzerClean` (changed expectation `[System.Obsolete]`) | FMT-BREAK-068 | `VerifyFormatter(source, fixed)` | red |

### Not covered, and why
- `[A⏎,]`, a line break in front of a trailing comma. This is a line break between an attribute and a comma, not one of the four gaps FMT-BREAK-068 names, so no requirement decides it.
- The split fix for `[method:⏎A, B]`. It stays withheld (SHARED-ATTR-023, row 9, unchanged), and the existing withholding tests cover it. I changed none of them.
- The documentation-mode axis is not varied. The joins are trivia-only, and `DocumentationCommentInFrontOfAJoinedListKeepsDocumentingTheMethod` pins that the doc comment stays on the member (FC-024).

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~.AttributeListBracketJoinTests.|FullyQualifiedName~.ParameterAttributeJoinInsideListTests.|FullyQualifiedName~.AttributeListStructuralFinalOutputTests."
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyFormatterTests"
```

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Tests
New tests:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LambdaOwnAttributeListLayoutTests.SpecExampleLambdaListsStayOnTheLambdasLine` | FMT-BREAK-027, FMT-BREAK-013 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.SpecExampleLambdaListsOfOneTargetAreMerged` | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.ListsOfOneTargetOnSeparateLinesAreMergedOntoTheLambdasLine` | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.ListsOfOtherTargetsStayOnTheLambdasLine` (`field:`, `param:`, `property:`, unknown) | FMT-BREAK-027, FMT-STRUCT-029 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.AttributedLambdaWrittenOnOneLineStaysOnOneLineInEveryParent` (14 parents) | FMT-BREAK-027, FMT-BREAK-013 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.LineBreakBehindTheListIsRemovedInEveryParent` | FMT-BREAK-027, FMT-BREAK-062 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.ListStaysInFrontOfEveryTokenBehindItAndTheBlockAlignsBehindIt` (`static`, return type, `async`, `[return:]`, block columns) | FMT-BREAK-027, FMT-BREAK-013, FMT-INDENT-028 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.FirstListWithATrailingCommaIsMergedWithTheSecond` | FMT-STRUCT-029 | `AssertRuleResult` | red |
| `LambdaOwnAttributeListLayoutTests.CommentOnTheLambdasLineKeepsTheListsAsWritten` (4 rows) | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult(input)` | red, 4/4 rows (today breaks behind the comment) |
| `LambdaOwnAttributeListLayoutTests.TriviaBehindTheListKeepsItsLineBreak` (6 rows) | FMT-BREAK-027, FMT-BREAK-001 | `AssertLineBreakIsKept` | red 1/6 (end-of-line comment between two lists: today also breaks behind `[B]`), 5/6 green |
| `ParameterAttributeJoinInsideListTests.SpecExampleLambdaOwnListsOfEveryTargetAreKeptOnTheLambdasLine` | FMT-BREAK-062, FMT-BREAK-027 | `AssertRuleResult` | red |
| `ParameterAttributeJoinInsideListTests.LineBreaksBehindTwoOwnListsOfDifferentTargetsAreBothRemoved` | FMT-BREAK-062, FMT-BREAK-027 | `AssertRuleResult` | red |
| `RH55xx…AnalyzerTests.VerifyNoDiagnosticForTheOwnAttributeListsOfALambda` in RH5501, RH5502, RH5503, RH5504, RH5513, RH5514, RH5515, RH5516, RH5517, RH5518, RH5519, RH5520, RH5523, RH5524, RH5527, RH5528, RH5529 (shared source `LambdaOwnAttributeListSources.EveryTarget`: the spec example plus several-attribute lists of every target) | SHARED-ATTR-027 | `Verify(source)` | red in all 17 classes |
| `RH5513…AnalyzerTests.VerifyDiagnosticForTheListOfALocalFunctionBesideALambda` (spec's second example) | SHARED-ATTR-027 | `Verify(source)` | green |
| `RH5524…AnalyzerTests.VerifyDiagnosticForTheListsOfALambdasParameter` (spec's second example) | SHARED-ATTR-027 | `Verify(source)` | green |
| `RH5513…FormatterTests.VerifyFormatterKeepsTheListsOfLambdasOnTheirLinesAndTheRuleIsClean` | FMT-BREAK-027, SHARED-ATTR-027 | `VerifyFormatter(source)` | red |
| `RH5513…FormatterTests.VerifyFormatterJoinsALambdaBelowItsListAndTheRuleIsClean` | FMT-BREAK-027, SHARED-ATTR-027 | `VerifyFormatter(source, fixed)` | red |
| `RH5514…FormatterTests.VerifyFormatterMergesTheListsOfALambdaAndTheRuleIsClean` | FMT-STRUCT-029, SHARED-ATTR-027 | `VerifyFormatter(source, fixed)` | red |
| `RH5111…AnalyzerTests.VerifyFixOfADeclaratorKeepsTheAttributeListOfTheLambdaOnItsLine` (change doc item 5, LF and CRLF) | RH5111-004, FMT-BREAK-027 | `VerifyCodeFixWithEndOfLine` | red |
| `RH3202…AnalyzerTests.FixKeepsTheAttributeListOfALambdaInTheExpressionOnTheLambdasLine` (change doc item 5, LF and CRLF) | RH3202-002, FMT-BREAK-027 | `VerifyCodeFixWithEndOfLine` | red |

Existing tests with new expectations or new sources:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5513…AnalyzerTests.VerifyNoDiagnosticForLambda` (replaces `VerifyDiagnosticAndCodeFixForLambda`) | RH5513-001, SHARED-ATTR-027 | `Verify(source)` | red |
| `RH5527…AnalyzerTests.VerifyNoDiagnosticForLambda` (replaces `VerifyDiagnosticAndCodeFixForLambda`) | RH5527-001, SHARED-ATTR-027 | `Verify(source)` | red |
| `RH5514…AnalyzerTests.VerifyDiagnosticForMultiAttributeListsOfEveryMethodKind` (lambda unmarked, 6 → 5) | RH5514-001, RH5514-003, SHARED-ATTR-013, SHARED-ATTR-016, SHARED-ATTR-027 | `Verify(source)` | red |
| `RH5528…AnalyzerTests.VerifyDiagnosticForMultiAttributeReturnValueListsOutsideInlineAutoProperties` (lambda unmarked, 4 → 3) | RH5528-001, RH5528-002, SHARED-ATTR-013, SHARED-ATTR-014, SHARED-ATTR-016, SHARED-ATTR-027 | `Verify(source)` | red |
| `RH5513…` and `RH5527…AnalyzerTests.SpecExampleListInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11`, `…IsReportedFromCSharp11`, `SpecExampleListInsideAVerbatimInterpolationIsReportedBeforeCSharp11` (now local functions in lambda blocks, per the amended example) | SHARED-ATTR-024 | `Verify(source)` | green |
| `RH5514…AnalyzerTests.SplitFixStartsTheFurtherListOfALocalFunctionBehindTheWhitespaceOfItsLine` (source was a lambda, now a local function) | RH5514-004, SHARED-ATTR-017 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5514…AnalyzerTests.SplitFixIsWithheldForALocalFunctionInALambdaInAFieldInitializerOnTheLineOfTheBraceOfTheClass`, `SplitFixIsWithheldForALocalFunctionInALambdaOnTheLineOfTheBraceOfTheBlock` | SHARED-ATTR-022 | `VerifyNoCodeFixIsOffered` | green |
| `RH5514…AnalyzerTests.SplitFixIsOfferedForALocalFunctionBelowTheLineOfTheBraceOfTheBlock` | SHARED-ATTR-022, SHARED-ATTR-017 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5528…AnalyzerTests.VerifyDiagnosticWithoutCodeFixForReturnSpecifierListOfALocalFunctionInALambdaOnTheLineOfTheBraceOfTheBlock` | SHARED-ATTR-022 | `VerifyNoCodeFixIsOffered` | green |
| `RH5307…AnalyzerTests.VerifyDiagnosticAndCodeFixForIndexerArgumentCallWithAttributedLambda` (summary rewritten; tag added) | RH5307-001, RH5307-003, RH5307-004, SHARED-FIX-013, FMT-BREAK-027 | `Verify(source, fixed)` | green |
| `IndexListLambdaAttributeLineBreakTests`: all 13 tests (lambda on its line; three renamed) | FMT-BREAK-014, FMT-BREAK-027 (and FMT-BREAK-001 on `EndOfLineComment…` and `PragmaDirective…`) | `AssertRuleResult` | red |
| `IndexListLambdaAttributeSurroundingConstructTests`: all 5 tests (two renamed) | FMT-BREAK-014, FMT-BREAK-027 | `AssertRuleResult` | red |
| `IndexListElementJudgedAsThePhaseLeavesItTests.SpecExampleElementIsJudgedAsThePhaseLeavesIt`, `WrittenLineBreakBehindALambdaAttributeListLeavesTheIndexListJoined`, `AttributedLambdaOfAJoinedElementLeavesTheIndexListJoined` | FMT-BREAK-014, FMT-BREAK-027 | `AssertRuleResult` | red |
| `ListElementAttributeLayoutSinglePassTests`: `IndexerLambdaAttributeOnItsLineKeepsCollapsedList`, `IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`, `ImplicitElementAccessArgumentCallWithAttributedLambdaCollapsesInOnePass` | FMT-BREAK-027, FMT-BREAK-014 | `AssertRuleResult` | red |
| `ListElementAttributeLayoutSinglePassTests`: `IndexerArgumentCallWithAttributedLambdaJoinsClosingBracketInOnePass`, `…JoinsOpeningBracketInOnePass`, `SingleArgumentLambdaAttributeKeepsSingleArgumentLayout` | FMT-BREAK-027 | `AssertRuleResult` | red |
| `ListElementAttributeLayoutSinglePassTests`: `ArgumentLambdaAttributeKeepsArgumentsOnOneLine`, `MinimalApiAttributedLambdaStaysOnOneLine`, `ParameterDefaultLambdaAttributeKeepsParametersOnOneLine` | FMT-BREAK-027, FMT-BREAK-013 | `AssertRuleResult` | red |
| `ListElementAttributeLayoutSinglePassTests.ArgumentLambdaAttributeListWithSeveralAttributesKeepsArgumentsOnOneLine` | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult` | red |
| `ParameterAttributeJoinInsideListTests.LambdaWithItsOwnAttributeListLeavesTheArgumentListOnOneLine` | FMT-BREAK-062, FMT-BREAK-027 | `AssertRuleResult` | red |
| `ParameterAttributeJoinInsideListTests`: `Untargeted…`, `ReturnTargeted…`, `MethodTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine` | FMT-BREAK-012, FMT-BREAK-062, FMT-BREAK-027 | `AssertRuleResult` | red |
| `AttributeListStructuralFinalOutputTests.LambdaAttributeListWithSeveralAttributesIsNotSplit` | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult(input)` | red |
| `AttributeListStructuralFinalOutputTests.LambdaAttributeListWithALineBreakBehindTheOpeningBracketSettlesInOnePass` | FMT-BREAK-068, FMT-BREAK-027 | `AssertRuleResult` | red |
| `AttributeListStructuralFinalOutputTests.ParamListsOfALambdaAreMerged` | FMT-STRUCT-029, FMT-BREAK-027 | `AssertRuleResult` | green |
| `ArgumentListClosingParenthesisJoinTests.ClosingParenthesisJoinsOnEveryAttributeTargetAndArgumentListOwner` (`[A(5)] (int x) => x` on one line) | FMT-BREAK-059 | `AssertRuleResult` | red |
| `LongExpressionCostTests.IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter`, `SwitchSectionSharedLocalTests.AttributeArgumentOfLambdaUsesTheLocalAndLeavesTheSwitchUnchanged` (summary only: they no longer describe the old lambda layout, FC-031) | none / FC-031 (FMT-SWITCH-014, FMT-PIPE-003 tags unchanged on the second) | unchanged | green |

### Not covered, and why
- A simple lambda with an attribute list (`[A] x => x`). It does not compile (CS8916), and the spec says only a parenthesized lambda takes a list. The one existing test that used it, in `ListElementAttributeLayoutSinglePassTests`, now uses `[A] (x) => x`.
- A collection expression whose attributed lambda had a line break removed behind its list. FMT-BREAK-063 says a removed line break still counts for a collection expression (FMT-BREAK-022), so that case tests the collection rule, not this change. The parents matrix pins the collection expression only in the one-line test.
- The row `[A]⏎/** d */ (int x) => x` of `TriviaBehindTheListKeepsItsLineBreak`. Today the blank-line phase adds a blank line before the `/** d */`, which has nothing to do with this change. I dropped the row rather than pin unrelated output; see *Follow-up candidates*.
- An RH5205 parity test. RH5205-004 and FMT-INDENT-028 are unchanged, and `ListStaysInFrontOfEveryTokenBehindItAndTheBlockAlignsBehindIt` pins the block column under `(` or `async` behind a list.
- SHARED-ATTR-027 for the rules that have no lambda-reachable target (the RH5505–RH5512, RH5521, RH5522, RH5525, RH5526, RH5530, and RH5531 class, struct, interface, enum, delegate, constructor, and accessor rules). No lambda list resolves to their targets: `type:` on a lambda is checked as `method:` (SHARED-ATTR-002), so RH5513 and RH5514 cover it in the shared source.
- Node-level formatting (FC-028) is covered only through the RH5111 and RH3202 code-fix tests that change doc item 5 names. The other fixes that format an attributed lambda run through the same `FormatNode` path.

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~.LambdaOwnAttributeListLayoutTests.|FullyQualifiedName~.IndexListLambdaAttributeLineBreakTests.|FullyQualifiedName~.IndexListLambdaAttributeSurroundingConstructTests.|FullyQualifiedName~.IndexListElementJudgedAsThePhaseLeavesItTests.|FullyQualifiedName~.ListElementAttributeLayoutSinglePassTests.|FullyQualifiedName~.ParameterAttributeJoinInsideListTests.|FullyQualifiedName~.AttributeListStructuralFinalOutputTests.|FullyQualifiedName~.ArgumentListClosingParenthesisJoinTests.|FullyQualifiedName~.LongExpressionCostTests.|FullyQualifiedName~.SwitchSectionSharedLocalTests."
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH55|FullyQualifiedName~RH5111|FullyQualifiedName~RH3202|FullyQualifiedName~RH5307"
```

### Follow-up candidates
- Formatter: a delimited documentation comment that starts the line behind an attribute list gets a blank line inserted in front of it (`Func<int, int> f = [A]⏎/** d */ (int x) => x;`). This is a blank-line phase decision, outside this run. I found it while deriving a trivia row and did not check the corpus for it. Unless the lead finds a user-visible case, it is probably too rare to file.

## Whole run

- Runs, all with the timing-log prefix:
  - `scripts/build.sh` succeeded.
  - The analyzer filter above ran 1492 tests: 26 failed, 1466 passed. The 3 new RH5513/RH5514 formatter parity tests ran separately and are red.
  - The formatter filter above ran 283 tests: 63 failed, 220 passed.
  - `scripts/test.sh --project architecture` passed all 302 tests, so every requirement of an enforced spec, including the new FMT-BREAK-068 and SHARED-ATTR-027, now has a tagged test.
- Every red test fails for the reason its requirement names. Today the formatter:
  - keeps the line breaks behind `[`, around the specifier's `:`, and in front of `]`;
  - breaks behind a lambda's list and puts the lambda below it, with or without trivia;
  - splits a lambda's several-attribute list and does not merge its lists;
  - the RH5111 and RH3202 code fixes put a lambda below its list;
  - the attribute rules report a lambda's own lists.
- Every green test listed is green by design, as stated above.
- I ran `scripts/format.sh` on every changed test file. I touched no production code. The timing log is not staged.

Role: test implementer
Commit: 64ab629 (the head these tests ran on; the tests and this handover are committed on top of it)
Verdict: tests written

Matrix pass. It comes after the intake reproduction (`01-test-implementer.md`, not reproduced) and the maintainer's answer C to escalation 4. The prompt carried no intended fix and no suspected cause. This run changes no visible output: SHARED-ATTR-017 output stays for the code fix, formatter output stays unchanged, and the spec diff `cfd4415` only clarifies SHARED-ATTR-017. So every test below covers existing behavior, and every one of them passes on this head. None of them asserts a new output. They pin the outputs the refactor must not change.

I left production code alone. No test can be shown failing today, because the run requires no output change. Each expected value comes from the SHARED-ATTR-017 / FMT-STRUCT-028 text and examples, or from the skeptic's run of `scripts/apply-fix.sh` / `scripts/format.sh` (`02-skeptic.md`). The tests discriminate because a construction that kept the dropped trivia would write a different text: for example `[B ]` instead of `[B]`, `[ A]` instead of `[A]`, `[B⏎    ]` instead of `[B]`, or `[method: A]` instead of `[method:A]`. Those are exact-text assertions under LF and CRLF.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5514…AnalyzerTests.SplitFixExampleOfWhatEachListHoldsBetweenItsBrackets` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` (new overload with declarations: verifier with Fix All, then one `ApplyCodeFixAsync` per diagnostic on raw text) | pass |
| `RH5514…AnalyzerTests.SplitFixDropsABlankLineBetweenTwoAttributes` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514…AnalyzerTests.SplitFixDropsALineBreakInFrontOfTheComma` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514…AnalyzerTests.SplitFixDropsALineBreakInFrontOfTheClosingBracketOfAListWithoutSpecifier` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514…AnalyzerTests.SplitFixCopiesASpecifierWithoutWhitespaceBehindItsColon` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514…AnalyzerTests.SplitFixGivesEachOfThreeAttributesOnOneLineAListInTheirOrder` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` | pass |
| `RH5514…AnalyzerTests.SplitFixKeepsTheOrderOfTheSameAttributeWrittenThreeTimes` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` (`AllowMultiple` attribute `R`) | pass |
| `RH5514…AnalyzerTests.SplitFixOfOneOfTwoListsOfAMethodOnTheirOwnLinesLeavesTheOtherList` (LF, CRLF) | SHARED-ATTR-017 | new `VerifySingleSplitFixOfEachList` (`TryApplyCodeFixAtAsync` at list 1 and at list 2, each on the source as written), then `VerifySplitFix` (Fix All + sequential) | pass |
| `RH5514…AnalyzerTests.SplitFixOfOneOfTwoListsOfAMethodOnOneLineLeavesTheOtherList` (LF, CRLF) | SHARED-ATTR-017 | `VerifySingleSplitFixOfEachList` (Fix All for this shape is `GetFixAllScenario`) | pass |
| `RH5514…AnalyzerTests.SplitFixSplitsTheListsOfAMethodAndOfALocalFunctionInsideIt` (LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFix` (two diagnostics on nested owners) | pass |
| `RH5514…AnalyzerTests.SplitFixKeepsABlockDocumentationCommentInFrontOfTheFirstList` (None, Parse, Diagnose × LF, CRLF) | SHARED-ATTR-017 | new `VerifySplitFixInDocumentationMode` (verifier with the documentation mode set by a solution transform, plus raw `ApplyCodeFixAsync`) | pass |
| `RH5514…AnalyzerTests.SplitFixKeepsADocumentationCommentBehindAnotherListInFrontOfTheFirstList` (None, Parse, Diagnose × LF, CRLF) | SHARED-ATTR-017 | `VerifySplitFixInDocumentationMode` | pass |
| `RH5514…AnalyzerTests.SplitFixIsWithheldForACommentOrDirectiveInAGapNoNewListKeeps` (9 rows: `/* */` behind `[`, behind the specifier, in front of a comma, in front of `]`; `/** */` behind a comma; `//` in front of `]`; `#pragma` behind `[` and in front of `]`; `#if false` in front of `]`) | SHARED-ATTR-019 | `VerifyNoCodeFixIsOffered` | pass |
| `RH5506…AnalyzerTests.SplitFixSplitsTheListsOfAClassAndOfANestedClass` (LF, CRLF) | SHARED-ATTR-017 | `VerifyEachCodeFixWithEndOfLine` (verifier with Fix All, then sequential single fixes on raw text) | pass |
| `AttributeListStructuralFinalOutputTests.WhitespaceInFrontOfTheClosingBracketKeepsItsOutput` (`[A, B ]`, `[ A , B ]`, `[method: A, B ]`) | characterization, no tag (FMT-STRUCT-028 leaves trivia in front of `]` outside; decision 5) | `AssertRuleResult` (LF, CRLF, second pass, per-phase check) | pass |
| `AttributeListStructuralFinalOutputTests.AccessorTriviaInFrontOfTheClosingBracketKeepsItsOutput` (accessor path: `[C, D ] get;`, `[E, F⏎    ] set;`) | characterization, no tag (same reason; FMT-BREAK-032 caller) | `AssertRuleResult` | pass |
| `AttributeListStructuralFinalOutputTests.ListWithACommentOrDirectiveNextToABracketIsNotSplit` | FMT-STRUCT-028 | `AssertRuleResult(input)` (input already stable) | pass |
| `AttributeListStructuralFinalOutputTests.SameAttributeWrittenThreeTimesIsSplitInItsOrder` | FMT-STRUCT-028 | `AssertRuleResult` | pass |

Changed existing test: `AttributeListStructuralFinalOutputTests.LineBreakInFrontOfTheClosingBracketKeepsItsOutput` (cell f02 on the formatter side, which already pins `[B⏎     ]`). I changed only its summary, which now says that FMT-STRUCT-028 leaves the line break in front of `]` outside its requirement and that the test decides no layout (decision 5). Its assertion is unchanged.

Test-only helper changes in the RH5514 class:
- `VerifySplitFix(testData, fixedData, endOfLine)` now delegates to a new overload that takes the appended declarations. Its behavior is unchanged.
- New constants `SingleArgumentAttributeDeclarations`, `RepeatableAttributeDeclaration`, and `OrdinalAttributeDeclarations`.
- New helpers `VerifySingleSplitFixOfEachList` and `VerifySplitFixInDocumentationMode`.
- New `using Microsoft.CodeAnalysis.CSharp;`.

## Scenarios (bug fix)
None in this pass. The reproduction is in `01-test-implementer.md` (not reproduced). Its five tests stay as written, and the implementer works against them as well.

## Coverage of the skeptic's cells (`02-skeptic.md`, *Breaking inputs*)
| Cell | Covered by |
|---|---|
| 1 `[A, B ]`, code fix | spec example (`[ A(1) ,B( 2 ) ]`, space in front of `]`); also `[ A ,B , D2 ]` and the local-function list `[A, B ]` |
| 2 `[A, B⏎    ]`, code fix | `SplitFixDropsALineBreakInFrontOfTheClosingBracketOfAListWithoutSpecifier`; with a specifier, in the spec example |
| 3 `[ A , B ]`, code fix | spec example; `SplitFixGivesEachOfThreeAttributesOnOneLineAListInTheirOrder` |
| 4 `[method: A, B ]`, code fix | spec example `[method :  A(3),⏎ B(4)⏎ ]` (specifier plus trivia in front of `]`) |
| 5 formatter f01/f02 | `WhitespaceInFrontOfTheClosingBracketKeepsItsOutput` (new; also f09, f11); `LineBreakInFrontOfTheClosingBracketKeepsItsOutput` (existing, f02) |
| 6 f03 | existing (`SplitFixIsOfferedForALineBreakBetweenTwoAttributes…`, `SplitFixSettlesInOnePassWhenTheSecondAttributeStands…`) |
| 7 f04 `[A ,B]` | spec example (`A(1) ,B( 2 )`) |
| 8 f05 blank line | `SplitFixDropsABlankLineBetweenTwoAttributes` |
| 9 f10 `[A⏎ , B]` | `SplitFixDropsALineBreakInFrontOfTheComma` |
| 10 f06 `[⏎ A, B]` | existing RH5518 `VerifyCodeFixSplitsAListWithoutATargetSpecifierWhoseFirstAttributeStartsOnTheNextLine` |
| 11 f07 specifier trailing whitespace | spec example (`method :  `); boundary with no whitespace: `SplitFixCopiesASpecifierWithoutWhitespaceBehindItsColon` |
| 12 f08 | existing SHARED-ATTR-023 tests |
| 13 single fix on one of two lists of one owner | `SplitFixOfOneOfTwoListsOfAMethodOnTheirOwnLinesLeavesTheOtherList`, `…OnOneLineLeavesTheOtherList` (both lists, each fixed alone) |
| 14 nested owners under Fix All | `SplitFixSplitsTheListsOfAMethodAndOfALocalFunctionInsideIt` (RH5514), `SplitFixSplitsTheListsOfAClassAndOfANestedClass` (RH5506) |
| 15 owners | existing (RH5502 `[assembly: First, Second]`, RH5531 accessor, local function in switch, lambda tests in RH5514); nested local function above |
| 16 elements 2 / 3 on one line / 3 on three lines | existing two-attribute tests; `SplitFixGivesEachOfThreeAttributesOnOneLineAListInTheirOrder`; existing `SplitFixSettlesInOnePassForALocalFunctionListWithThreeAttributesOnThreeLines` |
| 17 separators and shared line | existing (`SplitFixCopiesTheTab…`, `…TabAndFourSpaces…`, `SplitFixInsertsLineFeedInADocumentWhoseLineBreaksAreLoneCarriageReturns`, `SplitFixKeepsACommentInFrontOfTheReportedListOnItsLine`, `SplitFixKeepsAListInFrontOf…`/`…BehindTheReportedListOnItsLine`, `SplitFixKeepsAReturnValueListInFront…`). These pin the shared-line example. |
| 18 trivia inside the list | existing (`/* */` behind a comma, `#if` between attributes, RH5506 `#pragma`); new `SplitFixIsWithheldForACommentOrDirectiveInAGapNoNewListKeeps` for every other gap; formatter: `ListWithACommentOrDirectiveNextToABracketIsNotSplit` |
| 19 documentation comments | existing `///` in front of the list; new `/** */` and `///` between two lists, each in None / Parse / Diagnose |
| 20 formatter accessor path and FMT-STRUCT-028 examples | existing (`AttributeListStructuralFinalOutputTests`, `AttributeListStructuralTransformTests`, `AccessorAttributeMergeCommaTests`, `UnionDeclarationStructuralTests`); new `AccessorTriviaInFrontOfTheClosingBracketKeepsItsOutput` |

## Not covered, and why
- **Existing tests whose asserted output changes.** None. The spec diff (`cfd4415`) states today's output and the run changes no output. I searched the test projects with `rg` for `B ]`, `: A, B ]`, `[ A , B ]`, and `A,` followed by a line break and `]`. No other existing test asserts the trivia in front of `]`, apart from the f02 formatter test named above.
- **FC-003, both sides of each condition.** Decision 2 leaves the selection of which lists split with each caller. No condition is added, removed, or moved, so each side of the selection needs no new test. It is pinned by cell 13, by the existing withholding tests (SHARED-ATTR-019/022/023), and by the existing formatter `CanSplit` tests (comment, directive, unknown specifier, `param:`/`typevar:`).
- **The specifier condition** (a list with or without a specifier) has tests on both sides: the spec example versus `SplitFixDropsALineBreakInFrontOfTheClosingBracketOfAListWithoutSpecifier`, and `[method:A,B]` versus `[method :  A]`.
- **Formatter, directive in front of `]`.** I left it out of the formatter test on purpose. Its stable output (`]` moved one column right) is the open follow-up layout in `00-lead.md`, and that test is tagged FMT-STRUCT-028, so it must not pin the disputed layout. The directive member of the gap matrix is covered behind `[` on the formatter side and in front of `]` on the code-fix side. Both splits are guarded by `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` (`02-skeptic.md`, *Premise*), so the formatter's `CanSplit` reaches the same interior check for every gap. Even so, I wrote one row per gap on the code-fix side.
- **Formatter phase-level output for trivia in front of `]`** (the structural phase writes `[A][B ]`). It is not pinned: it is an intermediate output, not the formatter's output, and FMT-STRUCT-028 puts it outside its requirement. The final outputs are pinned.
- **Lambda owners.** FMT-STRUCT-028 leaves lambda lists unspecified. The code-fix path for lambdas is pinned by the existing RH5514 lambda tests, which assert the code fix's output; the formatter's lambda output is pinned by `LambdaAttributeListKeepsItsOutput` and `LambdaAttributeListWithALineBreakBehindTheOpeningBracketSettlesInOnePass`.
- **Other split-mode rules** (RH5502 … RH5531). They all reach the code fix through one method, `TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync` (`rg -l TargetAttributeListShapeCodeFixProviderBase src`, `01-test-implementer.md`). RH5514 and RH5506 stand for that path.
- **Picking the last element.** The cells are two elements, three on one line, three on three lines, and the same attribute written twice (FC-026). All are covered, with three-element fixtures for the middle element.
- **Tokens that touch once elastic trivia is removed** (FC-006). The pair is the specifier's colon and the attribute name, and the cell is `SplitFixCopiesASpecifierWithoutWhitespaceBehindItsColon`. No other built-token pair exists.
- **Cost on the analyzer path** (FC-046). Its condition is not met by any test-visible fact today. It applies only if the implementer's change adds a walk per node, a recursion, or a recursive Roslyn API per node, such as `ReplaceNodes`. The auditor should check this on the diff. If it applies, the size axis is the attribute count of one list. I wrote no time-bounded test, because one sized for an unknown implementation would be guesswork.
- **FC-008, Fix All on overlapping spans.** Covered: `GetFixAllScenario` (two lists on one line), the two-lists-on-their-own-lines test, and the nested-owner tests.
- **FC-030** (the fix changes nothing else). Pinned by the existing `SplitFixKeepsTheCodeAroundTheListAsWritten` and `SplitFixKeepsTheWhitespaceAtTheEndOfTheLinesAroundTheList`, and by the shared-line tests.
- **Classes that cannot reach this change:**
  - FC-018 and FC-036 (no rename);
  - FC-022 and FC-023 (attribute text is copied as written; no literal or identifier is rewritten);
  - FC-025 and FC-029 (unrelated constructs);
  - FC-038 to FC-043 (no shape is declared unsupported: escalation 10, answer C1);
  - FC-044 (no model of a computed result);
  - FC-045 (no type reading);
  - FC-037 (not a text-only change).
- **FC-013** (analyzer-formatter parity). Already covered by `RH5514…FormatterTests.VerifyFormatterSplitsAListWithALineBreakBetweenItsAttributesInOnePass` (`01-test-implementer.md`) and the existing formatter parity tests. The formatter outputs are pinned above.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests|FullyQualifiedName~RH5506ClassAttributeListsMustFollowShapeRulesAnalyzerTests.SplitFixSplitsTheListsOfAClassAndOfANestedClass"
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributeListStructuralFinalOutputTests"
scripts/test.sh --project architecture
```
Results on this head: 117 passed, 41 passed, and 282 passed, with 0 failures in each run.

## Follow-up candidates
_None_ beyond those already in `00-lead.md`. Two observations relate to them:
- The accessor path shows the same `]` one column right (`[F⏎     ]`) as the follow-up candidate about a line break in front of `]`.
- The formatter writes `[/* c */A, B]` from `[/* c */ A, B]`: the spacing phase drops the space between a comment behind `[` and the attribute. Nothing is split there, the output is stable, and it is outside this run.

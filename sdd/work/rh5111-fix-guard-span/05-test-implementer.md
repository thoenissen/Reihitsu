Role: test implementer
Commit: b642483
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the RH5111-005 examples and the change doc's *Visible output changes*. Where neither gives a layout, they come from `scripts/format.sh` on b642483 (unpatched), run over each construct, because RH5111-004 says the fix gives the document's layout. None come from the spec author's scratch copy (FC-035).

## Tests

New file: `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.cs` (abbreviated `FixGuard` below), which derives from `BatchCodeFixTestsBase`.

Every row below is red on b642483 because no fix is offered, unless the row says otherwise. I checked that each red test fails at `Iterative code fix application` with the source unchanged. None fails on a diagnostic-span or compile mismatch. Every new test with an `endOfLine` parameter runs under both LF and CRLF. "One pass" means `VerifyCodeFixWithEndOfLine`, which runs the verifier and then checks that a single `ApplyCodeFixAsync` gives the exact expected text.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyConditionalDirectiveInFrontOfTheEqualsSignWithholdsTheFixAndOneInsideTheValueDoesNot` (renamed from `VerifyConditionalDirectiveInTheJudgedSpanOrInsideTheValueWithholdsOnlyTheFix`; now the spec's `value`/`other` example verbatim, LF and CRLF) | RH5111-005, SHARED-DIAG-008 | `Verify` with markup on the withheld `value`; one pass for `other` through `TryApplyCodeFixAtAsync` | red |
| `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentLineInFrontOfTheWrappedMember` (was `VerifyNoFixIsOffered…`; spec example with blank line, FMT-BLANK-011) | RH5111-005 | `VerifyCodeFixWithEndOfLine` | red |
| `…ConditionalAccessTests.VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentBehindTheBinding` (was `VerifyNoFixIsOffered…`; change doc variant) | RH5111-005 | `VerifyCodeFixWithEndOfLine` | red |
| `…ConditionalAccessTests.VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithADirectiveInFrontOfTheWrappedMember` (was `VerifyNoFixIsOffered…`; change doc variant) | RH5111-005 | `VerifyCodeFixWithEndOfLine` | red |
| `FixGuard.VerifyCommentsAndExcludedCodeOutsideTheGapsAroundTheEqualsSignDoNotWithholdTheFix` (spec example: `P`, `Inner`, `A[...]`, `x`, with the excluded `3,` kept) | RH5111-005 | `VerifyEachCodeFixWithEndOfLine` (4 diagnostics, one fix each) | red |
| `FixGuard.VerifyCommentInsideAnInitializerThatIsTheValueDoesNotWithholdTheFix` (the issue's case, change doc) | RH5111-005 | one pass | red |
| `FixGuard.VerifyCommentInALambdaThatIsTheValueDoesNotWithholdTheFix` (change doc) | RH5111-005 | one pass | red |
| `FixGuard.VerifyCommentBehindTheSemicolonDoesNotWithholdTheFix` (spec example `x =⏎1; // c`) | RH5111-005 | one pass | green (already offered) |
| `FixGuard.VerifyCommentInFrontOfTheEqualsSignOfAnAssignmentWithholdsTheFix` (`x /* c */⏎= 1`, `x // c⏎= 2`) | RH5111-005 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyMultiLineDocumentationCommentInFrontOfTheEqualsSignWithholdsTheFixInEveryDocumentationMode` (`x /** c */⏎= 1`, Parse and None) | RH5111-005 (FC-040) | `VerifyNoCodeFixIsOffered(source, DocumentationMode)` | green |
| `FixGuard.VerifyCommentBetweenTypeAndNameOfADeclarationWithholdsTheFixThroughTheFormatter` (spec example `int /* t */ x⏎= 1;`) | RH5111-005, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyPragmaBetweenTypeAndNameOfALocalDeclarationDoesNotWithholdTheFix` (change doc) | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaBetweenTypeAndNameOfAFieldDeclarationDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfASecondDeclaratorDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyExcludedCodeInFrontOfTheDeclaratorDoesNotWithholdTheFix` (`#if NEVER⏎y = 0,⏎#endif` in front of `x`) | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfTheDeclaratorOfAForStatementDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfTheDeclaratorOfAUsingStatementDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyCommentBehindTheAttributeListOfAPropertyDoesNotWithholdTheFix` (the result puts the attribute on its own line, as `format.sh` does) | RH5111-005 | one pass | red |
| `FixGuard.VerifyConditionalDirectiveInTheAccessorListOfAPropertyDoesNotWithholdTheFix` (`#if`/`#else`/`#endif`, with excluded `set;`) | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfTheEqualsSignOfAPropertyWithholdsTheFix` | RH5111-005 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyCommentBehindTheEqualsSignOfAPropertyWithholdsTheFix` | RH5111-005, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyCommentInTheAttributeListOfAParameterDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaBehindTheAttributeListOfAParameterDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfTheEqualsSignOfAParameterWithholdsTheFix` | RH5111-005 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyCommentInTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyCommentInsideTheValueOfAnEnumMemberDoesNotWithholdTheFix` (`A⏎= 1 /* c */ \| 2`) | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaBehindTheAttributeListOfAnEnumMemberDoesNotWithholdTheFix` | RH5111-005 | one pass | red |
| `FixGuard.VerifyPragmaInFrontOfTheEqualsSignOfAnEnumMemberWithholdsTheFix` | RH5111-005 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyCommentBehindTheEqualsSignOfAnEnumMemberWithholdsTheFix` (the member's own `=`) | RH5111-005, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | green |
| `FixGuard.VerifyOuterFixIsOfferedWhileANestedAssignmentWithACommentInFrontOfItsEqualsSignStaysWithheld` (skeptic 03) | RH5111-005 | `Verify` with markup on the inner diagnostic, 1 incremental and 1 Fix All iteration; one pass; `GetCodeFixActionsAsync` is empty for the inner diagnostic | red |
| `FixGuard.VerifyOneFixOfAnAssignmentLaysOutANestedAssignmentWithACommentInsideItsValue` (skeptic 42) | RH5111-005 | one pass | red |
| `FixGuard.FixAllCorrectsEveryDiagnostic` (base test; the scenario is the nested assignment of 42 with its `// c`, 1 incremental and 1 Fix All iteration) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base) (FC-008) | `GetFixAllScenario` | red |
| `FixGuard.VerifyFixAllOverANestedAssignmentWithoutACommentConvergesInOneApplication` (the same nesting without the comment: the stable side) | SHARED-FIX-002 (FC-008) | `Verify` with 1 incremental and 1 Fix All iteration | green |

Run on b642483 with these tests (`--filter FullyQualifiedName~RH5111`): 254 total, 45 failed, 209 passed. The 45 failures are exactly the red rows above, counting each of LF and CRLF. No other RH5111 test changed state. `scripts/test.sh --project architecture`: 282 passed.

## Scenarios (bug fix)

_Not a bug fix: this is a behavior change._

## Not covered, and why

**Existing tests that already pin a cell (`coverage-first.md`)**
- Spec example 1 (a comment or `#pragma` in each wrapped gap) is pinned by `VerifyCommentOrPragmaInEveryWrappedGapKeepsTheReportWithoutCodeFix`. This test stays green and unchanged.
- The second part of spec example 1 (comments in front of an enum member and a parameter keep the fix) is pinned by `VerifyCommentInFrontOfEnumMemberDoesNotWithholdTheFix` and `VerifyCommentInFrontOfParameterDoesNotWithholdTheFix`. Both test the same position as the example: a comment line in front of the member or parameter, with the wrap behind the `=`.
- `value` alone (an `#if` pair in front of the `=`) is also pinned by `VerifyDeclaratorWithConditionalDirectiveInFrontOfItsEqualsSignIsReportedWithoutFix`, `VerifyEveryShapeOfConditionalDirective…` (excluded code, `#if false`, `#elif`) and `VerifyFixAllJoinsOnlyTheDeclaratorsWithoutAConditionalDirective`.
- In front of the `=`, these cells are already pinned:
  - `//` for the declarator and the property: `VerifyCommentedAssignmentIsReportedWithoutCodeFix`, `VerifyCommentedPropertyInitializerIsReportedWithoutCodeFix`
  - `///`: `VerifyDocumentationCommentedAssignmentIsNotOfferedACodeFix`
  - `#region`: `VerifyRegionDirectiveOrCommentInTheWrappedGapKeepsTheReportWithoutCodeFix`
  - `//` for the parameter: same test
  - `//` for the enum member: `…EveryWrappedGap…`
  - `#pragma` for the assignment and the declarator: `…EveryWrappedGap…`
- Behind the `=`, these cells are already pinned:
  - assignment: `VerifyCommentedAssignmentExpressionIsReportedWithoutCodeFix`, `…EveryWrappedGap…`
  - declarator: `VerifyDeclaratorWithConditionalDirectiveBehindItsEqualsSignIsReportedWithoutFix` (Parse mode, with and without `DEBUG`)
  - parameter: `VerifyCommentedParameterDefaultIsReportedWithoutCodeFix`
  - member-setting initializer: `VerifyCommentOrPragmaInFrontOfTheBraceOfAMemberSettingInitializerKeepsTheReportWithoutCodeFix`

  I added the property and the enum member's own `=` because no test pinned them.
- Every other existing no-fix test in the four RH5111 files has its trivia in a gap or is refused by the formatter. I re-read each one: `VerifyNoFixIsOfferedForADeclaratorBehindAMultiLineCommentBehindTheSeparatingComma` (FMT-UNSUP-004), `VerifyNoFixIsOfferedForAnEnumMemberBesideACommentBehindASiblingsEquals` (FMT-UNSUP-020), and `NoFixIsOfferedInAFileWithASyntaxError`. None of them flips.

**Other test projects.** The references to RH5111 in the RH5112, RH5201, RH5203 and RH5301 tests, and in `NoElasticPhaseOutputTests`, assert layout, not that a fix is withheld. The change does not change them.

**Failure classes**
- **FC-019, FC-020, FC-021, and the *Trivia in a gap* matrix:**
  - **Gap in front of the `=`:**
    - `/* */` on the line: assignment (new)
    - `/** */`: Parse and None (new)
    - an `#if` pair, also with excluded code: pinned
    - `#pragma` on its own line: assignment and declarator pinned; property, parameter, and enum member new
    - end-of-line `//`: pinned for four kinds; assignment new
  - **Gap behind the `=`:** formatter-owned (decision 2). Pinned per kind as listed above.
  - **The "none" member:** the many existing fix tests.
  - **Not covered:** a `/** */` comment outside the gaps. Skeptic fixture 11 shows that its layout is a formatter follow-up candidate, and the guard does not decide that position.
- **FC-003:** each construct kind has a withheld cell (in a gap) next to an offered cell (outside the gaps):
  - assignment: `x /* c */⏎= 1` vs `A[/* i */ 0]⏎= 1`, `x =⏎1; // c`
  - declarator: `value` vs `other`, the `#pragma` before the name
  - property: `#pragma` in front of `=` vs the accessor-list comment and `#if`
  - parameter: `#pragma` in front of `=` vs the attribute comment and `#pragma`
  - enum member: `#pragma` in front of `=` vs the attribute comment, the value comment, and `#pragma`
- **FC-005:** each offered cell has both a comment variant and a directive variant.
- **FC-008:** covered by Fix All over nested diagnostics, with and without the comment, and by an outer fix next to a withheld inner one.
- **FC-007:** one-pass convergence is asserted on every offered cell.
- ***Parents of the handled node* for the declarator:** local, field, `for`, and `using` are new; event field is not. FMT-UNSUP-004 refuses skeptic 32 `event Action /* c */ E` as it refuses the local in the spec example. The context node comes from `GetFormattingContextNode`, which this run does not change.
- **FC-031 and FC-042:** these are code review, not tests. The XML summary of `ContainsJoinBlockingTrivia` describes the old scope.
- **FC-001, FC-016, FC-043:** covered through the per-kind cells above. The precheck context is unchanged and is exercised by the gap-behind cells.
- **FC-004:** every offered cell asserts the exact text, so a dropped comment or directive fails it.
- **Classes that do not apply, and why:**
  - FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036: no rewrite of tokens and no rename.
  - FC-010 to FC-014: no formatter change. Every expected layout is `format.sh` output.
  - FC-038, FC-039, FC-041: no shape is declared unsupported (answer 3A).
  - The *Both sides of a removed token* matrix: the fix removes line breaks, not tokens.
  - The *Picking the last element* matrix: nothing is picked by position.
- **Skeptic fixtures not taken:**
  - 05 (`field` keyword accessor), 19 (comment in a generic type), 33 (`with`), 10 (`///` inside an initializer), 18 (list initializer). Each is another position outside the gaps. Its cell (comment, or directive, outside the gaps, per kind) is already covered, and each one runs through the same guard check on the two gaps, with the rest decided by the unchanged precheck.
  - 06, 12, 09 (formatter refusals: FMT-UNSUP-009, -004 nested, -023): the refusal side is pinned by the `int /* t */ x` cell and by existing SHARED-FIX-010 tests.
  - 13 and the indexer-target `#if`: this layout is the subject of the follow-up (decision 5).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.VerifyFixIsOffered"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyConditionalDirectiveInFrontOfTheEqualsSign"
```

## Follow-up candidates

_None new._ The formatter follow-up in `00-lead.md` (decision 5) stands.

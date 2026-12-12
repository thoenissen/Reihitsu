Role: test implementer
Commit: 8da1cf5 (tests; derived from the specs and the change doc on 46beb12)
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH5105-003/004, RH5106-003/004, RH5108-003/004/005, SHARED-FIX-002/010/013, SHARED-WS-003, and change doc `parameter-list-fixes-lay-out-list.md`, never from patched code. I cross-checked the columns of the laid-out lists with `scripts/format.sh` on the unchanged formatter (fixtures in /tmp/ti5108). The expected outputs keep everything outside the list as written, such as expression bodies and anonymous-method bodies, which the formatter would rewrite.

All test files are in `tests/Reihitsu.Analyzer.Test/Formatting/`.

## Tests

On 8da1cf5 the focused run gives 279 tests: 146 pass and 133 fail. Every failure is one of two kinds:

- `diff`: the fix still moves only the reported token, so the later parameters keep their old columns. The diffs I inspected touch only list lines.
- `offered`: a fix is still registered where the requirement withholds it.

"Fails now" below means that difference. "Passes now" means the test holds already and must keep holding.

### RH5108 (`RH5108ParameterListMustFollowDeclarationAnalyzerTests.cs`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleFixLaysOutTheWholeParameterList` (LF, CRLF) | RH5108-003 | `VerifyEachCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | fails (diff) |
| `SpecExampleFixKeepsTheCodeOfEachParameter` (LF, CRLF) | RH5108-003 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `SpecExampleCommentsOutsideTheListKeepTheFix` (LF, CRLF) | RH5108-003, RH5108-004 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `SpecExampleCommentOrDirectiveInTheListWithholdsTheFix` (Parse, Diagnose, None; loops over LF/CRLF and DEBUG undefined/defined) | RH5108-004 | `VerifyNoCodeFixIsOffered(source, mode, symbols)` | fails (offered) |
| `CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix` (8 rows: `/* */` in front of a comma, on its own line, in front of `)`, inside a parameter, behind a default's `=`; `#pragma` between parameters and in front of `)`; `#if false` disabled text; each row LF and CRLF) | RH5108-004 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode` (`///` at the end of a line and on its own line, `/** */` followed by a parameter and on its own line, × Parse/Diagnose/None; LF and CRLF) | RH5108-004, FC-040 | `VerifyNoCodeFixIsOffered(source, mode)` | fails (offered) |
| `CommentOrDirectiveInFrontOfAnOpeningParenthesisThatStartsALineWithholdsTheFix` (own-line `//` and `#pragma` in front of a `(` that starts a line) | RH5108-004 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` (LF, CRLF; also `void N // c` in front of `(`) | RH5108-003, RH5108-004 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixLaysOutTheParameterListOfARecordADelegateAndAUnion` (LF, CRLF) | RH5108-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixLaysOutTheParameterListOfEveryKindOfMember` (LF, CRLF): constructor with `: base` on the next line, expression-bodied method, generic method with `where`, operator, conversion operator, attribute list on its own line, local function | RH5108-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `SpecExampleNoFixIsOfferedInADocumentWithASyntaxError` (no action, and a Fix All leaves the document unchanged) | RH5108-005 | `VerifyNoCodeFixIsOffered` + `Verify(src, src)` with `MarkupMode.Allow` | fails (offered) |
| `NoFixIsOfferedOnceASyntaxErrorIsAdded` | RH5108-005 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | fails (offered) |
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (LF, CRLF) | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` (LF, CRLF) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` (LF, CRLF) | SHARED-FIX-010, FC-041/FC-043 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `GetFixAllScenario` (rewritten: two multi-line lists, one with a shared line) | FC-008 | `BatchCodeFixTestsBase.FixAllCorrectsEveryDiagnostic` | fails (diff) |

### RH5105 (`RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests.cs`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleFixLaysOutTheParameterList` (LF, CRLF) | RH5105-003 | `VerifyEachCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | fails (diff) |
| `FixSplitsParametersThatShareALineAmongWrappedOnes` (LF, CRLF) | RH5105-003 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `CommentBehindTheClosingParenthesisKeepsTheFix` (LF, CRLF) | RH5105-003, RH5105-004 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `SpecExampleCommentInTheListWithholdsTheFix` (LF, CRLF) | RH5105-004 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `CommentOrDirectiveInTheListWithholdsTheFix` (9 rows: `// all` behind `(`, `/* */` in front of the first parameter, in front of a comma, between two parameters on one line, in front of `)`, inside a parameter; `#pragma`; `#if false`; `#if DEBUG`; each LF/CRLF, DEBUG undefined/defined) | RH5105-004 | `VerifyNoCodeFixIsOffered(source, Parse, symbols)` | fails (offered) |
| `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode` (4 shapes × 3 modes; LF and CRLF) | RH5105-004, FC-040 | `VerifyNoCodeFixIsOffered(source, mode)` | fails (offered) |
| `FixLaysOutTheParameterListOfEveryKindOfType` (LF, CRLF): record, record struct, delegate, union, class and struct primary constructors, extension block | RH5105-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixLaysOutTheParameterListOfEveryKindOfMember` (LF, CRLF): constructor with `: base`, finalizer (0 parameters), generic method with `where`, operator, conversion operator, local function, anonymous method whose body keeps its lines | RH5105-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (LF, CRLF) | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` (LF, CRLF) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` (LF, CRLF) | SHARED-FIX-010, FC-043 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixAllLaysOutAnAnonymousMethodParameterListOnALineTheFixOfAnEarlierListMoves` (LF, CRLF) | SHARED-FIX-002, RH5105-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (diff) |
| `VerifyFixAlignsTheRemainingParametersUnderTheFirst` (renamed from `VerifyFixKeepsTheLayoutOfTheRemainingParameters`; `int second` moves from column 15 to 16) | RH5105-003 | `Verify` | fails (diff) |
| `GetFixAllScenario` (rewritten, stale "gap-only fix" comment replaced; FC-031) | FC-008 | `FixAllCorrectsEveryDiagnostic` | fails (diff) |

### RH5106 (`RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests.cs`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleFixLaysOutTheParameterList` (LF, CRLF; method, lambda, list without parameters) | RH5106-003 | `VerifyEachCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | fails (diff) |
| `FixPutsAFirstParameterBelowTheOpeningParenthesisBehindIt` (LF, CRLF) | RH5106-003 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixLaysOutAListOfOneAndAListOfThreeParameters` (LF, CRLF) | RH5106-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `CommentsOutsideTheListKeepTheFix` (LF, CRLF; `) // after`, `N /* note */ (`) | RH5106-003, RH5106-004 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `SpecExampleCommentInTheListWithholdsTheFix` (LF, CRLF) | RH5106-004 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `CommentOrDirectiveInAFurtherGapOrInsideAParameterWithholdsTheFix` (9 rows: `/* */` in front of the first parameter, own-line `//` in front of it, `/* */` in front of a comma, between two parameters on one line, inside a parameter, behind a default's `=`; `#pragma`; `#if false`; `#if DEBUG`; each LF/CRLF, DEBUG undefined/defined) | RH5106-004 | `VerifyNoCodeFixIsOffered(source, Parse, symbols)` | fails (offered) |
| `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode` (4 shapes × 3 modes; LF and CRLF) | RH5106-004, FC-040 | `VerifyNoCodeFixIsOffered(source, mode)` | fails (offered) |
| `FixLaysOutTheParameterListOfEveryKindOfType` (LF, CRLF; same kinds as for RH5105) | RH5106-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixLaysOutTheParameterListOfEveryKindOfMember` (LF, CRLF; same kinds as for RH5105, finalizer `~C(⏎)` included) | RH5106-003 | `VerifyEachCodeFixWithEndOfLine` | fails (diff) |
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (LF, CRLF) | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` | fails (offered) |
| `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` (LF, CRLF) | SHARED-FIX-013 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` (LF, CRLF) | SHARED-FIX-010 | `VerifyCodeFixWithEndOfLine` | fails (diff) |
| `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` (LF, CRLF) | SHARED-FIX-002, RH5106-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (diff) |
| `GetFixAllScenario` (rewritten, stale comment replaced; FC-031) | FC-008 | `FixAllCorrectsEveryDiagnostic` | fails (diff) |

### Shared and cost

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5115IndexAccessMustStayOnExpressionLineAnalyzerTests.SpecExampleFixJoinsAnIndexAccessToTheExpressionOfAReturnStatement` (LF, CRLF): the new SHARED-WS-003 example | SHARED-WS-003, RH5115-004 | `VerifyCodeFixWithEndOfLine` | passes |
| `ParameterListLayoutCodeFixCostTests.ApplyingTheRH5108FixGrowsLinearlyWithTheNumberOfParameters` | FC-046 | own harness (copy of the RH5109 cost harness, ratio of 400 against 3200 parameters, LF and CRLF) | fails (output assert: list not laid out) |
| `…ApplyingTheRH5105FixGrowsLinearlyWithTheNumberOfParameters` | FC-046 | same | fails (output) |
| `…ApplyingTheRH5106FixGrowsLinearlyWithTheNumberOfParameters` | FC-046 | same | fails (output) |

### Existing tests changed or left

- **Removed `[Requirement("SHARED-WS-003")]`:** RH5105, RH5106, and RH5108 no longer use SHARED-WS-003. I removed the tag from those tests and kept their RH5105-003, RH5106-003, and RH5108-003 tags:
  - RH5105: `VerifyIssueIsDetectedAndFixed`, `VerifyIssueIsFixedWithCrLf`, and the renamed test.
  - RH5106: `VerifyIssueIsDetectedAndFixed`, `VerifyEmptyParameterListIssueIsDetectedAndFixed`, `VerifyIssueIsFixedWithCrLf`.
  - RH5108: `VerifyIssueIsDetectedAndFixed`, `VerifyIssueIsFixedWithCrLf`.
  - The new RH5115 test now carries SHARED-WS-003. `scripts/test.sh --project architecture` passes, 295 of 295, `EveryRequirementOfAnEnforcedSpecIsCovered` included.
- **Left unchanged, because they assert an output the change keeps** (single-line lists, lists already aligned, or "not reported" cases):
  - RH5108: every per-kind single-parameter test, the union tests, and the `SHARED-JOIN-001` not-reported tests.
  - RH5105: per-kind tests, `VerifyRemainingDirectParameterListParentsAreDetected`, the syntax-error tests (SHARED-JOIN-002), the union tests, and `VerifyFixIsNotOfferedWhen{Comment,Directive}IsInGap`.
  - RH5106: `VerifyIssueIsDetectedAndFixed`, `VerifyConstructorIssueIsDetectedAndFixed`, `VerifyEmptyParameterListIssueIsDetectedAndFixed`, the union tests, and `VerifyNoDiagnosticAndNoCodeFixWhen…`.
  - All of these pass on 8da1cf5.
- **No other test project fixes these rules.** I ran `rg` for RH5105, RH5106, and RH5108 over `tests/`. Besides the three analyzer test files above, the only hits are the formatter parity tests `Formatter/Formatting/RH510{5,6,8}*FormatterTests.cs`, which check the formatter, not the fix, and are unaffected.

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

- **SHARED-FIX-010, the refused cell.** Every FMT-UNSUP shape that can stand inside a parameter list holds a comment, a directive, or disabled text:
  - FMT-UNSUP-009, -018, -020, and -023, and FMT-UNSUP-017's "behind a modifier".
  - RH5108-004 withholds every such list first, so no input reaches the SHARED-FIX-010 refusal on its own. The row "Delimited comment behind the equals sign of a default value" (FMT-UNSUP-020) exercises one of these shapes and expects "no fix".
  - Only the other side is tested: a refused declaration outside the list keeps the fix (`FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses`, one per rule).
- **The gap the rule itself reports.** It is not reported when it holds a comment or a directive (SHARED-JOIN-001). Existing tests pin this:
  - RH5108: `VerifyNoDiagnosticWhenCommentSitsInParameterGap`, `…DirectivesArePresent`, `…CommentPrecedesTheFirstParameter`, `…DisabledTextIsInGap`.
  - RH5105: `VerifyNoDiagnosticWhen{Comment,Directive}IsInGap`, `…CommentFollowsTheDeclarationName`, `…DisabledTextIsInGap`.
  - RH5106: `VerifyNoDiagnosticAndNoCodeFixWhen{Directives,Comment}…`, `…CommentPrecedesTheClosingParenthesis`, `…DisabledTextIsInGap`.
- **RH5105 and RH5106 in a document with a syntax error.** They report nothing there (SHARED-JOIN-002), so no fix cell exists. `VerifyUnrelatedSyntaxErrorSuppressesTheWholeFile` and `VerifySame…WithoutTheUnrelatedSyntaxError` pin this for both rules.
- **The Fix All "moved line" cell for RH5108.** No list RH5108 reports can stand on a line that another RH5108 fix moves:
  - RH5108 does not report lambdas or anonymous methods (`RH5108ParameterListMustFollowDeclarationAnalyzer.Initialize`).
  - A local function cannot stand in an expression body or a parameter.
  - The scenario comment in `GetFixAllScenario` says so.
  - RH5105 and RH5106 do have this cell, through an anonymous method and a lambda, and it is tested for each.
- **Picking the element (FC-026), "same element twice".** Two identical parameters do not compile (CS0100). Every list of three already repeats the `int` token.
- **One fixture per list kind.** Each element-count cell (1, 2, 3+ parameters, and 0 for RH5106) uses one list kind only, because the dispatch is per list.
- **The `#region` directive in a list.** It is FMT-UNSUP-023 and RH7303; RH5108-004 withholds it as "any directive". The `#pragma` and `#if` rows cover the directive branch of the guard.
- **FC-018, FC-036 (renames), FC-022, FC-023, FC-045, FC-029:** they cannot reach a layout fix of a parameter list.
- **FC-010, FC-011, FC-012 (formatter phases):** no phase changes.
- **FC-028:** the fixes use only the document-scoped entry point.
- **FC-013 (analyzer and formatter parity):** `AssertFormattingChangesNothing` covers it on the spec-example outputs. The formatter parity tests of the three rules stay.
- **FC-038 to FC-043 (declared shapes):** nothing is declared unsupported (batch-2 answer 2B). FC-041 and FC-043 are covered by the refused-body tests.
- **Rule pages:** `AnalyzerPackageMetadataTests` keeps them in sync. The spec author states the pages already carry the section-6 sentences.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5105OpeningParenthesis|FullyQualifiedName~RH5106ClosingParenthesis|FullyQualifiedName~RH5108ParameterList|FullyQualifiedName~RH5115IndexAccess|FullyQualifiedName~ParameterListLayoutCodeFixCostTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

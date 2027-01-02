Role: test implementer
Commit: 9ff23d9
Verdict: reproduced

All tests are in the new class `tests/Reihitsu.Analyzer.Test/Clarity/RH3103UseShorthandForNullableTypesLeadingTriviaTests.cs` (base: `BatchCodeFixTestsBase`). Focused run of every RH3103 test on the unchanged production code: 229 total, 79 failed, 150 passed; every failure is in the new class. Every failure reports the same difference, `Nullable<int>` left where `int?` is expected: no fix is applied. None is a compiler error or a layout difference.

## Tests

`fails` = fails today, must pass after the change. `passes` = passes today, must keep passing. Each row runs under LF and CRLF, as separate data rows or inside the helper.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsOfferedBelowACommentLineWithAndWithoutAModifierInFrontOfTheType` (the reproduction: the issue's input) | RH3103-004, RH3103-005, SHARED-FIX-006, SHARED-FIX-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsTheLinesInFrontOfTheNameOfTheSpecExample` | RH3103-004, RH3103-005, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsTheOrdinaryCommentsInFrontOfAFieldTypeAsWritten` (10 shapes) | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-003, FC-004, FC-021) | `VerifyCodeFixWithEndOfLine` | fails, except `Comment behind a modifier` (`private // behind`), which passes |
| `FixKeepsTheDocumentationCommentOfAFieldInFrontOfItsTypeAsWritten` (6 shapes) | RH3103-004, RH3103-005, SHARED-FIX-006 (documentation-comment ownership) | `VerifyCodeFixWithEndOfLine` | fails |
| `FixKeepsTheDirectivesInFrontOfAFieldTypeAsWritten` (7 shapes) | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-005, FC-020) | `VerifyCodeFixWithEndOfLine` | fails |
| `FixKeepsTheRegionThatHoldsTheFieldAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-020) | `VerifyCodeFixWithEndOfLine` | fails |
| `FixKeepsTheConditionalGroupAroundAFieldTypeInItsActiveBranchAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-020) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsTheCommentLineInFrontOfEachNameForm` (dotted, `global::`, alias, array element) | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-016) | `VerifyCodeFixWithEndOfLine` | fails |
| `FixKeepsTheLineInFrontOfAnInterfacePropertyTypeAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-027) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsTheLineInFrontOfALocalVariableTypeAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-027) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixAllKeepsTheLinesInFrontOfSeveralParameterTypesAsWritten` (first, middle, and last parameter) | RH3103-004, RH3103-005, SHARED-FIX-002, SHARED-FIX-006 (FC-008) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `FixKeepsTheLineInFrontOfATypeInTypeofAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-027) | `VerifyCodeFixWithEndOfLine` | fails |
| `FixKeepsTheLineInFrontOfAUsingAliasTargetAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-027) | `VerifyCodeFixWithEndOfLine` | fails |
| `CommentInFrontOfANestedTypeWithholdsOnlyTheFixOfTheOuterType` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-002, FC-027) | `Verify` with markup in the fixed state | fails |
| `FixKeepsTheCommentLineInsideAnInterpolatedStringAsWritten` | RH3103-004, RH3103-005, SHARED-FIX-006 (FC-022) | `VerifyCodeFixWithEndOfLine` | fails |
| `DocumentationCommentInFrontOfTheNameInsideAnInterpolatedStringFollowsTheDocumentationMode` | RH3103-005 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`, `VerifyCodeFixWhereDocumentationIsNotParsed` | passes |
| `DocumentationCommentLineInFrontOfAParameterTypeFollowsTheDocumentationMode` (`///`, `/** */`) | RH3103-005 (FC-003) | the same two | fails: withheld in `Parse` and `Diagnose` as expected, but also in `None` |
| `DocumentationCommentLineInFrontOfALocalVariableTypeFollowsTheDocumentationMode` (`///`, `/** */`) | RH3103-005 (FC-003) | the same two | fails, as above |
| `DocumentationCommentThatDocumentsNothingInFrontOfAFieldTypeWithholdsTheFix` (6 shapes) | RH3103-005 (FC-003) | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | passes |
| `CommentOrDirectiveInsideTheReplacedNameWithholdsTheFix` (4 shapes) | RH3103-005 (FC-001, FC-005) | the same | passes |
| `CommentOrDirectiveInsideOrBehindTheNameWithholdsTheFixBelowAnotherOne` (3 shapes) | RH3103-005 (FC-003) | the same | passes |
| `CommentThatSharesItsLineWithTheTypeWithholdsTheFix` (3 shapes) | SHARED-FIX-017 | the same | passes |
| `SpecExampleCommentBehindTheAliasOrDocumentingNothingWithholdsTheFix` | RH3103-005 | the same | passes |
| `FixAllCorrectsEveryDiagnostic` through `GetFixAllScenario` (comment line, `#pragma`) | inherited base test | `BatchCodeFixTestsBase` | fails |

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The issue's input | LF | code fix, single and Fix All | reproduced | `_a` and `c` stay `Nullable<int>` and only `_b` becomes `int?`; expected `int?` for all three, comment lines as written |
| The issue's input | CRLF | code fix, single and Fix All | reproduced | the same |

All three types are reported, as the issue says.

## Not covered, and why

- Further parents the skeptic lists (method, indexer, record parameter, delegate, operator, parameter behind `ref`, local function, `foreach` variable, `default`, `as`, cast, `new`, tuple element, lambda parameter, `out` variable, first statement of a top-level file): `rg -n "CanApplyCodeFix|ContainsUnsupportedComment" src` shows one call site, `RegisterCodeFixesCoreAsync`, and neither method reads the parent. Seven parents are covered: field, interface property, parameter, local variable, type argument, `typeof`, using alias target.
- Lines behind the type, and a comment or directive inside the name alone: pinned by `RH3103UseShorthandForNullableTypesTriviaTests` and `RH3103UseShorthandForNullableTypesAnalyzerTests`.
- `/** */` in front of a parameter name on its line: pinned by `DelimitedDocumentationCommentInsideTheAngleBracketsOrInFrontOfTheNameWithholdsTheFix`.
- Formatter parity, idempotency, FC-010 to FC-014, FC-038 to FC-043: no formatter phase writes `T?`, and this fix does not call the formatter.
- FC-018, FC-036: no rename. FC-045: no type of an expression is read. FC-046: no depth or length case; the tests cannot state one before the change exists.
- Existing tests that assert an output the change alters: none found in the two RH3103 test classes, the only test sources that name the rule.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3103"` (229 tests, the two existing classes included)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3103UseShorthandForNullableTypesLeadingTriviaTests"`
- `scripts/test.sh --project architecture` (375 passed)

## Follow-up candidates

_None._

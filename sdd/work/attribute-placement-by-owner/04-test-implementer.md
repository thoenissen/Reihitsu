Role: test implementer
Commit: 82a6300d
Verdict: tests written

Paths are relative to `tests/Reihitsu.Analyzer.Test/`; a rule's class is `Formatting/RH55xx…AnalyzerTests.cs`, its formatter class `Formatter/Formatting/RH55xx…FormatterTests.cs`. "Red" was run on the unchanged production code and fails on the missing or extra diagnostics, on the changed fix output, or on the number of Fix All iterations. Run: 820 rows, 69 red, 751 green; 5 of the green rows are new.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule` in RH5505–RH5522, RH5525, RH5526, RH5530, RH5531 (22 tests) | the rule's `-001`, SHARED-ATTR-028 | `Verify` with the new `ParamAndTypevarAttributeListSources` | red |
| RH5505 `VerifyFixAllSeparatesTwoClassesWithParamListsOnOneLine` | SHARED-ATTR-026, SHARED-ATTR-028; FC-026 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | red |
| RH5517 `VerifyFixAllSeparatesTwoFieldsWithParamListsOnOneLine` | SHARED-ATTR-026, SHARED-ATTR-028; FC-026 | same | red |
| RH5513 `VerifyFixAllPlacesParamAndTypevarListsOnTheirOwnLines` | RH5513-001, SHARED-ATTR-028 | same | red |
| RH5513 `VerifyCommentsAroundAParamListAreTreatedAsForAListWithoutASpecifier` | SHARED-ATTR-005, SHARED-ATTR-028, SHARED-ATTR-029 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | red |
| RH5514 `VerifyFixAllSplitsParamAndTypevarListsAndKeepsTheirSpecifiers` | RH5514-001, SHARED-ATTR-028 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | red |
| RH5514 `VerifyDiagnosticWithoutCodeFixForAParamListWithACommentInside` | SHARED-ATTR-019, SHARED-ATTR-028 | `VerifyNoCodeFixIsOffered` | red |
| RH5530 `VerifyFixAllPlacesListsOfDeclarationsOnOneLineThatAreNoInlineAutoProperties` | RH5530-001, RH5530-003, RH5530-004, SHARED-ATTR-006, SHARED-ATTR-028, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | red |
| RH5530 `VerifyFixAllPlacesListsOfBothAccessorsOfADeclarationOnOneLine` | RH5530-001, RH5530-004, SHARED-FIX-002 | same | red |
| RH5530 `VerifyDiagnosticForEveryConditionThatEndsTheExemptionOfAPropertyOnOneLine` | RH5530-001, SHARED-ATTR-005, SHARED-ATTR-006; FC-003, FC-021 | `Verify` | red |
| RH5530 `VerifyCodeFixPlacesAParamListOfASetterInAMultiLineAccessorList` | RH5530-001, RH5530-004, SHARED-ATTR-006, SHARED-ATTR-028 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | red |
| RH5530 `VerifyAccessorListsOfAnEventOnOneLineWithoutAccessorBodiesAreJudgedAsThoseOfAnAutoProperty` | RH5530-001, SHARED-ATTR-006; FC-003 | `Verify`, compiler diagnostics off (CS0073) | green |
| RH5531 `VerifyDiagnosticWithoutCodeFixForDeclarationsOnOneLineThatAreNoInlineAutoProperties` | RH5531-001, RH5531-006, SHARED-ATTR-014, SHARED-ATTR-022, SHARED-ATTR-028 | `VerifyNoCodeFixIsOffered`, LF and CRLF | red |
| RH5531 `VerifyFixAllMergesTheListsOfEveryTargetOnInlineAutoProperties` | RH5531-002, RH5531-005, SHARED-ATTR-015, SHARED-ATTR-018, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | red |
| RH5531 `VerifyNoDiagnosticForListsOfInlineAutoPropertiesThatNameNoCommonTarget` | RH5531-002, SHARED-ATTR-015 | `Verify` | green |
| RH5531 `VerifyNoDiagnosticForTwoListsOfOneTargetOutsideInlineAutoProperties` | RH5531-001, SHARED-ATTR-006; FC-003 | `Verify` | green |
| RH5531 `VerifyAccessorListsOfAnEventOnOneLineWithoutAccessorBodiesAreJudgedAsThoseOfAnAutoProperty` | RH5531-001, RH5531-002, SHARED-ATTR-006, SHARED-ATTR-014 | `Verify`, compiler diagnostics off (CS0073) | green |
| RH5531 `VerifyCodeFixSplitsAParamListOfASetterInAMultiLineAccessorList` | RH5531-001, RH5531-005, SHARED-ATTR-014, SHARED-ATTR-028 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | red |
| RH5524, RH5529, RH5531 `VerifyFixAllMergesTheListsOfSeveralTargetsInOneIteration` (4, 2, 3 rows) | RH5524-003 / RH5529-003 / RH5531-002 and RH5531-005, SHARED-ATTR-018, SHARED-FIX-002; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF in each row | red; the RH5524 row whose targets do not alternate is green |
| RH5524, RH5529, RH5531 `VerifyFixAllMergesAlternatingGroupsOfThreeOrMoreListsInOneIteration` (1, 1, 3 rows) | same | `Verify` with one Fix All iteration, LF and CRLF in each row | red |
| RH5531 `VerifyFixAllMergesThreeAlternatingTargetsOfOneAccessorInOneIteration` | RH5531-002, RH5531-005, SHARED-ATTR-015, SHARED-ATTR-018, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | red |
| Formatter RH5513 `VerifyFormatterClearsTheDiagnosticOfParamAndTypevarListsOnMethods` | RH5513-001, SHARED-ATTR-028, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | red |
| Formatter RH5530 `VerifyFormatterClearsTheDiagnosticsOfDeclarationsOnOneLineWithAccessorBodies` | RH5530-001, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | red |
| Formatter RH5531 `VerifyFormatterClearsTheDiagnosticsOfListsOfEveryTargetAndOfAccessorsWithBodies` | RH5531-001, RH5531-002, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | red |

### Existing tests changed

| Old test | Now | Requirement | Expected now |
|---|---|---|---|
| `VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner` of RH5505, RH5506, RH5513, RH5514, RH5530, RH5531 | removed; replaced by the first row above | SHARED-ATTR-028 | – |
| RH5530 `VerifyNoDiagnosticForSingleLineIndexerAccessorAttributeWithPropertyAttribute` | `VerifyDiagnosticAndCodeFixFor…` | RH5530-001, RH5530-004, SHARED-ATTR-006 | red |
| RH5530 `VerifyNoDiagnosticForSingleLineEventAccessorAttributeWithPropertyAttribute` | `VerifyDiagnosticAndCodeFixFor…` | RH5530-001, RH5530-004, SHARED-ATTR-006 | red |
| RH5530 `VerifyNoDiagnosticForCommentInsideAccessorAttributeListOfSingleLineProperty` | `VerifyDiagnosticAndCodeFixFor…` | RH5530-001, RH5530-004, SHARED-ATTR-006, SHARED-ATTR-029 | red |
| RH5531 `VerifyDiagnosticWithoutCodeFixWhenCommentSitsBetweenOneLineAccessorLists` | `VerifyNoDiagnosticWhenCommentSitsBetweenOneLineAccessorLists`; the RH5530 half is property `U` of the exemption test | RH5531-001, SHARED-ATTR-006 | red |
| Formatter RH5530 `VerifyFormatterPlacesAnAccessorsListWithACommentBetweenItsBracketsOnALineOfItsOwn` (not named by an earlier handover) | same name; its input is now marked as reported | FMT-BREAK-069 | red |

The tests of the same name in RH5524 and RH5529, and the SHARED-ATTR-028 tests of RH5523, stay: those rules stay silent on the other owners.

### How the expected outputs were checked

The outputs come from the specs. Where the fix cannot run yet, today's fix was run on the same code with a specifier that is already checked (`scripts/apply-fix.sh`, LF and CRLF): `return:` under RH5527 for the RH5530 fixes, no specifier for RH5505, RH5513, RH5514, and RH5517, and the RH5524 and RH5529 rows as written with single fixes. All 38 results equal the expected text. The RH5531 merge outputs were not run; they are derived from SHARED-ATTR-018 and the examples of RH5531-002 and RH5531-005. `scripts/format.sh` writes the expected text of the three new formatter tests. Both shared sources compile.

## Not covered, and why

- **The fix of the other rules on a `param:` list** (RH5507, RH5509, RH5511, RH5515, RH5519, RH5521, RH5525; RH5506, RH5508, RH5510, RH5512, RH5516, RH5518, RH5520, RH5522, RH5526). `rg "override.*(IsAttributeListInScope|Resolve.*Mode)"` finds overrides only for RH5513, RH5514, RH5530, and RH5531, all covered; the other providers supply a constant target to the shared bases, which RH5505 and RH5517 cover for the placement and RH5524 and RH5529 for the shape. The split runs through RH5514 and RH5531.
- **Top-level local functions.** `TryResolveImplicitTarget` reads the local function node, not its parent; the nested one is covered.
- **`param:`/`typevar:` on an extension block** — does not compile (CS7014).
- **`param:` on parameters, crossed specifiers, lambdas** — pinned by the SHARED-ATTR-028 tests of RH5523, RH5524, RH5529 and by the SHARED-ATTR-027 tests.
- **A comment in front of the `=` or behind the accessor list, an initializer over several lines, a property attribute above** — pinned in RH5530, RH5531, and `AttributeTargetUtilitiesTests`.
- **RH5527 on the mixed `[return: A] [B] get => 1;`** — RH5527 does not change; its report on such a property is pinned by `VerifyDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithExpressionBody`, without the second list.
- **A directive in the gap or between the brackets** — the guards read no specifier; pinned without one (RH5513, RH5514, RH5531), and for a merge by RH5524 `VerifyFixAllMergesOnlyTheListsWithoutAConditionalDirective`. A directive cannot stand in an accessor list on one line.
- **Formatter idempotency and CRLF** — `VerifyFormatter` checks both; the formatter does not change, and `ParamAndTypevarListOnOtherOwnerPlacementTests` is green (25).
- **FC-046, cost of Fix All of the shape fixes.** No cost test: the skeptic found that the sibling scan does not grow. If the repair adds a walk per diagnostic or changes the Fix All provider, its cost on a long document is not measured by any test here; the only cost test that runs a Fix All is that of RH5107.
- **FC-006, FC-018, FC-022 to FC-025, FC-036, FC-038 to FC-043, FC-045** — no renamed symbol, literal, expression, type, or unsupported shape is involved.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH5505|FullyQualifiedName~.RH5506|FullyQualifiedName~.RH5507|FullyQualifiedName~.RH5508|FullyQualifiedName~.RH5509|FullyQualifiedName~.RH551|FullyQualifiedName~.RH552|FullyQualifiedName~.RH5530|FullyQualifiedName~.RH5531"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ParamAndTypevarListOnOtherOwnerPlacementTests"
scripts/test.sh --project architecture
```

Architecture tests: 368 passed.

## Follow-up candidates

_None._

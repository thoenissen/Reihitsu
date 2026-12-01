Role: test implementer
Commit: aab97e51fb1c9320e6f1842138f3ce6d10d3d305
Verdict: tests written

The issue reports no wrong output, so nothing is reproduced (lead decision 1). No existing test's expected value was edited. My prompt carried no intended fix or suspected cause.

## Tests

The Core unit tests below name the shared owners. Lead decisions 2 and 5 put M1, M2, and M3 in `Reihitsu.Core`. I put them on `SyntaxNodeUtilities`, next to `IsAutoPropertyAccessorList`, which is already the shared test the composite builds on. Under decision 4, the composite is named for what it tests. The tests fix these signatures for the implementer:

- `public static bool SyntaxNodeUtilities.HasAttributedAccessor(AccessorListSyntax accessorList)` (M1)
- `public static bool SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(AccessorListSyntax accessorList)` (M2): `IsAutoPropertyAccessorList && InteriorContainsCommentOrDirective == false`, without the missing-`{` guard (decision 3)
- `public static SyntaxToken SyntaxNodeUtilities.GetSignatureStartToken(BasePropertyDeclarationSyntax declaration)` (M3): the first modifier, or the first token of the type when there is none

On this head these three tests files fail to compile, and only with `CS0117` for those three names: 3 errors for `GetSignatureStartToken`, 6 for `HasAttributedAccessor`, 16 for `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective`.

To check the expected values against today's copies, I made a throwaway worktree, now removed. It changed only the test file: each new name mapped to today's expression, for example `Accessors.Any(a => a.AttributeLists.Count > 0)`. There, `scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests|FullyQualifiedName~AttributeTargetUtilitiesTests"` gave `Passed: 130, Failed: 0`. So every new Core expectation matches today's answers.

All other new tests compile and pass on this head. They are characterization tests that the refactor must keep green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Core `SyntaxNodeUtilitiesTests.HasAttributedAccessorReturnsFalseWithoutAccessorAttributes` | RH5408-002, FMT-BREAK-024; FC-015 | direct unit | compile error (M1 missing) |
| Core `…HasAttributedAccessorIgnoresPropertyAttributeList` | RH5408-002, FMT-BREAK-024 | direct unit | compile error |
| Core `…HasAttributedAccessorReturnsTrueForAttributedFirstAccessor` | RH5408-002, FMT-BREAK-024 | direct unit | compile error |
| Core `…HasAttributedAccessorReturnsTrueForAttributedSecondAccessor` | RH5408-002, FMT-BREAK-024 | direct unit | compile error |
| Core `…HasAttributedAccessorReturnsTrueForBothAccessorsAttributed` | RH5408-002, FMT-BREAK-024 | direct unit | compile error |
| Core `…HasAttributedAccessorReturnsTrueForAttributedAccessorWithBody` | FC-003 (independent of bodies) | direct unit | compile error |
| Core `…IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsTrueForSingleLineAutoList` | FMT-BREAK-024, SHARED-ATTR-006 | direct unit | compile error (M2 missing) |
| Core `…ReturnsTrueForMultiLineAutoList` | FMT-BREAK-024 | direct unit | compile error |
| Core `…ReturnsTrueForAttributedAutoAccessor` | SHARED-ATTR-006 | direct unit | compile error |
| Core `…IgnoresCommentBehindClosingBrace` | FMT-BREAK-024, SHARED-ATTR-006; FC-001 | direct unit | compile error |
| Core `…IgnoresCommentInFrontOfOpeningBrace` | FC-001 (signature gap is outside the list) | direct unit | compile error |
| Core `…ReturnsTrueForEventAccessorList` | owner axis (event) | direct unit | compile error |
| Core `…ReturnsFalseForBlockBody` | FMT-BREAK-024, SHARED-ATTR-006 | direct unit | compile error |
| Core `…ReturnsFalseForExpressionBodyOnSecondAccessor` | FMT-BREAK-024, SHARED-ATTR-006 | direct unit | compile error |
| Core `…ReturnsFalseForBlockCommentBetweenAccessors` | FMT-BREAK-024, SHARED-ATTR-006; FC-019 | direct unit | compile error |
| Core `…ReturnsFalseForLineCommentOnOwnLine` | FMT-BREAK-024; FC-021 | direct unit | compile error |
| Core `…ReturnsFalseForCommentBehindOpeningBrace` | FMT-BREAK-024; FC-001 | direct unit | compile error |
| Core `…ReturnsFalseForDocumentationComment` | FMT-BREAK-024 | direct unit | compile error |
| Core `…ReturnsFalseForDelimitedDocumentationComment` | FMT-BREAK-024 | direct unit | compile error |
| Core `…ReturnsFalseForConditionalDirective` (`#if` with disabled text) | FMT-BREAK-024; FC-005, FC-020 | direct unit | compile error |
| Core `…ReturnsFalseForPragmaDirective` | FMT-BREAK-024; FC-005, FC-020 | direct unit | compile error |
| Core `…ReturnsFalseForCommentInsideAccessorAttributeList` | FMT-BREAK-024, SHARED-ATTR-006 | direct unit | compile error |
| Core `…GetSignatureStartTokenReturnsFirstModifierBehindPropertyAttributes` | RH5408-001 | direct unit | compile error (M3 missing) |
| Core `…GetSignatureStartTokenReturnsFirstTypeTokenWithoutModifiers` (qualified type `System.Int32`) | RH5408-001 | direct unit | compile error |
| Core `…GetSignatureStartTokenReturnsFirstModifierOfIndexer` | FMT-BREAK-024 | direct unit | compile error |
| Core `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseForCommentInsideAccessorAttributeList` | SHARED-ATTR-006 | direct unit | false; passes (in worktree check) |
| Core `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsTrueForBodylessEventAccessor` | owner axis (event); characterization | direct unit | true; passes (in worktree check) |
| Analyzer `RH5408…AnalyzerTests.VerifySecondAttributedAccessorAutoPropertyIsNotFlagged` | RH5408-002 | `Verify(source)` | no diagnostic; passes |
| Analyzer `RH5408…AnalyzerTests.VerifySecondAttributedAccessorAutoPropertyIsNotOfferedACodeFix` | FC-009 (fix re-check of M1) | `GetCodeFixActionsAsync`, injected diagnostic | no action; passes |
| Analyzer `RH5408…AnalyzerTests.VerifyConditionalDirectiveInsideAccessorListAutoPropertyIsNotFlagged` | RH5408-003; FC-005, FC-020 | `Verify(source)` | no diagnostic; passes |
| Analyzer `RH5408…AnalyzerTests.VerifyPragmaDirectiveInsideAccessorListAutoPropertyIsNotFlagged` | RH5408-003; FC-005, FC-020 | `Verify(source)` | no diagnostic; passes |
| Analyzer `RH5408…AnalyzerTests.VerifyDirectiveInsideAccessorListAutoPropertyIsNotOfferedACodeFix` | FC-005, FC-009 (fix re-check of M2) | `GetCodeFixActionsAsync`, injected diagnostic | no action; passes |
| Analyzer `RH5530…AnalyzerTests.VerifyNoDiagnosticForCommentInsideAccessorAttributeListOfSingleLineProperty` | characterization (skeptic's fixture) | `Verify(source)` | no diagnostic; passes |
| Formatter `AutoAccessorListLayoutTests.AutoPropertyWithConditionalDirectiveInAccessorListIsLaidOut` | FMT-BREAK-025; FC-005, FC-020 | `AssertRuleResult(input, expected)` (LF + CRLF, second pass, phase stability) | laid out; passes |
| Formatter `AutoAccessorListLayoutTests.AutoPropertyWithPragmaDirectiveInAccessorListRemainsLaidOut` | FMT-BREAK-025; FC-005 | `AssertRuleResult(input)` | unchanged; passes |
| Formatter `AutoAccessorListLayoutTests.AttributedAutoPropertyWithDirectiveInAccessorListRemainsLaidOut` | FMT-BREAK-025; FC-005 | `AssertRuleResult(input)` | unchanged; passes |
| Formatter `AutoAccessorListLayoutTests.SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` | FMT-BREAK-025 | `AssertRuleResult(input, expected)` | the skeptic's fixture output; passes |
| Formatter `AutoAccessorListLayoutTests.AutoEventAccessorListWithInteriorCommentIsLaidOut` | FMT-BREAK-025 | `AssertRuleResult(input, expected)` | laid out; passes |

The Core table rows shorten the names; every row whose name starts with `…` uses the prefix `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` (rows 8–22) or the class `SyntaxNodeUtilitiesTests` (rows 2–6, 23–25).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| no reported wrong output (structural issue, lead decision 1) | — | — | — | — |

## Not covered, and why

- **Cells the existing tests already pin** (`coverage-first.md`): these are the skeptic's tables in `01-skeptic.md`, *Breaking inputs*. That covers first-only and both-accessors attributed, a property attribute only, the injected diagnostic on an accessor with an attribute, indexer one-line and multi-line, block or expression bodies, `/* */` between accessors, `//` and `///` in RH5408, a comment behind `}` on all four surfaces, the event owner of the formatter layout (`AutoEventAccessorListRemainsUnchanged`), and a property attribute on the line above. I wrote no new test for any of these.
- **M4 (the signature joins onto `{`) and M5 (initializer and semicolon gaps), and RH5408 eligibility as a whole:** no new unit test.
  - Decision 5 puts M5 and the eligibility on the RH5408 analyzer as `internal static`, and M4's home depends on whether the formatter's statement folds in. A test there would fix a home that is the implementer's choice.
  - Existing tests pin every branch: comment and directive in the signature gap, the wrapped signature, comment and directive in the initializer and semicolon gaps, the own-line `=` and `;`, and their code-fix withholding tests.
- **Missing `{` (decision 3):** not tested. A missing `{` is a syntax error. The formatter returns syntax-invalid input unchanged (`sdd/formatter-architecture.md`), and RH5408 checks the composite only behind `IsAutoPropertyAccessorList` on a parsed property. No caller reaches a different answer, and the guard stays where it is.
- **Single ownership (FC-015):** no architecture test that scans for private copies. The Core tests pin the owners' answers. Whether the copies are deleted is a fact of the diff, which the auditor checks.
- **The dead attribute-list loop in `CollapseAccessorTokensToSingleLine`:** it never runs, so no test can observe it. Today's collapse tests stay as characterization.
- **The directive cell of the inline predicate (`IsAttributeListOnInlineAutoPropertyAccessor`):** no test. A directive needs a line of its own, so the property cannot be on one line, and the single-line conjunct already answers false. The `#if` and `#pragma` cells are pinned on the composite itself (Core) and on the formatter and RH5408.
- **RH5530 on the formatter's output of the skeptic's fixture (reported, no fix offered):** not pinned. That placement is FMT-BREAK-027's deliberately unspecified case, the lead's follow-up candidate 2. A test would lock an output the follow-up may change.
- **Parents axis, nesting:** not reachable. No property, indexer, or event declaration can stand inside an accessor list.
- **Code fix one-pass convergence and Fix All:** RH5408's existing `Verify(source, fixedSource)` tests and `GetFixAllScenario` cover them. The change does not alter what the fix writes.
- **Failure classes that cannot reach the change:**
  - FC-004, FC-021 joins, FC-026: the change moves no token.
  - FC-006 and FC-022 to FC-025: no rewrite or syntax form changes.
  - FC-007, FC-008, FC-030: fix outputs are unchanged and covered by the existing tests.
  - FC-010 to FC-012: the new formatter tests run a second pass and the phase stability check under LF and CRLF.
  - FC-018, FC-036: no rename.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-013, FC-014: no new rule.
  - FC-031: remarks are for the auditor.
  - FC-032: I ran the analyzer and formatter results on this head. They must be re-run after the implementation.
  - FC-035: expected values come from the specs and the skeptic's observed fixture, and were confirmed against today's copies, not against a patched copy.

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests|FullyQualifiedName~AttributeTargetUtilitiesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5408|FullyQualifiedName~RH5530"
scripts/test.sh --project formatter --filter "FullyQualifiedName~AutoAccessorListLayoutTests"
```

On this head:

- analyzer: `Passed: 112, Failed: 0`;
- formatter: `Passed: 27, Failed: 0`;
- core: build fails with only the 25 `CS0117` errors listed above.

## Follow-up candidates

_None_ beyond the lead's two. One note for the implementer: `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakDetectionTests.cs` (`IsAutoPropertyAccessorListReturnsTrueForAutoProperty`, `IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody`) calls the forwarding alias `LineBreakDetection.IsAutoPropertyAccessorList` (M6). If the alias is removed, those tests have to move to the Core owner without changing what they assert.

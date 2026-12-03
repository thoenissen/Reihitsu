Role: test implementer
Commit: fa4af7a
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples of RH7103-010, RH7110-006, SHARED-ORDACC-002, and SHARED-ORDER-004 on this branch, from SHARED-ORDER-002/004/005/008 for the guard cells, and from the skeptic's candidate table (03-skeptic.md), never from code.

New files:
- `tests/Reihitsu.Analyzer.Test/Ordering/RH7103StaticElementsMustAppearBeforeInstanceElementsExtensionBlockTests.cs` (`BatchCodeFixTestsBase`; its Fix All scenario is two blocks with different receivers, each with one diagnostic)
- `tests/Reihitsu.Analyzer.Test/Ordering/RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests.cs` (`AnalyzerTestsBase`, RH7110 has no fix)

On this head: 23 tests fail, each with `Mismatch between number of diagnostics returned` (expected n, actual 0; `FixAllFixesTheContainingTypeAndTheExtensionBlockOnTheirOwn` expected 2, actual 1, the `E`-side `Cache` only). No compile error. 14 pass: the not-reported sides and `CodeFixProvidesFixAllProvider`. `scripts/test.sh --project architecture`: 282 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Tests

RH7103 class (`…ExtensionBlockTests`, prefix `RH7103…`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StaticMethodAfterInstanceMethodInAnExtensionBlockIsReportedAndFixed` (LF, CRLF) | RH7103-010; FC-007, FC-009, FC-033 | `VerifyCodeFixWithEndOfLine` | fails (0 diagnostics) |
| `MethodWithoutModifierAndPropertyInAnExtensionBlockAreGroupedAndFixed` | RH7103-010, SHARED-ORDACC-002; FC-008 | `Verify(source, fixed)` (incremental and Fix All) | fails |
| `PublicStaticMethodAfterMethodWithoutModifierInAnExtensionBlockIsNotReported` | RH7103-010, SHARED-ORDACC-002; FC-003 | `Verify(source)` | passes |
| `StaticMethodAfterInstancePropertyInAnExtensionBlockIsNotReported` | RH7103-010; FC-003 (kind) | `Verify(source)` | passes |
| `StaticMethodMovesInFrontOfTheFirstOfTwoInstanceMethodsInAnExtensionBlock` | RH7103-010; Picking the last element (three elements) | `Verify(source, fixed)` | fails |
| `StaticMethodMovesBehindTheLeadingStaticMethodInAnExtensionBlock` | RH7103-010; Picking the last element (target in the middle) | `Verify(source, fixed)` | fails |
| `StaticMethodAfterInstanceMethodInAGenericExtensionBlockIsReportedAndFixed` | RH7103-010; FC-016/FC-027 (parent cell) | `Verify(source, fixed)` | fails |
| `DocumentationCommentsTravelWithTheMembersOfAnExtensionBlock` | RH7103-010, SHARED-ORDER-002; FC-004, Documentation-comment ownership | `Verify(source, fixed)` | fails |
| `StaticMembersOutsideTheExtensionBlockOfTheInstanceMethodAreNotReported` | RH7103-010; FC-003 | `Verify(source)` | passes |
| `ExtensionBlocksInTwoPartsOfAPartialClassAreNotCompared` | RH7103-010; FC-024 | `Verify(source)` | passes |
| `FixAllFixesTheContainingTypeAndTheExtensionBlockOnTheirOwn` | RH7103-010, SHARED-ORDACC-005; FC-008 | `Verify(source, fixed)` | fails (1 of 2 diagnostics) |
| `RegionOfTheContainingTypeAroundTheExtensionBlockDoesNotSplitItsMembers` (LF, CRLF) | SHARED-ORDER-004, RH7103-010; FC-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `StaticMethodInAnotherRegionOfTheExtensionBlockIsNotReported` | SHARED-ORDER-004, RH7103-004, RH7103-010; FC-003 | `Verify(source)` | passes |
| `StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed` | SHARED-ORDER-004, RH7103-004, RH7103-010; FC-003 | `Verify(source, fixed)` | fails |
| `StaticMethodInANestedRegionOfTheExtensionBlockIsReportedWithoutFix` | SHARED-ORDER-004, RH7103-010; FC-020 | `VerifyNoCodeFixIsOffered` | fails |
| `ConditionalMemberInTheCrossedSpanOfAnExtensionBlockWithholdsTheFix` | SHARED-ORDER-008, RH7103-010; FC-020 | `VerifyNoCodeFixIsOffered` | fails |
| `PragmaDirectiveInFrontOfTheStaticMethodOfAnExtensionBlockWithholdsTheFix` | SHARED-ORDER-005, RH7103-010; FC-005, FC-020 | `VerifyNoCodeFixIsOffered` | fails |
| `FixAllCorrectsEveryDiagnostic` (inherited, scenario: two blocks) | SHARED-FIX-001, SHARED-FIX-002 (base tags); FC-008 | `GetFixAllScenario` | fails |

RH7110 class (`…ExtensionBlockTests`, prefix `RH7110…`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MethodsAfterAMethodWithoutModifierInAnExtensionBlockAreReported` | RH7110-006 | `Verify(source)` | fails |
| `MethodWithoutModifierInAnExtensionBlockIsPrivate` | SHARED-ORDACC-002, RH7110-006 | `Verify(source)` | fails |
| `MethodsInAccessibilityOrderInAnExtensionBlockAreNotReported` | RH7110-006; stable valid code | `Verify(source)` | passes |
| `PublicIndexerAfterPrivateIndexerInAnExtensionBlockIsReported` | RH7110-006; kind arm | `Verify(source)` | fails |
| `PublicPropertyAfterPrivatePropertyInAnExtensionBlockIsReported` | RH7110-006; kind arm | `Verify(source)` | fails |
| `PublicPropertyAfterPrivateMethodInAnExtensionBlockIsNotReported` | RH7110-006; FC-003 (kind) | `Verify(source)` | passes |
| `PublicStaticMethodAfterPrivateInstanceMethodInAnExtensionBlockIsReported` | RH7110-006 | `Verify(source)` | fails |
| `MembersOfTwoExtensionBlocksAndOfTheContainingTypeAreNotCompared` | RH7110-006; FC-003 | `Verify(source)` | passes |
| `PublicMethodOfAnExtensionBlockAfterAPrivateMethodOfTheContainingTypeIsNotReported` | RH7110-006; FC-003 | `Verify(source)` | passes |
| `PublicMethodOfTheContainingTypeAfterAnExtensionBlockWithAPrivateMethodIsNotReported` | RH7110-006; FC-003 | `Verify(source)` | passes |
| `ExtensionBlocksInTwoPartsOfAPartialClassAreNotCompared` | RH7110-006; FC-024 | `Verify(source)` | passes |
| `MembersInTwoTopLevelRegionsOfAnExtensionBlockAreNotCompared` | SHARED-ORDER-004, RH7110-003, RH7110-006 | `Verify(source)` | passes |
| `MembersOfAnExtensionBlockWithoutRegionsAreCompared` | SHARED-ORDER-004, RH7110-006; FC-003 | `Verify(source)` | fails |
| `RegionOfTheContainingTypeAroundTheExtensionBlockDoesNotSplitItsMembers` | SHARED-ORDER-004, RH7110-006 | `Verify(source)` | fails |
| `MemberInANestedRegionOfAnExtensionBlockIsComparedWithItsTopLevelRegion` | SHARED-ORDER-004, RH7110-006 | `Verify(source)` | fails |
| `RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType` | SHARED-ORDER-004 (decision 3) | `Verify(source)` | passes |

Skeptic candidates → tests: rows 1, 2, 3, 4, 5 (Fix All scenario), 6, 7 (RH7110 and RH7103 forms), 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 (both rules) are covered above. Row 18: the existing single-member block tests stay as they are (below).

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **Existing tests whose output changes:** none. I searched the test projects for `extension(` and for `RH7103`/`RH7110`. The only RH7103/RH7110 tests with blocks are `NestedTypesAfterAnExtensionBlockAreNotReported` (both rules), `StaticNestedTypeWithoutModifierAfterAnExtensionBlockIsNotReported`, `FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAnExtensionBlock`, `ExtensionBlockAfterAPrivateNestedTypeIsNotReported`, and `NestedTypesAreComparedAcrossAnExtensionBlock`. Each block holds one member, so nothing new is reported, and I left them unchanged. Every other `extension(` test runs another analyzer. `RulesetTests` and `AnalyzerPackageMetadataTests` only name the IDs. No file under `src/` declares an extension block.
- **The full trivia and directive matrix inside a block:** one cell per guard family (comment travel, region, conditional directive, pragma). The move guards (`OrderingMoveSafety`, `OrderingDeclarationUtilities.ChangesMemberOrder`) take the containing declaration's `Members` and are shared with classes. Class tests pin every other cell (03-skeptic.md lists them). That is no proof of one call site, so the auditor may ask for more cells. I judged the family cells enough because the change adds no guard.
- **`/** */` documentation comment and the not-parsed documentation mode:** class tests pin them (`NoCodeFixWhenADocumentationCommentBehindCodeDocumentsTheMovedDeclaration` with both modes, `FixLeavesACommentBehindCodeWhereItStandsWhenDocumentationCommentsAreNotParsed`). A block member has no attribute or modifier position the class form lacks.
- **Comment or directive between modifiers of the moved block member (SHARED-DIAG-008):** class-pinned by `ConditionalDirectiveInTheModifierListOfAStaticMemberKeepsTheReportAndWithholdsTheFix`. The judged span is the member's modifier list, whatever its parent.
- **SHARED-ORDER-007 (initializer order), fields, events, constructors, conversion operators, nested types, `partial` members, `protected`/`file` accessibilities in a block:** they cannot occur in compiling code (CS9282, CS0751, CS9302, CS0106; 03-skeptic.md table).
- **Instance indexer before a static indexer (RH7103):** a static indexer in a block is CS0106.
- **Operators (RH7103):** RH7103-002 counts every operator as static, so no operator pair in a block can be reported. Instance C# 14 operators are follow-up 1 in `00-lead.md`.
- **Nesting (Parents matrix, one level deeper):** a block in a nested, generic, or non-static class is CS9283. Generic blocks and partial containing classes are covered.
- **Line endings:** CRLF runs on the issue example and the region-around-block example, through `VerifyCodeFixWithEndOfLine`, which also asserts the exact `ApplyCodeFixAsync` output. The other fix tests run on LF only. The move code is shared with classes, and class CRLF tests exist (`StaticMembersAreReportedAndFixedUnderCarriageReturnLineFeed`).
- **Formatter idempotency, combined pipeline:** not involved. Member order is not a formatter decision, so FC-010 to FC-014 do not apply, and the RH7103 fix is a text move.
- **Naming fix (FC-018, FC-036), literals (FC-022), identifiers (FC-023), expression-bodied kinds (FC-025) beyond methods and properties:** no rename and no literal rewrite. The moved text is copied.
- **Unsupported shapes (FC-038 to FC-043):** the run declares none.
- **RH7103 form of `RegionInsideAnExtensionBlockDoesNotSplitTheMembersOfTheContainingType`:** only the RH7110 form is tested. Both analyzers call `RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration)` (`rg "GetTopLevelRegions" src/Reihitsu.Analyzer/Rules/Organization`). The rules differ in that RH7110 can report a nested type of `E` without needing `E` to hold instance members.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7103StaticElementsMustAppearBeforeInstanceElementsExtensionBlockTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7110MembersMustBeOrderedByAccessibilityExtensionBlockTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None new._ The two in `00-lead.md` stand.

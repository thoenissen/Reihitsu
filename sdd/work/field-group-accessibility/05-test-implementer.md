Role: test implementer
Commit: 9cf4287 (production code, specs, and change doc as on that commit)
Verdict: tests written

Paths are below `tests/`. "Fails" means: red on the unchanged code, and expected and actual output differ only in the missing blank line between two fields of different accessibility.

## Tests

`Reihitsu.Formatter.Test/Regression/BlankLines/FieldGroupAccessibilityBlankLineTests.cs` (new). Helper of every test: `AssertRuleResult`, which covers LF, CRLF, a second pass, and each phase run alone.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EachOfTheSixAccessibilitiesIsAGroupOfItsOwn` (spec example) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `FieldWithoutAccessibilityModifierIsPrivateInAClassAndPublicInAnInterface` (spec example) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `GapWithDirectiveBetweenTwoAccessibilitiesIsAGapBetweenTwoGroups` (spec example) | FMT-BLANK-022, FMT-BLANK-021, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `AlternatingAccessibilitiesAreSeparatedAtEachChange` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `ModifierOrderDoesNotDecideTheGroup` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `FieldWithoutAccessibilityModifierIsPrivateInStructsRecordsAndUnions` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `ConstantsAndEventsWithoutAccessibilityModifierArePublicInAnInterface` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `TypeThatDirectlyContainsTheFieldDecidesItsDefaultAccessibility` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `FixedSizeBuffersAreGroupedByAccessibility` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `AuthorsBlankLinesBetweenTwoAccessibilitiesBecomeOne` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `CommentsBetweenTwoAccessibilitiesKeepTheirPlace` (FC-019) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `DisabledGroupBetweenTwoAccessibilitiesIsSeparatedOnBothSides` (FC-020) | FMT-BLANK-022, FMT-BLANK-021, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `FieldsOnOneLineAreBrokenAndSeparatedByAccessibility` | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |

`Reihitsu.Formatter.Test/Regression/BlankLines/FieldGroupBlankLineTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FiveFieldKindsAreSeparatedAndEachIsSplitByAccessibility` (spec example; was `FiveFieldGroupsAreEachWrittenTogetherAndSeparated`) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup` (changed to the new spec example) | FMT-BLANK-022 | `AssertRuleResult` | passes |
| `BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherAccessibility` (new, spec example) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `VolatileReadonlyRequiredNewAndFixedSizeBufferStartNoGroup` (was `AccessibilityVolatileRequiredNewAndFixedSizeBufferStartNoGroup`; every field is `public` now) | FMT-BLANK-022 | `AssertRuleResult` | passes |
| `FieldsAndFieldLikeEventsOfOneAccessibilityAreSeparatedByKind` (new; FC-003: elsewhere kind and accessibility change together) | FMT-BLANK-022, FMT-BLANK-021 | `AssertRuleResult` | passes |

Other existing tests whose expected output changes (tags unchanged)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclaredNameSpacingTests.EventFieldNamesGetOneSpaceBehindTheirType` | FMT-SPACE-021 | `AssertRuleResult` | fails |
| `FieldDeclarationSplitTests.SpecExampleOrdinaryCommentInFrontAndCommentInsideTheFirstValueDoNotKeepTheDeclarationUnsplit` | FMT-STRUCT-030 | `AssertRuleResult` | fails |
| `ComplexityTotalTests.SpecExampleMembersShowTheirTotal`, through `ComplexitySamples.Members`, which has the new blank line of the PLAY-019 example | PLAY-019 | - | passes |

`Reihitsu.Analyzer.Test/Formatting`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404….FixSeparatesFieldsOfTwoAccessibilitiesBehindAFieldThatDoesNotKeepItsCode` (spec example) | RH5404-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | fails |
| `RH5404….FixSeparatesFieldsOfTwoAccessibilitiesInALaidOutNestedType` | RH5404-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | fails |
| `RH5404….FixInsertsNoBlankLineBetweenFieldsOfTwoAccessibilitiesThatKeepTheirCode` | RH5404-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | passes |
| `RH7101….FixInsertsNoBlankLineInFrontOfAFieldOfAnotherAccessibility` | RH7101-004 | `VerifyCodeFixWithEndOfLine`, LF and CRLF, one line and next line | passes |

The RH5404 tests are in `RH5404ElementMustNotBeOnSingleLineAnalyzerTests`, the RH7101 test in `RH7101DoNotCombineFieldsAnalyzerTests`.

Runs on the unchanged code: formatter filter 17 failed, 172 passed; analyzer filter 4 failed (two tests, two line endings), 286 passed; Playground filter 30 passed; architecture 368 passed. The inputs of the two field-group classes compile, except the two fixtures with a fixed-size buffer, which need `/unsafe`.

## Scenarios (bug fix)

_N/A_, a behavior change.

## Not covered, and why

- **Removal of blank lines, comments, regions, and directives inside one group** — pinned by the unchanged tests of `FieldGroupBlankLineTests`.
- **Region and every single directive kind between two accessibilities** — `MemberGapDirectiveBlankLineTests` pins the placement of directives between two members, and `RegionBetweenFieldsOfOneGroupKeepsTheRegionRules` the region frame, which does not depend on the group. The new tests cover an active group, a disabled group, and a switching directive.
- **Detached node against document (FC-028)** — both fields of a gap and the type that contains them are always inside the formatted node, so the accessibility reads nothing outside it. The RH5404 tests cover the node-level path.
- **Fix All of RH5404 (FC-008)** — the nested test marks two diagnostics, and its harness runs Fix All as well; `GetFixAllScenario` pins the general case.
- **Analyzer against formatter (FC-013)** — no rule reports a blank line between two fields or a missing one.
- **`UnsupportedVariableDeclarationTests`, line 210** — left as it is: the input is refused, and the class passes.
- **Analyzer tests whose expected text holds two such fields without a blank line** (RH2005, RH4106, RH4108, RH7102, RH7103, RH7106, RH7109, RH7110, and others, found with a search over all test projects) — left: their fixes do not format the gap.
- **FC-046, FC-006, FC-018, FC-038 to FC-043** — no recursion or pairwise walk, no token rewrite, no rename, no unsupported shape.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~FieldGroup|FullyQualifiedName~DeclaredNameSpacingTests|FullyQualifiedName~FieldDeclarationSplitTests|FullyQualifiedName~UnsupportedVariableDeclarationTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH7101DoNotCombineFieldsAnalyzerTests"
scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityTotalTests|FullyQualifiedName~ComplexityKeyboardTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._

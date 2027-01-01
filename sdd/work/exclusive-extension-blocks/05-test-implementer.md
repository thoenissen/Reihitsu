Role: test implementer
Commit: ce9eeb8c9a5f4953f450dee6993fba7fb556abbc
Verdict: tests written

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/`. The tests reference `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer`, the code owner the spec names. Until that class exists, `Reihitsu.Analyzer.Test` and `Reihitsu.ArchitectureTests`, which references it, do not build (CS0246).

To see each test fail for its own reason, I ran them in a separate, deleted worktree with an analyzer that reports nothing: 29 of 40 cases failed, each with a wrong number of RH2112 diagnostics and no compiler error, and the 11 cases that expect no diagnostic passed. The expected values come from the spec and the skeptic's candidates alone. A throwaway analyzer then passed all 40, so the tests can be satisfied together; its code is not kept.

### `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzerTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MembersNextToAnExtensionBlockAreReportedOnTheirNames` | RH2112-001, RH2112-006 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `MemberNextToAnEmptyExtensionBlockInAnInternalClassIsReported` | RH2112-001 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ClassWithoutAnExtensionBlockIsNotReported` | RH2112-001 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `AccessibilityDecidesForEveryKindOfMember` (7 rows) | RH2112-001, RH2112-003 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `StaticMembersOfAnExtensionBlockAreNotReported` | RH2112-001 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `InstanceMembersOfAnExtensionBlockAreNotReported` | RH2112-001 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `MemberNextToAGenericOrByReferenceExtensionBlockIsReported` | RH2112-001 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `PositionAndNumberOfTheExtensionBlocksDoNotMatter` | RH2112-001, SHARED-DIAG-009 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `MembersOfAFileLocalClassAreReported` | RH2112-001 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ExternalMethodIsReported` | RH2112-001 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ExtensionBlockThatTheBuildExcludesDoesNotCount` | RH2112-001, SHARED-DIAG-008 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `ExtensionBlockThatTheBuildIncludesCounts` | RH2112-001, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | build fails (no analyzer); red with an empty analyzer |
| `MembersOtherCodeCannotUseAndAStaticConstructorAreNotReported` | RH2112-003 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `ImplicitStaticConstructorIsNotReported` | RH2112-003 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `ClassicExtensionMethodsAreNotReported` | RH2112-004 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ClassicExtensionMethodsWithEveryKindOfReceiverAreNotReported` | RH2112-004 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `OfTheNestedTypesOnlyAStaticClassOtherCodeCanUseIsReported` | RH2112-005 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `NoOtherKindOfNestedTypeIsReported` | RH2112-005 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `NestedStaticClassIsReportedWithoutItsOwnMembersAndNestedClasses` | RH2112-005 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `GenericNestedStaticClassIsReported` | RH2112-005, RH2112-006 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `DeclarationWithThreeNamesIsReportedOnceOnTheFirst` | RH2112-006 | `Verify` | build fails (no analyzer); red with an empty analyzer |

### `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsPartsTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MemberInAnotherPartThanTheExtensionBlockIsReported` | RH2112-002, SHARED-DIAG-004 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `MemberInAnotherFileThanTheExtensionBlockIsReported` (2 rows) | RH2112-002, SHARED-DIAG-004, SHARED-DIAG-009 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ExtensionBlockInAPartWithoutStaticCounts` | RH2112-002, SHARED-DIAG-004 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `ExtensionBlockInAGeneratedPartCounts` | RH2112-002 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `MemberInAGeneratedPartIsNotReported` | RH2112-002, SHARED-DIAG-001 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `PartialMembersAndPartsOfANestedClassAreReportedAsSpecified` | RH2112-006, SHARED-DIAG-012, SHARED-NESTED-002 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `PartialPropertyAndEventAreReportedOnTheDefiningPart` | RH2112-006, SHARED-DIAG-012 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `PartialMethodWithAGeneratedImplementingPartIsReportedOnTheDefiningPart` | RH2112-006, SHARED-DIAG-012 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `PartialMethodWithAGeneratedDefiningPartIsReportedOnTheImplementingPart` | RH2112-006, SHARED-DIAG-012 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `PartialClassicExtensionMethodAndPrivatePartialMethodAreNotReported` | RH2112-003, RH2112-004 | `Verify` | build fails (no analyzer); green with an empty analyzer |
| `StaticAndAccessibilityOfANestedPartialClassComeFromAllItsParts` | RH2112-005, SHARED-DIAG-004, SHARED-NESTED-002 | `Verify` | build fails (no analyzer); red with an empty analyzer |
| `NestedPartialClassesThatDoNotQualifyAreNotReported` | RH2112-003, RH2112-005 | `Verify` | build fails (no analyzer); green with an empty analyzer |

### `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalysisCostTests` (category `Cost`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MembersNextToAnExtensionBlockAreAnalyzedInLinearTime` (2 rows) | FC-046 | `AssertAnalysisGrowsLinearlyAsync` | build fails (no analyzer) |

The cost test uses 4000 and 32000 members under LF and CRLF, with a bound of 20. An analyzer that looked for the block anew for each member failed both rows (ratios 36 to 42); one that did not passed both.

### Existing test changed

`CostTestCategoryTests` in `Reihitsu.ArchitectureTests` lists every cost test class by name; the new class is added to its list. No other existing test asserts an output the spec diff changes: it only adds a rule.

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- **Cost that grows with the number of parts.** Not testable with the repository's bound: with one part per member (1000 and 8000 parts), an analyzer that reads no symbol already gave a ratio of 47, so the compiler itself is quadratic in the number of parts. The cost test therefore keeps the number of parts at 1 or 10.
- **RH2005 and RH2101 next to this rule.** Their behavior does not change. `RH2005FieldsMustBePrivateAnalyzerTests` covers public static fields, `VerifyStaticNestedClassesDoNotTriggerDiagnostics` the nested `static` class (RH2101-002).
- **A nested type whose own rule is turned off.** The harness runs RH2112 alone, so `NoOtherKindOfNestedTypeIsReported` runs without the other rules.
- **Title, message, README row, rule-page examples, resources.** Pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `RuleDocumentationExampleTests`.
- **Which file names and headers count as generated.** Pinned by `GeneratedCodeTests` and the RH2002 tests; the tests here use `E.g.cs`. Both parts of a class generated: the RH2004 tests pin that nothing is reported in generated code.
- **Skeptic's rows 11 and 2, indexer in a block:** accessors are in the first example (`Closed`, `Total`) and in `AccessibilityDecidesForEveryKindOfMember`; an indexer in a block is not in a test, because the three other member kinds of a block are.
- **One and two names in a declaration:** in the examples of RH2112-001 and RH2112-006.
- **Trivia, code-fix, formatter, and unsupported-shape classes** (FC-004 to FC-014, FC-018 to FC-022, FC-028 to FC-030, FC-036, FC-038 to FC-043): no fix, no rewrite, no layout. FC-023: the rule compares no name. Line endings: no layout is judged; the cost test runs under both.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2112"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH2112"
scripts/test.sh --project architecture
```

`scripts/test.sh --project architecture` passed in the worktree with an analyzer class and its two resource entries present (375 of 375).

## Follow-up candidates

_None._

Role: test implementer
Commit: 1304090a747e21b5c6efa688bad681a78bc0bb08
Verdict: tests written

On this commit `Reihitsu.Analyzer.Test`, `Reihitsu.SelfHosting.Test`, and `Reihitsu.ArchitectureTests`, which references the first, do not compile: `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer` does not exist yet. The tests use its parameterless constructor and a constant `DiagnosticId`, as those of every other rule do.

## Tests

"Red" is the result against an analyzer class that exists, has its two resource texts, and reports nothing (*How the tests were run*). "Green" there means the test expects no diagnostic; each of those was seen red against a wrong analyzer.

`Design/RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzerTests.cs`, helper `Verify` on `AnalyzerTestsBase<TAnalyzer>`; every expected message is the full text:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DefaultLimitIsTen` | RH2010-001 | `Verify` | red |
| `ConfiguredLimitEqualToTheRowsIsAccepted` | RH2010-001 | `Verify` | green |
| `ConfiguredLimitBelowTheRowsReportsBothMethods` | RH2010-001 | `Verify` | red |
| `SettingWithoutValidValueKeepsTheDefault` (3 rows) | RH2010-001 | `Verify` | red |
| `KindOfProjectDoesNotChangeTheLimit` (3 rows) | RH2010-001 | `Verify` | red |
| `RowsAreRecognizedByTheResolvedClass` | RH2010-002, RH2010-006 | `Verify` | red |
| `NUnitRowsAreCounted` | RH2010-002, RH2010-006 | `Verify` | red |
| `XunitRowsAreCounted` | RH2010-002, RH2010-006 | `Verify` | red |
| `RowsOfAnOverriddenMethodAreNotCounted` | RH2010-002 | `Verify` | green |
| `SpellingOfTheAttributeDoesNotMatter` | RH2010-002 | `Verify` | red |
| `IndirectlyDerivedRowsAreCounted` | RH2010-002, RH2010-006 | `Verify` | red |
| `RowsOfAnotherFrameworkAreNotCounted` | RH2010-002 | `Verify` | green |
| `UnresolvedAttributesAreNotCounted` | RH2010-002 | `Verify` | green |
| `CasesOfADynamicDataSourceAreNotCounted` | RH2010-003 | `Verify` | red |
| `DataSourceBesideOneRowIsNotCounted` | RH2010-003 | `Verify` | green |
| `OnlyTheMethodDeclarationIsJudged` | RH2010-004; FC-016, FC-027 | `Verify` | red |
| `OtherAccessorsAndConversionOperatorsAreNotJudged` | RH2010-004; FC-016 | `Verify` | green |
| `DeclarationsOnlyADerivedRowFitsAreNotJudged` | RH2010-004; FC-016 | `Verify` | red |
| `LocalFunctionInTopLevelStatementsIsNotJudged` | RH2010-004 | `Verify` | green |
| `MethodOfEveryKindOfTypeIsJudged` | RH2010-004; FC-027 | `Verify` | red |
| `MethodOfEveryFormIsJudged` | RH2010-004, RH2010-005; FC-023, FC-024 | `Verify` | red |
| `MethodInAnExtensionBlockIsReportedOnce` | RH2010-004, RH2010-005; FC-024 | `Verify` | red |
| `RowsOfBothPartsOfAPartialMethodAreAddedUp` | RH2010-005; FC-024 | `Verify` | red |
| `PartialMethodAtTheLimitIsNotReported` | RH2010-005; FC-003 | `Verify` | green |
| `OrderOfThePartsDoesNotChangeTheReportedPart` | RH2010-005; FC-024 | `Verify` | red |
| `PartIsChosenByItsDataRowsOnly` | RH2010-005; FC-002 | `Verify` | red |
| `PartialMethodWithoutImplementingPartIsJudged` | RH2010-005; FC-024 | `Verify` | red |
| `PartsInTwoFilesAreAddedUp` | RH2010-005; FC-024 | `Verify` | red |
| `PartInGeneratedCodeIsCountedAndNotReported` | RH2010-005; FC-024 | `Verify` | red |
| `GeneratedPartThatExceedsTheLimitAloneIsNotReported` | RH2010-005; FC-024 | `Verify` | red |
| `RowsInExcludedCodeAreNotCounted` | RH2010-005; FC-020 | `Verify` | red |
| `FirstRowDecidesBetweenTwoFrameworks` | RH2010-006 | `Verify` | red |
| `FirstOfThreeRowsDecides` | RH2010-006; FC-026, *Picking the last element* | `Verify` | red |
| `AttributesInFrontOfTheFirstRowDoNotDecide` | RH2010-006; FC-002 | `Verify` | red |

Other new or changed tests:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| new `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalysisCostTests`: `RowsOfOneMethodAreAnalyzedInLinearTime`, `RowsOfOnePartAreAnalyzedInLinearTime` (either part) | FC-046, *Cost on the analyzer path*; no requirement | `AnalysisCostVerifier`, 1,000 and 8,000 rows | red (3 of 3): one diagnostic expected, none reported |
| `RH0001ConfigurationFileMustBeValidAnalyzerTests`: `DesignSectionWithEverySettingIsValid` (changed to the spec's example) | RH0001-004, RH0001-007 | `VerifyConfiguration` | red |
| same: `InvalidDesignSettingsAreReported` (changed to the spec's example) | RH0001-002, RH0001-007 | same | red |
| same: new `DataRowLimitAtTheBoundsOfTheRangeIsValid` (2 rows) | RH0001-007 | same | red |
| same: `InvalidValueIsReportedForEverySetting` (row added) | RH0001-007 | same | red |
| same: `DesignSettingWrittenTwiceIsReportedOnSecondName` (row added) | RH0001-008 | same | red |
| `AnalyzerSelfHostingTests`: RH2010 exempted from the rows of `AnalyzerReportsNoViolationsOnOwnSourceCode`; new `ExemptedAnalyzersStillReportViolationsOnOwnSourceCode` fails once the exemption is not needed | escalation 6 | – | red by reading, not run against the empty analyzer |
| `RuleSeverityTests`: new `EditorConfigSwitchesOffRH2010` | escalation 6 | – | red; `EditorConfigListsEveryShippedRule` is red too once the analyzer exists, until `.editorconfig` has the entry |
| `CostTestCategoryTests`: the new cost class added to its list | – | – | – |
| `RuleDocumentationExampleOptOuts`: entry for RH2010, whose page example needs a `reihitsu.json`, as those of RH2008 and RH2111 | – | – | – |

The sources compile against the real MSTest 4.5.3 assembly. NUnit, xUnit, and TUnit are not referenced by the repository, so a second source file declares their attributes with the frameworks' namespaces and base classes, written from memory and from the facts in 01 and 02, not from the assemblies.

### How the tests were run

In throwaway worktrees, now deleted, in Debug. The expected values were written from the specs before any analyzer existed.

- Analyzer that reports nothing: 36 of 360 tests of the RH2010 and RH0001 classes red, each by a missing diagnostic or by RH0001's "Unknown configuration setting"; no compile error in a source.
- A trial analyzer, to check that the sources and the expectations fit together: all of them and `Test.SelfHosting` green (376), the 3 cost tests green, `RuleSeverityTests` and `AnalyzerSelfHostingTests` green with an `.editorconfig` entry of `none`, except for 11 rows that named only the trial's own style; none named a test file.
- Three wrong analyzers: one that reports at the limit, one that counts by attribute name on every declaration, and one with quadratic cost. Together they turned every test of the main class red, the green ones above included. The quadratic one gave a ratio of about 65 against the bound of 20.

Architecture tests with an analyzer that reports nothing: 368 passed, 0 failed, the three failures 03 lists included.

## Not covered, and why

- **Rows of different frameworks on the two parts of a partial method**: the open output question in `00-lead.md`. No test holds such an input; every partial method here has rows of MSTest only.
- Title, rule page heading, package README row: `AnalyzerPackageMetadataTests`. Resources: `AnalyzerResourcesTests`.
- No file, empty file, unparsable file, repeated setting as sources of the default: owned by `ConfiguredLimitUtilities` and pinned under SHARED-LIMIT-001 by the tests of RH2008. The three RH2010-001 names are covered.
- Every invalid form of the value (`null`, `1e1`, …): pinned for `maximumMethodLines` and `maximumMethodComplexity`; for the new setting `0`, `2.5`, and `"9"` are covered.
- An overriding MSTest or NUnit method with a row of its own beside a row of the overridden method (change doc, item 7): xUnit's inherited attribute is the harder case and is covered.
- Trivia, rewrite, code-fix, formatter, and unsupported-shape classes, and CRLF outside the cost tests: the rule edits nothing and judges no layout. FC-044, FC-045: no such decision.
- One-element cell of *Picking the last element*: a single row never exceeds a limit, which is at least 1.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2010|FullyQualifiedName~RH0001ConfigurationFileMustBeValid|FullyQualifiedName~Test.SelfHosting"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH2010"
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~RuleSeverityTests|FullyQualifiedName~AnalyzerSelfHostingTests"
scripts/test.sh --project architecture
```

The self-hosting scan needs the whole solution built first (`scripts/build.sh`).

## Follow-up candidates

The follow-up in `00-lead.md` also has to remove `EditorConfigSwitchesOffRH2010` and the entry in `_exemptedAnalyzerNames` of `AnalyzerSelfHostingTests`. Otherwise _None._

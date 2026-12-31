Role: test implementer
Commit: f88a70a1 (tests; code as on `main` at 368f1a38)
Verdict: tests written

The tests are written from the examples and requirements of `sdd/specs/shared/header-blank-lines.md`, RH5050 to RH5053, and the changed formatter specs, and from the candidates of `03-skeptic.md`. The prompt carried no intended fix or hoped-for verdict.

## What the tests expect to exist

Namespaces `Reihitsu.Analyzer.Rules.Layout` and `Reihitsu.Analyzer.CodeFixes.Rules.Layout`; each analyzer has the constant `DiagnosticId` and derives from `DiagnosticAnalyzerBase` (the test base reads `MessageFormat` from it); each provider returns a Fix All provider:

- `RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer`, `…CodeFixProvider`
- `RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer`, `…CodeFixProvider`
- `RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer`, `…CodeFixProvider`
- `RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer`, `…CodeFixProvider`

Resources by convention, which the existing tests over all rules check: `RH505xTitle` and `RH505xMessageFormat` in `AnalyzerResources.resx`, `RH505xTitle` in `CodeFixResources.resx` and `CodeFixResources.cs`. No test names them directly, and none may quote their texts (`ResourceTextLiteralTests`). The shared type of answer 19 has no test of its own name.

**State of the tree.** `Reihitsu.Analyzer.Test` does not compile until these eight types exist: the only errors are CS0246 for their names. `Reihitsu.ArchitectureTests` references that project, so it does not build either. Everything else builds, `Reihitsu.Formatter.Test` included.

## Tests

`Expected now`: *fails* means red on this head until the change exists; *part* means that some data rows pin output that does not change.

### Shared behavior of the rules (`HeaderElementBlankLineTestsBase`, run by all four rule classes)

Each data row runs under LF and CRLF, with documentation comments parsed and not parsed (`Parse`, `None`), as a single fix, as Fix All in one iteration, and on the raw text. A row that expects no diagnostic can only be told from a missing rule once the rules exist (see *How the failures were checked*).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ElementWithoutABlankLineBehindItIsReported` | SHARED-HEADER-001, SHARED-HEADER-003, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CommentBelowTheElementDoesNotSilenceTheRule` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CommentsBehindAndBelowTheElementAreSeparated` | SHARED-HEADER-001, SHARED-HEADER-004, SHARED-COMMENT-013 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `ElementWithABlankLineBehindItIsNotReported` | SHARED-HEADER-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `MissingBlankLinesNextToASwitchingDirectiveAreInserted` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `MissingBlankLineBelowARestoringDirectiveIsInserted` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `DirectiveWithItsBlankLinesIsNotReported` | SHARED-HEADER-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `MissingBlankLineAboveARegionDirectiveIsInserted` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `BlankLineThatOnlyARegionDirectiveNeedsIsNotInserted` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `MissingBlankLineThatOnlyARegionDirectiveNeedsIsNotReported` | SHARED-HEADER-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CodeInsideAnActiveGroupGetsTheBlankLineInFrontOfTheGroup` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `ElementInsideAnActiveBranchGetsTheBlankLineBehindTheEndIf` | SHARED-HEADER-001, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CodeOnTheElementsLineIsNotReported` | SHARED-HEADER-002 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CodeBehindACommentThatSpansLinesIsReportedWithoutAFix` | SHARED-HEADER-002, SHARED-HEADER-007 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CommentThatSpansLinesOnItsOwnLineKeepsTheFix` | SHARED-HEADER-007, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `ElementAtTheEndOfItsScopeIsNotReported` | SHARED-HEADER-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `SyntaxErrorBehindTheElementSilencesTheRule` | SHARED-HEADER-006 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `SyntaxErrorElsewhereChangesNothing` | SHARED-HEADER-006, SHARED-HEADER-004 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `DocumentationBehindTheElementWithoutABlankLineIsReportedWithoutAFix` | SHARED-HEADER-001, SHARED-HEADER-005, SHARED-BLANK-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `DocumentationBehindTheElementWithABlankLineIsNotReported` | SHARED-HEADER-001 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `CommentThatDocumentsNothingStaysOnTheElementsLineWithItsLaterLines` | SHARED-HEADER-001, SHARED-HEADER-004, SHARED-COMMENT-013 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `BlankLineBelowEveryLineOfTheCommentBehindTheElementCounts` | SHARED-HEADER-001, SHARED-COMMENT-013 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |
| `InsertedLineBreakIsTheLineEndingOfTheDocument` | SHARED-HEADER-004, SHARED-FIX-008 | `Verify`, `ApplyCodeFixAsync`, `VerifyNoCodeFixIsOffered` | does not compile |

### Conditional groups behind a block (`HeaderBlockBlankLineTestsBase`, run by RH5050, RH5051, RH5052)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ConditionalGroupStaysWithTheElement` | SHARED-HEADER-001, SHARED-HEADER-004 | as above | does not compile |
| `DirectivesAndCommentsNextToTheGroupArePlacedByTheirSide` | SHARED-HEADER-001, SHARED-HEADER-004 | as above | does not compile |
| `RegionDirectiveBelowTheGroupGetsTheBlankLineAboveIt` | SHARED-HEADER-001, SHARED-HEADER-004 | as above | does not compile |
| `ConditionalGroupWithABlankLineBehindItIsNotReported` | SHARED-HEADER-001 | as above | does not compile |

### `RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzerTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryElementBehindTheDirectiveIsSeparatedFromIt` | RH5050-001, RH5050-002 | as above | does not compile |
| `OnlyTheLastDirectiveOfABlockIsReported` | RH5050-001, RH5050-002 | as above | does not compile |
| `DirectiveOfANamespaceIsSeparatedWithoutIndentation` | RH5050-001, RH5050-002, SHARED-HEADER-004 | as above | does not compile |
| `DirectiveOfAFileScopedNamespaceIsSeparated` | RH5050-001, RH5050-002 | as above | does not compile |
| `SpecExampleFixKeepsTheDirectivesTogether` | RH5050-002 | as above | does not compile |
| `SpecExampleGroupWithAUsingDirectiveStaysWithTheDirectives` | RH5050-002 | as above | does not compile |
| `SeparatedDirectivesAreNotReported` | RH5050-001, SHARED-HEADER-001 | as above | does not compile |
| `IncompleteDirectiveIsNotReported` | SHARED-HEADER-006 | as above | does not compile |
| `OnlyTheOwnElementOfAHeaderIsReported` | SHARED-HEADER-003 | as above | does not compile |

### `RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzerTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryElementBehindTheDirectiveIsSeparatedFromIt` | RH5051-001, RH5051-002 | as above | does not compile |
| `EveryKindOfDirectiveIsReported` | RH5051-001, SHARED-HEADER-003 | as above | does not compile |
| `OnlyTheLastDirectiveOfABlockIsReported` | RH5051-001, RH5051-002 | as above | does not compile |
| `SpecExampleDirectivesOfAFileAndANamespaceAreReported` | RH5051-001 | as above | does not compile |
| `DirectiveOfANamespaceIsSeparatedWithoutIndentation` | RH5051-001, RH5051-002, SHARED-HEADER-004 | as above | does not compile |
| `DirectiveOfAFileScopedNamespaceIsSeparated` | RH5051-001, RH5051-002 | as above | does not compile |
| `SpecExampleFixInsertsBothMissingBlankLines` | SHARED-HEADER-004 | as above | does not compile |
| `EmptyLineIsInsertedInALongGap` | SHARED-HEADER-001, SHARED-HEADER-004 | as above | does not compile |
| `SeparatedDirectivesAreNotReported` | RH5051-001, SHARED-HEADER-001 | as above | does not compile |
| `DirectiveAtASyntaxErrorIsNotReported` | SHARED-HEADER-006 | as above | does not compile |
| `OnlyTheOwnElementOfAHeaderIsReported` | SHARED-HEADER-003 | as above | does not compile |

### `RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzerTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryMemberBehindTheListIsSeparatedFromIt` | RH5052-001, RH5052-002 | as above | does not compile |
| `OnlyTheLastListIsReported` | RH5052-001, RH5052-002 | as above | does not compile |
| `SpecExampleListOverSeveralLinesIsMarkedAsAWhole` | SHARED-HEADER-003 | as above | does not compile |
| `SpecExampleRestoringDirectiveStaysWithTheList` | RH5052-002 | as above | does not compile |
| `SpecExampleGroupWithAListStaysWithTheList` | RH5052-002 | as above | does not compile |
| `ListOfADeclarationIsNotReported` | RH5052-001 | as above | does not compile |
| `IncompleteListIsNotReported` | SHARED-HEADER-006 | as above | does not compile |
| `OnlyTheOwnElementOfAHeaderIsReported` | SHARED-HEADER-003 | as above | does not compile |

### `RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzerTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryElementBehindTheHeadIsSeparatedFromIt` | RH5053-001, RH5053-002 | as above | does not compile |
| `WholeHeadIsMarked` | RH5053-001, SHARED-HEADER-003 | as above | does not compile |
| `ConditionalGroupStaysWithTheCodeBehindTheHead` | RH5053-002, SHARED-HEADER-001, SHARED-HEADER-004 | as above | does not compile |
| `GroupWithABlankLineInFrontOfItIsNotReported` | RH5053-001, SHARED-HEADER-001 | as above | does not compile |
| `NamespaceWithABodyIsNotReported` | RH5053-001 | as above | does not compile |
| `HeadWithASyntaxErrorIsNotReported` | SHARED-HEADER-006 | as above | does not compile |
| `HeadWithNothingBehindItIsNotReported` | SHARED-HEADER-001 | as above | does not compile |
| `OnlyTheOwnElementOfAHeaderIsReported` | SHARED-HEADER-003 | as above | does not compile |

Each class also has the Fix All scenario of `BatchCodeFixTestsBase` (SHARED-FIX-001, SHARED-FIX-002, message, count). A file holds one last file attribute list at most, so the second diagnostic of RH5052 stands in a second file. RH5053 uses two file-scoped namespaces in one file, which the parser accepts and only the binder reports; their gaps are directly adjacent.

### `RH5051…CostTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ManyNamespacesWithASyntaxErrorAreAnalyzedInLinearTime` | FC-046 | `LinearCostVerifier`, `SyntaxNodeActionRecorder` | does not compile |
| `LongGapIsAnalyzedInLinearTime` | FC-046 | `LinearCostVerifier`, `SyntaxNodeActionRecorder` | does not compile |
| `ManyDirectivesAreAnalyzedInLinearTime` | FC-046 | `LinearCostVerifier`, `SyntaxNodeActionRecorder` | does not compile |
| `RegisteringTheFixInManyNamespacesGrowsLinearly` | FC-046 | `LinearCostVerifier`, `SyntaxNodeActionRecorder` | does not compile |

The class is added to the list in `CostTestCategoryTests`.

### Formatter parity (`HeaderElementBlankLineFormatterTestsBase` and one class per rule in `Formatter/Formatting/`)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormattedElementIsNotReported` | SHARED-DIAG-010 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter` | does not compile |
| `RH5050…FormatterTests.FormattedElementNextToAConditionalGroupIsNotReported` | FMT-BLANK-028, FMT-BLANK-026, SHARED-DIAG-010 | the same | does not compile |
| `RH5051…FormatterTests.FormattedElementNextToAConditionalGroupIsNotReported` | FMT-BLANK-023, FMT-BLANK-026, SHARED-DIAG-010 | the same | does not compile |
| `RH5052…FormatterTests.FormattedElementNextToAConditionalGroupIsNotReported` | FMT-BLANK-027, FMT-BLANK-026, SHARED-DIAG-010 | the same | does not compile |
| `RH5053…FormatterTests.FormattedElementNextToAConditionalGroupIsNotReported` | FMT-BLANK-024, FMT-BLANK-026, SHARED-DIAG-010 | the same | does not compile |

### Formatter, `ExternAliasDirectiveBlankLineTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleEveryElementBehindTheDirectiveIsSeparatedFromIt` | FMT-BLANK-028 | `AssertRuleResult` | fails |
| `BlankLineStandsBehindTheLastDirective` | FMT-BLANK-028 | `AssertRuleResult` | fails |
| `SpecExampleDirectiveOfANamespaceIsSeparated` | FMT-BLANK-028 | `AssertRuleResult` | fails |
| `SpecExampleDirectiveOfAFileScopedNamespaceIsSeparated` | FMT-BLANK-028, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` | fails |
| `DirectiveInFrontOfAMemberOfANamespaceIsSeparated` | FMT-BLANK-028 | `AssertRuleResult` | fails |
| `SpecExampleAuthorsBlankLineBetweenTwoDirectivesIsKept` | FMT-BLANK-028 | `AssertRuleResult` | passes, unchanged output |
| `SpecExampleBlankLineStandsInFrontOfTheReorderedUsingBlock` | FMT-BLANK-028 | `AssertRuleResult` | fails |
| `ReorderedUsingBlockWithCommentsIsSeparatedInOnePass` | FMT-BLANK-028 | `AssertRuleResult` | passes, unchanged output |
| `ExistingBlankLinesBehindTheDirectiveCollapseToOne` | FMT-BLANK-028, FMT-BLANK-014 | `AssertRuleResult` | passes, unchanged output |
| `DirectiveAtTheEndOfItsScopeGetsNoBlankLine` | FMT-BLANK-028 | `AssertRuleResult` | passes, unchanged output |
| `BlankLineGoesToThePlaceOfTheComments` | FMT-BLANK-028 | `AssertRuleResult` | fails in part |
| `DirectivesBehindTheExternAliasArePlacedByTheirKind` | FMT-BLANK-028, FMT-BLANK-026 | `AssertRuleResult` | fails in part |
| `GroupBehindTheExternAliasStaysWithIt` | FMT-BLANK-028, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `SpecExampleGroupStaysWithTheDirectiveWhateverItHolds` | FMT-BLANK-028, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `HeaderWithoutBlankLinesGetsOneBehindEveryPart` | FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-027, FMT-BLANK-028 | `AssertRuleResult` | fails |

### Formatter, `FileAttributeListBlankLineTests`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleListsStayTogetherBehindTheUsingBlock` | FMT-BLANK-027 | `AssertRuleResult` | fails |
| `SpecExampleAuthorsBlankLineBetweenTwoListsIsKept` | FMT-BLANK-027 | `AssertRuleResult` | fails |
| `SpecExampleCommentBehindTheListStaysOnItsLine` | FMT-BLANK-027 | `AssertRuleResult` | passes, unchanged output |
| `EveryMemberBehindTheListIsSeparatedFromIt` | FMT-BLANK-027 | `AssertRuleResult` | fails |
| `BlankLineStandsBehindTheLastOfThreeLists` | FMT-BLANK-027 | `AssertRuleResult` | fails |
| `ExistingBlankLinesBehindTheListCollapseToOne` | FMT-BLANK-027, FMT-BLANK-014 | `AssertRuleResult` | passes, unchanged output |
| `ListsAtTheEndOfTheFileGetNoBlankLine` | FMT-BLANK-027 | `AssertRuleResult` | passes, unchanged output |
| `BlankLineGoesToThePlaceOfTheComments` | FMT-BLANK-027 | `AssertRuleResult` | fails in part |
| `DirectivesBehindTheListArePlacedByTheirKind` | FMT-BLANK-027, FMT-BLANK-026 | `AssertRuleResult` | fails in part |
| `GroupBehindTheListStaysWithIt` | FMT-BLANK-027, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `SpecExampleGroupWithAListStaysWithTheListInFront` | FMT-BLANK-027, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `SpecExampleDirectivePairEnclosesTheList` | FMT-BLANK-027, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `ListOfATypeGetsNoBlankLine` | FMT-BLANK-027 | `AssertRuleResult` | passes, unchanged output |

Those that pass pin the boundary: a comment on its own line already gets its blank line (FMT-BLANK-011), and nothing is inserted at the end of a scope.

### Existing tests whose expected output changed

Only the blank line behind the last extern alias directive or the last file attribute list was added. The 36 formatter cases and 7 analyzer cases are all of them among the test classes that hold such an element: `rg` for `extern alias`, `[assembly`, and `[module` gave 28 formatter classes, 35 analyzer classes, and one CLI class, and each was run.

| Class | Changed |
|---|---|
| `HeaderElementLineStartTests` | 18 tests and the 9 rows of `ElementBehindTheDirectiveOnItsLineStartsItsOwnLine`; `AttributeListBehindPragmaDirectiveStaysOnItsLine` also tags FMT-BLANK-027 |
| `HeaderBlankLineTests` | `ExternAliasBehindHeadIsSeparated` (now also FMT-BLANK-028), `FileAttributeListBehindUsingBlockIsSeparated` (FMT-BLANK-027 instead of FMT-BLANK-021) |
| `SwitchingAndRestoringDirectiveBlankLineTests` | `TypeBehindAFileAttributeListGetsNoBlankLineAroundADirective`, now `TypeBehindAFileAttributeListGetsBlankLineInFrontOfASwitchingDirective` (also FMT-BLANK-027) |
| `DeclarationSemicolonJoinTests`, `HeadKeywordJoinTests` | the example of FMT-BREAK-009; the example of FMT-BREAK-070 |
| `CodeBehindEmptyStatementTests` | the row with a file attribute list: the empty statement behind it is a top-level statement |
| `OneLineClassBodyMembersFullPipelineTests` | `SeparatesTypeFollowingExternAlias` |
| `UsingDirectiveCommentLineStartTests` | the two rows with an extern alias directive |
| Parity classes of RH5114, RH5501, RH5502, RH5503, RH5504 | `VerifyFormatterSplitsDirectivesBehindExternAliasDirective`; `VerifyFormatterFixesRuleViolation` (four classes); `VerifyFormatterStartsAListBehindUsingDirectiveOnItsOwnLine` (RH5501, RH5503) |

Left, because their output does not change: the parity class of RH5119, `AttributeListStructuralFinalOutputTests`, the other using-directive tests, the CLI class, and every code-fix test of an existing rule.

## How the failures were checked

- **Formatter tests:** run on this head. 95 of 2178 cases fail: 62 of the 86 new ones and 33 of the 36 changed ones, on the missing blank line in an exact comparison. The other three changed ones (`HeaderWithEachElementOnItsOwnLineIsUnchanged`, `AttributeListBehindEndOfLineCommentIsUnchanged`, `AttributeListBehindCommentLineIsUnchanged`) have one text as input and output, which now holds the blank line, so they pass before and after.
- **Analyzer tests:** a copy of the repository outside the tree got throwaway versions of the eight types. The expected values were written from the specs before that code existed; the code was used only to find defects in the fixtures, and it is deleted.
  - Rules that report nothing: every test that expects a diagnostic fails with `expected "1" actual "0"`.
  - Rules that report every element: every test that expects no diagnostic fails, apart from ten data rows whose code holds no element of the rule at all, such as a namespace with a body for RH5053.
  - A separate reading of the spec as code: all 784 cases of the new classes pass, and so do the changed parity classes and the tests over all rules, documentation examples, resources, and metadata (1148 cases together); `Reihitsu.ArchitectureTests` passes apart from the name of the throwaway helper, so the tags cover every requirement of the five specs.
  - That comparison corrected two of my own rows. In `CommentsBehindAndBelowTheElementAreSeparated`, a documentation comment directly below a switching directive needs a blank line of its own (FMT-BLANK-026). The other used `#line hidden`: the compiler hides the code in front of a file's first `#line hidden`, so no diagnostic of any rule is shown there; the row uses `#line 200` now.
  - The cost tests fail for a rule that reads the diagnostics of the whole file for each namespace (ratio 57 or more, bound 20) and pass for one walk of the gap.
- The test files build there without a warning.

## Not covered, and why

- **Candidate 10 of `03-skeptic.md`, its part on namespaces nested deeply (FC-046):** no test. Each namespace is a node action of its own, and the cost tests cover the length of the gap, the number of namespaces, and the number of directives. A walk that recurses per nesting level would be a new reason for one; the auditor can check it in the code.
- **Cost tests for the other three rules:** the specs give the four rules one shared behavior, and answer 19 one shared owner. If an implementation reads the gap of another element with code of its own, it needs its own cost test.
- **The directives behind the using block and the head of a namespace, in the formatter:** unchanged, and pinned by `HeaderGapDirectiveBlankLineTests` and `HeaderBlankLineTests`.
- **Which words make a directive a restoring one:** the full list is pinned by `RestoringDirectiveRestoresWhateverStandsBehindItsWords` and `EveryDirectiveThatDoesNotRestoreIsASwitchingOne`; the rule tests hold each restoring form and samples of the switching ones.
- **Rule title, message, page, README row, page examples:** pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and the rule-documentation tests. The wording of the code-fix titles is not pinned: no test may quote it.
- **What RH5020, RH5031, RH5032, RH5104, RH5501, and RH8303 report next to the new rules:** their code does not change, and their own tests pin it.
- **RH5501 and RH5503 fixes stay unchanged** (answer 4): pinned by their analyzer tests, which are untouched.
- **FC-014, FC-018, FC-022 to FC-025, FC-028 to FC-030, FC-036, FC-038 to FC-045:** cannot reach the change: it has a formatter counterpart, renames nothing, rewrites no expression or type, adds no node-level entry point, and declares no unsupported shape.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ExternAliasDirectiveBlankLineTests|FullyQualifiedName~FileAttributeListBlankLineTests|FullyQualifiedName~HeaderElementLineStartTests|FullyQualifiedName~HeaderBlankLineTests|FullyQualifiedName~HeaderGapDirectiveBlankLineTests|FullyQualifiedName~SwitchingAndRestoringDirectiveBlankLineTests|FullyQualifiedName~DeclarationSemicolonJoinTests|FullyQualifiedName~HeadKeywordJoinTests|FullyQualifiedName~CodeBehindEmptyStatementTests|FullyQualifiedName~OneLineClassBodyMembersFullPipelineTests|FullyQualifiedName~UsingDirectiveCommentLineStartTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH505|FullyQualifiedName~RH5114UsingDirectivesMustBePlacedOnSeparateLinesFormatterTests|FullyQualifiedName~RH550"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5051"
scripts/test.sh --project architecture
```

The runs in the copy are not in the timing log.

## Follow-up candidates

_None._

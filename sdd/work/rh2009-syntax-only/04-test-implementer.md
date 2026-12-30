Role: test implementer
Commit: d75efe8 (the production code the results were taken on; the tests are in the commit that adds this file)
Verdict: tests written

Neither the prompt nor the handovers carried an intended fix beyond the maintainer's answers. No production code is touched.

`tests/Reihitsu.Playground.Test/PlaygroundSite.cs` was reduced to a recorder that answers every request with "not found". So on the unchanged code nearly every `Complexity*` test of the Playground fails, because the page waits for a file it must not need. Before that step, the same tests ran against the old site, which served the file; the column *Expected now* gives that run, which shows the reason of each failure on its own.

## Tests

Files: `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests` (A), `RH2009MethodsShouldNotExceedTheComplexityLimitRecursionTests` (R, new: A would exceed RH2111, so its recursion tests moved there), and `Reihitsu.Playground.Test` (P).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SequencesOfLogicalOperatorsAndPatternCombinatorsExample` (changed: `H` no longer reported; `L`, `N` new) | RH2009-003 | `VerifyComplexity` | fails: 8 diagnostics for 6 |
| A `LogicalOperatorSequencesAreCountedPerTree` (4 rows changed, 12 new) | RH2009-003; FC-002, FC-003 | `VerifyComplexity` | the 15 rows with `&`, `\|`, `^` on `bool`, `bool?` fail, too high; the others pass |
| R `OnlyAnInvocationByTheOwnNameIsRecursion` (changed values for `new C().M(n - 1)`, `M("text")`; new rows for overloads, local function, delegate, method group, `nameof`) | RH2009-003; FC-003 | `VerifyComplexity` | 6 rows fail |
| R `ReceiverOfACallByTheOwnNameDecidesWhetherItIsRecursion` (39 rows, both sides) | RH2009-003; FC-001, FC-003, FC-027 | `VerifyComplexity` | the rows with 3 fail with 4; the rows with 4 pass |
| R `CallByTheOwnNameCountsWhereverItStands` | RH2009-003; *Parents of the handled node* | `VerifyComplexity` | passes |
| R `OwnNameIsComparedByTheNameItStandsFor`, `PlainNameCallsAMemberDeclaredWithAnotherSpelling` | RH2009-003; FC-023 | `VerifyComplexity` | pass |
| R `CallsByTheOwnNameExample` | RH2009-003 | `VerifyComplexity` | fails: 14 diagnostics for 11 |
| R `CallsInAnExplicitInterfaceImplementationAreNotRecursion` | RH2009-003; FC-024 | `VerifyComplexity` | passes |
| R `ExtensionMethodCalledOnItsReceiverIsNotRecursion` | RH2009-003; FC-016 | `VerifyComplexity` | fails |
| R `OnlyAMethodIsCalledByItsOwnName` | RH2009-003; FC-003, FC-024, FC-025 | `VerifyComplexity` | passes |
| R `GenericSelfCallIsRecursionAndQualifiedOneIsNot` (was `QualifiedAndGenericSelfCallsAreRecursion`) | RH2009-003 | `VerifyComplexity` | fails |
| R `CallOnAnotherInstanceExample` (was `RecursionOnAnotherInstanceExample`) | RH2009-003 | `VerifyComplexity` | fails |
| R `LocalFunctionIsCalledByItsOwnNameWithNoReceiverExample`, `CallOnThisIsNoRecursionOfALocalFunction`, `StaticLocalFunctionIsCalledByItsOwnName` | RH2009-003; FC-003 | `VerifyComplexity` | pass |
| R `LongAndDeepExpressionsAreCounted` | RH2009-003; FC-046 | `VerifyComplexity` | fails: `Run` 4 for 3 |
| R `OperandTypesDoNotChangeTheComplexityExample`, `OperandTypesDoNotChangeTheComplexity` | RH2009-008 | `VerifyUnresolvedComplexity` | the row "bool members" fails, the other two pass |
| R `UnresolvedCodeIsCountedLikeAnyOther` | RH2009-003, RH2009-008 | `VerifyUnresolvedComplexity` | the 6 calls with an unresolved or `dynamic` argument list fail |
| R `AnotherPartOfTheTypeDoesNotChangeTheComplexity` | RH2009-003, RH2009-008; FC-024 | `VerifyComplexity` | the row with the overload fails |
| R `SymbolDefinedInTheFileSelectsTheCodeThatCounts` | RH2009-008 | `VerifyComplexity` | passes |
| P `ComplexityCheckboxTests.NotesAppearWithoutALoadAndWithoutALine` | PLAY-016, PLAY-022 | `ComplexityPage` | fails: 1 request |
| P `ComplexityCheckboxTests.SpecExampleLineIsAStatusBelowTheButton`, `SpecExampleLineStandsBelowTheMessageBox` (inputs changed to those of the spec) | PLAY-025 | `ComplexityPage` | pass |
| P `ComplexityNoteTests.SpecExampleStructuresShowTheirIncrements` ("wrapped" is the spec's new example) | PLAY-017, PLAY-018 | `ComplexityPage` | passes |
| P `ComplexityNoteTests.EveryKindOfStructureNamesItsToken`, `LongAndDeepSequencesHaveOneNote` (changed: no note for `&`, `\|`, `^`) | PLAY-018 | `ComplexityPage` | fail |
| P `ComplexityNoteTests.RecursionStandsAtTheNameOfTheFirstCall` (changed: calls on another receiver stand before, between the counted calls) | PLAY-018; *Picking the last element* | `ComplexityPage` | fails: the note stands at `Parent.Walk` |
| P `ComplexityTotalTests.SpecExampleTotalsAboveTheLimit` (sample `Flat` changed to `&&`) | PLAY-020 | `ComplexityPage` | passes |
| P `ComplexityJudgedCodeTests.SpecExampleMarkedCodeHasNotesWhereItIsJudged` (new rows: marked accessors, names of the attribute) | PLAY-021 | `ComplexityPage`, LF and CRLF | the row on accessors fails |
| P `ComplexityJudgedCodeTests.SpecExampleMarkedAccessorsAloneShowTheLine` | PLAY-021 | `ComplexityPage` | fails |
| P `ComplexityJudgedCodeTests.AccessorCoveredByAMarkHasNoNotes` (27 rows: every failing row of S1 in `02-skeptic.md`, block and arrow bodies, each `partial` kind marked on either part) | PLAY-021; FC-016, FC-024 | `ComplexityPage` | 25 rows fail; the 2 rows on marked types pass |
| P `ComplexityJudgedCodeTests.AccessorThatNoMarkCoversHasNotes` (the other side) | PLAY-021; FC-003 | `ComplexityPage` | the row "unmarked property behind a marked one" fails; the others pass |
| P `ComplexityJudgedCodeTests.SuppressedMemberKeepsItsNotes` | none; characterization, see *Findings* | `ComplexityPage` | passes |
| P `ComplexityJudgedCodeTests.SpecExampleCodeWithoutAJudgedMemberShowsTheLine` (new row: every member marked) | PLAY-021 | `ComplexityPage` | passes |
| P `ComplexityCompilationTests.SpecExampleUnknownTypesChangeNothing` | PLAY-022 | `ComplexityPage`, LF and CRLF | fails: the line about unknown types |
| P `ComplexityCompilationTests.DeclaredTypesChangeNothing` | PLAY-022 | `ComplexityPage` | fails: `Flags` has 1 |
| P `ComplexityCompilationTests.SpecExampleOnlySymbolsOfTheCodeAreDefined` | PLAY-022 | `ComplexityPage` | passes |
| P `ComplexityCompilationTests.SpecExamplePartialMembersMarkedOnThePartWithoutABody` | PLAY-022 | `ComplexityPage`, LF and CRLF | fails: no notes |
| P `ComplexityCompilationTests.PartsOfAMemberMatchByTheTypesOfTheirParameters` (S2, both sides) | PLAY-022; FC-003, FC-016 | `ComplexityPage` | 8 rows fail: 6 methods, the constructor, and the arrow indexer whose parts write a type in two ways; the others pass |
| P `ComplexityCompilationTests.MarkOnThePartWithTheBodyLeavesNoNotes` | PLAY-021, PLAY-022 | `ComplexityPage` | the row "indexer with an accessor" fails |
| P `ComplexityCompilationTests.TypesWithAKeywordAreKnown` (17 types) | PLAY-022 | `ComplexityPage` | passes |
| P `ComplexityCompilationTests.TotalsAreTheNumbersOfRH2009` (rows for unknown types and symbols replace three) | PLAY-019, PLAY-022 | `ComplexityReference` | passes |

Results: analyzer, filter `RH2009`: 58 failed, 271 passed. Playground, filter `Complexity`: 47 failed, 101 passed with the old site; 141 failed, 7 passed as committed.

Deleted, because the change doc retires what they assert: `ComplexityDownloadTests` (PLAY-023) and `ComplexityUnknownTypeTests` (PLAY-024); in `ComplexityCompilationTests`, the four tests on implicit usings, ambiguous names, and known .NET types.

Searched and left: `RecursionOfLocalFunctionDoesNotCountTowardItsHolder`, `SameNamedMemberOfAnotherTypeIsNotRecursion`, `CompoundLogicalAssignmentsScoreNothing`, `OwnPropertyInAccessorAndOwnOperatorInOperatorAreNotRecursion`, the class `…InitializerTests`, `CodeFixRunCommandDiagnosticsOnlyTests`, `AnalyzerViolationReportTests`: none asserts a changed output.

## Findings

- A diagnostic of RH2009 that the pasted code suppresses (`#pragma warning disable RH2009`, `[SuppressMessage]`): the page shows the notes today, no requirement decides it (`03-spec-author.md`, *Internal choices*), and the change doc lists no change of it. The untagged test keeps today's output.

## Not covered, and why

- `(M!)(n)` and `M!(n)`: do not compile (`02-skeptic.md`, S3). `(M)(n)` and `(Left.M)(n)` are casts to the parser; the tests use a second pair of parentheses.
- `base.M(n)` with the variants of S3: `CallsByTheOwnNameExample` holds `base.Close(n)`; `base` cannot stand in parentheses or in front of `!` or `?.`.
- LF and CRLF for the analyzer: no layout is read. The Playground examples run under both.
- FC-046 as a timed test: the change removes a symbol lookup per node; `LongAndDeepExpressionsAreCounted` and `LongAndDeepSequencesHaveOneNote` cover the deep ends without a time bound. Whether a new walk is linear is for the auditor.
- A code that declares `System.CodeDom.Compiler.GeneratedCodeAttribute` itself: no example or requirement names it, and it was not run.
- Trivia, rewrite, code-fix, formatter-stability, and unsupported-shape classes: the change touches no code fix and no formatter phase. FC-031 (summaries) has no test.
- That the published site holds no file with the types, and the page in a browser: no test runs the publish. The reviewers read the project file.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2009"`
- `scripts/test.sh --project playground --filter "FullyQualifiedName~Complexity"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._

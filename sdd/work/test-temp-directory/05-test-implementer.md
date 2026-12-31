Role: test implementer
Commit: b4576c2
Verdict: tests written

The tests name the type `RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer` in `Reihitsu.Analyzer.Rules.Design` (the code owner of the spec), so `Reihitsu.Analyzer.Test`, and `Reihitsu.ArchitectureTests`, which references it, do not compile until that type exists.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzerTests.cs` unless named otherwise; helper `Verify` of `AnalyzerTestsBase<TAnalyzer>` with a `.globalconfig` that holds the MSBuild properties.

"Red" was observed in a separate worktree with an analyzer type that reports nothing: all 45 red cases fail on "expected N actual 0" diagnostics, none on a compiler error. The other 12 cases expect no diagnostic, so they pass without a rule too.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeOfATestProjectIsJudged` (3 rows) | RH2011-001 | Verify | red |
| `CodeOutsideATestProjectIsNotJudged` (3 rows), `CodeWithoutGlobalOptionsIsNotJudged`, `TestBaseClassOutsideATestProjectIsNotJudged` | RH2011-001 | Verify | green |
| `EveryFileOfATestProjectIsJudged` | RH2011-001 | Verify | red |
| `CallsOfEveryListedMethodAreReported`, `CallWithDynamicArgumentIsReported` | RH2011-002 | Verify | red |
| `CallInExpressionIsReported` (7 rows), `CallInNestedFunctionOrInitializerIsReported` (5 rows), `CallInPrimaryConstructorBaseIsReported`, `CallInTopLevelStatementIsReported` | RH2011-002; FC-027 | Verify | red |
| `CallsThroughUsingStaticAndAliasesAreReported`, `CallThroughGlobalUsingStaticIsReported`, `CallThroughDerivedTypeIsReported` | RH2011-002 | Verify | red |
| `CallWithUnusualSpellingIsReported` | RH2011-002, RH2011-005; FC-023 | Verify | red |
| `MethodGroupsAreReported`, `MethodGroupConvertedToObjectIsReported`, `MethodGroupOfAnyConvertedTypeIsReported` (7 rows), `MethodGroupOfAFunctionPointerIsReported` | RH2011-002 | Verify | red |
| `MethodGroupInsideAnExpressionIsReported` (6 rows) | RH2011-002, RH2011-005; FC-027 | Verify | red |
| `OtherWaysToTheDirectoryAreNotReported`, `MethodOfAnotherTypeWithTheSameTextIsNotReported`, `ExtensionMemberWithTheSameTextIsNotReported` | RH2011-003 | Verify | green |
| `CallOfAMethodThatCallsAListedMethodIsNotReported` | RH2011-003 | Verify | red (it holds one reported call) |
| `MentionsAreNotReported` (3 documentation modes), `NameofExpressionsAreNotReported` | RH2011-004 | Verify | green |
| `MethodGroupPassedToAMethodNamedNameofIsReported` | RH2011-004 | Verify | red |
| `EveryUseIsReportedOnTheMethodAsWritten` (also compares the message with the resource), `UseInsideTheArgumentsOfAnotherUseIsReported`, `CallOverSeveralLinesIsReportedOnTheMethod` | RH2011-005 | Verify | red |
| `...AnalysisCostTests`: `UsesInOneMethodAreAnalyzedInLinearTime`, `UseInsideNestedCallsIsAnalyzedInLinearTime`, `UseAtTheStartOfACallChainIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier.AssertTestProjectAnalysisGrowsLinearlyAsync` (new) | red without the type |
| `RuleSeverityTests.EditorConfigReportsDesignRuleAsWarning` (new row RH2011, self-hosting project) | answer 4: no severity change | existing | red until `.editorconfig` holds the entry |

The fixtures were also run in that worktree against a throwaway rule, to see that they can be met: 57 of 57 and the 3 cost tests passed. The expected values come from the spec, and the throwaway rule is deleted and was never committed.

### Shared tests and helpers changed for the rule

- `RuleDocumentationExampleOptOuts`: entry for RH2011 (the page's example is not in a test project).
- `AnalyzerPackageMetadataTests`: RH2011 in the list of rules whose message names a remedy the title omits.
- `CostTestCategoryTests`: the new cost class.
- `AnalysisCostVerifier`: measures in a test project; `TestProjectAnalyzerConfigOptions` and `TestProjectAnalyzerConfigOptionsProvider` supply its option. The cost classes of RH2010, RH5308, and RH8401 (analysis) still pass; the other classes that use the verifier were not run.

### This repository's own 8 uses

All 8 changed. No suppression.

| File | Now |
|---|---|
| `Reihitsu.Cli.Test/Helpers/TemporaryDirectoryFixture.cs` | unique directory below `AppContext.BaseDirectory`. The directory above it holds an `.editorconfig` with `root = true` and an empty `reihitsu.json`, so the files of this repository do not reach a CLI test |
| `Reihitsu.Tooling.Test/Helpers/TemporaryDirectoryFixture.cs`, `Reihitsu.ArchitectureTests/Helpers/FixtureDirectory.cs`, `Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs` | unique directory below `AppContext.BaseDirectory` |
| `Reihitsu.Tooling.Test/Unit/TriviaFreeCommandArgumentTests.cs` | `AppContext.BaseDirectory` as the working directory of `git --version` |
| `RepositoryRootTests.cs`, `AnalyzerViolationReportTests.cs` (self-hosting), `BuildOutputDirectoriesTests.cs` (architecture) | only a path is needed: a name below the root of the drive, never created. The test directory lies below `bin`, which would take away the cases without a `bin` above the root |

- `AppContext.BaseDirectory` and not `TestContext`: the fixtures have no `TestContext`.
- `PipelineTraceCommandTests.ExecuteAsyncReportsChangedPhasesAndLeavesInputUntouched` needs a file outside the current directory. It now sets the current directory to a sibling of the file and is `[DoNotParallelize]`; its assertions are unchanged.
- Two comments in `Reihitsu.Tooling.Test` that said "outside the repository" are corrected.
- Results in that worktree: cli 934 passed, 4 skipped; tooling 642 passed; architecture 374 passed, 1 failed on a message text the test quoted, since replaced by `MessageFormat` (that test then passed in a focused run); self-hosting 8057 passed, 2 failed: `WorkingDocumentsDirectoryContainsNoFiles` (this directory) and the formatting of the throwaway rule. With the throwaway rule active, the self-hosting scan found no RH2011 in the repository.

## Not covered, and why

- **Uses nested in each other at great depth.** In a scratch Roslyn program, asking the compiler for the symbol of every listed name costs more per name the deeper the names nest: 400 listed calls, each in the arguments of the previous one, took 38 ms, 100 took 4 ms. Reading the operation tree of the same code grew in proportion. A cost test of this shape failed for the throwaway rule, which asks for symbols, and I replaced it with one use inside nested calls, because nobody nests hundreds of uses. The matrix *Cost on the analyzer path* is therefore open in this one cell.
- **All forms of the test-project properties** — pinned by `RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests` (SHARED-LINES-003). The rows here show both properties, another casing, and the not-marked side.
- **Generated code** — SHARED-DIAG-001, in the base class, `DiagnosticAnalyzerBaseTests`.
- **The literal message text** — `TestSourcesQuoteNoResourceText` forbids quoting it, so no test compares the resource with the wording in the change doc; the spec checker has to.
- **Title, rule page, README row, resources** — `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`.
- **Code that does not compile**, such as `Path.GetTempPath(1)` — no requirement states it.
- **CRLF, directives, trivia classes, code-fix and formatter classes** — the rule reads no layout, has no fix, and touches no formatter phase. The cost tests run under both line endings.
- **Windows** — not run. The fixture paths are longer than before.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2011TestsShould"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH2011"`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnalyzerPackageMetadataTests|FullyQualifiedName~RuleDocumentationExample"`
- `scripts/test.sh --project architecture`
- `scripts/test.sh --project selfhosting --filter "FullyQualifiedName~RuleSeverityTests|FullyQualifiedName~BuildConfigurationTests|FullyQualifiedName~RepositoryRootTests|FullyQualifiedName~AnalyzerViolationReportTests"`
- `scripts/test.sh --project cli`, `scripts/test.sh --project tooling`

## Follow-up candidates

_None._

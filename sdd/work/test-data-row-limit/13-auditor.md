Role: auditor
Commit: dc8f58bf8d22a074b21bba6496d260fe9d65ea82
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Head dc8f58bf8d22a074b21bba6496d260fe9d65ea82 (checked out, tree clean), base `origin/main` 1c618221861ddcc66f3f2717d06600bd5dca7346 (confirmed with `git ls-remote`, merged into the head). Full audit of all 35 changed paths. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change` confirms the lane.

The one finding is confined to a Markdown page of the repository's scripts. It cannot reach compiled behavior, a diagnostic, or rule metadata: no project packs, embeds, or compiles `scripts/README.md`.

Every requirement holds in the code by tracing: RH2010-001 to RH2010-006, RH0001-007, RH0001-008. The goals of the issue are met or adjusted by a recorded maintainer answer: the hint names the framework's own attribute, and this repository's tests are exempted with a follow-up.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `scripts/README.md`, lines 102 and 200 | – (documentation left behind by the change) | – | PR-introduced | Two statements the change makes wrong or incomplete. Line 102, `apply-fix.sh --config`: "RH2008, RH2009, and RH2111 use the limits the file sets instead of their defaults" is the list of every rule with a configured limit and lacks RH2010, which does the same (run: `scripts/apply-fix.sh --diagnostics-only RH2010 <fixtures> --config <limit 1>` reports methods with 2 rows). Line 200: the self-hosting scan has "one test row per analyzer"; since the exemption, RH2010 has none. All other places that name the design-section rules were checked (`rg RH2008` against `rg RH2010`): `RH0001.md`, `configured-limits.md`, the index, the package README, and the solution file are updated, and the rest speak of line counts only. | Add RH2010 to the list in line 102; in line 200, say that an analyzer the scan exempts has no row, without naming the rule, so the follow-up need not touch the line. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the declaration worth a symbol lookup (`AttributeLists.Count == 0` and no `partial`) | the declaration's own attribute lists and modifiers | `symbol.GetAttributes()`, which for a partial method also holds the other part's rows | A non-partial method without attribute lists has no rows; a part without lists is still analyzed because of `partial` | ok |
| Is an attribute a data row (`TryGetDataSourceName`) | the attribute's class and all its base classes, by symbol | none elsewhere | Covers alias, generic `TestCase<T>`, indirect derivation, and a class that carries `[Conditional]` (run: counted). `[return: …]` is not in `GetAttributes()` | ok |
| Does the method exceed the limit | rows of the symbol, so of both parts | per part: rows written on that part, handed to `GetReportedPart` as `qualifies` | Both use `ExceedsLimit` on the same row list; a part's count is a subset of the total | ok |
| Is a row written on a part (`IsWrittenOn`) | same tree, and the attribute's span inside the part's span | attributes come from the method's symbol only | An attribute of a local function, lambda, or parameter inside the span is never in the list | ok |
| Which part reports | both parts, generated code left out | the analysis of each part, which runs outside generated code only | The condition `GetReportedPart` states for "exactly once" is met: every method declaration is visited, and both parts see the same rows | ok |
| Early return when no framework class is known | the whole compilation, source and references, inaccessible types included | – | Without one of the three classes no attribute can derive from one | ok |
| Self-hosting exemption (`_exemptedAnalyzerNames`) | analyzer type names | `AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly`, rows and exemptions together; `EditorConfigSwitchesOffRH2010` | Agree; an exemption that is no longer needed fails a test | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Limit, default, comparison | `ConfiguredLimitUtilities` (`rg "ResolveLimit\|ExceedsLimit" src`); RH2010 uses it | one owner |
| Part that carries the diagnostic, generated code | `PartialMemberUtilities` (`rg "GetReportedPart\|SelectReportedPart" src`); RH2010 uses it | one owner |
| Parsing a design setting | `ParseLimit` in `ConfigurationManager`, used by all six settings | one owner |
| What a data row is, and its data source | `_frameworks` in the RH2010 analyzer (`rg "DataRowAttribute\|TestCaseAttribute\|InlineDataAttribute" src`) | one owner |
| Is an attribute written on a part | `IsWrittenOn` in the RH2010 analyzer; `IsWrittenOnPart` in `src/Reihitsu.Analyzer/Core/PartialTypeDocumentation.cs`, private | two private copies of the same tree-and-span check, equal today; no defect, so a cleanup, see *Follow-up candidates* |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DefaultLimitIsTen`, `ConfiguredLimit…` (2), `SettingWithoutValidValueKeepsTheDefault`, `KindOfProjectDoesNotChangeTheLimit` | default, boundary, configured value, no project dependence | another default, `>=`, or a limit by project | exact location and arguments | adequate; both sides of the boundary |
| `RowsAreRecognizedByTheResolvedClass`, `NUnit…`, `Xunit…`, `RowsOfAnOverriddenMethod…`, `SpellingOfTheAttribute…`, `IndirectlyDerivedRows…`, `RowsOfAnotherFramework…`, `UnresolvedAttributes…` | the class decides | a check by name, direct class only, or inherited rows | same; the count is in the message | adequate. In `UnresolvedAttributes…`, the frameworks are referenced, so the analyzer does not stop early and `N` has one real row beside two unresolved ones |
| `CasesOfADynamicDataSource…`, `DataSourceBesideOneRow…` | sources are not counted | two sources and one row reported at limit 1 | same | adequate, for all three frameworks |
| `OnlyTheMethodDeclarationIsJudged`, `OtherAccessors…`, `DeclarationsOnlyADerivedRowFits…`, `LocalFunctionInTopLevelStatements…`, `MethodOfEveryKindOfType…`, `MethodOfEveryForm…`, `MethodInAnExtensionBlock…` | every method declaration, nothing else, once | a symbol-based or wider registration | same | adequate |
| `RowsOfBothParts…`, `PartialMethodAtTheLimit…`, `OrderOfTheParts…`, `PartIsChosenByItsDataRowsOnly`, `PartialMethodWithoutImplementingPart…`, `PartsInTwoFiles…`, `PartInGeneratedCode…`, `GeneratedPartThatExceeds…` | sum of the parts, one report, SHARED-DIAG-012 | per-part counting, two reports, or a report on the wrong part | same | adequate |
| `RowsInExcludedCodeAreNotCounted` | the analyzed build decides | the same count in both builds | same | adequate, both builds |
| `FirstRowDecides…`, `FirstOfThreeRows…`, `AttributesInFrontOfTheFirstRow…`, `RowOfTheDefiningPart…` (3) | the first row names the data source | last, middle, most frequent, first in the text | same | adequate; three elements covered |
| Fixed wording of the message | text of RH2010-006 | a changed resource | read from the resource, as `TestSourcesQuoteNoResourceText` requires | compared here: `RH2010MessageFormat` equals the spec's text |
| RH0001: valid example, invalid example, bounds, invalid value, repeated setting | the sixth setting behaves like the others | "Unknown configuration setting", or no report | exact text and position | adequate |
| `RowsOfOneMethodAreAnalyzedInLinearTime`, `RowsOfOnePartAreAnalyzedInLinearTime` | linear cost in the rows | a growth ratio above the bound; 04 observed about 65 against 20 with a quadratic analyzer | `AnalysisCostVerifier`, also checks one diagnostic | adequate |
| `ExemptedAnalyzersStillReportViolationsOnOwnSourceCode`, `AnalyzerRowsMatch…`, `EditorConfigSwitchesOffRH2010` | the exemption is needed, named, and mirrored | a stale exemption, or an analyzer without row or exemption | direct | adequate |

**Visible output is decided (check 10).** Every expected value follows a recorded answer (questions 1 to 4, the partial method of two frameworks, the rule's basics) or an unchanged requirement: SHARED-DIAG-008 for `#if`, SHARED-DIAG-012 for the reported part, SHARED-LIMIT-001 and SHARED-LIMIT-002 for default and boundary, and RH0001-007 with RH0001-008 for the texts and the range. The rule page follows the same answers.

**Run by the auditor:** `scripts/apply-fix.sh --diagnostics-only RH2010` with a limit of 1, 4 fixtures, LF and CRLF, 8 of 8 as the spec states: an `extern` implementing part in front of the defining part (reported on the defining part, naming `[TestCaseSource]`), a generic partial method in a generic type with all rows on the implementing part, a derived attribute with `[Conditional]`, and a `static abstract` interface method beside an operator (only the method reported). No test was re-run.

## Failure classes dismissed

Reached and held: FC-001, FC-002, FC-003 (*Guard scope*); FC-015 (*Policy ownership*); FC-016, FC-023, FC-024, FC-027 with *Parents of the handled node* (every declaration kind of 02 traced or tested); FC-020 for a row behind `#if`; FC-026 with *Picking the last element*; FC-046 with *Cost on the analyzer path* (list length is the only axis; one pass over the rows, and at most one more per part); FC-017 (*Assertion adequacy*); FC-031 (summaries and comments of every changed member read).

- FC-004, FC-005, FC-019, FC-021, FC-022, and the matrices on trivia, removed tokens, documentation comments, and tokens that touch — the rule reads attributes by symbol, judges no text, and edits nothing.
- FC-006 to FC-009, FC-018, FC-025, FC-028 to FC-030, FC-036, FC-043, and the matrix on ordering fixes — no code fix.
- FC-010 to FC-012, FC-038 to FC-042, and the matrices on tab width and anchor tokens — no formatter phase and no precheck change.
- FC-013, FC-014 — the number of attributes is no layout; the formatter does not judge it.
- FC-032 — the last compiled change is 8d50e7e (a test file); the lead's Release build and the RH2010 tests ran on it. The self-hosting project last ran before the merge of `main`; CI runs it on the pull request.
- FC-033, FC-034 — no reproduction; the examples of the spec are the test sources.
- FC-035 — 04 states that the expected values were written from the specs before an analyzer existed; they equal the spec's.
- FC-037 — no change is claimed as text only.
- FC-044 — the rows, their order, and the merge of the parts are read from the compiler, not modelled.
- FC-045 — no expression type is read.

## Architecture findings

_None._

## Hints

- No test pins that a data-row class known from two assemblies of one compilation is recognized: the analyzer calls `GetTypesByMetadataName`, and with the singular call, which returns nothing in that case, every test would still pass (by reading, not run). The code is right today, and the input is rare.

## Follow-up candidates

- Cleanup, no defect: `IsWrittenOn` in `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer` and `IsWrittenOnPart` in `PartialTypeDocumentation` hold the same check (same syntax tree, attribute span inside the part's span). They agree today, compared by reading. 05, *Policy owners*, does not name the older copy.

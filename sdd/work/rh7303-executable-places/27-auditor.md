Role: auditor
Commit: e4e8b3e2461226e9e93a25068bf438c1b20dbef3
Verdict: pass, text cleanup

## Scope
Repair delta of round 3: `git diff 2fd2558..e4e8b3e` outside `sdd/work/` (2 test files, no production file). Clean checkout of `e4e8b3e`; `origin/main` is `2ad336e` by `git ls-remote` and is contained. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed". The repair touches no spec, rule page, or production code, so the scope did not grow. The prompt carried no intended fix and no hoped-for verdict.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 to 4 | closed | Closed in `25-auditor.md`; the production files are byte-identical to that audit, and only the cost verifier and one test summary changed since |
| 5 | closed | Every run analyzes a tree and a compilation of its own, so the reading of the file is measured. The finding's counterexample, repeated on `e4e8b3e` (*Measurement*), now fails two of the three tests it named. The third has one top-level member, so this counterexample does not slow it; `26-test-implementer.md` shows it failing with a walk over the nodes of the file |
| 6 | closed | The summary says that a region between the members of a type is not inside an element and that one in a method body is; both match the assertions and the source of the test |

#### Measurement
In a throwaway worktree of `e4e8b3e`, now removed. Changed code: `ReadFileRegions` calls `GetTopLevelStatementRange(syntaxRoot)` once per pair. Processor / wall-clock ratio under LF, bound 20.

| Run | Result |
|---|---|
| Unchanged, all 13 tests of `RegionDirectivePlacementCostTests` | 13 passed, 28 s |
| Changed, `RegionsOfManyTypesAtTheTopLevelAreReadInLinearTime` | fails, 43.3 / 48.8 |
| Changed, `RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime` | fails, 54.3 / 41.3 |
| Changed, `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` | passes, as expected for one top-level member |

The one failed focused run of the auditor in `timing.log` for this round is the changed code.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | low | `tests/Reihitsu.Analyzer.Test/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalysisCostTests.cs:115-116`, summary of `AnalyzeAsync` | FC-031 | – | PR-introduced | The summary says that `AnalysisCostVerifier` leaves out the actions that need a semantic model. That held on `main`, where the verifier called only `GetAnalyzerSyntaxDiagnosticsAsync`. Since `7e66ebc` (round 2) `AssertNodeAnalysisGrowsLinearlyAsync` runs them through `GetAnalyzerSemanticDiagnosticsAsync`, so the statement is false | State what still sets this method apart: it runs every kind of action in one analysis, while each method of the verifier runs one kind |

Why finding 7 is text only: it is one XML summary of a private test method. It reaches no compiled behavior, diagnostic, or rule metadata.

Finding 7 was already in the tree the second audit read, which missed it; the repair of round 3 did not cause it. It repeats neither finding 4 nor 6: those are about the name and description of the region predicate, this one is about the cost verifier. Its class is every text outside the verifier that describes it: `git grep AnalysisCostVerifier` over the tree outside `sdd/work/` finds this one only; all other hits are calls. The verifier's own summaries describe the new code.

## Guard scope
_N/A — the repair changes no predicate, guard, or exemption._

## Policy ownership
_N/A — the repair changes no policy. The measuring policy keeps its one owner, `LinearCostVerifier`._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 4 RH7311 cost tests | The regions of types are read in linear time, the reading of the file included | Ratio above 20 | `AssertNodeAnalysisGrowsLinearlyAsync` with a new tree per run | strong: 43 / 49 and 54 / 41 with the counterexample; the third with many types and the deep expression as `26-test-implementer.md` shows |
| The other 17 tests of the verifier | Unchanged | Unchanged | The same helper | strong: nothing cached per tree is read, and a new tree adds only work in proportion to the size; each fails with a quadratic path (`26-test-implementer.md`) |
| `IsInsideElementOrTopLevelStatementDistinguishesTypeAndMethodBodyRegions` | Unchanged | Unchanged | Unchanged | ok |

- `CSharpSyntaxTree.Create` always builds a new tree and carries the parse options, so the documentation mode stays as each test sets it. The error check still runs on the parsed tree with the same root.
- Cost tests that run an analyzer several times over one compilation without this verifier (RH3002, RH5022, RH5104, RH8309, spacing) measure rules that do not read the cache of `RegionDirectiveUtilities`, the only value the analyzer projects keep per tree.

No expected visible value changes, so nothing visible is undecided. No edit outside the run's scope, no `TODO`, no tracker number.

## Failure classes dismissed
- FC-001 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-045 — the repair changes no production code; the dismissals and traces of `25-auditor.md` stand for byte-identical files.
- FC-017 and FC-046 — traced under *Assertion adequacy*; hold.
- FC-032 — no compiled production change since the results of round 2. The verifier's tests ran after its change.
- FC-033 to FC-035 — the counterexample runs through the shipped tests unchanged; expected counts did not change.
- FC-037 — no text-only claim for the round; `scripts/verify-text-only.sh` proves the change to the Core test file as documentation only.

FC-031 is finding 7.

## Architecture findings
_None._

## Hints
- `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` would not notice a walk over only the types of one namespace once per pair, as `26-test-implementer.md` states. The branch has no such walk, and the two sibling tests guard the walk over the members of the file, so this is not a finding.

## Follow-up candidates
_None._

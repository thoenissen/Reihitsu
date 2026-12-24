Role: auditor
Commit: 2fd2558dd738cb567345ccf2b85e2c0de5b7eb24
Verdict: findings

## Scope
Repair delta of round 2: `git diff df80f08..2fd2558` outside `sdd/work/` (2 production files, 5 test files). Clean checkout of `2fd2558`; `origin/main` is `2ad336e` by `git ls-remote` and is contained. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed". The repair touches no spec, no rule page, and no surface the first audit did not cover, so the scope did not grow. The prompt carried no intended fix and no hoped-for verdict.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | `StandsBetweenDeclarations` looks a first token up only where the start changes. The file is paired, and its members are walked, once per tree. All 13 cost tests pass in the handed-over run. The type inputs also grow linearly when each analysis gets a tree not read before (*Measurement* below), which the shipped tests do not show (finding 5) |
| 2 | closed | Two RH7310 cost tests exist. They measure the whole analyzer, which caches nothing |
| 3 | closed | Summary and name say "inside an element"; decision 30 renamed the RH7303 test of the same shape |
| 4 | closed | Renamed to `IsInsideElementOrTopLevelStatement` with the calls and the name of the Core test; that test's summary is finding 6 |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs`, `AssertAnalysisGrowsLinearlyAsync` with `AnalyzeAsync`; the RH7311 tests of `RegionDirectivePlacementCostTests` | FC-046, FC-017 | – | PR-introduced | The repair keeps the region pairs of a file per `SyntaxTree`. The verifier analyzes the same tree in every run, and the run that counts the diagnostics comes first and fills that cache. The measured runs therefore never include `ReadFileRegions`, and a quadratic path in it passes every test. Counterexample and members are under *Finding 5*. | Give each measured run a tree that no run has read, such as `CSharpSyntaxTree.Create` of the same root with the same options. `WithRootAndOptions` with the same root and options is not enough: with it, the quadratic path still passed. |
| 6 | low | `tests/Reihitsu.Core.Test/RegionDirectiveUtilitiesTests.cs:74`, summary of `IsInsideElementOrTopLevelStatementDistinguishesTypeAndMethodBodyRegions` | FC-031 | #4 | PR-introduced | The summary still says "only method-body regions are treated as element-body directives". The predicate also holds for a header, a parameter list, and a top-level statement, and its new name dropped "element body" for that reason. A comment only; it reaches no compiled behavior. | Say that a region between the members of a type is not inside an element, and one in a method body is. |

Finding 5 does not repeat finding 2: there a test was missing for RH7310's own pairing; here the tests exist, and the new cache takes a part of the work out of the measurement.

Finding 6 is marked as a repeat because finding 4 named the member and its Core test but not that test's summary. `git grep -i "element-body\|element body\|executable code\|ExecutableCode"` over `src`, `tests`, `documentation`, and `sdd/specs` finds no other stale text about this predicate. The RH7304 names and summaries that say "executable code" describe regions in method bodies and are right.

### Finding 5 — counterexample and members
In a throwaway worktree, now removed, `ReadFileRegions` called `GetTopLevelStatementRange(syntaxRoot)` once per pair instead of once per file. That walks all members of the file per region pair, the walk finding 1 reported per type.

- Shipped tests with that change: 13 passed, 0 failed.
- The same tests with a new tree per run (*Measurement*): two fail, and on the unchanged branch all pass.

#### Measurement
Ratio per analysis under LF, processor / wall-clock, bound 20; new tree per run; single runs.

| RH7311 test | Branch | Changed `ReadFileRegions` | Verdict on the shipped test |
|---|---|---|---|
| `RegionsOfManyTypesAtTheTopLevelAreReadInLinearTime` | 8.4 / 9.7 | 42.0 / 46.9, fails | blind to the reading of the file |
| `RegionsOfManyTypesBehindTopLevelStatementsAreReadInLinearTime` | 4.3 / 3.9 | 57.4 / 42.6, fails | blind to the reading of the file |
| `RegionsOfManyTypesThatEndBehindTheTypeAreReadInLinearTime` | 8.7 / 6.6 | 7.9 / 4.7 | the reading is not measured either; this input has one top-level member, so this change does not slow it |
| `RegionsOfATypeWithADeepExpressionAreReadInLinearTime` | 5.2 / 5.3 | 4.5 / 4.6 | holds: the walk over the deep expression is work per type and is measured |

Members that hold: the RH7303, RH7304, and RH7310 tests here and the cost tests of RH3201, RH5036, and RH5038 use the same verifier, but none of their analyzers reads a value cached per tree (`git grep "ConditionalWeakTable<"` in `src`). The work per type is measured in all four RH7311 tests, so a return to one reading per type still fails, as it did before the repair (`21-test-implementer.md`).

`22-implementer.md` states that these tests do not time the reading, and that the RH7303 tests time the same two methods. They do, but not how `ReadFileRegions` combines them, which is where the counterexample lies.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The token is an ancestor's first token (`StandsBetweenDeclarations`) | Ancestors that start where the node below starts are taken as equal, others are looked up | The former lookup per ancestor; `PrecheckPhase` reads the same helper | Equal: with the same start, only tokens of zero width can precede, and `GetFirstToken` skips those. A missing token fails the first lookup as before | ok |
| Pairs of a type (`GetTypeRegions`) | Pairs of the whole file by position, instead of the type's own pairs plus a second pairing for unclosed ones | SHARED-TYPEREGION-006, -008 | Equal: what precedes the type cannot change the partner of a `#region` in it. Closed behind the type is left out, closed nowhere is kept | ok |
| A region is empty (RH7310) | Last content in front of the `#endregion` against the end of the `#region` | The four former searches; RH7310-001, -002 | Same content kinds and boundaries. The pairs come in the order of their `#endregion`, so the forward pass misses none; the `#region` itself and the text behind `#endregion` do not count | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Place of a region directive; regions of a type | `RegionDirectiveUtilities` only; the cache sits in the helper and stores positions, no nodes, so it does not keep a tree alive | one owner |
| Content of an empty region | `RH7310EmptyRegionsShouldBeRemovedAnalyzer` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 3 new RH7303 cost tests | A place in front of a deep or long construct is judged in linear time | Ratio above 20 | `AssertAnalysisGrowsLinearlyAsync` | strong: ratio 57 to 61 before the repair; nothing cached |
| 4 new RH7311 cost tests | The regions of types are read in linear time | Ratio above 20 | `AssertNodeAnalysisGrowsLinearlyAsync` | strong for the work per type; the three with many types are blind to the reading of the file (finding 5) |
| 2 new RH7310 cost tests | Regions with and without content are judged in linear time | Ratio above 20 | `AssertAnalysisGrowsLinearlyAsync` | strong: ratio 47 and 42 before the repair |
| Renamed RH7303, RH7310, and Core tests | Unchanged | Unchanged | Unchanged | names ok; one summary is finding 6 |

No expected visible value changes in the repair, so nothing visible is undecided. No edit outside the run's scope.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — traced under *Guard scope*; no decision changed.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045 — the repair changes no code fix and no formatter phase; the helpers they read give the same results (*Guard scope*, and the comparison in `22-implementer.md`).
- FC-015, FC-016 — one owner each.
- FC-032 to FC-035, FC-037 — the last compiled production change is `eb92f55`; its focused runs follow it. `83e08b3` renames one test, which was run after it. No text-only claim.

FC-017, FC-031, and FC-046 are findings 5 and 6. For FC-046, the production code holds along nesting depth, list length, and number of types.

## Architecture findings
_None._

## Hints
- The hint of `20-auditor.md` about RH7310 on many empty regions in one gap and on nested empty regions no longer applies to the content check: it no longer scans per pair.

## Follow-up candidates
_None._

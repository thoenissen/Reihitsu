Role: auditor
Commit: 0be3ada755167d5ead65c1876c2b04b391f7ada9
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside.

## Scope

Full audit of head `0be3ada755167d5ead65c1876c2b04b391f7ada9` against base `origin/main` `29cc7289901d2a032ab268ec7ecadc47e109711d`.

State checks:
- The checkout is the head SHA.
- `git ls-remote origin refs/heads/main` returns the base SHA, and the base is an ancestor of the head.
- The diff matches the handovers: `CodeFixResources.cs` (-10), `CodeFixResources.resx` (-6), `CodeFixResourcesTests.cs` (+40/-1), and `sdd/work/` handovers.
- `scripts/lane-check.sh bug-fix` gives `confirmed — claimed bug-fix, diff needs bug-fix`.

Issue thoenissen/Reihitsu#1032 (`agent-filed`), what each goal needs and where it stands:
- **Remove both entries.** Done in `CodeFixResources.resx` and `CodeFixResources.cs`.
- **Question: referenced through `nameof` or reflection?** Answered no, in 01-skeptic.md. I confirmed it: after the change, each of the 233 properties has a `CodeFixResources.<Name>` reference outside `CodeFixResources.cs`. The property set equals the resx key set (233 = 233, outside the template keys).
- **Question: other entries for rules without a provider?** Answered no. There are 233 `[ExportCodeFixProvider]` types and none lists more than one ID in `FixableDiagnosticIds`. The new test now enforces this.
- **Release warning-free and tests green.** Rests on the cleaner's Release build and the implementer's analyzer test run, which I trust as the role file says.
- **No analyzer resource or rule behavior changes.** Holds: `AnalyzerResources.resx`, the analyzers, `Release.ruleset`, the rule pages, and the package README rows for RH4116/RH4118 (code fix ❌) are all untouched.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | _None._ | – |

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption in production code. The only new condition is the test's orphan filter (`^(?<id>RH[0-9]+[A-Z]?)Title$` and the ID in `fixedDiagnosticIds`), checked under Assertion adequacy._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Code-fix title per rule with a provider | `CodeFixResourcesTests.EveryCodeFixTitleBelongsToAShippedCodeFixProvider` (new). No other owner: `rg "CodeFixResources" tests` finds only `CodeFixResourcesTests.cs` | one owner |
| Analyzer resources belong to a shipped analyzer | `AnalyzerResourcesTests.EveryRuleResourceBelongsToAShippedAnalyzer` | a different resource set and a different consumer (lookup by ID in `DiagnosticAnalyzerBase`), not a second owner of the code-fix decision. The new test copies its shape on purpose. |
| Resource base name `Reihitsu.Analyzer.CodeFixes.CodeFixResources` | `CodeFixResources._resourceManagerInstance` (private) and the new test's `ResourceManager` | stated twice, but drift fails loudly, not silently: `GetResourceSet(InvariantCulture, true, true)` on a missing manifest throws `MissingManifestResourceException`. Property names would still be checked through the union. Acceptable. |
| Discovery of shipped code-fix providers | `AnalyzerMetadataDiscovery.DiscoverCodeFixProviders` (reused, not copied) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CodeFixResourcesTests.EveryCodeFixTitleBelongsToAShippedCodeFixProvider` | Every resx key and every string property of `CodeFixResources` is `<ID>Title` for an ID some shipped `[ExportCodeFixProvider]` lists in `FixableDiagnosticIds` | A resx-only orphan, a property-only orphan, a non-title key, or a title whose ID has no provider appears in `orphans`. It failed at `e57aee0` on `RH4116Title, RH4118Title` (02-test-implementer.md). An empty discovery is caught by `IsGreaterThan(0, fixedDiagnosticIds.Count)`. | `AnalyzerMetadataDiscovery.DiscoverCodeFixProviders` (the same helper the package-metadata tests use), `ResourceManager` invariant set, reflection | adequate for the guarantee recorded in decision 1 and asked by the issue's second question |
| `CodeFixResourcesTests.AllPropertiesShouldNotBeNullOrEmpty` (unchanged) | Every property resolves to a non-empty string | `GetString` throws or returns empty | reflection | unchanged, still applies |

## Failure classes dismissed
- **FC-001, FC-002, FC-003, FC-044.** No production predicate or guard is added or changed. The test's condition is checked on both sides: 2 failing entries before the change, 233 holding entries after.
- **FC-015.** See Policy ownership: one owner per decision.
- **FC-016.** The whole class was enumerated. Titles without a provider were exactly RH4116 and RH4118. I re-checked parity independently: 233 properties, 233 keys, the sets are equal, and every property is referenced.
- **FC-036.** The only reflection consumer, `CodeFixResourcesTests`, iterates generically. `nameof` is used only inside each property's own getter. The `ResourceManager` is private and only `GetString` reads it.
- **FC-004, FC-005, FC-019, FC-020, FC-021, FC-022, FC-023, FC-024, FC-025, FC-026, FC-027, FC-029.** No rewrite, no token removal, and no Roslyn node handling: the change deletes resource entries and two properties.
- **FC-006.** No code fix builds anything, and the deletion compiles (Release build in 04-cleaner.md). RH5023 was the risk named in 01-skeptic.md. The diff leaves single blank lines between the remaining properties.
- **FC-007, FC-008, FC-009, FC-018, FC-030.** No code-fix provider is touched. RH4116 and RH4118 have none.
- **FC-010, FC-011, FC-012, FC-013, FC-014, FC-028.** The formatter and the analyzers are untouched.
- **FC-038, FC-039, FC-040, FC-041, FC-042, FC-043.** No unsupported shape is declared or checked.
- **FC-045.** No type reading.
- **FC-046.** Nothing on the analyzer path. The test is a linear set comparison over 233 entries.
- **FC-017.** See Assertion adequacy.
- **FC-031.** No changed method keeps a stale summary. The removed properties went together with their summaries, and the new test's summary describes what it checks.
- **FC-032.** The project results (the implementer's full analyzer run and the cleaner's Release build) were gathered after the only compiled change, `e7bdf2f`.
- **FC-033, FC-034.** The reproduction is a set comparison over the compiled assembly's metadata. No source text, line ending, or harness normalization is involved, and it tests the reported entries themselves.
- **FC-035.** The expected value is "no orphans". It was not taken from patched code.
- **FC-037.** The change is not claimed text-only. `verify-text-only.sh` (through the lane check) reports compiled behavior for the two `.cs` files, as expected.
- **Every matrix under *Matrices for every change*, and *Tab width across formatter phases*.** None of their preconditions hold: no token removed by a rewrite, no gap, no handled node type, no declaration moved, no `SyntaxFactory` build, no picked element, no type reading, no analyzer-path walk, no anchor column, no ordering fix, no tab.

Check 10 (visible output): no test of a visible surface adds or changes an expected value. The removed strings were never registered by any provider, so no code-fix title a user can see changes.

Check 11 (special cases): no special case was added.

Check 8 (comments): no `TODO`, no commented-out code, and no tracker number in source. Tracker numbers appear only in commit subjects and in `sdd/work/`.

Check 9 (scope): no edit outside the issue's two files and the matching test class.

## Architecture findings
_None._

## Hints
- **The test covers titles of rules without a provider, not every unused title.** `EveryCodeFixTitleBelongsToAShippedCodeFixProvider` would not catch a title whose rule does have a provider when that provider reads another title. No such entry exists today: all 233 properties are referenced, and every provider fixes exactly one ID. The issue asks about rules without a provider, so the test matches the run's guarantee. This is not a finding.

## Follow-up candidates
_None._

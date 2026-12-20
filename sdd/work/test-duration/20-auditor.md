Role: auditor
Commit: e4555d307f0f9e8b8ef447731752a995940f32ed
Verdict: pass

## Scope

This is the repair delta against `2ef1305` (audit 13). Head is `e4555d3`, and the checkout is that head. The tree is clean apart from the lead's two untracked `squad/deferred/` files. `origin/main` is `6ad0a9e`, an ancestor of HEAD, so main is merged.

The delta has two parts:
- `2ef1305..207c2e2` is the comment fix of 14. I re-ran the proof: `TEXT-ONLY PROOF: PASS — base=2ef1305 head=207c2e2 — 4 changed file(s) (3 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`.
- `207c2e2..e4555d3` is repair round 2 (17), for the validator's failure in 15.

The code paths of the repair are:
- `tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj`, where the Playground.Test reference now carries `ReferenceOutputAssembly="false"`;
- `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`, which gains `LoadTestAssembly`;
- `tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingProject.cs`, which gains `ReferencesOutputAssembly`.

Everything else in the delta is under `sdd/work/`. The diff matches handovers 14, 17, 18, and 19. `src/`, `scripts/`, the workflows, the docs, and the specs are untouched, so scope did not grow. `scripts/lane-check.sh tooling` prints `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

The commits after `c4e6410` touch only `sdd/work/`. So the cleaner's Release build (0 warnings) and its `CostTestCategoryTests` run (7 passed, after a fresh build that rebuilt Playground.Test) were taken on the audited code, and so were the test implementer's runs: line-count rows 16 passed, architecture 311 passed, and the whole self-hosting project 6,799 passed with the one expected `WorkingDocumentsDirectoryContainsNoFiles` failure. I reused these results. I ran no `build.sh` or `test.sh`, so I added no timing-log line.

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:
- **#1 — closed.** The repair keeps the guard's span. `NoTestOutsideTheCostSelectionIsInTheCostCategory` still reads `all)` and loads all 5 non-cost projects. Core/Cli/Tooling.Test and ArchitectureTests itself load by name. Playground.Test now loads by path. The guard was watched failing on a throwaway `Cost` category in Playground.Test (17).
- **#2 — closed.** `RunsOnPullRequests` and `CostTests.yml` are unchanged since audit 13.

The validator's failure in 15 is answered, as traced below:
- The harness's exclusion (`SelfHostingSolution.DiscoverProjects`, line 172) skips only projects with a *direct* reference to an unhostable project. The transitive walk (`GetTransitiveProjectReferences`, line 346) failed on Playground.Test, which is left out because it references the Blazor WebAssembly Playground.
- Both read the same `ProjectReferencePaths`. With the build-only reference skipped, ArchitectureTests stays in the scan, and its walk no longer reaches Playground.Test.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no new finding in the repair._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a `ProjectReference` gives the compilation an assembly (`SelfHostingProject.ReferencesOutputAssembly`) | The `ReferenceOutputAssembly` attribute, or else the child element of the same name. The value is trimmed and compared case-insensitively with `false`. | MSBuild's project-reference resolution and NuGet restore. `tests/Reihitsu.ArchitectureTests/obj/project.assets.json` holds no Playground entry, and the deps file lists no Playground.Test. | Agree on the tree. The only `ReferenceOutputAssembly` in any csproj, props, or targets file is the new one. Both harness consumers, the exclusion at line 172 and the transitive walk, read the one filtered list, so they cannot disagree. | holds |
| Which test assemblies load by name and which by path (`LoadTestAssembly`) | `Assembly.Load(name)`, falling back to a path only on `FileNotFoundException` | ArchitectureTests' deps file, which lists the compile-referenced test projects: Analyzer, Formatter, Core, Cli, Tooling | Agree. Only Playground.Test takes the path branch. Any other load error propagates. | holds |
| Where a non-referenced test assembly is built | `tests/<name>/` + this assembly's output path relative to `tests/Reihitsu.ArchitectureTests/` + `<name>.dll` | The build layout. `Directory.Build.props` sets no `OutputPath`, `BaseOutputPath`, or artifacts layout. Both projects target `net11.0`. CI runs `build.sh` and then `--project architecture --no-build` in the same configuration. | Agree. A mismatch fails loudly through `Assert.IsTrue(File.Exists(...))`. | holds |
| Build order of Playground.Test before ArchitectureTests | The `ProjectReference` with `ReferenceOutputAssembly="false"` | MSBuild still builds a build-only reference first. Watched in 17: an unbuilt `--project architecture` run built Playground.Test. The `CostTestCategoryTests` dll timestamps in the output match. | agree | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which project references a compilation receives | `SelfHostingProject.Load` (`ProjectReferencePaths`, now filtered). `PhaseOwnershipDocumentationTests.CollectFormatterProjectDirectories` walks `ProjectReference` without the filter. | That walker has a different decision: the source directories of `Reihitsu.Formatter`'s project closure under `src/`. No `src/` project carries the attribute. One owner per decision; holds. |
| Locating another project's build output | `CostTestCategoryTests.LoadTestAssembly` (new) | `BuildConfigurationTests` (line 873) derives only its own configuration name from `AppContext.BaseDirectory`, and `CliDeepNestingEndToEndTests` uses its own base directory. Neither resolves another project's output, so there is no second owner. Holds. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CostTestCategoryTests.NoTestOutsideTheCostSelectionIsInTheCostCategory` (Playground.Test now loaded by path) | No test of a non-cost `all)` project is in `Cost` | A `Cost` test in Playground.Test | `LoadTestAssembly` and `TestMethods`. `TestMethods` asserts a non-empty method set per assembly, and a missing file fails with an assertion. | Adequate. It was watched failing on Playground.Test through the path branch (17). |
| Self-hosting harness: skipping a build-only reference (no dedicated test) | The harness's compilation references exactly what MSBuild gives it | (a) The skip is removed: every analyzer row fails at `GetTransitiveProjectReferences` (15). (b) The skip catches a real compile reference: `AssertNoCompilationErrors` (`SelfHostingSolution.cs`, line 234) fails for the referencing project. | The whole self-hosting run on the real tree | Adequate for the attribute form. The tree pins both directions. The child-element form is not pinned; see *Hints*. |

## Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-030, FC-036, and FC-038 to FC-045 concern production code. The repair changes none: `src/` is untouched.
- FC-046: no analyzer-path code changes. The repair is test-harness XML parsing and one reflective load.
- FC-001, FC-002, FC-016: see *Guard scope*. The new predicate's span matches MSBuild on the tree, and both harness consumers share it. The `all)` guard keeps every member #1 named.
- FC-003: the reference skip is held on both sides by the real tree: the build-only reference is skipped, and every compile reference is kept, or `AssertNoCompilationErrors` fails. The load fallback is exercised on both sides: by name for 4 projects, by path for Playground.Test.
- FC-015: see *Policy ownership*.
- FC-017: see *Assertion adequacy*.
- FC-031: I checked every changed comment against its code:
  - the new `ProjectReferencePaths` summary ("whose output assemblies the compilation references") matches the filter;
  - the `ReferencesOutputAssembly` summary;
  - the `LoadTestAssembly` summary and its inline comment;
  - the csproj comment ("Build order only: … loads this test assembly from its own build output").
  - The unchanged summaries of `GetTransitiveProjectReferences`, `DiscoverProjects`, and the `CostTestCategoryTests` class still hold.
  - No `TODO`, no commented-out code, no tracker number.
- FC-032: the reused results were all taken after `c4e6410`, the last code change.
- FC-033, FC-034, FC-035: the guard reads the real `test.sh` and the real assemblies. The harness was checked on the real repository.
- FC-037: the comment fix of 14 was proven by `scripts/verify-text-only.sh`, re-run here (line in *Scope*). The repair itself is not a text-only shape.

## Architecture findings
_None._ No new finding, so none can repeat the class of #1 or #2.

## Hints
- `ReferencesOutputAssembly` also reads the child-element form `<ReferenceOutputAssembly>false</ReferenceOutputAssembly>`. No project on the tree writes it, so nothing pins that branch. It is simple and matches MSBuild's metadata syntax, so this is not a finding.
- `LoadTestAssembly` builds the path from the assembly name as the project directory (`tests/<name>/`). `AssemblyNames` takes the csproj file name, not its directory. The two are equal for every project on the tree. If they ever diverged, the assertion would fail loudly, but its message ("is not built; build the solution first") would point to the wrong cause.
- Even with `ReferenceOutputAssembly="false"`, each build copies the Playground's static-web-asset JSON files into the ArchitectureTests output, among them a 1.2 MB `Reihitsu.Playground.staticwebassets.endpoints.json` (timestamped by the 11:58 build). The local output also still holds `Reihitsu.Playground.Test.deps.json` and `runtimeconfig.json` from repair round 1 (11:09). None of these is a dll, and none affects the tests.
- The audit-13 hints on `scripts/README.md` and on a `--project core --filter X` pin still stand. Decision 8 already decided the README hint.

## Follow-up candidates
_None._ The register cleanups that audit 13 and 03 named are already recorded by the lead.

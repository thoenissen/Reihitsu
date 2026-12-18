Role: auditor
Commit: 3b9c5a8
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#2327 (read through `gh api`, no comments), `00-lead.md`, handovers 01 to 09, the change doc `sdd/changes/2026-12/unused-usings-fail-every-build.md`, and the diff.

## Scope

Full audit. Head `3b9c5a8b0170b1aa0752c9638e923d21e4b7f7f0` (checked out, clean tree, equal to `origin/claude/relaxed-einstein-jsghoc`). Base `origin/main` = `git ls-remote origin refs/heads/main` = `d6bc83d492bbc451ef43578fd5d094c01c6149a6`, an ancestor of the head. `scripts/lane-check.sh behavior-change`: confirmed.

The diff matches the handovers:
- the build files: root `Directory.Build.props`, `.editorconfig`, four `*.csproj`, the new `scripts/CodeStyle.props`, and seven `scripts/*/Directory.Build.props`;
- `scripts/README.md`;
- the change doc and the run files;
- 202 `.cs` files that lose `using` lines;
- `BuildConfigurationTests.cs`.

I checked the C# diff mechanically, outside `BuildConfigurationTests.cs`. Every removed or added line is a `using` directive, a blank line, or, in two files, `namespace Reihitsu.Formatter.Data.Enumerations;` getting the BOM back after all of the file's usings were removed. No comment, directive, or other line was touched. The first three bytes are the same at base and head for all 203 changed `.cs` files, so no BOM was lost or added.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`: `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot`, `RootBuildEnforcesCodeStyleInEveryProjectAndConfiguration`, `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile`, and their summaries | FC-001, FC-017, FC-016 | – | same requirement | Decision #6 says the tests pin that the rule cannot be switched off silently. The summary of `ProjectBuildFilesLeave…` claims that "no project can switch the IDE0005 check off". The tests only cover three properties, in a fixed set of file names. Several entries switch IDE0005 off and leave every test green. **Failing members:** (a) A `<Rule Id="IDE0005" Action="None" />` in the root `Debug.ruleset` / `Release.ruleset`. Both already hold IDE overrides (IDE0044, IDE0049, IDE0290 `None`), and every solution project uses them through `CodeAnalysisRuleSet`. I probed a standalone project with `EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, `[*.cs] dotnet_diagnostic.IDE0005.severity = error`, and `using System.Xml;` unused. Without the ruleset it failed with `C.cs(1,1): error IDE0005`. With a ruleset that sets IDE0005 to `None` it printed `Build succeeded.`, so the ruleset entry overrides the `.editorconfig` error. (b) `<NoWarn>$(NoWarn);IDE0005</NoWarn>` in a project file, in the root props, or in a script app's props or `#:property`. The same probe with that `NoWarn` gave `Build succeeded.`, 0 warnings. (c) `RunAnalyzers` or `RunAnalyzersDuringBuild` set to `false`. Documented MSBuild switches for analyzers at build time, not probed. (d) Any of the three checked properties set in `src/Reihitsu.Analyzer.Package/buildTransitive/Reihitsu.Analyzer.targets`. The root `Directory.Build.props` imports this file after its `EnforceCodeStyleInBuild` group, so a value set there would win for every project. The file filter of `ProjectBuildFilesLeave…` only matches `*.csproj`, `Directory.Build.props`, and `Directory.Build.targets`, and `LoadRootBuildFiles` reads only the two root files, so neither test reads this file. Traced, not probed. **Members that hold** (test implementer's mutations, 04): `EnforceCodeStyleInBuild` conditioned or set per project; `DocumentationFile` removed; `GenerateDocumentationFile` / `DocumentationFile` per project; severity `warning`; a nested `.editorconfig` with IDE0005 or `root = true`; an app without the import; the shared file without `GenerateDocumentationFile`; `#:property EnforceCodeStyleInBuild=false`. **Not a member:** `#pragma warning disable IDE0005` or `[SuppressMessage]` in a source file. Those are explicit per-site suppressions, not build configuration. | Make the tests as strong as the summaries claim. Fail on any IDE0005 entry in a `*.ruleset` the build uses. Fail on `NoWarn` containing IDE0005. Fail on `RunAnalyzers` / `RunAnalyzersDuringBuild` set to `false`. Do this in the root build files, in every `*.csproj` / `*.props` / `*.targets` under `src/` and `tests/` (the package's targets file included), and in the script apps' props and `#:property` lines. The alternative is to narrow the summaries to the properties the tests actually check. The lead decides; the first option meets decision #6 |
| 2 | low | `scripts/README.md`, the new paragraph: "The scripts build in Debug, so …" | FC-031 (documentation) | – | PR-introduced | `scripts/build.sh` (line 20) and `scripts/test.sh` (line 40) build in Release by default. Only `format.sh` (`dotnet run --project`) and the `dotnet run` script apps build in Debug, so "the scripts build in Debug" is false for two of the scripts the paragraph covers. The conclusion still holds, because IDE0005 is an `error` in both configurations. | Say which scripts build in Debug, for example "`format.sh` and the script apps build in Debug, so …", or drop the clause, because severity `error` fails every configuration anyway |

Finding 1 changes test code, so the verdict cannot be `pass, text cleanup`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| No build input switches IDE0005 off (`ProjectBuildFilesLeave…`, `RootBuildEnforces…`, `ScriptAppsLeave…`) | Three properties (`EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, `DocumentationFile`), inside `PropertyGroup` children of: the root `Directory.Build.props`/`.targets`; `*.csproj` and `Directory.Build.*` under `src/` and `tests/`; script app props and `#:property` lines | What MSBuild and Roslyn actually compute: every imported props/targets file (including the package's `buildTransitive` targets), rulesets, `NoWarn`, `RunAnalyzers*` | Disagree. The inspected span is smaller than the decision | finding 1 |
| The `.editorconfig` section matches every C# file (`MatchesEveryCSharpFile`) | Section header: no `/`; `*`, `*.cs`, `**`, `**.cs`, or `*.{…,cs,…}` | `.editorconfig` glob matching of `[*.cs]` | Agree for the actual header `[*.cs]`. Stricter than glob matching for `**/*.cs` (rejected although it would match every file in a subdirectory), which can only fail a valid configuration, never pass an invalid one | holds |
| Documentation generation applies in each solution configuration (`AppliesToConfiguration`) | Every `Condition` on the property and its ancestors, with whitespace removed and `"` turned into `'`, compared to `'$(Configuration)'=='<name>'` | The SDK turns on `GenerateDocumentationFile` when `DocumentationFile` is non-empty; the configurations come from the `.sln` `SolutionConfigurationPlatforms` | Agree. A `Configuration|Platform` condition is rejected (stricter) | holds |
| Only one IDE0005 severity in the root `.editorconfig` | Every `dotnet_diagnostic.IDE0005.severity` key in any section of the root file | Later sections override earlier ones | Agree. "Exactly once" excludes a later narrower override | holds |
| The script app set (`FindScriptAppDirectories`) | Directories directly under `scripts/` that hold a `.cs` file at their top level | The seven apps the change doc names. `scripts/lib` holds no `.cs` | Agree | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| `EnforceCodeStyleInBuild` | `Directory.Build.props:42` (solution); `scripts/CodeStyle.props:12` (script apps). No per-project copy is left; the four removed ones are gone | Two owners, justified: the script apps cut off the root props on purpose (change doc, *The script apps share one owner*). Parity is pinned by `RootBuildEnforces…` and `SharedScriptFileEnforces…` (both `true`, unconditioned) |
| Documentation generation, which IDE0005 needs | `Directory.Build.props:51,56` (`DocumentationFile`, Debug/Release); `scripts/CodeStyle.props:13` (`GenerateDocumentationFile`) | Two forms, justified by the same isolation. Pinned by `RootBuildGeneratesDocumentation…` and `SharedScriptFileEnforces…` |
| IDE0005 severity | `.editorconfig:97` (`[*.cs]`), the only one. `Debug.ruleset` / `Release.ruleset` have no IDE0005 today, but they can override it, as the finding 1 probe shows | One owner today. An unguarded second channel is finding 1 |
| Statement of the rule | Comments in `Directory.Build.props`, `scripts/CodeStyle.props`, `.editorconfig`, `scripts/README.md`, and the change doc. `squad/deferred/foreign-line-break-inside-delimited-doc-comment.md:34` mentions IDE0005 but is not about this | Consistent apart from finding 2 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RootBuildEnforcesCodeStyleInEveryProjectAndConfiguration` | The root files set `EnforceCodeStyleInBuild=true` once, with no condition | 0 or 2 entries, `false`, or a `Condition` on the property or an ancestor | `LoadRootBuildFiles`, `FindProperties`, `IsConditioned` | holds for its span. Does not read the root-imported package targets (finding 1d) |
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` | No project-level build file sets the three properties | One of the three properties in a `*.csproj` or `Directory.Build.*` under `src/` or `tests/` | `FindProperties` | weaker than its summary (finding 1) |
| `RootBuildGeneratesDocumentationInEverySolutionConfiguration` | Every `.sln` configuration has a root `DocumentationFile` or `GenerateDocumentationFile` that applies to it | A configuration without one | `ReadSolutionConfigurations`, `AppliesToConfiguration` | holds. Verified by the Release-`DocumentationFile` removal mutation (04) |
| `RootEditorConfigMakesUnusedUsingDirectiveAnErrorInEveryCSharpFile` | One IDE0005 entry, `error`, in a section that matches every `.cs` file | Severity `warning`, a directory-bound section, or a second entry | `ReadEditorConfigEntries`, `MatchesEveryCSharpFile` | holds |
| `NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity` | No nested `.editorconfig` sets IDE0005 or `root = true` | A nested file with either | `ReadEditorConfigEntries` | holds. Verified by two mutations (04) |
| `EveryScriptAppImportsOneSharedCodeStyleFile` | Each app's props has exactly one unconditioned import, of one shared file that lies directly in `scripts/` | An app without the import, a conditioned import, or two different files | `LoadScriptAppImports`, `ResolveBuildFilePath` | holds. "Exactly one import" also forbids any other import a future app might need (see Hints) |
| `SharedScriptFileEnforcesCodeStyleWithDocumentationGeneration` | The shared file sets both properties once, `true`, with no condition | Either property missing, `false`, or conditioned | `FindProperties`, `IsConditioned` | holds |
| `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile` | No app overrides the three properties | One of them in an app's props or a `#:property` line | `FindProperties`, a line scan | holds for its span. `NoWarn` is not covered (finding 1b) |
| The behavioural check (that the build really reports IDE0005) | An unused directive fails Debug and Release | — | No unit test. The one-time planted-directive check in 05 covered `Reihitsu.Core`, `Reihitsu.Core.Test`, and `scripts/benchmark` | accepted as decision #6 records it |

## Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046 (trivia, rewrites, code fixes, formatter stability, unsupported shapes, analyzer-path cost): no analyzer, code fix, formatter phase, or precheck changes behavior. The production diff only removes `using` directives that IDE0005 reports as binding nothing. The configurations the repository builds (Debug and Release, measured by 01) report the same set. No project multi-targets (`TargetFrameworks` is absent). No `#if` stands in `src/`. Doc-comment `cref`s are included, because IDE0005 runs with documentation generation on. Every class matrix depends on a rewrite or a rule, so none applies.
- FC-002: the qualifiers "every project", "every configuration", and "every C# file" each became an explicit condition (no condition on the property, a per-configuration check, a section that matches everything).
- FC-003: the test implementer ran eight one-sided mutations, each failing exactly one test, and the simulated implementation passed all of them (04).
- FC-015: see *Policy ownership*. The two owners are justified, and their parity is pinned.
- FC-031: the changed comments describe the new state (the `.editorconfig` comment, the root props comment, the shared file, the seven app comments). The removed Analyzer.Test csproj comment went with its property. The test summaries are finding 1, and `scripts/README.md` is finding 2.
- FC-032: the implementer's default run was at c46f6ae. Since then: the cleaner formatted 0 files (06), and every later commit touches only `sdd/` Markdown.
- FC-033, FC-034: not a bug run, so no reproduction.
- FC-035: the expected values come from the change doc. The simulation only showed that the tests can turn green (04).
- FC-037: no text-only claim is made for the `.cs` changes. The C# diff was checked line by line above (only `using`, blank, and BOM-moved `namespace` lines).

## Architecture findings
_None._ The change removes the one rule stated in several places (four `EnforceCodeStyleInBuild` copies and a project-bound `.editorconfig` section). The two remaining owners are justified by the script apps' isolation.

## Hints
- The `.editorconfig` lookup in `NoEditorConfigBelowTheRoot…` enumerates every file of the repository, `.git/`, `bin/`, and `obj/` included, and filters afterwards. That costs time but is correct.
- `EveryScriptAppImportsOneSharedCodeStyleFile` requires exactly one import per app. A future app that needs a second import for an unrelated reason fails it with a message about code style. The test could instead require that one of the imports is the shared file.
- I also checked whether the rulesets' `IDE0001` `Error` now becomes enforced in the eleven newly covered projects. A standalone probe with `EnforceCodeStyleInBuild` and a ruleset that sets `IDE0001` to `Error` produced no IDE0001 for `System.Collections.Generic.List<int>` written next to `using System.Collections.Generic;`. So the change doc's list of newly enforced options (the `.editorconfig` `:error` options) is not shown to be incomplete. No finding.

## Follow-up candidates
_None._

## Commands
Probes ran in a temporary directory outside the repository (`/tmp/aud-nowarn`, since removed), with plain `dotnet build` on a standalone project, not a repository script, so nothing is in the timing log. I ran no `scripts/build.sh` or `scripts/test.sh`. The cleaner's build and the implementer's default run stand (FC-032 above).

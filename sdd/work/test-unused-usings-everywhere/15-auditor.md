Role: auditor
Commit: 0baac96
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. I worked from `00-lead.md`, the earlier audit 10 (on 3b9c5a8), the repair handovers 11 to 14, and the repair diff 3b9c5a8..0baac96.

## Scope

Repair delta against 3b9c5a8. Head `0baac9657779df3d44b8528a00778f867e8d1a22` is checked out on `claude/relaxed-einstein-jsghoc` with a clean tree. Base `origin/main` is `d6bc83d492bbc451ef43578fd5d094c01c6149a6`, which equals `git ls-remote origin refs/heads/main` and is an ancestor of the head. `scripts/lane-check.sh behavior-change` reports: confirmed.

The repair diff matches handovers 11 to 14. Outside `sdd/work/`, it touches only:
- `scripts/README.md`: one paragraph.
- `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`: one widened test, four new tests, and four new helpers.

No change doc, spec, production file, or build file changed, so the scope did not grow. The evidence from audit 10 on everything else is byte-identical and is reused.

Previous findings:
- **#1 closed.** Each member it listed now fails a test. I traced each member, and the test implementer's mutations 1 to 8 in handover 12 confirm it:
  - (a) an IDE0005 rule in a ruleset fails `NoRuleSetOverridesTheUnusedUsingDirectiveSeverity`;
  - (b) `NoWarn` with IDE0005 in a project, the root props, a script props file, or a `#:property` line fails `NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic`;
  - (c) `RunAnalyzers` or `RunAnalyzersDuringBuild` set to `false` fails `NoBuildFileSwitchesAnalyzersOffDuringTheBuild`;
  - (d) one of the three properties in the package's `buildTransitive` targets fails `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot`, whose file filter is now widened.

  Finding #3 reports further members of the same class.
- **#2 closed.** The README paragraph now matches the scripts:
  - `build.sh` and `test.sh` default to Release (`scripts/build.sh` line 48 and `scripts/test.sh` lines 8 and 155 pass `-c "$configuration"`).
  - `format.sh` uses `dotnet run --project`, and the script apps use `dotnet run <file>.cs`.
  - A file-based app run with plain `dotnet run` builds Debug: a probe app printing `#if DEBUG` printed `Debug` on SDK 11.0.101.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`: the tests repaired for #1, and the summary of `NoBuildCommandSwitchesTheUnusedUsingDirectiveCheckOff` | FC-044, FC-017 | #1 | same requirement | Decision #11 widened the checks so the tests would show that the rule cannot be switched off silently. The tests still decide this channel by channel, from a list. MSBuild, Roslyn, and the `.editorconfig` lookup compute the answer (FC-044), so build configuration outside the list still switches IDE0005 off and every test stays green. **Failing members:** (e) A `Directory.Build.props` below `src/` or `tests/` that does not import the root file. MSBuild imports only the nearest `Directory.Build.props`, so the project loses `EnforceCodeStyleInBuild`, `DocumentationFile`, and the ruleset. I planted `<Project />` as `tests/Reihitsu.Tooling.Test/Directory.Build.props` (that project does not use `$(RoslynVersion)`, so it still restores): `BuildConfigurationTests` passed 18 of 18. In a standalone probe (root props with `EnforceCodeStyleInBuild` and `GenerateDocumentationFile`, root `.editorconfig` with IDE0005 `error`, an unused `using System.Xml;`), the baseline failed with `error IDE0005`, and the nested `<Project />` gave `Build succeeded.` (f) `DiscoverEditorConfigFiles=false` in any build file or `#:property` line. Roslyn's `Microsoft.Managed.Core.targets` then passes no `.editorconfig`, and IDE0005 falls back to its default severity. I planted it in `tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj` together with (e): 18 of 18 passed. Standalone probe: `Build succeeded.` (g) `generated_code = true` for `*.cs` in a nested `.editorconfig`, or in a narrower section of the root file. Standalone probe: `Build succeeded.` In the code, `NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity` only matches the IDE0005 severity key and `root`. (h) A `Directory.Build.rsp` with `-p:ImportDirectoryBuildProps=false` (standalone probe: `Build succeeded.`) or with `-p:DiscoverEditorConfigFiles=false`. In the code, the token list of `NoBuildCommandSwitches…` names neither, yet its summary claims "no build is started with the IDE0005 check switched off". (i) Traced, not probed: a ruleset `<Include Path=…>` of a ruleset outside the root, `src/`, `tests/`, and `scripts/` that holds an IDE0005 rule. `NoRuleSetOverrides…` reads only the rulesets it finds there and the ones `CodeAnalysisRuleSet` names. **Members that hold:** (a) to (d) of #1, the 12 mutations of handover 12, and the 8 of handover 04. **Not a member:** `#pragma` and `[SuppressMessage]` (per-site), and a ruleset `IncludeAll`, `WarningsNotAsErrors`, and a global config (probed in 12; they do not switch IDE0005 off). | This repeats #1: the same decision fails between the same components, and handover 10's enumeration missed these members. So it is an architecture finding (`findings.md`). Adding (e) to (i) would leave the next unlisted channel open. Options for the lead: **refuse the class.** Narrow the claim (decision #6/#11 and the test summaries, `NoBuildCommandSwitches…` included) to "the tests pin the owners and the listed channels". The behavioural guarantee then rests on the one-time planted-directive check of 05. Or **read the computed result.** A check that observes IDE0005 in an actual build of each project, not a list of switches. That costs a build per project, so it belongs with the one-time check, not the unit test |
| 4 | low | `BuildConfigurationTests.ResolveBuildFilePath`, the XML summary | FC-031 | – | PR-introduced | The summary says it resolves "an item path written in a root build file". The run now also uses it for a script app's `Import` (round 1). The repair adds `CodeAnalysisRuleSet` property values from any `*.csproj`, `*.props`, or `*.targets` file, and from `#:property` lines, which are neither root build files nor item paths. Text only: no compiled behavior is involved | Say "a path written in a build file", not "an item path written in a root build file" |
| 5 | low | `BuildConfigurationTests`: `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile` next to `LoadBuildPropertySettings`/`ParsePropertyDirective`; `ProjectBuildFilesLeave…` next to `FindRepositoryFiles` | – (check 7, duplicated logic) | – | PR-introduced | One class now reads the same inputs in two ways. `#:property` lines: `ScriptAppsLeave…` uses a substring match on the whole line, and the new helper parses `Name=Value`. MSBuild files below `src/` and `tests/`: `ProjectBuildFilesLeave…` enumerates them itself, and `FindRepositoryFiles(root, _buildFileExtensions)` enumerates a superset. Nothing fails today, but the two readers can drift. For example, a later change to which files count as build files reaches one test and not the other | Build `ScriptAppsLeave…` and `ProjectBuildFilesLeave…` on `LoadBuildPropertySettings` and `FindRepositoryFiles` |

Finding #3 concerns test code, so the verdict cannot be `pass, text cleanup`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| No `NoWarn` hides IDE0005 (`NoBuildFileSuppresses…`) | Leaf elements named `NoWarn` (case-insensitive) in every `*.csproj`/`*.props`/`*.targets` at the root top level and below `src/`, `tests/`, and `scripts/` (bin/obj excluded), plus `#:property` lines. The value is split on `;`, `,`, and whitespace, and the token is matched exactly | MSBuild's `NoWarn` list, which is split on `;` and `,` | Agree for the literal ID. An ID that reaches `NoWarn` through another property (`$(X)`) is not seen; it belongs to the class of #3 | holds for its span |
| No analyzer switch is off (`NoBuildFileSwitchesAnalyzersOff…`) | The same files, `RunAnalyzers`/`RunAnalyzersDuringBuild` with a value other than `true` | `_ComputeSkipAnalyzers` in `Microsoft.Managed.Core.targets`: `RunAnalyzers == false`, or empty and `RunAnalyzersDuringBuild == false` | Agree, and stricter: any value other than `true` fails | holds |
| No ruleset sets IDE0005 (`NoRuleSetOverrides…`) | `*.ruleset` at the root top level and below `src/`, `tests/`, `scripts/`, plus every `CodeAnalysisRuleSet` value, resolved with `$(MSBuildThisFileDirectory)` and otherwise relative to the file. A value that does not resolve fails | The rulesets the compiler reads, includes through `<Include Path>` among them | Disagree for an included ruleset outside the scanned folders (#3 i) | finding 3 |
| No build command switches the check off (`NoBuildCommandSwitches…`) | `Directory.Build.rsp` (root top level, `src/`, `tests/`, `scripts/`), `scripts/**/*.sh`, `.github/workflows/*`, as a substring scan for six tokens | Every `-p:` property that turns IDE0005 off | Disagree: `ImportDirectoryBuildProps` and `DiscoverEditorConfigFiles` are missing (#3 h) | finding 3 |
| Project build files leave the three properties to the root (widened) | Every `*.csproj`/`*.props`/`*.targets` below `src/` and `tests/`, which now includes `buildTransitive/Reihitsu.Analyzer.targets` | The files MSBuild imports into each project | Agree for setting a property. A nested `Directory.Build.props` that sets nothing but cuts off the root is not seen (#3 e) | finding 3 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| IDE0005 severity, `EnforceCodeStyleInBuild`, documentation generation | Unchanged since 10: `.editorconfig` `[*.cs]`; root `Directory.Build.props`; `scripts/CodeStyle.props`. The repair changed no build file | Same as 10 |
| Reading `#:property` lines and listing MSBuild files (test helpers) | `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile` (line scan) and `LoadBuildPropertySettings`/`ParsePropertyDirective`; `ProjectBuildFilesLeave…` (own enumeration) and `FindRepositoryFiles` | Two readers in one class, no parity proof: finding 5 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` (widened) | No MSBuild file below `src/` or `tests/` sets the three properties | One of them in any `*.csproj`/`*.props`/`*.targets` there | `IsMSBuildFile`, `FindProperties` | holds. The summary now states only what it checks |
| `NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic` | No build file lists IDE0005 in `NoWarn` | `NoWarn` with IDE0005 (mutations 2 to 4 of 12) | `LoadBuildPropertySettings`, `ParsePropertyDirective` | holds. `IsNotEmpty(settings)` guards against an empty scan |
| `NoBuildFileSwitchesAnalyzersOffDuringTheBuild` | No build file sets the analyzer switches to anything other than `true` | `false` in props or `#:property` (mutations 5 to 7) | same | holds |
| `NoRuleSetOverridesTheUnusedUsingDirectiveSeverity` | No ruleset the build reads has an IDE0005 rule | An IDE0005 rule, a new ruleset, or an unresolvable `CodeAnalysisRuleSet` (mutations 1, 11, 12) | `FindRepositoryFiles`, `ResolveBuildFilePath` | holds for its span; includes are finding 3 (i) |
| `NoBuildCommandSwitchesTheUnusedUsingDirectiveCheckOff` | No command file names a listed switch | A token in an rsp, script, or workflow (mutations 9 and 10) | Text scan | weaker than its summary: finding 3 (h) |
| The guarantee of decision #11 taken together | No build configuration switches IDE0005 off silently | An unlisted channel: (e) to (i) | – | finding 3 |

## Failure classes dismissed
- Same as 10 for everything outside the repair. The repair changes no production code, build file, spec, or change doc, so FC-004 to FC-014, FC-018 to FC-030, FC-036, and FC-038 to FC-046 (except FC-044, which is finding 3) still cannot reach it.
- FC-001/FC-002: see *Guard scope*. The new predicates inspect the spans their summaries name, except where finding 3 says otherwise.
- FC-003: handover 12 ran 12 one-sided mutations; each failed exactly one test.
- FC-015: no production policy gained an owner. The test-helper duplication is finding 5.
- FC-016: sibling channels are finding 3.
- FC-031: the summaries of the new tests describe their checks, except `NoBuildCommandSwitches…` (finding 3) and `ResolveBuildFilePath` (finding 4). The README is now correct (#2 closed).
- FC-032: the cleaner built the solution and ran the class at 9839ebf (13). Later commits touch only `sdd/work/` Markdown.
- FC-033/FC-034: this is not a bug run.
- FC-035: the test values come from the change doc and decisions #6 and #11. No output is visible to an end user.
- FC-037: no text-only claim is made for the `.cs` change.
- Check 10 (visible output): no visible surface changed.

## Architecture findings
**Components:** `BuildConfigurationTests` on one side; MSBuild evaluation (`Directory.Build.props` lookup, response files), Roslyn's `.editorconfig` discovery and generated-code handling, and the ruleset loader on the other.

**Decision they share:** whether a given project's build reports IDE0005 as an error.

**Places that show the disagreement:** the tests model that decision as a closed list of switches, while MSBuild and Roslyn compute it. Audit 10 found four members missing from the list. The repair added them, and this audit finds five more ((e) to (i) of finding 3). Two of them were planted in the repository with the class still green at 18 of 18, and four were confirmed with standalone builds. This is FC-044 and a repeated class (`findings.md`, *A repeated class is an architecture signal*), so another widening round would only find the next member.

## Hints
- `NoBuildCommandSwitches…` does a case-insensitive substring scan of every line of `scripts/**/*.sh`. A future comment in a script that only mentions IDE0005 or `DocumentationFile` would fail the test. That is a false alarm, not a missed case.
- I ran the focused `BuildConfigurationTests` run on a working tree that held the (e) and (f) mutations (see *Commands*). Its timing-log entry under `role=auditor` (18 passed) is that mutated run, not a run of the clean head. The tree was restored afterwards and `git status` is clean.

## Follow-up candidates
_None._

## Commands
```shell
# with tests/Reihitsu.Tooling.Test/Directory.Build.props = <Project /> and
# <DiscoverEditorConfigFiles>false</DiscoverEditorConfigFiles> planted in tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj
SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
```
Result: 18 passed, 0 failed. Both mutations were then reverted.

I ran the standalone probes in temporary directories under `/tmp`, outside the repository, with plain `dotnet build` and `bin/` and `obj/` deleted before each build, and removed them afterwards. The probes covered the baseline, `-p:DiscoverEditorConfigFiles=false`, the nested `<Project />`, a `Directory.Build.rsp` with `-p:ImportDirectoryBuildProps=false`, and a nested `.editorconfig` with `generated_code = true`. One `dotnet run cfg.cs` showed the default configuration of a file-based app.

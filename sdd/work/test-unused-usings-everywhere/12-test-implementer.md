Role: test implementer
Commit: 9b5da40
Verdict: tests written

Repair round 2. My worklist is auditor 10, finding #1 only (decision #11; finding #2 was repaired in 11). My prompt carried no intended fix, suspected cause, or hoped-for verdict. I re-derived the auditor's suggested change instead of copying it, and probed which channels really switch IDE0005 off before choosing what to check (see *Probes*).

The change is in `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`. It widens one test, adds four tests, and adds the helpers `IsMSBuildFile`, `FindRepositoryFiles`, `LoadBuildPropertySettings`, and `ParsePropertyDirective`. None of the tests carries a `[Requirement]` tag, because the change has no requirement.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` (widened): reads every `*.csproj`, `*.props`, and `*.targets` under `src/` and `tests/`, so it now also reads the package's `buildTransitive/Reihitsu.Analyzer.targets`, which the root imports (finding 1d). Its summary no longer claims that no project can switch IDE0005 off; it states the one-owner check it makes | FC-017, FC-016 | MSTest over `XDocument` | passes |
| `NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic`: no `NoWarn` lists IDE0005. The value is split on `;`, `,`, and whitespace, and the match ignores case. Checked in every MSBuild file directly in the root or anywhere under `src/`, `tests/`, or `scripts/` (the package targets, the script apps' props, and `scripts/CodeStyle.props` included), and in every script app's `#:property` line (finding 1b) | FC-017 | MSTest over `XDocument`, `#:property` parse | passes (guard) |
| `NoBuildFileSwitchesAnalyzersOffDuringTheBuild`: `RunAnalyzers` and `RunAnalyzersDuringBuild` are never set to anything but `true`, in the same files and `#:property` lines (finding 1c) | FC-017 | same | passes (guard) |
| `NoRuleSetOverridesTheUnusedUsingDirectiveSeverity`: no `<Rule Id="IDE0005">`, whatever its `Action`, in any `*.ruleset` directly in the root or under `src/`, `tests/`, or `scripts/`, or in any ruleset that a `CodeAnalysisRuleSet` setting names. Every named ruleset must resolve to a file the test can read, and at least one must be named (finding 1a) | FC-017, FC-015 (the root `.editorconfig` stays the one owner of the severity) | MSTest over `XDocument`, `ResolveBuildFilePath` | passes (guard) |
| `NoBuildCommandSwitchesTheUnusedUsingDirectiveCheckOff`: no `Directory.Build.rsp`, no `scripts/**/*.sh`, and no `.github/workflows/*` file names `IDE0005`, `EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, `DocumentationFile`, `RunAnalyzers`, or `RunAnalyzersDuringBuild` | FC-017 | MSTest, text scan | passes (guard) |

The build already holds every one of these checks, so all of them pass on this head: 18 of 18 in the class. Watched failing, through one-sided mutations in the working tree. Each mutated file was backed up and restored on its own, and each mutation failed exactly the named test and no other:

| # | Mutation | Failing test |
|---|---|---|
| 1 | `<Rule Id="IDE0005" Action="None" />` in `Debug.ruleset` | `NoRuleSetOverrides…` |
| 2 | `NoWarn` `$(NoWarn);IDE0005` in `tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj` | `NoBuildFileSuppresses…` |
| 3 | `NoWarn` `CS1591,IDE0005` in `scripts/benchmark/Directory.Build.props` | `NoBuildFileSuppresses…` |
| 4 | `#:property NoWarn=$(NoWarn);IDE0005` in `benchmark.cs` | `NoBuildFileSuppresses…` |
| 5 | `RunAnalyzers` `false` in the root `Directory.Build.props` | `NoBuildFileSwitchesAnalyzersOff…` |
| 6 | `RunAnalyzersDuringBuild` `false` in `scripts/CodeStyle.props` | `NoBuildFileSwitchesAnalyzersOff…` |
| 7 | `#:property RunAnalyzers=false` in `trace.cs` | `NoBuildFileSwitchesAnalyzersOff…` |
| 8 | `EnforceCodeStyleInBuild` `false` in the package's `Reihitsu.Analyzer.targets` | `ProjectBuildFilesLeave…` |
| 9 | root `Directory.Build.rsp` with `-p:NoWarn=IDE0005` | `NoBuildCommand…` |
| 10 | `-p:RunAnalyzers=false` on the first `dotnet build` in `scripts/build.sh` | `NoBuildCommand…` |
| 11 | `CodeAnalysisRuleSet` `$(SolutionDir)x.ruleset` in a test csproj (cannot be resolved) | `NoRuleSetOverrides…` |
| 12 | a new `tests/Reihitsu.Core.Test/x.ruleset` with IDE0005 `Hidden` | `NoRuleSetOverrides…` |

The eight mutations from round 1 (04) still fail their tests, because those tests did not change apart from the widened file filter.

## Probes
I built a standalone project in `/tmp/ti-probe`, outside the repository, with plain `dotnet build`, deleting `bin/` and `obj/` before every build. The project had `EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, `[*.cs] dotnet_diagnostic.IDE0005.severity = error`, and an unused `using System.Xml;`. The baseline failed with `error IDE0005`.

These switched IDE0005 off, so the tests check them:
- `-p:RunAnalyzers=false`: `Build succeeded.`
- `-p:RunAnalyzersDuringBuild=false`: `Build succeeded.`
- a `Directory.Build.rsp` with `-p:NoWarn=IDE0005`: `Build succeeded.`
- `EnforceCodeStyleInBuild=false`: `Build succeeded.`

These did not switch it off, so the tests leave them unchecked:
- a ruleset with `<IncludeAll Action="None" />`: still `error IDE0005`.
- `WarningsNotAsErrors=IDE0005` with `TreatWarningsAsErrors`: still `error IDE0005`, because the `.editorconfig` severity is an error, not a promoted warning.
- a `GlobalAnalyzerConfigFiles` global config with `global_level = 1000` and IDE0005 `none`: still `error IDE0005`, because the `.editorconfig` section wins.

A first round of probes without the clean step gave false `Build succeeded.` results from incremental builds, so I discarded it. The auditor's probes already covered ruleset `Rule … None` and `NoWarn`.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **`#pragma warning disable IDE0005`, `[SuppressMessage]`.** These suppress one site explicitly; they are not build configuration. The auditor rules them out of the finding as well.
- **Ruleset `IncludeAll`, `WarningsNotAsErrors`, global analyzer configs.** Probed above; none of them switches the `.editorconfig` error off.
- **Build inputs outside the repository** (a machine-wide `MSBuild.rsp`, environment variables, a ruleset path that MSBuild resolves outside the repository through a macro other than `$(MSBuildThisFileDirectory)`). The test cannot read them. A `CodeAnalysisRuleSet` that does not resolve to a readable file fails `NoRuleSetOverrides…` (mutation 11), so a build cannot point at one without the tests noticing.
- **Command lines outside `scripts/` and `.github/workflows/`** (a developer's own `dotnet build` call). These are not repository content.
- **The behavioral check** (that the build really reports IDE0005). This is unchanged from 04: decision #6 assigns it to the one-time planted-directive check recorded in 05.
- **Auditor hint, "exactly one import" in `EveryScriptAppImportsOneSharedCodeStyleFile`.** This is a hint, not a finding of my worklist, so I left it unchanged.
- **LF/CRLF.** No layout is involved. The `#:property` and `.editorconfig` readers trim each line.

## Commands
```shell
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
```
Result: 18 passed, 0 failed, on 9b5da40 plus this change (Release build with `TreatWarningsAsErrors`, no diagnostic). The mutation runs used `--no-build` and appear in `timing.log` under `role=test-implementer` as failures with 17 passed and 1 failed. `scripts/format.sh` was run on the test file.

## Follow-up candidates
_None._

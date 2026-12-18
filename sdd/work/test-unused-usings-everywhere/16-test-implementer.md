Role: test implementer
Commit: 5e12029
Verdict: tests written

Repair round 3. My worklist is decisions #13 and #14 of `00-lead.md`, which cover auditor 15's findings #3, #4, and #5. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. The only file changed is `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`. I added no test, and as decision #13 directs, I added no new channel check. No test carries a `[Requirement]` tag, because the change has no requirement.

## Decision #13: claims narrowed to what each check reads (finding #3)
- **Class summary.** It now says the class pins one owner per setting and guards the common settings that switch IDE0005 off. It also says the checks read files and build nothing, so they cannot show that a build reports IDE0005, and that a setting they do not list can still switch it off. It previously said the class "makes an unused `using` directive fail the build of every project".
- **`RootBuildEnforcesCodeStyleInEveryProjectAndConfiguration`.** Dropped "so every project reports code-style options in every configuration". The name is unchanged: it describes what the root sets.
- **`ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot`.** Dropped "no project switches either off". It now says the root files are the one place that sets both properties for the projects.
- **`RootEditorConfigMakesUnusedUsingDirectiveAnErrorInEveryCSharpFile`.** Dropped "fails the Debug and the Release build of every project".
- **`NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity`.** Dropped "the severity of the root file reaches every C# file". It now says that other keys, such as `generated_code`, are not checked (member g).
- **`NoRuleSetOverridesTheUnusedUsingDirectiveSeverity`.** It now names the folders it scans and says included rulesets are not followed (member i).
- **`NoBuildCommandSwitchesTheUnusedUsingDirectiveCheckOff` renamed to `NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck`.** The old name made the same claim as the old summary. The summary now ends "other command-line switches that turn IDE0005 off are not checked" (member h). No file outside `sdd/work/` names the test.

The unlisted members (e) to (i) are left uncovered, by decision #13.

## Decision #14
- **Finding #4.** The `ResolveBuildFilePath` summary now reads "a path written in a build file — an item, an import, or a property value". Its parameter text now covers a script app as the file the path is written in.
- **Finding #5, one reader per input:**
  - `ProjectBuildFilesLeave…` and `ScriptAppsLeave…` now both read `LoadBuildPropertySettings`, which builds on `FindRepositoryFiles(root, _buildFileExtensions)` and `ParsePropertyDirective`.
  - Each test filters those settings with the new `IsInDirectory` helper: below `src/` and `tests/` for the first, inside a script app directory for the second.
  - Both name the three owned properties through the new `IsOwnedByTheSharedBuildFiles`.
  - The substring scan of `#:property` lines, the private enumeration of files below `src/` and `tests/`, and `IsMSBuildFile` are removed.
  - `FindProperties` stays. The owner checks on the root files and on `scripts/CodeStyle.props` need the `XElement` to read conditions, which is a different question from "does any file set X".
  - **Effect on the two tests.** They now match any leaf element with the property name, not only a `PropertyGroup` child, so they are slightly stricter. `ScriptAppsLeave…` now reads every MSBuild file in an app directory, not only its `Directory.Build.props`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` (rebuilt on the shared reader) | FC-017, FC-015 | `LoadBuildPropertySettings`, `IsInDirectory` | passes |
| `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile` (rebuilt on the shared reader) | FC-017, FC-015 | same | passes |
| `NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck` (renamed; check unchanged) | FC-031 | text scan | passes |
| The other summaries listed above (text only) | FC-031 | – | pass |

Class result on 5e12029: 18 of 18 passed, from a Release build with `TreatWarningsAsErrors` and no diagnostic.

I watched both rebuilt tests fail through one-sided mutations. Each one failed exactly the named test, and each mutated file was restored from `HEAD` on its own:

| # | Mutation | Failing test |
|---|---|---|
| A | `EnforceCodeStyleInBuild` `true` in `tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj` | `ProjectBuildFilesLeave…` |
| B | `EnforceCodeStyleInBuild` `false` in the package's `buildTransitive/Reihitsu.Analyzer.targets` | `ProjectBuildFilesLeave…` |
| C | `#:property GenerateDocumentationFile=false` in `scripts/benchmark/benchmark.cs` | `ScriptAppsLeave…` |
| D | `DocumentationFile` in `scripts/trace/Directory.Build.props` | `ScriptAppsLeave…` |
| E | `#:property EnforceCodeStyleInBuild = false` (spaces around `=`) in `scripts/trace/trace.cs` | `ScriptAppsLeave…` |

Boundary: `scripts/CodeStyle.props` and the root `Directory.Build.props` set the owned properties and lie outside both filters, and the clean run passes.

My first attempt at B inserted nothing, because the targets file has no `PropertyGroup`; that run passed 18 of 18 and is not evidence. The B in the table appended a `PropertyGroup`. The no-op run is in `timing.log` as a passing `role=test-implementer` entry.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **Members (e) to (i) of finding #3.** Decision #13 refuses the class (FC-044): no file-reading test can prove that a build reports IDE0005. The proof is the one-time planted-directive check recorded in 05.
- **LF/CRLF.** No layout is involved.

## Commands
```shell
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
```
The mutation runs used `--no-build`. `scripts/format.sh` was run on the test file and changed nothing.

## Follow-up candidates
_None._

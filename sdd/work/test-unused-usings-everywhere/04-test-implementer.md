Role: test implementer
Commit: 88b2133
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decision #6), `01-spec-author.md`, `02-skeptic.md`, `03-spec-author.md`, and the accepted change doc `sdd/changes/2026-12/unused-usings-fail-every-build.md`. Expected values come from the change doc's *What* and *Decisions* and from the skeptic's candidate list.

All eight tests are in `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`, next to `RepositoryBuildPassesRootConfigurationToTheAnalyzers`, and reuse its `LoadRootBuildFiles` and `ResolveBuildFilePath`. I widened the class summary to cover them. They read the build files at run time; the build itself is not under test. The change has no requirement, so no test carries a `[Requirement]` tag.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RootBuildEnforcesCodeStyleInEveryProjectAndConfiguration`: the root build files set `EnforceCodeStyleInBuild` exactly once, to `true`, with no condition on it or on any element around it | FC-017 (change doc, *One setting for the repository*) | MSTest over `XDocument` | fails (0 found) |
| `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot`: no `*.csproj`, `Directory.Build.props`, or `Directory.Build.targets` under `src/` or `tests/` sets `EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, or `DocumentationFile` | FC-017, FC-003 (no project can turn it off) | MSTest over `XDocument` | fails (the Analyzer, Core, Formatter, and Analyzer.Test projects set it) |
| `RootBuildGeneratesDocumentationInEverySolutionConfiguration`: for every configuration in `Reihitsu.sln`'s `SolutionConfigurationPlatforms`, a root `DocumentationFile` (non-empty) or `GenerateDocumentationFile=true` applies, either unconditioned or conditioned on exactly that configuration | FC-017 (change doc, *The rule depends on documentation generation*) | MSTest over `XDocument` | passes (guard on existing state) |
| `RootEditorConfigMakesUnusedUsingDirectiveAnErrorInEveryCSharpFile`: the root `.editorconfig` sets `dotnet_diagnostic.IDE0005.severity` exactly once, to `error`, in a section that names no directory and matches every `.cs` file (`*`, `*.cs`, `**`, `**.cs`, or `*.{…,cs,…}`) | FC-017, FC-003 (section scope) | MSTest, `.editorconfig` reader | fails (section is `tests/Reihitsu.Analyzer.Test/**.cs`) |
| `NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity`: no `.editorconfig` below the root (outside `bin/`, `obj/`, `.git/`) sets the IDE0005 severity or declares `root = true` | FC-017 | MSTest, `.editorconfig` reader | passes (guard; there is no nested `.editorconfig`) |
| `EveryScriptAppImportsOneSharedCodeStyleFile`: every directory directly under `scripts/` that holds a `.cs` file has a `Directory.Build.props` with exactly one unconditioned `Import`; all of them resolve to the same existing file, which lies directly in `scripts/` | change doc, *The script apps share one owner* | MSTest over `XDocument` | fails (seven apps, 0 imports) |
| `SharedScriptFileEnforcesCodeStyleWithDocumentationGeneration`: that shared file sets `EnforceCodeStyleInBuild` and `GenerateDocumentationFile` each exactly once, to `true`, with no condition | FC-017 (change doc, same section) | MSTest over `XDocument` | fails (no shared file) |
| `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile`: no app's `Directory.Build.props` and no `#:property` line in an app's `.cs` file sets any of the three properties | FC-003 (an app cannot turn it off) | MSTest | passes (guard) |

The tests do not fix the shared file's name, because the change doc leaves it to the implementer. They require only that it lie directly in `scripts/` and be the one file every app imports.

**Checked on a simulated implementation, in a scratch worktree since removed.** The simulation was: `EnforceCodeStyleInBuild` in the root props; the four per-project entries removed; the `.editorconfig` section header changed to `[*.cs]`; `scripts/CodeStyle.props` added with both properties; and an `$(MSBuildThisFileDirectory)../CodeStyle.props` import in each app. All 14 tests of the class passed (`--no-build` after a build at HEAD). I then applied each mutation below on its own. Each one failed exactly the matching test and no other:
- a nested `.editorconfig` that sets IDE0005 to `none`;
- a nested `root = true`;
- the Release `DocumentationFile` removed;
- `EnforceCodeStyleInBuild` conditioned on Release;
- `#:property EnforceCodeStyleInBuild=false` in `benchmark.cs`;
- severity `warning`;
- one app without the import;
- the shared file without `GenerateDocumentationFile`.

A side observation from the same worktree: with the simulated setting and before any directive was removed, `scripts/build.sh` stopped with `error IDE0005` in `src/Reihitsu.Core` (for example `AdjacentTokenSpacingUtilities.cs(1,1)`). This confirms that the severity takes effect in a Release build of a `src/` project. It does not replace the one-time Debug and Release mutation check that decision #6 assigns to the implementer or validator.

## Scenarios (bug fix)
_N/A._ This is a build-configuration change, not a bug.

## Not covered, and why
- **That the build actually reports IDE0005 (behavioral check).** No unit test is written for it. It would need a nested `dotnet build` of a planted project inside a test, which is slow and fragile. Decision #6 assigns this to a one-time recorded mutation check in Debug and Release on one `src/` and one `tests/` project. The generated `*.GeneratedMSBuildEditorConfig.editorconfig` does not carry `EnforceCodeStyleInBuild` (checked in `src/Reihitsu.Analyzer/obj/Debug`), so `ReadGeneratedBuildProperties` cannot pin it either.
- **Removal of the 233 unused directives.** The build pins it: once the setting is in place, any directive left behind fails it.
- **Razor `@using`.** IDE0005 cannot check it (change doc), so there is nothing to test.
- **Other `:error` code-style options now enforced.** The same build pins them. The change adds no condition for them.
- **Formatter, analyzer, code-fix, and unsupported-shape FC classes and catalog matrices.** None applies: no formatter phase, rule, or code fix changes. FC-035: the expected values come from the change doc, not from the simulation. The simulation only checked that the tests can turn green.
- **LF/CRLF.** The `.editorconfig` reader trims each line, and no layout is involved.

## Commands
```shell
scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"
```
On HEAD plus these tests: 9 passed, 5 failed (the five marked "fails" above). Every run is in `timing.log` under `role=test-implementer`. The runs that show `failure` with 13 passed and 1 failed are the mutation runs in the scratch worktree.

I did not run the self-hosting analyzer and formatter rows over the changed test file. The Release build of `Reihitsu.SelfHosting.Test` compiled with the repository's analyzers and `TreatWarningsAsErrors` without a diagnostic, and `scripts/format.sh` formatted the file.

## Follow-up candidates
_None._

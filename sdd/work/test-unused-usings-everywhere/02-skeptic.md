Role: skeptic
Commit: 2f55378
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the issue, `00-lead.md`, `01-spec-author.md`, and the change doc `sdd/changes/2026-12/unused-usings-fail-every-build.md`.

## Premise

The issue is real. Today only `tests/Reihitsu.Analyzer.Test` fails its build on an unused directive. It sets `EnforceCodeStyleInBuild` in its project file, and `.editorconfig` lines 94-96 hold its `[tests/Reihitsu.Analyzer.Test/**.cs]` IDE0005 `error` section. `Reihitsu.Analyzer`, `Reihitsu.Core`, and `Reihitsu.Formatter` enforce code style too, but they have no IDE0005 severity, so the rule stays silent there. Two measurements, the lead's and the spec author's, found 233 unused directives while CI on `main` is green. That shows the check is missing everywhere else. The issue is a build setting, so the "caller reaches it" question of *Supported inputs* does not apply.

The spec author's measurement left one gap, and I closed it. Four projects reported no site: `Reihitsu.Cli`, `Reihitsu.Playground`, `Reihitsu.Core.Test`, and `Reihitsu.Playground.Test`. "No site" could mean either clean code or a rule that never runs. I set up a scratch worktree at 2f55378 (since deleted) and changed three things:

- added `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` to the root `Directory.Build.props`;
- appended `[*.cs]` / `dotnet_diagnostic.IDE0005.severity = warning` to `.editorconfig`;
- inserted `using System.Xml;` as a positive control into `src/Reihitsu.Cli/Program.cs`, `src/Reihitsu.Playground/PlaygroundHighlighting.cs`, `tests/Reihitsu.Core.Test/CommaSpacingUtilitiesTests.cs`, and `tests/Reihitsu.Playground.Test/IncrementalHighlightingTests.cs`.

Then I ran `scripts/build.sh --configuration Debug` and `dotnet build Reihitsu.sln -c Debug`. Each inserted directive was reported:

```
src/Reihitsu.Cli/Program.cs(2,1): warning IDE0005
src/Reihitsu.Playground/PlaygroundHighlighting.cs(3,1): warning IDE0005
tests/Reihitsu.Core.Test/CommaSpacingUtilitiesTests.cs(1,1): warning IDE0005
tests/Reihitsu.Playground.Test/IncrementalHighlightingTests.cs(1,1): warning IDE0005
```

So the central setting reaches all four projects, and they really are clean. The `build.sh` entry in the timing log is marked `failure`. That failure came from a broken Razor probe of mine (RZ2005, `@page` no longer first), not from the change. The second build, with the probe fixed, exited 0.

## Mechanism and candidates

_N/A._ This is a build-setting change, not a bug. The dispatch that decides reach is MSBuild import plus `.editorconfig` section matching, and I enumerate it under `Breaking inputs`.

## Breaking inputs

No FC class about formatter, analyzer, or code-fix code applies, and no class matrix's condition holds. One class from *Tests and evidence* does apply.

**FC-017 (the assertion is weaker than the guarantee).** The lead skipped the test implementer because "the build itself is the check". But a green build looks the same whether IDE0005 is active or switched off. It only shows that no unused directive is left. It cannot show that the next one fails. The reason the lead gave, "No test project tests build settings", is wrong: `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs` already tests the root build files. For example, `RepositoryBuildPassesRootConfigurationToTheAnalyzers` checks that the root `Directory.Build.props` adds the root `reihitsu.json` once and without a condition. See *Internal choices* 1.

**Reach of the setting.** The axes are which file, which project, which configuration, and which entry point builds it. Every member is settled:

| Member | Checked after the change? | Evidence |
|---|---|---|
| `.cs` in each of the 16 solution projects (the Package project has no C#) | yes | spec author's 233 sites in 10 projects; my positive controls in the other 4 |
| Debug and Release | yes, the same sites in both | spec author's two builds. There is no `#if` in `src/`. The `#if` lines under `tests/` sit inside test-input string literals |
| A configuration other than Debug and Release | **no** | The root props set `DocumentationFile` only under `Debug` and `Release` conditions. Without documentation generation the compiler skips IDE0005 on build and prints only `CSC : warning EnableGenerateDocumentationFile: Set MSBuild property 'GenerateDocumentationFile' to 'true' in project file to enable IDE0005 ... on build` (observed on a script app, see below). No such configuration exists today, and no project sets `GenerateDocumentationFile` |
| `@using` in `.razor` files of `Reihitsu.Playground` | **no** | Probe: `@using System.Xml` added after `@layout MainLayout` in `Pages/NotFound.razor`. The Debug build exited 0 and reported nothing for it. Razor output is generated code, which IDE0005 does not check. No setting changes that |
| `.cs` of the 7 script apps under `scripts/` | **no** (by the change doc's choice) | They are cut off from the root props. With `-p:EnforceCodeStyleInBuild=true -p:GenerateDocumentationFile=true`, all seven built without any IDE0005 or other diagnostic in their own files. A positive control (`using System.Xml;` added to `scripts/benchmark/benchmark.cs`) was reported as `scripts/benchmark/benchmark.cs(30,1): warning IDE0005`. So **0 sites today**. Without `GenerateDocumentationFile`, the same build gives only the `EnableGenerateDocumentationFile` warning |
| Projects the script apps reference (`Reihitsu.Tooling` and its references, `Reihitsu.Cli` for `trace`) built via `dotnet run` (Debug) | yes | They import the root props wherever they are built from. With IDE0005 at `error`, an unused directive in them stops those scripts |
| `scripts/format.sh` (`dotnet run --project src/Reihitsu.Cli`, Debug) | yes | as above: an unused directive in `Reihitsu.Cli` or a project it references stops `format.sh` |
| `dotnet publish` of the Playground (`deploy-pages.yml`), `dotnet build -c Release` (`release.yml`, `SonarCloud.yml`) | yes | They compile the same sources with the same props |
| `Compile Remove` folders of `Reihitsu.Analyzer.CodeFixes` (`Enumerations\**`, `Rules\Performance\**`) | not compiled | Neither folder exists |

**Existing pins** (`coverage-first.md`): no test pins `EnforceCodeStyleInBuild` or the IDE0005 severity. `BuildConfigurationTests` is the place where one would go. Candidates, if the lead wants a test:

- the root `Directory.Build.props` sets `EnforceCodeStyleInBuild` to `true` with no condition on it or on any enclosing element (pattern: `RepositoryBuildPassesRootConfigurationToTheAnalyzers`);
- no project file sets `EnforceCodeStyleInBuild`, so none can turn it off;
- the root `.editorconfig` sets `dotnet_diagnostic.IDE0005.severity = error` in a section that matches every `.cs` file;
- `GenerateDocumentationFile` / `DocumentationFile` is in effect in every configuration that builds. Today that means `DocumentationFile` in both configuration groups.

None found today for any of these.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer (`Reihitsu.Analyzer`) | must stay in behavior; 42 directives removed in 27 files, no binding changes |
| Formatter (`Reihitsu.Formatter`) | must stay in behavior; 37 directives removed in 36 files |
| Code fixes (`Reihitsu.Analyzer.CodeFixes`) and Fix All | must stay in behavior; 39 directives removed in 36 files |
| `Reihitsu.Core` | must stay in behavior; 4 directives removed in 3 files |
| CLI | not involved (0 sites); its options, messages, and exit codes do not change |
| Playground | not involved (0 sites in `.cs`; `.razor` cannot be checked) |
| Rule docs | not involved |
| Specs under `sdd/specs/` | not involved; no spec covers build configuration |
| Build configuration (`Directory.Build.props`, `.editorconfig`, 4 project files) | must change |
| Tests | the 84 + 11 + 2 + 1 + 1 test files with unused directives change. A test of the setting is optional, see *Internal choices* 1 |
| Script apps under `scripts/` | not involved per decision #5. See *Internal choices* 3 |

Note: `scripts/verify-text-only.sh` will not call the `src/` changes text-only, because a `using` directive is tokens. The proof that behavior does not change is the compiler's own: IDE0005 reports a directive only when no name in the file binds through it, in both configurations. The lane is behavior-change with a change doc, as the lead already chose.

## Refuse option

- **Do not make the change.** Cost: zero lines, but it goes against the maintainer's explicit clarification. Rejected.
- **Narrower: only the test projects, as the issue proposed.** Covers 99 of the 233 sites. The maintainer's clarification rules it out.
- **Declare a shape unsupported:** not an option. No formatter phase, code fix, or spec is involved.
- **Simpler mechanism:** the change doc's single central setting is already the simplest. It replaces four per-project copies and one `.editorconfig` section with one property and one section. No `Reihitsu.Core` helper is relevant.

_None_ beyond these.

## Output questions

_None._ Nothing on a visible surface (`maintainer.md`) changes. CLI behavior, diagnostics, fixes, formatter output, rule pages, and the Playground all stay the same. Build settings and the script apps are internal.

## Internal choices

1. **How the "Done when" is shown (FC-017).** A green build cannot prove the rule is active.
   - Option A: one `BuildConfigurationTests` test, or a few, for the candidates under `Breaking inputs`. This means bringing the test implementer back for this narrow piece. It guards against a later per-project `EnforceCodeStyleInBuild=false`, a conditioned property, or a removed `DocumentationFile`, each of which would switch the rule off without any error in Debug.
   - Option B: no test, but the implementer or validator records a mutation check in its handover: insert an unused directive in one `src/` and one `tests/` project and watch both the Debug and the Release build fail with `error IDE0005`.
   - I recommend A plus B's one-time check. A pins the setting for good; B shows the severity really applies. At minimum do B. Either way, correct the Roles reason in `00-lead.md`, since a test project for build settings does exist.

2. **`error` severity (fails Debug too) or `warning` (fails Release only, through `TreatWarningsAsErrors`).** With `error`, a leftover unused directive in `Reihitsu.Cli`, `Reihitsu.Formatter`, `Reihitsu.Core`, or (for the Tooling-based scripts) `Reihitsu.Tooling` and its references stops `scripts/format.sh` and those script apps. Both run `dotnet run` in Debug. AGENTS.md has contributors run `format.sh` on a tree that is still being edited. This is not new in kind. My probe added `value = value + 1;` to a file in `Reihitsu.Core` and got `error IDE0054: Use '++' operator` in a Debug build, so the existing `:error` options already fail Debug builds in the three projects that enforce code style. I recommend keeping `error`, as the change doc says. It matches the existing `Reihitsu.Analyzer.Test` setting and the `:error` options, and the error names file and line. If kept, the change doc should mention the effect on `format.sh` and the script apps.

3. **The script apps (decision #5).** The maintainer said "überall" ("everywhere"). The spec author read that as every project in `Reihitsu.sln`. Facts for the lead:
   - the seven script files have **0 sites** today, and no other code-style diagnostic;
   - including them takes both `EnforceCodeStyleInBuild=true` and `GenerateDocumentationFile=true` per app (without the second, IDE0005 is silently skipped apart from the `EnableGenerateDocumentationFile` warning), placed in each local `Directory.Build.props` or as `#:property` lines;
   - this makes seven copies of the setting, the very thing the change removes elsewhere, unless the seven local props import one shared file;
   - the isolation comment in their `Directory.Build.props` lists versioning, ruleset, and self-hosting analyzer references, not code-style enforcement;
   - the projects they reference are already covered once the change lands.

   Both readings are internal (`maintainer.md`: scripts are not a visible surface). I lean to including them, since it is cheap and closer to the maintainer's literal word. If they stay out, the PR must say so in one sentence, so that a reading the maintainer may not share is not left implicit.

4. **Corrections to the change doc** (spec author's text, the lead accepts):
   - (a) The claim that every `:error` option now fails the build of the newly covered projects is **correct**. The IDE0054 probe above shows the build honours the `:error` suffix. Keep it.
   - (b) State that the rule relies on documentation generation, which the root props switch on through `DocumentationFile` in the Debug and Release groups. Without it, IDE0005 is skipped with only a warning.
   - (c) Under *Reach*, state that `@using` directives in `.razor` files are not checked. That is a limit of IDE0005, not a choice.
   - (d) Under *The script apps keep their isolation*, state that only the seven script files are outside. The projects they build through `#:project` import the root props and are covered, including when a script builds them.

## Issue goals

The issue is `agent-filed`. No change below alters visible output.

- **Prescribed mechanism** (one `EnforceCodeStyleInBuild` per project file and one `.editorconfig` section per project): change it to the single central setting. Sixteen copies of one decision, and a new project would start without the check.
- **"there is no shared owner in `Directory.Build.props`"**: describes today's code only. Drop it, since the change creates that owner.
- **Project list (seven test projects):** widened to every solution project by the maintainer's clarification.
- **"Done when: an unused directive in any test project fails its build"**: keep it, widened to every project. It has to be shown by a build that fails on an inserted directive, not by a green build (*Internal choices* 1).
- **"`scripts/build.sh` and `scripts/test.sh` pass"**: keep.

## Architecture findings

_None_ beyond what the change already removes: today the code-style setting is stated in four project files plus one `.editorconfig` section (one rule in several places), and the change makes the root files its one owner. If the script apps are included (*Internal choices* 3), do it without seven independent copies.

## Follow-up candidates

_None._ If the lead keeps the script apps out, "the script apps do not fail their build on an unused directive" is a tooling follow-up, which the follow-up filter does not filter. It has no code-behavior facts to state: it damages no user code, and the corpus does not apply. Razor `@using` directives are outside IDE0005, and no setting can include them, so they are no candidate.

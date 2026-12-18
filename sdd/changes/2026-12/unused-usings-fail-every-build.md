# An unused using directive fails the build of every project

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — process change |

## What

An unused `using` directive (IDE0005, "Using directive is unnecessary") fails the build of every project in `Reihitsu.sln` and of every file-based script app under `scripts/`, in Debug and in Release, as it already does for `Reihitsu.Analyzer.Test`. This change applies thoenissen/Reihitsu#2327 and widens it: the issue asked for the test projects, and the maintainer asked for the rule to be active everywhere, the `src/` projects included.

- **Reach.** The rule covers every project that imports the root `Directory.Build.props`: today the eight projects under `src/` and the eight under `tests/`, and any project added later without further setup. `Reihitsu.Analyzer.Package` holds no C# file, so the rule has nothing to check there.
- **The file-based script apps are covered too.** The seven apps under `scripts/` (`apply-fix`, `benchmark`, `compile-fixture`, `lane-check`, `proof`, `trace`, `trivia-free`) are not part of `Reihitsu.sln`, and each one's own `Directory.Build.props` stops the property search from reaching the root file. They get the rule from one shared file under `scripts/` that each of those seven files imports (see *Decisions*). The projects they reference through `#:project` import the root `Directory.Build.props` wherever they are built from, so they are covered by the solution setting, also when a script builds them.
- **What the rule cannot check.** `@using` directives in the `.razor` files of `Reihitsu.Playground` are not checked: Razor output is generated code, which IDE0005 does not analyze, and no setting changes that. A `@using` added to `Pages/NotFound.razor` built without a report.
- **The rule depends on documentation generation.** The compiler runs IDE0005 in the build only when documentation generation is on; without it, IDE0005 is skipped and the build prints only the warning `EnableGenerateDocumentationFile` ("Set MSBuild property 'GenerateDocumentationFile' to 'true' in project file to enable IDE0005 ... on build"). The root `Directory.Build.props` switches it on through `DocumentationFile` in its `Debug` and `Release` groups, which are the only configurations the repository builds; a configuration added later without a `DocumentationFile` would build without the rule. The script apps do not import the root file, so their shared file sets `GenerateDocumentationFile` itself.
- **The directives that are unused today are removed**, so every project builds clean. Measured at d5af445 with the rule switched on for every project as a warning: 251 directives in 202 files, the same set in Debug and Release. The build reported them as 233 IDE0005 diagnostics, because one diagnostic covers a run of adjacent unused directives.

  | Project | Files | Directives | Diagnostics |
  |---|---|---|---|
  | `src/Reihitsu.Analyzer` | 27 | 46 | 42 |
  | `src/Reihitsu.Analyzer.CodeFixes` | 36 | 40 | 39 |
  | `src/Reihitsu.Core` | 3 | 4 | 4 |
  | `src/Reihitsu.Formatter` | 36 | 39 | 37 |
  | `src/Reihitsu.Tooling` | 1 | 1 | 1 |
  | `tests/Reihitsu.ArchitectureTests` | 1 | 1 | 1 |
  | `tests/Reihitsu.Cli.Test` | 11 | 13 | 12 |
  | `tests/Reihitsu.Formatter.Test` | 84 | 104 | 94 |
  | `tests/Reihitsu.SelfHosting.Test` | 1 | 1 | 1 |
  | `tests/Reihitsu.Tooling.Test` | 2 | 2 | 2 |

  `Reihitsu.Cli`, `Reihitsu.Playground`, `Reihitsu.Core.Test`, and `Reihitsu.Playground.Test` hold none; a directive planted in each of them was reported, so the setting reaches them. The seven script apps hold none either, measured with both properties set and checked the same way with a planted directive in `scripts/benchmark/benchmark.cs`.

## Why

Only `Reihitsu.Analyzer.Test` failed its build on an unused directive, so directives accumulated unnoticed in every other project: the measurement above found 251. A check that runs in the build stops the accumulation where it starts, on the change that leaves a directive behind, and needs no reviewer to notice it.

## Visible output changes

None. No output an end user sees changes. The change is to the build configuration and to `using` directives the compiler does not need: IDE0005 reports a directive only when no name in the file binds through it, so removing it changes no binding and no compiled behavior.

## Decisions

### One setting for the repository, not one per project

`EnforceCodeStyleInBuild` is set once in the root `Directory.Build.props`, and the IDE0005 severity `error` is set once for every C# file in the root `.editorconfig`. The per-project `EnforceCodeStyleInBuild` entries of `Reihitsu.Analyzer`, `Reihitsu.Core`, `Reihitsu.Formatter`, and `Reihitsu.Analyzer.Test`, and the `[tests/Reihitsu.Analyzer.Test/**.cs]` section, are removed, so the setting has one owner. The issue proposed the per-project pattern because it covered one project; with every project in scope, a per-project copy would have to be repeated sixteen times and remembered for every new project.

### Every code-style option marked `error` is now enforced in every project

`EnforceCodeStyleInBuild` makes the build report every code-style option, not only IDE0005. Eleven projects with C# files did not enforce code style before, so every option the root `.editorconfig` marks `:error`, such as `dotnet_style_prefer_auto_properties` and `csharp_style_expression_bodied_lambdas`, now fails their build too. The measurement above ran with every such option lowered to a warning and found no site of any of them; IDE0005 was the only code-style diagnostic reported. This widening is accepted as part of the change: those options already state the repository's style, and the projects that enforced code style already held to them.

### Severity `error`, in Debug as well as Release

IDE0005 is set to `error`, not to `warning`, so an unused directive fails the Debug build too, not only the Release build through `TreatWarningsAsErrors`. This matches the setting `Reihitsu.Analyzer.Test` already had and the other `:error` code-style options, which already fail Debug builds in the projects that enforced code style. The error names the file and line.

The effect on the scripts: `scripts/format.sh` runs `Reihitsu.Cli` through `dotnet run` in Debug, and the script apps build their own file and the projects they reference in Debug. An unused directive left in `Reihitsu.Cli`, in a project a script references (`Reihitsu.Formatter`, `Reihitsu.Core`, `Reihitsu.Tooling`, and their references), or in a script app's own file therefore stops that script with `error IDE0005` until the directive is removed. A contributor who runs `format.sh` on a tree still being edited meets the error there first.

### The script apps share one owner of the setting

The file-based apps under `scripts/` stay isolated from the solution's versioning, ruleset, and self-hosting analyzer references, which their own `Directory.Build.props` states. Code-style enforcement is not part of that isolation. One shared props file under `scripts/` sets `EnforceCodeStyleInBuild` and `GenerateDocumentationFile`, and each app's `Directory.Build.props` imports it, so the scripts have one owner of the setting, as the solution has, instead of seven copies. The IDE0005 severity comes from the root `.editorconfig`, whose `[*.cs]` section applies to the script files because `.editorconfig` lookup follows directories, not MSBuild imports. With the shared file imported by `scripts/benchmark/Directory.Build.props`, a planted directive failed `dotnet build scripts/benchmark/benchmark.cs` with `error IDE0005`, and the unchanged file built clean.

## Alternatives considered

- **Only the test projects, as the issue proposed.** Rejected: the maintainer asked for the rule in every project.
- **One `EnforceCodeStyleInBuild` entry and one `.editorconfig` section per project, following the existing pattern.** Rejected: sixteen copies of one decision, and a new project would start without the check.
- **Enforce IDE0005 alone, without enforcing the other code-style options.** Rejected: the build reports code-style options only through `EnforceCodeStyleInBuild`, which enables them together; lowering every other option to keep them out of the build would change what the editor shows. No other option has a site today, so enabling them together costs nothing.
- **Leave the file-based script apps outside, as the solution's boundary.** Rejected: the maintainer asked for the rule everywhere, the apps hold no unused directive today, and their isolation is about versioning, the ruleset, and the self-hosting analyzers, not code style.
- **Add the setting to each script app through `#:property` lines or its own `Directory.Build.props`.** Rejected: seven copies of one decision, the pattern this change removes from the solution.
- **Severity `warning`, failing only the Release build.** Rejected: a leftover directive would pass every Debug build and surface only in CI; the repository's other `:error` options already fail Debug.
